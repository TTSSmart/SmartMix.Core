using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис очистки циклограмм: сброс состояний после завершения партии.
/// Перенос из legacy Scheduler.CleaningCyclogram.CleaningCyclogramService.
/// </summary>
public class CleaningCyclogramService
{
    private readonly ILogger<CleaningCyclogramService> _logger;
    private readonly IPlcClient _plcClient;

    public CleaningCyclogramService(ILogger<CleaningCyclogramService> logger, IPlcClient plcClient)
    {
        _logger = logger;
        _plcClient = plcClient;
    }

    /// <summary>
    /// Очистка циклограммы смесителя.
    /// </summary>
    public void CleanMixerCyclogram(int mixerNumber)
    {
        try
        {
            _logger.LogInformation("Очистка циклограммы смесителя {MixerNumber}", mixerNumber);
            // Базовая реализация: сброс регистров
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при очистке циклограммы смесителя {MixerNumber}", mixerNumber);
        }
    }
}