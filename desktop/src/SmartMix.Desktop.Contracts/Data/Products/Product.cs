using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// Продукция
    /// </summary>
    [DataContract]
    public class Product : ProductBase, ICloneable<Product>
    {
        /// <summary>
        /// Слои изделия
        /// </summary>
        [DataMember(IsRequired = true)]
        public LayerProduct[] Layers { get; set; }

        #region ICloneable

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns>Клон</returns>
        public new Product Clone()
        {
            var product = (Product)MemberwiseClone();
            product.Layers = (LayerProduct[])Layers.Clone();
            return product;
        }

        #endregion
    }
}
