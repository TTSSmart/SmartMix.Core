namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Recipes;
    using System.Runtime.Serialization;

    /// <summary>
    /// Структура рецепта 
    /// </summary>
    [DataContract]
    public class RecipeStructureApi
    {
        /// <summary>Идентификатор компонента</summary>
        [DataMember(IsRequired = true)]
        public int ComponentId { get; set; }

        /// <summary>Наименование компонента</summary>
        [DataMember]
        public string ComponentName { get; set; }

        /// <summary>Вес/количество/объём</summary>
        [DataMember(IsRequired = true)]
        public float Amount { get; set; }

        /// <summary>
        /// Порядок дозирования компонента в рамках одного дозатора. 
        /// Первым будет дозироваться компонент с меньшим значением <see cref="MixOrder"/>.
        /// В редакторе рецептов порядок дозирования компонентов идёт слева направо.
        /// </summary>
        /// <remarks>При значении 0 компоненты будут проиндексированы автоматически.</remarks>
        [DataMember(IsRequired = true)]
        public int MixOrder { get; set; }

        /// <inheritdoc/>
        public static explicit operator RecipeStructureApi(RecipeStructure obj)
        {
            if (obj == null) return null;

            return new RecipeStructureApi()
            {
                ComponentId = obj.ComponentId,
                ComponentName = obj.ComponentName,
                Amount = obj.Amount,
                MixOrder = obj.MixOrder
            };
        }
    }
}