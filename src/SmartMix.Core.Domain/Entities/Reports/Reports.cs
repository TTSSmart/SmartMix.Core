using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Базовый класс отчета
/// </summary>
[DataContract]
public abstract class ReportBase : ICloneable<ReportBase>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    public ReportType Type { get; protected set; }

    [DataMember]
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    [DataMember]
    public int GeneratedBy { get; set; }

    public abstract ReportBase Clone();
}

/// <summary>
/// Отчет по заявке
/// </summary>
[DataContract]
public class ApplicationReport : ReportBase
{
    public ApplicationReport() { Type = ReportType.Application; }

    [DataMember]
    public int ApplicationId { get; set; }

    [DataMember]
    public string WayBill { get; set; } = string.Empty;

    [DataMember]
    public string ClientName { get; set; } = string.Empty;

    [DataMember]
    public string CarNumber { get; set; } = string.Empty;

    [DataMember]
    public string ProductName { get; set; } = string.Empty;

    [DataMember]
    public Volume Volume { get; set; }

    [DataMember]
    public Volume FactVolume { get; set; }

    [DataMember]
    public DateTime StartTime { get; set; }

    [DataMember]
    public DateTime EndTime { get; set; }

    [DataMember]
    public bool IsCompleted { get; set; }

    [DataMember]
    public List<ApplicationLayer> Layers { get; set; } = new();

    public override ReportBase Clone()
    {
        var clone = (ApplicationReport)MemberwiseClone();
        clone.Layers = Layers.Select(l => l.Clone()).ToList();
        return clone;
    }

    public ApplicationReport CloneTyped() => (ApplicationReport)Clone();
}

