namespace BSU.API.Data.RestObjects
{
    using BSU.API.Models;
    using System.Runtime.Serialization;

    /// <summary>
    /// Отчет о дозировании компонентов по замесу
    /// </summary>
    [DataContract]
    public class DosingBatchReportApi
    {
        /// <summary>Номер замеса</summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }
        
        /// <summary>Объем замеса</summary>
        [DataMember(IsRequired = true)]
        public double Volume { get; set; }
        
        /// <summary>Время начала в формате "yyyy-MM-dd HH:mm:ss"</summary>
        [DataMember(IsRequired = true)]
        public string StartTime { get; set; }
       
        /// <summary>Время окончания в формате "yyyy-MM-dd HH:mm:ss"</summary>
        [DataMember(IsRequired = true)]
        public string EndTime { get; set; }
      
        /// <summary>Список отдозированных материалов</summary>
        [DataMember(IsRequired = true)]
        public DosingBatchMaterialReportApi[] Materials { get; set; }

        /// <inheritdoc/>
        public static explicit operator DosingBatchReportApi(DosingBatchReport obj)
        {
            if (obj == null) return null;

            return new DosingBatchReportApi()
            {
                Number = obj.Number,
                Volume = obj.Volume,
                StartTime = obj.StartTime.ToString(Constants.Text.DateTimePattern),
                EndTime = obj.EndTime.ToString(Constants.Text.DateTimePattern),
                Materials = obj.Materials.ConvertAll(x => (DosingBatchMaterialReportApi)x).ToArray()
            };
        }
    }
}