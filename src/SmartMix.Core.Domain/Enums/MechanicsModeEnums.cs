namespace SmartMix.Core.Domain.Enums;

/// <summary>
/// Тип дозатора (BSU.Mechanisms/Enums/DoserType.cs).
/// </summary>
public enum DoserType
{
    None = 0,
    /// <summary>Дозатор инертных материалов</summary>
    IM = 1,
    /// <summary>Дозатор цемента</summary>
    CEM = 2,
    /// <summary>Дозатор воды</summary>
    WATER = 3,
    /// <summary>Дозатор химических добавок</summary>
    HD = 4,
    /// <summary>Дозатор пигмента</summary>
    PIG = 5
}

/// <summary>
/// Режим доливки воды (BSU.Mechanisms/Enums/RefilingMode.cs).
/// </summary>
public enum RefilingMode
{
    Manual = 0,
    SemiAutomatic = 1,
    Automatic = 2
}

/// <summary>
/// Режим работы смазчика смесителя (BSU.Mechanisms/Enums/LubricatorMixerWorkMode.cs).
/// </summary>
public enum LubricatorMixerWorkMode
{
    ToTime = 0,
    Always = 1,
    PowerOff = 2
}
