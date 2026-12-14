namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Параметры заявки
    /// </summary>
    [DataContract]
    public class ApplicationParams : BaseModel
    {
        /// <summary>
        /// Идентификатор рецепта
        /// </summary>
        [DataMember(IsRequired = true)]
        public int IdRecipe { get; set; }

        /// <summary>
        /// Объём заявки, в куб.м.
        /// </summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>
        /// Объём смесителя.(Пока для апи не нужно задавать объем замеса)
        /// </summary>

        public float Volume_batch { get; set; }

        /// <summary>
        /// Реальный номер смесителя.
        /// </summary>
        /// <value>Возможные варианты: 1-4</value>
        [DataMember(IsRequired = true)]
        public int MixerNumber { get; set; }

        /// <summary>
        /// Идентификатор клиента
        /// </summary>
        /// <value>Значение 0: клиент не указан</value>
        [DataMember]
        public int IdClient { get; set; }

        /// <summary>
        /// Идентификатор машины
        /// </summary>
        /// <value>Значение 0: машина не указана</value>
        [DataMember]
        public int IdCar { get; set; }

        /// <summary>
        /// Признак быстрой заявки.
        /// </summary>
        /// <value>Значение <see langword="true"/>, если это быстрая заявка, иначе - значение <see langword="false"/>.</value>
        [DataMember]
        public bool FastApp { get; set; }

        /// <summary>
        /// Номер накладной.
        /// </summary>
        [DataMember]
        public string WayBill { get; set; }
    }
}