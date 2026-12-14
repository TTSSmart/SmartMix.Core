namespace BSU.API.Data
{
    using BSU.API.Data.Communication;
    using System;
    using System.Runtime.Serialization;

    [DataContract]
    public class UserInfo : ICloneable<UserInfo>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с указанными параметрами.
        /// </summary>
        /// <param name="user">Авторизационный пользователь.</param>
        /// <param name="details">Клиентские данные.</param>
        /// <param name="date">Дата и время авторизации.</param>
        public UserInfo(User user, UserDetails details, DateTime date)
        {
            User = user;
            Details = details;
            DateTimeStamp = date;
        }

        /// <summary>
        /// Пользователь
        /// </summary>
        [DataMember(IsRequired = true)]
        public User User { get; set; }

        /// <summary>
        /// Детальная дополнительная информация о клиенте
        /// </summary>
        [DataMember(IsRequired = true)]
        public UserDetails Details { get; set; }

        /// <summary>
        /// Дата и время авторизации
        /// </summary>
        [DataMember(IsRequired = true)]
        public DateTime DateTimeStamp { get; set; }

        /// <summary>
        /// Конвертирует результат аутентификации в авторизационные данные пользователя.
        /// </summary>
        /// <param name="uar">Результат аутентификации.</param>
        /// <param name="date">Дата и время аутентификации.</param>
        /// <returns>Авторизационные данные пользователя.</returns>
        public static UserInfo ConvertFrom(UserAuthenticationResult uar, DateTime date)
        {
            return new UserInfo(uar.User, uar.Details, date);
        }

        /// <inheritdoc/>
        public UserInfo Clone()
        {
            return new UserInfo(User.CloneWithoutAccessLevels(), Details.Clone(), DateTimeStamp);
        }
    }
}