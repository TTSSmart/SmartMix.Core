using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.Entities.Mechanisms;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Domain.Specifications;

using SmartMix.Core.Domain.Services;

/// <summary>
/// Базовый интерфейс спецификации
/// </summary>
public interface ISpecification<T>
{
    bool IsSatisfiedBy(T candidate);
    string GetFailureReason(T candidate);
}

public abstract class Specification<T> : ISpecification<T>
{
    public abstract bool IsSatisfiedBy(T candidate);
    public abstract string GetFailureReason(T candidate);

    public Specification<T> And(ISpecification<T> other) => new AndSpecification<T>(this, other);
    public Specification<T> Or(ISpecification<T> other) => new OrSpecification<T>(this, other);
    public Specification<T> Not() => new NotSpecification<T>(this);
}

internal class AndSpecification<T> : Specification<T>
{
    private readonly ISpecification<T> _left;
    private readonly ISpecification<T> _right;

    public AndSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        _left = left;
        _right = right;
    }

    public override bool IsSatisfiedBy(T candidate)
        => _left.IsSatisfiedBy(candidate) && _right.IsSatisfiedBy(candidate);

    public override string GetFailureReason(T candidate)
    {
        var leftReason = _left.GetFailureReason(candidate);
        var rightReason = _right.GetFailureReason(candidate);
        return string.IsNullOrEmpty(leftReason) ? rightReason :
               string.IsNullOrEmpty(rightReason) ? leftReason :
               $"{leftReason}; {rightReason}";
    }
}

internal class OrSpecification<T> : Specification<T>
{
    private readonly ISpecification<T> _left;
    private readonly ISpecification<T> _right;

    public OrSpecification(ISpecification<T> left, ISpecification<T> right)
    {
        _left = left;
        _right = right;
    }

    public override bool IsSatisfiedBy(T candidate)
        => _left.IsSatisfiedBy(candidate) || _right.IsSatisfiedBy(candidate);

    public override string GetFailureReason(T candidate)
        => $"{_left.GetFailureReason(candidate)} OR {_right.GetFailureReason(candidate)}";
}

internal class NotSpecification<T> : Specification<T>
{
    private readonly ISpecification<T> _inner;

    public NotSpecification(ISpecification<T> inner) => _inner = inner;

    public override bool IsSatisfiedBy(T candidate) => !_inner.IsSatisfiedBy(candidate);
    public override string GetFailureReason(T candidate) => $"NOT ({_inner.GetFailureReason(candidate)})";
}

/// <summary>
/// Спецификации для батчинга
/// </summary>
public static class BatchingSpecifications
{
    /// <summary>
    /// Можно ли выгрузить материал из бункера
    /// </summary>
    public class CanUnloadFromBunker : Specification<BunkerMechanism>
    {
        public override bool IsSatisfiedBy(BunkerMechanism bunker)
        {
            return bunker.IsOn &&
                   bunker.IsActive &&
                   !bunker.IsInAlarm &&
                   bunker.State.CurrentWeight > MaterialWeight.Zero &&
                   !bunker.State.HighLevel;
        }

        public override string GetFailureReason(BunkerMechanism bunker)
        {
            var reasons = new List<string>();
            if (!bunker.IsOn) reasons.Add("Бункер выключен");
            if (!bunker.IsActive) reasons.Add("Бункер неактивен");
            if (bunker.IsInAlarm) reasons.Add($"Авария: {bunker.State.AlarmMessage}");
            if (bunker.State.CurrentWeight.IsZero) reasons.Add("Вес равен нулю");
            if (bunker.State.HighLevel) reasons.Add("Верхний уровень (переполнен)");
            return string.Join("; ", reasons);
        }
    }

    /// <summary>
    /// В допуске ли вес дозирования
    /// </summary>
    public class IsWithinTolerance : Specification<MaterialVolume>
    {
        private readonly MaterialWeight _tolerance;

        public IsWithinTolerance(MaterialWeight? tolerance = null)
        {
            _tolerance = tolerance ?? MaterialWeight.FromKg(10);
        }

        public override bool IsSatisfiedBy(MaterialVolume material)
        {
            // Здесь должна быть проверка TargetWeight vs ActualWeight
            return true; // Заглушка
        }

        public override string GetFailureReason(MaterialVolume material)
            => $"Вес {material.Weight} вне допуска ±{_tolerance}";
    }

    /// <summary>
    /// Нужна ли калибровка датчика
    /// </summary>
    public class NeedsCalibration : Specification<Sensor>
    {
        private readonly TimeSpan _maxInterval;

