namespace BSU.API.Data.Reporting
{
    using BSU.API.Data.Recipes;

    /// <summary>
    /// Бункер остатков
    /// </summary>
    public class BunkerConsumptionTemplate
    {
        /// <summary>
        /// Название 
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Номер бункера
        /// </summary>
        public int NumberBunker { get; set; }

        /// <summary>
        /// Номер сенсора
        /// </summary>
        public int SensorNum { get; set; }

        /// <summary>
        /// Тип компонента
        /// </summary>
        public ComponentType Type { get; set; }
    }
}