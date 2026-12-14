namespace BSU.API.Data.Reporting
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Типы отчетов
    /// </summary>
    [DataContract]
    public enum ReportType
    {
        /// <summary>
        /// Отчет по дозированию материла по заявкам/Выгрузка отчета по материалам
        /// </summary>
        [Description("Отчет по дозированию материала")]
        [EnumMember]
        Materials = 0,

        /// <summary>
        /// История заявок
        /// </summary>
        [Description("История заявок")]
        [EnumMember] 
        Applications = 1,

        /// <summary>
        /// Заявки с подробной информацией по замесам
        /// </summary>
        [Description("Отчет по замесам")]
        [EnumMember] 
        ApplicationsWithBatchsDetail = 2,

        /// <summary>
        /// Заявки с общей/итоговой информацией по замесам
        /// </summary>
        [Description("Отчет по заявкам")]
        [EnumMember]
        ApplicationsWithBatchsSummary = 3,

        /// <summary>
        /// Отчет по объему рецептов/Выполненный объём по рецептам
        /// </summary>
        [Description("Отчет по выработке смесей")]
        [EnumMember]
        RecipeVolume = 4,

        /// <summary>
        /// Расход материала по заявкам
        /// </summary>
        [Description("Расход материала по заявкам")]
        [EnumMember]
        Consumption = 5,

        /// <summary>
        /// Расход материала по периоду
        /// </summary>
        [Description("Расход материала по периоду")]
        [EnumMember]
        ConsuptionByPeriod = 6,

        /// <summary>
        /// Сводная информация по заявкам
        /// </summary>
        [Description("Сводный отчет")]
        [EnumMember]
        Summary = 7,

        /// <summary>
        /// Расход/Учёт материала по бункеру
        /// </summary>
        [Description("Расход по бункеру")]
        [EnumMember]
        ConsumptionByBunker = 8,

        /// <summary>
        /// Накладная, или карта заказа бетонной смеси
        /// </summary>
        [Description("Карта заказа")]
        [EnumMember]
        RequestCard = 9,

        /// <summary> Отчёт по работе дозаторов: загрузка, выгрузка </summary>
        [Description("Отчёт по работе дозаторов")]
        [EnumMember]
        DoserReport = 10,

        /// <summary> Дозирование компонентов </summary>
        [Description("Дозирование компонентов")]
        [EnumMember]
        DosingReport = 11,

        /// <summary>Графики тока смесителя </summary>
        [Description("Графики тока смесителя")]
        [EnumMember]
        CurrentPlot = 12,

        /// <summary>Подробный отчет расхода по одному из материалов</summary>
        [Description("Расход по материалу")]
        [EnumMember]
        ComponentDosing = 13,

        /// <summary>
        /// Состав рецептов
        /// </summary>
        [Description("Состав рецептов")]
        [EnumMember]
        Recipes = 14,

        /// <summary>
        /// Оперативная корректировка
        /// </summary>
        [Description("Оперативная корректировка")]
        [EnumMember] 
        OperationalCorrect = 15,

        /// <summary>
        /// Отчёт за смену по материалам
        /// </summary>
        [Description("Отчёт за смену по материалам")]
        [EnumMember]
        WorkShift = 17,

        /// <summary>
        /// Расширенный отчет по дозированию заявок/Выгрузка отчета по материалам
        /// </summary>
        /// <remarks>По ТЗ</remarks>
        [Description("Расширенный отчет по дозированию заявок")]
        [EnumMember]
        CustomMaterials = 20,

        /// <summary>
        /// Отчет по выработке смесей по заказчикам/Отчет по объему рецептов, сгруппированный по заказчикам
        /// </summary>
        [Description("Отчет по выработке смесей по заказчикам")]
        [EnumMember]
        ClientVolume = 21,

        /// <summary>
        /// Транспортная накладная
        /// </summary>
        [Description("Транспортная накладная")]
        [EnumMember]
        TransportWaybill = 22,

        /// <summary>
        /// Расход материалов по отгрузке (технолога)
        /// </summary>
        [Description("Расход материалов по отгрузке")]
        [EnumMember]
        ConsumptionMaterial = 23,

        /// <summary>
        /// Отчёт за смену по клиентам
        /// </summary>
        [Description("Расход материала по клиентам")]
        [EnumMember]
        BuhWorkShift = 24
    }
}