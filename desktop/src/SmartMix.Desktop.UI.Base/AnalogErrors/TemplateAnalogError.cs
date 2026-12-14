using GalaSoft.MvvmLight;

namespace BSU.UI.Base.AnalogErrors
{
    /// <summary>
    /// Шаблон аналоговой ошибки
    /// </summary>
    public class TemplateAnalogError : ViewModelBase
    {
        /// <summary>
        /// Представляет номер бита в соответствующей переменной регистра (начинается с 1)
        /// </summary>
        private ushort _bitNumber;

        /// <summary>
        /// Номер бита в соответствующей переменной регистра (начинается с 1)
        /// </summary>
        public ushort BitNumber
        {
            get { return _bitNumber; }
            set
            {
                if (_bitNumber == value)
                    return;

                _bitNumber = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// Представляет флаг наличия ошибки.
        /// </summary>
        private bool _value;

        /// <summary>
        /// Возвращает или задаёт флаг наличия ошибки.
        /// </summary>
        /// <value>Значение <see langword="true"/>, если ошибка есть, значение <see langword="false"/>, если ошибки нет.</value>
        public bool Value
        {
            get { return _value; }
            set
            {
                if (_value == value)
                    return;

                _value = value;
                RaisePropertyChanged();
            }
        }

        /// <summary>
        /// Представляет текст ошибки.
        /// </summary>
        private string _message;

        /// <summary>
        /// Возвращает или задаёт текст ошибки.
        /// </summary>
        public string Message
        {
            get { return _message; }
            set
            {
                if (_message == value)
                    return;

                _message = value;
                RaisePropertyChanged();
            }
        }
    }
}
