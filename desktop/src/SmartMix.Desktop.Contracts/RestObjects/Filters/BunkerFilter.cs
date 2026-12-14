namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Reporting;
    using System.Runtime.Serialization;

    /// <summary>
    /// Дополнительный фильтр для отчета "Расход по бункеру" <see cref="ReportType.ConsumptionByBunker"/>
    /// </summary>
    [DataContract]
    public class BunkerFilter : BaseFilter 
    {
        /// <summary>
        /// Номер сенсора. 
        /// Учитывается только в отчете "Расход по бункеру".
        /// </summary>
        /// <value>Как правило, значение сенсора совпадает с номером бункера.</value>
        [DataMember]
        public int SensorNumber { get; set; }

        /// <summary>
        /// Номер бункера. 
        /// Учитывается только в отчете "Расход по бункеру".
        /// </summary>
        [DataMember]
        public int BunkerNumber { get; set; }

        /// <summary>
        /// Возвращает признак корректно заполненных данных по бункеру.
        /// </summary>
        /// <returns>Значение <see langword="true"/>, если указано хотя бы номер сенсора или номер бункера, иначе - значение <see langword="false"/>.</returns>
        public bool IsCorrect()
        {
            return BunkerNumber > 0 || SensorNumber > 0;
        }
    }
}
