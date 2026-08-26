using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;
using SmartMix.Core.Domain.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Services;

/// <summary>
/// Калькулятор рецептов - расчет материалов, влажности, коррекций
/// </summary>
public static class RecipeCalculator
{
    /// <summary>
    /// Рассчитать целевые веса материалов для заявки
    /// </summary>
    public static List<MaterialVolume> CalculateMaterialVolumes(Recipe recipe, Volume totalVolume)
    {
        var result = new List<MaterialVolume>();

        if (recipe.Components == null || !recipe.Components.Any())
            return result;

        var totalPercent = recipe.Components.Sum(s => s.Percentage);
        if (totalPercent <= 0) return result;

        foreach (var structure in recipe.Components)
        {
            var percentage = structure.Percentage / totalPercent;
            var volume = Volume.FromCubicMeters(totalVolume.CubicMeters * (double)percentage);

            var density = GetMaterialDensity(structure.ComponentId);
            var weight = MaterialWeight.FromKg(volume.CubicMeters * (double)density * 1000);

            result.Add(new MaterialVolume
            {
                MaterialId = structure.ComponentId,
                MaterialName = structure.ComponentName,
                Volume = volume,
                Weight = weight,
                Percentage = percentage * 100
            });
        }

        return result;
    }

    /// <summary>
    /// Рассчитать коррекцию по влажности
    /// </summary>
    public static MaterialWeight CalculateHumidityCorrection(
        MaterialWeight dryWeight,
        Moisture recipeMoisture,
        Moisture actualMoisture,
        bool useMaxMoisture = false)
    {
        if (recipeMoisture.IsZero || actualMoisture.IsZero)
            return MaterialWeight.Zero;

        var targetMoisture = useMaxMoisture
            ? Moisture.FromPercent(Math.Max(recipeMoisture.Percent, actualMoisture.Percent))
            : recipeMoisture;

        if (actualMoisture.Percent >= targetMoisture.Percent)
            return MaterialWeight.Zero;

        var correctionFactor = (targetMoisture.Percent - actualMoisture.Percent) / (100 - actualMoisture.Percent);
        var correction = MaterialWeight.FromKg(dryWeight.Kilograms * (double)correctionFactor);

        return correction;
    }

    /// <summary>
    /// Рассчитать объем воды для доливки
    /// </summary>
    public static Volume CalculateWaterDose(
        Volume totalVolume,
        Moisture targetMoisture,
        Moisture currentMoisture,
        MaterialWeight totalDryWeight)
    {
        if (targetMoisture.IsZero || currentMoisture.Percent >= targetMoisture.Percent)
            return Volume.Zero;

        var waterKg = totalDryWeight.Kilograms *
            (double)(targetMoisture.Percent - currentMoisture.Percent) /
            (100 - (double)targetMoisture.Percent);

        return Volume.FromCubicMeters((decimal)waterKg / 1000m);
    }

    /// <summary>
    /// Рассчитать упреждение для клапана/вибратора
    /// </summary>
    public static MaterialWeight CalculateFore(
        MaterialWeight targetWeight,
        MaterialWeight currentFlowRate,
        TimeSpan valveResponseTime,
        MaterialWeight minFore,
        MaterialWeight maxFore)
    {
        var fore = MaterialWeight.FromKg(currentFlowRate.Kilograms * valveResponseTime.TotalSeconds);

        if (fore.Kilograms < minFore.Kilograms) fore = minFore;
        if (fore.Kilograms > maxFore.Kilograms) fore = maxFore;

        return fore;
    }

    /// <summary>
    /// Получить плотность материала (кг/м³)
    /// </summary>
    private static decimal GetMaterialDensity(MaterialId materialId)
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

    /// <summary>
    /// Проверить рецепт на корректность
    /// </summary>
    public static RecipeValidationResult ValidateRecipe(Recipe recipe)
    {
        var result = new RecipeValidationResult { IsValid = true };

        if (recipe.Components == null || !recipe.Components.Any())
        {
            result.Errors.Add("Рецепт не содержит компонентов");
            result.IsValid = false;
        }

        var totalPercent = recipe.Components?.Sum(s => s.Percentage) ?? 0;
        if (Math.Abs(totalPercent - 100) > 0.1m)
        {
            result.Warnings.Add($"Сумма процентов компонентов: {totalPercent:F1}% (ожидается 100%)");
        }

        foreach (var structure in recipe.Components ?? Enumerable.Empty<RecipeComponent>())
        {
            if (structure.ComponentId.IsEmpty)
                result.Errors.Add($"Компонент '{structure.ComponentName}' не имеет ID");

            if (structure.Percentage <= 0)
                result.Warnings.Add($"Компонент '{structure.ComponentName}' имеет нулевой или отрицательный процент");

            if (structure.TargetWeight.Kilograms < 0)
                result.Errors.Add($"Компонент '{structure.ComponentName}' имеет отрицательный целевой вес");
        }

        return result;
    }
}

[DataContract]
public class RecipeValidationResult
{
    [DataMember]
    public bool IsValid { get; set; }

    [DataMember]
    public List<string> Errors { get; set; } = new();

    [DataMember]
    public List<string> Warnings { get; set; } = new();

    public override string ToString()
    {
        var parts = new List<string>();
        if (Errors.Any()) parts.Add($"Ошибки: {string.Join("; ", Errors)}");
        if (Warnings.Any()) parts.Add($"Предупреждения: {string.Join("; ", Warnings)}");
        return parts.Any() ? string.Join(" | ", parts) : "OK";
    }
}