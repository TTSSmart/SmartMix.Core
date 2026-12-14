namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Слой продукта
    /// </summary>
    [DataContract]
    public class LayerProductApi
    {
        /// <summary>
        /// Номер слоя
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>
        /// Объем бетона к приготовлению
        /// </summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>
        /// Рецепт слоя
        /// </summary>
        [DataMember(IsRequired = true)]
        public BaseInfo Recipe { get; set; }

        /// <inheritdoc/>
        public static explicit operator LayerProductApi(LayerProduct obj)
        {
            if (obj == null) return null;

            return new LayerProductApi()
            {
                Number = obj.Number,
                Volume = obj.Volume,
                Recipe = obj.Recipe
        };           
        }
    }
}
