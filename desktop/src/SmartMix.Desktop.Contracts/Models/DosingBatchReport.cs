namespace BSU.API.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Класс описания дозирования компонентов по замесу.
    /// </summary>
    public class DosingBatchReport
    {
        /// <summary>Номер замеса</summary>
        public int Number { get; set; }

        /// <summary>Объем замеса</summary>
        public double Volume { get; set; }

        /// <summary>Время начала</summary>
        public DateTime StartTime { get; set; }

        /// <summary>Время окончания</summary>
        public DateTime EndTime { get; set; }

        /// <summary>Список отдозированных материалов</summary>
        public List<DosingBatchMaterialReport> Materials { get; set; } = new List<DosingBatchMaterialReport>();
    }
}