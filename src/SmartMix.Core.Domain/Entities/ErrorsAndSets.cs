using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Ошибка
/// </summary>
[DataContract]
public class Error : Entity<int>, ICloneable<Error>
{
    [DataMember]
    public int Code { get; set; }

    [DataMember]
    [Required, MaxLength(200)]
    public string Message { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public EventLevel Level { get; set; } = EventLevel.Critical;

    [DataMember]
    public bool IsActive { get; set; } = true;

    public Error Clone() => (Error)MemberwiseClone();
}

/// <summary>
/// Словарь ошибок механизмов
/// </summary>
[DataContract]
public class MechanicErrorDictionary : ICloneable<MechanicErrorDictionary>
{
    [DataMember]
    public int MechanicType { get; set; }

    [DataMember]
    public int MechanicNumber { get; set; }

    [DataMember]
    public int ErrorCode { get; set; }

    [DataMember]
    [MaxLength(200)]
    public string Message { get; set; } = string.Empty;

    [DataMember]
    public EventLevel Level { get; set; } = EventLevel.Critical;

    public MechanicErrorDictionary Clone() => (MechanicErrorDictionary)MemberwiseClone();
}

/// <summary>
/// Набор (набор компонентов/материалов)
/// </summary>
[DataContract]
public class Set : Entity<int>, ICloneable<Set>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public List<SetItem> Items { get; set; } = new();

    public Set Clone()
    {
        var clone = (Set)MemberwiseClone();
        clone.Items = Items.Select(i => i.Clone()).ToList();
        return clone;
    }
}

[DataContract]
public class SetItem : ICloneable<SetItem>
{
    [DataMember]
    public MaterialId MaterialId { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public MaterialWeight Weight { get; set; }

    [DataMember]
    public int Quantity { get; set; } = 1;

    public SetItem Clone() => (SetItem)MemberwiseClone();
}

/// <summary>
/// Поставщик
/// </summary>
[DataContract]
public class Supplier : Entity<int>, ICloneable<Supplier>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(20)]
    public string INN { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(255)]
    public string Address { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string Phone { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string ContactPerson { get; set; } = string.Empty;

    [DataMember]
    public bool IsActive { get; set; } = true;

    public Supplier Clone() => (Supplier)MemberwiseClone();
}

/// <summary>
/// Тип компонента (legacy)
/// </summary>
[DataContract]
public class TypeComp : Entity<int>, ICloneable<TypeComp>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [DataMember]
    public ComponentType Type { get; set; }

    [DataMember]
    public bool IsActive { get; set; } = true;

    public TypeComp Clone() => (TypeComp)MemberwiseClone();
}
