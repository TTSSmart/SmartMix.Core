namespace BSU.UI.Base.Windows.Configuration
{
    /// <summary>
    /// Представляет интерфейс по управлению пользовательскими настройками окна.
    /// </summary>
    public interface IHaveWindowSettings
    {
        /// <summary>
        /// Пользовательские настройки окна: положение, размер, состояние, etc.
        /// </summary>
        WindowSettings WindowSettings { get; set; }
    }
}