namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>Бункер</summary>
    [DataContract]
    public class Bunker : ICloneable<Bunker>
    {
        /// <summary>
        /// Номер бункера
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>Признак использования</summary>
        /// <value>Значение <see langword="true"/>, если бункер включен, значение <see langword="false"/>, если бункер выключен.</value>
        [DataMember(IsRequired = true)]
        public bool IsOn { get; set; }

        /// <summary>Идентификатор компонента бункера</summary>
        /// <value>см. таблицу component.id_component</value>
        [DataMember(IsRequired = true)]
        public int ComponentId { get; set; }


        /// <summary>
        /// Влажность бункера
        /// </summary>
        public float HumidityOnBunker { get; set; }

        /// <summary>
        /// Настройка для влажности из бункера
        /// </summary>
        public bool IsOnHumidityOnBunker { get; set; }

        /// <summary>
        /// Корректировка по влажности
        /// </summary>
        public bool IsOnHumidity { get; set; }

        /// <inheritdoc/>
        public Bunker Clone()
        {
            return (Bunker)MemberwiseClone();
        }
    }
}
