namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Reporting;

    /// <summary>
    /// Отчет о показаниях датчика учета материала на бункере
    /// </summary>
    public class BunkerConsumptionReportApi // todo добавить итоговые значения
    {
        /// <summary>
        /// Возвращает или задаёт дату снятия показания в формате  yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// Тип показания: загрузка материала или расход материала.
        /// </summary>
        /// <value>Направление операции: приход или расход.</value>
        public BunkerLevelType Type { get; set; }

        /// <summary>
        /// Значение при загрузке материала:
        /// </summary>
        /// <value>Вычисляется как -1 * (startValue - remains)</value>
        public float Load { get; set; }

        /// <summary>
        /// Возвращает или задаёт значение при расходе материала.
        /// </summary>
        /// <value>Вычисляется как (startValue - remains)</value>
        public float Consumption { get; set; }

        /// <summary>
        /// Показание датчика.
        /// </summary>
        public float Remains { get; set; }

        ///// <summary>
        ///// Возвращает или задаёт ID/номер заявки.
        ///// </summary>
        ///// <value>Значение 0: загрузка в бункер.</value>
        //public int ApplicationNumber { get; set; }

        ///// <summary>
        ///// Возвращает или задаёт номер замеса.
        ///// </summary>
        //public int BatchNumber { get; set; }

        /// <inheritdoc/>
        public static explicit operator BunkerConsumptionReportApi(BunkerConsumptionReport obj)
        {
            if (obj == null) return null;
            
            return new BunkerConsumptionReportApi()
            {
                Date = obj.Date.ToString(Constants.Text.DateTimePattern),
                Type = obj.Type,
                Load = obj.Load,
                Consumption = obj.Consumption,
                Remains = obj.Remains,
                //ApplicationNumber = obj.ApplicationNumber,
                //BatchNumber = obj.BatchNumber,
            };
        }
    }
}