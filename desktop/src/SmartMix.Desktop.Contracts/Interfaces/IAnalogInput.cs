namespace BSU.API
{
    /// <summary>
    /// Предоставляет доступ к номеру аналогового входа
    /// </summary>
    public interface IAnalogInput
    {
        /// <summary>
        /// Номер аналогового входа в таблице сигналов AI.
        /// </summary>
        int AiNumber { get; }
    }
}