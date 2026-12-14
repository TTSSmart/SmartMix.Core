using System;
using System.Runtime.Serialization;

namespace BSU.API.Data.Consistences
{
    /// <summary>Хранимые данные консистенции замеса </summary>
    [DataContract]
    public class ReportsInfoBatchConsistency
    {
        /// <summary>Хранимые данные консистенции замеса </summary>
        public ReportsInfoBatchConsistency()
        {
            StartTime = new DateTime();
            EndTime = new DateTime();
            Value = new byte[] { };
        }

        /// <summary>Начало записи</summary>
        [DataMember(IsRequired = true)]
        public DateTime StartTime { get; set; }

        /// <summary>Конец записи</summary>
        [DataMember(IsRequired = true)]
        public DateTime EndTime { get; set; }

        /// <summary>Значения</summary>
        [DataMember(IsRequired = true)]
        public byte[] Value { get; set; }

        /// <summary>Номер замеса</summary>
        [DataMember(IsRequired = true)]
        public int BatchNum { get; set; }

        /// <summary>Номер заявки</summary>
        [DataMember(IsRequired = true)]
        public int AppNum { get; set; }

        /// <summary>Номер консистенции</summary>
        [DataMember(IsRequired = true)]
        public string ConsistencyIdRow { get; set; }
    }
}
