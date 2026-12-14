namespace BSU.API.Data
{
    using BSU.API.Data.RestObjects;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Пользователь</summary>
    [KnownType(typeof(ExUser))]
    [DataContract]
    public class User : BaseInfo, ICloneable<User>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public User()
        {
            Perms = new PermissionLevel();
        }

        /// <summary>Уровень доступа</summary>
        [DataMember(IsRequired = true)]
        public PermissionLevel Perms { get; set; }

        /// <summary>Возвращает признак наличия у пользователя высокого уровня доступа.</summary>
        public bool HasHighPermissionLevel => Perms == PermissionLevel.Admin || Perms == PermissionLevel.SuperUser;

        /// <summary>
        /// Возвращает признак наличия у пользователя минимальных прав без доступа к рабочим процессам: супервизор.
        /// </summary>
        public bool IsSuperVisor
        {
            get { return Perms == PermissionLevel.SuperVisor || Perms == PermissionLevel.NoPermission; }
        }

        /// <summary>
        /// <para>Уровень доступа к объекту</para>
        /// <para>key - название объекта/переменной</para>
        /// <para>value - уровень доступа</para>
        /// </summary>
        [DataMember(IsRequired = true)]
        public Dictionary<string, UserPermissions> AccessLevels { get; set; }  // todo выяснить, почему работаем с NULL вместо пустой коллекции

        #region Работа с формами

        /// <summary>Работа с отчетами </summary>
        [DataMember]
        public bool IsReportAccess { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsFilterAccess { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsEditorSettingsAccess { get; set; }

        /// <summary>Работа с журналом событий </summary>
        [DataMember]
        public bool IsEventLogAccess { get; set; }

        /// <summary>Работа с отчётами </summary>
        [DataMember]
        public bool IsRecipeAccess { get; set; }

        #endregion

        #region Дозирование

        /// <summary>Работа с дозирование ИМ </summary>
        [DataMember]
        public bool IsDoserImAccess { get; set; }

        /// <summary>Работа с дозирование цемента </summary>
        [DataMember]
        public bool IsDoserCemAccess { get; set; }

        /// <summary>Работа с дозирование воды </summary>
        [DataMember]
        public bool IsDoserWaterAccess { get; set; }

        /// <summary>Работа с дозирование химии </summary>
        [DataMember]
        public bool IsDoserHdAccess { get; set; }

        #endregion

        #region Рецептура

        /// <summary>Работа с рецептурой ИМ </summary>
        [DataMember]
        public bool IsRecipeImAccess { get; set; }

        /// <summary>Работа с дозирование цемента </summary>
        [DataMember]
        public bool IsRecipeCemAccess { get; set; }

        /// <summary>Работа с дозирование воды </summary>
        [DataMember]
        public bool IsRecipeWaterAccess { get; set; }

        /// <summary>Работа с дозирование химии </summary>
        [DataMember]
        public bool IsRecipeHdAccess { get; set; }

        #endregion

        #region Общий доступ

        /// <summary>Общий доступ к корректировкам в рецептах </summary>
        [DataMember]
        public bool IsCorrectRecipeAccess { get; set; }

        /// <summary>Работа с учётом материала </summary>
        [DataMember]
        public bool IsRecordMaterialSettingAccess { get; set; }

        /// <summary>Просмотр информации по учёту материала</summary>
        [DataMember]
        public bool IsRecordMaterialAccessVisible { get; set; }

        #endregion Общий доступ

        #region Оперативная корректировка

        /// <summary>Работа с оперативной корректировкой ИМ </summary>
        [DataMember]
        public bool IsCorrectImAccess { get; set; }

        /// <summary>Работа с  оперативной корректировкой цемента </summary>
        [DataMember]
        public bool IsCorrectCemAccess { get; set; }

        /// <summary>Работа с  оперативной корректировкой воды </summary>
        [DataMember]
        public bool IsCorrectWaterAccess { get; set; }

        /// <summary>Работа с  оперативной корректировкой химии </summary>
        [DataMember]
        public bool IsCorrectHdAccess { get; set; }

        #endregion

        #region Управление заявками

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
        #endregion

        /// <summary>
        /// Получить уровень доступа по ключу <paramref name="key"/>.
        /// Возвращает результат выполнения операции.
        /// </summary>
        /// <param name="key">Название объекта/реквизита/переменной</param>
        /// <returns>Разрешения и доступ к объекту.</returns>
        public UserPermissions GetPermissionsForObject(string key)
        {
            if (AccessLevels.ContainsKey(key))
                return AccessLevels[key];

            if (HasHighPermissionLevel)
                return new UserPermissions();
            
            return UserPermissions.CreateReadOnly();
        }

        /// <inheritdoc/>
        public new User Clone()
        {
            var user = (User)MemberwiseClone();
            user.AccessLevels = AccessLevels != null ? new Dictionary<string, UserPermissions>(AccessLevels) : null;
            return user;
        }

        /// <summary>
        /// Создание дубликата для сервера
        /// </summary>
        /// <returns></returns>
        public User CloneWithoutAccessLevels()
        {
            return new User
            {
                Id = Id,
                OldId = OldId,
                Name = Name,
                Perms = Perms
            };
        }

        /// <inheritdoc/>
        public static explicit operator User(UserApi model)
        {
            if (model == null) return null;

            var obj = new User();
            obj.Id = model.Id;
            obj.Name = model.Name;
            obj.Perms = model.Perms;

            obj.IsReportAccess = model.IsReportAccess;
            obj.IsEventLogAccess = model.IsEventLogAccess;
            obj.IsRecipeAccess = model.IsRecipeAccess;

            obj.IsDoserImAccess = model.IsDoserImAccess;
            obj.IsDoserCemAccess = model.IsDoserCemAccess;
            obj.IsDoserWaterAccess = model.IsDoserWaterAccess;
            obj.IsDoserHdAccess = model.IsDoserHdAccess;

            obj.IsRecipeImAccess = model.IsRecipeImAccess;
            obj.IsRecipeCemAccess = model.IsRecipeCemAccess;
            obj.IsRecipeWaterAccess = model.IsRecipeWaterAccess;
            obj.IsRecipeHdAccess = model.IsRecipeHdAccess;
            obj.IsCorrectRecipeAccess = model.IsCorrectRecipeAccess;
            obj.IsRecordMaterialSettingAccess = model.IsRecordMaterialSettingAccess;

            obj.IsCorrectImAccess = model.IsCorrectImAccess;
            obj.IsCorrectCemAccess = model.IsCorrectCemAccess;
            obj.IsCorrectWaterAccess = model.IsCorrectWaterAccess;
            obj.IsCorrectHdAccess = model.IsCorrectHdAccess;
            obj.IsRecordMaterialAccessVisible = model.IsRecordMaterialAccessVisible;

            obj.IsAppEditAccess = model.IsAppEditAccess;
            obj.IsAppCreateAccess = model.IsAppCreateAccess;
            obj.IsAppDeleteAccess = model.IsAppDeleteAccess;
            obj.IsMixerStatusAccess = model.IsMixerStatusAccess;

            return obj;
        }

    }
}