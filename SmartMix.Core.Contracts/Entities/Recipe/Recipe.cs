using SmartMix.Core.Domain.Enums; // Предполагаем, что LevelHumidity здесь
using SmartMix.Core.Domain.ValueObjects; // Предполагаем, что сложные типы здесь
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;

namespace SmartMix.Core.Domain.Entities;

public class Recipe : BaseEntity
{
    private Recipe()
    {
        Structures = new List<RecipeStructure>();
        CalibLevelHumidity = new Dictionary<LevelHumidity, RecipeHumidity>();
    }

    public Recipe(string name) : this()
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Consider = true;
        UseAutoCorrection = true;
        MixerSetId = 1;
        TimeSetId = 1;
        EditDate = DateTime.UtcNow;

        // Инициализация словаря калибровок
        foreach (LevelHumidity level in Enum.GetValues(typeof(LevelHumidity)))
        {
            CalibLevelHumidity[level] = new RecipeHumidity();
        }
    }

    #region Properties

    public int TimeSetId { get; set; }
    public bool Consider { get; set; } // Включать ли рецепт в производственные расчеты
    public bool UseAutoCorrection { get; set; }

    // TODO: В будущем заменить на BaseObject ModifiedBy для аудита
    public int UserId { get; set; }
    public DateTime EditDate { get; set; }

    public Guid OneCGuid { get; set; } = Guid.Empty;
    public string OneCNumber { get; set; } = string.Empty;

    public int MixerSetId { get; set; }

    // Сложные типы инициализируются по умолчанию
    public RecipeTimesSet RecipeTimesSet { get; set; } = new();
    public RecipeMixerSet RecipeMixerSet { get; set; } = new();
    public HeaderConsistency TableConsistency { get; set; } = new();
    public RecipeCategory RecipeCategory { get; set; } = new();

    public IDictionary<LevelHumidity, RecipeHumidity> CalibLevelHumidity { get; }

    // Инкапсуляция коллекции: внешний код не может заменить список, только добавить/удалить элементы
    private readonly List<RecipeStructure> _structures = new();
    public List<RecipeStructure> Structures => _structures;

    #endregion

    #region Business Methods (Инкапсуляция логики)

    /// <summary>
    /// Добавляет компонент в рецепт, автоматически устанавливая связь по ID.
    /// Заменяет хак с событием OnUpdateId.
    /// </summary>
    public void AddStructure(RecipeStructure structure)
    {
        if (structure == null) throw new ArgumentNullException(nameof(structure));

        structure.RecipeId = this.Id; // Гарантируем целостность связи
        _structures.Add(structure);
    }

    public void ClearStructures()
    {
        _structures.Clear();
    }

    public void UpdateEditDate(int userId)
    {
        UserId = userId;
        EditDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Генерирует хэш состояния рецепта для отслеживания изменений.
    /// </summary>
    public string GetHash()
    {
        // Собираем строковое представление ключевых полей
        var sb = new StringBuilder();
        sb.Append($"{TimeSetId}|{Name}|{Consider}|{UseAutoCorrection}|");
        sb.Append($"{RecipeCategory.Id}|{OneCGuid}|{OneCNumber}|{MixerSetId}|{TableConsistency?.Id}|");

        var sortedStructures = _structures
            .Where(p => p.ComponentId != -1)
            .OrderBy(p => p.ComponentId)
            .Select(p => $"{p.ComponentId}|{p.Amount}|{p.Correct}");

        sb.Append(string.Join("|", sortedStructures));

        using var md5 = MD5.Create();
        var hashBytes = md5.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
        return Convert.ToHexString(hash32).ToLowerInvariant(); // .NET 8 метод
    }

    #endregion

    #region IEquatable

    /// <summary>
    /// Оригинальная логика сравнивала только Correct при совпадении ID. 
    /// Здесь реализовано честное сравнение значений (Value Equality) для структур.
    /// </summary>
    public bool HasSameCorrectionsAs(Recipe other)
    {
        if (other is null || this.Id != other.Id) return false;

        // Сравниваем только те компоненты, которые есть в обоих рецептах
        var thisDict = _structures.ToDictionary(s => s.ComponentId, s => s.Correct);
        var otherDict = other.Structures.ToDictionary(s => s.ComponentId, s => s.Correct);

        return thisDict.Count == otherDict.Count &&
               !thisDict.Except(otherDict).Any();
    }

    #endregion
}