        public NeedsCalibration(TimeSpan? maxInterval = null)
        {
            _maxInterval = maxInterval ?? TimeSpan.FromDays(30);
        }

        public override bool IsSatisfiedBy(Sensor sensor)
        {
            if (!sensor.State.IsCalibrated) return true;
            return DateTime.UtcNow - sensor.State.LastCalibrationDate > _maxInterval;
        }

        public override string GetFailureReason(Sensor sensor)
        {
            if (!sensor.State.IsCalibrated) return "Датчик не откалиброван";
            return $"Калибровка устарела (> {_maxInterval.TotalDays} дней)";
        }
    }

    /// <summary>
    /// Можно ли запустить замес
    /// </summary>
    public class CanStartBatch : Specification<Application>
    {
        public override bool IsSatisfiedBy(Application app)
        {
            return !app.IsCompleted &&
                   !app.IsDeleted &&
                   !app.IsEditLock &&
                   app.Layers?.Any() == true &&
                   app.Volume > Volume.Zero;
        }

        public override string GetFailureReason(Application app)
        {
            var reasons = new List<string>();
            if (app.IsCompleted) reasons.Add("Заявка завершена");
            if (app.IsDeleted) reasons.Add("Заявка удалена");
            if (app.IsEditLock) reasons.Add("Заявка заблокирована для редактирования");
            if (app.Layers?.Any() != true) reasons.Add("Нет слоев рецепта");
            if (app.Volume.IsZero) reasons.Add("Объем равен нулю");
            return string.Join("; ", reasons);
        }
    }

    /// <summary>
    /// Можно ли дозировать материал сейчас
    /// </summary>
    public class CanDoseMaterial : Specification<(BatchingContext Context, MaterialId MaterialId)>
    {
        public override bool IsSatisfiedBy((BatchingContext Context, MaterialId MaterialId) input)
        {
            var (context, materialId) = input;

            return (context.CurrentStage == BatchingStage.Dosing || context.CurrentStage == BatchingStage.Initialized) &&
                   (context.CurrentDosingMaterial == MaterialId.Empty || context.CurrentDosingMaterial == materialId) &&
                   !context.CompletedMaterials.Contains(materialId);
        }

        public override string GetFailureReason((BatchingContext Context, MaterialId MaterialId) input)
        {
            var (context, materialId) = input;
            var reasons = new List<string>();

            if (context.CurrentStage != BatchingStage.Dosing && context.CurrentStage != BatchingStage.Initialized)
                reasons.Add($"Не этап дозирования: {context.CurrentStage}");

            if (context.CurrentDosingMaterial != MaterialId.Empty && context.CurrentDosingMaterial != materialId)
                reasons.Add($"Уже дозируется {context.CurrentDosingMaterial}");

            if (context.CompletedMaterials.Contains(materialId))
                reasons.Add("Материал уже дозирован");

            return string.Join("; ", reasons);
        }
    }

    /// <summary>
    /// Рецепт валиден для производства
    /// </summary>
    public class RecipeValidForProduction : Specification<Recipe>
    {
        public override bool IsSatisfiedBy(Recipe recipe)
        {
            if (recipe.Components == null || !recipe.Components.Any()) return false;

            var totalPercent = recipe.Components.Sum(s => s.Percentage);
            if (Math.Abs(totalPercent - 100) > 0.5m) return false;

            return recipe.Components.All(s =>
                !s.ComponentId.IsEmpty &&
                s.Percentage > 0 &&
                s.TargetWeight > MaterialWeight.Zero);
        }

        public override string GetFailureReason(Recipe recipe)
        {
            var reasons = new List<string>();
            if (recipe.Components == null || !recipe.Components.Any())
                reasons.Add("Нет компонентов");
            else
            {
                var totalPercent = recipe.Components.Sum(s => s.Percentage);
                if (Math.Abs(totalPercent - 100) > 0.5m)
                    reasons.Add($"Сумма процентов: {totalPercent:F1}%");

                foreach (var s in recipe.Components)
                {
                    if (s.ComponentId.IsEmpty) reasons.Add($"Компонент '{s.ComponentName}' без ID");
                    if (s.Percentage <= 0) reasons.Add($"Компонент '{s.ComponentName}' с % ≤ 0");
                    if (s.TargetWeight.IsZero) reasons.Add($"Компонент '{s.ComponentName}' с весом 0");
                }
            }
            return string.Join("; ", reasons);
        }
    }
}
