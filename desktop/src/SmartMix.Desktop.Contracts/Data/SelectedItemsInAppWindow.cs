using System.Xml.Serialization;

namespace BSU.API.Data
{
    /// <summary>
    /// Класс описания последнего состояния параметров и настроек заявки.
    /// </summary>
    public class SelectedItemsInAppWindow
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// </summary>
        public SelectedItemsInAppWindow()
        {
            Volume = 1d;

            // значение -1/0: нет выбранного значения в списке.
            ClientId = Constants.NewItemId;
            CarId = Constants.NewItemId;
            RecipeId = Constants.NewItemId;
            ProductId = Constants.NewItemId;

            CategoryId = Constants.NewItemId;
            MixerNumber = Constants.NewItemId;

            OnlyAvailableMaterial = true;
        }

        /// <summary>
        /// Id выбранного клиента
        /// </summary>
        /// <value>Значение -1/0, если клиент не был установлен, иначе - ID клиента.</value>
        [XmlAttribute]
        public int ClientId { get; set; }

        /// <summary>
        /// Id последней машины
        /// </summary>
        /// <value>Значение -1/0, если машина не была установлена, иначе - ID машины.</value>
        [XmlAttribute]
        public int CarId { get; set; }

        /// <summary>
        /// Id последнего рецепта
        /// </summary>
        /// <value>Значение -1/0, если рецепт не была установлен, иначе - ID рецепта.</value>
        [XmlAttribute]
        public int RecipeId { get; set; }

        /// <summary>
        /// Id последней категории
        /// </summary>
        /// <value>Значение -1, если категория не была установлена, иначе - ID категории.</value>
        [XmlAttribute]
        public int CategoryId { get; set; }

        /// <summary>
        /// Последнее значение выбранного объёма заявки, в куб.м.
        /// </summary>
        /// <value>Значение по умолчанию: 1 куб.м.</value>
        [XmlAttribute]
        public double Volume { get; set; }

        /// <summary>
        /// Макс объем на замес
        /// </summary>
        /// <value>Значение по умолчанию: 1 куб.м.</value>
        [XmlAttribute]
        public double Volume_batch { get; set; }

        /// <summary>
        /// Флаг заявки по остатку
        /// </summary>
        /// <value>Значение по умолчанию: false.</value>
        [XmlAttribute]
        public bool LastBatchFlagVolume { get; set; }

        /// <summary>
        /// Номер последнего выбранного смесителя
        /// </summary>
        /// <value>Значение -1, если смеситель не был установлен, иначе - уникальный номер смесителя.</value>
        [XmlAttribute]
        public int MixerNumber { get; set; }

        /// <summary>
        /// Последний выбор быстрого фильтра "Учитывать материал в бункерах".
        /// </summary>
        /// <value>Значение по умолчанию: <see langword="true"/></value>
        [XmlAttribute]
        public bool OnlyAvailableMaterial { get; set; }

        /// <summary>
        /// Выбрана ли была быстрая заявка
        /// </summary>
        /// <value>Значение по умолчанию: <see langword="false"/></value>
        [XmlAttribute]
        public bool IsSpeedApp { get; set; }

        /// <summary>
        /// ID продукции.
        /// </summary>
        /// <value>Значение -1/0, если продукт не был установлен, иначе - ID продукции.</value>
        [XmlAttribute]
        public int ProductId { get; set; }

        /// <summary>
        /// Верно, если для работы выбран продукт
        /// </summary>
        /// <value>Значение по умолчанию: <see langword="false"/></value>
        [XmlAttribute]
        public bool IsWorkProduct { get; set; }

        /// <summary>
        /// Выбранный пост типа <see cref="BSU.API.Data.PostUnload"/>
        /// </summary>
        /// <value>Значение по умолчанию: 0: <see cref="BSU.API.Data.PostUnload.None"/></value>
        [XmlAttribute]
        public int PostUnload { get; set; }
    }
}