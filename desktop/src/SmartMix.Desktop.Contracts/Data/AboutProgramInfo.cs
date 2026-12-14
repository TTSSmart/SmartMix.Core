namespace BSU.API.Data
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    
    /// <summary>
    /// Дополнительная информация о программе для лицензии.
    /// </summary>
    [DataContract]
    public class AboutProgramInfo
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public AboutProgramInfo()
        {
            PlcVersion = string.Empty;
            ObjectName = string.Empty;
            PhonesBook = new Dictionary<Phones, string>
            {
                  {Phones.ASU1, "-" },
                  {Phones.ASU2, "-" },
                  {Phones.Menedgers, "-" },
                  {Phones.CurrentManager, "-" },
                  {Phones.Support, "-" },
            };
            CompanyInfo = new Dictionary<CompanyContacts, string>
            {
                {CompanyContacts.Mail, "-" },
                {CompanyContacts.CompanyName, "-" },
                {CompanyContacts.CompanyAdr, "-" },
                {CompanyContacts.ReportName, "-" },
            };
        }

        /// <summary>
        /// Контактная информация.
        /// </summary>
        [DataMember(IsRequired = true)]
        public Dictionary<Phones, string> PhonesBook { get; set; }

        /// <summary>
        /// Информация о компании-разработчике.
        /// </summary>
        [DataMember(IsRequired = true)]
        public Dictionary<CompanyContacts, string> CompanyInfo { get; set; }

        /// <summary>
        /// Номер версии контроллера ПЛК.
        /// </summary>
        [DataMember(IsRequired = true)]
        public string PlcVersion { get; set; }

        /// <summary>
        /// Уникальное полное название объекта вместе с кодом.
        /// </summary>
        /// <example>240702001 Стрела</example>
        [DataMember(IsRequired = true)]
        public string ObjectName { get; set; }

        /// <summary>
        /// Основной номер телефона менеджера проекта.
        /// </summary>
        
        [DataMember(IsRequired = true)]
        public string PhoneNumber1 { get; set; }
    }
}