using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

using SmartMix.Core.Domain.Enums.Consistences;

/// <summary>
/// Консистенция (пластичность)
/// </summary>
[DataContract]
public class Consistency : Entity<int>, ICloneable<Consistency>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public ConsistencyType Type { get; set; }

    [DataMember]
    public ConsistencyDisplay Display { get; set; }

    [DataMember]
    public int MinValue { get; set; }

    [DataMember]
    public int MaxValue { get; set; }

    [DataMember]
    public int TargetValue { get; set; }

    public Consistency Clone() => (Consistency)MemberwiseClone();
}

/// <summary>
/// Заголовок таблицы консистенций
/// </summary>
[DataContract]
public class HeaderConsistency : Entity<int>, ICloneable<HeaderConsistency>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public int MixerNumber { get; set; }

    [DataMember]
    public List<RowConsistency> Rows { get; set; } = new();

    public HeaderConsistency Clone()
    {
        var clone = (HeaderConsistency)MemberwiseClone();
        clone.Rows = Rows.Select(r => r.Clone()).ToList();
        return clone;
    }
}

[DataContract]
public class RowConsistency : ICloneable<RowConsistency>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    public int HeaderId { get; set; }

    [DataMember]
    public int MixerNumber { get; set; }

    [DataMember]
    public int Value { get; set; }

    [DataMember]
    public int MinValue { get; set; }

    [DataMember]
    public int MaxValue { get; set; }

    [DataMember]
    public ConsistencyDisplay Display { get; set; }

    public RowConsistency Clone() => (RowConsistency)MemberwiseClone();
}

[DataContract]
public class TypeConsistency : ICloneable<TypeConsistency>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public ConsistencyType Type { get; set; }

    public TypeConsistency Clone() => (TypeConsistency)MemberwiseClone();
}

[DataContract]
public class BorderConsistency : ICloneable<BorderConsistency>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    public int HeaderId { get; set; }

    [DataMember]
    public int MinValue { get; set; }

    [DataMember]
    public int MaxValue { get; set; }

    [DataMember]
    public ConsistencyDisplay Display { get; set; }

    public BorderConsistency Clone() => (BorderConsistency)MemberwiseClone();
}

[DataContract]
public class ReportsInfoBatchConsistency : ICloneable<ReportsInfoBatchConsistency>
{
    [DataMember]
    public int BatchNumber { get; set; }

    [DataMember]
    public int ConsistencyValue { get; set; }

    [DataMember]
    public ConsistencyDisplay Display { get; set; }

    [DataMember]
    public bool IsWithinNorm { get; set; }

    public ReportsInfoBatchConsistency Clone() => (ReportsInfoBatchConsistency)MemberwiseClone();
}

[DataContract]
public class MixerWattmeter : ICloneable<MixerWattmeter>
{
    [DataMember]
    public int MixerNumber { get; set; }

    [DataMember]
    public decimal CurrentPower { get; set; }

    [DataMember]
    public decimal MaxPower { get; set; }

    [DataMember]
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public MixerWattmeter Clone() => (MixerWattmeter)MemberwiseClone();
}
