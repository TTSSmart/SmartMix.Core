namespace BSU.API.Data.Recipes
{
    using BSU.API.Data.RestObjects;
    using System.Runtime.Serialization;

    /// <summary>
    /// Класс описания элемента структуры рецепта. 
    /// </summary>
    [DataContract]
    public class RecipeStructure : ICloneable<RecipeStructure>  
    {
        //private ICalculator<float> _humidityCalculator; 

        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public RecipeStructure()  //ToDo: Подставить формулу для пересчёта по влажности
        {
            Component = new Component();
        }

        #region Properties

        /// <summary>Идентификатор рецепта</summary>
        [DataMember(IsRequired = true)]
        public int RecipeId { get; set; }

        /// <summary>Идентификатор компонента</summary>
        [DataMember(IsRequired = true)]
        public int ComponentId { get; set; }  // todo избыточное свойство наряду с Component

        /// <summary>Наименование компонента</summary>
        [DataMember(IsRequired = true)]
        public string ComponentName { get; set; }

        /// <summary>Вес/количество/объём</summary>
        [DataMember(IsRequired = true)]
        public float Amount { get; set; }

        /// <summary>Пересчитанное значение с корректировкой по влажности</summary>
        [DataMember(IsRequired = true)]
        public float RecalculatedAmount { get; set; }

        /// <summary>Пересчитанное значение с корректировкой по плотности</summary>
        [DataMember(IsRequired = true)]
        public float RecalculatedAmount2 { get; set; }

        /// <summary>
        /// Порядок дозирования компонента в рамках одного дозатора. 
        /// Первым будет дозироваться компонент с меньшим значением <see cref="MixOrder"/>.
        /// В редакторе рецептов порядок дозирования компонентов идёт слева направо.
        /// </summary>
        /// <remarks>При значении 0 компоненты будут проиндексированы автоматически.</remarks>
        [DataMember(IsRequired = true)]
        public int MixOrder { get; set; }
        
        /// <summary>Корректировка, в кг</summary>
        [DataMember(IsRequired = true)]
        public float Correct { get; set; }

        /// <summary>
        /// Флаг изменения корректировки
        /// </summary>
        [DataMember]
        public bool IsSetCorrect { get; set; } // todo так работать не будет

        /// <summary>Информация по компоненту/материалу.</summary>
        [DataMember(IsRequired = true)]
        public Component Component { get; set; } // todo избыточное свойство наряду с ComponentId?

        #endregion Properties

        /// <inheritdoc/>
        public RecipeStructure Clone()
        {
            return new RecipeStructure
            {
                RecipeId = RecipeId,
                ComponentId = ComponentId,
                ComponentName = ComponentName,
                Amount = Amount,
                RecalculatedAmount = RecalculatedAmount,
                RecalculatedAmount2 = RecalculatedAmount2,
                MixOrder = MixOrder,
                Correct = Correct,
                Component = Component?.Clone()
            };
        }

        /// <summary>
        /// Возвращает результат сравнения с заданным объектом
        /// </summary>
        /// <param name="structure"></param>
        /// <returns></returns>
        public bool Compare(RecipeStructure structure)
        {
            if (structure == null)
                return false;

            return RecipeId == structure.RecipeId &&
                   ComponentId == structure.ComponentId &&
                   Amount.Equals(structure.Amount) &&
                   Correct.Equals(structure.Correct) &&
                   RecalculatedAmount.Equals(structure.RecalculatedAmount) &&
                   MixOrder == structure.MixOrder;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        public static explicit operator RecipeStructure(RecipeStructureApi model)
        {
            if (model == null) return null;

            return new RecipeStructure()
            {
                ComponentId = model.ComponentId, 
                //Component = new Component() { Id = model.ComponentId}, // todo почему не прокидываем ID?
                ComponentName = model.ComponentName,
                Amount = model.Amount,
                MixOrder = model.MixOrder
            };
        }
    }
}