using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис настроек: чтение/запись конфигурации.
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly ILogger<SettingsService> _logger;
    private readonly ISettingsRepository _settingsRepository;

    public SettingsService(ILogger<SettingsService> logger, ISettingsRepository settingsRepository)
    {
        _logger = logger;
        _settingsRepository = settingsRepository;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        var value = await _settingsRepository.GetAsync(key, 1, ct);
        if (value == null) return null;
        return System.Text.Json.JsonSerializer.Deserialize<T>(value);
    }

    public async Task SetAsync<T>(string key, T value, CancellationToken ct = default) where T : class
    {
        var json = System.Text.Json.JsonSerializer.Serialize(value);
        await _settingsRepository.SetAsync(key, json, 1, ct);
    }

    public async Task<LineConfiguration> GetLineConfigurationAsync(int lineNumber, CancellationToken ct = default)
    {
        _logger.LogDebug("Загрузка конфигурации линии {LineNumber}", lineNumber);
        return new LineConfiguration(lineNumber, $"Line {lineNumber}", PlcEndpoint.Empty, new DatabaseConfig("", 100), new Dictionary<string, object>());
    }
}