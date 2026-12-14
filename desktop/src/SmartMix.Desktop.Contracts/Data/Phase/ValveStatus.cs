namespace BSU.API.Data.Phase
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Состояние затвора.
    /// </summary>
    /// <remarks>Id+Name по устройству</remarks>
    [DataContract]
    public class ValveStatus : BusinessObject
    {
        /// <summary>
        /// Дата и время смены состояния затвора.
        /// </summary>
        [DataMember]
        public DateTime DateTime { get; set; }

        /// <summary>
        /// Состояние затвора.
        /// </summary>
        [DataMember]
        public GateStatus Status { get; set; }

        public bool Equals(ValveStatus other)
        {
            return other.Id == Id && other.Name.Equals(Name);
        }
    }
}
