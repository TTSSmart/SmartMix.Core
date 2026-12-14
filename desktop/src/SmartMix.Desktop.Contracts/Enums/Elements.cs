namespace BSU.API.Data.Errors
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Компоненты мнемосхемы
    /// </summary>
    [DataContract]
    public enum Elements
    {
        /// <summary>
        /// Empty
        /// </summary>
        /// <remarks>Не указан: механизм не поддерживает аварии по устройству</remarks>
        [EnumMember]
        None = 0,

        /// <summary>
        /// Затвор
        /// </summary>
        [EnumMember]
        Latch = 1,

        /// <summary>
        /// Поворотный затвор
        /// </summary>
        [EnumMember]
        Rotate = 2,

        /// <summary>
        /// Бункер
        /// </summary>
        [EnumMember]
        Bunker = 3,

        /// <summary>
        /// Дозатор
        /// </summary>
        [EnumMember]
        Doser = 4,

        /// <summary>
        /// Смеситель
        /// </summary>
        [EnumMember]
        Mixer = 5,

        /// <summary>
        /// Переключатель потоков
        /// </summary>
        [EnumMember]
        Switchers = 6,

        /// <summary>
        /// Скип
        /// </summary>
        [EnumMember]
        Skip = 7,

        /// <summary>
        /// Скип вверх
        /// </summary>
        [EnumMember]
        SkipTop = 8,

        /// <summary>
        /// Скип вниз
        /// </summary>
        [EnumMember]
        SkipBottom = 9,

        /// <summary>
        /// Расходомер
        /// </summary>
        [EnumMember]
        Flowmeter = 10,

        /// <summary>
        /// Транспортная лента
        /// </summary>
        [EnumMember]
        TransportLine = 11,

        /// <summary>
        /// Накопитель
        /// </summary>
        [EnumMember]
        Accumulator = 12,

        /// <summary>
        /// Частотный регулятор
        /// </summary>
        [EnumMember]
        FreqReg = 13,

        /// <summary>
        /// Весовой скип
        /// </summary>
        [EnumMember]
        SkipWeight = 14, // todo устарело или просто редко используется?

        /// <summary>
        /// Переключатель потоков цемента
        /// </summary>
        [EnumMember]
        SwitchersCement = 15,

        /// <summary>
        /// Переключатель потоков ИМ
        /// </summary>
        [EnumMember]
        SwitchersIM = 16,

        /// <summary>
        /// Переключатель потоков воды
        /// </summary>
        [EnumMember]
        SwitchersWater = 17,

        /// <summary>
        /// Переключатель потоков бетона
        /// </summary>
        [EnumMember]
        SwitchersConcrete = 18,

        /// <summary>
        /// Колокол
        /// </summary>
        [EnumMember]
        UnloadedBell = 19,

        /// <summary>
        /// Кюбель
        /// </summary>
        [EnumMember]
        Kubel = 20
    }
}
