namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Reporting;
    using System.Runtime.Serialization;

    /// <summary>
    /// Фильтр отчета по заявкам
    /// </summary>
    [DataContract]
    public class ApplicationFilterApi : ReportFilter
    {
        /// <summary>Идентификатор заявок.</summary>
        /// <remarks>Фильтр накладывается, только если набор содержит значения > 0</remarks>
        [DataMember]
        public int[] Ids { get; set; }

        /// <summary>Номер накладной</summary>
        [DataMember]
        public string WayBill { get; set; }

        /// <summary>Название клиента (contains)</summary>
        [DataMember]
        public string ClientName { get; set; }

        /// <summary>Гос.номер машины (contains)</summary>
        [DataMember]
        public string CarName { get; set; }

        /// <summary>Название рецепта</summary>
        [DataMember]
        public string RecipeName { get; set; }

        /// <summary>Оператор</summary>
        [DataMember]
        public string OperatorName { get; set; }

        /// <summary>Реальный номер смесителя</summary>
        /// <remarks>Фильтр накладывается, только если значение >0</remarks>
        [DataMember]
        public int? MixerNumber { get; set; }

        /// <summary>Объем заявки</summary>
        /// <remarks>Фильтр накладывается, только если значение >0</remarks>
        [DataMember]
        public double? Volume { get; set; }

        /// <summary>
        /// Дополнительный фильтр для построения отчета "Расход по материалу" <see cref="ComponentsDosingReport"/>
        /// </summary>
        [DataMember]
        public ComponentFilter ComponentFilter { get; set; }

        ///// <summary>
        ///// Дополнительный фильтр для построения отчета "Расход по бункеру".
        ///// </summary>
        //public BunkerFilter BunkerFilter { get; set; }

        /// <summary>
        /// Период группировки данных для отчета по расходу за период.
        /// Используется только для отчета <see cref="ReportType.ConsuptionByPeriod"/>.
        /// </summary>
        /// <value>Значение по умолчанию: <see cref="RangeTemplateTypes.Day"/>.</value>
        [DataMember]
        public RangeTemplateTypes ConsuptionGroupPeriod { get; set; }
    }
}