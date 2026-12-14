namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Дополнительный фильтр для отчета "Расход по материалу"
    /// </summary>
    [DataContract]
    public class ComponentFilter
    {
        /// <summary>
        /// Название материала.
        /// Учитывается только в отчете "Расход по материалу".
        /// </summary>
        [DataMember]
        public string Name { get; set; }

        /// <summary>
        /// Минимальная фактическая погрешность в процентах.
        /// Учитывается только в отчете "Расход по материалу".
        /// </summary>
        [DataMember]
        public double? InnacuraceFrom { get; set; }

        /// <summary>
        /// Максимальная фактическая погрешность в процентах.
        /// Учитывается только в отчете "Расход по материалу".
        /// </summary>
        [DataMember]
        public double? InnacuraceTo { get; set; }

        /// <summary>
        /// Признак инвертирования диапазона погрешности.
        /// Значение <see langword="false"/>, если факт. погрешность выбирается внутри диапазона [<see cref="InnacuraceFrom"/>;<see cref="InnacuraceTo"/>];
        /// значение <see langword="true"/>, если факт. погрешность выбирается за пределами диапазона [<see cref="InnacuraceFrom"/>;<see cref="InnacuraceTo"/>];
        /// </summary>
        [DataMember]
        public bool Invert { get; set; }
    }
}
