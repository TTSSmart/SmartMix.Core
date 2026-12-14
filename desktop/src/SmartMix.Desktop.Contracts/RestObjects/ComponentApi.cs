namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Recipes;
    using BSU.Utils.Resources;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>
    /// Компонент
    /// </summary>
    [DataContract]
    public class ComponentApi : BaseInfoApi
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public ComponentApi()
        {
            _1CGuid = Guid.Empty.ToString();
            _1CNumber = string.Empty;
        }

        #region Properties

        /// <summary>Влажность</summary>
        [DataMember]
        public float Humidity { get; set; }

        /// <summary>Засорённость</summary>
        [DataMember]
        public float Impurity { get; set; }

        /// <summary>Плотность, кг/л</summary>
        //[DataMember(IsRequired = true)]
        public float Density { get; set; }

        ///// <summary>Тип компонента</summary>
        ///// <value>Числовое значение <see cref="ComponentType"/>.</value>
        //[DataMember]
        //public ComponentType IdType { get; set; } // todo проверить, что возвращается как число

        /// <summary>
        /// Тип компонента.
        /// </summary>
        [DataMember(IsRequired = true)]
        public TypeComp TypeComp { get; set; }

        /// <summary>Отметка об удалении записи, только для чтения</summary>
        /// <value>Значение <see langword="true"/>, если компонент был удален, иначе - значение <see langword="false"/>.</value>
        [DataMember]
        public bool Deleted { get; set; }

        /// <summary>Признак использования компонента в рецептах, только для чтения.</summary>
        [DataMember]
        public bool UsedInRecipes { get; set; }

        /// <summary>
        /// Уникальный внешний идентификатор компонента типа <see cref="Guid"/>.
        /// Значение по умолчанию: <see cref="Guid.Empty"/>.
        /// </summary>
        [DataMember] 
        public string _1CGuid { get; set; }

        /// <summary>
        /// Номер компонента в 1С.
        /// Значение по умолчанию: <see cref="string.Empty"/>.
        /// </summary>
        [DataMember] 
        public string _1CNumber { get; set; }

        #endregion Properties

        /// <summary>
        /// Выполняет проверку на корректность заполнения реквизитов.
        /// Возвращает результат проверки.
        /// </summary>
        /// <param name="strong">Признак строкой проверки.</param>
        /// <param name="errors">Набор ошибок заполнения.</param>
        /// <returns>Значение <see langword="true"/>, если данные компонента заполнены корректно, иначе - значение <see langword="false"/>.</returns>
        public bool IsCorrect(bool strong, out string[] errors)
        {
            List<string> errList = new List<string>();

            if (strong && Id < 1)
                errList.Add(string.Format(ExceptionResource.EmptyProperty, nameof(Id)));

            if (String.IsNullOrEmpty(Name))
                errList.Add(string.Format(ExceptionResource.EmptyProperty, nameof(Name)));

            //if (!strong && Id == 0) // reserved
            //    errList.Add(string.Format(ExceptionResource.InvalidProperty, nameof(Id))); // todo так ли это важно??

            errors = errList.ToArray();
            return errors.Length == 0;
        }

        /// <inheritdoc/>
        public static explicit operator ComponentApi(Component obj)
        {
            if (obj == null) return null;

            ComponentApi model = ConvertFrom<ComponentApi>(obj, ignore: true);
            model.Humidity = obj.Humidity;
            model.Impurity = obj.Impurity;
            model.Density = obj.Density;
            model.Deleted = obj.Deleted;
            model.UsedInRecipes = obj.UsedInRecipes;

            //model.IdType = (ComponentType)obj.IdType; // todo избыточное свойство
            model.TypeComp = obj.TypeComp ?? new TypeComp() { Id = obj.IdType, Name = Helpers.Helper.GetText((ComponentType)obj.IdType) };
              
            model._1CGuid = obj._1CGuid.ToString();
            model._1CNumber = obj._1CNumber ?? string.Empty;

            return model;
        }
    }
}