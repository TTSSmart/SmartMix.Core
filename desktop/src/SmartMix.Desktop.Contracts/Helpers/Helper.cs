namespace BSU.API.Helpers
{
    using BSU.API.Data.Recipes;
    using BSU.Utils.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;
    using System.Reflection;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    /// Представляет вспомогательный класс по общим методам и функциям.
    /// </summary>
    internal static class Helper
    {
        /// <summary>
        /// Возвращает словарь для указанного перечисления, где ключом является значение перечисления, а значение - строковое описание из атрибута <see cref="DescriptionAttribute"/>.
        /// </summary>
        /// <typeparam name="TEnum">Тип перечисления.</typeparam>
        /// <returns></returns>
        public static Dictionary<TEnum, string> GetEnumValues<TEnum>()
            where TEnum : struct, IConvertible
        {
            if (!typeof(TEnum).IsEnum)
                throw new ArgumentException("Неверный тип");

            Dictionary<TEnum, string> dict = new Dictionary<TEnum, string>();

            Array values = Enum.GetValues(typeof(TEnum));
            foreach (TEnum item in values)
                dict.Add(item, Helper.GetEnumDescription(item));

            return dict;
        }

        /// <summary>
        /// Возвращает данные из атрибута <see cref="DescriptionAttribute"/>.
        /// </summary>
        /// <param name="value">Значение перечисления.</param>
        /// <returns>Значение атрибута.</returns>
        public static string GetEnumDescription<T>(T value)
        {
            var memberInfo = typeof(T).GetMember(value.ToString()).SingleOrDefault();
            if (memberInfo == null) return value.ToString();
            var descriptionAttribute =
                memberInfo.GetCustomAttribute<DescriptionAttribute>();
            return descriptionAttribute != null ? descriptionAttribute.Description : string.Empty;
        }

        /// <summary>
        /// Возвращает данные из атрибута Text.
        /// </summary>
        /// <param name="value">Значение перечисления.</param>
        /// <returns>Значение атрибута.</returns>
        internal static string GetText<T>(T value)
        {
            var memberInfo = typeof(T).GetMember(value.ToString()).SingleOrDefault();
            if (memberInfo == null) return value.ToString();

            var textAttribute = memberInfo.GetCustomAttribute<TextAttribute>();
            return textAttribute != null ? textAttribute.Text : string.Empty;
        }

        /// <summary>
        /// Возвращает данные из атрибута.
        /// </summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        /// <param name="value">Значение.</param>
        /// <returns>Атрибут.</returns>
        internal static TAttr GetCustomAttribute<T, TAttr>(T value)
            where TAttr : Attribute, new()
        {
            var memberInfo = typeof(T).GetMember(value.ToString()).SingleOrDefault();
            if (memberInfo == null) return null;

            return memberInfo.GetCustomAttribute(typeof(TAttr), true) as TAttr;
        }

        /// <summary>
        /// Возвращает данные из атрибута для свойства <paramref name="propertyName"/>.
        /// </summary>
        /// <param name="type">Тип свойства.</param>
        /// <param name="propertyName">Наименование свойства.</param>
        /// <returns>Значение атрибута.</returns>
        internal static string GetAttribute<T>(Type type, string propertyName)
            where T : Attribute
        {
            var propertyInfo = type.GetProperty(propertyName);
            if (propertyInfo == null)
                return propertyName;

            object attribute =
                propertyInfo.GetCustomAttributes(typeof(T), true).FirstOrDefault();
            return attribute != null ? GetValue<T>(attribute) : propertyName;
        }

        /// <summary>
        /// Возвращает значение атрибута.
        /// </summary>
        /// <typeparam name="T">Тип атрибута.</typeparam>
        /// <param name="attr">Атрибут.</param>
        /// <returns>Строковое значение атрибута.</returns>
        internal static string GetValue<T>(object attr)
            where T : Attribute
        {
            //if (attr is XmlAttributeAttribute)
            //    return ((XmlAttributeAttribute)attr).AttributeName;

            if (attr is TextAttribute)
                return ((TextAttribute)attr).Text;

            if (attr is DescriptionAttribute)
                return ((DescriptionAttribute)attr).Description;

            throw new NotImplementedException(attr.GetType().ToString());
        }

        /// <summary>
        /// Вычисляет, относится ли указанный тип материала к инертным материалам. Возвращает результат проверки.
        /// </summary>
        /// <param name="componentType">Тип материала.</param>
        /// <returns>Значение <see langword="true"/>, если материал является инертным, иначе - значение <see langword="false"/>.</returns>
        public static bool IsIndustrialMaterial(int componentType)
        {
            return componentType == (int)ComponentType.ImFineGravel || componentType == (int)ComponentType.ImLargeGravel; // todo дублирование кода
        }

        /// <summary>
        /// Получить хэш из строки
        /// </summary>
        /// <param name="text">Целевая строка, из которой будет получен хэш</param>
        /// <returns></returns>
        public static string ComputeMd5Hash(string text)
        {
            text = string.IsNullOrEmpty(text) ? "" : text;
            MD5 md5Hasher = MD5.Create();

            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(text));

            var sBuilder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }
    }
}
