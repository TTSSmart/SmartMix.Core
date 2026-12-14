using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// Хранимые данные графика тока
    /// </summary>
    [DataContract]
    public class StoredDataColumn : ICloneable<StoredDataColumn>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// </summary>
        public StoredDataColumn()
        {
            Value = new Dictionary<int, IEnumerable<byte>>();
        }

        /// <summary>
        /// Время начала
        /// </summary>
        [DataMember(IsRequired = true)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Время окончания
        /// </summary>
        [DataMember(IsRequired = true)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Значения
        /// </summary>
        [DataMember(IsRequired = true)]
        public Dictionary<int, IEnumerable<byte>> Value { get; set; }

        /// <summary>
        /// Номер замеса
        /// </summary>
        [DataMember(IsRequired = true)]
        public int BatchNum { get; set; }

        /// <summary>
        /// Номер заявки
        /// </summary>
        [DataMember(IsRequired = true)]
        public int AppNum { get; set; }

        /// <summary>
        /// Время паузы
        /// </summary>
        [DataMember(IsRequired = true)]
        public int PauseTime { get; set; }

        /// <inheritdoc/>
        public StoredDataColumn Clone()
        {
            var stored = (StoredDataColumn)MemberwiseClone();
            stored.Value = new Dictionary<int, IEnumerable<byte>>(Value);

            return stored;
        }
    }
}