using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

using SmartMix.Core.Domain.Enums;

/// <summary>
/// Состояние блокировки
/// </summary>
[DataContract]
public class LockState : ICloneable<LockState>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    public bool IsLocked { get; set; }

    [DataMember]
    public int LockedBy { get; set; }

    [DataMember]
    public DateTime LockedAt { get; set; }

    [DataMember]
    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;

    public LockState Clone() => (LockState)MemberwiseClone();
}

/// <summary>
/// Пара блокировки
/// </summary>
[DataContract]
public class LockPair : ICloneable<LockPair>
{
    [DataMember]
    public int ObjectId { get; set; }

    [DataMember]
    public string ObjectType { get; set; } = string.Empty;

    [DataMember]
    public LockState State { get; set; } = new();

    public LockPair Clone() => (LockPair)MemberwiseClone();
}

/// <summary>
/// Текущий ток смесителя
/// </summary>
[DataContract]
public class MixerCurrent : ICloneable<MixerCurrent>
{
    [DataMember]
    public int MixerNumber { get; set; }

    [DataMember]
    public decimal Current { get; set; }

    [DataMember]
    public decimal MaxCurrent { get; set; }

    [DataMember]
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public bool IsOvercurrent => Current > MaxCurrent && MaxCurrent > 0;

    public MixerCurrent Clone() => (MixerCurrent)MemberwiseClone();
}

/// <summary>
/// Выбранные элементы в окне заявки
/// </summary>
[DataContract]
public class SelectedItemsInAppWindow : ICloneable<SelectedItemsInAppWindow>
{
    [DataMember]
    public List<int> SelectedApplicationIds { get; set; } = new();

    [DataMember]
    public List<int> SelectedLayerIds { get; set; } = new();

    [DataMember]
    public int? FocusedApplicationId { get; set; }

    [DataMember]
    public int? FocusedLayerId { get; set; }

    public SelectedItemsInAppWindow Clone()
    {
        var clone = (SelectedItemsInAppWindow)MemberwiseClone();
        clone.SelectedApplicationIds = new List<int>(SelectedApplicationIds);
        clone.SelectedLayerIds = new List<int>(SelectedLayerIds);
        return clone;
    }
}

/// <summary>
/// Фильтр для таблицы отчетов
/// </summary>
[DataContract]
public class ReportsTableFilter : ICloneable<ReportsTableFilter>
{
    [DataMember]
    public DateTime? From { get; set; }

    [DataMember]
    public DateTime? To { get; set; }

    [DataMember]
    public ReportType? Type { get; set; }

    [DataMember]
    public int? ApplicationId { get; set; }

    [DataMember]
    public int? BunkerNumber { get; set; }

    [DataMember]
    public MaterialId? MaterialId { get; set; }

    [DataMember]
    public int? MixerNumber { get; set; }

    public ReportsTableFilter Clone() => (ReportsTableFilter)MemberwiseClone();
}

/// <summary>
/// Диапазон дат/времени
/// </summary>
[DataContract]
public class RangeDateTime : ICloneable<RangeDateTime>
{
    [DataMember]
    public DateTime From { get; set; } = DateTime.Today;

    [DataMember]
    public DateTime To { get; set; } = DateTime.Today.AddDays(1).AddSeconds(-1);

    public bool IsValid => From <= To;

    public TimeSpan Duration => To - From;

    public RangeDateTime Clone() => (RangeDateTime)MemberwiseClone();
}

/// <summary>
/// Результат API операции
/// </summary>
[DataContract]
public class ApiResult : ICloneable<ApiResult>
{
    [DataMember]
    public bool Success { get; set; }

    [DataMember]
    [MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string ErrorCode { get; set; } = string.Empty;

    [DataMember]
    public object? Data { get; set; }

    public static ApiResult Ok(object? data = null) => new() { Success = true, Data = data };
    public static ApiResult Fail(string message, string errorCode = "") => new() { Success = false, Message = message, ErrorCode = errorCode };

    public ApiResult Clone() => (ApiResult)MemberwiseClone();
}

/// <summary>
/// Настройки редактора
/// </summary>
[DataContract]
public class EditorSettings : ICloneable<EditorSettings>
{
    [DataMember]
    public bool AutoSave { get; set; } = true;

    [DataMember]
    public int AutoSaveIntervalMs { get; set; } = 30000;

    [DataMember]
    public bool ShowGridLines { get; set; } = true;

    [DataMember]
    public int FontSize { get; set; } = 12;

    [DataMember]
    public string Theme { get; set; } = "Light";

    public EditorSettings Clone() => (EditorSettings)MemberwiseClone();
}
