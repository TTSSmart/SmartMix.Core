using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Отчет для бухгалтера (отчет за смену по клиентам)
/// </summary>
[DataContract]
public class BuhReport : ReportBase
{
    public BuhReport() { Type = ReportType.Shift; }

    [DataMember]
    public MaterialWeight CementAdd { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public MaterialWeight ChemicalAdd { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public MaterialWeight CementStock { get; set; } = MaterialWeight.Zero;

    [DataMember]
    public List<ApplicationReport> WorkShiftReports { get; set; } = new();

    public override ReportBase Clone()
    {
        var clone = (BuhReport)MemberwiseClone();
        clone.WorkShiftReports = WorkShiftReports.Select(r => r.CloneTyped()).ToList();
        return clone;
    }

    public BuhReport CloneTyped() => (BuhReport)Clone();
}

/// <summary>
/// Данные отчета для бухгалтера
/// </summary>
[DataContract]
public class BuhWorkShiftReport : ICloneable<BuhWorkShiftReport>
{
    [DataMember]
    public string ClientName { get; set; } = string.Empty;

    [DataMember]
    public string RecipeName { get; set; } = string.Empty;

    [DataMember]
    public Volume Volume { get; set; } = Volume.Zero;

    [DataMember]
    public Dictionary<string, MaterialWeight> Materials { get; set; } = new();

    public BuhWorkShiftReport Clone()
    {
        var clone = (BuhWorkShiftReport)MemberwiseClone();
        clone.Materials = new Dictionary<string, MaterialWeight>(Materials);
        return clone;
    }
}

/// <summary>
/// Расход за период (с пользовательской группировкой отчета)
/// </summary>
[DataContract]
public class ConsumptionByDateReport : ReportBase
{
    public ConsumptionByDateReport() { Type = ReportType.Consumption; }

    [DataMember]
    public DateTime From { get; set; }

    [DataMember]
    public DateTime To { get; set; }

    [DataMember]
    public List<ExpenditureItem> Materials { get; set; } = new();

    public override ReportBase Clone()
    {
        var clone = (ConsumptionByDateReport)MemberwiseClone();
        clone.Materials = Materials.Select(m => m.Clone()).ToList();
        return clone;
    }

    public ConsumptionByDateReport CloneTyped() => (ConsumptionByDateReport)Clone();
}
