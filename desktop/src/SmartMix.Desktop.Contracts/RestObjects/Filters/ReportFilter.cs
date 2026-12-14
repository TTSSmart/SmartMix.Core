namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Фильтр базового отчета
    /// </summary>
    [KnownType(typeof(ApplicationFilterApi))]
    [DataContract]
    public class ReportFilter : BaseFilter
    {
        /// <summary>
        /// Признак выполнения заявки в режиме "Тренажёр".
        /// </summary>
        /// <value>
        /// Значение <see langword="false"/>, если следует отобрать заявки, выполненные в штатном режиме работы, иначе - в режиме тренажера.
        /// </value>
        [DataMember]
        public bool IsTrainMode { get; set; }

        /// <summary>Включить ручные заявки.</summary>
        [DataMember]
        public bool IsManual { get; set; }
    }
}
