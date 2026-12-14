namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Recipes;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>
    /// Рецепт
    /// </summary>
    [DataContract]
    public class RecipeApi : BaseInfoApi
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public RecipeApi()
        {
            RecipeCategory = new RecipeCategoryApi();
            Structures = new List<RecipeStructureApi>();
            RecipeTimesSet = new RecipeTimeSetApi(); 
           
            MixerSetId = 1; // значение по умолчанию

            _1CGuid = Guid.Empty.ToString();
            _1CNumber = string.Empty;
        }

        #region Properties

        /// <summary>Идентификатор набора импульсов для затворов смесителя</summary>
        [DataMember]
        public int MixerSetId { get; set; }

        ///// <summary>
        ///// Идентификатор набора времен выгрузки
        ///// </summary>
        //[DataMember]
        //public int TimeSetId { get; set; } // ненужное дублирование

        /// <summary>
        /// Набор времен выгрузки
        /// </summary>
        [DataMember]
        public RecipeTimeSetApi RecipeTimesSet { get; set; } 

        ///// <summary>
        ///// учитываемый/неучитываемый рецепт
        ///// </summary>
        //[DataMember(IsRequired = true)]
        //public bool Consider { get; set; }

        /// <summary>
        /// Признак использования автокорректировки
        /// </summary>
        [DataMember]
        public bool UseAutoCorrection { get; set; }

        /// <summary>
        /// Идентификатор пользователя
        /// </summary>
        [DataMember]
        public int UserId { get; set; } // расширить до ModifiedBy(BaseInfoApi)

        /// <summary>
        /// Дата и время последних изменений по рецепту в формате yyyy-MM-dd HH:mm:ss
        /// </summary>
        [DataMember]
        public string EditDate { get; set; } // TODO

        ///// <summary>
        ///// Влажность
        ///// </summary>
        //[DataMember(IsRequired = true)]
        //public float MixerHumidity { get; set; } // больше не используется

        /// <summary>
        /// Уникальный внешний идентификатор рецепта типа <see cref="Guid"/>.
        /// Значение обязательно и отличное от "00000000-0000-0000-0000-000000000000"
        /// Значение по умолчанию: <see cref="Guid.Empty"/>.
        /// </summary>
        /// <remarks>Обязательное поле при импорте из 1С.</remarks>
        [DataMember]
        public string _1CGuid { get; set; }

        /// <summary>
        /// Номер рецепта в 1С.
        /// Значение по умолчанию: <see cref="string.Empty"/>.
        /// </summary>
        [DataMember] 
        public string _1CNumber { get; set; }

        /// <summary>
        /// Категория рецепта
        /// </summary>
        [DataMember(IsRequired = true)]
        public RecipeCategoryApi RecipeCategory { get; set; }

        /// <summary>
        /// Состав рецепта
        /// </summary>
        [DataMember(IsRequired = true)]
        public List<RecipeStructureApi> Structures { get; set; }

        /// <summary>
        /// Id таблицы консистентности
        /// </summary>
        [DataMember(EmitDefaultValue = false)]
        public int? ConsistencyTable { get; set; }

        /// <summary>
        /// Консистенция отображаемое значение
        /// </summary>
        [DataMember(EmitDefaultValue = false)]
        public string ConsistencyName { get; set; }

        #endregion Properties

        /// <inheritdoc/>
        /// <remarks>Не рекомендуется использовать для архивных рецептов.</remarks>
        public static explicit operator RecipeApi(Recipe obj)
        {
            if (obj == null) return null;

            RecipeApi model = BaseInfoApi.ConvertFrom<RecipeApi>(obj, ignore: obj.OldId == 0); // нет служебных записей
           
            model.UseAutoCorrection = obj.UseAutoCorrection;
            model.UserId = obj.UserId;
            model.EditDate = obj.EditDate.ToString(Constants.Text.DateTimePattern);
            model.MixerSetId = obj.MixerSetId;

            //model.TimeSetId = obj.TimeSetId; // можно ли избавиться от задвоенного присвоения?
            model.RecipeTimesSet = (RecipeTimeSetApi)obj.RecipeTimesSet;  

            model.RecipeCategory = (RecipeCategoryApi)obj.RecipeCategory; 
            model.Structures = (obj.Structures ?? new List<RecipeStructure>()).ConvertAll(x=> (RecipeStructureApi)x);

            //
            model._1CGuid = obj._1CGuid.ToString();
            model._1CNumber = obj._1CNumber ?? string.Empty;

            return model;
        }

        /// <summary>
        /// Приводит рецепт SmartMix к модели типа <see cref="RecipeApi"/>.
        /// </summary>
        /// <param name="obj">Рецепт SmartMix.</param>
        /// <param name="ignore">
        /// Значение <see langword="true"/>, если это не архивная запись и игнорируется значение поля <see cref="BaseInfo.OldId"/>;
        /// значение <see langword="false"/>, если это архивная запись и в качестве идентификатора объекта нужно передать справочное значение <see cref="BaseInfo.OldId"/>.
        /// </param>
        public static RecipeApi ConvertFrom(Recipe obj, bool ignore = true)
        {
            if (obj == null) return null;

            RecipeApi model = BaseInfoApi.ConvertFrom<RecipeApi>(obj, ignore); // нет служебных записей

            model.UseAutoCorrection = obj.UseAutoCorrection;
            model.UserId = obj.UserId;
            model.EditDate = obj.EditDate.ToString(Constants.Text.DateTimePattern);
            model.MixerSetId = obj.MixerSetId;

            //model.TimeSetId = obj.TimeSetId; // можно ли избавиться от задвоенного присвоения?
            model.RecipeTimesSet = (RecipeTimeSetApi)obj.RecipeTimesSet;

            model.RecipeCategory = (RecipeCategoryApi)obj.RecipeCategory;
            model.Structures = (obj.Structures ?? new List<RecipeStructure>()).ConvertAll(x => (RecipeStructureApi)x);

            //
            model._1CGuid = obj._1CGuid.ToString();
            model._1CNumber = obj._1CNumber ?? string.Empty;

            return model;
        }
    }

    /// <summary>
    /// Параметры для добавления/обновления рецепта
    /// </summary>
    [DataContract]
    public class RecipeApiParams
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public RecipeApiParams()
        {
            Structures = new List<RecipeStructureApi>();
            MixerSetId = 1;
            _1CGuid = Guid.Empty.ToString();
            _1CNumber = string.Empty;
        }

        /// <summary>Название рецепта</summary>
        [DataMember(IsRequired = true)]
        public string Name { get; set; }

        /// <summary>Идентификатор набора импульсов для затворов смесителя</summary>
        [DataMember]
        public int MixerSetId { get; set; }

        /// <summary>
        /// Идентификатор набора времен выгрузки
        /// </summary>
        [DataMember]
        public int TimeSetId { get; set; }

        /// <summary>
        /// Признак использования автокорректировки
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool UseAutoCorrection { get; set; }

        /// <summary>
        /// Уникальный внешний идентификатор рецепта типа <see cref="Guid"/>.
        /// </summary>
        [DataMember(IsRequired = true)]
        public string _1CGuid { get; set; }

        /// <summary>
        /// Номер рецепта в 1С.
        /// </summary>
        [DataMember]
        public string _1CNumber { get; set; }

        /// <summary>
        /// Идентификатор категории рецепта
        /// </summary>
        [DataMember(IsRequired = true)]
        public int RecipeCategoryId { get; set; }

        /// <summary>
        /// Состав рецепта
        /// </summary>
        [DataMember(IsRequired = true)]
        public List<RecipeStructureApi> Structures { get; set; }

        /// <summary>
        /// Идентификатор консистентности
        /// </summary>
        [DataMember(EmitDefaultValue = false)]
        public int? ConsistencyTable { get; set; }
    }
}