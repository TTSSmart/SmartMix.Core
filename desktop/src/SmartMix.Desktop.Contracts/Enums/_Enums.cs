using System.ComponentModel;
using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>Уровень доступа пользователя</summary>
    [DataContract]
    public enum PermissionLevel
    {
        /// <summary>
        /// Супервизор
        /// </summary>
        /// <value>Доступ к просмотру рабочего процесса, при этом отдельно настраивается доступ к просмотру журнала событий и отчетам.</value>
        /// <remarks>Доступ к объектам осуществляется по уровню <see cref="User"/>.</remarks>
        [Description("Супервизор")]
        [EnumMember]
        SuperVisor = 5,

        /// <summary>
        /// Временный сервисный пользователь PNR
        /// </summary>
        [Description("Служебный пользователь")]
        [EnumMember]
        SuperTempUser = 4,

        /// <summary>
        /// Обычный пользователь
        /// </summary>
        /// <value>Частичный доступ к рабочему процессу.</value>
        [Description("Пользователь")]
        [EnumMember]
        User = 3,

        /// <summary>
        /// Администратор
        /// </summary>
        /// <value>Полный доступ к объектам</value>
        [Description("Администратор")]
        [EnumMember]
        Admin = 2,

        /// <summary>
        /// Служебный пользователь с логином service, API user
        /// </summary>
        /// <value>Полный доступ к объектам, как у администратора</value>
        [Description("Суперпользователь")]
        [EnumMember]
        SuperUser = 1,

        /// <summary>
        /// Не определен: без доступа
        /// </summary>
        [Description("Гость")]
        [EnumMember]
        NoPermission = 0
    }

    /// <summary>Уровень доступа к объекту</summary>
    [DataContract]
    public enum AccessLevel
    {
        /// <summary>
        /// Разрешение на чтение и запись
        /// </summary>
        [EnumMember]
        ReadWrite = 2,

        /// <summary>
        /// Доступ на чтение
        /// </summary>
        [EnumMember]
        Read = 1,

        /// <summary>
        /// Доступ запрещён
        /// </summary>
        [EnumMember]
        NoAccess = 0
    }

    /// <summary>
    /// Представляет результат операции выполненной к базе данных
    /// </summary>
    [DataContract]
    public enum DbOperationResult
    {
        /// <summary>
        /// Неопределённое состояние (по умолчанию)
        /// </summary>
        [EnumMember]
        None,

        /// <summary>
        /// Удачное выполнение
        /// </summary>
        [EnumMember]
        Success,

        /// <summary>
        /// Нельзя удалить
        /// </summary>
        [EnumMember]
        CannotDelete,

        /// <summary>
        /// Нельзя обновить
        /// </summary>
        [EnumMember]
        CannotUpdate,

        /// <summary>
        /// Нельзя выполнить вставку
        /// </summary>
        [EnumMember]
        CannotInsert,

        /// <summary>
        /// Нет записи
        /// </summary>
        [EnumMember]
        NoData,
    }

    /// <summary>
    /// Представляет результат операции выполненной к базе данных
    /// </summary>
    [DataContract]
    public enum QueueErrorAcknowledgeType
    {
        /// <summary>
        /// Ответ на сообщение о пересыпе
        /// </summary>
        [EnumMember]
        CheckManualBatchAck,

        /// <summary>
        /// Ответ на отсутствие материала
        /// </summary>
        [EnumMember]
        CheckRecipeMaterialsInBunkersAck,

    }
    /// <summary>
    /// Состояние веса из бункера
    /// </summary>
    [DataContract]
    public enum BunkerWeightState
    {
        /// <summary>
        /// Вес в норме
        /// </summary>
        [EnumMember]
        Default,

        /// <summary>
        /// Пересып/перевес
        /// </summary>
        [EnumMember]
        Owerweight,

        /// <summary>
        /// Недосып/недовес
        /// </summary>
        [EnumMember]
        Underweight
    }

    /// <summary>
    /// Указывает на тип контактной информации компании-разработчике.
    /// </summary>
    [DataContract]
    public enum CompanyContacts
    {
        /// <summary>
        /// Адрес электронной почты.
        /// </summary>
        [EnumMember]
        Mail = 1,

        /// <summary>
        /// Название фирмы
        /// </summary>
        [EnumMember]
        CompanyName = 2,

        /// <summary>
        /// Адрес компании.
        /// </summary>
        [EnumMember]
        CompanyAdr = 3,

        /// <summary>
        /// Название компании объекта в отчетах
        /// </summary>
        [EnumMember]
        ReportName = 4
    }


    /// <summary>
    /// Контактные телефоны
    /// </summary>
    [DataContract]
    public enum Phones
    {
        /// <summary>
        /// Отдел АСУ ТП 1
        /// </summary>
        [EnumMember]
        ASU1 = 1,

        /// <summary>
        /// Отдел АСУ ТП 2
        /// </summary>
        [EnumMember]
        ASU2 = 2,

        /// <summary>
        /// Отдел продаж
        /// </summary>
        [EnumMember]
        Menedgers = 3,

        /// <summary>
        /// Телефон менеджера проекта
        /// </summary>
        [EnumMember]
        CurrentManager = 4,

        /// <summary>
        ///Техническая поддержка
        /// </summary>
        [EnumMember]
        Support = 5
    }

    /// <summary>
    /// С чем работает панель
    /// </summary>
    [DataContract]
    public enum InfoPanel
    {
        /// <summary>
        /// Не выбрано
        /// </summary>
        [EnumMember]
        [Description("Не выбрано")]
        None,

        /// <summary>
        /// Рецепты
        /// </summary>
        [EnumMember]
        [Description("Рецепты")]
        Recipe,

        /// <summary>
        /// Продукты
        /// </summary>
        [EnumMember]
        [Description("Продукты")]
        Production
    }

    /// <summary>
    /// Посты для выгрузки
    /// </summary>
    [DataContract]
    public enum PostUnload
    {
        /// <summary>
        /// Пост не задан
        /// </summary>
        [EnumMember]
        [Description("Не задан")]
        None = 0,

        /// <summary>
        /// Пост 1
        /// </summary>
        [EnumMember]
        [Description("Пост №1")]
        Post1 = 1,

        /// <summary>
        /// Пост 2
        /// </summary>
        [EnumMember]
        [Description("Пост №2")]
        Post2 = 2,

        /// <summary>
        /// Пост 1
        /// </summary>
        [EnumMember]
        [Description("Пост №3")]
        Post3 = 3,

        /// <summary>
        /// Пост 4
        /// </summary>
        [EnumMember]
        [Description("Пост №4")]
        Post4 = 4,

        /// <summary>
        /// Пост 5
        /// </summary>
        [EnumMember]
        [Description("Пост №5")]
        Post5 = 5,
    }

    /// <summary>
    /// Статус кюбеля
    /// </summary>
    [DataContract]
    public enum KubelStatus
    {
        /// <summary>
        /// Ожидание
        /// </summary>
        [EnumMember]
        [Description("Ожидание")]
        Expectation = 0,

        /// <summary>
        /// Движение к зоне загрузки
        /// </summary>
        [EnumMember]
        [Description("Движение к зоне загрузки")]
        MotionToUnload = 1,

        /// <summary>
        ///загрузка
        /// </summary>
        [EnumMember]
        [Description("Загрузка")]
        ExpectationToUnload = 2,

        /// <summary>
        ///движение к точке выгрузки
        /// </summary>
        [EnumMember]
        [Description("Движение к точке выгрузки")]
        Unload = 3,

        /// <summary>
        /// ожидание разрешения выгрузки
        /// </summary>
        [EnumMember]
        [Description("Ожидание разрешения выгрузки")]
        ExpectationToReturn = 4,

        /// <summary>
        /// выгрузка
        /// </summary>
        [EnumMember]
        [Description("Выгрузка")]
        MotionToLoad = 5,
        /// <summary>
        /// ожидание разрешения на возврат
        /// </summary>
        [EnumMember]
        [Description("Ожидание разрешения на возврат")]
        LoadFromToMixer1 = 6,
        /// <summary>
        ///возврат
        /// </summary>
        [EnumMember]
        [Description("Возврат")]
        LoadFromMixer2 = 7,
    }
}
