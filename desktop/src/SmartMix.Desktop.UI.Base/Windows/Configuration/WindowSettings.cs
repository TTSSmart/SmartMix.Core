using System.Windows;
using System.Xml.Serialization;

namespace BSU.UI.Base.Windows.Configuration
{
    public class SerializableSize
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public SerializableSize()
            : this(0d, 0d)
        {
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с указанной шириной и высотой.
        /// </summary>
        /// <param name="width">Ширина.</param>
        /// <param name="height">Высота.</param>
        public SerializableSize(double width, double height)
        {
            Width = width;
            Height = height;
        }

        /// <summary>Ширина</summary>
        [XmlAttribute]
        public double Width { get; set; }

        /// <summary>Высота</summary>
        [XmlAttribute]
        public double Height { get; set; }

        /// <summary>
        /// Неявное преобразование типа
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public static implicit operator Size(SerializableSize size)
        {
            return new Size(size.Width, size.Height);
        }

        /// <summary>
        /// Неявное преобразование типа
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        public static implicit operator SerializableSize(Size size)
        {
            return new SerializableSize(size.Width, size.Height);
        }
    }

    public class SerializablePoint
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public SerializablePoint()
            : this(0d, 0d)
        {
        }

        public SerializablePoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Положение по горизонтальной оси Х</summary>
        [XmlAttribute]
        public double X { get; set; }

        /// <summary>Положение по вертикальной оси Y</summary>
        [XmlAttribute]
        public double Y { get; set; }

        /// <summary>
        /// Возвращает признак позиции по умолчанию.
        /// </summary>
        [XmlIgnore]
        public bool IsDefault
        {
            get
            {
                return X == -1d && Y == -1d;
            }
        }

        /// <summary>
        /// Неявное преобразование типа
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public static implicit operator Point(SerializablePoint point)
        {
            return new Point(point.X, point.Y);
        }

        /// <summary>
        /// Неявное преобразование типа
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public static implicit operator SerializablePoint(Point point)
        {
            return new SerializablePoint(point.X, point.Y);
        }
    }

    /// <summary>
    /// Пользовательские настройки окна.
    /// </summary>
    public class WindowSettings
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public WindowSettings()
        {
            Size = new SerializableSize();
            Position = new SerializablePoint(-1d, -1d);
            WindowState = WindowState.Maximized;
        }

        /// <summary>Размер окна</summary>
        [XmlElement(ElementName = "Size")]
        public SerializableSize Size { get; set; }

        /// <summary>Позиция окна</summary>
        [XmlElement(ElementName = "Position")]
        public SerializablePoint Position { get; set; }

        /// <summary>
        /// Состояние окна.
        /// </summary>
        [XmlAttribute("WindowState")]
        public WindowState WindowState { get; set; }

        /// <summary>
        /// Возвращает признак состояния окна "По умолчанию".
        /// </summary>

        [XmlIgnore]
        public bool IsDefault
        {
            get
            {
                return Size == new Size() && Position == new Point(-1d, -1d);
            }
        }

        /// <summary>
        /// Выполняет сброс размеров и позиции в значение по умолчанию.
        /// </summary>
        internal void ToDefault()
        {
            Size = new Size();
            Position = new Point(-1d, -1d);
        }

        /// <summary>
        /// Сбрасывает значения позиции в значение по умолчанию.
        /// </summary>
        internal void ResetPosition()
        {
            Position = new Point(-1d, -1d);
        }
    }
}