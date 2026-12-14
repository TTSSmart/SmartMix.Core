using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities.Mechanisms;

/// <summary>
/// Конфигурация колокола/выгружной воронки
/// </summary>
[DataContract]
public class UnloadingBellConfig : ICloneable<UnloadingBellConfig>
{
    [DataMember]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public int Number { get; set; }

    /// <summary>
    /// Концевик движения влево
    /// </summary>
    [DataMember]
    public TrailerConfig? LeftTrailer { get; set; }

    /// <summary>
    /// Концевик движения вправо
    /// </summary>
    [DataMember]
    public TrailerConfig? RightTrailer { get; set; }

    public UnloadingBellConfig Clone()
    {
        var clone = (UnloadingBellConfig)MemberwiseClone();
        clone.LeftTrailer = LeftTrailer?.Clone();
        clone.RightTrailer = RightTrailer?.Clone();
        return clone;
    }
}
