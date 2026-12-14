using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class RecipeTableFilter
    {
        /// <summary>
        /// 
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }
        /// <summary>
        /// Название колонки
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Column { get; set; }
        /// <summary>
        /// Название колонки для пользователя
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Description { get; set; }
        /// <summary>
        /// Вкл/Выкл отображение колонки
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsEnabled { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool IsVisible { get; set; }
    }
}

