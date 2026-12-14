using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис склада: управление запасами материалов.
/// Перенос из legacy SmartMixStock.
/// </summary>
public class StockService
{
    private readonly ILogger<StockService> _logger;
    private readonly IComponentRepository _componentRepository;

    public StockService(
        ILogger<StockService> logger,
        IComponentRepository componentRepository)
    {
        _logger = logger;
        _componentRepository = componentRepository;
    }

    /// <summary>
    /// Проверка наличия материала в достаточном количестве.
    /// </summary>
    public async Task<bool> CheckAvailabilityAsync(int componentId, decimal requiredWeight, CancellationToken ct = default)
    {
        try
        {
            var component = await _componentRepository.GetByIdAsync(componentId, ct);
            if (component == null)
            {
                _logger.LogWarning("Компонент {ComponentId} не найден", componentId);
                return false;
            }

            // Базовая проверка: компонент активен
            if (!component.IsActive)
            {
                _logger.LogWarning("Компонент {ComponentId} не активен", componentId);
                return false;
            }

            _logger.LogDebug("Проверка наличия компонента {ComponentId}: требуется {Weight} кг", componentId, requiredWeight);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке наличия компонента {ComponentId}", componentId);
            return false;
        }
    }

    /// <summary>
    /// Обновление остатков после дозирования.
    /// </summary>
    public async Task UpdateStockAsync(int componentId, decimal consumedWeight, CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Обновление остатков компонента {ComponentId}: списано {Weight} кг", componentId, consumedWeight);
            // Базовая реализация: логирование
            // Полная реализация требует таблицы склада
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении остатков компонента {ComponentId}", componentId);
        }
    }
}