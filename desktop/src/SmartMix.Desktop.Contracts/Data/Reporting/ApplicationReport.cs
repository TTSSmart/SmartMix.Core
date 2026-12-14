namespace BSU.API.Data.Reporting
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;

    /// <summary>Элемент записи отчета по заявкам</summary>
    [DataContract]
    public class ApplicationReport : ICloneable<ApplicationReport>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public ApplicationReport()
        {
            Client = new Client();
            Car = new Car();

            Batches = Array.Empty<BatchReport>();

            Layers = new List<LayerApplication>();
            Product = new BaseInfo();
        }

        /// <summary>
        /// Номер заявки
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }

        /// <summary>Номер накладной</summary>
        [DataMember]
        public string WayBill { get; set; }

        /// <summary>Клиент</summary>
        [DataMember(IsRequired = true)]
        public Client Client { get; set; }

        /// <summary>Машина</summary>
        [DataMember(IsRequired = true)]
        public Car Car { get; set; }

        /// <summary>Виртуальный номер смесителя</summary>
        [DataMember]
        public int MixerNumber { get; set; }

        /// <summary>Дата и время создания заявки</summary>
        [DataMember(EmitDefaultValue = true)]
        public DateTime CreateTime { get; set; }

        /// <summary>Дата и время начала выполнения заявки</summary>
        [DataMember(IsRequired = true)]
        public DateTime StartTime { get; set; } // todo необязательный. параметр

        /// <summary>Дата и время окончания выполнения заявки</summary>
        [DataMember(IsRequired = true)]
        public DateTime EndTime { get; set; } // todo необязательный. параметр

        /// <summary>
        /// Представляет время выполнения заявки, в секундах.
        /// </summary>
        private double? _runTime;

        /// <summary>
        /// Возвращает общее время выполнения заявки, в секундах (вычислимое значение).
        /// </summary>
        [DataMember(EmitDefaultValue = true)]
        public double? RunTime
        {
            get
            {
                return EndTime != null && EndTime != DateTime.MinValue && StartTime != DateTime.MinValue && EndTime > StartTime // todo иногда проскальзывают отрицательные значения для ручных заявок (например -1 секунда): разобраться с этим
                    ? (EndTime - StartTime).TotalSeconds
                    : (double?)null;
            }
            set
            {
                _runTime = value;
            }
        }

        /// <summary>Планируемый объем, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>Выполненный объём, куб.м.</summary>
        /// <value>Планируемый объём, выполненный на текущий момент времени.</value>
        /// <remarks>Хранимый реквизит.</remarks>
        [DataMember(IsRequired = true)]
        public float CompletedVolume { get; set; }

        /// <summary>
        /// Фактический объём с учётом плотности материалов, куб. м.
        /// Хранимый реквизит.
        /// </summary>
        [DataMember]
        public float FactVolume { get; set; }

        /// <summary>
        /// Представляет вычислимое значение фактического, или расчетного объёма заявки с учётом плотности материалов, в куб.м.
        /// </summary>
        private double _factualVolume;

        /// <summary>
        /// Общий фактический расчётный объём с учётом плотности материалов, куб.м.
        /// Значение рассчитывается как сумма фактических объёмов замесов <see cref="BatchReport.RealVolume"/>
        /// </summary>
        [DataMember]
        public double FactualVolume
        {
            get
            {
                double volume = 0;
                foreach (BatchReport batch in Batches)
                    volume += batch.RealVolume;

                return Math.Round((double)volume, 3);
            }
            set 
            {
                _factualVolume = value; 
            }
        }

        ///// <summary>Оператор</summary>
        //[DataMember]
        //public string OperatorName { get; set; }

        /// <summary>Оператор, создатель заявки.</summary>
        [DataMember]
        public BaseInfo CreatedBy { get; set; }

        /// <summary>Оператор, последний редактор заявки.</summary>
        [DataMember]
        public BaseInfo ModifiedBy { get; set; }

        /// <summary>Признак заявки, выполненной в режиме тренажёра</summary>
        [DataMember]
        public bool IsTrainer { get; set; }

        /// <summary>
        /// Признак: "Заявка завершена".
        /// </summary>
        [DataMember]
        public bool Complete { get; set; }

        /// <summary>
        /// Данные по продукции.
        /// Данные заполнены только если заявка создавалась по продукции.
        /// </summary>
        [DataMember]
        public BaseInfo Product { get; set; }

        /// <summary>
        /// Список слоёв рецептов по заявке.
        /// Для заявки по рецепту всего 1 слой, для заявки по продукции слоёв может быть > 1.
        /// </summary>
        [DataMember(IsRequired = true)]
        public List<LayerApplication> Layers { get; set; }

        /// <summary>Набор данных по выполненным замесам по заявке</summary>
        [DataMember(IsRequired = true)]
        public BatchReport[] Batches { get; set; }

        /// <inheritdoc/>
        public ApplicationReport Clone()
        {
            var appReport = (ApplicationReport)MemberwiseClone();

            appReport.Client = Client.Clone();
            appReport.Car = Car.Clone();
            appReport.Batches = Batches.Select(b => b.Clone()).ToArray();
            appReport.Layers = Layers.Select(l => l.Clone()).ToList();
            appReport.Product = Product.Clone();
            
            return appReport;
        }
    }
}