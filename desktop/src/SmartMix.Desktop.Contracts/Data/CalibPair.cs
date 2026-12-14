using System;
using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// Пара - ток и значение калибровки
    /// </summary>
    /// <typeparam name="TCurrent"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    [DataContract]
    public class CalibPairBase<TCurrent, TValue>
    {
        /// <summary>
        /// Инициализирует экземпляр значениями по умолчанию
        /// </summary>
        public CalibPairBase()
            : this(default(TCurrent), default(TValue))
        {
        }

        /// <summary>
        /// Инициализирует экземпляр переданными значениями
        /// </summary>
        /// <param name="current">Значение тока</param>
        /// <param name="value">Значение соответствия значению тока</param>
        public CalibPairBase(TCurrent current, TValue value)
        {
            Current = current;
            Value = value;
        }

        /// <summary>
        /// Ток
        /// </summary>
        [DataMember(IsRequired = true)]
        public TCurrent Current { get; set; }

        /// <summary>
        /// Значение соответствие току
        /// </summary>
        [DataMember(IsRequired = true)]
        public TValue Value { get; set; }
    }


    /// <summary>
    /// Пара - ток и значение калибровки
    /// </summary>
    [DataContract]
    public class CalibPair : CalibPairBase<double, double>, ICloneable<CalibPair>
    {
        /// <summary>
        /// Инициализирует экземпляр значениями по умолчанию
        /// </summary>
        public CalibPair()
            : this(default(double), default(double))
        {
        }

        /// <summary>
        /// Инициализирует экземпляр переданными значениями
        /// </summary>
        /// <param name="current">Значение тока</param>
        /// <param name="value">Значение соответствия значению тока</param>
        public CalibPair(double current, double value)
        {
            Current = current;
            Value = value;
        }

        /// <summary>
        /// Создать полную копию объекта.
        /// </summary>
        /// <returns></returns>
        public CalibPair Clone()
        {
            return new CalibPair(Current, Value);
        }
    }

    /// <summary>
    /// Набор пары калибровок-значений и номер
    /// </summary>
    [DataContract]
    public class CalibPairsSet
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным номером сенсора <paramref name="number"/>.
        /// </summary>
        /// <param name="number">Номер аналогового модуля.</param>
        public CalibPairsSet(int number)
            : this(null, number)
        {
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса по указанным параметрам.
        /// </summary>
        /// <param name="pairs">Набор калибровок.</param>
        /// <param name="number">Номер сенсора.</param>
        public CalibPairsSet(CalibPair[] pairs, int number)
        {
            Pairs = pairs ?? Array.Empty<CalibPair>();
            Number = number;
        }

        /// <summary>
        /// Номер сенсора
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>
        /// Пары - ток и значение калибровки
        /// </summary>
        [DataMember(IsRequired = true)]
        public CalibPair[] Pairs { get; set; }
    }
}
