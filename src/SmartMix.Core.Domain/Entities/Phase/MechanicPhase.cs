using SmartMix.Core.Domain.Enums;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Состояние работы механизма (фаза) на момент смены статуса.
/// </summary>
[DataContract]
public class MechanicPhase : ICloneable<MechanicPhase>
{
    /// <summary>Тип механизма (legacy: Mechanic.MechanicType).</summary>
    [DataMember(IsRequired = true)]
    public MechanicsType MechanicType { get; set; }

    /// <summary>Номер механизма (legacy: Mechanic.Number).</summary>
    [DataMember(IsRequired = true)]
    public int MechanicNumber { get; set; }

    /// <summary>Номер заявки.</summary>
    [DataMember(IsRequired = true)]
    public int AppNumber { get; set; }

    /// <summary>Номер замеса.</summary>
    [DataMember(IsRequired = true)]
    public int BatchNumber { get; set; }

    /// <summary>Числовой статус механизма типа MixerStatus, SkipStatus, DoserStatus.</summary>
    [DataMember]
    public int Phase { get; set; }

    /// <summary>Дата и время смены статуса механизма.</summary>
    [DataMember]
    public DateTime DateTime { get; set; }

    public MechanicPhase Clone() => (MechanicPhase)MemberwiseClone();
}
