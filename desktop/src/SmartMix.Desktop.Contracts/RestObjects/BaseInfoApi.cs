namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Базовая модель
    /// </summary>
    [DataContract]
    public class BaseInfoApi : BaseModel
    {
        /// <summary>Название объекта</summary>
        [DataMember]
        public string Name { get; set; }

        /// <inheritdoc/>
        /// <remarks>Не рекомендуется использовать для архивных таблиц.</remarks>
        public static explicit operator BaseInfoApi(BaseInfo obj)
        {
            if (obj == null) return null;

            return new BaseInfoApi()
            {
                Id = obj.Id, 
                Name = obj.Name
            };
        }

        /// <summary>
        /// Приводит бизнес-объект SmartMix к базовой внешней модели типа <typeparamref name="T"/>
        /// </summary>
        /// <typeparam name="T">Тип модели.</typeparam>
        /// <param name="obj">Базовый объект SmartMix.</param>
        /// <param name="ignore">
        /// Значение <see langword="true"/>, если это не архивная запись и игнорируется значение поля <see cref="BaseInfo.OldId"/>;
        /// значение <see langword="false"/>, если это архивная запись и в качестве идентификатора объекта нужно передать справочное значение <see cref="BaseInfo.OldId"/>.
        /// </param>
        /// <remarks>Не рекомендуется сравнивать old_id c 0 из-за наличия служебных записей.</remarks>
        public static T ConvertFrom<T>(BaseInfo obj, bool ignore = true) where T: BaseInfoApi, new()
        {
            if (obj == null) return null;

            return new T()
            {
                Id = ignore ? obj.Id : obj.OldId,
                Name = obj.Name
            };
        }
    }
}
