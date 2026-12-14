using Microsoft.Extensions.Logging;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис серийных номеров: генерация и проверка.
/// Перенос из legacy SerialNumber.SerialNumberHandler.
/// </summary>
public class SerialNumberService
{
    private readonly ILogger<SerialNumberService> _logger;

    public SerialNumberService(ILogger<SerialNumberService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Генерация серийного номера.
    /// </summary>
    public string GenerateSerialNumber(string prefix, int sequence)
    {
        return $"{prefix}-{sequence:D6}";
    }

    /// <summary>
    /// Проверка серийного номера.
    /// </summary>
    public bool ValidateSerialNumber(string serialNumber)
    {
        return !string.IsNullOrWhiteSpace(serialNumber);
    }
}