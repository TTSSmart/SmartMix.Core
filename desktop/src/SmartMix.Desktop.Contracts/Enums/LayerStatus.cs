namespace BSU.API.Data
{
    using System.Runtime.Serialization;

    /// <summary>Статусы слоя заявки</summary>
    [DataContract]
    public enum LayerStatus
    {
        /// <summary>0 - Ожидает (в очереди)</summary>
        [EnumMember]
        Wait = 0,

        /// <summary>1 - Ожидает подготовки данных</summary>
        [EnumMember]
        WaitForDosing = 1,

        /// <summary>2 - Дозируется</summary>
        [EnumMember]
        Dosing = 2,

        /// <summary>7 - Завершена</summary>
        [EnumMember]
        Complete = 3
    }
}
