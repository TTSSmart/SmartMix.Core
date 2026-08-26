namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Слой заявки по рецепту.
/// </summary>
public class LayerApplication
{
    // Приватный конструктор для ORM (Dapper / EF Core)
    private LayerApplication() { }

    public LayerApplication(int number, float volume, float volumeBatch, int recipeId, bool lastBatchFlagVolume = false)
    {
        if (number <= 0) throw new ArgumentException("Номер слоя должен быть больше 0", nameof(number));
        if (volume <= 0) throw new ArgumentException("Объем должен быть больше 0", nameof(volume));

        Number = number;
        Volume = volume;
        VolumeBatch = volumeBatch;
        RecipeId = recipeId;
        LastBatchFlagVolume = lastBatchFlagVolume;
        Status = LayerStatus.Wait; // Статус по умолчанию
    }

    public int Id { get; private set; }
    public int ApplicationId { get; private set; } // Внешний ключ на заявку

    public int Number { get; private set; }
    public float Volume { get; private set; }
    public float VolumeBatch { get; private set; }
    public bool LastBatchFlagVolume { get; private set; }

    public float CurVolume { get; private set; }
    public float FactVolume { get; private set; }
    public LayerStatus Status { get; private set; }
    public int BatcherPerformed { get; private set; }

    // Храним только ID, а не весь объект Recipe
    public int RecipeId { get; private set; }

    #region Domain Methods

    /// <summary>
    /// Обновляет прогресс выполнения слоя.
    /// </summary>
    public void UpdateProgress(float curVolume, float factVolume, int batcherPerformed, LayerStatus status)
    {
        CurVolume = curVolume;
        FactVolume = factVolume;
        BatcherPerformed = batcherPerformed;
        Status = status;
    }

    #endregion
}