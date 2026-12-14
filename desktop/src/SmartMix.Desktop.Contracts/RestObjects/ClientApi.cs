namespace BSU.API.Data.RestObjects
{
    using BSU.Utils.Resources;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Клиент</summary>
    [DataContract]
    public class ClientApi : BaseInfoApi
    {
        /// <summary>Адрес клиента</summary>
        [DataMember(IsRequired = true)]
        public string Address { get; set; }

        /// <summary>
        /// Выполняет проверку на корректность заполнения реквизитов.
        /// Возвращает результат проверки.
        /// </summary>
        /// <param name="strong">Признак строкой проверки.</param>
        /// <param name="errors">Набор ошибок заполнения.</param>
        /// <returns>Значение <see langword="true"/>, если данные клиента заполнены корректно, иначе- значение <see langword="false"/>.</returns>
        public bool IsCorrect(bool strong, out string[] errors)
        {
            List<string> errList = new List<string>();

            if (strong && Id < 1)
                errList.Add(string.Format(ExceptionResource.EmptyProperty, nameof(Id)));

            if (string.IsNullOrWhiteSpace(Name))
                errList.Add(string.Format(ExceptionResource.EmptyProperty, "Название"));

            if (string.IsNullOrWhiteSpace(Address))
                errList.Add(string.Format(ExceptionResource.EmptyProperty, "Адрес"));

            errors = errList.ToArray();
            return errors.Length == 0;
        }

        /// <inheritdoc/>
        /// <remarks>Не рекомендуется использовать для архивных клиентов.</remarks>
        public static explicit operator ClientApi(Client obj)
        {
            if (obj == null) return null;

            ClientApi model = BaseInfoApi.ConvertFrom<ClientApi>(obj, ignore: true); 
            model.Address = obj.Address;

            return model;
        }

        /// <summary>
        /// Приводит клиентские данные SmartMix к модели типа <see cref="ClientApi"/>.
        /// </summary>
        /// <param name="obj">Заказчик SmartMix.</param>
        /// <param name="ignore">
        /// Значение <see langword="true"/>, если это не архивная запись и игнорируется значение поля <see cref="BaseInfo.OldId"/>;
        /// значение <see langword="false"/>, если это архивная запись и в качестве идентификатора объекта нужно передать справочное значение <see cref="BaseInfo.OldId"/>.
        /// </param>
        /// <remarks>Не рекомендуется сравнивать old_id c 0 из-за наличия служебных записей.</remarks>
        public static ClientApi ConvertFrom(Client obj, bool ignore = true)
        {
            if (obj == null) return null;

            ClientApi model = BaseInfoApi.ConvertFrom<ClientApi>(obj, ignore); // 0:(не выбран)
            model.Address = obj.Address;

            return model;
        }
    }
}