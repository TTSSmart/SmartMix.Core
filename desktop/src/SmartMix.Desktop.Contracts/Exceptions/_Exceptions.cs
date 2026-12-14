using System;
using System.Runtime.Serialization;

namespace BSU.API.Exceptions
{
    /// <summary>
    /// Представляет ошибку: "Объект не проинициализирован".
    /// </summary>
    public class InstanceNotInitializedException : Exception
    {
        public InstanceNotInitializedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        public InstanceNotInitializedException(string message)
            : base(message)
        {
        }

        public InstanceNotInitializedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
