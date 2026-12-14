namespace BSU.API
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Структура описания периода времени.
    /// </summary>
    [DataContract]
    public struct RangeDateTime
    {
        /// <summary>
        /// Дата с.
        /// </summary>
        [DataMember]
        public DateTime From { get; set; }

        /// <summary>
        /// Дата по.
        /// </summary>
        [DataMember]
        public DateTime To { get; set; }
    }
}