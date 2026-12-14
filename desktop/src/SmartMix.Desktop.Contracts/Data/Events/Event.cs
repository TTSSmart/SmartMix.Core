namespace BSU.API.Data
{
    using BSU.API.Enums;
    using System.Runtime.Serialization;

    /// <summary>
    /// Представляет класс описания записи из журнала событий в БД.
    /// </summary>
    [DataContract]
    public class Event : BaseEvent
    {
        /// <summary>
        /// Возвращает или задаёт статус [аварийного] события.
        /// </summary>
        [DataMember]
        public EventStatus Status { get; set; }

        /// <summary>
        /// Возвращает или задаёт уникальное название объекта.
        /// </summary>
        /// <remarks>см. таблицу event_objects</remarks>
        [DataMember(IsRequired = true)]
        public string Object { get; set; }

        /// <summary>
        /// Возвращает или задаёт уникальный идентификатор типа события eventType.Id
        /// </summary>
        [DataMember(IsRequired = true)]
        public int TypeId { get; set; }

        /// <summary>
        /// Возвращает или задаёт ID пользователя.
        /// </summary>
        [DataMember(IsRequired = true)]
        public int UserId { get; set; }
    }
}
