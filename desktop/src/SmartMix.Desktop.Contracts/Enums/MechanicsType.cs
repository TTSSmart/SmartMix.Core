namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Указывает на тип механизмов, которое используются для записи их состояний в БД
    /// </summary>
    /// <remarks>см. таблицу mechanics</remarks>
    [DataContract]
    public enum MechanicsType
    {
        /// <summary> Дозатор </summary>
        [EnumMember]
        Doser = 0,

        /// <summary> Смеситель </summary>
        [EnumMember]
        Mixer = 1,

        /// <summary> Затвор </summary>
        [EnumMember]
        Valve = 2,

        /// <summary> Скип </summary>
        [EnumMember]
        Skip = 3,

        /// <summary> Накопитель </summary>
        [EnumMember]
        Accum = 4
    }
}
