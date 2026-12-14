namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>Результат аутентификации.</summary>
    [DataContract]
    public enum AuthenticationResult
    {
        /// <summary>Произошла ошибка.</summary>
        [EnumMember]
        Error,

        /// <summary>Успешно.</summary>
        [EnumMember]
        Success
    }
}
