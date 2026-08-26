namespace SmartMix.Core.Domain.Enums
{
    /// <summary>
    /// Уровень события
    /// </summary>
    /// <remarks>Фиксируется в event_types</remarks>
    public enum EventLevel
    {
        /// <summary>
        /// Авария
        /// </summary>
        Accident = 10,

        /// <summary>
        /// Системная ошибка
        /// </summary>
        SystemError = 20,

        /// <summary>
        /// Служебная информация
        /// </summary>
        Information = 30,

        /// <summary>
        /// Настройки и параметры, команды
        /// </summary>
        Settings = 40
    }
}
