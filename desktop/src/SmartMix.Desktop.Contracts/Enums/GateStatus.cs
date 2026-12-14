namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Состояние затвора
    /// </summary>
    [DataContract]
    public enum GateStatus
    {
        /// <summary>
        /// Закрыт
        /// </summary>
        [EnumMember]
        Close,

        /// <summary>
        /// Открыт
        /// </summary>
        [EnumMember]
        Open
    }
}
