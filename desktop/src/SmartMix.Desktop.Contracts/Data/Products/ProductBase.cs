namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Изделие базовая информация 
    /// </summary>
    [DataContract]
    [KnownType(typeof(Product))]
    public class ProductBase : BaseInfo, ICloneable<ProductBase>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public ProductBase()
        {
            Volume = 0.1f;
        }

        /// <summary>
        /// Объем изделия
        /// </summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        #region ICloneable

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns>Клон</returns>
        public new ProductBase Clone()
        {
            return (ProductBase)MemberwiseClone();
        }
        #endregion

    }
}
