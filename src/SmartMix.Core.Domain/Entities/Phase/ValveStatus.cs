using SmartMix.Core.Domain.Enums;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities.Phase;

/// <summary>
/// Состояние затвора на момент смены статуса. Id — идентификатор затвора, Name — его наименование.
/// Имя совпадает с enum <see cref="Enums.ValveStatus"/>; класс в отдельном namespace, чтобы не перекрывать enum в Entities.Mechanisms.
/// </summary>
[DataContract]
public class ValveStatus : Entity<int>, ICloneable<ValveStatus>
{
    [DataMember(IsRequired = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Дата и время смены состояния затвора.</summary>
    [DataMember]
    public DateTime DateTime { get; set; }

    /// <summary>Состояние затвора.</summary>
    [DataMember]
    public GateStatus Status { get; set; }

    public override ValveStatus Clone() => (ValveStatus)MemberwiseClone();
}
