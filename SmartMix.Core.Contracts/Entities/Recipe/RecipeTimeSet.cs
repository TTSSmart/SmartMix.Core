using System.Collections.ObjectModel;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Набор времен задержек выгрузки по рецепту.
/// </summary>
public class RecipeTimesSet : BaseEntity
{
    public const int MaxDosers = 12;

    // Приватный конструктор для ORM (Dapper / EF Core)
    private RecipeTimesSet()
    {
        DosersTimes = new ReadOnlyCollection<int>(new int[MaxDosers]);
    }

    public RecipeTimesSet(string name, int mixTime, IEnumerable<int> dosersTimes)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        MixTime = mixTime;

        // Защищаем массив: создаем копию и оборачиваем в ReadOnlyCollection
        var timesArray = dosersTimes?.Take(MaxDosers).ToArray() ?? new int[MaxDosers];
        if (timesArray.Length < MaxDosers)
        {
            Array.Resize(ref timesArray, MaxDosers);
        }

        DosersTimes = new ReadOnlyCollection<int>(timesArray);
    }

    /// <summary>
    /// Время перемешивания бетонной смеси, в секундах.
    /// </summary>
    public int MixTime { get; private set; }

    /// <summary>
    /// Набор времени задержек по дозаторам, в секундах (0-индексация).
    /// Доступен только для чтения, чтобы предотвратить неконтролируемую мутацию.
    /// </summary>
    public IReadOnlyList<int> DosersTimes { get; private set; }

    #region Domain Methods

    /// <summary>
    /// Получает время задержки для конкретного дозатора.
    /// </summary>
    /// <param name="doserIndex">Индекс дозатора (от 0 до 11).</param>
    public int GetDoserTime(int doserIndex)
    {
        if (doserIndex < 0 || doserIndex >= MaxDosers)
            throw new ArgumentOutOfRangeException(nameof(doserIndex), $"Индекс должен быть от 0 до {MaxDosers - 1}");

        return DosersTimes[doserIndex];
    }

    /// <summary>
    /// Обновляет время задержки для конкретного дозатора.
    /// </summary>
    public void SetDoserTime(int doserIndex, int timeInSeconds)
    {
        if (doserIndex < 0 || doserIndex >= MaxDosers)
            throw new ArgumentOutOfRangeException(nameof(doserIndex), $"Индекс должен быть от 0 до {MaxDosers - 1}");
        if (timeInSeconds < 0)
            throw new ArgumentException("Время задержки не может быть отрицательным", nameof(timeInSeconds));

        // Поскольку DosersTimes ReadOnly, мы создаем новый массив для обновления
        var newTimes = DosersTimes.ToArray();
        newTimes[doserIndex] = timeInSeconds;
        DosersTimes = new ReadOnlyCollection<int>(newTimes);
    }

    /// <summary>
    /// Полное обновление набора времен.
    /// </summary>
    public void Update(int mixTime, IEnumerable<int> newDosersTimes)
    {
        MixTime = mixTime;

        var timesArray = newDosersTimes?.Take(MaxDosers).ToArray() ?? new int[MaxDosers];
        if (timesArray.Length < MaxDosers)
        {
            Array.Resize(ref timesArray, MaxDosers);
        }

        DosersTimes = new ReadOnlyCollection<int>(timesArray);
    }

    public override string ToString() => $"Набор времени '{Name}' [ID = {Id}]";

    #endregion
}