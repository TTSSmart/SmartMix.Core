namespace BSU.API.Data
{
    using BSU.API.Data.Communication;
    using System.Runtime.Serialization;

    /// <summary>
    /// Результат авторизации пользователя с дополнительными данными.
    /// </summary>
    [DataContract]
    public class UserAuthenticationResult
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным результатом аутентификации.
        /// </summary>
        /// <param name="ar">Результат аутентификации.</param>
        /// <param name="details">Клиентские данные.</param>
        public UserAuthenticationResult(AuthenticationResult ar, UserDetails details)
        {
            AuthenticationResult = ar;
            Details = details;
        }

        /// <summary>Авторизованный пользователь.</summary>
        [DataMember(IsRequired = true)]
        public User User { get; set; }

        /// <summary>
        /// Возвращает или задаёт клиентские данные.
        /// </summary>
        [DataMember(EmitDefaultValue = true)]
        public UserDetails Details { get; set; }

        /// <summary>Если пользователь уже авторизован, вернёт true.</summary>
        [DataMember(IsRequired = true)]
        public bool AlreadyLogIn { get; set; }

        /// <summary>Возвращает true, если превышено количество подключений.</summary>
        [DataMember(IsRequired = true)]
        public bool ExeedConnectionNumber { get; set; }

        /// <summary>Результат аутентификации.</summary>
        [DataMember(IsRequired = true)]
        public AuthenticationResult AuthenticationResult { get; set; }
    }
}
