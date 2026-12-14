namespace BSU.API.Data.RestObjects.Dto.MixerSets
{
    using BSU.API.Data.Recipes;
    using BSU.Utils.Resources;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>
    /// Набор настроек затвора смесителя
    /// </summary>
    [DataContract]
    public class CreateMixerSetDto
    {
        /// <summary>Название</summary>
        [DataMember(IsRequired = true)]
        public string Name { get; set; }

        /// <summary>Время выгрузки</summary>
        [DataMember(IsRequired = true)]
        public uint TimeDischarge { get; set; }

        /// <summary>Режим выгрузки</summary>
        /// <value>см. <see cref="BSU.API.Data.Recipes.MixerUploadType"/></value>
        [DataMember(IsRequired = true)]
        public uint UploadMode { get; set; }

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
        [DataMember]
        public bool NotClose { get; set; }

        /// <summary>Время выгрузки на последнем замесе</summary>
        [DataMember]
        public uint TimeExtraUnload { get; set; }

        /// <summary>Задержка на концевике 1/2</summary>
        [DataMember]
        public uint Delay50 { get; set; }

        /// <summary>Задержка на концевике 3/4</summary>
        [DataMember]
        public uint Delay75 { get; set; }

        /// <summary>
        /// Уникальный внешний идентификатор типа <see cref="Guid"/>.
        /// </summary>
        [DataMember]
        public string Guid { get; set; }

        /// <summary>
        /// Выполняет проверку на корректность заполнения реквизитов.
        /// Возвращает результат проверки.
        /// </summary>
        /// <param name="errors">Набор ошибок заполнения.</param>
        /// <returns>Значение <see langword="true"/>, если данные набора заполнены корректно, иначе- значение <see langword="false"/>.</returns>
        public bool IsCorrect(out string[] errors)
        {
            List<string> errList = new List<string>();

            if (!Enum.IsDefined(typeof(MixerUploadType), (int)UploadMode)) // todo проверить!
                errList.Add(string.Format(ExceptionResource.InvalidProperty, "Режим выгрузки"));

            errors = errList.ToArray();
            return errors.Length == 0;
        }
    }
}
