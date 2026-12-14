using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Пара калибровки (сырое значение -> физическое)
/// </summary>
[DataContract]
public class CalibPair : Entity<int>, ICloneable<CalibPair>
{
    [DataMember]
    [Required]
    public int RawValue { get; set; }

    [DataMember]
    [Required]
    public decimal PhysicalValue { get; set; }

    [DataMember]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public CalibPair Clone() => (CalibPair)MemberwiseClone();

    public override string ToString() => $"{RawValue} -> {PhysicalValue:F3}";
}

/// <summary>
/// Маппинг старых ID структуры заявки на новые (для миграции)
/// </summary>
[DataContract]
public class ApplicationStructureOldIdSet : Entity<int>, ICloneable<ApplicationStructureOldIdSet>
{
    [DataMember]
    public int OldRecipeId { get; set; }

    [DataMember]
    public int NewRecipeId { get; set; }

    [DataMember]
    public Dictionary<int, int> OldToNewComponentIds { get; set; } = new();

    [DataMember]
    public Dictionary<int, int> OldToNewLayerIds { get; set; } = new();

    public ApplicationStructureOldIdSet Clone()
    {
        var clone = (ApplicationStructureOldIdSet)MemberwiseClone();
        clone.OldToNewComponentIds = new Dictionary<int, int>(OldToNewComponentIds);
        clone.OldToNewLayerIds = new Dictionary<int, int>(OldToNewLayerIds);
        return clone;
    }
}

/// <summary>
/// Объем заявки с разбивкой по материалам
/// </summary>
[DataContract]
public class ApplicationVolume : Entity<int>, ICloneable<ApplicationVolume>
{
    [DataMember]
    public RecipeId RecipeId { get; set; } = RecipeId.Empty;

    [DataMember]
    public Volume TotalVolume { get; set; } = Volume.Zero;

    [DataMember]
    public List<MaterialVolume> MaterialVolumes { get; set; } = new();

    [DataMember]
    public Volume WaterVolume { get; set; } = Volume.Zero;

    [DataMember]
    public Volume CementVolume { get; set; } = Volume.Zero;

    [DataMember]
    public Volume AggregateVolume { get; set; } = Volume.Zero;

    [DataMember]
    public Volume AdditiveVolume { get; set; } = Volume.Zero;

    [DataMember(IsRequired = true)]
    public int MixerNumber { get; set; }

    [DataMember(IsRequired = true)]
    public float VolumeBatch { get; set; }

    [DataMember(IsRequired = true)]
    public bool LastBatchFlagVolume { get; set; }

    public ApplicationVolume Clone()
    {
        var clone = (ApplicationVolume)MemberwiseClone();
        clone.MaterialVolumes = MaterialVolumes.Select(m => m.Clone()).ToList();
        return clone;
    }
}

[DataContract]
public class MaterialVolume : ICloneable<MaterialVolume>
{
    [DataMember]
    public MaterialId MaterialId { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public Volume Volume { get; set; }

    [DataMember]
    public MaterialWeight Weight { get; set; }

    [DataMember]
    public Moisture Moisture { get; set; } = Moisture.Zero;

    [DataMember]
    public decimal Percentage { get; set; }

    public MaterialVolume Clone() => (MaterialVolume)MemberwiseClone();
}