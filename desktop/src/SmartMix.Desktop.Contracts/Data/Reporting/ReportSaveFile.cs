namespace BSU.API.Data.Reporting
{
    using System.Runtime.Serialization;

    /// <summary>Автоформируемый отчет</summary>
    [DataContract]
    public class ReportSaveFile : BaseInfo, ICloneable<ReportSaveFile>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// </summary>
        public ReportSaveFile()
        {
            Name = string.Empty;
        }

        /// <summary>
        /// Тип отчета
        /// </summary>
        [DataMember(IsRequired = true)]
        public ReportType ReportType { get; set; }

        /// <summary>
        /// Включить формирование отчета за предыдущие сутки.
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsDay { get; set; }

        /// <summary>
        /// Включить формирование отчета за текущий месяц.
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsMonth { get; set; }

        /// <summary>
        /// Абсолютный путь к файлу сохранения.
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Url { get; set; }

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns></returns>
        public new ReportSaveFile Clone()
        {
            return (ReportSaveFile)MemberwiseClone();
        }

    }
}