/// <summary>
/// Материал в партии для отчета
/// </summary>
[DataContract]
public class BatchReportMaterial : ICloneable<BatchReportMaterial>
{
    [DataMember]
    public MaterialId MaterialId { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public MaterialWeight TargetWeight { get; set; }

    [DataMember]
    public MaterialWeight ActualWeight { get; set; }

    [DataMember]
    public Moisture Moisture { get; set; } = Moisture.Zero;

    [DataMember]
    public MaterialWeight Correction { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public decimal Percentage { get; set; }

    public BatchReportMaterial Clone() => (BatchReportMaterial)MemberwiseClone();
}

/// <summary>
/// Расширенный материал партии
/// </summary>
[DataContract]
public class BatchReportMaterialExt : BatchReportMaterial, ICloneable<BatchReportMaterialExt>
{
    [DataMember]
    public MaterialWeight Deviation { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public bool IsWithinTolerance { get; set; }

    [DataMember]
    public MaterialWeight Tolerance { get; set; } = MaterialWeight.Zero;

    public new BatchReportMaterialExt Clone() => (BatchReportMaterialExt)MemberwiseClone();
}

/// <summary>
/// Протокол партии (замеса)
/// </summary>
[DataContract]
public class BatchReport : ReportBase
{
    public BatchReport() { Type = ReportType.Application; }

    [DataMember]
    public int BatchNumber { get; set; }

    [DataMember]
    public int ApplicationId { get; set; }

    [DataMember]
    public int MixerNumber { get; set; }

    [DataMember]
    public RecipeId RecipeId { get; set; } = RecipeId.Empty;

    [DataMember]
    public string RecipeName { get; set; } = string.Empty;

    [DataMember]
    public Volume Volume { get; set; }

    [DataMember]
    public Volume FactVolume { get; set; }

    [DataMember]
    public DateTime StartTime { get; set; }

    [DataMember]
    public DateTime EndTime { get; set; }

    [DataMember]
    public TimeSpan MixTime { get; set; }

    [DataMember]
    public Moisture TargetMoisture { get; set; } = Moisture.Zero;

    [DataMember]
    public Moisture ActualMoisture { get; set; } = Moisture.Zero;

    [DataMember]
    public List<BatchReportMaterial> Materials { get; set; } = new();

    [DataMember]
    public MaterialWeight WaterCorrection { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public bool IsWithinTolerance { get; set; }

    public override ReportBase Clone()
    {
        var clone = (BatchReport)MemberwiseClone();
        clone.Materials = Materials.Select(m => m.Clone()).ToList();
        return clone;
    }

    public BatchReport CloneTyped() => (BatchReport)Clone();
}

/// <summary>
/// Протокол партии для печати
/// </summary>
[DataContract]
public class ProtocolBatchReport : ReportBase
{
    public ProtocolBatchReport() { Type = ReportType.Application; }

    [DataMember]
    public BatchReport? BatchReport { get; set; }

    [DataMember]
    public Application? Application { get; set; }

    [DataMember]
    public Recipe? Recipe { get; set; }

    [DataMember]
    public List<BatchReportMaterialExt> Materials { get; set; } = new();

    public override ReportBase Clone()
    {
        var clone = (ProtocolBatchReport)MemberwiseClone();
        clone.BatchReport = BatchReport?.CloneTyped();
        clone.Application = Application?.Clone();
        clone.Recipe = Recipe?.Clone();
        clone.Materials = Materials.Select(m => m.Clone()).ToList();
        return clone;
    }

    public ProtocolBatchReport CloneTyped() => (ProtocolBatchReport)Clone();
}

/// <summary>
/// Фильтр для отчетов по заявкам
/// </summary>
[DataContract]
public class ApplicationFilter : ICloneable<ApplicationFilter>
{
    [DataMember]
    public DateTime? From { get; set; }

    [DataMember]
    public DateTime? To { get; set; }

    [DataMember]
    public int? ClientId { get; set; }

    [DataMember]
    public int? ProductId { get; set; }

    [DataMember]
    public ApplicationStatus? Status { get; set; }

    [DataMember]
    public int? MixerNumber { get; set; }

    public ApplicationFilter Clone() => (ApplicationFilter)MemberwiseClone();
}

/// <summary>
/// Отчет по потреблению
/// </summary>
[DataContract]
public class ConsumptionReport : ReportBase
{
    public ConsumptionReport() { Type = ReportType.Consumption; }

    [DataMember]
    public DateTime From { get; set; }

    [DataMember]
    public DateTime To { get; set; }

    [DataMember]
    public List<ConsumptionMaterial> Materials { get; set; } = new();

    [DataMember]
    public Dictionary<int, Dictionary<MaterialId, MaterialWeight>> BunkerBreakdown { get; set; } = new();

    public override ReportBase Clone()
    {
        var clone = (ConsumptionReport)MemberwiseClone();
        clone.Materials = Materials.Select(m => m.Clone()).ToList();
        clone.BunkerBreakdown = BunkerBreakdown.ToDictionary(
            k => k.Key,
            v => v.Value.ToDictionary(m => m.Key, v2 => v2.Value));
        return clone;
    }

    public ConsumptionReport CloneTyped() => (ConsumptionReport)Clone();
}

[DataContract]
public class ConsumptionMaterial : ICloneable<ConsumptionMaterial>
{
    [DataMember]
    public MaterialId MaterialId { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public MaterialWeight TotalConsumed { get; set; }

    [DataMember]
    public DateTime LastConsumption { get; set; }

    [DataMember]
    public int LastApplicationId { get; set; }

    [DataMember]
    public int LastBatchNumber { get; set; }

    public ConsumptionMaterial Clone() => (ConsumptionMaterial)MemberwiseClone();
}

/// <summary>
/// Отчет по бункерам
/// </summary>
[DataContract]
public class BunkerConsumptionReport : ReportBase
{
    public BunkerConsumptionReport() { Type = ReportType.Bunker; }

    [DataMember]
    public int BunkerNumber { get; set; }

    [DataMember]
    public MaterialId MaterialId { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public DateTime From { get; set; }

    [DataMember]
    public DateTime To { get; set; }

    [DataMember]
    public MaterialWeight TotalConsumed { get; set; }

    [DataMember]
    public int LoadCount { get; set; }

    [DataMember]
    public MaterialWeight AverageLoad { get; set; }

    public override ReportBase Clone() => (BunkerConsumptionReport)MemberwiseClone();

    public BunkerConsumptionReport CloneTyped() => (BunkerConsumptionReport)Clone();
}

[DataContract]
public class BunkerConsumptionTemplate : ICloneable<BunkerConsumptionTemplate>
{
    [DataMember]
    public int BunkerNumber { get; set; }

    [DataMember]
    public MaterialId MaterialId { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public MaterialWeight MinLoad { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public MaterialWeight MaxLoad { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public MaterialWeight AverageLoad { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public int LoadCount { get; set; }

    public BunkerConsumptionTemplate Clone() => (BunkerConsumptionTemplate)MemberwiseClone();
}

[DataContract]
public class BunkerConsumptionReportExt : BunkerConsumptionReport
{
    [DataMember]
    public List<BunkerConsumptionTemplate> Templates { get; set; } = new();

    public override ReportBase Clone()
    {
        var clone = (BunkerConsumptionReportExt)MemberwiseClone();
        clone.Templates = Templates.Select(t => t.Clone()).ToList();
        return clone;
    }

    public new BunkerConsumptionReportExt CloneTyped() => (BunkerConsumptionReportExt)Clone();
}

[DataContract]
public class ExpenditureReport : ReportBase
{
    public ExpenditureReport() { Type = ReportType.Consumption; }

    [DataMember]
    public DateTime From { get; set; }

    [DataMember]
    public DateTime To { get; set; }

    [DataMember]
    public List<ExpenditureItem> Items { get; set; } = new();

    [DataMember]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public int MaterialID { get; set; }

    [DataMember]
    public int MaterialOldID { get; set; }

    [DataMember]
    public string MaterialType { get; set; } = string.Empty;

    [DataMember]
    public Guid _1CGuid { get; set; }

    [DataMember]
    public ComponentType ComponentType { get; set; }

    [DataMember]
    public MaterialWeight RatedConsumption { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public MaterialWeight RatedConsumptionWithoutCorrection { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public decimal WaterPerceprion { get; set; }

    [DataMember]
    public MaterialWeight ManualConsumption { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public MaterialWeight AutoConsumption { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public MaterialWeight ActualConsumption { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public decimal AutoCorrection { get; set; }

    [DataMember]
    public decimal ManualCorrection { get; set; }

    [DataMember]
    public decimal HumidityCorrection { get; set; }

    [DataMember]
    public decimal BalanceError { get; set; }

    [DataMember]
    public decimal BalanceErrorPercent { get; set; }

    [DataMember]
    public decimal FactBalanceError { get; set; }

    [DataMember]
    public decimal FactBalanceErrorPercent { get; set; }

    public override ReportBase Clone()
    {
        var clone = (ExpenditureReport)MemberwiseClone();
        clone.Items = Items.Select(i => i.Clone()).ToList();
        return clone;
    }

    public ExpenditureReport CloneTyped() => (ExpenditureReport)Clone();
}

[DataContract]
public class ExpenditureItem : ICloneable<ExpenditureItem>
{
    [DataMember]
    public MaterialId MaterialId { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string MaterialName { get; set; } = string.Empty;

    [DataMember]
    public MaterialWeight Quantity { get; set; }

    [DataMember]
    public decimal Cost { get; set; }

    public ExpenditureItem Clone() => (ExpenditureItem)MemberwiseClone();
}

[DataContract]
public class VolumeReport : ReportBase
{
    public VolumeReport() { Type = ReportType.Application; }

    [DataMember]
    public DateTime From { get; set; }

    [DataMember]
    public DateTime To { get; set; }

    [DataMember]
    public Volume TotalVolume { get; set; } = Volume.Zero;

    [DataMember]
    public Dictionary<int, Volume> VolumeByMixer { get; set; } = new();

    [DataMember]
    public Dictionary<int, Volume> VolumeByProduct { get; set; } = new();

    public override ReportBase Clone()
    {
        var clone = (VolumeReport)MemberwiseClone();
        clone.VolumeByMixer = new Dictionary<int, Volume>(VolumeByMixer);
        clone.VolumeByProduct = new Dictionary<int, Volume>(VolumeByProduct);
        return clone;
    }

    public VolumeReport CloneTyped() => (VolumeReport)Clone();
}

[DataContract]
public class ReportSaveFile : ICloneable<ReportSaveFile>
{
    [DataMember]
    public int ReportId { get; set; }

    [DataMember]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [DataMember]
    public long FileSize { get; set; }

    [DataMember]
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;

    [DataMember]
    public int SavedBy { get; set; }

    public ReportSaveFile Clone() => (ReportSaveFile)MemberwiseClone();
}
