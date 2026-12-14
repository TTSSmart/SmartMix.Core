using System;

namespace SmartMix.Core.Domain.Events;

using SmartMix.Core.Domain.Services;
using SmartMix.Core.Domain.ValueObjects;

/// <summary>
/// Базовый интерфейс доменного события
/// </summary>
public interface IDomainEvent
{
    DateTime Timestamp { get; }
    Guid EventId { get; }
}

public abstract record DomainEvent : IDomainEvent
{
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public Guid EventId { get; init; } = Guid.NewGuid();
}

/// <summary>
/// События батчинга
/// </summary>
public record BatchStartedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int MixerNumber { get; init; }
    public int RecipeId { get; init; }
    public int BatchNumber { get; init; }
}

public record MaterialDosingStartedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int MixerNumber { get; init; }
    public int MaterialId { get; init; }
    public MaterialWeight TargetWeight { get; init; }
}

public record MaterialDosingCompletedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int MixerNumber { get; init; }
    public int MaterialId { get; init; }
    public MaterialWeight TargetWeight { get; init; }
    public MaterialWeight ActualWeight { get; init; }
}

public record MixingStartedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int MixerNumber { get; init; }
    public TimeSpan MixTime { get; init; }
}

public record BatchCompletedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int MixerNumber { get; init; }
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public TimeSpan Duration { get; init; }
}

public record OverdoseDetectedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int MixerNumber { get; init; }
    public int MaterialId { get; init; }
    public MaterialWeight TargetWeight { get; init; }
    public MaterialWeight ActualWeight { get; init; }
    public MaterialWeight Excess { get; init; }
}

/// <summary>
/// События потребления
/// </summary>
public record MaterialConsumedEvent : DomainEvent
{
    public int BunkerNumber { get; init; }
    public int MaterialId { get; init; }
    public MaterialWeight Weight { get; init; }
    public int ApplicationId { get; init; }
    public int BatchNumber { get; init; }
    public MaterialWeight TotalMaterialConsumed { get; init; }
    public MaterialWeight TotalBunkerConsumed { get; init; }
}

public record ConsumptionCountersResetEvent : DomainEvent
{
}

/// <summary>
/// События алармов
/// </summary>
public record AlarmRaisedEvent : DomainEvent
{
    public int MechanismType { get; init; }
    public int MechanismNumber { get; init; }
    public AlarmInfo Alarm { get; init; } = null!;
}

public record AlarmClearedEvent : DomainEvent
{
    public int MechanismType { get; init; }
    public int MechanismNumber { get; init; }
    public int AlarmCode { get; init; }
    public TimeSpan Duration { get; init; }
}

public record AlarmAcknowledgedEvent : DomainEvent
{
    public int MechanismKey { get; init; }
    public int AlarmCode { get; init; }
    public int UserId { get; init; }
}

/// <summary>
/// События рецептов
/// </summary>
public record RecipeCreatedEvent : DomainEvent
{
    public int RecipeId { get; init; }
    public string RecipeName { get; init; } = string.Empty;
    public int CreatedBy { get; init; }
}

public record RecipeUpdatedEvent : DomainEvent
{
    public int RecipeId { get; init; }
    public string RecipeName { get; init; } = string.Empty;
    public int UpdatedBy { get; init; }
    public Dictionary<string, object> Changes { get; init; } = new();
}

public record RecipeDeletedEvent : DomainEvent
{
    public int RecipeId { get; init; }
    public int DeletedBy { get; init; }
}

/// <summary>
/// События бункеров
/// </summary>
public record BunkerComponentChangedEvent : DomainEvent
{
    public int BunkerNumber { get; init; }
    public int OldMaterialId { get; init; }
    public int NewMaterialId { get; init; }
    public int ChangedBy { get; init; }
}

public record BunkerStateChangedEvent : DomainEvent
{
    public int BunkerNumber { get; init; }
    public bool IsActive { get; init; }
    public int ChangedBy { get; init; }
}

/// <summary>
/// События пользователей
/// </summary>
public record UserLoggedInEvent : DomainEvent
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string IpAddress { get; init; } = string.Empty;
}

public record UserLoggedOutEvent : DomainEvent
{
    public int UserId { get; init; }
    public string Username { get; init; } = string.Empty;
}

public record UserPermissionChangedEvent : DomainEvent
{
    public int UserId { get; init; }
    public string Permission { get; init; } = string.Empty;
    public bool Granted { get; init; }
    public int ChangedBy { get; init; }
}

/// <summary>
/// События ПЛК
/// </summary>
public record PlcConnectionLostEvent : DomainEvent
{
    public string PlcAddress { get; init; } = string.Empty;
    public int LineNumber { get; init; }
}

public record PlcConnectionRestoredEvent : DomainEvent
{
    public string PlcAddress { get; init; } = string.Empty;
    public int LineNumber { get; init; }
}

public record PlcRegistersUpdatedEvent : DomainEvent
{
    public string PlcAddress { get; init; } = string.Empty;
    public int RegisterCount { get; init; }
}

/// <summary>
/// События заявок
/// </summary>
public record ApplicationCreatedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int CreatedBy { get; init; }
}

public record ApplicationStartedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int MixerNumber { get; init; }
    public int StartedBy { get; init; }
}

public record ApplicationCompletedEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public bool Success { get; init; }
    public TimeSpan Duration { get; init; }
}

public record ApplicationCancelledEvent : DomainEvent
{
    public int ApplicationId { get; init; }
    public int CancelledBy { get; init; }
    public string Reason { get; init; } = string.Empty;
}
