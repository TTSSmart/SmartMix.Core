using SmartMix.Core.Domain.Enums;

namespace SmartMix.Core.Domain.Entities.Recipe
{
    public class RecipeHumidity
    {
        /// <summary>
        /// Актуальный номер рецепта
        /// </summary>
        public int RecipeId { get; set; }

        /// <summary>
        /// Уровень объёма рецепта 
        /// </summary>
        public LevelHumidity CalibLevelHumidity { get; set; }

        /// <summary>
        /// Влажность
        /// </summary>
        public float MixerHumidity { get; set; }

        /// <summary>
        /// Коэффициент влажности
        /// </summary>
        public float MixerHumidityKoef { get; set; }

        /// <summary>
        /// объём замеса
        /// </summary>
        public float VolumeBatch { get; set; }

        /// <summary>
        ///  Шаг
        /// </summary>
        public float Steep { get; set; }

        /// <summary>
        ///  Набор
        /// </summary>
        public float Ofset { get; set; }

        /// <summary>
        /// Клонирование объекта
        /// </summary>
        /// <returns></returns>
        public new RecipeHumidity Clone()
        {
            return (RecipeHumidity)MemberwiseClone();
        }
    }
}
