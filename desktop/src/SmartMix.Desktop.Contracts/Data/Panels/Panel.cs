namespace BSU.API.Data.Panels
{
    /// <summary>
    /// Панель управления
    /// </summary>
    public class Panel
    {
        /// <summary>
        /// Адрес панели
        /// </summary>
        public string Address { get; set; }
        
        /// <summary>
        /// Порт
        /// </summary>
        public int Port { get; set; }
        
        /// <summary>
        /// Номер
        /// </summary>
        public int Number { get; set; }
        
        /// <summary>
        /// Номер поста
        /// </summary>
        public int PostNumber { get; set; }
        
        /// <summary>
        /// Название поста
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// В ручном
        /// </summary>
        public bool IsManual { get; set; }

        public PanelElement[] PanelElements { get; set; }

        /// <summary>
        /// Информация по клиента
        /// </summary>
        public Client Client { get; set; }

        /// <summary>
        /// Информация по машине
        /// </summary>
        public Car Car { get; set; }
    }
}
