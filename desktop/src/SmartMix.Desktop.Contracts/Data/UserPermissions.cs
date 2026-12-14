using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>Разрешения пользователя</summary>
    [DataContract]
    public class UserPermissions : ICloneable<UserPermissions>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с настройками по умолчанию: <see cref="AccessLevel.ReadWrite"/> .
        /// </summary>
        public UserPermissions()
        {
            AccessLevel = AccessLevel.ReadWrite;
        }

        /// <summary>Уровень доступа</summary>
        [DataMember(IsRequired = true)]
        public AccessLevel AccessLevel { get; set; }

        /// <summary>Видимость параметра</summary>
        public bool Visibility => AccessLevel != AccessLevel.NoAccess;

        /// <summary>Активность</summary>
        public bool Activity => AccessLevel == AccessLevel.ReadWrite;

        /// <inheritdoc/>
        public UserPermissions Clone()
        {
            return new UserPermissions
            {
                AccessLevel = AccessLevel
            };
        }

        /// <summary>
        /// Создаёт объект с правами только на чтение/просмотр.
        /// </summary>
        /// <returns></returns>
        public static UserPermissions CreateReadOnly()
        {
            return new UserPermissions { AccessLevel = AccessLevel.Read };
        }
    }
}
