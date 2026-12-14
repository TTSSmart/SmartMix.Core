namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Reporting;
    using System;

    /// <summary>Расход по материалу за период времени</summary>
    public class ConsumptionByDateReportApi
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public ConsumptionByDateReportApi()
        {
            Materials = Array.Empty<ExpenditureReport>();
        }

        /// <summary>
        /// Дата начала периода в формате "yyyy-MM-dd HH:mm:ss"
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Дата окончания периода в формате "yyyy-MM-dd HH:mm:ss"
        /// </summary>
        public string EndDate { get; set; }

        /// <summary>
        /// Массив данных с расходом по материалам
        /// </summary>
        public ExpenditureReport[] Materials { get; set; }

        /// <inheritdoc/>
        public static explicit operator ConsumptionByDateReportApi(ConsumptionByDateReport obj)
        {
            if (obj == null) return null;

            return new ConsumptionByDateReportApi()
            {
                Date = obj.Date.ToString(Constants.Text.DateTimePattern),
                EndDate = obj.EndDate.ToString(Constants.Text.DateTimePattern),
                Materials = obj.Materials
            };
        }
    }
}