namespace BSU.API.ProgramIdentifier
{
    using System.ComponentModel;

    /// <summary>
    /// Задаёт уникальный идентификатор программы
    /// </summary>
    public enum ProgramIdentifier
    {
        /// <summary>Название неизвестно</summary>
        [Description("Название не определено")]
        Unknown = 0,

        /// <summary>Оператор смесительной установки (CBP - Concrete Batching Plant).</summary>
        [Description("SmartMix Оператор")]
        CbpOperator = 1,

        /// <summary>Лаборант</summary>
        [Description("SmartMix Лаборант")]
        LaboratoryAssistant = 2,

        /// <summary>Диспетчер</summary>
        [Description("SmartMix Диспетчер")]
        Dispatcher = 3,

        /// <summary>Администратор</summary>
        [Description("SmartMix Администратор")]
        Administrator = 4,

        /// <summary>Конфигуратор панелей</summary>
        [Description("Конфигуратор сенсорных панелей")]
        PanelConfigurator = 5,

        /// <summary>Отчёты</summary>
        [Description("SmartMix Отчёты")]
        Reporter = 6,

        /// <summary>Склад</summary>
        [Description("SmartMix Склад")]
        Stock = 7
    }
}
