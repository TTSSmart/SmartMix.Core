namespace BSU.API.Data.RestObjects
{
    using BSU.Utils.Resources;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Машина</summary>
    [DataContract]
    public class CarApi : BaseModel
    {
        /// <summary>Государственный регистрационный номер</summary>
        [DataMember(IsRequired = true)]
        public string CarNumber { get; set; }

        /// <summary>Объём машины, куб.м</summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>Модель машины</summary>
        [DataMember(IsRequired = false)]
        public string Model { get; set; }

        /// <summary>Водитель машины</summary>
        [DataMember(IsRequired = false)]
        public string Driver { get; set; }

        /// <summary>
        /// Выполняет проверку на корректность заполнения реквизитов.
        /// Возвращает результат проверки.
        /// </summary>
        /// <param name="strong">Признак строкой проверки.</param>
        /// <param name="errors">Набор ошибок заполнения.</param>
        /// <returns>Значение <see langword="true"/>, если данные машины заполнены корректно, иначе- значение <see langword="false"/>.</returns>
        public bool IsCorrect(bool strong, out string[] errors)
        {
            List<string> errList = new List<string>();

            if (strong && Id < 1)
                errList.Add(string.Format(ExceptionResource.EmptyProperty, nameof(Id)));

            if (string.IsNullOrWhiteSpace(CarNumber))
                errList.Add(string.Format(ExceptionResource.EmptyProperty, "Гос.номер"));
            
            if (Volume <= 0)
                errList.Add(string.Format(ExceptionResource.EmptyProperty, "Объём"));

            errors = errList.ToArray();
            return errors.Length == 0;
        }

        /// <inheritdoc/>
        /// <remarks>Не рекомендуется использовать для архивных машин.</remarks>
        public static explicit operator CarApi(Car obj)
        {
            if (obj == null) return null;

            return new CarApi()
            {
                Id = obj.OldId > 0 ? obj.OldId : obj.Id,  // на всякий случай
                CarNumber = obj.Name,
                Driver = obj.Driver,
                Model = obj.Model,
                Volume = obj.Volume
            };
        }

        /// <summary>
        /// Приводит данные машины SmartMix к модели типа <see cref="CarApi"/>.
        /// </summary>
        /// <param name="obj">Машина SmartMix.</param>
        /// <param name="ignore">
        /// Значение <see langword="true"/>, если это не архивная запись и игнорируется значение поля <see cref="BaseInfo.OldId"/>;
        /// значение <see langword="false"/>, если это архивная запись и в качестве идентификатора объекта нужно передать справочное значение <see cref="BaseInfo.OldId"/>.
        /// </param>
        /// <remarks>Не рекомендуется сравнивать old_id c 0 из-за наличия служебных записей.</remarks>
        public static CarApi ConvertFrom(Car obj, bool ignore = true)
        {
            if (obj == null) return null;

            return new CarApi()
            {
                Id = ignore ? obj.Id : obj.OldId, // 0:(не выбран)
                CarNumber = obj.Name,
                Driver = obj.Driver,
                Model = obj.Model,
                Volume = obj.Volume
            };
        }
    }
}