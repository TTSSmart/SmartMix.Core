using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BSU.API.Data
{
    /// <summary>
    /// Фильтр колонок в окне отчётов
    /// </summary>
    public class ReportsTableFilter
    {
        /// <summary>
        /// 
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }
        /// <summary>
        /// Название колонки
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Column { get; set; }
        /// <summary>
        /// Название колонки для пользователя
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Description { get; set; }
        /// <summary>
        /// Вкл/Выкл отображение колонки
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsEnabled { get; set; }
    }
}
