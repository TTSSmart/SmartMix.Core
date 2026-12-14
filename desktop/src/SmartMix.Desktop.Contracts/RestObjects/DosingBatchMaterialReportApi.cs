namespace BSU.API.Data.RestObjects
{
    using BSU.API.Models;
    using System.Runtime.Serialization;

    /// <summary>
    /// Отчет о загрузке/выгрузке материала замеса в отчете по работе дозатора
    /// </summary>
    [DataContract]
    public class DosingBatchMaterialReportApi
    {
        /// <summary>Дозатор компонента</summary>
        [DataMember(IsRequired = true)]
        public Mechanic Doser { get; set; }

        /// <summary>Название материала </summary>
        [DataMember(IsRequired = true)]
        public string MaterialName { get; set; }

        /// <summary>Дата и время начала загрузки/выгрузки материала в дозатор в формате "yyyy-MM-dd HH:mm:ss"</summary>
        [DataMember]
        public string StartTime { get; set; }

        /// <summary>Дата и время окончания загрузки/выгрузки материала в дозатор в формате "yyyy-MM-dd HH:mm:ss"</summary>
        [DataMember]
        public string EndTime { get; set; }

        /// <inheritdoc/>
        public static explicit operator DosingBatchMaterialReportApi(DosingBatchMaterialReport obj)
        {
            if (obj == null) return null;

            return new DosingBatchMaterialReportApi()
            {
                Doser = obj.Doser,
                MaterialName = obj.Component?.Name,

                StartTime = obj.StartTime.ToString(Constants.Text.DateTimePattern),
                EndTime = obj.EndTime.ToString(Constants.Text.DateTimePattern)
            };
        }
    }
}