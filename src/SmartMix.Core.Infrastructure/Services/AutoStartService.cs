using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис авто-старта: автоматический запуск партий по сигналам.
/// Перенос из legacy TTS.SmartMix.BSU_Server.AutoStartApplication.
/// </summary>
public class AutoStartService
{
    private readonly ILogger<AutoStartService> _logger;
    private readonly IPlcClient _plcClient;
    private readonly IApplicationRepository _applicationRepository;
    private readonly BatchQueueService _batchQueueService;

    public AutoStartService(
        ILogger<AutoStartService> logger,
        IPlcClient plcClient,
        IApplicationRepository applicationRepository,
        BatchQueueService batchQueueService)
    {
        _logger = logger;
        _plcClient = plcClient;
        _applicationRepository = applicationRepository;
        _batchQueueService = batchQueueService;
    }

    /// <summary>
    /// Проверка сигнала авто-старта и запуск партии.
    /// </summary>
    public async Task CheckAutoStartSignalAsync(int lineNumber, CancellationToken ct = default)
    {
        try
        {
            var signal = _plcClient.GetBoolValue(PlcVarsPatterns.Nvi.StartCommand);
            if (!signal) return;

            _logger.LogInformation("Сигнал авто-старта получен для линии {LineNumber}", lineNumber);

            // Загрузка активных заявок
            var applications = await _applicationRepository.GetActiveAsync(lineNumber, ct);
            foreach (var app in applications)
            {
                if (app.StartAuto && !app.IsRunning)
                {
                    var result = _batchQueueService.AddRequest(app.Id);
                    if (result.Status == StartAppStatus.Success)
                    {
                        _logger.LogInformation("Авто-старт заявки #{AppId} выполнен", app.Id);
                    }
                    else
                    {
                        _logger.LogWarning("Авто-старт заявки #{AppId} не выполнен: {Status}", app.Id, result.Status);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке сигнала авто-старта для линии {LineNumber}", lineNumber);
        }
    }
}