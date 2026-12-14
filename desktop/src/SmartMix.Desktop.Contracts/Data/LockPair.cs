
namespace BSU.API.Data
{
    using BSU.API.Data.MotoHour;
    using BSU.API.Data.Recipes;
    using BSU.API.Data.Reporting;
    using BSU.API.Data.Sensors;
    using System.Runtime.Serialization;

    /// <summary>
    /// Пара Объект данных, состояние заблокирован или нет.
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class LockPair<TData>
    {
        public LockPair(TData data, bool isLocked)
        {
            Data = data;
            IsLocked = isLocked;
        }

        /// <summary>
        /// Объект данных
        /// </summary>
        [DataMember(IsRequired = true)]
        public TData Data { get; set; }

        /// <summary>
        /// Заблокирован ли объект
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsLocked { get; set; }
    }

    [DataContract]
    public class RecipePair : LockPair<Recipe>
    {
        public RecipePair(Recipe recipe, bool isLocked)
            : base(recipe, isLocked)
        {
        }
    }

    [DataContract]
    public class ComponentPair : LockPair<Component>
    {
        public ComponentPair(Component component, bool isLocked)
            : base(component, isLocked)
        {
        }
    }

    [DataContract]
    public class SupplierPair : LockPair<Supplier>
    {
        public SupplierPair(Supplier supplier, bool isLocked)
            : base(supplier, isLocked)
        {
        }
    }

    [DataContract]
    public class CarPair : LockPair<Car>
    {
        public CarPair(Car car, bool isLocked)
            : base(car, isLocked)
        {
        }
    }

    [DataContract]
    public class ClientPair : LockPair<Client>
    {
        public ClientPair(Client client, bool isLocked)
            : base(client, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class RecipeTimesSetPair : LockPair<RecipeTimesSet>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public RecipeTimesSetPair()
            : this(new RecipeTimesSet(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="recipeTimeSet">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public RecipeTimesSetPair(RecipeTimesSet recipeTimeSet, bool isLocked)
            : base(recipeTimeSet, isLocked)
        {
        }
    }

    [DataContract]
    public class BaseInfoPair : LockPair<BaseInfo>
    {
        public BaseInfoPair(BaseInfo product, bool isLocked)
            : base(product, isLocked)
        {
        }
    }

    [DataContract]
    public class PhonebookPair : LockPair<Phonebook>
    {
        public PhonebookPair(Phonebook model, bool isLocked)
            : base(model, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class ReportSaveFilePair : LockPair<ReportSaveFile>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public ReportSaveFilePair()
            :this(new ReportSaveFile(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="saveFile">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public ReportSaveFilePair(ReportSaveFile saveFile, bool isLocked)
            : base(saveFile, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class MotoHourPair : LockPair<MotoHours>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public MotoHourPair()
            : this(new MotoHours(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="item">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public MotoHourPair(MotoHours item, bool isLocked)
            : base(item, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class TypeElementMotoHourPair : LockPair<TypeElementMotoHour>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public TypeElementMotoHourPair()
            : this(new TypeElementMotoHour(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="item">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public TypeElementMotoHourPair(TypeElementMotoHour item, bool isLocked)
            : base(item, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class MarkElementPair : LockPair<MarkElement>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public MarkElementPair() : this(new MarkElement(), false) { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="item">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public MarkElementPair(MarkElement item, bool isLocked) : base(item, isLocked) { }
        
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class MotoHourComponentPair : LockPair<MotoHourComponent>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public MotoHourComponentPair()
            : this(new MotoHourComponent(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="item">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public MotoHourComponentPair(MotoHourComponent item, bool isLocked)
            : base(item, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class ExUserPair : LockPair<ExUser>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public ExUserPair()
            : this(new ExUser(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="item">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public ExUserPair(ExUser item, bool isLocked)
            : base(item, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class SensorPair : LockPair<Sensor>
    {
        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public SensorPair()
            : this(new Sensor(), false)
        { }


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="sensor">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public SensorPair(Sensor sensor, bool isLocked)
            : base(sensor, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    [DataContract]
    public class MixerSetPair : LockPair<RecipeMixerSet>
    {

        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public MixerSetPair()
            : this(new RecipeMixerSet(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="mixerSet">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public MixerSetPair(RecipeMixerSet mixerSet, bool isLocked)
            : base(mixerSet, isLocked)
        {
        }
    }

    /// <summary>
    /// Объект с блокировкой
    /// </summary>
    public class RecipeHumidityPair : LockPair<RecipeHumidity>
    {

        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public RecipeHumidityPair()
            : this(new RecipeHumidity(), false)
        { }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="recipeHumidity">Объект</param>
        /// <param name="isLocked">Флаг блокировки</param>
        public RecipeHumidityPair(RecipeHumidity recipeHumidity, bool isLocked)
           : base(recipeHumidity, isLocked)
        {
        }
    }

}
