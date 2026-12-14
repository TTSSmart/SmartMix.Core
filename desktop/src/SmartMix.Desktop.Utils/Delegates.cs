using System;
using System.Globalization;

namespace BSU.Utils
{
    public class Delegates
    {
        public delegate bool TryParseLiteHandler<T>(string value, out T result);

        public delegate bool TryParseHandler<T>(string value, NumberStyles style, IFormatProvider provider, out T result);
    }
}
