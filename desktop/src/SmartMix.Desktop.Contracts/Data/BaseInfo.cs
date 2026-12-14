namespace BSU.API.Data
{
    using BSU.API.Data.Errors;
    using BSU.API.Data.MotoHour;
    using BSU.API.Data.Recipes;
    using BSU.API.Data.RestObjects;
    using BSU.API.Data.Sensors;
    using BSU.Utils.Annotations;
    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;
    using System.Runtime.Serialization;

    /// <summary>Базовая информация по объекту.</summary>   
    [KnownType(typeof(Application))]
    [KnownType(typeof(Car))]
    [KnownType(typeof(Client))]
    [KnownType(typeof(Recipes.Component))]
    [KnownType(typeof(Error))]
    [KnownType(typeof(LayerProduct))]
    [KnownType(typeof(ProductBase))]
    [KnownType(typeof(Recipe))]
    [KnownType(typeof(RecipeCategory))]
    [KnownType(typeof(RecipeHumidity))]
    [KnownType(typeof(RecipeMixerSet))]
    [KnownType(typeof(RecipeTimesSet))]
    [KnownType(typeof(RecipeTimesSet))]
    [KnownType(typeof(MarkElement))]
    [KnownType(typeof(MotoHourComponent))]
    [KnownType(typeof(MotoHours))]
    [KnownType(typeof(Sensor))]
    [KnownType(typeof(TypeElementMotoHour))]
    [KnownType(typeof(Phonebook))]
    [KnownType(typeof(User))]
    [DebuggerDisplay("Id = {Id}, Name = {Name}")]
    [DataContract]
    public class BaseInfo : ICloneable<BaseInfo>, INotifyPropertyChanged
    {
        /// <summary>
        /// Событие Обновление Id
        /// </summary>
        public Action OnUpdateId { get; set; }

        /// <summary>
        /// Представляет уникальный идентификатор объекта в таблице.
        /// </summary>
        private int _id = Constants.NewItemId;

        /// <summary>Возвращает или задаёт уникальный идентификатор объекта в таблице.</summary>
        [DataMember(IsRequired = true)]
        public int Id
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    RaisePropertyChanged();

                    OnUpdateId?.Invoke();
                }
            }
        }

        /// <summary>
        /// Представляет название объекта.
        /// </summary>
        private string _name = string.Empty;

        /// <summary>Название объекта в таблице </summary>
        [DataMember(IsRequired = true)]
        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    RaisePropertyChanged();
                }
            }
        }

        /// <summary>Ссылка на базовый объект из справочника</summary>
        [DataMember]
        public int OldId { get; set; }

        /// <summary>
        /// Приводит модель типа <see cref="BaseInfoApi"/> к объекту SmartMix <see cref="BaseInfo"/>.
        /// </summary>
        /// <param name="model">Базовая модель SmartMix REST API.</param>
        public static explicit operator BaseInfo(BaseInfoApi model)
        {
            if (model == null)  return null;

            return new BaseInfo()
            {
                Id = model.Id,
                Name = model.Name
            };
        }

        /// <summary>
        /// Приводит базовый объект <paramref name="baseObject"/> к объекту типа <typeparamref name="TObject"/>.
        /// </summary>
        /// <param name="baseObject">Базовый объект SmartMix</param>
        public static TObject ConvertFrom<TObject>(BaseInfo baseObject)
            where TObject : BaseInfo, new()
        {
            if (baseObject == null) return null;

            return new TObject()
            {
                Id = baseObject.Id,
                Name = baseObject.Name,
                OldId = baseObject.OldId
            };
        }

        #region ICloneable Members

        /// <inheritdoc/>
        public BaseInfo Clone()
        {
            return (BaseInfo)MemberwiseClone();
        }

        #endregion ICloneable Members

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        [NotifyPropertyChangedInvocator]
        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged

    }
}
