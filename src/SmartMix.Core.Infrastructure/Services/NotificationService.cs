using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис уведомлений: отправка уведомлений (логирование + опционально Telegram).
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public async Task SendAlarmAsync(AlarmNotification notification, CancellationToken ct = default)
    {
        _logger.LogWarning("[Alarm] {Message} (Mechanism: {Type}/{Number}, Code: {Code})",
            notification.Message, notification.MechanismType, notification.MechanismNumber, notification.AlarmCode);
        await Task.CompletedTask;
    }

    public async Task SendInfoAsync(InfoNotification notification, CancellationToken ct = default)
    {
        _logger.LogInformation("[Info] {Title}: {Message}", notification.Title, notification.Message);
        await Task.CompletedTask;
    }

    public async Task SendTelegramAsync(string message, CancellationToken ct = default)
    {
        _logger.LogDebug("[Telegram] {Message}", message);
        await Task.CompletedTask;
    }
}