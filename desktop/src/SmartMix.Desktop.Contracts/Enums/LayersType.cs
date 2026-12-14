namespace BSU.API.Data
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Ссылка на смеситель для автосигнала
    /// </summary>
    [DataContract]
    public enum LayersType
    {
        /// <summary>Смеситель 1</summary>
        /// <value>Реальный номер смесителя: 1</value>
        [Description("Смеситель 1")]
        [EnumMember]
        Mixer1 = 1,

        /// <summary>Смеситель 2</summary>
        /// <value>Реальный номер смесителя: 2</value>
        [Description("Смеситель 2")]
        [EnumMember]
        Mixer2 = 2
    }
}
