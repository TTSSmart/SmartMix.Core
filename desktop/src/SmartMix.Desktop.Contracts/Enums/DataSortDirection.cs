namespace BSU.API.Data
{
    using System.ComponentModel;
    using System.Runtime.Serialization;

    /// <summary>
    /// Указывает на порядок сортировки данных.
    /// </summary>
    [DataContract]
    public enum DataSortDirection
    {
        /// <summary>
        /// Сортировка по убыванию
        /// </summary>
        [Description("Сортировка заявок по убыванию")]
        [EnumMember]
        Desc = 0,

        /// <summary>
        /// Сортировка по возрастанию
        /// </summary>
        [Description("Сортировка заявок по возрастанию")]
        [EnumMember]
        Asc = 1
    }
}
