namespace BSU.API.Data
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Указывает на источник настроек времени перемешивания бетонной смеси на смесителе.
    /// </summary>
    [DataContract]
    public enum MixTimeMode
    {
        /// <summary>
        /// Источник не указан или не определён.
        /// </summary>
        [Description("")]
        [EnumMember]
        None = -1,

        /// <summary>
        /// Взять значение из набора настроек смесителя по рецепту.
        /// </summary>
        [Description("По рецепту")]
        [EnumMember]
        ByRecipe = 0,

        /// <summary>
        /// Взять указанное значение, или значение по умолчанию для всех видов бетонной смеси.
        /// </summary>
        [Description("Указанное")]
        [EnumMember]
        Common = 1
    }
}
