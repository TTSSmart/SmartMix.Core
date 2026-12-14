namespace BSU.API.Enums
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Указывает на тип отчета по журналу событий.
    /// </summary>
    [DataContract]
    public enum EventReportType
    {
        /// <summary>
        /// История событий
        /// </summary>
        [Description("Журнал событий")]
        [EnumMember]
        EventLog = 0,

        /// <summary>
        /// Журнал авторизации
        /// </summary>
        [Description("Журнал авторизации")]
        [EnumMember]
        Authorization = 1,

        /// <summary>
        /// Журнал заявок
        /// </summary>
        [Description("Журнал заявок")]
        [EnumMember]
        AppLog = 2,

        /// <summary>
        /// Журнал оперативных корректировок
        /// </summary>
        [Description("Журнал корректировок")]
        [EnumMember]
        ManualCorrectLog = 3,

        /// <summary>
        /// Журнал рецептов
        /// </summary>
        [Description("Журнал рецептов")]
        [EnumMember]
        RecipeLog = 4,

        /// <summary>
        /// Журнал команд
        /// </summary>
        [Description("Журнал команд")]
        [EnumMember]
        CommandLog = 5,

        /// <summary>
        /// Журнал настроек
        /// </summary>
        [Description("Журнал настроек")]
        [EnumMember]
        SettingLog = 6
    }
}
