using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// 
    /// </summary>
    [DataContract]
    public class ApplicationCalibMixerHum : ICloneable<ApplicationCalibMixerHum>
    {

        /// <summary>Признак калибровка рецепта</summary>
        [DataMember(IsRequired = true)]
        public bool IsCalibRecipe { get; set; }

        /// <summary>Уровень калибровки: минимальный/средний/максимальный</summary>
        [DataMember(IsRequired = true)]
        public LevelHumidity Level { get; set; }

        /// <summary>
        /// Объём воды для калибровки рецепта
        /// </summary>
        [DataMember(IsRequired = true)]
        public float VolumeWater { get; set; }

        /// <summary>
        /// Калибровка объём воды берется по рецепту. С корректировкой влажности инертных материалов
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsCalibWaterRecipe { get; set; }

        #region ICloneable Members

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns></returns>
        public ApplicationCalibMixerHum Clone()
            => (ApplicationCalibMixerHum)MemberwiseClone();

        #endregion Members
    }
}
