namespace BSU.API.Data.Reporting
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Объём про рецепту
    /// </summary>
    [DataContract]
    public class VolumeReport
    {
        /// <summary>Название</summary>
        /// <value>
        /// Название рецепта для отчета <see cref="ReportType.RecipeVolume"/>,
        /// Название заказчика для отчета <see cref="ReportType.ClientVolume"/>.
        /// </value>
        [DataMember]
        public string RecipeName { get; set; }

        /// <summary>Идентификатор</summary>
        /// <value>
        /// ID рецепта для отчета <see cref="ReportType.RecipeVolume"/>,
        /// ID заказчика для отчета <see cref="ReportType.ClientVolume"/>.
        /// </value>
        [DataMember]
        public int RecipeID { get; set; }

        /// <summary>
        /// Возвращает или задаёт виртуальный номер смесителя.
        /// </summary>
        [DataMember]
        public int MixerNumber { get; set; }

        /// <summary>Заказанный объём (по рецепту), куб.м</summary>
        [DataMember]
        public float CubicMetreQuantity { get; set; }

        /// <summary>Фактический (расчетный) объём, куб.м</summary>
        [DataMember]
        public float CubicMetreQuantityFact { get; set; }

        /// <summary>
        /// Возвращает или задаёт текущий, или выполненный объем, куб.м.
        /// </summary>
        [DataMember(EmitDefaultValue = true)]
        public double TotalCurVolume { get; set; }
    }
}