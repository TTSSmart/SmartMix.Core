namespace BSU.API.Models
{
    /// <summary>
    /// Класс описания базовой информации по бизнес-объекту SmartMix.
    /// </summary>
    public class BaseData
    {
        /// <summary>
        /// Возвращает или задаёт идентификатор.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Возвращает или задаёт наименование.
        /// </summary>
        public string Name { get; set; }
    }
}
