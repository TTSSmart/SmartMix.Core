using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Автосигнал на смесителе
/// </summary>
[DataContract]
public class AutoStartSignal : Entity<int>, ICloneable<AutoStartSignal>
{
    [DataMember]
    public int MixerNumber { get; set; }

    [DataMember]
    public WorkType WorkType { get; set; }

    [DataMember]
    public Volume? Volume { get; set; }

    [DataMember]
    public RecipeId RecipeId { get; set; } = RecipeId.Empty;

    [DataMember]
    public string RecipeName { get; set; } = string.Empty;

    [DataMember]
    public int SignalType { get; set; }

    [DataMember]
    public bool IsActive { get; set; }

    [DataMember]
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    public AutoStartSignal Clone() => (AutoStartSignal)MemberwiseClone();
}

/// <summary>
/// Информация для автозапуска механики
/// </summary>
[DataContract]
public class ApplicationInfoToMechanics : ICloneable<ApplicationInfoToMechanics>
{
    [DataMember]
    public int MixerNumber { get; set; }

    [DataMember]
    public int ApplicationId { get; set; }

    [DataMember]
    public Volume Volume { get; set; }

    [DataMember]
    public RecipeId RecipeId { get; set; } = RecipeId.Empty;

    [DataMember]
    public Recipe? Recipe { get; set; }

    [DataMember]
    public bool IsSpeedApp { get; set; }

    [DataMember]
    public bool TrainMode { get; set; }

    [DataMember]
    public int BatchNumber { get; set; }

    public ApplicationInfoToMechanics Clone() => (ApplicationInfoToMechanics)MemberwiseClone();
}

/// <summary>
/// Калибровка влажности смесителя для заявки
/// </summary>
[DataContract]
public class ApplicationCalibrationMixHum : ICloneable<ApplicationCalibrationMixHum>
{
    [DataMember]
    public Moisture TargetMoisture { get; set; } = Moisture.Zero;

    [DataMember]
    public Moisture CurrentMoisture { get; set; } = Moisture.Zero;

    [DataMember]
    public MaterialWeight Correction { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public bool UseAutoCorrection { get; set; } = true;

    public ApplicationCalibrationMixHum Clone() => (ApplicationCalibrationMixHum)MemberwiseClone();
}