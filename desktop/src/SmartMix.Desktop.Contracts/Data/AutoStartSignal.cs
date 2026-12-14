namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Сигнал на смесителе по автоматическому созданию и запуску заявки.
    /// </summary>
    [DataContract]
    public class AutoStartSignal
    {
        /// <summary>Название сигнала</summary>
        [DataMember(IsRequired = true)]
        public string Name { get; set; }

        /// <summary>Тип смесителя</summary>
        /// <value>Нередактируемое значение.</value>
        [DataMember(IsRequired = true)]
        public LayersType SignalType { get; set; }

        /// <summary>Тип выполнения заявки: по рецепту, по продукции</summary>
        [DataMember(IsRequired = true)]
        public WorkType WorkType { get; set; }

        /// <summary>Идентификатор рецепта/продукции в зависимости от <see cref="WorkType"/>.</summary>
        [DataMember]
        public int? Id { get; set; }

        /// <summary>Объем заявки, указывается в куб.м</summary>
        [DataMember]
        public float? Volume { get; set; }

        /// <summary>Признак автоматического подтверждения запуска заявки</summary>
        /// <value>Значение <see langword="true"/>, если заявка запускается при создании без подтверждения оператора, иначе - запуск созданной заявки требует подтверждения оператором.</value>
        [DataMember]
        public bool Auto { get; set; }

        /// <summary>Количество заявок за 1 сигнал.</summary>
        [DataMember]
        public int Count { get; set; }

        /// <summary>Номер сигнала на смесителе</summary>
        /// <value>Нередактируемое значение</value>
        [DataMember]
        public int SensorNumber { get; set; }

        /// <summary>
        /// Признак активного сигнала на стороне SCADA.
        /// </summary>
        /// <value>
        /// Значение <see langword="true"/>, если сигнал действителен и SCADA обрабатывает заявки от пресса,
        /// значение <see langword="false"/>, если сигнал выключен, и SCADA игнорирует заявки от пресса.
        /// </value>
        [DataMember]
        public bool IsActive { get; set; }
    }
}
