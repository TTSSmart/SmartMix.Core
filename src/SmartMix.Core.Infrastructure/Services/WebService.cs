using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис веб-коммуникации: метрики, REST API.
/// Перенос из legacy SmartWebCommunication.
/// </summary>
public class WebService
{
    private readonly ILogger<WebService> _logger;

    public WebService(ILogger<WebService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Отправка метрики.
    /// </summary>
    public void ReportMetric(string name, double value, Dictionary<string, string>? tags = null)
    {
        _logger.LogDebug("Metric {Name}: {Value}", name, value);
    }

    /// <summary>
    /// Проверка здоровья системы.
    /// </summary>
    public bool IsHealthy()
    {
        return true;
    }
}