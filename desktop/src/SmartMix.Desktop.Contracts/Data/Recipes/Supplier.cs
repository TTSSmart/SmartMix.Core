using System.Runtime.Serialization;

namespace BSU.API.Data.Recipes
{
    /// <summary>
    /// Поставщик
    /// </summary>
    [DataContract]
    public class Supplier : BaseInfo, ICloneable<Supplier>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// </summary>
        public Supplier() : base()
        {
            Phone = string.Empty;
        }

        #region Properties

        /// <summary>
        /// Телефон
        /// </summary>
        [DataMember(IsRequired = false)]
        public string Phone {  get; set; }

        #endregion

        #region ICloneable Members

        /// <inheritdoc/>
        public Supplier Clone()
        {
            var clone = (Supplier)MemberwiseClone();
            return clone;
        }

        #endregion ICloneable Members
    }
}
