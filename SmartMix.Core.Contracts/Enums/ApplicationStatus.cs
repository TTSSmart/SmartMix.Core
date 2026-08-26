using System.ComponentModel;

namespace SmartMix.Core.Domain.Enums
{
    /// <summary>
    /// Статус заявки
    /// </summary>
    public enum ApplicationStatus
    {
        /// <summary>
        /// 0 - Ожидает (в очереди)
        /// </summary>
        [Description("Ожидает в очереди")]
        Wait = 0,

        /// <summary>
        /// 1 - Ожидает подготовки данных
        /// </summary>
        [Description("Ожидает дозирования")]
        WaitForDosing = 1,

        /// <summary>
        /// 2 - Дозируется
        /// </summary>
        [Description("Дозируется")]
        Dosing = 2,

        /// <summary>
        /// 3 - Дозирование завершено
        /// </summary>
        [Description("Дозирование завершено")]
        DosingIsCompleted = 3,

        /// <summary>
        /// 4 - Выгружается в смеситель
        /// </summary>
        [Description("Выгружается в смеситель")]
        UnloadingIntoMixer = 4,

        /// <summary>
        /// 5 - Перемешивание
        /// </summary>
        [Description("Перемешивается")]
        Mixing = 5,

        /// <summary>
        /// 6 - Выгрузка из смесителя
        /// </summary>
        [Description("Выгружается из смесителя")]
        Run = 6,

        /// <summary>
        /// 7 - Завершена
        /// </summary>
        [Description("Завершена")]
        Complete = 7
    }
}
