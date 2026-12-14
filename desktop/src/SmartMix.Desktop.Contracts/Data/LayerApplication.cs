namespace BSU.API.Data
{
    using BSU.API.Data.Recipes;
    using BSU.API.Data.RestObjects;
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Представляет класс описания слоя заявки по рецепту.
    /// </summary>
    [DataContract]
    public class LayerApplication : ICloneable<LayerApplication>, IComparable 
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public LayerApplication(): base()
        {
            Recipe = new Recipe();
            Number = 1;
        }

        /// <summary>
        /// Возвращает или задаёт уникальный идентификатор.
        /// </summary>
        [DataMember]
        public int Id { get; set; }

        /// <summary>
        /// Порядковый номер слоя
        /// </summary>
        /// <value>Значение по умолчанию: 1</value>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>
        /// Плановый объем бетона к приготовлению, или заказанный объём по рецепту, куб.м.
        /// </summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>
        /// Максимальный объем на замес.
        /// </summary>
        [DataMember(IsRequired = true)]
        public float Volume_batch { get; set; }

        /// <summary>
        /// Максимальный объем на замес.
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool lastBatchFlagVolume { get; set; }

        /// <summary>Выполненный объем, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float CurVolume { get; set; }

        /// <summary>Фактический расчетный объем с учётом плотности материалов, куб.м.</summary>
        [DataMember]
        public float FactVolume { get; set; }

        /// <summary>Статус слоя</summary>
        [DataMember]
        public LayerStatus Status { get; set; }

        /// <summary>Общее количество выполненных замесов для данного слоя.</summary>
        [DataMember]
        public int BatcherPerformed { get; set; }

        /// <summary>Рецепт</summary>
        [DataMember(IsRequired = true)]
        public Recipe Recipe { get; set; }

        /// <inheritdoc/>
        public new LayerApplication Clone()
        {
            var layer = (LayerApplication)MemberwiseClone();
            layer.Recipe = Recipe.Clone();
            return layer;
        }

        /// <summary>
        /// Сортировка по номеру слоя
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int CompareTo(object obj)
        {
            var other = obj as LayerApplication;

            return Number.CompareTo(other.Number);
        }

        /// <summary>
        /// Конвертирует слой продукции в слой заявки по рецепту.
        /// </summary>
        /// <param name="productLayer">Информация по слою продукции.</param>
        /// <returns>Информация по слою заявки.</returns>
        public static LayerApplication ConvertFrom(LayerProduct productLayer)
        {
            if (productLayer == null) return null;

            return new LayerApplication()
            {
                Id = productLayer.Id,
                Number = productLayer.Number,
                Volume = productLayer.Volume,
                Recipe = Recipe.ConvertFrom(productLayer.Recipe)
            };
        }

        /// <inheritdoc/>
        public static explicit operator LayerApplication(LayerApplicationApi model)
        {
            if (model == null) return null;

            return new LayerApplication()
            {
                CurVolume = model.CurVolume,
                FactVolume = model.FactVolume,
                Status = model.Status,
                BatcherPerformed = model.BatcherPerformed,
                Recipe = (Recipe)model.Recipe,
                Number = model.Number,
                Volume = model.Volume
            };
        }
    }
}
