namespace BSU.API.Data.RestObjects
{
    using System.Runtime.Serialization;

    /// <summary>Пользователь</summary>
    [DataContract]
    public class UserApi : BaseInfoApi
    {
        #region Properties

        /// <summary>Уровень доступа</summary>
        [DataMember]
        public PermissionLevel Perms { get; set; }

        /// <summary>Работа с отчетами </summary>
        [DataMember]
        public bool IsReportAccess { get; set; }

        /// <summary>Работа с журналом событий </summary>
        [DataMember]
        public bool IsEventLogAccess { get; set; }

        /// <summary>Работа с отчётами </summary>
        [DataMember]
        public bool IsRecipeAccess { get; set; }

        /// <summary>Работа с дозирование ИМ </summary>
        [DataMember]
        public bool IsDoserImAccess { get; set; }

        /// <summary>Работа с дозированием цемента </summary>
        [DataMember]
        public bool IsDoserCemAccess { get; set; }

        /// <summary>Работа с дозирование воды </summary>
        [DataMember]
        public bool IsDoserWaterAccess { get; set; }

        /// <summary>Работа с дозирование ХД </summary>
        [DataMember]
        public bool IsDoserHdAccess { get; set; }

        /// <summary>Работа с рецептурой ИМ </summary>
        [DataMember]
        public bool IsRecipeImAccess { get; set; }

        /// <summary>Работа с дозирование цемента </summary>
        [DataMember]
        public bool IsRecipeCemAccess { get; set; }

        /// <summary>Работа с дозированием воды </summary>
        [DataMember]
        public bool IsRecipeWaterAccess { get; set; }

        /// <summary>Работа с дозированием ХД </summary>
        [DataMember]
        public bool IsRecipeHdAccess { get; set; }

        /// <summary>Общий доступ к корректировкам в рецептах </summary>
        [DataMember]
        public bool IsCorrectRecipeAccess { get; set; }

        /// <summary>Работа с учётом материала </summary>
        [DataMember]
        public bool IsRecordMaterialSettingAccess { get; set; }

        /// <summary>Просмотр информации по учёту материала </summary>
        [DataMember]
        public bool IsRecordMaterialAccessVisible { get; set; }

        /// <summary>Работа с оперативной корректировкой ИМ </summary>
        [DataMember]
        public bool IsCorrectImAccess { get; set; }

        /// <summary>Работа с  оперативной корректировкой цемента </summary>
        [DataMember]
        public bool IsCorrectCemAccess { get; set; }

        /// <summary>Работа с  оперативной корректировкой воды </summary>
        [DataMember]
        public bool IsCorrectWaterAccess { get; set; }

        /// <summary>Работа с оперативной корректировкой ХД </summary>
        [DataMember]
        public bool IsCorrectHdAccess { get; set; }

        /// <summary>Работа с созданием заявок </summary>
        [DataMember]
        public bool IsAppCreateAccess { get; set; }

        /// <summary>Работа с  редактированием заявок </summary>
        [DataMember]
        public bool IsAppEditAccess { get; set; }

        /// <summary>Работа с  удалением заявок </summary>
        [DataMember]
        public bool IsAppDeleteAccess { get; set; }

        /// <summary>Работа с  просмотром статуса миксера </summary>
        [DataMember]
        public bool IsMixerStatusAccess { get; set; }

        #endregion Properties

        /// <inheritdoc/>
        public static explicit operator UserApi(User obj)
        {
            if (obj == null) return null;

            UserApi model = BaseInfoApi.ConvertFrom<UserApi>(obj, ignore: obj.OldId == 0); // нет служебных записей
            model.Perms = obj.Perms;

            model.IsReportAccess = obj.IsReportAccess;
            model.IsEventLogAccess = obj.IsEventLogAccess;
            model.IsRecipeAccess = obj.IsRecipeAccess;

            model.IsDoserImAccess = obj.IsDoserImAccess;
            model.IsDoserCemAccess = obj.IsDoserCemAccess;
            model.IsDoserWaterAccess = obj.IsDoserWaterAccess;
            model.IsDoserHdAccess = obj.IsDoserHdAccess;

            model.IsRecipeImAccess = obj.IsRecipeImAccess;
            model.IsRecipeCemAccess = obj.IsRecipeCemAccess;
            model.IsRecipeWaterAccess = obj.IsRecipeWaterAccess;
            model.IsRecipeHdAccess = obj.IsRecipeHdAccess;

            model.IsCorrectRecipeAccess = obj.IsCorrectRecipeAccess;
            model.IsRecordMaterialSettingAccess = obj.IsRecordMaterialSettingAccess;

            model.IsCorrectImAccess = obj.IsCorrectImAccess;
            model.IsCorrectCemAccess = obj.IsCorrectCemAccess;
            model.IsCorrectWaterAccess = obj.IsCorrectWaterAccess;
            model.IsCorrectHdAccess = obj.IsCorrectHdAccess;
            model.IsRecordMaterialAccessVisible = obj.IsRecordMaterialAccessVisible;

            model.IsAppCreateAccess = obj.IsAppCreateAccess;
            model.IsAppEditAccess = obj.IsAppEditAccess;
            model.IsAppDeleteAccess = obj.IsAppDeleteAccess;
            model.IsMixerStatusAccess = obj.IsMixerStatusAccess;

            return model;
        }
    }
}