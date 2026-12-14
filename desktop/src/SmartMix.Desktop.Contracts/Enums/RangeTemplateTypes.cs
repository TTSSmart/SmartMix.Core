namespace BSU.API.Data
{
    using BSU.API.Data.Reporting;
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Указывает на тип группировки данных по периоду времени.
    /// </summary>
    [DataContract]
    public enum RangeTemplateTypes
    {
        /// <summary>Без ограничений</summary>
        [Description("")]
        [EnumMember]
        None = 0,

        /// <summary>По часам</summary>
        [Description("1 час")]
        [EnumMember]
        OneHour = 1,

        /// <summary>Каждые 3 часа</summary>
        [Description("3 часа")]
        [EnumMember]
        ThreeHours = 3,

        /// <summary>Каждые 6 часов</summary>
        [Description("6 часов")]
        [EnumMember]
        SixHours = 6,

        /// <summary>По 12 часов AM/PM</summary>
        [Description("12 часов")]
        [EnumMember]
        TwelveHours = 12,

        /// <summary>По дням</summary>
        [Description("День")]
        [EnumMember]
        Day = 24,

        /// <summary>
        /// По дням, если сутки начинаются не с 00 часов.
        /// Используется только для отчета <see cref="ReportType.ConsuptionByPeriod"/> и представления отчетности ReportMode.ConsumptionByPeriod
        /// </summary>
        [Description("День")]
        [EnumMember]
        CustomDay = 25, // 24 + 1. // todo это просто должно быть смещение суток на .. часов??

        /// <summary>По неделям</summary>
        [Description("Неделя")]
        [EnumMember]
        Week = 168,

        /// <summary>По месяцам</summary>
        [Description("Месяц")]
        [EnumMember]
        Month = 720,

        /// <summary>По годам</summary>
        [Description("Год")]
        [EnumMember]
        Year = 8760
    }
}
