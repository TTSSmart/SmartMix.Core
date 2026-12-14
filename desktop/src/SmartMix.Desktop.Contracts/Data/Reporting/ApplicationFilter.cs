namespace BSU.API.Data.Reporting
{
    using System;
    using System.Linq;
    using System.Runtime.Serialization;
    using BSU.API.Data.RestObjects;

    /// <summary>
    /// Пользовательский фильтр для отчетов.
    /// </summary>
    [DataContract]
    public class ApplicationFilter
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public ApplicationFilter()
        {
            ConsuptionGroupPeriod = RangeTemplateTypes.Day;
        }

        /// <summary>Номер объекта фильтра.</summary>
        /// <remarks>Фильтр накладывается, только если значение >0</remarks>
        [DataMember]
        public int Id { get; set; }

        /// <summary>Набор идентификаторов заявок, если выбраны</summary>
        [DataMember]
        public int[] AppsNumbers { get; set; } // todo дублирующее свойство
        
        /// <summary>Номер накладной</summary>
        /// <remarks>Содержит значение</remarks>
        [DataMember]
        public string WayBill { get; set; }

        /// <summary>Имя заказчика</summary>
        /// <remarks>Содержит значение</remarks>
        [DataMember]
        public string ClientName { get; set; }

        /// <summary>Номер машины</summary>
        /// <remarks>Содержит значение</remarks>
        [DataMember]
        public string CarName { get; set; }

        /// <summary>Номер смесителя</summary>
        /// <remarks>Фильтр накладывается, только если значение >0</remarks>
        [DataMember]
        public int MixerNumber { get; set; }

        /// <summary>Название рецепта</summary>
        /// <remarks>Содержит значение</remarks>
        [DataMember]
        public string RecipeName { get; set; }

        /// <summary>Время и дата начала выполнения</summary>
        [DataMember(IsRequired = true)]
        public DateTime StartDate { get; set; }

        /// <summary>Время и дата окончания выполнения</summary>
        [DataMember(IsRequired = true)]
        public DateTime EndDate { get; set; }

        /// <summary>Объем планируемый</summary>
        /// <remarks>Фильтр накладывается, только если значение >0</remarks>
        [DataMember]
        public double Volume { get; set; }

        /// <summary>Оператор</summary>
        /// <remarks>Содержит значение.</remarks>
        [DataMember]
        public string OperatorName { get; set; }

        /// <summary>
        /// Период группировки данных для отчета по расходу за период.
        /// Используется только для отчета <see cref="ReportType.ConsuptionByPeriod"/>.
        /// </summary>
        /// <value>Значение по умолчанию: <see cref="RangeTemplateTypes.Day"/>.</value>
        [DataMember]
        public RangeTemplateTypes ConsuptionGroupPeriod { get; set; }

        /// <summary>Тренажёрный режим работы</summary>
        [DataMember]
        public bool IsTrainMode { get; set; }

        /// <summary>Возвращает или задаёт признак "Включить ручные заявки".</summary>
        [DataMember]
        public bool IsManual { get; set; }

        /// <summary>Номер сенсора для отчета по материалам</summary>
        /// <remarks>Используется только для отчета <see cref="ReportType.ConsumptionByBunker"/>.</remarks>
        [DataMember]
        public int SensorNumber { get; set; }

        /// <summary>Номер бункера для отчета по материалам</summary>
        /// <remarks>Используется только для отчета <see cref="ReportType.ConsumptionByBunker"/>.</remarks>
        [DataMember]
        public int BunkerNumber { get; set; }

        /// <summary>
        /// Название материала для выборочного отчета по нему
        /// </summary>
        /// <remarks>Обязательное значение для отчета <see cref="ReportType.ComponentDosing"/></remarks>
        [DataMember]
        public string MaterialName { get; set; }

        /// <summary>
        /// Минимальная фактическая погрешность в процентах.
        /// </summary>
        /// <remarks>Используется только для отчета <see cref="ReportType.ComponentDosing"/>.</remarks>
        [DataMember]
        public double InnacuraceFrom { get; set; }

        /// <summary>
        /// Максимальная фактическая погрешность в процентах.
        /// </summary>
        /// <remarks>Используется только для отчета <see cref="ReportType.ComponentDosing"/>.</remarks>
        [DataMember]
        public double InnacuraceTo { get; set; }

        /// <summary>
        /// Признак инвертирования диапазона погрешности.
        /// </summary>
        /// <value>
        /// Значение <see langword="false"/>, если факт. погрешность выбирается внутри диапазона [<see cref="InnacuraceFrom"/>;<see cref="InnacuraceTo"/>];
        /// значение <see langword="true"/>, если факт. погрешность выбирается за пределами диапазона [<see cref="InnacuraceFrom"/>;<see cref="InnacuraceTo"/>];
        /// </value>
        /// <remarks>Используется только для отчета <see cref="ReportType.ComponentDosing"/>.</remarks>
        [DataMember]
        public bool ModuleCheck { get; set; }

        /// <summary>
        /// Указывает на предпочтительный порядок сортировки.
        /// </summary>
        /// <value>Значение по умолчанию: <see cref="DataSortDirection.Desc"/>.</value>
        [DataMember(EmitDefaultValue = true)]
        public DataSortDirection SortDirection { get; set; }

        /// <summary>
        /// Возвращает признак наличия общего фильтра (без учета спец. значений: <see cref="AppsNumbers"/>, <see cref="IsManual"/>, <see cref="IsTrainMode"/>, <see cref="ConsuptionGroupPeriod"/>, <see cref="BunkerNumber"/>, <see cref="MaterialName"/>).
        /// </summary>
        /// <returns>Значение <see langword="true"/>, если задано хотя бы одно значение для общего фильтра, иначе - значение <see langword="false"/>.</returns>
        public bool HasGeneralFilter()
        {
            return Id > 0 || MixerNumber > 0 || Volume > 0
                || !string.IsNullOrEmpty(WayBill)
                || !string.IsNullOrEmpty(ClientName)
                || !string.IsNullOrEmpty(CarName)
                || !string.IsNullOrEmpty(OperatorName)
                || !string.IsNullOrEmpty(RecipeName)
                || (StartDate != DateTime.MinValue && StartDate != DateTime.MaxValue)
                || (EndDate != DateTime.MinValue && EndDate != DateTime.MaxValue);
        }

        /// <summary>
        /// Возвращает признак наличия фильтра учёта материалов по бункеру для специализированного отчета <see cref="ReportType.ConsumptionByBunker"/>.
        /// </summary>
        /// <returns></returns>
        public bool HasConsumptionByBunkerFilter()
        {
            return BunkerNumber > 0 && SensorNumber > 0;
        }

        /// <summary>
        /// Приводит фильтр типа <see cref="BunkerFilter"/> к объекту типа <see cref="ApplicationFilter"/>.
        /// </summary>
        /// <param name="model">Фильтр отчета "Учёт материала по бункеру".</param>
        /// <returns>Фильтр пользовательского отчета по заявкам.</returns>
        public static ApplicationFilter ConvertFrom(BunkerFilter model)
        {
            if (model == null) return null;

            var obj = new ApplicationFilter();
            obj.SortDirection = DataSortDirection.Asc;

            if (DateTime.TryParse(model.EndDate, out DateTime dateTo))
                obj.EndDate = dateTo;

            if (DateTime.TryParse(model.StartDate, out DateTime dateFrom))
                obj.StartDate = dateFrom;

            obj.SensorNumber = CheckBunker(model.SensorNumber, model.BunkerNumber);
            obj.BunkerNumber = CheckBunker(model.BunkerNumber, model.SensorNumber);

            return obj;
        }

        /// <summary>
        /// Выполняет проверку значения номера датчика учета материала/номера бункера.
        /// Если указано только одно значение, то второе будет подставлено по нему.
        /// </summary>
        /// <param name="value">Входное значение.</param>
        /// <param name="defValue">Значение по умолчанию.</param>
        /// <returns>Результат проверки.</returns>
        private static int CheckBunker(int value, int defValue)
        {
            if (value < 1) return defValue;
            return value;
        }

        /// <summary>
        /// Приводит фильтр типа <see cref="ConsumptionByPeriodFilter"/> к объекту типа <see cref="ApplicationFilter"/>.
        /// </summary>
        /// <param name="model">Фильтр отчета "Расход материала по периодам".</param>
        /// <returns>Фильтр пользовательского отчета по заявкам.</returns>
        public static ApplicationFilter ConvertFrom(ConsumptionByPeriodFilter model)
        {
            if (model == null) return null;

            var obj = new ApplicationFilter();
            obj.SortDirection = DataSortDirection.Asc;
            obj.ConsuptionGroupPeriod = model.ConsumptionGroupPeriod;

            if (DateTime.TryParse(model.EndDate, out DateTime dateTo))
                obj.EndDate = dateTo;

            if (DateTime.TryParse(model.StartDate, out DateTime dateFrom))
                obj.StartDate = dateFrom;

            obj.IsManual = model.IsManual;
            obj.IsTrainMode = model.IsTrainMode;

            return obj;
        }

        /// <inheritdoc/>
        public static explicit operator ApplicationFilter(ApplicationFilterApi model)
        {
            if (model == null) return null;

            var obj = new ApplicationFilter();
            // общие фильтры
            obj.IsManual = model.IsManual;
            obj.IsTrainMode = model.IsTrainMode;
            obj.SortDirection = DataSortDirection.Asc;

            if (DateTime.TryParse(model.EndDate, out DateTime dateTo))
                obj.EndDate = dateTo;

            if (DateTime.TryParse(model.StartDate, out DateTime dateFrom))
                obj.StartDate = dateFrom;

            if(model.Ids != null && model.Ids.Length > 0)
                obj.AppsNumbers = model.Ids.Where(x => x > 0).ToArray();

            obj.WayBill = model.WayBill;
            obj.ClientName = model.ClientName;
            obj.CarName = model.CarName;
            obj.MixerNumber = model.MixerNumber ?? 0;
            obj.RecipeName = model.RecipeName;
            obj.Volume = model.Volume ?? 0;
            obj.OperatorName = model.OperatorName;

            // компонент и фактическая погрешность
            if (model.ComponentFilter != null)
            {
                obj.MaterialName = model.ComponentFilter.Name;
                obj.InnacuraceFrom = model.ComponentFilter.InnacuraceFrom ?? 0;
                obj.InnacuraceTo = model.ComponentFilter.InnacuraceTo ?? double.PositiveInfinity;
                obj.ModuleCheck = model.ComponentFilter.Invert;
            }

            return obj;

        }
    }
}