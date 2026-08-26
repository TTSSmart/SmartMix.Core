using System.ComponentModel;

namespace SmartMix.Core.Domain.Enums
{
    /// <summary>
    /// Указывает на уровень влажности
    /// </summary>
    public enum LevelHumidity
    {
        /// <summary>
        /// Минимальный
        /// </summary>
        [Description("Минимальный")]
        Min = 0,

        /// <summary>
        /// Средний
        /// </summary>
        [Description("Средний")]
        Middle = 1,

        /// <summary>
        /// Максимальный
        /// </summary>
        [Description("Максимальный")]
        Max = 2
    }
}
