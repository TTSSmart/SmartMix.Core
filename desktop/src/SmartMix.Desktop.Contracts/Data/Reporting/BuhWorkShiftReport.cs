using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSU.API.Data.Reporting
{
    /// <summary>
    /// Данные отчета для бухгалтера
    /// </summary>
    public class BuhWorkShiftReport
    {
        /// <summary>
        /// Клиент (объект)
        /// </summary>
        public string ClientName { get; set; }
        /// <summary>
        /// Рецепт (марка бетона)
        /// </summary>
        public string RecipeName { get; set; }
        /// <summary>
        /// Объем (кол-во)
        /// </summary>
        public double Volume { get; set; }
        /// <summary>
        /// Расход материала
        /// </summary>
        public Dictionary<string, double> Materials { get; set; }
    }
}
