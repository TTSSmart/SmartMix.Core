using System.Runtime.Serialization;

namespace BSU.API.Data.Consistences
{
    /// <summary>
    /// Класс описания кривой линии в таблице консистенции.
    /// </summary>
    [DataContract]
    public class RowConsistency : ICloneable<RowConsistency>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public RowConsistency()
        {
        }

        /// <summary>Уникальный номер в таблице БД</summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; } = -1;

        /// <summary>Осадка конуса, указывается в сантиметрах</summary>
        [DataMember(IsRequired = true)]
        public BorderConsistency Ok { get; set; } = new BorderConsistency(0, 0);

        /// <summary>Марка подвижности</summary>
        [DataMember(IsRequired = true)]
        public ConsistencyType Type { get; set; } = ConsistencyType.None;

        /// <summary>Граница мощности</summary>
        [DataMember(IsRequired = true)]
        public BorderConsistency PowerLimit { get; set; } = new BorderConsistency(0, 0);

        /// <summary>Допустимая граница мощности</summary>
        [DataMember(IsRequired = true)]
        public BorderConsistency PermissiblePowerLimit { get; set; } = new BorderConsistency(0, 0);

        /// <summary>
        /// Возвращает строку описания для указанного вида отображения консистенции.
        /// </summary>
        /// <param name="cd">Вид отображения таблицы консистенции.</param>
        /// <returns>Строка описания консистенции.</returns>
        public string ToShortString(ConsistencyDisplay cd)
        {
            return cd == ConsistencyDisplay.Brand
                ? Helpers.Helper.GetEnumDescription(Type)
                : Ok.Min.ToString("0.0");
        }

        /// <summary>
        /// Возвращает строку описания для указанного вида отображения консистенции.
        /// </summary>
        /// <param name="cd">Вид отображения таблицы консистенции.</param>
        /// <returns>Строка описания консистенции.</returns>
        public string ToLongString(ConsistencyDisplay cd)
        {
            string prefix = cd == ConsistencyDisplay.Brand
                ? Helpers.Helper.GetEnumDescription(Type)
                : Ok.Min.ToString("0.0");

            return $"{prefix} [{PowerLimit.Min.ToString("0.0")} - {PowerLimit.Max.ToString("0.0")}]";
        }

        #region ICloneable

        /// <summary>Клонирование</summary>
        public RowConsistency Clone()
        {
            var row = (RowConsistency)MemberwiseClone();
            row.PowerLimit = PowerLimit.Clone();
            row.PermissiblePowerLimit = PermissiblePowerLimit.Clone();
            return row;
        }

        #endregion

    }
}
