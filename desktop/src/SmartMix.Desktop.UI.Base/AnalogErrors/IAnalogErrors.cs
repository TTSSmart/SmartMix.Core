namespace BSU.UI.Base.AnalogErrors
{
    /// <summary>
    /// Предоставляет доступ к аналоговым ошибкам
    /// </summary>
    public interface IAnalogErrors
    {
        /// <summary>
        /// Возвращает или задаёт информацию об аналоговых ошибках
        /// </summary>
        AnalogErrors AnalogErrors { get; set; }
    }
}