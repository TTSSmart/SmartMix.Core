namespace BSU.API.Models
{
    using System;

    /// <summary>Данные по оперативной корректировке заявки.</summary>
    public class OperationalCorrectReport 
    {
        /// <summary>Номер заявки</summary>
        public uint AppNumber { get; set; }

        /// <summary>Дата и время операции</summary>
        public DateTime DateTime { get; set; }

        /// <summary>
        /// Возвращает или задаёт данные компонента.
        /// </summary>
        public BaseComponent Component { get; set; }

        /// <summary>Данные пользователя </summary>
        public BaseData User { get; set; }

        /// <summary>Планируемый вес по рецепту, в кг</summary>
        public int Weight { get; set; } // todo поменять на float !!

        /// <summary>Корректировка веса, в кг</summary>
        public int Correct { get; set; }

        /// <summary>
        /// Возвращает актуальный вес после корректировки, в кг.
        /// </summary>
        public int ActualWeight
        {
            get
            {
                return Weight + Correct;
            }
        }
    }
}
