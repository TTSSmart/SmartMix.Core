namespace BSU.API.Enums
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Указывает на фильтр по уровню события.
    /// </summary>
    [DataContract]
    public enum FilterEventLevel
    {
        /// <summary>
        /// Все события
        /// </summary>
        [EnumMember]
        [Description("Все")]
        None = 0,

        /// <summary>
        /// Архив изменений настроек и параметров
        /// </summary>
        /// <remarks>event_level:40</remarks>
        [EnumMember]
        [Description("Настройки и параметры")]
        Settings = 1,

        /// <summary>
        /// Архив команд
        /// </summary>
        /// <remarks>event_level:40</remarks>
        [EnumMember]
        [Description("Команды")]
        Commands = 2,

        /// <summary>
        /// Служебная информация
        /// </summary>
        [EnumMember]
        [Description("Служебная информация")]
        Information = 3,

        /// <summary>
        /// Аварии и ошибки
        /// </summary>
        [EnumMember]
        [Description("Предупреждения и ошибки")]
        Error = 4
    }
}
