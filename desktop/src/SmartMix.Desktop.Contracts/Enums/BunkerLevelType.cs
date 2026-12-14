namespace BSU.API.Data.Reporting
{
    using System.ComponentModel;

    /// <summary>
    /// Указывает на направление снятие показаний датчика расхода.
    /// </summary>
    public enum BunkerLevelType
    {
        /// <summary>
        /// Расход материала.
        /// </summary>
        [Description("Расход")]
        Consumption,

        /// <summary>
        /// Приход материала.
        /// </summary>
        [Description("Загрузка")]
        Loading
    }
}
