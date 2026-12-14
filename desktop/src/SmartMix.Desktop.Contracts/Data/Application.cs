namespace BSU.API.Data
{
    using BSU.API.Data.Recipes;
    using BSU.API.Data.RestObjects;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Заявка</summary>
    [DataContract]
    public class Application : BaseInfo, ICloneable<Application> // todo не должен наследоваться от BaseInfo, так как у заявки нет реквизита NAME
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public Application()
        {
            Client = new Client();
            Car = new Car();

            User = new BaseInfo();
            Creator = new BaseInfo();

            CalibMixerHum = new ApplicationCalibMixerHum();

            Product = new BaseInfo();
            Layers = new List<LayerApplication>();
        }

        /// <summary>Номер накладной</summary>
        [DataMember(IsRequired = true)]
        public string WayBill { get; set; }

        /// <summary>Клиент</summary>
        [DataMember(IsRequired = true)]
        public Client Client { get; set; }

        /// <summary>Машина</summary>
        [DataMember(IsRequired = true)]
        public Car Car { get; set; }

        /// <summary>Планируемый объем (по рецепту), куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>Объем смесителя.</summary>
        [DataMember(IsRequired = true)]
        public float Volume_mixer { get; set; }

        /// <summary>Максимальный объем замеса.</summary>
        [DataMember(IsRequired = true)]
        public float Volume_batch { get; set; }

        /// <summary>Максимальный объем замеса.</summary>
        [DataMember(IsRequired = true)]
        public bool LastBatchFlagVolume { get; set; }

        /// <summary>Фактический (расчетный) объем, куб.м.</summary>
        [DataMember]
        public float FactVolume { get; set; }

        /// <summary>Текущий выполненный объем, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float VolumeCurrent { get; set; }

        /// <summary>Время создания заявки</summary>
        [DataMember(IsRequired = true)]
        public DateTime CreationTime { get; set; }

        /// <summary>Дата и время начала выполнения заявки</summary>
        [DataMember(IsRequired = true)]
        public DateTime StartTime { get; set; }

        /// <summary>Дата и время окончания выполнения заявки</summary>
        [DataMember(IsRequired = true)]
        public DateTime EndTime { get; set; }

        /// <summary>Признак завершённой заявки.</summary>
        /// <value>
        /// Значение <see langword="true"/>, если заявка была выполнена и завершена, иначе - значение <see langword="false"/>.
        /// </value>
        [DataMember(IsRequired = true)]
        public bool IsCompleted { get; set; }

        /// <summary>Признак удалённой заявки</summary>
        /// <value>
        /// Значение <see langword="true"/>, если заявка была удалена, иначе - значение <see langword="false"/>.
        /// </value>
        [DataMember]
        public bool IsDeleted { get; set; }

        /// <summary>Создатель заявки.</summary>
        [DataMember(IsRequired = true)]
        public BaseInfo Creator { get; set; }

        /// <summary>Последний редактор заявки</summary>
        [DataMember(IsRequired = true)]
        public BaseInfo User { get; set; }

        /// <summary>Реальный номер смесителя, на котором выполнялась заявка</summary>
        /// <value>Номер устройства для PLC.</value>
        [DataMember(IsRequired = true)]
        public int MixerNumber { get; set; }

        /// <summary>Порядок заявки в очереди выполнения</summary>
        [DataMember(IsRequired = true)]
        public int Order { get; set; }

        /// <summary>Фаза текущего замеса</summary>
        /// <value>Числовое значение типа <see cref="ApplicationStatus"/></value>
        [DataMember(IsRequired = true)]
        public int BatchPhase { get; set; }

        /// <summary>Возвращает текущий статус заявки по состоянию последнего замеса</summary>
        public ApplicationStatus Status
        {
            get
            {
                if (BatchPhase <= 7)
                    return (ApplicationStatus)BatchPhase;

                return ApplicationStatus.Complete;
            }
        }

        /// <summary>Замесов осталось</summary>
        [DataMember(IsRequired = true)]
        public int BatchsRemainCount { get; set; } // todo больше не используется

        /// <summary>Признак выполнения заявки в режиме тренажера</summary>
        [DataMember(IsRequired = true)]
        public bool TrainMode { get; set; }

        /// <summary>Признак "Быстрая заявка"</summary>
        [DataMember(IsRequired = true)]
        public bool IsSpeedApp { get; set; }

        /// <summary>Номер последнего сохраненного замеса</summary>
        [DataMember(IsRequired = true)]
        public int LastSaveBatchNum { get; set; }

        /// <summary>Флаг запуска/остановки </summary>
        [DataMember(IsRequired = true)]
        public bool IsRunning { get; set; }

        /// <summary>Флаг блокировки редактирования</summary>
        [DataMember(IsRequired = true)]
        public bool IsEditLock { get; set; }

        /// <summary>Продукция</summary>
        [DataMember(IsRequired = true)]
        public BaseInfo Product { get; set; }

        /// <summary>
        /// Список слоёв рецептов по заявке.
        /// Для заявки по рецепту всего 1 слой, для заявки по продукции слоёв может быть > 1.
        /// </summary>
        [DataMember(IsRequired = true)]
        public List<LayerApplication> Layers { get; set; }

        /// <summary>Индекс последнего запущенного слоя от 0.</summary>
        [DataMember(IsRequired = true)]
        public int LastLayers { get; set; }

        /// <summary>Точка выгрузки</summary>
        [DataMember(IsRequired = true)]
        public PostUnload UnloadingPoint { get; set; }

        /// <summary>Корректировка по воде с панели </summary>
        [DataMember]
        public float CorrectWaterPanel { get; set; }

        /// <summary>Автоматический запуск по сигналу</summary>
        [DataMember]
        public bool StartAuto { get; set; }

        /// <summary>
        /// Влажность смесителя
        /// </summary>
        [DataMember(IsRequired = true)]
        public ApplicationCalibMixerHum CalibMixerHum { get; set; }

        #region ICloneable Members

        /// <inheritdoc/>
        public new Application Clone()
        {
            var app = (Application)MemberwiseClone();
            app.Client = Client.Clone();
            app.Car = Car.Clone();
            app.User = User.Clone();
            app.Creator = Creator.Clone();
            app.Product = Product.Clone();

            Layers.ForEach(l => app.Layers.Add(l.Clone()));
            return app;
        }

        #endregion ICloneable Members

        /// <summary>
        /// Выполняет построение заявки из автосигнала на смесителе.
        /// </summary>
        /// <param name="autoSignal">Автосигнал на смесителе.</param>
        /// <param name="source">Источник данных: данные по рецепту или продукту в зависимости от значения <see cref="AutoStartSignal.WorkType"/></param>
        /// <returns>Заявка</returns>
        public static Application ConvertFrom(AutoStartSignal autoSignal, BaseInfo source)
        {
            var obj = new Application()
            {
                StartAuto = true,
                MixerNumber = (int)autoSignal.SignalType,
                Volume = autoSignal?.Volume ?? 0.1f,
                Product = autoSignal.WorkType == WorkType.Recipe ? new BaseInfo() { Id = 0 } : source, // служебное значение: ручной замес??
            };
            obj.Car.Id = 0; // служебное значение: машина не выбрана
            obj.Client.Id = 0; // служебное значение: клиент не выбран

            if (autoSignal.WorkType == WorkType.Recipe)
            {
                obj.Layers.Add(new LayerApplication()
                {
                    Id = Constants.NewItemId,
                    Number = 1,
                    Volume = autoSignal?.Volume ?? 0.1f,
                    Recipe = new Recipe() { Id = source.Id, Name = source.Name } //{ Id = autoSignal.Id.Value, Name = autoSignal.Name }
                });
            }

            return obj;
        }

        /// <summary>
        /// Приводит модель <see cref="ApplicationApi"/> к заявке типа <see cref="Application"/>.
        /// </summary>
        /// <param name="model">Модель заявки.</param>
        public static explicit operator Application(ApplicationApi model)
        {
            if (model == null) return null;

            Application obj = new Application();
            obj.Id = model.Id;
            obj.BatchPhase = (int)model.Status;
            //obj.BatchsRemainCount = model.BatchsRemainCount;

            obj.Car = (Car)model.Car;
            obj.Client = (Client)model.Client;

            obj.Creator = (BaseInfo)model.Creator;
            obj.User = (BaseInfo)model.User;

            obj.WayBill = model.WayBill;
            obj.IsSpeedApp = model.IsSpeedApp;
            obj.IsCompleted = model.IsCompleted;
            obj.IsDeleted = model.IsDeleted;
            obj.MixerNumber = model.MixerNumber;
            obj.Order = model.Order;
            obj.TrainMode = model.TrainMode;

            obj.Volume = model.Volume;
            obj.VolumeCurrent = model.VolumeCurrent;
            obj.Volume_batch = model.Volume_batch;
            obj.Volume_mixer = model.Volume_mixer;
            obj.LastBatchFlagVolume = model.LastBatchFlagVolume;
            obj.FactVolume = model.FactVolume;

            if (DateTime.TryParse(model.CreationTime, out DateTime dateCreate))
                obj.CreationTime = dateCreate;

            if (DateTime.TryParse(model.StartTime, out DateTime dateStart))
                obj.StartTime = dateStart;

            if (DateTime.TryParse(model.EndTime, out DateTime dateEnd))
                obj.EndTime = dateEnd;

            obj.Product = (BaseInfo)model.Product;

            obj.LastLayers = model.LastLayers;
            if (model.Layers != null & model.Layers.Count > 0)
            {
                obj.Layers = model.Layers.ConvertAll(x => (LayerApplication)x);
            }
            else
            {
                // добавляем сами (?)
                obj.Layers.Add(new LayerApplication()
                {
                    CurVolume = model.VolumeCurrent,
                    FactVolume = model.FactVolume,
                    Status = model.IsCompleted ? LayerStatus.Complete : LayerStatus.Wait,
                    BatcherPerformed = 0,
                    Recipe = new Recipe(), //(Recipe)model.Recipe,
                    Number = 1,
                    Volume = model.Volume,
                });
            }

            return obj;
        }

        /// <summary>
        /// Приводит модель <see cref="ApplicationParams"/> к заявке типа <see cref="Application"/>.
        /// </summary>
        /// <param name="model">Параметры заявки.</param>
        public static explicit operator Application(ApplicationParams model)
        {
            if (model == null) return null;

            Application obj = new Application();
            obj.Id = model.Id;

            obj.Car = new Car()
            {
                Id = model.IdCar
            };
            obj.Client = new Client()
            {
                Id = model.IdClient
            };

            obj.IsSpeedApp = model.FastApp; // сверить с lineConfig.IsFastAppEnabled
            obj.WayBill = model.WayBill;
            obj.MixerNumber = model.MixerNumber;

            obj.Volume = model.Volume;
            obj.Volume_batch = model.Volume_batch;

            obj.Product = new BaseInfo() { Id = 0 }; // todo почему 0 по умолчанию??

            obj.Layers.Add(new LayerApplication()
            {
                Number = 1,
                Volume = model.Volume,
                Volume_batch = model.Volume_batch,
                Recipe = new Recipe() { Id = model.IdRecipe }
            });

            return obj;
        }
    }
}
