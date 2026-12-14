using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;
using SmartMix.Core.Domain.Events;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Services;

/// <summary>
/// Трекер потребления материалов
/// </summary>
public class ConsumptionTracker
{
    private readonly IDomainEventPublisher _eventPublisher;
    private readonly Dictionary<MaterialId, MaterialConsumption> _consumptions = new();
    private readonly Dictionary<int, Dictionary<MaterialId, MaterialWeight>> _bunkerConsumptions = new();

    public ConsumptionTracker(IDomainEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    /// <summary>
    /// Зарегистрировать потребление материала из бункера
    /// </summary>
    public void RecordConsumption(int bunkerNumber, MaterialId materialId, MaterialWeight weight, int applicationId, int batchNumber)
    {
        if (weight.IsZero) return;

        if (!_consumptions.TryGetValue(materialId, out var consumption))
        {
            consumption = new MaterialConsumption { MaterialId = materialId };
            _consumptions[materialId] = consumption;
        }

        consumption.TotalConsumed += weight;
        consumption.LastConsumption = DateTime.UtcNow;
        consumption.LastApplicationId = applicationId;
        consumption.LastBatchNumber = batchNumber;

        if (!_bunkerConsumptions.TryGetValue(bunkerNumber, out var bunkerDict))
        {
            bunkerDict = new Dictionary<MaterialId, MaterialWeight>();
            _bunkerConsumptions[bunkerNumber] = bunkerDict;
        }

        if (!bunkerDict.TryGetValue(materialId, out var bunkerWeight))
            bunkerWeight = MaterialWeight.Zero;

        bunkerDict[materialId] = bunkerWeight + weight;

        _eventPublisher.Publish(new MaterialConsumedEvent
        {
            BunkerNumber = bunkerNumber,
            MaterialId = materialId,
            Weight = weight,
            ApplicationId = applicationId,
            BatchNumber = batchNumber,
            TotalMaterialConsumed = consumption.TotalConsumed,
            TotalBunkerConsumed = bunkerDict[materialId],
            Timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Получить общий расход материала
    /// </summary>
    public MaterialWeight GetTotalConsumption(MaterialId materialId)
        => _consumptions.TryGetValue(materialId, out var c) ? c.TotalConsumed : MaterialWeight.Zero;

    /// <summary>
    /// Получить расход материала из конкретного бункера
    /// </summary>
    public MaterialWeight GetBunkerConsumption(int bunkerNumber, MaterialId materialId)
        => _bunkerConsumptions.TryGetValue(bunkerNumber, out var dict) && dict.TryGetValue(materialId, out var w) ? w : MaterialWeight.Zero;

    /// <summary>
    /// Получить отчет по потреблению за период
    /// </summary>
    public ConsumptionReportSummary GetReport(DateTime from, DateTime to)
    {
        var report = new ConsumptionReportSummary
        {
            From = from,
            To = to,
            Materials = _consumptions.Values
                .Where(c => c.LastConsumption >= from && c.LastConsumption <= to)
                .Select(c => new ConsumptionReportItem
                {
                    MaterialId = c.MaterialId,
                    TotalConsumed = c.TotalConsumed,
                    LastConsumption = c.LastConsumption,
                    LastApplicationId = c.LastApplicationId,
                    LastBatchNumber = c.LastBatchNumber
                })
                .ToList(),
            BunkerBreakdown = _bunkerConsumptions
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value.ToDictionary(
                        m => m.Key,
                        m => m.Value))
        };

        return report;
    }

    /// <summary>
    /// Получить расход по заявке
    /// </summary>
    public ApplicationConsumption GetApplicationConsumption(int applicationId)
    {
        return new ApplicationConsumption { ApplicationId = applicationId };
    }

    /// <summary>
    /// Сбросить счетчики (например, при смене смены)
    /// </summary>
    public void ResetCounters()
    {
        _consumptions.Clear();
        _bunkerConsumptions.Clear();

        _eventPublisher.Publish(new ConsumptionCountersResetEvent
        {
            Timestamp = DateTime.UtcNow
        });
    }
}

[DataContract]
public class MaterialConsumption
{
    [DataMember] public MaterialId MaterialId { get; set; }
    [DataMember] public MaterialWeight TotalConsumed { get; set; } = MaterialWeight.Zero;
    [DataMember] public DateTime LastConsumption { get; set; }
    [DataMember] public int LastApplicationId { get; set; }
    [DataMember] public int LastBatchNumber { get; set; }
}

[DataContract]
public class ConsumptionReportSummary
{
    [DataMember] public DateTime From { get; set; }
    [DataMember] public DateTime To { get; set; }
    [DataMember] public List<ConsumptionReportItem> Materials { get; set; } = new();
    [DataMember] public Dictionary<int, Dictionary<MaterialId, MaterialWeight>> BunkerBreakdown { get; set; } = new();
}

[DataContract]
public class ConsumptionReportItem
{
    [DataMember] public MaterialId MaterialId { get; set; }
    [DataMember] public MaterialWeight TotalConsumed { get; set; }
    [DataMember] public DateTime LastConsumption { get; set; }
    [DataMember] public int LastApplicationId { get; set; }
    [DataMember] public int LastBatchNumber { get; set; }
}

[DataContract]
public class ApplicationConsumption
{
    [DataMember] public int ApplicationId { get; set; }
    [DataMember] public Dictionary<MaterialId, MaterialWeight> Materials { get; set; } = new();
    [DataMember] public Volume TotalVolume { get; set; }
}