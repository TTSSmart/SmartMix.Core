namespace BSU.API.Data
{
    using BSU.API.Data.RestObjects;
    using System.Runtime.Serialization;

    /// <summary>Клиент</summary>
    [DataContract]
    public class Client : BaseInfo, ICloneable<Client>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public Client()
        {
            Name = string.Empty;
            Address = string.Empty;
        }
        
        /// <summary>Адрес клиента</summary>
        [DataMember(IsRequired = true)]
        public string Address { get; set; }

        /// <inheritdoc/>
        public new Client Clone()
        {
            return (Client)MemberwiseClone();
        }

        /// <inheritdoc/>
        public static explicit operator Client(ClientApi model)
        {
            if (model == null) return null;

            return new Client()
            {
                Id = model.Id,
                Name = model.Name,
                Address = model.Address
            };
        }
    }
}
