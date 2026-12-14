namespace BSU.API.Data.RestObjects
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Заявка</summary>
    [DataContract]
    public class ApplicationApi : BaseModel
    {
        /// <summary>Номер накладной</summary>
        [DataMember(IsRequired = true)]
        public string WayBill { get; set; }

        /// <summary>Клиент</summary>
        [DataMember(IsRequired = true)]
        public ClientApi Client { get; set; }

        /// <summary>Машина</summary>
        [DataMember(IsRequired = true)]
        public CarApi Car { get; set; }

        /// <summary>Планируемый объем (по рецепту), куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>Фактический (расчетный) объем, куб.м.</summary>
        [DataMember]
        public float FactVolume { get; set; }

        /// <summary>Текущий выполненный объем, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float VolumeCurrent { get; set; }

        /// <summary>Объем смесителя.</summary>
        [DataMember(IsRequired = true)]
        public float Volume_mixer { get; set; }

        /// <summary>Объем на замес.</summary>
        [DataMember(IsRequired = true)]
        public float Volume_batch { get; set; }

        /// <summary>Флаг заявки по остатку.</summary>
        [DataMember(IsRequired = true)]
        public bool LastBatchFlagVolume { get; set; }

        ///// <summary>Рецепт(Используется в старых проектах)</summary>
        //[DataMember(IsRequired = true)]
        //public RecipeApi Recipe { get; set; }

        /// <summary>Дата и время создания заявки в формате "yyyy-MM-dd HH:mm:ss"</summary>
        [DataMember(IsRequired = true)]
        public string CreationTime { get; set; } // todo подключить сериализатор дат!

        /// <summary>Дата и время начала выполнения заявки в формате "yyyy-MM-dd HH:mm:ss"</summary>
        [DataMember(IsRequired = true)]
        public string StartTime { get; set; }

        /// <summary>Дата и время окончания выполнения заявки в формате "yyyy-MM-dd HH:mm:ss"</summary>
        [DataMember(IsRequired = true)]
        public string EndTime { get; set; }

        /// <summary>Признак завершённой заявки.</summary>
        [DataMember]
        public bool IsCompleted { get; set; }

        /// <summary>Признак удалённой заявки</summary>
        [DataMember]
        public bool IsDeleted { get; set; }

        /// <summary>Номер смесителя</summary>
        [DataMember(IsRequired = true)]
        public int MixerNumber { get; set; }

        /// <summary>Порядок заявки в очереди выполнения</summary>
        [DataMember(IsRequired = true)]
        public int Order { get; set; }

        ///// <summary>Этап замеса</summary>
        ///// <value>Значение типа <see cref="ApplicationStatus"/></value>
        //[DataMember(IsRequired = true)]
        //public int BatchPhase { get; set; } // избыточное свойство

        /// <summary>Статус заявки</summary>
        [DataMember]
        public ApplicationStatus Status { get; set; }

        ///// <summary>Замесов осталось</summary>
        //[DataMember(IsRequired = true)]  
        //public int BatchsRemainCount { get; set; }

        /// <summary>Признак выполнения заявки в режиме тренажера</summary>
        [DataMember(IsRequired = true)]
        public bool TrainMode { get; set; }

        /// <summary>Создатель заявки.</summary>
        [DataMember(IsRequired = true)]
        public BaseInfoApi Creator { get; set; }

        /// <summary>Последний редактор заявки.</summary>
        [DataMember(IsRequired = true)]
        public BaseInfoApi User { get; set; }

        /// <summary>Признак "Быстрая заявка"</summary>
        [DataMember]
        public bool IsSpeedApp { get; set; }

        /// <summary>Продукция</summary>
        [DataMember(IsRequired = true)]
        public BaseInfoApi Product { get; set; }

        /// <summary>Список рецептов</summary>
        [DataMember(IsRequired = true)]
        public List<LayerApplicationApi> Layers { get; set; }

        /// <summary>Последний запущенный слой</summary>
        [DataMember(IsRequired = true)]
        public int LastLayers { get; set; }

        /// <inheritdoc/>
        public static explicit operator ApplicationApi(Application obj)
        {
            if (obj == null) return null;

            ApplicationApi model = new ApplicationApi()
            {
                Id = obj.Id,

                //BatchPhase = obj.BatchPhase,
                Status = obj.Status,

                IsSpeedApp = obj.IsSpeedApp,
                TrainMode = obj.TrainMode,
                IsCompleted = obj.IsCompleted,
                IsDeleted = obj.IsDeleted,
                WayBill = obj.WayBill,
                MixerNumber = obj.MixerNumber,
                Order = obj.Order,

                Car = CarApi.ConvertFrom(obj.Car, ignore: false),
                Client = ClientApi.ConvertFrom(obj.Client, ignore: false),

                Creator = BaseInfoApi.ConvertFrom<BaseInfoApi>(obj.Creator, ignore: false),
                User = BaseInfoApi.ConvertFrom<BaseInfoApi>(obj.User, ignore: false),

                StartTime = obj.StartTime.ToString(Constants.Text.DateTimePattern),
                CreationTime = obj.CreationTime.ToString(Constants.Text.DateTimePattern),
                EndTime = obj.EndTime.ToString(Constants.Text.DateTimePattern),

                Volume = obj.Volume,
                VolumeCurrent = obj.VolumeCurrent,
                FactVolume = obj.FactVolume,

                Product = (BaseInfoApi)obj.Product,
                Layers = obj.Layers.ConvertAll(x => LayerApplicationApi.ConvertFrom(x, ignore: false)),

                LastLayers = obj.LastLayers
                //Recipe = (RecipeApi)obj.Layers[0].Recipe
            };

            return model;
        }
    }
}