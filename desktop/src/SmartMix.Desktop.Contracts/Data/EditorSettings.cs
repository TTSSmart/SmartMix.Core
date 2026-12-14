using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// 
    /// </summary>
    [DataContract]
    public class RowVisibleSettings
    {
        /// <summary>
        /// Id
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }
        /// <summary>
        /// Название поля
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Name { get; set; }
        /// <summary>
        /// Видимость поля True -> Visible, False => Invisible
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsRequired { get; set; }
    }
}
