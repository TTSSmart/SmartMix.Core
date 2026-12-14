using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Тип элемента моточасов (справочник).
/// </summary>
[DataContract]
public class TypeElementMotoHour : Entity<int>, ICloneable<TypeElementMotoHour>
{
    [DataMember(IsRequired = true)]
    public string Name { get; set; } = string.Empty;

    public override TypeElementMotoHour Clone() => (TypeElementMotoHour)MemberwiseClone();
}

/// <summary>
/// Марка элемента моточасов (справочник).
/// </summary>
[DataContract]
public class MarkElement : Entity<int>, ICloneable<MarkElement>
{
    [DataMember(IsRequired = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Тип элемента (legacy: int, предположительно ссылка на TypeElementMotoHour.Id).</summary>
    [DataMember(IsRequired = true)]
    public int Type { get; set; }

    public override MarkElement Clone() => (MarkElement)MemberwiseClone();
}
