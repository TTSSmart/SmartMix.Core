namespace BSU.API.Data.Reporting
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Представляет класс описания информации по материалу замеса с доп. информацией по дозирующим бункерам.
    /// </summary>
    [DataContract]
    public class BatchReportMaterialExt : BatchReportMaterial
    {
        /// <summary>
        /// Номер бункера, с которого происходило дозирование материала.
        /// </summary>
        [DataMember]
        public int BunkerNumber { get; set; }
    }
}
