namespace BSU.API.Data
{
    using BSU.API.Data.RestObjects;
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Представляет класс описания слоя заявки по продукции.
    /// </summary>    
    [DataContract]
    public class LayerProduct : BaseInfo, ICloneable<LayerProduct>, IComparable<LayerProduct>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// </summary>
        public LayerProduct()
        {
            Recipe = new BaseInfo();
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса по указанным параметрам.
        /// </summary>
        /// <param name="layer">Слой заявки</param>
        public LayerProduct(LayerProductApi layer)
        {
            Number = layer.Number;
            Volume = layer.Volume;
            Recipe = layer.Recipe;
        }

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

        #region ICloneable

        /// <summary>
        /// Клонирование объекта
        /// </summary>
        /// <returns></returns>
        public new LayerProduct Clone()
        {
            var layer = (LayerProduct)MemberwiseClone();
            layer.Recipe = Recipe.Clone();
            return layer;
        }

        #endregion

        #region IComparable

        /// <summary>
        /// Сортировка по номеру слоя
        /// </summary>
        /// <param name="other">слой</param>
        /// <returns></returns>
        public int CompareTo(LayerProduct other)
            => Number.CompareTo(other.Number);

        #endregion
    }
}
