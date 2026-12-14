using System.Runtime.Serialization;

namespace BSU.API.Data.Communication
{
    /// <summary>
    /// Данные, необходимые при авторизации.
    /// </summary>
    [DataContract]
    public class AuthData
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public AuthData()
        {
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным логином и паролем.
        /// </summary>
        /// <param name="login">Логин.</param>
        /// <param name="password">Пароль.</param>
        public AuthData(string login, string password)
        {
            Login = login;
            Password = password;
        }

        /// <summary>
        /// Логин
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Login { get; set; }

        /// <summary>
        /// Пароль
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Password { get; set; }

        /// <summary>
        /// Детальная дополнительная информация о клиенте
        /// </summary>
        [DataMember(IsRequired = true)]
        public UserDetails Details { get; set; }
    }
}
