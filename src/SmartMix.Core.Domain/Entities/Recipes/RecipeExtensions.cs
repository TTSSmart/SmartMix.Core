using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Набор времён для рецепта
/// </summary>
[DataContract]
public class RecipeTimesSet : Entity<int>, ICloneable<RecipeTimesSet>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public TimeSpan MixTime { get; set; } = TimeSpan.FromSeconds(60);

    [DataMember]
    public TimeSpan UnloadTime { get; set; } = TimeSpan.FromSeconds(10);

    [DataMember]
    public TimeSpan ExtraUnloadTime { get; set; } = TimeSpan.FromSeconds(3);

    [DataMember]
    public TimeSpan StartDelay { get; set; } = TimeSpan.Zero;

    [DataMember]
    public TimeSpan StopDelay { get; set; } = TimeSpan.Zero;

    public RecipeTimesSet Clone() => (RecipeTimesSet)MemberwiseClone();
}

/// <summary>
/// Настройка затворов смесителя для рецепта
/// </summary>
[DataContract]
public class RecipeMixerSet : Entity<int>, ICloneable<RecipeMixerSet>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    public List<RecipeMixerGateSetting> Gates { get; set; } = new();

    public RecipeMixerSet Clone()
    {
        var clone = (RecipeMixerSet)MemberwiseClone();
        clone.Gates = Gates.Select(g => g.Clone()).ToList();
        return clone;
    }
}

[DataContract]
public class RecipeMixerGateSetting : ICloneable<RecipeMixerGateSetting>
{
    [DataMember]
    public int GateNumber { get; set; }

    [DataMember]
    public int PulseCount { get; set; } = 1;

    [DataMember]
    public TimeSpan PulseTime { get; set; } = TimeSpan.FromMilliseconds(500);

    [DataMember]
    public TimeSpan DelayTime { get; set; } = TimeSpan.FromMilliseconds(200);

    [DataMember]
    public bool DontCloseAfterImpulse { get; set; }

    public RecipeMixerGateSetting Clone() => (RecipeMixerGateSetting)MemberwiseClone();
}

/// <summary>
/// Фильтр для таблицы рецептов
/// </summary>
[DataContract]
public class RecipeTableFilter : ICloneable<RecipeTableFilter>
{
    [DataMember]
    public string? Name { get; set; }

    [DataMember]
    public int? CategoryId { get; set; }

    [DataMember]
    public bool? Consider { get; set; }

    [DataMember]
    public int? UserId { get; set; }

    [DataMember]
    public DateTime? FromDate { get; set; }

    [DataMember]
    public DateTime? ToDate { get; set; }

    public RecipeTableFilter Clone() => (RecipeTableFilter)MemberwiseClone();
}

/// <summary>
/// Менеджер калькуляторов рецептов
/// </summary>
public class RecipeCalculatorManager
{
    private readonly Dictionary<string, IRecipeCalculator> _calculators = new();

    public void RegisterCalculator(string key, IRecipeCalculator calculator)
    {
        _calculators[key] = calculator;
    }

    public IRecipeCalculator? GetCalculator(string key)
    {
        _calculators.TryGetValue(key, out var calc);
        return calc;
    }
}

public interface IRecipeCalculator
{
    MaterialWeight CalculateMaterialWeight(Recipe recipe, Volume volume, MaterialId materialId);
    Moisture CalculateTargetMoisture(Recipe recipe);
    Volume CalculateWaterVolume(Recipe recipe, Volume totalVolume);
    List<MaterialVolume> CalculateAllMaterials(Recipe recipe, Volume totalVolume);
}

/// <summary>
/// Калькулятор влажности и плотности
/// </summary>
public class HumidityAndDensityCalculator : IRecipeCalculator
{
    public MaterialWeight CalculateMaterialWeight(Recipe recipe, Volume volume, MaterialId materialId)
    {
        var component = recipe.Components.FirstOrDefault(c => c.ComponentId == materialId);
        if (component == null) return MaterialWeight.Zero;

        var density = GetMaterialDensity(materialId);
        var volumeForComponent = Volume.FromCubicMeters(volume.CubicMeters * (double)component.Percentage / 100);
        return MaterialWeight.FromKg(volumeForComponent.CubicMeters * (double)density * 1000);
    }

    public Moisture CalculateTargetMoisture(Recipe recipe)
    {
        // Упрощенная формула - средневзвешенная по компонентам
        var totalMoisture = recipe.Components
            .Where(c => c.ComponentId.Value > 0)
            .Sum(c => (double)c.Percentage * (double)GetComponentMoisture(c.ComponentId));

        return Moisture.FromPercent((decimal)totalMoisture / 100);
    }

    public Volume CalculateWaterVolume(Recipe recipe, Volume totalVolume)
    {
        var targetMoisture = CalculateTargetMoisture(recipe);
        var dryWeight = CalculateDryWeight(recipe, totalVolume);

        if (targetMoisture.IsZero) return Volume.Zero;

        var waterKg = dryWeight.Kilograms * (double)targetMoisture.Fraction / (1 - (double)targetMoisture.Fraction);
        return Volume.FromCubicMeters((decimal)waterKg / 1000m);
    }

    public List<MaterialVolume> CalculateAllMaterials(Recipe recipe, Volume totalVolume)
    {
        var result = new List<MaterialVolume>();
        foreach (var component in recipe.Components)
        {
            var weight = CalculateMaterialWeight(recipe, totalVolume, component.ComponentId);
            result.Add(new MaterialVolume
            {
                MaterialId = component.ComponentId,
                MaterialName = component.ComponentName,
                Volume = Volume.FromCubicMeters(totalVolume.CubicMeters * (double)component.Percentage / 100),
                Weight = weight,
                Percentage = component.Percentage
            });
        }
        return result;
    }

    private MaterialWeight CalculateDryWeight(Recipe recipe, Volume totalVolume)
    {
        var total = MaterialWeight.Zero;
        foreach (var component in recipe.Components)
        {
            var weight = CalculateMaterialWeight(recipe, totalVolume, component.ComponentId);
            total += weight;
        }
        return total;
    }

    private decimal GetMaterialDensity(MaterialId materialId)
    {
        return materialId.Value switch
        {
            1 => 3100m,    // Цемент
            2 => 2600m,    // Песок
            3 => 2700m,    // Щебень
            4 => 1000m,    // Вода
            5 => 1200m,    // Добавки
            _ => 2500m
        };
    }

    private decimal GetComponentMoisture(MaterialId materialId)
    {
        return materialId.Value switch
        {
            2 => 3m,   // Песок
            3 => 1m,   // Щебень
            _ => 0m
        };
    }
}