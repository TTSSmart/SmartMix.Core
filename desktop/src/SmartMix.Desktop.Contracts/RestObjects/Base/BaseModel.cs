namespace BSU.API.Data.RestObjects
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Базовая модель
    /// </summary>
    [DataContract]
    [Serializable]
    public abstract class BaseModel
    {
        /// <summary>Уникальный идентификатор/номер</summary>
        [DataMember]
        public int Id { get; set; }
    }
}