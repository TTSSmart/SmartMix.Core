namespace BSU.API.Data.RestObjects.Dto.MixerSets
{
    using BSU.API.Data.Recipes;
    using System.Runtime.Serialization;

    /// <summary>
    /// Набор настроек для смесителя
    /// </summary>
    [DataContract]
    public class ReadMixerSetDto
    {
        /// <summary>Id</summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }

        /// <summary>Время выгрузки</summary>
        [DataMember(IsRequired = true)]
        public uint TimeDischarge { get; set; }

        /// <summary>Режим выгрузки</summary>
        [DataMember(IsRequired = true)]
        public int UploadMode { get; set; }

        /// <summary>Количество импульсов</summary>
        [DataMember(IsRequired = true)]
        public uint ImpulseCount { get; set; }

        /// <summary>Время импульса</summary>
        [DataMember(IsRequired = true)]
        public uint ImpulseTime { get; set; }

        /// <summary>Задержка между импульсами</summary>
        [DataMember(IsRequired = true)]
        public uint TimeBetweenImpulse { get; set; }

        /// <summary>Не закрывать затвор после импульса</summary>
        [DataMember(IsRequired = true)]
        public bool NotClose { get; set; }

        /// <summary>время выгрузки на последнем замесе</summary>
        [DataMember(IsRequired = true)]
        public uint TimeExtraUnload { get; set; }

        /// <summary>Задержка на концевике 1/2</summary>
        [DataMember(IsRequired = true)]
        public uint Delay50 { get; set; }

        /// <summary>Задержка на концевике 3/4</summary>
        [DataMember(IsRequired = true)]
        public uint Delay75 { get; set; }

        /// <summary>
        /// GUID внешний
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Guid { get; set; }

        /// <summary>
        /// Выполняет преобразование типа <see cref="RecipeMixerSet"/> к типу <see cref="ReadMixerSetDto"/>.
        /// </summary>
        /// <param name="v">Источник.</param>
        public static explicit operator ReadMixerSetDto(RecipeMixerSet v)
        {
            if (v == null) return null;

            return new ReadMixerSetDto()
            {
                Id = v.Id,
                TimeDischarge = v.TimeDischarge,
                UploadMode = (int)v.UploadMode,
                ImpulseCount = v.ImpulseCount,
                ImpulseTime = v.ImpulseTime,
                TimeBetweenImpulse = v.TimeBetweenImpulse,
                NotClose = v.NotClose,
                TimeExtraUnload = v.TimeExtraUnload,
                Delay50 = v.Delay50,
                Delay75 = v.Delay75,
                Guid = v.Guid.ToString()
            };
        }
    }
}
