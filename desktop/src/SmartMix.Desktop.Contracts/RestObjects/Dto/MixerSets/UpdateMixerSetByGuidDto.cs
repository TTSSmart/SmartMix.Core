namespace BSU.API.Data.RestObjects.Dto.MixerSets
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Набор настроек для смесителя c GUID
    /// </summary>
    [DataContract]
    public class UpdateMixerSetByGuidDto : UpdateMixerSetDto
    {
        /// <summary>
        /// Уникальный внешний идентификатор типа <see cref="Guid"/>.
        /// </summary>
        [DataMember]
        public string Guid { get; set; }
    }
}
