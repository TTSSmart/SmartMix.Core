using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис интеграции с 1С: импорт/экспорт рецептов, заявок, клиентов.
/// Перенос из legacy BSU.Integration.1c.
/// </summary>
public class IntegrationService
{
    private readonly ILogger<IntegrationService> _logger;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IClientRepository _clientRepository;
    private readonly ICarRepository _carRepository;
    private readonly IApplicationRepository _applicationRepository;

    public IntegrationService(
        ILogger<IntegrationService> logger,
        IRecipeRepository recipeRepository,
        IClientRepository clientRepository,
        ICarRepository carRepository,
        IApplicationRepository applicationRepository)
    {
        _logger = logger;
        _recipeRepository = recipeRepository;
        _clientRepository = clientRepository;
        _carRepository = carRepository;
        _applicationRepository = applicationRepository;
    }

    /// <summary>
    /// Импорт рецепта из 1С.
    /// </summary>
    public async Task<int> ImportRecipeAsync(Recipe recipe, CancellationToken ct = default)
    {
        try
        {
            // Проверка существования по _1CGuid
            if (recipe._1CGuid != Guid.Empty)
            {
                var existing = await _recipeRepository.GetAllAsync(ct);
                var found = existing.FirstOrDefault(r => r._1CGuid == recipe._1CGuid);
                if (found != null)
                {
                    recipe.AssignId(found.Id);
                    await _recipeRepository.UpdateAsync(recipe, ct);
                    await _recipeRepository.SaveComponentsAsync(recipe.Id, recipe.Components, ct);
                    _logger.LogInformation("Рецепт {Name} обновлён из 1С (GUID: {Guid})", recipe.Name, recipe._1CGuid);
                    return recipe.Id;
                }
            }

            var id = await _recipeRepository.CreateAsync(recipe, ct);
            recipe.AssignId(id);
            await _recipeRepository.SaveComponentsAsync(id, recipe.Components, ct);
            _logger.LogInformation("Рецепт {Name} импортирован из 1С (ID: {Id})", recipe.Name, id);
            return id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при импорте рецепта {Name} из 1С", recipe.Name);
            throw;
        }
    }

    /// <summary>
    /// Импорт клиента из 1С.
    /// </summary>
    public async Task<int> ImportClientAsync(Client client, CancellationToken ct = default)
    {
        try
        {
            if (!string.IsNullOrEmpty(client.Code))
            {
                var existing = await _clientRepository.GetByCodeAsync(client.Code, ct);
                if (existing != null)
                {
                    client.AssignId(existing.Id);
                    await _clientRepository.UpdateAsync(client, ct);
                    _logger.LogInformation("Клиент {Name} обновлён из 1С (код: {Code})", client.Name, client.Code);
                    return client.Id;
                }
            }

            var id = await _clientRepository.CreateAsync(client, ct);
            _logger.LogInformation("Клиент {Name} импортирован из 1С (ID: {Id})", client.Name, id);
            return id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при импорте клиента {Name} из 1С", client.Name);
            throw;
        }
    }

    /// <summary>
    /// Импорт автомобиля из 1С.
    /// </summary>
    public async Task<int> ImportCarAsync(Car car, CancellationToken ct = default)
    {
        try
        {
            var id = await _carRepository.CreateAsync(car, ct);
            _logger.LogInformation("Автомобиль {Number} импортирован из 1С (ID: {Id})", car.Number, id);
            return id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при импорте автомобиля {Number} из 1С", car.Number);
            throw;
        }
    }
}