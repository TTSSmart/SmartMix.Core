using GalaSoft.MvvmLight;
using System.Collections.ObjectModel;


namespace BSU.UI.Base.AnalogErrors
{
    /// <summary>
    /// Представляет класс описания данных об аналоговых ошибках.
    /// </summary>
    public class AnalogErrors : ViewModelBase
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным номером.
        /// </summary>
        /// <param name="number">Номер бита.</param>
        public AnalogErrors(int number)
        {
            _errorBelowRange = new TemplateAnalogError
            {
                BitNumber = (ushort)number,
                Message = "< 4 mA",
                Value = false
            };
            _errorAboveRange = new TemplateAnalogError
            {
                BitNumber = (ushort)number,
                Message = "> 20 mA",
                Value = false
            };
            _errorCalib = new TemplateAnalogError
            {
                BitNumber = (ushort)number,
                Message = "неправильная калибровка (k = 0)",
                Value = false
            };
            _errorDevice = new TemplateAnalogError
            {
                BitNumber = (ushort)number,
                Message = "ошибка модуля AI",
                Value = false
            };
        }

        /// <summary>
        /// Представляет ошибку "AI - входная величина ниже диапазона"
        /// </summary>
        private TemplateAnalogError _errorBelowRange;
        
        /// <summary>
        /// Аналоговая ошибка "AI - входная величина ниже диапазона"
        /// </summary>
        public TemplateAnalogError ErrorBelowRange
        {
            get { return _errorBelowRange; }
            set
            {
                if (_errorBelowRange == value)
                    return;

                _errorBelowRange = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(HasErrors));
            }
        }

        /// <summary>
        /// Представляет ошибку "AI - входная величина выше диапазона"
        /// </summary>
        private TemplateAnalogError _errorAboveRange;
        
        /// <summary>
        /// Аналоговая ошибка "AI - входная величина выше диапазона"
        /// </summary>
        public TemplateAnalogError ErrorAboveRange
        {
            get { return _errorAboveRange; }
            set
            {
                if (_errorAboveRange == value)
                    return;

                _errorAboveRange = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(HasErrors));
            }
        }

        /// <summary>
        /// Представляет ошибку "AI - ошибка при масштабировании значения"
        /// </summary>
        private TemplateAnalogError _errorCalib;
        
        /// <summary>
        /// Аналоговая ошибка "AI - ошибка при масштабировании значения"
        /// </summary>
        public TemplateAnalogError ErrorCalib
        {
            get { return _errorCalib; }
            set
            {
                if (_errorCalib == value)
                    return;

                _errorCalib = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(HasErrors));
            }
        }

        /// <summary>
        /// Представляет ошибку "AI - ошибка модуля"
        /// </summary>
        private TemplateAnalogError _errorDevice;
       
        /// <summary>
        /// Аналоговая ошибка "AI - ошибка модуля"
        /// </summary>
        public TemplateAnalogError ErrorDevice
        {
            get { return _errorDevice; }
            set
            {
                if (_errorDevice == value)
                    return;

                _errorDevice = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(HasErrors));
            }
        }

        /// <summary>
        /// Возвращает признак наличия аналоговых ошибок
        /// </summary>
        public bool HasErrors
        {
            get 
            {
                return _errorBelowRange.Value || _errorAboveRange.Value || _errorCalib.Value || _errorDevice.Value;
            }
        }

        /// <summary>
        /// Представляет коллекцию всех аналоговых аварий.
        /// </summary>
        private ObservableCollection<TemplateAnalogError> _messages = new ObservableCollection<TemplateAnalogError>();

        /// <summary>
        /// Возвращает коллекцию всех аналоговых аварий
        /// </summary>
        public ObservableCollection<TemplateAnalogError> Messages
        {
            get { return _messages; }
        }

        public void UpdateAnalogErrorValue(KindErrors kindErrors, bool value)
        {
            switch (kindErrors)
            {
                case KindErrors.BelowRange:
                    ErrorBelowRange.Value = value;
                    break;

                case KindErrors.AboveRange:
                    ErrorAboveRange.Value = value;
                    break;

                case KindErrors.Calib:
                    ErrorCalib.Value = value;
                    break;

                case KindErrors.Device:
                    ErrorDevice.Value = value;
                    break;
            }
            UpdateErrors();
        }

        private void UpdateErrors()
        {
            RaisePropertyChanged(nameof(HasErrors));

            ChangeCollection(_errorBelowRange);
            ChangeCollection(_errorAboveRange);
            ChangeCollection(_errorCalib);
            ChangeCollection(_errorDevice);
        }

        private void ChangeCollection(TemplateAnalogError analogError)
        {
            if (analogError.Value)
            {
                if (!_messages.Contains(analogError))
                    _messages.Add(analogError);
            }
            else
            {
                if (_messages.Contains(analogError))
                    _messages.Remove(analogError);
            }
        }

        public enum KindErrors
        {
            BelowRange,
            AboveRange,
            Calib,
            Device
        }
    }
}