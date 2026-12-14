namespace BSU.API.Enums
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Указывает на фильтр по статусу события в журнале событий.
    /// </summary>
    [DataContract]
    public enum FilterEventType
    {
        /// <summary>
        /// Все события
        /// </summary>
        [EnumMember]
        [Description("Все")]
        None = 0,

        /// <summary>
        /// Информационные события
        /// </summary>
        [EnumMember]
        [Description("Все не аварии")]
        Information = 1,

        /// <summary>
        /// Ошибки и аварии
        /// </summary>
        [EnumMember]
        [Description("Все аварии")]
        Alarm = 2,

        /// <summary>
        /// Неподтвержденные [оператором при просмотре] ошибки и аварии
        /// </summary>
        [EnumMember]
        [Description("Не просмотренные аварии")]
        NotViewedAlarm = 3,

        /// <summary>
        /// Подтвержденные [оператором при просмотре] ошибки и аварии
        /// </summary>
        [EnumMember]
        [Description("Просмотренные аварии")]
        ViewedAlarm = 4
    }
}
