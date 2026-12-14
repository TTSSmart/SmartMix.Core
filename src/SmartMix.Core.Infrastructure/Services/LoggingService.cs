using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис логирования: события, фазы, загрузки, аварии.
/// Перенос из legacy TTS.SmartMix.BSU_Server.Logs.*.
/// </summary>
public class LoggingService
{
    private readonly ILogger<LoggingService> _logger;
    private readonly IEventLogRepository _eventLogRepository;
    private readonly IAlarmLogRepository _alarmLogRepository;
    private readonly IConsumptionLogRepository _consumptionLogRepository;

    public LoggingService(
        ILogger<LoggingService> logger,
        IEventLogRepository eventLogRepository,
        IAlarmLogRepository alarmLogRepository,
        IConsumptionLogRepository consumptionLogRepository)
    {
        _logger = logger;
        _eventLogRepository = eventLogRepository;
        _alarmLogRepository = alarmLogRepository;
        _consumptionLogRepository = consumptionLogRepository;
    }

    public async Task LogEventAsync(int eventType, int eventLevel, string message, int? applicationId = null, int? userId = null, CancellationToken ct = default)
    {
        await _eventLogRepository.LogAsync(eventType, eventLevel, message, null, null, null, applicationId, userId, ct);
        _logger.LogInformation("[Event] {Message}", message);
    }

    public async Task LogAlarmAsync(int mechanismType, int mechanismNumber, int alarmCode, int alarmLevel, string message, CancellationToken ct = default)
    {
        await _alarmLogRepository.RaiseAsync(mechanismType, mechanismNumber, alarmCode, alarmLevel, message, ct);
        _logger.LogWarning("[Alarm] {Message}", message);
    }

    public async Task LogConsumptionAsync(int bunkerNumber, int materialId, decimal weightKg, int? applicationId = null, int? batchNumber = null, CancellationToken ct = default)
    {
        await _consumptionLogRepository.LogAsync(bunkerNumber, materialId, weightKg, applicationId, batchNumber, ct);
        _logger.LogDebug("[Consumption] Bunker {BunkerNumber}: {Weight} kg", bunkerNumber, weightKg);
    }

    public async Task ClearAlarmAsync(long alarmId, CancellationToken ct = default)
    {
        await _alarmLogRepository.ClearAsync(alarmId, ct);
        _logger.LogInformation("Авария {AlarmId} снята", alarmId);
    }

    public async Task AcknowledgeAlarmAsync(long alarmId, int userId, CancellationToken ct = default)
    {
        await _alarmLogRepository.AcknowledgeAsync(alarmId, userId, ct);
        _logger.LogInformation("Авария {AlarmId} подтверждена пользователем {UserId}", alarmId, userId);
    }
}