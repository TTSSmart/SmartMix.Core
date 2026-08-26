using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Моточасы механизма
/// </summary>
[DataContract]
public class MotoHours : Entity<int>, ICloneable<MotoHours>
{
    [DataMember]
    public MechanicsType MechanismType { get; set; }

    [DataMember]
    public int MechanismNumber { get; set; }

    [DataMember]
    public TimeSpan TotalHours { get; set; } = TimeSpan.Zero;

    [DataMember]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    [DataMember]
    public List<MotoHourComponent> Components { get; set; } = new();

    public MotoHours Clone()
    {
        var clone = (MotoHours)MemberwiseClone();
        clone.Components = Components.Select(c => c.Clone()).ToList();
        return clone;
    }
}

/// <summary>
/// Компонент моточасов
/// </summary>
[DataContract]
public class MotoHourComponent : ICloneable<MotoHourComponent>
{
    [DataMember]
    public MotoHoursType Type { get; set; }

    [DataMember]
    public TimeSpan Hours { get; set; } = TimeSpan.Zero;

    public MotoHourComponent Clone() => (MotoHourComponent)MemberwiseClone();
}

/// <summary>
/// Элемент для отчета по моточасам
/// </summary>
[DataContract]
public class MotoHourReportItem : ICloneable<MotoHourReportItem>
{
    [DataMember]
    public MechanicsType MechanismType { get; set; }

    [DataMember]
    public int MechanismNumber { get; set; }

    [DataMember]
    public TimeSpan Hours { get; set; }

    [DataMember]
    public DateTime RecordedAt { get; set; }

    public MotoHourReportItem Clone() => (MotoHourReportItem)MemberwiseClone();
}

/// <summary>
/// Отчет по моточасам
/// </summary>
[DataContract]
public class MotoHoursReport : ICloneable<MotoHoursReport>
{
    [DataMember]
    public DateTime From { get; set; }

    [DataMember]
    public DateTime To { get; set; }

    [DataMember]
    public Dictionary<int, Dictionary<int, TimeSpan>> MechanismHours { get; set; } = new();

    public MotoHoursReport Clone()
    {
        var clone = (MotoHoursReport)MemberwiseClone();
        clone.MechanismHours = MechanismHours.ToDictionary(
            k => k.Key,
            v => v.Value.ToDictionary(k2 => k2.Key, v2 => v2.Value));
        return clone;
    }
}