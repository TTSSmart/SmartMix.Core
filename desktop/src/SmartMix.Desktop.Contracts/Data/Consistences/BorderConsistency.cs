using System.Runtime.Serialization;

namespace BSU.API.Data.Consistences
{
    /// <summary>Интервала значений (от до) </summary>
    [DataContract]
    public class BorderConsistency : ICloneable<BorderConsistency>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса для указанного интервала значений.
        /// </summary>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        public BorderConsistency(float min, float max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>Минимальное значение.</summary>
        [DataMember(IsRequired = true)]
        public float Min { get; set; }

        /// <summary>Максимальное значение.</summary>
        [DataMember(IsRequired = true)]
        public float Max { get; set; }

        #region ICloneable
        /// <summary>Копирование</summary>
        public BorderConsistency Clone()
        {
            return (BorderConsistency)MemberwiseClone();
        }
        #endregion
    }
}
