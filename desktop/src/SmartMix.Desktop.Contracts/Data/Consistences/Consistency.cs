using System.Collections.Generic;
using System.Runtime.Serialization;

namespace BSU.API.Data.Consistences
{
    /// <summary>Таблица консистенции</summary>
    [DataContract]
    public class Consistency : ICloneable<Consistency>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с типом отображения по умолчанию: <see cref=" ConsistencyDisplay.Brand"/>
        /// </summary>
        public Consistency() { }

        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным названием.
        /// </summary>
        /// <param name="header">Заголовок, или название консистенции.</param>
        public Consistency(string header)
        {
            Header.Name = header;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным названием и видом отображения.
        /// </summary>
        /// <param name="header">Заголовок, или название консистенции</param>
        /// <param name="displayType">Вид отображения.</param>
        public Consistency(string header, ConsistencyDisplay displayType)
        {
            Header.Name = header;
            Header.ConsistencyDisplay = displayType;
        }

        /// <summary>
        /// Возвращает или задаёт заголовок консистенции.
        /// </summary>
        [DataMember(IsRequired = true)]
        public HeaderConsistency Header { get; set; } = new HeaderConsistency() { Name = string.Empty, ConsistencyDisplay = ConsistencyDisplay.Brand };

        /// <summary>
        /// Строчки таблицы консистенции
        /// </summary>
        [DataMember(IsRequired = true)]
        public List<RowConsistency> Consistencies { get; set; } = new List<RowConsistency>();

        #region ICloneable

        /// <summary>Копирование</summary>
        /// <returns></returns>
        public Consistency Clone()
        {
            return new Consistency()
            {
                Header = Header?.Clone() ?? new HeaderConsistency() { Name = string.Empty },
                Consistencies = Consistencies.ConvertAll(p => p.Clone()),
            };
        }

        #endregion ICloneable
    }
}
