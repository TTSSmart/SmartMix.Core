using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities.Mechanisms;

/// <summary>
/// Конфигурация расходомера, например на смесителе
/// </summary>
[DataContract]
public class FlowmeterConfig : ICloneable<FlowmeterConfig>
{
    /// <summary>
    /// Номер затвора, работающего с расходомером
    /// </summary>
    [DataMember]
    public int ValveNumber { get; set; }

    /// <summary>
    /// Номер связанного с расходомером бункера (при наличии), через который идёт долив воды в смеситель.
    /// Используется для учета материала в авто/ручном режимах.
    /// </summary>
    [DataMember]
    public int BunkerNumber { get; set; }

    public FlowmeterConfig Clone() => (FlowmeterConfig)MemberwiseClone();
}

/// <summary>
/// Конфигурация датчика влажности с таблицами калибровки
/// </summary>
[DataContract]
public class HumiditySensorConfig : ICloneable<HumiditySensorConfig>
{
    /// <summary>
    /// Номер таблицы калибровки
    /// </summary>
    [DataMember]
    public int CalibTableNumber { get; set; }

    public HumiditySensorConfig Clone() => (HumiditySensorConfig)MemberwiseClone();
}
