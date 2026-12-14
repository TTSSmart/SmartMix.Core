namespace BSU.API.Data
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Содержимое файла лицензии
    /// </summary>
    [DataContract]
    public class LicenseInfo
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public LicenseInfo()
        {
            Id = string.Empty;
            LicenseFor = string.Empty;
        }

        /// <summary>Уникальный идентификатор системы.</summary>
        /// <value>Аппаратный ключ лицензии.</value>
        [DataMember(IsRequired = true)]
        public string Id { get; set; }

        /// <summary>Наименование получателя: серийный номер.</summary>
        [DataMember(IsRequired = true)]
        public string LicenseFor { get; set; }

        /// <summary>Дата и время выдачи лицензии</summary>
        [DataMember(IsRequired = true)]
        public DateTime StartDateTime { get; set; }

        /// <summary>Дата окончания</summary>
        [DataMember(IsRequired = true)]
        public DateTime? EndDateTime { get; set; }

        /// <summary>Тип лицензии</summary>
        /// <value>Возможные значения:
        /// значение 0, если лицензия выдана на определённый срок действия,
        /// значение 1, если лицензия выдана бессрочно.
        /// </value>
        [DataMember]
        public int Type { get; set; }

        /// <summary>О программе</summary>
        [DataMember(IsRequired = true)]
        public AboutProgramInfo AboutProgramInfo { get; set; }
    }
}
