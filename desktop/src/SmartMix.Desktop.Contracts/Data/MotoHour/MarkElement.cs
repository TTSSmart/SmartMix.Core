namespace BSU.API.Data.MotoHour
{
    using System.Runtime.Serialization;

    /// <summary>Марка элементов для моточасов.</summary>
    [DataContract]
    public class MarkElement : BaseInfo, ICloneable<MarkElement>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public MarkElement()
        {
        }

        /// <summary>Тип элемента</summary>
        [DataMember(IsRequired = true)]
        public int Type { get; set; }

        /// <inheritdoc/>
        public new MarkElement Clone()
        {
            return (MarkElement)MemberwiseClone();
        }
    }
}
