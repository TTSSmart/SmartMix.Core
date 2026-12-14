namespace BSU.API.Data
{
    /// <summary>
    /// Режим выгрузки затворов смесителей
    /// </summary>
    public enum ModeOfUnloadingShutterOfMixer
    {
        /// <summary>Ни один</summary>
        None = -1,

        /// <summary>Автоматический</summary>
        Automatic = 0,

        /// <summary>Импульсный</summary>
        Pulse = 1,

        /// <summary>По нажатию</summary>
        ByPressing = 2,

        /// <summary> Постоянный</summary>
        Continuous = 3
    }
}
