using System.ComponentModel;

namespace SmartMix.Core.Domain.Enums
{
    public enum BunkerLevelType
    {
        /// <summary>
        /// Расход материала
        /// </summary>
        [Description("Расход")]
        Consumption,

        /// <summary>
        /// Приход материала
        /// </summary>
        [Description("Загрузка")]
        Loading
    }
}
