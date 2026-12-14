namespace BSU.API.Data
{
    /// <summary>
    /// Режим выгрузки бункеров
    /// </summary>
    public enum BunkerUnloadingMode
    {
        /// <summary>По нажатию</summary>
        ByPressing,

        /// <summary>Импульсный</summary>
        Pulse,

        /// <summary> Постоянный</summary>
        Continuous
    }
}
