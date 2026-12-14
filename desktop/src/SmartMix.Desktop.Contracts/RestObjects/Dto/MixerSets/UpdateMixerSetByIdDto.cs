namespace BSU.API.Data.RestObjects.Dto.MixerSets
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Набор настроек для смесителя 
    /// </summary>
    /// <remarks>REST API</remarks>
    [DataContract]
    public class UpdateMixerSetByIdDto : UpdateMixerSetDto
    {
        /// <summary>Ключ SmartMix Id</summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }
    }
}
