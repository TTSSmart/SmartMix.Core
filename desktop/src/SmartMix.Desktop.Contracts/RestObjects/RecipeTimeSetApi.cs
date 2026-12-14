namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Recipes;
    using BSU.Utils.Resources;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>
    /// Набор задержек выгрузки по дозаторам
    /// </summary>
    [DataContract]
    public class RecipeTimeSetApi : BaseInfoApi 
    {
        /// <summary>
        /// Инициализирует новый экземпляр классов.
        /// </summary>
        public RecipeTimeSetApi()
        {
            DosersTimes = Array.Empty<int>();
        }

        /// <summary>
        /// Набор времени задержек по дозаторам, в секундах
        /// </summary>
        /// <returns>Количество секунд задержки выгрузки (?) дозатора, если значение было найдено, иначе - значение 0/</returns>
        [DataMember(IsRequired = true)]
        public int[] DosersTimes { get; set; }

        /// <summary>
        /// Время перемешивания  бетонной смеси, в секундах.
        /// </summary>
        [DataMember]
        public int MixTime { get; set; }

        /// <summary>
        /// Возвращает или задаёт признак, привязан ли текущий набор хотя бы к одному рецепту.
        /// Это вычислимое свойство.
        /// </summary>
        /// <value>Значение <see langword="true"/>, если на набор ссылаются рецепты, иначе - значение <see langword="false"/>.</value>
        [DataMember]
        public bool IsUsed { get; set; }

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

            if (!strong && (Id == 0 || Id == 1)) // reserved
                errList.Add(string.Format(ExceptionResource.InvalidProperty, nameof(Id)));

            if (DosersTimes == null || DosersTimes.Length == 0)
                errList.Add(string.Format(ExceptionResource.EmptyProperty, nameof(DosersTimes)));

            errors = errList.ToArray();
            return errors.Length == 0;
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"Набор времени {Name} [ID = {Id}]"; // как объект в журнале событий
        }

        /// <summary>
        /// Преобразование типа <see cref="RecipeTimesSet"/> к типу <see cref="RecipeTimeSetApi"/>
        /// </summary>
        /// <param name="obj">Набор времени выгрузки.</param>
        public static explicit operator RecipeTimeSetApi(RecipeTimesSet obj)
        {
            if (obj == null) return null;

            return new RecipeTimeSetApi
            {
                Id = obj.Id,
                Name = obj.Name,
                DosersTimes = obj.DosersTimes ?? Array.Empty<int>(),
                MixTime = obj.MixTime,
                IsUsed = obj.IsUsed
            };
        }
    }
}
