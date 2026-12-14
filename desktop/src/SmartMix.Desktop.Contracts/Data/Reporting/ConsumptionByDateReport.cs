namespace BSU.API.Data.Reporting
{
    using System;
    using BSU.API.Data.RestObjects;

    /// <summary>Расход за период (с пользовательской группировкой отчета).</summary>
    public class ConsumptionByDateReport
    {
        /// <summary>
        /// Дата начала периода.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Дата окончания периода.
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Набор данных по расходу за период.
        /// </summary>
        public ExpenditureReport[] Materials { get; set; } = Array.Empty<ExpenditureReport>();

        /// <summary>
        /// Приводит модель типа <see cref="ConsumptionByDateReportApi"/> к типу <see cref="ConsumptionByDateReport"/>.
        /// </summary>
        /// <param name="model"></param>
        public static explicit operator ConsumptionByDateReport(ConsumptionByDateReportApi model)
        {
            if (model == null)
                return null;

            ConsumptionByDateReport obj = new ConsumptionByDateReport();
            obj.Materials = model.Materials;

            if (DateTime.TryParse(model.Date, out DateTime dateFrom))
                obj.Date = dateFrom;

            if (DateTime.TryParse(model.EndDate, out DateTime dateTo))
                obj.EndDate = dateTo;

            return obj;
        }
    }
}