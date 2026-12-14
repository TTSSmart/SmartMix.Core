using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.Entities.Mechanisms;
using SmartMix.Core.Domain.ValueObjects;
using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.Events;
using SmartMix.Core.Domain.Services;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Services;

/// <summary>
/// Оркестратор процесса батчинга (дозирования)
/// </summary>
public class BatchingOrchestrator
{
    private readonly IDomainEventPublisher _eventPublisher;
    private readonly Dictionary<int, BatchingContext> _activeBatches = new();

    public BatchingOrchestrator(IDomainEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    /// <summary>
    /// Начать новый замес
    /// </summary>
    public BatchingResult StartBatch(Application application, int mixerNumber, Recipe recipe)
    {
        if (_activeBatches.ContainsKey(mixerNumber))
            return BatchingResult.Failure($"Смеситель {mixerNumber} уже выполняет замес");

        var context = new BatchingContext
        {
            Application = application,
            MixerNumber = mixerNumber,
            Recipe = recipe,
            MaterialVolumes = RecipeCalculator.CalculateMaterialVolumes(recipe, application.Volume),
            CurrentStage = BatchingStage.Initialized,
            StartedAt = DateTime.UtcNow
        };

        _activeBatches[mixerNumber] = context;

        _eventPublisher.Publish(new BatchStartedEvent
        {
            ApplicationId = application.Id,
            MixerNumber = mixerNumber,
            RecipeId = recipe.Id,
            BatchNumber = application.LastSaveBatchNum + 1,
            Timestamp = DateTime.UtcNow
        });

        return BatchingResult.Succeeded(context);
    }

    /// <summary>
    /// Обработать команду дозирования
    /// </summary>
    public DosingCommandResult ProcessDosingCommand(int mixerNumber, DosingCommand command)
    {
        if (!_activeBatches.TryGetValue(mixerNumber, out var context))
            return DosingCommandResult.Failure("Замес не найден");

        var material = context.MaterialVolumes.FirstOrDefault(m => m.MaterialId == command.MaterialId);
        if (material == null)
            return DosingCommandResult.Failure($"Материал {command.MaterialId} не входит в рецепт");

        var canDose = CanDoseMaterial(context, command.MaterialId);
        if (!canDose.IsAllowed)
            return DosingCommandResult.Failure(canDose.Reason);

        var plcCommand = new PlcDosingCommand
        {
            MixerNumber = mixerNumber,
            BunkerNumber = FindBunkerForMaterial(context, command.MaterialId),
            TargetWeight = material.Weight,
            Mode = command.Mode
        };

        context.CurrentStage = BatchingStage.Dosing;
        context.CurrentDosingMaterial = command.MaterialId;

        _eventPublisher.Publish(new MaterialDosingStartedEvent
        {
            ApplicationId = context.Application.Id,
            MixerNumber = mixerNumber,
            MaterialId = command.MaterialId,
            TargetWeight = material.Weight,
            Timestamp = DateTime.UtcNow
        });

        return DosingCommandResult.Succeeded(plcCommand);
    }

    /// <summary>
    /// Обработать обновление веса от ПЛК
    /// </summary>
    public void ProcessWeightUpdate(int mixerNumber, MaterialId materialId, MaterialWeight currentWeight)
    {
        if (!_activeBatches.TryGetValue(mixerNumber, out var context)) return;

        var material = context.MaterialVolumes.FirstOrDefault(m => m.MaterialId == materialId);
        if (material == null) return;

        material.Weight = currentWeight;

        if (IsDosingComplete(material, context))
        {
            CompleteDosing(mixerNumber, materialId);
        }

        var tolerance = GetTolerance(material);
        if (currentWeight.Kilograms > material.Weight.Kilograms + tolerance.Kilograms)
        {
            _eventPublisher.Publish(new OverdoseDetectedEvent
            {
                ApplicationId = context.Application.Id,
                MixerNumber = mixerNumber,
                MaterialId = materialId,
                TargetWeight = material.Weight,
                ActualWeight = currentWeight,
                Excess = MaterialWeight.FromKg(currentWeight.Kilograms - material.Weight.Kilograms),
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Завершить дозирование материала
    /// </summary>
    private void CompleteDosing(int mixerNumber, MaterialId materialId)
    {
        if (!_activeBatches.TryGetValue(mixerNumber, out var context)) return;

        var material = context.MaterialVolumes.First(m => m.MaterialId == materialId);

        _eventPublisher.Publish(new MaterialDosingCompletedEvent
        {
            ApplicationId = context.Application.Id,
            MixerNumber = mixerNumber,
            MaterialId = materialId,
            TargetWeight = material.Weight,
            ActualWeight = material.Weight,
            Timestamp = DateTime.UtcNow
        });

        context.CompletedMaterials.Add(materialId);
        context.CurrentDosingMaterial = MaterialId.Empty;

        if (context.MaterialVolumes.All(m => context.CompletedMaterials.Contains(m.MaterialId)))
        {
            StartMixing(mixerNumber);
        }
    }

    /// <summary>
    /// Начать перемешивание
    /// </summary>
    private void StartMixing(int mixerNumber)
    {
        if (!_activeBatches.TryGetValue(mixerNumber, out var context)) return;

        context.CurrentStage = BatchingStage.Mixing;
        context.MixingStartedAt = DateTime.UtcNow;

        _eventPublisher.Publish(new MixingStartedEvent
        {
            ApplicationId = context.Application.Id,
            MixerNumber = mixerNumber,
            MixTime = context.Recipe.RecipeTimeSettings?.MixTime ?? TimeSpan.FromSeconds(60),
            Timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Завершить замес
    /// </summary>
    public BatchCompletionResult CompleteBatch(int mixerNumber, bool success, string? errorMessage = null)
    {
        if (!_activeBatches.TryGetValue(mixerNumber, out var context))
            return BatchCompletionResult.Failure("Замес не найден");

        _activeBatches.Remove(mixerNumber);

        _eventPublisher.Publish(new BatchCompletedEvent
        {
            ApplicationId = context.Application.Id,
            MixerNumber = mixerNumber,
            Success = success,
            ErrorMessage = errorMessage,
            Duration = DateTime.UtcNow - context.StartedAt,
            Timestamp = DateTime.UtcNow
        });

        return BatchCompletionResult.Succeeded(context.Application.Id);
    }

    private bool IsDosingComplete(MaterialVolume material, BatchingContext context)
    {
        var tolerance = GetTolerance(material);
        var minWeight = material.Weight.Kilograms - tolerance.Kilograms;
        var maxWeight = material.Weight.Kilograms + tolerance.Kilograms;

        return material.Weight.Kilograms >= minWeight && material.Weight.Kilograms <= maxWeight;
    }

    private MaterialWeight GetTolerance(MaterialVolume material)
    {
        var percentTolerance = MaterialWeight.FromKg(material.Weight.Kilograms * 0.01m);
        return percentTolerance;
    }

    private DosingPermission CanDoseMaterial(BatchingContext context, MaterialId materialId)
    {
        if (context.CurrentStage != BatchingStage.Dosing && context.CurrentStage != BatchingStage.Initialized)
            return DosingPermission.Deny("Не этап дозирования");

        if (context.CurrentDosingMaterial != MaterialId.Empty && context.CurrentDosingMaterial != materialId)
            return DosingPermission.Deny($"Уже дозируется материал {context.CurrentDosingMaterial}");

        if (context.CompletedMaterials.Contains(materialId))
            return DosingPermission.Deny("Материал уже дозирован");

        return DosingPermission.Allow();
    }

    private int FindBunkerForMaterial(BatchingContext context, MaterialId materialId)
    {
        return 1;
    }

    public BatchingContext? GetContext(int mixerNumber)
        => _activeBatches.TryGetValue(mixerNumber, out var ctx) ? ctx : null;

    public IReadOnlyDictionary<int, BatchingContext> GetAllContexts() => _activeBatches;
}

public class BatchingContext
{
    public Application Application { get; set; } = null!;
    public int MixerNumber { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public List<MaterialVolume> MaterialVolumes { get; set; } = new();
    public BatchingStage CurrentStage { get; set; }
    public MaterialId CurrentDosingMaterial { get; set; } = MaterialId.Empty;
    public HashSet<MaterialId> CompletedMaterials { get; set; } = new();
    public DateTime StartedAt { get; set; }
    public DateTime? MixingStartedAt { get; set; }
}

public enum BatchingStage
{
    Initialized,
    Dosing,
    Mixing,
    Unloading,
    Completed,
    Error
}

[DataContract]
public class BatchingResult
{
    [DataMember] public bool Success { get; set; }
    [DataMember] public string? ErrorMessage { get; set; }
    [DataMember] public BatchingContext? Context { get; set; }

    public static BatchingResult Succeeded(BatchingContext context) => new() { Success = true, Context = context };
    public static BatchingResult Failure(string error) => new() { Success = false, ErrorMessage = error };
}

[DataContract]
public class DosingCommand
{
    [DataMember] public MaterialId MaterialId { get; set; }
    [DataMember] public DosingMode Mode { get; set; } = DosingMode.Auto;
}

[DataContract]
public class PlcDosingCommand
{
    [DataMember] public int MixerNumber { get; set; }
    [DataMember] public int BunkerNumber { get; set; }
    [DataMember] public MaterialWeight TargetWeight { get; set; }
    [DataMember] public DosingMode Mode { get; set; }
}

[DataContract]
public class DosingCommandResult
{
    [DataMember] public bool Success { get; set; }
    [DataMember] public string? ErrorMessage { get; set; }
    [DataMember] public PlcDosingCommand? Command { get; set; }

    public static DosingCommandResult Succeeded(PlcDosingCommand cmd) => new() { Success = true, Command = cmd };
    public static DosingCommandResult Failure(string error) => new() { Success = false, ErrorMessage = error };
}

[DataContract]
public class DosingPermission
{
    [DataMember] public bool IsAllowed { get; set; }
    [DataMember] public string? Reason { get; set; }

    public static DosingPermission Allow() => new() { IsAllowed = true };
    public static DosingPermission Deny(string reason) => new() { IsAllowed = false, Reason = reason };
}

[DataContract]
public class BatchCompletionResult
{
    [DataMember] public bool Success { get; set; }
    [DataMember] public string? ErrorMessage { get; set; }
    [DataMember] public int ApplicationId { get; set; }

    public static BatchCompletionResult Succeeded(int appId) => new() { Success = true, ApplicationId = appId };
    public static BatchCompletionResult Failure(string error) => new() { Success = false, ErrorMessage = error };
}

public enum DosingMode
{
    Auto = 0,
    Manual = 1,
    Fast = 2,
    Precise = 3
}
