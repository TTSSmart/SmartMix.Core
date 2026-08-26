using System;
using System.Collections.Generic;
using SmartMix.Core.Domain.Enums;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Заявка на производство (Агрегат).
/// </summary>
public class Application
{
    // Приватный конструктор для ORM (Dapper / EF Core)
    private Application()
    {
        _layers = new List<LayerApplication>();
    }

    public Application(
        int mixerNumber,
        float volume,
        int clientId,
        int carId,
        int creatorId)
    {
        MixerNumber = mixerNumber;
        Volume = volume;
        ClientId = clientId;
        CarId = carId;
        CreatorId = creatorId;
        CreationTime = DateTime.UtcNow;
        IsDeleted = false;
        IsCompleted = false;
        _layers = new List<LayerApplication>();
    }

    public int Id { get; private set; }

    public string WayBill { get; private set; } = string.Empty;

    // Внешние ключи (предпочтительнее в домене, чем полные объекты, для избежания циклических ссылок)
    public int ClientId { get; private set; }
    public int CarId { get; private set; }
    public int ProductId { get; private set; }
    public int CreatorId { get; private set; }
    public int UserId { get; private set; } // Последний редактор

    public float Volume { get; private set; }
    public float VolumeMixer { get; private set; }
    public float VolumeBatch { get; private set; }
    public bool LastBatchFlagVolume { get; private set; }

    public float FactVolume { get; private set; }
    public float VolumeCurrent { get; private set; }

    public DateTime CreationTime { get; private set; }
    public DateTime StartTime { get; private set; }
    public DateTime EndTime { get; private set; }

    public bool IsCompleted { get; private set; }
    public bool IsDeleted { get; private set; }
    public bool TrainMode { get; private set; }
    public bool IsSpeedApp { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsEditLock { get; private set; }
    public bool StartAuto { get; private set; }

    public int MixerNumber { get; private set; }
    public int Order { get; private set; }
    public int BatchPhase { get; private set; }
    public int LastLayers { get; private set; }
    public int LastSaveBatchNum { get; private set; }

    public PostUnload UnloadingPoint { get; private set; }
    public float CorrectWaterPanel { get; private set; }

    public ApplicationCalibMixerHum CalibMixerHum { get; private set; } = new();

    // Инкапсулированная коллекция
    private readonly List<LayerApplication> _layers;
    public IReadOnlyList<LayerApplication> Layers => _layers.AsReadOnly();

    // Вычисляемое свойство (Domain Logic)
    public ApplicationStatus Status => BatchPhase <= 7 ? (ApplicationStatus)BatchPhase : ApplicationStatus.Complete;

    #region Domain Methods

    public void AddLayer(LayerApplication layer)
    {
        if (layer == null) throw new ArgumentNullException(nameof(layer));
        _layers.Add(layer);
    }

    public void UpdateBatchPhase(int newPhase)
    {
        if (newPhase < 0) throw new ArgumentException("Фаза не может быть отрицательной");
        BatchPhase = newPhase;

        if (Status == ApplicationStatus.Complete)
        {
            IsCompleted = true;
            EndTime = DateTime.UtcNow;
        }
    }

    public void UpdateEditor(int userId)
    {
        UserId = userId;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
    }

    public void UpdateWayBill(string wayBill)
    {
        WayBill = wayBill ?? string.Empty;
    }

    #endregion
}