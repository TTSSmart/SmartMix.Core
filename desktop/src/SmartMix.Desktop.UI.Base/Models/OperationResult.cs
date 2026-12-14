namespace BSU.UI.Base.Models
{
    using System;

    /// <summary>
    /// Представляет базовый класс результата операции.
    /// </summary>
    public class OperationResult : PresentationObject
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным текстом.
        /// </summary>
        /// <param name="text">Текст ответа.</param>
        public OperationResult(string text)
        {
            Text = text;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с указанным кодом и текстом.
        /// </summary>
        /// <param name="code">Код ответа.</param>
        /// <param name="text">Текст ответа.</param>
        public OperationResult(long code, string text)
            : this(text)
        {
            Code = code;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса для указанного исключения.
        /// </summary>
        /// <param name="ex">Исключение.</param>
        public OperationResult(Exception ex)
        {
            Code = ex.HResult;
            Text = ex.GetBaseException().Message;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса для указанного  сообщения и исключения.
        /// </summary>
        /// <param name="error">Сообщение.</param>
        /// <param name="ex">Исключение.</param>
        public OperationResult(string error, Exception ex)
           : this(ex)
        {
            Text = $"{error}: {Text}";
        }

        /// <summary>
        /// Представляет код ответа.
        /// </summary>
        private long _code;

        /// <summary>
        /// Возвращает или задаёт код ответа.
        /// </summary>
        public long Code
        {
            get
            {
                return _code;
            }
            protected set
            {
                if (_code != value)
                {
                    _code = value;
                    OnPropertyChanged(nameof(Code));
                    OnPropertyChanged(nameof(IsError));
                }
            }
        }

        /// <summary>
        /// Представляет текст ответа.
        /// </summary>
        private string _text;

        /// <summary>
        /// Возвращает или задаёт текст ответа.
        /// </summary>
        public string Text
        {
            get
            {
                return _text;
            }
            protected set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged(nameof(Text));
                }
            }
        }

        /// <summary>
        /// Возвращает признак ошибочного ответа.
        /// </summary>
        /// <value>
        /// Значение <see langword="true"/>, если во время выполнения операции произошла ошибка, 
        /// значение <see langword="false"/>, если операция выполнена успешно.
        /// </value>
        public bool IsError
        {
            get
            {
                return Code != 0;
            }
        }

        /// <summary>
        /// Представляет индекс операции.
        /// </summary>
        private int _index;

        /// <summary>
        /// Возвращает или задаёт индекс операции.
        /// </summary>
        public int Index
        {
            get
            {
                return _index;
            }
            set
            {
                if (_index != value)
                {
                    _index = value;
                    OnPropertyChanged(nameof(Index));
                }
            }
        }
    }
}
