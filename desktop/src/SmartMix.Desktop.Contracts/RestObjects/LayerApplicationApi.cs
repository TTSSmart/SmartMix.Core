namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Слой заявки
    /// </summary>
    [DataContract]
    public class LayerApplicationApi 
    {
        /// <summary>
        /// Порядковый номер слоя
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>
        /// Плановый объем бетона к приготовлению, или заказанный объём по рецепту, куб.м.
        /// </summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>Текущий выполненный объем, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float CurVolume { get; set; }

        /// <summary>Фактический (расчетный) объем, куб.м.</summary>
        [DataMember]
        public float FactVolume { get; set; }

        /// <summary>Статус слоя</summary>
        [DataMember(IsRequired = true)]
        public LayerStatus Status { get; set; }

        /// <summary>Общее количество выполненных замесов для данного слоя.</summary>
        [DataMember(IsRequired = true)]
        public int BatcherPerformed { get; set; }

        /// <summary>Рецепт</summary>
        [DataMember(IsRequired = true)]
        public RecipeApi Recipe { get; set; }

        /// <inheritdoc/>
        public static explicit operator LayerApplicationApi(LayerApplication obj)
        {
            if (obj == null) return null;

            return new LayerApplicationApi()
            {
                Number = obj.Number,

                Volume = obj.Volume,
                CurVolume = obj.CurVolume,
                FactVolume = obj.FactVolume,

                Status = obj.Status,
                BatcherPerformed = obj.BatcherPerformed,
                Recipe = (RecipeApi)obj.Recipe
               
            };
        }

        /// <summary>
        /// Приводит слой заявки SmartMix к модели типа <see cref="LayerApplicationApi"/>.
        /// </summary>
        /// <param name="obj">Слой заявки SmartMix.</param>
        /// <param name="ignore">
        /// Значение <see langword="true"/>, если это не архивная запись и игнорируется значение поля <see cref="BaseInfo.OldId"/>;
        /// значение <see langword="false"/>, если это архивная запись и в качестве идентификатора объекта нужно передать справочное значение <see cref="BaseInfo.OldId"/>.
        /// </param>
        /// <remarks>Не рекомендуется сравнивать old_id c 0 из-за наличия служебных записей.</remarks>
        public static LayerApplicationApi ConvertFrom(LayerApplication obj, bool ignore = true)
        {
            if (obj == null) return null;

            return new LayerApplicationApi()
            {
                Number = obj.Number,

                Volume = obj.Volume,
                CurVolume = obj.CurVolume,
                FactVolume = obj.FactVolume,

                Status = obj.Status,
                BatcherPerformed = obj.BatcherPerformed,
                Recipe = RecipeApi.ConvertFrom(obj.Recipe, ignore)

            };
        }
    }
}
