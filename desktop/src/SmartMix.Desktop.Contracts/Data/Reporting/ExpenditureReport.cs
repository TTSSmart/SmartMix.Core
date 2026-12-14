namespace BSU.API.Data.Reporting
{
    using BSU.API.Data.Recipes;
    using BSU.Utils.Helpers;
    using System;
    using System.Runtime.Serialization;

    /// <summary>Элемент записи отчета по расходу материала</summary>
    [DataContract]
    public class ExpenditureReport : ICloneable<ExpenditureReport>
    {
        /// <summary>
        /// Название материала
        /// </summary>
        [DataMember]
        public string MaterialName { get; set; }

        /// <summary>
        /// ID материала
        /// </summary>
        /// <value>Ссылка на l1_archive_component.id_component</value>
        [DataMember]
        public int MaterialID { get; set; }

        /// <summary>
        /// ID исходного материала
        /// </summary>
        /// <value>Ссылка на component.id_component</value>
        [DataMember]
        public int MaterialOldID { get; set; }

        /// <summary>
        /// Строковое представление типа материала <see cref="ComponentType"/>.
        /// </summary>
        /// <example>ИМ мелкогравийный, ИМ крупногравийный.</example>
        [DataMember]
        public string MaterialType { get; set; }

        /// <summary>
        /// GUID из 1С
        /// </summary>
        ///<value>Значение по умолчанию: <see cref="Guid.Empty"/></value>
        [DataMember]
        public Guid _1CGuid { get; set; }

        /// <summary>
        /// Возвращает или задаёт тип материала.
        /// </summary>
        [DataMember(EmitDefaultValue = true)]
        public ComponentType ComponentType { get; set; }

        /// <summary>
        /// Представляет заглушку для вычислимого свойства "Номинальный расход материала с корректировкой", указывается в кг.
        /// </summary>
        private float _ratedConsumption;

        /// <summary>
        /// Возвращает или задаёт вычислимое свойство "Номинальный расход материала с корректировкой", указывается в кг.
        /// </summary>
        [DataMember]
        public float RatedConsumption
        {
            get
            {
                return (_ratedConsumption = RatedConsumptionWithoutCorrection + ManualCorrection + HumidityCorrection);
            }
            set
            {
                _ratedConsumption = value;
            }
        }

        /// <summary>
        /// Возвращает или задаёт номинальный расход материала без корректировки.
        /// </summary>
        [DataMember]
        public float RatedConsumptionWithoutCorrection { get; set; }

        /// <summary>
        /// Процент дозировки воды
        /// </summary>
        [DataMember]
        public float WaterPerceprion { get; set; }

        /// <summary>
        /// Возвращает или задаёт расход материала в ручном режиме, в кг.
        /// </summary>
        [DataMember]
        public float ManualConsumption { get; set; }

        /// <summary>
        /// Возвращает или задаёт расход материала в автоматическом режиме.
        /// </summary>
        [DataMember]
        public float AutoConsumption { get; set; }

        /// <summary>
        /// Представляет заглушку для вычислимого значения "Фактический расход материала", в кг.
        /// </summary>
        private float _actualConsumption;

        /// <summary>
        /// Возвращает вычислимый фактический расход материала (вычислимое свойство), в кг.
        /// </summary>
        [DataMember]
        public float ActualConsumption
        {
            get
            {
                return (_actualConsumption = AutoConsumption + ManualConsumption);
            }
            set
            {
                _actualConsumption = value;
            }
        }

        /// <summary>
        /// Корректировка в автоматическом режиме.
        /// </summary>
        [DataMember]
        public float AutoCorrection { get; set; }

        /// <summary>
        /// Возвращает или задаёт корректировку в ручном режиме.
        /// </summary>
        [DataMember]
        public float ManualCorrection { get; set; }

        /// <summary>
        /// Возвращает или задаёт корректировку по влажности.
        /// </summary>
        [DataMember]
        public float HumidityCorrection { get; set; }

        /// <summary>
        /// Представляет заглушку для вычислимого свойства "Погрешность автоматики", в кг.
        /// </summary>
        private float _balanceError;

        /// <summary>Возвращает вычислимое свойство "Погрешность автоматики", в кг.</summary>
        [DataMember]
        public float BalanceError
        {
            get
            {
                return (_balanceError = AutoConsumption > 0.001 ? AutoConsumption - RatedConsumptionWithoutCorrection - ManualCorrection - HumidityCorrection : 0);
            }
            set
            {
                _balanceError = value;
            }
        }

        /// <summary>
        /// Представляет заглушку для вычислимого свойства "Относительная погрешность автоматики, %".
        /// </summary>
        private float _balanceErrorPercent;

        /// <summary>
        /// Возвращает вычислимое свойство "Относительная погрешность автоматики, %".
        /// </summary>
        [DataMember]
        public float BalanceErrorPercent
        {
            get
            {
                return (_balanceErrorPercent = RatedConsumption > 0.01 ? CheckValue(BalanceError) : 0);
            }
            set
            {
                _balanceErrorPercent = value;
            }
        }

        /// <summary>
        /// Представляет заглушку для вычислимого свойства "Фактическая погрешность", в кг.
        /// </summary>
        private float _factBalanceError;

        /// <summary>Возвращает вычислимое свойство "Фактическая погрешность", в кг</summary>
        [DataMember]
        public float FactBalanceError
        {
            get
            {
                return (_factBalanceError = ActualConsumption - RatedConsumptionWithoutCorrection - ManualCorrection - HumidityCorrection);
            }
            set
            {
                _factBalanceError = value;
            }
        }

        /// <summary>
        /// Представляет заглушку для вычислимого свойства "Относительная фактическая погрешность, %".
        /// </summary>
        private float _factBalanceErrorPercent;

        /// <summary>
        /// Возвращает вычислимое свойство "Относительная фактическая погрешность, %".
        /// </summary>
        [DataMember]
        public float FactBalanceErrorPercent
        {
            get
            {
                return (_factBalanceErrorPercent = RatedConsumption > 0.01 ? CheckValue(FactBalanceError) : 0);
            }
            set
            {
                _factBalanceErrorPercent = value;
            }
        }

        /// <summary>
        /// Возвращает или задаёт шаблон периода группировки типа Дата.
        /// </summary>
        public string GroupedDate { get; set; }

        /// <summary>
        /// Добавляет к текущим значениям хранимые значения из объекта <paramref name="entity"/>.
        /// </summary>
        /// <param name="entity">Добавляемые значения.</param>
        public void Add(ExpenditureReport entity)
        {
            if (entity == null) return;

            RatedConsumptionWithoutCorrection += entity.RatedConsumptionWithoutCorrection;
            AutoConsumption += entity.AutoConsumption;
            ManualConsumption += entity.ManualConsumption;

            AutoCorrection += entity.AutoCorrection;
            ManualCorrection += entity.ManualCorrection;
            HumidityCorrection += entity.HumidityCorrection;
        }

        /// <summary>
        /// Формирует заголовок группировки периода по указанным параметрам. Возвращает результат выполнения операции.
        /// </summary>
        /// <param name="range">Тип периода.</param>
        /// <param name="dateFrom">Дата с.</param>
        /// <param name="dateTo">Дата по.</param>
        /// <returns>Строковое представление группировки периода.</returns>
        public static string ToGroupHeaderString(RangeTemplateTypes range, DateTime dateFrom, DateTime dateTo)
        {
            switch (range)
            {
                case RangeTemplateTypes.OneHour:
                    return dateFrom.ToString("dd.MM.yyyy HH ч.");

                case RangeTemplateTypes.ThreeHours:
                case RangeTemplateTypes.SixHours:
                //case RangeTemplateTypes.TwelveHours:
                case RangeTemplateTypes.CustomDay:
                    return $"{dateFrom:dd.MM.yyyy HH ч.} - {dateTo:dd.MM.yyyy HH ч.}"; // dateFrom.ToString("dd.MM.yyyy HH ч.") + " - " + dateTo.ToString("dd.MM.yyyy HH ч.");

                case RangeTemplateTypes.TwelveHours:
                    if (dateFrom.Hour <= 12)
                        return $"{dateFrom:dd.MM.yyyy 0 ч.} - {dateTo:dd.MM.yyyy HH ч.}"; // dateFrom.Date.ToString("dd.MM.yyyy HH ч.") + " - " + dateTo.ToString("dd.MM.yyyy HH ч."); 

                    return $"{dateFrom:dd.MM.yyyy 12 ч.} - {dateTo:dd.MM.yyyy 24 ч.}";

                case RangeTemplateTypes.Day:
                    return dateFrom.ToString("dd.MM.yyyy");

                case RangeTemplateTypes.Week:
                    return $"{dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}"; // dateFrom.ToString("dd.MM.yyyy") + " - " + dateTo.ToString("dd.MM.yyyy");

                case RangeTemplateTypes.Month:
                    return dateFrom.ToString("Y"); // Март 2024

                case RangeTemplateTypes.Year:
                    return dateFrom.ToString("yyyy г."); // 2024 г.

                default:
                    return $"{dateFrom:dd.MM.yyyy HH:mm:ss} - {dateTo:dd.MM.yyyy HH:mm:ss}";
            }
        }
        
        /// <summary>
        /// Вычисление и проверка значения на пустоту и бесконечность.
        /// Возвращает результат проверки.
        /// </summary>
        /// <param name="inputValueError">Входное значение погрешности.</param>
        /// <returns></returns>
        private float CheckValue(double inputValueError)
        {
            float value = (float)(Math.Abs(inputValueError) / (RatedConsumptionWithoutCorrection + AutoCorrection + ManualCorrection + HumidityCorrection));
            return CommonHelper.CheckValue(value, 0);
        }

        /// <summary>
        /// Возвращает клон объекта.
        /// </summary>
        /// <returns></returns>
        public ExpenditureReport Clone()
        {
            return (ExpenditureReport)MemberwiseClone();
        }
    }
}