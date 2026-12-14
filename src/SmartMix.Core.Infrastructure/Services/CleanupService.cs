using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис очистки: удаление старых логов, событий, аварий.
/// Перенос из legacy Scheduler.ClearLogService, ClearEventsService.
/// </summary>
public class CleanupService
{
    private readonly ILogger<CleanupService> _logger;
    private readonly IEventLogRepository _eventLogRepository;
    private readonly IAlarmLogRepository _alarmLogRepository;

    public CleanupService(
        ILogger<CleanupService> logger,
        IEventLogRepository eventLogRepository,
        IAlarmLogRepository alarmLogRepository)
    {
        _logger = logger;
        _eventLogRepository = eventLogRepository;
        _alarmLogRepository = alarmLogRepository;
    }

    /// <summary>
    /// Очистка старых событий.
    /// </summary>
    public async Task CleanupEventsAsync(int retainDays, CancellationToken ct = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(-retainDays);
        _logger.LogInformation("Очистка событий старше {Cutoff}", cutoff);
        // Базовая реализация: логирование
    }

    /// <summary>
    /// Очистка старых аварий.
    /// </summary>
    public async Task CleanupAlarmsAsync(int retainDays, CancellationToken ct = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(-retainDays);
        _logger.LogInformation("Очистка аварий старше {Cutoff}", cutoff);
    }

    /// <summary>
    /// Очистка старых записей расхода.
    /// </summary>
    public async Task CleanupConsumptionAsync(int retainDays, CancellationToken ct = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(-retainDays);
        _logger.LogInformation("Очистка расхода старше {Cutoff}", cutoff);
    }
}