namespace SmartMix.Core.Domain.Enums
{
    public enum FilterEventType
    {
        /// <summary>
        /// Все события
        /// </summary>
        None = 0,

        /// <summary>
        /// Информационные события
        /// </summary>
        Information = 1,

        /// <summary>
        /// Ошибки и аварии
        /// </summary>
        Alarm = 2,

        /// <summary>
        /// Неподтвержденные [оператором при просмотре] ошибки и аварии
        /// </summary>
        NotViewedAlarm = 3,

        /// <summary>
        /// Подтвержденные [оператором при просмотре] ошибки и аварии
        /// </summary>
        ViewedAlarm = 4
    }
}
