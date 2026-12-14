namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Базовый фильтр
    /// </summary>
    [KnownType(typeof(ApplicationFilterApi))]
    [KnownType(typeof(ReportFilter))]
    [DataContract]
    public abstract class BaseFilter
    {
        /// <summary>Дата и время и начала выполнения заявки в формате yyyy-MM-dd HH:mm:ss</summary>
        [DataMember]
        public string StartDate { get; set; }

        /// <summary>
        /// Дата и время окончания выполнения заявки в формате yyyy-MM-dd HH:mm:ss.
        /// </summary>
        [DataMember]
        public string EndDate { get; set; }

        ///// <summary>
        ///// Указывает на предпочтительный порядок сортировки.
        ///// </summary>
        ///// <value>Значение по умолчанию: <see cref="DataSortDirection.Asc"/>.</value>
        //[DataMember]
        //public DataSortDirection SortDirection { get; set; }
    }
}
