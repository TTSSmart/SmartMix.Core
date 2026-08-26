using System.ComponentModel;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Элемент структуры рецепта
/// Является частью агрегата Recipe.
/// </summary>
public class RecipeStructure
{
    // Приватный конструктор для ORM (Dapper / EF Core)
    private RecipeStructure() { }

    public RecipeStructure(int recipeId, int componentId, float amount, int mixOrder, float correct = 0f)
    {
        RecipeId = recipeId;
        ComponentId = componentId;
        Amount = amount;
        MixOrder = mixOrder;
        Correct = correct;
    }

    public int RecipeId { get; set; }
    public int ComponentId { get; private set; }

    /// <summary>
    /// Базовое количество/вес компонента по рецепту.
    /// </summary>
    public float Amount { get; private set; }

    /// <summary>
    /// Порядок дозирования.
    /// </summary>
    public int MixOrder { get; private set; }

    /// <summary>
    /// Ручная или автоматическая корректировка (в кг).
    /// </summary>
    public float Correct { get; private set; }

    /// <summary>
    /// Навигационное свойство (опционально, заполняется при JOIN в репозитории).
    /// </summary>
    public Component? Component { get; private set; }

    #region Domain Methods (Инкапсуляция бизнес-правил)

    /// <summary>
    /// Применяет корректировку и помечает факт изменения.
    /// Решает проблему TODO "IsSetCorrect так работать не будет".
    /// </summary>
    public void ApplyCorrection(float correctionValue)
    {
        Correct = correctionValue;
        IsManuallyCorrected = true;
    }

    public void UpdateAmount(float newAmount)
    {
        if (newAmount < 0) throw new ArgumentException("Количество не может быть отрицательным");
        Amount = newAmount;
    }

    public void UpdateMixOrder(int order)
    {
        MixOrder = order;
    }

    /// <summary>
    /// Флаг, указывающий, что корректировка была применена явно (а не равна 0 по умолчанию).
    /// </summary>
    public bool IsManuallyCorrected { get; private set; } = false;

    #endregion

    #region Equality

    public override bool Equals(object? obj)
    {
        if (obj is not RecipeStructure other) return false;

        return RecipeId == other.RecipeId && ComponentId == other.ComponentId;
    }

    public override int GetHashCode() => HashCode.Combine(RecipeId, ComponentId);

    #endregion
}