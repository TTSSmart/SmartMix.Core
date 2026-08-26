using System;
using SmartMix.Core.Application.DTOs;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Application.Mappers;

public static class ClientMapper
{
    /// <summary>
    /// Маппинг из API-модели в новую доменную сущность.
    /// </summary>
    public static Client ToDomainNew(this ClientApi model)
    {
        if (model == null) throw new ArgumentNullException(nameof(model));

        return new Client(
            name: model.Name ?? string.Empty,
            address: model.Address ?? string.Empty
        );
    }

    /// <summary>
    /// Обновление существующей доменной сущности данными из API-модели.
    /// </summary>
    public static void UpdateDomain(this ClientApi model, Client entity)
    {
        if (model == null || entity == null) throw new ArgumentNullException();

        entity.Update(
            name: model.Name ?? string.Empty,
            address: model.Address ?? string.Empty
        );
    }

    /// <summary>
    /// Маппинг из доменной сущности в DTO для ответа клиенту/WPF.
    /// </summary>
    public static ClientDto ToDto(this Client entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        return new ClientDto(
            Id: entity.Id,
            Name: entity.Name,
            Address: entity.Address,
            OldId: entity.OldId
        );
    }
}