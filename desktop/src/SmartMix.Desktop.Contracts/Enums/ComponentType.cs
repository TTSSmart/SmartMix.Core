namespace BSU.API.Data.Recipes
{
    using BSU.Utils.Attributes;
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Тип компонента.
    /// </summary>
    /// <value>См. таблицу type_comp</value>
    /// <remarks>Если для компонента будет вестись учёт материала, то необходимо расширять типы дозаторов (!)</remarks>
    [DataContract]
    public enum ComponentType
    {
        /// <summary>ИМ мелкогравийный</summary>
        [EnumMember]
        [Text("ИМ мелк.")]
        [Description("ИМ")]
        ImFineGravel = 1,

        /// <summary>ИМ крупногравийный</summary>
        [EnumMember]
        [Text("ИМ круп.")]
        [Description("ИМ")]
        ImLargeGravel = 2,

        /// <summary>Цемент</summary>
        [EnumMember]
        [Text("Цемент")]
        [Description("Цемент")]
        Cement = 3,

        /// <summary>Вода</summary>
        [EnumMember]
        [Text("Вода")]
        [Description("Вода")]
        Water = 4,

        /// <summary>ХД</summary>
        [EnumMember]
        [Text("ХД")]
        [Description("ХД")]
        Chemical = 5,

        /// <summary>Пигмент</summary>
        [EnumMember]
        [Text("Пигмент")]
        [Description("Пигмент")]
        Pigment = 6,

        /// <summary>Шлам</summary>
        [EnumMember]
        [Text("Шлам")]
        [Description("Шлам")]
        WaterShlam = 7
    }
}
