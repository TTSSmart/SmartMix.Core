using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities.Mechanisms;

/// <summary>
/// Источник состояния концевика на PLC
/// </summary>
public enum TrailerSource
{
    Valve = 0,
    Sensor = 1,
    Start = 2,
    Vibration = 3
}

/// <summary>
/// Конфигурация концевика с поддержкой сбора моточасов
/// </summary>
[DataContract]
public class TrailerConfig : ICloneable<TrailerConfig>
{
    [DataMember]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public int Number { get; set; }

    [DataMember]
    public TrailerSource Source { get; set; }

    [DataMember]
    public bool MotoHoursEnabled { get; set; } = true;

    [DataMember]
    public float CurrentMotoHour { get; set; }

    [DataMember]
    public bool Status { get; set; }

    public TrailerConfig Clone() => (TrailerConfig)MemberwiseClone();
}
