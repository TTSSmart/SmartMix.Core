using System;
using SmartMix.Core.Application.DTOs;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Application.Mappers;

public static class CarMapper
{
    /// <summary>
    /// Маппинг из API-модели в новую доменную сущность.
    /// </summary>
    public static Car ToDomainNew(this CarApi model)
    {
        if (model == null) throw new ArgumentNullException(nameof(model));

        return new Car(
            carNumber: model.CarNumber ?? string.Empty,
            model: model.Model ?? string.Empty,
            driver: model.Driver ?? string.Empty,
            volume: model.Volume
        );
    }

    /// <summary>
    /// Обновление существующей доменной сущности данными из API-модели.
    /// </summary>
    public static void UpdateDomain(this CarApi model, Car entity)
    {
        if (model == null || entity == null) throw new ArgumentNullException();

        entity.Update(
            carNumber: model.CarNumber ?? string.Empty,
            model: model.Model ?? string.Empty,
            driver: model.Driver ?? string.Empty,
            volume: model.Volume
        );

        // Если в BaseEntity есть свойство OldId, его тоже можно обновить здесь
        // entity.OldId = model.OldId;
    }

    /// <summary>
    /// Маппинг из доменной сущности в DTO для ответа клиенту/WPF.
    /// </summary>
    public static CarDto ToDto(this Car entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        return new CarDto(
            Id: entity.Id,
            Name: entity.Name,
            Model: entity.Model,
            Driver: entity.Driver,
            Volume: entity.Volume,
            OldId: entity.OldId
        );
    }
}