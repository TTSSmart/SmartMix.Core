using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Базовое событие
/// </summary>
[DataContract]
public class Event : Entity<int>, ICloneable<Event>
{
    [DataMember]
    public EventLevel Level { get; set; } = EventLevel.Info;

    [DataMember]
    [MaxLength(100)]
    public string EventType { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    [DataMember]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [DataMember]
    public int? UserId { get; set; }

    [DataMember]
    public int? ApplicationId { get; set; }

    [DataMember]
    public int? MechanismType { get; set; }

    [DataMember]
    public int? MechanismNumber { get; set; }

    public Event Clone() => (Event)MemberwiseClone();
}

/// <summary>
/// Тип события
/// </summary>
[DataContract]
public class EventType : Entity<int>, ICloneable<EventType>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;

    [DataMember]
    public EventLevel DefaultLevel { get; set; } = EventLevel.Info;

    [DataMember]
    public bool IsActive { get; set; } = true;

    public EventType Clone() => (EventType)MemberwiseClone();
}

/// <summary>
/// Полное событие с деталями
/// </summary>
[DataContract]
public class FullEvent : Event, ICloneable<FullEvent>
{
    [DataMember]
    [MaxLength(2000)]
    public string Details { get; set; } = string.Empty;

    [DataMember]
    public int? ApplicationId { get; set; }

    [DataMember]
    public int? MixerNumber { get; set; }

    [DataMember]
    public int? BatchNumber { get; set; }

    [DataMember]
    public Dictionary<string, object> AdditionalData { get; set; } = new();

    public new FullEvent Clone()
    {
        var clone = (FullEvent)MemberwiseClone();
        clone.AdditionalData = new Dictionary<string, object>(AdditionalData);
        return clone;
    }
}