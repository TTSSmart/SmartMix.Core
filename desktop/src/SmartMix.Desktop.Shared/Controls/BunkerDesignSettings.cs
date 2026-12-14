using System;

namespace BSU.Shared.Controls
{
    /// <summary>
    /// Настройки UI бункера
    /// </summary>
    [Serializable]
    public class BunkerDesignSettings 
    {
        /// <summary>
        /// Настройки шрифта материала
        /// </summary>
        public FontSettings MaterialFont { get; set; } = new FontSettings() { Size = 12 };

        /// <summary>
        /// Настройки шрифта имя бункера
        /// </summary>
        public FontSettings LabelFont { get; set; } = new FontSettings();
    }
}
