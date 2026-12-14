namespace BSU.API.Data
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    ///Указывает на тип источника данных для заявки по настраиваемым автосигналам на смесителе.
    /// </summary>
    [DataContract]
    public enum WorkType
    {
        /// <summary>
        /// Заявка по рецепту
        /// </summary>
        [Description("Заявка по рецепту")]
        [EnumMember]
        Recipe,

        /// <summary>
        /// Заявка по продукту
        /// </summary>
        [Description("Заявка по продукту")]
        [EnumMember]
        Product
    }
}
