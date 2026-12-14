namespace BSU.API.Data.Reporting
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Класс описания записи о показаниях датчика учета материала на бункере.
    /// </summary>
    [KnownType(typeof(BunkerConsumptionReportExt))]
    [DataContract]
    public class BunkerConsumptionReport
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public BunkerConsumptionReport()
        {
        }

        /// <summary>
        /// Возвращает или задаёт дату снятия показания.
        /// </summary>
        [DataMember]
        public DateTime Date { get; set; }

        /// <summary>
        /// Тип показания: загрузка материала или расход материала.
        /// </summary>
        /// <value>Направление операции: приход или расход.</value>
        [DataMember]
        public BunkerLevelType Type { get; set; }

        /// <summary>
        /// Значение при загрузке материала:
        /// </summary>
        /// <value>Вычисляется как -1 * (startValue - remains)</value>
        [DataMember]
        public float Load { get; set; }

        /// <summary>
        /// Возвращает или задаёт значение при расходе материала.
        /// </summary>
        /// <value>Вычисляется как (startValue - remains)</value>
        [DataMember]
        public float Consumption { get; set; }

        /// <summary>
        /// Показание датчика.
        /// </summary>
        [DataMember]
        public float Remains { get; set; }

        /// <summary>
        /// Возвращает или задаёт ID/номер заявки.
        /// </summary>
        /// <value>Значение 0: загрузка в бункер.</value>
        [DataMember]
        public int ApplicationNumber { get; set; }

        /// <summary>
        /// Возвращает или задаёт номер замеса.
        /// </summary>
        [DataMember]
        public int BatchNumber { get; set; }
    }
}