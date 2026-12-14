namespace BSU.API.Data.MotoHour
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Модель моточасов
    /// </summary>
    [DataContract]
    public class MotoHours : BaseInfo, ICloneable<MotoHours>
    {
        /// <summary>Инициализирует новый экземпляр класса.</summary>
        public MotoHours() { }

        /// <summary>
        /// Инициализирует новый экземпляр класса по указанным параметрам.
        /// </summary>
        /// <param name="number">Номер объекта</param>
        /// <param name="hours">Время работы в часах</param>
        /// <param name="name">Название объекта</param>
        /// <param name="type">Тип объекта</param>
        /// <param name="totalHours">Общее количество часов</param>
        /// <param name="lineNumber">Номер линии</param>
        public MotoHours(int number, float hours, string name, MotoHoursType type, float totalHours, int lineNumber = 1)
            : this(number, name, type, lineNumber)
        {
            Hours = hours;
            MaxHours = 0;
            TotalHours = totalHours;
        }

        /// <summary>
        ///Инициализирует новый экземпляр класса для указанного объекта.
        /// </summary>
        /// <param name="number">Номер объекта</param>
        /// <param name="name">Название объекта</param>
        /// <param name="type">Тип объекта</param>
        /// <param name="lineNumber">Номер линии</param>
        public MotoHours(int number, string name, MotoHoursType type, int lineNumber = 1)
        {
            Number = number;
            Name = name;
            Hours = 0;
            MaxHours = 0;
            Type = type;
            TotalHours = 0;
            LineNumber = lineNumber;
        }

        #region Свойства

        /// <summary>Номер линии</summary>
        [DataMember(IsRequired = true)]
        public int LineNumber { get; set; }

        /// <summary>Порядковый номер объекта</summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>МотоЧасы</summary>
        [DataMember(IsRequired = true)]
        public float Hours { get; set; }

        /// <summary>Max МотоЧасы</summary>
        [DataMember(IsRequired = true)]
        public float MaxHours { get; set; }

        /// <summary>Тип моточасов</summary>
        [DataMember(IsRequired = true)]
        public MotoHoursType Type { get; set; }

        /// <summary>Общее значение</summary>
        [DataMember(IsRequired = true)]
        public float TotalHours { get; set; }

        /// <summary>Время последнего сброса</summary>
        [DataMember(IsRequired = true)]
        public DateTime ResetTime { get; set; }

        /// <summary>Отображать на главной странице</summary>
        [DataMember(IsRequired = true)]
        public bool IsMain { get; set; }

        #endregion

        #region ICloneable

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns></returns>
        public new MotoHours Clone()
        {
            return (MotoHours)MemberwiseClone();
        }

        #endregion

    }
}