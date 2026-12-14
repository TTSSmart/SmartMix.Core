using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Набор пар калибровки для сенсора с номером Number
/// </summary>
[DataContract]
public class CalibPairsSet : Entity<int>, ICloneable<CalibPairsSet>
{
    [DataMember]
    public int Number { get; set; }

    [DataMember]
    public List<CalibPair> Pairs { get; set; } = new();

    public CalibPairsSet Clone()
    {
        var clone = (CalibPairsSet)MemberwiseClone();
        clone.Pairs = Pairs.Select(p => p.Clone()).ToList();
        return clone;
    }
}
