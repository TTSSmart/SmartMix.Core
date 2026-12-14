using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSU.API.Data.Reporting
{
    /// <summary>
    /// Отчет для бухгалетра (отчет за смену по клиентам)
    /// </summary>
    public class BuhReport
    {
        /// <summary>
        /// Приход цемента
        /// </summary>
        public double CementAdd { get; set; }
        /// <summary>
        /// Приход добавки
        /// </summary>
        public double ChemicalAdd { get; set; }
        /// <summary>
        /// Остаток цемента
        /// </summary>
        public double CementStock { get; set; }
        /// <summary>
        /// Строки отчета
        /// </summary>
        public ApplicationReport[] WorkShiftReports { get; set; }
    }
}
