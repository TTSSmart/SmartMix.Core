using System;
using System.Collections.Generic;
using System.Linq;

namespace BSU.API.Data
{
    /// <summary>
    /// Расширения
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Преобразование bool в int 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int ToInt(this bool value) => value ? 1 : 0;

        /// <summary>
        /// Конвертирует каждые 8 байт в 1 число в формате.
        /// <para>Если массив не кратен 8 вернёт исключение <see cref="ArgumentException"/></para>
        /// </summary>
        /// <param name="bytes"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <returns></returns>
        public static double[] ToDoubles(this byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));
            if (bytes.Length % 8 != 0)
                throw new ArgumentException("Неверный формат данных", nameof(bytes));

            List<double> values = new List<double>();

            for (int i = 8; i < bytes.Length; i += 8)
            {
                if (i == 8)
                    values.Add(BitConverter.ToDouble(bytes.Take(i).ToArray(), 0));
                else
                    values.Add(BitConverter.ToDouble(bytes.Skip(i).Take(8).ToArray(), 0));
            }

            return values.ToArray();
        }
        
        public static int ToInt(this double value)
        {
            int result = 0;

            int.TryParse(Math.Round(value, 0).ToString(), out result);
            return result;
        }
        public static int[] ToIntArray(this double[] values)
        {
            var list = new List<int>();
            foreach (var value in values)
            {
                list.Add(ToInt(value));
            }
            return list.ToArray();
        }
    }
}
