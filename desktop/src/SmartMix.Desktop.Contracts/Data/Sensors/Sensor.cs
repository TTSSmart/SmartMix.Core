namespace BSU.API.Data.Sensors
{
    using System.Runtime.Serialization;

    /// <summary>Сенсор</summary>
    [DataContract]
    public class Sensor : BaseInfo, ICloneable<Sensor>
    {
        /// <summary>
        /// Опрашиваемый регистр
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Register { get; set; }


        /// <summary>
        /// Инверсия
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsInvert { get; set; }

        /// <summary>
        /// Аварии
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsAlarm { get; set; }

        /// <summary>
        /// Позиция Х
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Pos_X { get; set; }

        /// <summary>
        /// Позиция Y
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Pos_Y { get; set; }

        /// <summary>
        /// Цвет
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Color { get; set; }

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns></returns>
        public new Sensor Clone()
        {
            return (Sensor)MemberwiseClone();
        }


    }
}
