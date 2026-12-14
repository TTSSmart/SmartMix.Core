using BSU.API.Data.Recipes;
using BSU.API.Data.Reporting;
using BSU.API.Data.RestObjects;
using BSU.API.Data.RestObjects.Dto.MixerSets;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace BSU.API.Data
{
    /// <summary>
    /// Базовый класс, содержащий результат операции запроса
    /// </summary>
    /// <typeparam name="TDataValue"></typeparam>
    [DataContract]
    public class BaseOperationResult<TDataValue>
    {
        public BaseOperationResult()
            : this(default(TDataValue), string.Empty)
        {
        }
        public BaseOperationResult(TDataValue data, string exceptionMessage)
        {
            Data = data;
            Error = exceptionMessage;
        }

        /// <summary>Результат</summary>
        [DataMember(IsRequired = true)]
        public TDataValue Data { get; set; }

        /// <summary>Текст ошибки, возвращается, если возникло исключение</summary>
        [DataMember(IsRequired = true)]
        public string Error { get; set; }
    }

    /// <summary>
    /// Базовый класс, содержащий результат операции запроса к базе данных
    /// </summary>
    /// <typeparam name="TQueryResult"></typeparam>
    /// <typeparam name="TDataValue"></typeparam>
    [DataContract]
    [DebuggerDisplay("Result = {Result}, Data = {Data}")]
    public class BaseQueryOperationResult<TQueryResult, TDataValue> : BaseOperationResult<TDataValue>
    {
        public BaseQueryOperationResult()
            : this(default(TQueryResult), default(TDataValue), string.Empty)
        {
        }
        public BaseQueryOperationResult(TQueryResult result, TDataValue data, string exceptionMessage)
            : base(data, exceptionMessage)
        {
            Result = result;
        }

        /// <summary>
        /// Содержит результат операции доступа к базе данных (какая-то вспомогательная информация)
        /// </summary>
        [DataMember(IsRequired = true)]
        public TQueryResult Result { get; set; }
    }

    /// <summary>
    /// Содержит результат операции запроса к базе данных
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class DbQueryOperationResult<TData> : BaseQueryOperationResult<DbOperationResult, TData>
    {
        public DbQueryOperationResult()
            : this(DbOperationResult.Success, default(TData), string.Empty)
        {
        }
        public DbQueryOperationResult(DbOperationResult result, TData data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Ответ о выполнения c результатом <see cref="bool"/>
    /// </summary>
    [DataContract]
    public class BoolDbQueryResult : BaseQueryOperationResult<DbOperationResult, bool>
    {
        public BoolDbQueryResult()
            : this(DbOperationResult.Success, true, string.Empty)
        {
        }
        /// <summary>
        /// Ответ о выполнения <see cref="bool"/>
        /// </summary>
        /// <param name="result">Результат работы</param>
        /// <param name="data">Значения</param>
        /// <param name="exceptionMessage">Ошибки при выполнении</param>
        public BoolDbQueryResult(DbOperationResult result, bool data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Ответ о выполнения c результатом <see cref="int"/>
    /// </summary>
    [DataContract]
    public class Int32DbQueryResult : BaseQueryOperationResult<DbOperationResult, int>
    {
        public Int32DbQueryResult()
            : this(DbOperationResult.Success, 0, string.Empty)
        {
        }
        public Int32DbQueryResult(DbOperationResult result, int data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Ответ о выполнении с результатом массив типа <see cref="int"/>
    /// </summary>
    [DataContract]
    public class Int32ArrayDbQueryResult : BaseQueryOperationResult<DbOperationResult, int[]>
    {
        public Int32ArrayDbQueryResult()
            : this(DbOperationResult.Success, new int[] { 0, 1 }, string.Empty)
        {
        }
        public Int32ArrayDbQueryResult(DbOperationResult result, int[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Ответ о выполнении с результатом <see cref="double"/>
    /// </summary>
    [DataContract]
    public class DoubleDbQueryResult : BaseQueryOperationResult<DbOperationResult, double>
    {
        public DoubleDbQueryResult()
            : this(DbOperationResult.Success, 0, string.Empty)
        {
        }
        public DoubleDbQueryResult(DbOperationResult result, double data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="string"/>
    /// </summary>
    [DataContract]
    public class StringArrayDbQueryResult : BaseOperationResult<string[]>
    {
        public StringArrayDbQueryResult()
            : this(new string[] { "", "" }, string.Empty)
        {
        }
        public StringArrayDbQueryResult(string[] data, string exceptionMessage)
            : base(data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="BaseInfo"/>
    /// </summary>
    [DataContract]
    public class BaseInfosDbQueryResult : BaseQueryOperationResult<DbOperationResult, IEnumerable<BaseInfo>>
    {
        public BaseInfosDbQueryResult()
            : this(DbOperationResult.Success, default(IEnumerable<BaseInfo>), string.Empty)
        {
        }
        /// <summary>
        /// Ответ от сервера по базовой информации
        /// </summary>
        /// <param name="result">Результат работы</param>
        /// <param name="data">Данные</param>
        /// <param name="exceptionMessage">Описание ошибки</param>
        public BaseInfosDbQueryResult(DbOperationResult result, IEnumerable<BaseInfo> data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="BaseInfo"/>
    /// </summary>
    [DataContract]
    public class BaseInfoDbQueryResult : BaseQueryOperationResult<DbOperationResult, BaseInfo>
    {
        public BaseInfoDbQueryResult()
            : this(DbOperationResult.Success, default(BaseInfo), string.Empty)
        {
        }
        /// <summary>
        /// Ответ от сервера по базовой информации
        /// </summary>
        /// <param name="result">Результат работы</param>
        /// <param name="data">Данные</param>
        /// <param name="exceptionMessage">Описание ошибки</param>
        public BaseInfoDbQueryResult(DbOperationResult result, BaseInfo data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="User"/>
    /// </summary>
    [DataContract]
    public class UsersDbQueryResult : BaseQueryOperationResult<DbOperationResult, User[]>
    {
        public UsersDbQueryResult()
            : this(DbOperationResult.Success, default(User[]), string.Empty)
        {
        }
        public UsersDbQueryResult(DbOperationResult result, User[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="Recipe"/>
    /// </summary>
    [DataContract]
    public class RecipesDbQueryResult : BaseQueryOperationResult<DbOperationResult, Recipe[]>
    {
        public RecipesDbQueryResult()
            : this(DbOperationResult.Success, default(Recipe[]), string.Empty)
        {
        }
        public RecipesDbQueryResult(DbOperationResult result, Recipe[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="RecipePair"/> 
    /// </summary>
    [DataContract]
    public class RecipePairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipePair[]>
    {
        public RecipePairsDbQueryResult()
            : this(DbOperationResult.Success, default(RecipePair[]), string.Empty)
        {
        }
        public RecipePairsDbQueryResult(DbOperationResult result, RecipePair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает объект <see cref="RecipePair"/>
    /// </summary>
    [DataContract]
    public class RecipePairDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipePair>
    {
        public RecipePairDbQueryResult()
            : this(DbOperationResult.Success, default(RecipePair), string.Empty)
        {
        }
        public RecipePairDbQueryResult(DbOperationResult result, RecipePair data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает  объект <see cref="Recipe"/>
    /// </summary>
    [DataContract]
    public class RecipeDbQueryResult : BaseQueryOperationResult<DbOperationResult, Recipe>
    {
        public RecipeDbQueryResult()
            : this(DbOperationResult.Success, default(Recipe), string.Empty)
        {
        }
        public RecipeDbQueryResult(DbOperationResult result, Recipe data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает объект <see cref="object"/>
    /// </summary>
    [DataContract]
    public class ObjectDbQueryResult : BaseQueryOperationResult<DbOperationResult, object>
    {
        public ObjectDbQueryResult()
            : this(DbOperationResult.Success, default(object), string.Empty)
        {
        }
        public ObjectDbQueryResult(DbOperationResult result, object data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="RecipeCategory"/>
    /// </summary>
    [DataContract]
    public class RecipeCategoryDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipeCategory[]>
    {
        public RecipeCategoryDbQueryResult()
            : this(DbOperationResult.Success, default(RecipeCategory[]), string.Empty)
        {
        }
        public RecipeCategoryDbQueryResult(DbOperationResult result, RecipeCategory[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="ComponentPair"/> 
    /// </summary>
    [DataContract]
    public class ComponentsDbQueryResult : BaseQueryOperationResult<DbOperationResult, ComponentPair[]>
    {
        public ComponentsDbQueryResult()
            : this(DbOperationResult.Success, default(ComponentPair[]), string.Empty)
        {
        }
        public ComponentsDbQueryResult(DbOperationResult result, ComponentPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает объект <see cref="ComponentPair"/> 
    /// </summary>
    [DataContract]
    public class ComponentPairDbQueryResult : BaseQueryOperationResult<DbOperationResult, ComponentPair>
    {
        public ComponentPairDbQueryResult()
            : this(DbOperationResult.Success, default(ComponentPair), string.Empty)
        {
        }
        public ComponentPairDbQueryResult(DbOperationResult result, ComponentPair data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает объект <see cref="Component"/>
    /// </summary>
    [DataContract]
    public class ComponentDbQueryResult : BaseQueryOperationResult<DbOperationResult, Recipes.Component>
    {
        public ComponentDbQueryResult()
            : this(DbOperationResult.Success, default(Recipes.Component), string.Empty)
        {
        }
        public ComponentDbQueryResult(DbOperationResult result, Recipes.Component data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="SupplierPair"/> 
    /// </summary>
    [DataContract]
    public class SuppliersDbQueryResult : BaseQueryOperationResult<DbOperationResult, SupplierPair[]>
    {
        public SuppliersDbQueryResult()
            : this(DbOperationResult.Success, default(SupplierPair[]), string.Empty)
        {
        }
        public SuppliersDbQueryResult(DbOperationResult result, SupplierPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="TypeComp"/> 
    /// </summary>
    [DataContract]
    public class TypeComponentsDbQueryResult : BaseQueryOperationResult<DbOperationResult, TypeComp[]>
    {
        public TypeComponentsDbQueryResult()
            : this(DbOperationResult.Success, default(TypeComp[]), string.Empty)
        {
        }
        public TypeComponentsDbQueryResult(DbOperationResult result, TypeComp[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает объект <see cref="TypeComp"/>
    /// </summary>
    [DataContract]
    public class TypeComponentDbQueryResult : BaseQueryOperationResult<DbOperationResult, TypeComp>
    {
        public TypeComponentDbQueryResult()
            : this(DbOperationResult.Success, default(TypeComp), string.Empty)
        {
        }
        public TypeComponentDbQueryResult(DbOperationResult result, TypeComp data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="Client"/>
    /// </summary>
    [DataContract]
    public class ClientsDbQueryResult : BaseQueryOperationResult<DbOperationResult, Client[]>
    {
        public ClientsDbQueryResult()
            : this(DbOperationResult.Success, default(Client[]), string.Empty)
        {
        }
        public ClientsDbQueryResult(DbOperationResult result, Client[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="ClientPair"/>
    /// </summary>
    [DataContract]
    public class ClientPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, ClientPair[]>
    {
        public ClientPairsDbQueryResult()
            : base(DbOperationResult.Success, default(ClientPair[]), "")
        {
        }
        public ClientPairsDbQueryResult(DbOperationResult result, ClientPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает объект <see cref="ClientPair"/>
    /// </summary>
    [DataContract]
    public class ClientPairDbQueryResult : BaseQueryOperationResult<DbOperationResult, ClientPair>
    {
        public ClientPairDbQueryResult()
            : this(DbOperationResult.Success, default(ClientPair), string.Empty)
        {
        }
        public ClientPairDbQueryResult(DbOperationResult result, ClientPair data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="Car"/>
    /// </summary>
    [DataContract]
    public class CarsDbQueryResult : BaseQueryOperationResult<DbOperationResult, Car[]>
    {
        public CarsDbQueryResult()
            : this(DbOperationResult.Success, default(Car[]), string.Empty)
        {
        }
        public CarsDbQueryResult(DbOperationResult result, Car[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает массив типа <see cref="CarPair"/>
    /// </summary>
    [DataContract]
    public class CarPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, CarPair[]>
    {
        public CarPairsDbQueryResult()
            : base(DbOperationResult.Success, default(CarPair[]), "")
        {
        }
        public CarPairsDbQueryResult(DbOperationResult result, CarPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к какому-то сервису.
    /// Возвращает объект <see cref="CarPair"/>
    /// </summary>
    [DataContract]
    public class CarPairDbQueryResult : BaseQueryOperationResult<DbOperationResult, CarPair>
    {
        public CarPairDbQueryResult() :
            base(DbOperationResult.Success, default(CarPair), "")
        {

        }
        public CarPairDbQueryResult(DbOperationResult result, CarPair data, string exceptionMessage)
            : base(result, data, exceptionMessage)
        {
        }
    }

    #region Applications

    /// <summary>
    /// Представляет результат выполнения запроса к API и возвращает массив ApplicationApi
    /// </summary>
    [DataContract]
    public class ApplicationsApiDbQueryResult : BaseQueryOperationResult<DbOperationResult, ApplicationApi[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ApplicationsApiDbQueryResult()
            : this(DbOperationResult.Success, default(ApplicationApi[]), string.Empty) { }

        public ApplicationsApiDbQueryResult(DbOperationResult result, ApplicationApi[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к базе и возвращает массив Application
    /// </summary>
    [DataContract]
    public class ApplicationsDbQueryResult : BaseQueryOperationResult<DbOperationResult, Application[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ApplicationsDbQueryResult()
            : this(DbOperationResult.Success, default(Application[]), string.Empty) { }

        public ApplicationsDbQueryResult(DbOperationResult result, Application[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к базе и возвращает один объект Application
    /// </summary>
    [DataContract]
    public class ApplicationDbQueryResult : BaseQueryOperationResult<DbOperationResult, Application>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ApplicationDbQueryResult()
            : this(DbOperationResult.Success, default(Application), string.Empty) { }

        public ApplicationDbQueryResult(DbOperationResult result, Application data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат добавления ApplicationApi
    /// </summary>
    [DataContract]
    public class ApplicationApiAddDbQueryResult : BaseQueryOperationResult<DbOperationResult, ApplicationApi>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ApplicationApiAddDbQueryResult()
            : this(DbOperationResult.Success, default(ApplicationApi), string.Empty) { }

        public ApplicationApiAddDbQueryResult(DbOperationResult result, ApplicationApi data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат добавления Application
    /// </summary>
    [DataContract]
    public class ApplicationAddDbQueryResult : BaseQueryOperationResult<DbOperationResult, Application>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ApplicationAddDbQueryResult()
            : this(DbOperationResult.Success, default(Application), string.Empty) { }

        public ApplicationAddDbQueryResult(DbOperationResult result, Application data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

    #region Bunkers and Recipes

    /// <summary>
    /// Представляет результат запроса к базе и возвращает массив Bunker
    /// </summary>
    [DataContract]
    public class BukersDbQueryResult : BaseQueryOperationResult<DbOperationResult, Bunker[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public BukersDbQueryResult()
            : this(DbOperationResult.Success, default(Bunker[]), string.Empty) { }

        public BukersDbQueryResult(DbOperationResult result, Bunker[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат запроса к базе и возвращает массив категорий рецептов
    /// </summary>
    [DataContract]
    public class RecipeCategoriesDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipeCategory[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public RecipeCategoriesDbQueryResult()
            : this(DbOperationResult.Success, default(RecipeCategory[]), string.Empty) { }

        public RecipeCategoriesDbQueryResult(DbOperationResult result, RecipeCategory[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат запроса к базе и возвращает массив структур рецепта
    /// </summary>
    [DataContract]
    public class RecipeStructuresDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipeStructure[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public RecipeStructuresDbQueryResult()
            : this(DbOperationResult.Success, default(RecipeStructure[]), string.Empty) { }

        public RecipeStructuresDbQueryResult(DbOperationResult result, RecipeStructure[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат запроса к базе и возвращает массив наборов времени
    /// </summary>
    [DataContract]
    public class RecipeTimesSetsDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipeTimesSet[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public RecipeTimesSetsDbQueryResult()
            : this(DbOperationResult.Success, default(RecipeTimesSet[]), string.Empty) { }

        public RecipeTimesSetsDbQueryResult(DbOperationResult result, RecipeTimesSet[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Блокировка наборов времени
    /// </summary>
    [DataContract]
    public class RecipeTimesSetPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipeTimesSetPair[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public RecipeTimesSetPairsDbQueryResult()
            : this(DbOperationResult.Success, default(RecipeTimesSetPair[]), string.Empty) { }

        public RecipeTimesSetPairsDbQueryResult(DbOperationResult result, RecipeTimesSetPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

    #region Calibration and MotoHours

    /// <summary>
    /// Представляет результат выполнения запроса к сервису и возвращает набор калибровок
    /// </summary>
    [DataContract]
    public class CalibPairsSetOperationResult : BaseQueryOperationResult<DbOperationResult, CalibPairsSet>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public CalibPairsSetOperationResult()
            : this(DbOperationResult.Success, default(CalibPairsSet), string.Empty) { }

        public CalibPairsSetOperationResult(DbOperationResult result, CalibPairsSet data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Ответ массивом моточасов
    /// </summary>
    [DataContract]
    public class MotoHoursSetDbQueryResult : BaseQueryOperationResult<DbOperationResult, MotoHourPair[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public MotoHoursSetDbQueryResult()
            : this(DbOperationResult.Success, default(MotoHourPair[]), string.Empty) { }

        public MotoHoursSetDbQueryResult(DbOperationResult result, MotoHourPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

    #region Products

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив типа LayerProduct
    /// </summary>
    [DataContract]
    public class ProductLayerPairsSetOperationResult : BaseQueryOperationResult<DbOperationResult, LayerProduct[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ProductLayerPairsSetOperationResult()
            : this(DbOperationResult.Success, default(LayerProduct[]), string.Empty) { }

        public ProductLayerPairsSetOperationResult(DbOperationResult result, LayerProduct[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив типа Product
    /// </summary>
    [DataContract]
    public class ProductsSetOperationResult : BaseQueryOperationResult<DbOperationResult, Product[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ProductsSetOperationResult()
            : this(DbOperationResult.Success, default(Product[]), string.Empty) { }

        public ProductsSetOperationResult(DbOperationResult result, Product[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

    #region Phonebook and Reports

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив PhonebookPair
    /// </summary>
    [DataContract]
    public class PhonebookPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, PhonebookPair[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public PhonebookPairsDbQueryResult()
            : this(DbOperationResult.Success, default(PhonebookPair[]), string.Empty) { }

        public PhonebookPairsDbQueryResult(DbOperationResult result, PhonebookPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив ReportSaveFilePair
    /// </summary>
    [DataContract]
    public class ReportSaveFilePairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, ReportSaveFilePair[]>
    {
        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public ReportSaveFilePairsDbQueryResult()
            : this(DbOperationResult.Success, default(ReportSaveFilePair[]), string.Empty) { }

        public ReportSaveFilePairsDbQueryResult(DbOperationResult result, ReportSaveFilePair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

    #region Elements and Sensors

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив TypeElementMotoHourPair
    /// </summary>
    [DataContract]
    public class TypeElementMotoHourPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, TypeElementMotoHourPair[]>
    {
        public TypeElementMotoHourPairsDbQueryResult()
            : this(DbOperationResult.Success, default(TypeElementMotoHourPair[]), string.Empty) { }

        public TypeElementMotoHourPairsDbQueryResult(DbOperationResult result, TypeElementMotoHourPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив MarkElementPair
    /// </summary>
    [DataContract]
    public class MarkElementMotoHourPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, MarkElementPair[]>
    {
        public MarkElementMotoHourPairsDbQueryResult()
            : this(DbOperationResult.Success, default(MarkElementPair[]), string.Empty) { }

        public MarkElementMotoHourPairsDbQueryResult(DbOperationResult result, MarkElementPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив MotoHourComponentPair
    /// </summary>
    [DataContract]
    public class ComponentMotoHourPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, MotoHourComponentPair[]>
    {
        public ComponentMotoHourPairsDbQueryResult()
            : this(DbOperationResult.Success, default(MotoHourComponentPair[]), string.Empty) { }

        public ComponentMotoHourPairsDbQueryResult(DbOperationResult result, MotoHourComponentPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив ExUserPair
    /// </summary>
    [DataContract]
    public class ExUserPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, ExUserPair[]>
    {
        public ExUserPairsDbQueryResult()
            : this(DbOperationResult.Success, default(ExUserPair[]), string.Empty) { }

        public ExUserPairsDbQueryResult(DbOperationResult result, ExUserPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив SensorPair
    /// </summary>
    [DataContract]
    public class SensorPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, SensorPair[]>
    {
        public SensorPairsDbQueryResult()
            : this(DbOperationResult.Success, default(SensorPair[]), string.Empty) { }

        public SensorPairsDbQueryResult(DbOperationResult result, SensorPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

    #region Mixer Sets

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив MixerSetPair
    /// </summary>
    [DataContract]
    public class MixerSetPairsDbQueryResult : BaseQueryOperationResult<DbOperationResult, MixerSetPair[]>
    {
        public MixerSetPairsDbQueryResult()
            : this(DbOperationResult.Success, default(MixerSetPair[]), string.Empty) { }

        public MixerSetPairsDbQueryResult(DbOperationResult result, MixerSetPair[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Настройки смесителя по рецепту (массив)
    /// </summary>
    [DataContract]
    public class RecipeMixerSetsDbQueryResult : BaseQueryOperationResult<DbOperationResult, IEnumerable<RecipeMixerSet>>
    {
        public RecipeMixerSetsDbQueryResult()
            : this(DbOperationResult.Success, default(IEnumerable<RecipeMixerSet>), string.Empty) { }

        public RecipeMixerSetsDbQueryResult(DbOperationResult result, IEnumerable<RecipeMixerSet> data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Настройки смесителя по рецепту (один объект)
    /// </summary>
    [DataContract]
    public class RecipeMixerSetDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipeMixerSet>
    {
        public RecipeMixerSetDbQueryResult()
            : this(DbOperationResult.Success, default(RecipeMixerSet), string.Empty) { }

        public RecipeMixerSetDbQueryResult(DbOperationResult result, RecipeMixerSet data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    /// <summary>
    /// Возвращает результат работы
    /// </summary>
    [DataContract]
    public class ReadMixerSetDtoDbQueryResult : BaseQueryOperationResult<DbOperationResult, ReadMixerSetDto>
    {
        public ReadMixerSetDtoDbQueryResult()
            : this(DbOperationResult.Success, default(ReadMixerSetDto), string.Empty) { }

        public ReadMixerSetDtoDbQueryResult(DbOperationResult result, ReadMixerSetDto data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

    #region Time Sets

    /// <summary>
    /// Представляет результат выполнения запроса к сервису. Возвращает массив RecipeTimesSet
    /// </summary>
    [DataContract]
    public class TimeSetDbQueryResult : BaseQueryOperationResult<DbOperationResult, RecipeTimesSet[]>
    {
        public TimeSetDbQueryResult()
            : this(DbOperationResult.Success, default(RecipeTimesSet[]), string.Empty) { }

        public TimeSetDbQueryResult(DbOperationResult result, RecipeTimesSet[] data, string exceptionMessage)
            : base(result, data, exceptionMessage) { }
    }

    #endregion

}