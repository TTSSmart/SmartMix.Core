namespace BSU.API.Data.Communication
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Детальная дополнительная информация о клиенте
    /// </summary>
    [DataContract]
    public class UserDetails : ICloneable<UserDetails>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с для указанного идентификатора ПО <paramref name="programId"/>.
        /// </summary>
        /// <param name="programId">Уникальный программный идентификатор типа ProgramIdentifier</param>
        public UserDetails(int programId)
        {
            ProgramId = programId;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с IP-адресом <paramref name="ipV4Address"/> и идентификатором ПО <paramref name="programId"/>.
        /// </summary>
        /// <param name="ipV4Address">IP-адрес клиента</param>
        /// <param name="programId">Уникальный программный идентификатор типа ProgramIdentifier</param>
        public UserDetails(string ipV4Address, int programId) : this(programId)
        {
            IpV4Address = ipV4Address;
        }

        /// <summary>
        /// IP адрес клиента, который авторизовался.
        /// </summary>
        [DataMember(IsRequired = true)]
        public string IpV4Address { get; set; }

        /// <summary>
        /// Уникальный идентификатор программы типа ProgramIdentifier.
        /// </summary>
        [DataMember(IsRequired = true)]
        public int ProgramId { get; set; }

        /// <inheritdoc/>
        public UserDetails Clone()
        {
            return new UserDetails(IpV4Address, ProgramId);
        }
    }
}