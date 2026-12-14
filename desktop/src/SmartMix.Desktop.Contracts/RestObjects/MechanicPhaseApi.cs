namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Phase;
    using System.Runtime.Serialization;

    /// <summary>
    /// Смена состояния фаз работы механизмов
    /// </summary>
    [DataContract]
    public class MechanicPhaseApi
    {
        public MechanicPhaseApi(MechanicPhase mechanic) : this()
        {
            Mechanic = mechanic.Mechanic;
            ApplicationId = mechanic.AppNumber;
            BatchNumber = mechanic.BatchNumber;
            Phase = mechanic.Phase;
            DateTime = mechanic.DateTime.ToString(Constants.Text.DateTimePattern);
        }

        public MechanicPhaseApi()
        {
            Mechanic = new Mechanic();
        }

        /// <summary> Механизма </summary>
        [DataMember(IsRequired = true)]
        public Mechanic Mechanic
        {
            get; set;
        }


        /// <summary> Номер заявки </summary>
        [DataMember(IsRequired = true)]
        public int ApplicationId
        {
            get; set;
        }

        /// <summary> Номер замеса </summary>
        [DataMember(IsRequired = true)]
        public int BatchNumber
        {
            get; set;
        }


        /// <summary> Фаза </summary>
        [DataMember(IsRequired = true)]
        public int Phase
        {
            get; set;
        }

        /// <summary> Время смены ToString("yyyy-MM-dd HH:mm:ss");</summary>
        [DataMember(IsRequired = true)]
        public string DateTime
        {
            get; set;
        }

        public static explicit operator MechanicPhaseApi(MechanicPhase rs)
        {
            if (rs == null)
            {
                return null;
            }
            return new MechanicPhaseApi(rs);
        }
    }
}