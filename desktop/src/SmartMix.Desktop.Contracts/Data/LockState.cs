namespace BSU.API
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Структура с информацией о блокировке объекта SmartMix.
    /// </summary>
    [DataContract]
    public struct LockState
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса по указанным параметрам.
        /// </summary>
        /// <param name="userId">Идентификатор пользователя, заблокировавшего или разблокировавшего объект</param>
        /// <param name="lockableObjectId">Идентификатор блокируемого объекта</param>
        /// <param name="isLocked">Состояние блокируемого объекта</param>
        public LockState(int userId, int lockableObjectId, bool isLocked)
        {
            UserId = userId;
            LockableObjectId = lockableObjectId;
            IsLocked = isLocked;
        }

        /// <summary>
        /// Id пользователя, который заблокировал объект
        /// </summary>
        [DataMember]
        public int UserId { get; private set; }

        /// <summary>
        /// Id блокируемого объекта
        /// </summary>
        [DataMember]
        public int LockableObjectId { get; private set; }

        /// <summary>
        /// Состояние блокируемого объекта
        /// </summary>
        [DataMember]
        public bool IsLocked { get; private set; }
       
        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{nameof(UserId)} = {UserId}, {nameof(LockableObjectId)} = {LockableObjectId}, {nameof(IsLocked)} = {IsLocked}";
        }
    }
}
