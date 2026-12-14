using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// Настройки окна редактора рецептов
    /// </summary>
    public class RecipeEditorConfig
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public RecipeEditorConfig()
        {
            IsHumidutyEnabled = true;
            IsDensityEnabled = true;
        }

        /// <summary>
        /// Включить работу с влажностью.
        /// </summary>
        /// <value>Значение по умолчанию: <see langword="true"/></value>
        [XmlAttribute, DefaultValue(true)]
        public bool IsHumidutyEnabled { get; set; }

        /// <summary>
        /// Показывать пересчёт по влажности
        /// </summary>
        [XmlAttribute]
        public bool DisplayHumidity { get; set; }

        /// <summary>
        /// Показывать процент влаги
        /// </summary>
        [XmlAttribute]
        public bool DisplayDetailsHumidity { get; set; }

        /// <summary>
        /// Включить работу с плотностью компонента.
        /// </summary>
        /// <value>Значение по умолчанию: <see langword="true"/></value>
        [XmlAttribute, DefaultValue(true)]
        public bool IsDensityEnabled { get; set; }

        /// <summary>
        /// Показывать пересчёт по плотности
        /// </summary>
        [XmlAttribute]
        public bool DisplayDensity { get; set; }

        /// <summary>
        /// Показывать плотность компонентов
        /// </summary>
        [XmlAttribute]
        public bool DisplayDetailsDensity { get; set; }

        public RecipeConfig RecipeConfig { get; set; }

        public TimeSetConfig TimeSetConfig { get; set; }

        [XmlAttribute]
        public Guid HashId { get; set; }
    }

    /// <summary>
    /// Настройка столбцов рецептов
    /// </summary>
    public class RecipeConfig
    {
        #region Видимость столбцов в редакторе рецептов
        [XmlAttribute]
        public bool IsIm1Enabled { get; set; }
        [XmlAttribute]
        public bool IsIm2Enabled { get; set; }
        [XmlAttribute]
        public bool IsIm3Enabled { get; set; }
        [XmlAttribute]
        public bool IsIm4Enabled { get; set; }
        [XmlAttribute]
        public bool IsIm5Enabled { get; set; }
        [XmlAttribute]
        public bool IsIm6Enabled { get; set; }
        [XmlAttribute]
        public bool IsIm7Enabled { get; set; }
        [XmlAttribute]
        public bool IsIm8Enabled { get; set; }

        [XmlAttribute]
        public bool IsCem1Enabled { get; set; }
        [XmlAttribute]
        public bool IsCem2Enabled { get; set; }
        [XmlAttribute]
        public bool IsCem3Enabled { get; set; }
        [XmlAttribute]
        public bool IsCem4Enabled { get; set; }
        [XmlAttribute]
        public bool IsCem5Enabled { get; set; }

        [XmlAttribute]
        public bool IsWater1Enabled { get; set; }
        [XmlAttribute]
        public bool IsWater2Enabled { get; set; }
        [XmlAttribute]
        public bool IsWater3Enabled { get; set; }
        [XmlAttribute]
        public bool IsWater4Enabled { get; set; }
        [XmlAttribute]
        public bool IsWater5Enabled { get; set; }

        [XmlAttribute]
        public bool IsHd1Enabled { get; set; }
        [XmlAttribute]
        public bool IsHd2Enabled { get; set; }
        [XmlAttribute]
        public bool IsHd3Enabled { get; set; }
        [XmlAttribute]
        public bool IsHd4Enabled { get; set; }
        [XmlAttribute]
        public bool IsHd5Enabled { get; set; }
        [XmlAttribute]
        public bool IsHd6Enabled { get; set; }
        [XmlAttribute]
        public bool IsHd7Enabled { get; set; }
        [XmlAttribute]
        public bool IsHd8Enabled { get; set; }

        [XmlAttribute]
        public bool IsPig1Enabled { get; set; }

        [XmlAttribute]
        public bool IsPig2Enabled { get; set; }

        [XmlAttribute]
        public bool IsPig3Enabled { get; set; }

        [XmlAttribute]
        public bool IsPig4Enabled { get; set; }

        [XmlAttribute]
        public bool IsPig5Enabled { get; set; }

        [XmlAttribute]
        public bool IsPig6Enabled { get; set; }

        [XmlAttribute]
        public bool IsMixerHumidityEnabled { get; set; }

        #endregion
    }
    /// <summary>
    /// Настройка столбцов задержек
    /// </summary>
    public class TimeSetConfig
    {
        #region Видимость задержек дозаторов
        [XmlAttribute]
        public bool IsDoser1TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser1Header { get; set; }
        [XmlAttribute]
        public bool IsDoser2TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser2Header { get; set; }
        [XmlAttribute]
        public bool IsDoser3TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser3Header { get; set; }
        [XmlAttribute]
        public bool IsDoser4TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser4Header { get; set; }
        [XmlAttribute]
        public bool IsDoser5TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser5Header { get; set; }
        [XmlAttribute]
        public bool IsDoser6TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser6Header { get; set; }
        [XmlAttribute]
        public bool IsDoser7TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser7Header { get; set; }
        [XmlAttribute]
        public bool IsDoser8TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser8Header { get; set; }
        [XmlAttribute]
        public bool IsDoser9TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser9Header { get; set; }
        [XmlAttribute]
        public bool IsDoser10TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser10Header { get; set; }
        [XmlAttribute]
        public bool IsDoser11TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser11Header { get; set; }
        [XmlAttribute]
        public bool IsDoser12TimeEnabled { get; set; }
        [XmlAttribute]
        public string Doser12Header { get; set; }
        #endregion
    }
}