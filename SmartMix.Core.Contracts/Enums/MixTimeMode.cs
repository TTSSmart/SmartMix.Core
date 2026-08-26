namespace SmartMix.Core.Domain.Enums
{
    /// <summary>
    /// Указывает на источник настроек времени перемешивания бетонной смеси на смесителе.
    /// </summary>
    public enum MixTimeMode
    {
        /// <summary>
        /// Источник не указан или не определён.
        /// </summary>
        None = -1,

        /// <summary>
        /// Взять значение из набора настроек смесителя по рецепту.
        /// </summary>
        ByRecipe = 0,

        /// <summary>
        /// Взять указанное значение, или значение по умолчанию для всех видов бетонной смеси.
        /// </summary>
        Common = 1
    }
}
