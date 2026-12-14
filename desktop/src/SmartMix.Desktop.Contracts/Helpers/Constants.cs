namespace BSU.API
{
    /// <summary>Представляет вспомогательный класс по глобальным настройкам и параметрам.</summary>
    public static class Constants
    {
        /// <summary>
        /// Возвращает уникальный код объекта.
        /// Используется так же как название рабочей папки с настройками клиента/сервера (%appdata%, %programdata%)
        /// </summary>
        public static string[] LocalConfig = new string[]
        {
           "0123456789 object"
        };

        /// <summary>Количество линий для бэкапера</summary>
        public static int PLC_LINE = 1;

        /// <summary>Максимальное число пар значений калибровки.</summary>
        public const int MaxCalibPairCount = 10; // todo выяснить у PLC

        /// <summary>
        /// Максимальное количество последних завершённых заявок, отображающихся в очереди заявок
        /// </summary>
        public const int MaxCompletedAppsInQueue = 3;

        /// <summary>Идентификатор, определяющий, что объект считается вновь созданным (-1)</summary>
        public const int NewItemId = -1;

        /// <summary>
        /// Стандартный порт сервера
        /// </summary>
        public const int DefaultServerPort = 8001;

        /// <summary>
        /// Стандартный хост сервера по умолчанию.
        /// </summary>
        public const string DefaultServerIpAddress = "localhost";

        /// <summary>
        /// Шаблоны сообщений
        /// </summary>
        public class Text // todo убрать
        {
            public const string DateTimePattern = "yyyy-MM-dd HH:mm:ss";
           

            public const string TabHeaderCalibration = "Калибровка";
            public const string TabHeaderDrop = "Обнуление веса";
            public const string TabHeaderLatch = "Затвор";
            public const string TabHeaderDoserParams = "Параметры дозатора";
     
            public const string TabHeaderTransfer = "Протяжка";
            public const string TabHeaderHumidity = "Долив воды";

            /// <summary> Доступ запрещен</summary>
            public const string NoAccess = "Доступ запрещен";
        }

        /// <summary>
        /// Окончания адресов endpoint'ов службы.
        /// </summary>
        public static class ServiceName
        {
            /// <summary>
            /// EndpointAddressName для IDataService: основной сервисный контракт
            /// </summary>
            public static string DataServiceName = "DataService";

            /// <summary>
            /// EndpointAddressName для IDataServiceErrors: сервис ошибок
            /// </summary>
            public static string DataServiceErrorsName = "DataServiceErrors";

            /// <summary>
            /// EndpointAddressName для IDataServiceApplication: служба заявок механизмов
            /// </summary>
            public static string DataServiceApplicationName = "DataServiceApplication";

            /// <summary>
            /// EndpointAddressName для IDataServiceMechanics: служба обновления механизмов
            /// </summary>
            public static string DataServiceMechanicsName = "DataServiceMechanics";

            /// <summary>
            /// EndpointAddressName для IDataServicePanels: служба работы с сенсорными панелями
            /// </summary>
            public static string DataServicePanelsName = "DataServicePanels";

            /// <summary>
            /// EndpointAddressName для IDataServiceSettingsRecipe: служба работы с настройками рецепта
            /// </summary>
            public static string DataServiceSettingsRecipeName = "SettingsRecipe";

            /// <summary>
            /// EndpointAddressName для IDataServiceAutoStartApplications: служба работы с автозапуском заявки.
            /// </summary>
            public static string DataServiceAutoStartApplicationsName = "AutoSignal";

            /// <summary>
            /// Служба работы с таблицами консистенций.
            /// </summary>
            public static string Consistency = "Consistency";

            /// <summary>
            /// Для работы имитации сигналов на плк
            /// </summary>

            public const string PlcSignalsServiceName = "PlcSignalsService";
        }
    }
}