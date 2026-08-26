using SmartMix.Core.Domain.Enums;
using System;
using System.Xml.Linq;

namespace SmartMix.Core.Domain.Entities;

public class RecipeMixerSet : BaseEntity
{
    // Приватный конструктор для ORM (Dapper / EF Core)
    private RecipeMixerSet() { }

    public RecipeMixerSet(
        string name,
        MixerUploadType uploadMode,
        uint timeDischarge,
        uint impulseCount,
        uint impulseTime,
        uint timeBetweenImpulse,
        bool notClose,
        uint timeExtraUnload = 0,
        uint delay50 = 3000,
        uint delay75 = 3000,
        Guid? externalGuid = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        UploadMode = uploadMode;
        TimeDischarge = timeDischarge;
        ImpulseCount = impulseCount;
        ImpulseTime = impulseTime;
        TimeBetweenImpulse = timeBetweenImpulse;
        NotClose = notClose;
        TimeExtraUnload = timeExtraUnload;
        Delay50 = delay50;
        Delay75 = delay75;
        ExternalGuid = externalGuid ?? Guid.Empty;
    }

    public MixerUploadType UploadMode { get; private set; }
    public uint TimeDischarge { get; private set; }
    public uint TimeExtraUnload { get; private set; }
    public uint ImpulseCount { get; private set; }
    public uint ImpulseTime { get; private set; }
    public uint TimeBetweenImpulse { get; private set; }
    public bool NotClose { get; private set; }
    public uint Delay50 { get; private set; }
    public uint Delay75 { get; private set; }

    /// <summary>
    /// Внешний идентификатор (например, из 1С).
    /// </summary>
    public Guid ExternalGuid { get; private set; }

    /// <summary>
    /// Доменный метод для обновления настроек.
    /// Инкапсулирует логику изменения, гарантируя валидность данных.
    /// </summary>
    public void Update(
        string name,
        MixerUploadType uploadMode,
        uint timeDischarge,
        uint impulseCount,
        uint impulseTime,
        uint timeBetweenImpulse,
        bool notClose,
        uint timeExtraUnload,
        uint delay50,
        uint delay75)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        UploadMode = uploadMode;
        TimeDischarge = timeDischarge;
        ImpulseCount = impulseCount;
        ImpulseTime = impulseTime;
        TimeBetweenImpulse = timeBetweenImpulse;
        NotClose = notClose;
        TimeExtraUnload = timeExtraUnload;
        Delay50 = delay50;
        Delay75 = delay75;
    }

    #region Equality (Стандартное для Entity)

    public override bool Equals(object? obj)
    {
        if (obj is not RecipeMixerSet other) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;

        // Если оба ID > 0, сравниваем по ID. Иначе сравниваем по ExternalGuid.
        if (Id > 0 && other.Id > 0)
            return Id == other.Id;

        return ExternalGuid != Guid.Empty && ExternalGuid == other.ExternalGuid;
    }

    public override int GetHashCode() => Id > 0 ? Id.GetHashCode() : ExternalGuid.GetHashCode();

    public override string ToString() => $"Набор настроек смесителя '{Name}' [ID = {Id}]";

    #endregion
}