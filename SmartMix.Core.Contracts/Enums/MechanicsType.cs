namespace SmartMix.Core.Domain.Enums
{
    /// <summary>
    /// Указывает на тип механизмов, которое используются для записи их состояний в БД
    /// </summary>
    /// <remarks>см. таблицу mechanics</remarks>
    public enum MechanicsType
    {
        /// <summary> Дозатор </summary>
        Doser = 0,

        /// <summary> Смеситель </summary>
        Mixer = 1,

        /// <summary> Затвор </summary>
        Valve = 2,

        /// <summary> Скип </summary>
        Skip = 3,

        /// <summary> Накопитель </summary>
        Accum = 4
    }
}
