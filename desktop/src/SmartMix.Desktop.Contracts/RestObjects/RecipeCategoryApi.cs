namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Recipes;
    using BSU.Utils.Resources;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Категория рецепта</summary>
    [DataContract]
    public class RecipeCategoryApi : BaseInfoApi
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public RecipeCategoryApi() : base()
        {
            _1CGuid = Guid.Empty.ToString();
            _1CNumber = string.Empty;
        }

        #region Properties

        /// <summary>
        /// Идентификатор родительской категории рецепта.
        /// При значении -1, категория является основной (главной), иначе - это подкатегория.
        /// </summary>
        /// <value>Значение -1, если это основная категория.</value>
        [DataMember]
        public int ParentCategoryId { get; set; }

        /// <summary>
        /// Порядок сортировки категории рецепта (по умолчанию 0).
        /// </summary>
        [DataMember(IsRequired = false)]
        public int Order { get; set; }

        /// <summary>
        /// Уникальный внешний идентификатор категории рецепта типа <see cref="Guid"/>.
        /// Значение по умолчанию: <see cref="Guid.Empty"/>.
        /// </summary>
        /// <remarks>Обязательное поле при импорте из 1С.</remarks>
        [DataMember(IsRequired = true)]
        public string _1CGuid { get; set; }

        /// <summary>
        /// Номер категории рецепта из 1С.
        /// Значение по умолчанию: <see cref="string.Empty"/>.
        /// </summary>
        [DataMember(IsRequired = false)]
        public string _1CNumber { get; set; }

        #endregion Properties

        /// <summary>
        /// Выполняет проверку на корректность заполнения реквизитов.
        /// Возвращает результат проверки.
        /// </summary>
        /// <param name="strong">Признак строкой проверки.</param>
        /// <param name="errors">Набор ошибок заполнения.</param>
        /// <returns>Значение <see langword="true"/>, если данные машины заполнены корректно, иначе- значение <see langword="false"/>.</returns>
        public bool IsCorrect(bool strong, out string[] errors)
        {
            List<string> errList = new List<string>();

            if (strong && Id < 1)
                errList.Add(string.Format(ExceptionResource.EmptyProperty, nameof(Id)));

            if (string.IsNullOrWhiteSpace(Name))
                errList.Add(string.Format(ExceptionResource.EmptyProperty, "Название"));

            errors = errList.ToArray();
            return errors.Length == 0;
        }

        /// <inheritdoc/>
        /// <remarks>Не рекомендуется использовать для архивных категорий рецептов.</remarks>
        public static explicit operator RecipeCategoryApi(RecipeCategory obj)
        {
            if (obj == null) return null;

            RecipeCategoryApi model = BaseInfoApi.ConvertFrom<RecipeCategoryApi>(obj, ignore: true);
            model.ParentCategoryId = obj.ParentCategoryId;
            model.Order = obj.Order;

            model._1CGuid = obj._1CGuid.ToString();
            model._1CNumber = obj._1CNumber;

            return model;
        }

        /// <summary>
        /// Приводит категорию рецепта SmartMix к модели типа <see cref="RecipeCategoryApi"/>.
        /// </summary>
        /// <param name="obj">Категория рецепта SmartMix.</param>
        /// <param name="ignore">
        /// Значение <see langword="true"/>, если это не архивная запись и игнорируется значение поля <see cref="BaseInfo.OldId"/>;
        /// значение <see langword="false"/>, если это архивная запись и в качестве идентификатора объекта нужно передать справочное значение <see cref="BaseInfo.OldId"/>.
        /// </param>
        /// <remarks>Не рекомендуется сравнивать old_id c 0 из-за наличия служебных записей.</remarks>
        public static RecipeCategoryApi ConvertFrom(RecipeCategory obj, bool ignore = true)
        {
            if (obj == null) return null;

            RecipeCategoryApi model = BaseInfoApi.ConvertFrom<RecipeCategoryApi>(obj, ignore); // 0:Без категории
            model.ParentCategoryId = obj.ParentCategoryId;
            model.Order = obj.Order;

            model._1CGuid = obj._1CGuid.ToString();
            model._1CNumber = obj._1CNumber;

            return model;
        }
    }
}