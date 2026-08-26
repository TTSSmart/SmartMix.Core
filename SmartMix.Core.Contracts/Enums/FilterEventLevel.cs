namespace SmartMix.Core.Domain.Enums
{
    public enum FilterEventLevel
    {
        /// <summary>
        /// Все события
        /// </summary>
        None = 0,

        /// <summary>
        /// Архив изменений настроек и параметров
        /// </summary>
        /// <remarks>event_level:40</remarks>
        Settings = 1,

        /// <summary>
        /// Архив команд
        /// </summary>
        /// <remarks>event_level:40</remarks>
        Commands = 2,

        /// <summary>
        /// Служебная информация
        /// </summary>
        Information = 3,

        /// <summary>
        /// Аварии и ошибки
        /// </summary>
        Error = 4
    }
}
