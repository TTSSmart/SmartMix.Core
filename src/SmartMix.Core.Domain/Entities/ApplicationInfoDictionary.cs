using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Информация по заявке у механизмов, по номеру механизма
/// </summary>
[DataContract]
public class ApplicationInfoDictionary : ICloneable<ApplicationInfoDictionary>
{
    [DataMember]
    public Dictionary<int, ApplicationInfoToMechanics> Items { get; set; } = new();

    public ApplicationInfoDictionary Clone()
    {
        var clone = (ApplicationInfoDictionary)MemberwiseClone();
        clone.Items = Items.ToDictionary(kv => kv.Key, kv => kv.Value.Clone());
        return clone;
    }
}
