namespace SmartMix.Core.Domain.Enums
{
    public enum Elements
    {
        /// <summary>
        /// Empty
        /// </summary>
        /// <remarks>Не указан: механизм не поддерживает аварии по устройству</remarks>
        None = 0,

        /// <summary>
        /// Затвор
        /// </summary>
        Latch = 1,

        /// <summary>
        /// Поворотный затвор
        /// </summary>
        Rotate = 2,

        /// <summary>
        /// Бункер
        /// </summary>
        Bunker = 3,

        /// <summary>
        /// Дозатор
        /// </summary>
        Doser = 4,

        /// <summary>
        /// Смеситель
        /// </summary>
        Mixer = 5,

        /// <summary>
        /// Переключатель потоков
        /// </summary>
        Switchers = 6,

        /// <summary>
        /// Скип
        /// </summary>
        Skip = 7,

        /// <summary>
        /// Скип вверх
        /// </summary>
        SkipTop = 8,

        /// <summary>
        /// Скип вниз
        /// </summary>
        SkipBottom = 9,

        /// <summary>
        /// Расходомер
        /// </summary>
        Flowmeter = 10,

        /// <summary>
        /// Транспортная лента
        /// </summary>
        TransportLine = 11,

        /// <summary>
        /// Накопитель
        /// </summary>
        Accumulator = 12,

        /// <summary>
        /// Частотный регулятор
        /// </summary>
        FreqReg = 13,

        /// <summary>
        /// Весовой скип
        /// </summary>
        SkipWeight = 14, // todo устарело или просто редко используется?

        /// <summary>
        /// Переключатель потоков цемента
        /// </summary>
        SwitchersCement = 15,

        /// <summary>
        /// Переключатель потоков ИМ
        /// </summary>
        SwitchersIM = 16,

        /// <summary>
        /// Переключатель потоков воды
        /// </summary>
        SwitchersWater = 17,

        /// <summary>
        /// Переключатель потоков бетона
        /// </summary>
        SwitchersConcrete = 18,

        /// <summary>
        /// Колокол
        /// </summary>
        UnloadedBell = 19,

        /// <summary>
        /// Кюбель
        /// </summary>
        Kubel = 20
    }
}
