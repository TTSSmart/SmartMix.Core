using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Базовый объект с Id и Name
/// </summary>
[DataContract]
public class BaseInfo : ICloneable<BaseInfo>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public int OldId { get; set; }

    public BaseInfo Clone() => (BaseInfo)MemberwiseClone();
}

/// <summary>
/// Базовый объект с Id, Name и OldId
/// </summary>
[DataContract]
public class BaseObject : BaseInfo, ICloneable<BaseObject>
{
    [DataMember]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [DataMember]
    public DateTime? UpdatedAt { get; set; }

    public new BaseObject Clone()
    {
        var clone = (BaseObject)MemberwiseClone();
        return clone;
    }
}

/// <summary>
/// Бизнес-объект с полной информацией
/// </summary>
[DataContract]
public class BusinessObject : BaseObject, ICloneable<BusinessObject>
{
    [DataMember]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public bool IsActive { get; set; } = true;

    [DataMember]
    public int SortOrder { get; set; }

    public new BusinessObject Clone()
    {
        var clone = (BusinessObject)MemberwiseClone();
        return clone;
    }
}

/// <summary>
/// Базовое событие для Domain Events
/// </summary>
[DataContract]
public class BaseEvent : ICloneable<BaseEvent>
{
    [DataMember]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [DataMember]
    public Guid EventId { get; set; } = Guid.NewGuid();

    public BaseEvent Clone() => (BaseEvent)MemberwiseClone();
}

/// <summary>
/// Расширения для доменных сущностей
/// </summary>
public static class DomainExtensions
{
    public static MaterialWeight ToMaterialWeight(this decimal kg) => MaterialWeight.FromKg(kg);
    public static MaterialWeight ToMaterialWeight(this float kg) => MaterialWeight.FromKg((decimal)kg);
    public static Moisture ToMoisture(this decimal percent) => Moisture.FromPercent(percent);
    public static Moisture ToMoisture(this float percent) => Moisture.FromPercent((decimal)percent);
    public static Temperature ToTemperature(this decimal celsius) => Temperature.FromCelsius(celsius);
    public static Temperature ToTemperature(this float celsius) => Temperature.FromCelsius((decimal)celsius);
    public static Volume ToVolume(this decimal m3) => Volume.FromCubicMeters(m3);
    public static Volume ToVolume(this float m3) => Volume.FromCubicMeters((decimal)m3);
    public static MaterialId ToMaterialId(this int id) => new MaterialId { Value = id };
    public static RecipeId ToRecipeId(this int id) => new RecipeId { Value = id };
    public static BunkerNumber ToBunkerNumber(this byte num) => BunkerNumber.From(num);
    public static MixerNumber ToMixerNumber(this byte num) => MixerNumber.From(num);

    public static decimal ToKg(this MaterialWeight weight) => weight.Kilograms;
    public static decimal ToPercent(this Moisture moisture) => moisture.Percent;
    public static decimal ToCelsius(this Temperature temp) => temp.Celsius;
    public static decimal ToCubicMeters(this Volume vol) => vol.CubicMeters;
}
