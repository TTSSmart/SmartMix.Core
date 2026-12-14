namespace BSU.API.Data
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Пользователь</summary>
    [DataContract]
    public class ExUser : User, ICloneable<ExUser>
    {
        public ExUser()
        { }

        public ExUser(User user) // todo убрать это
        {
            Id = user.Id;
            Name = user.Name;
            Perms = user.Perms;
            Password = string.Empty;

            IsReportAccess = user.IsReportAccess;
            IsEventLogAccess = user.IsEventLogAccess;
            IsRecipeAccess = user.IsRecipeAccess;

            IsDoserImAccess = user.IsDoserImAccess;
            IsDoserCemAccess = user.IsDoserCemAccess;
            IsDoserWaterAccess = user.IsDoserWaterAccess;
            IsDoserHdAccess = user.IsDoserHdAccess;

            IsRecipeImAccess = user.IsRecipeImAccess;
            IsRecipeCemAccess = user.IsRecipeCemAccess;
            IsRecipeWaterAccess = user.IsRecipeWaterAccess;
            IsRecipeHdAccess = user.IsRecipeHdAccess;
            IsEditorSettingsAccess = user.IsEditorSettingsAccess;
            IsCorrectRecipeAccess = user.IsCorrectRecipeAccess;
            IsRecordMaterialSettingAccess = user.IsRecordMaterialSettingAccess;

            IsFilterAccess = user.IsFilterAccess;
            IsCorrectImAccess = user.IsCorrectImAccess;
            IsCorrectCemAccess = user.IsCorrectCemAccess;
            IsCorrectWaterAccess = user.IsCorrectWaterAccess;
            IsCorrectHdAccess = user.IsCorrectHdAccess;
            IsRecordMaterialAccessVisible = user.IsRecordMaterialAccessVisible;

            IsAppEditAccess = user.IsAppEditAccess;
            IsAppCreateAccess = user.IsAppCreateAccess;
            IsAppDeleteAccess = user.IsAppDeleteAccess;
            IsMixerStatusAccess = user.IsMixerStatusAccess;
        }

        /// <summary>Пароль</summary>
        [DataMember]
        public string Password { get; set; }

        /// <inheritdoc/>
        public new ExUser Clone()
        {
            var user = (ExUser)MemberwiseClone();
            user.AccessLevels = AccessLevels != null ? new Dictionary<string, UserPermissions>(AccessLevels) : null;
            return user;
        }
    }
}
