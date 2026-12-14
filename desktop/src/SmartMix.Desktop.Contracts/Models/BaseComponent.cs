namespace BSU.API.Models
{
    using BSU.API.Data.Recipes;

    /// <summary>
    /// Представляет класс описания базовой информации по компоненту.
    /// </summary>
    public class BaseComponent : BaseData
    {
        /// <summary>
        /// Возвращает или задаёт тип компонента.
        /// </summary>
        public ComponentType Type { get; set; }
    }
}
