namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Фильтр отчета <see cref="BSU.API.Data.Reporting.ReportType.ConsuptionByPeriod"/>.
    /// </summary>
    [DataContract]
    public class ConsumptionByPeriodFilter : ReportFilter
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public ConsumptionByPeriodFilter()
        {
            ConsumptionGroupPeriod = new RangeTemplateTypes();
        }

        /// <summary>
        /// Период группировки данных для отчета по расходу за период. 
        /// Учитывается только для отчета "Расход материала по периоду".
        /// Значение по умолчанию: <see cref="RangeTemplateTypes.Day"/>.
        /// </summary>
        [DataMember]
        public RangeTemplateTypes ConsumptionGroupPeriod { get; set; }

    }
}
