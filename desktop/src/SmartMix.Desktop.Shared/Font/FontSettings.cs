using System;
using System.Xml.Serialization;

namespace BSU.Shared
{
    [Serializable]
    public class FontSettings
    {
        private int _size = 14;
        private bool _isItalic = false;
        private bool _isBold = false;
        /// <summary>
        /// Размер шрифта
        /// </summary>
        [XmlAttribute]
        public int Size
        {
            get => this._size;
            set => this._size = value;
        }
        /// <summary>
        /// Текст итальянец?
        /// </summary>
        [XmlAttribute]
        public bool IsItalic
        {
            get => this._isItalic;
            set => this._isItalic = value;
        }
        /// <summary>
        /// Жирный текст или нет
        /// </summary>
        [XmlAttribute]
        public bool IsBold
        {
            get => this._isBold;
            set => this._isBold = value;
        }
    }
}
