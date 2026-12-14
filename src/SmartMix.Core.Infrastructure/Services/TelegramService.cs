using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис Telegram: отправка уведомлений через Telegram-бот.
/// Перенос из legacy Telegram.
/// </summary>
public class TelegramService : INotificationService
{
    private readonly ILogger<TelegramService> _logger;
    private readonly string _botToken;
    private readonly string _chatId;

    public TelegramService(ILogger<TelegramService> logger, string botToken, string chatId)
    {
        _logger = logger;
        _botToken = botToken;
        _chatId = chatId;
    }

    public async Task SendAlarmAsync(AlarmNotification notification, CancellationToken ct = default)
    {
        var message = $"⚠️ Авария: {notification.Message}\nМеханизм: {notification.MechanismType}/{notification.MechanismNumber}\nКод: {notification.AlarmCode}\nВремя: {notification.Timestamp}";
        await SendTelegramAsync(message, ct);
    }

    public async Task SendInfoAsync(InfoNotification notification, CancellationToken ct = default)
    {
        var message = $"ℹ️ {notification.Title}: {notification.Message}\nВремя: {notification.Timestamp}";
        await SendTelegramAsync(message, ct);
    }

    public async Task SendTelegramAsync(string message, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrEmpty(_botToken) || string.IsNullOrEmpty(_chatId))
            {
                _logger.LogWarning("Telegram не настроен: отсутствует токен или chat_id");
                return;
            }

            using var client = new HttpClient();
            var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "chat_id", _chatId },
                { "text", message }
            });

            var response = await client.PostAsync(url, content, ct);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug("Сообщение отправлено в Telegram");
            }
            else
            {
                _logger.LogWarning("Ошибка отправки в Telegram: {StatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при отправке сообщения в Telegram");
        }
    }
}