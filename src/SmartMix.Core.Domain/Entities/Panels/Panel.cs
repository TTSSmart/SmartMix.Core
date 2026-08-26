using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Панель оператора
/// </summary>
[DataContract]
public class Panel : Entity<int>, ICloneable<Panel>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public int LineNumber { get; set; }

    [DataMember]
    public int Address { get; set; }

    [DataMember]
    public bool IsEnabled { get; set; } = true;

    [DataMember]
    public List<PanelElement> Elements { get; set; } = new();

    public Panel Clone()
    {
        var clone = (Panel)MemberwiseClone();
        clone.Elements = Elements.Select(e => e.Clone()).ToList();
        return clone;
    }
}

/// <summary>
/// Элемент панели
/// </summary>
[DataContract]
public class PanelElement : ICloneable<PanelElement>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public int RegisterAddress { get; set; }

    [DataMember]
    public int RegisterType { get; set; } // 0=Bool, 1=Int, 2=Float, etc.

    [DataMember]
    public int X { get; set; }

    [DataMember]
    public int Y { get; set; }

    [DataMember]
    public int Width { get; set; }

    [DataMember]
    public int Height { get; set; }

    [DataMember]
    public bool IsVisible { get; set; } = true;

    public PanelElement Clone() => (PanelElement)MemberwiseClone();
}