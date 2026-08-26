using SmartMix.Core.Domain.Enums;

namespace SmartMix.Core.Application.DTOs;

public record ApplicationDto(
    int Id,
    string WayBill,
    int ClientId,
    string ClientName, // Денормализация для удобства UI
    int CarId,
    string CarName,
    int ProductId,
    string ProductName,
    int CreatorId,
    string CreatorName,
    int UserId,
    string UserName,

    float Volume,
    float VolumeMixer,
    float VolumeBatch,
    bool LastBatchFlagVolume,
    float FactVolume,
    float VolumeCurrent,

    DateTime CreationTime,
    DateTime StartTime,
    DateTime EndTime,

    bool IsCompleted,
    bool IsDeleted,
    bool TrainMode,
    bool IsSpeedApp,
    bool IsRunning,
    bool IsEditLock,
    bool StartAuto,

    int MixerNumber,
    int Order,
    int BatchPhase,
    ApplicationStatus Status, // Вычисляется в домене, передается в DTO
    int LastLayers,
    int LastSaveBatchNum,

    PostUnload UnloadingPoint,
    float CorrectWaterPanel,

    ApplicationCalibMixerHumDto CalibMixerHum,
    IReadOnlyList<LayerApplicationDto> Layers
);

// Вложенные DTO (также records)
public record ApplicationCalibMixerHumDto(
    bool IsCalibRecipe,
    LevelHumidity Level,
    float VolumeWater,
    bool IsCalibWaterRecipe
);

public record LayerApplicationDto(
    int Id,
    int Number,
    int RecipeId,
    string RecipeName,
    float Volume,
    float FactVolume,
    float CurVolume,
    int Status,
    int BatcherPerformed,
    float VolumeBatch,
    bool LastBatchFlagVolume
);