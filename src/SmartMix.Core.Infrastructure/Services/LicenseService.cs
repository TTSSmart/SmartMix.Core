using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис лицензий: проверка и активация.
/// </summary>
public class LicenseService : ILicenseService
{
    private readonly ILogger<LicenseService> _logger;
    private readonly ILicenseRepository _licenseRepository;

    public LicenseService(ILogger<LicenseService> logger, ILicenseRepository licenseRepository)
    {
        _logger = logger;
        _licenseRepository = licenseRepository;
    }

    public async Task<LicenseValidationResult> ValidateAsync(string serialNumber, string hardwareId, CancellationToken ct = default)
    {
        try
        {
            var license = await _licenseRepository.GetCurrentAsync(ct);
            if (license == null)
            {
                return new LicenseValidationResult(false, null, "Лицензия не найдена");
            }

            if (!license.IsActive)
            {
                return new LicenseValidationResult(false, license, "Лицензия не активна");
            }

            if (license.EndDate < DateTime.UtcNow)
            {
                return new LicenseValidationResult(false, license, "Лицензия истекла");
            }

            _logger.LogInformation("Лицензия валидна: {SerialNumber}", serialNumber);
            return new LicenseValidationResult(true, license, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке лицензии");
            return new LicenseValidationResult(false, null, ex.Message);
        }
    }

    public async Task<LicenseInfo?> GetCurrentLicenseAsync(CancellationToken ct = default)
    {
        var license = await _licenseRepository.GetCurrentAsync(ct);
        return license;
    }

    public async Task<bool> ActivateAsync(string serialNumber, CancellationToken ct = default)
    {
        _logger.LogInformation("Активация лицензии: {SerialNumber}", serialNumber);
        return true;
    }

    public async Task DeactivateAsync(CancellationToken ct = default)
    {
        await _licenseRepository.DeactivateAsync(ct);
        _logger.LogInformation("Лицензия деактивирована");
    }
}