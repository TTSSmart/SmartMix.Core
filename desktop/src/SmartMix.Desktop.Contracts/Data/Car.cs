namespace BSU.API.Data
{
    using BSU.API.Data.RestObjects;
    using System.Runtime.Serialization;

    /// <summary>Машина</summary>
    [DataContract]
    public class Car : BaseInfo, ICloneable<Car>
    {
        /// <summary>Объём машины, куб.м</summary>
        /// <value>Значение по умолчанию: 0 куб.м</value>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>Модель машины</summary>
        [DataMember(IsRequired = true)]
        public string Model { get; set; }

        /// <summary>Водитель машины</summary>
        [DataMember(IsRequired = true)]
        public string Driver { get; set; }

        /// <inheritdoc/>
        public new Car Clone()
        {
            return (Car)MemberwiseClone();
        }

        /// <inheritdoc/>
        /// <remarks>Для логирования в журнал событий.</remarks>
        public override string ToString()
        {
            return $"Гос.номер: {Name}, объём: {Volume} куб.м.";
        }

        /// <inheritdoc/>
        public static explicit operator Car(CarApi model)
        {
            if (model == null) return null;

            return new Car()
            {
                Id = model.Id,
                Name = model.CarNumber,
                Model = model.Model,
                Driver = model.Driver,
                Volume = model.Volume
            };
        }
    }
}