using System;

namespace BSU.API.Data.Panels
{
    /// <summary>
    /// Информация о ячейке на панели
    /// </summary>
    public class PanelElement : IComparable
    {
        /// <summary>
        ///  Информация о ячейке на панели
        /// </summary>
        public PanelElement()
        {
            Recipe = new BaseInfo();
            Production = new BaseInfo();
        }

        /// <summary>
        /// Номер кнопки
        /// </summary>
        public int ButtonNumber { get; set; }

        /// <summary>
        /// Рецепт
        /// </summary>
        public BaseInfo Recipe { get; set; }

        /// <summary>
        /// Номер продукта
        /// </summary>
        public BaseInfo Production { get; set; }

        /// <summary>
        /// Обновление
        /// </summary>
        public bool IsUpdate { get; set; }

        /// <summary>
        /// Сортировка 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public int CompareTo(object obj)
        {
            var other = obj as PanelElement;

            return ButtonNumber.CompareTo(other.ButtonNumber);
        }
    }
}
