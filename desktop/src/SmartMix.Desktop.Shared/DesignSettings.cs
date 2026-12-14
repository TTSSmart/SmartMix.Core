using BSU.Shared.Controls;
using System;

namespace BSU.Shared
{
    /// <summary>
    /// UI настройки приложения
    /// </summary>
    [Serializable]
    public class DesignSettings
    {
        /// <summary>
        /// Путь до этого файла
        /// </summary>
        [NonSerialized] private string _location;
        
        /// <summary>
        /// Настройки UI бункера
        /// </summary>
        public BunkerDesignSettings BunkerSettings { get; set; } = new BunkerDesignSettings();
        
        /// <summary>
        /// Установить путь до файла. PS нужно для доступ к сериализации / десериализации из BSU.Controls
        /// </summary>
        /// <param name="fileLocation"></param>
        public void SetLocation(string fileLocation)
        {
            if (_location != null) throw new Exception("Путь до настроек приложения уже установлен.");
            _location = fileLocation;
        }
        public string GetLocation()
        { 
            return _location;
        }
    }
}
