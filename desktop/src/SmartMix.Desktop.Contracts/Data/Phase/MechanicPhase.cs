namespace BSU.API.Data.Phase
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Класс описания состояния работы механизма
    /// </summary>
    [DataContract]
    public class MechanicPhase
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public MechanicPhase()
        {
            Mechanic = new Mechanic();
        }

        /// <summary>Данные механизма.</summary>
        [DataMember(IsRequired = true)]
        public Mechanic Mechanic { get; set; }

        /// <summary>Номер заявки </summary>
        [DataMember(IsRequired = true)]
        public int AppNumber { get; set; }

        /// <summary>Номер замеса </summary>
        [DataMember(IsRequired = true)]
        public int BatchNumber { get; set; }

        /// <summary>Числовой статус дозирующего устройства типа MixerStatus, SkipStatus, DoserStatus</summary>
        [DataMember]
        public int Phase { get; set; }

        /// <summary>Дата и время смены статуса устройства</summary>
        [DataMember]
        public DateTime DateTime { get; set; }
    }
}