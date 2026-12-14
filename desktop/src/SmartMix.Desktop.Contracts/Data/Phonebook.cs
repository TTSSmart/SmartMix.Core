using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// Рабочие номера 
    /// </summary>
    [DataContract]
    public class Phonebook : BaseInfo, ICloneable<Phonebook>
    {
        #region Properties

        /// <summary>
        /// Номер телефона
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Phone { get; set; }

        #endregion

        /// <summary>
        /// Создаём копию объекта
        /// </summary>
        /// <returns></returns>
        public new Phonebook Clone()
        {
            return (Phonebook)MemberwiseClone();
        }
    }
}
