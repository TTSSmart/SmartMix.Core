namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Reporting;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>Отчета по заявке</summary>
    [DataContract]
    public class ApplicationReportApi : BaseModel
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public ApplicationReportApi()
        {
            Client = new ClientApi();
            Car = new CarApi();
            //Recipe = new RecipeApi();
            Batches = Array.Empty<BatchReportApi>();
            Product = new BaseInfoApi();
            Layers = new List<LayerApplicationApi>();
        }

        /// <summary>Номер накладной</summary>
        [DataMember]
        public string WayBill { get; set; }

        /// <summary>Клиент</summary>
        [DataMember(IsRequired = true)]
        public ClientApi Client { get; set; }

        /// <summary>Машина</summary>
        [DataMember(IsRequired = true)]
        public CarApi Car { get; set; }

        /// <summary>Виртуальный номер смесителя</summary>
        [DataMember]
        public int MixerNumber { get; set; }

        /// <summary>Дата и время создания заявки в формате yyyy-MM-dd HH:mm:ss</summary>
        [DataMember(EmitDefaultValue = true)]
        public string CreateTime { get; set; }

        /// <summary>Дата и время начала выполнения заявки в формате yyyy-MM-dd HH:mm:ss</summary>
        [DataMember(IsRequired = true)]
        public string StartTime { get; set; } // todo необязательный параметр

        /// <summary>Дата и время окончания выполнения заявки в формате yyyy-MM-dd HH:mm:ss</summary>
        [DataMember(IsRequired = true)]
        public string EndTime { get; set; } // todo необязательный параметр

        /// <summary>
        /// Возвращает общее время выполнения заявки, в секундах (вычислимое значение).
        /// </summary>
        /// <remarks>Значение отсутствует у ручных и невыполненных заявок.</remarks>
        [DataMember]
        public double? RunTime { get; set; }

        /// <summary>Планируемый объем, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>Выполненный объём, куб.м.</summary>
        /// <value>Планируемый объём, выполненный на текущий момент времени.</value>
        [DataMember(IsRequired = true)]
        public float CompletedVolume { get; set; }

        /// <summary>Фактический/расчетный объём с учётом плотности материалов, куб.м.</summary>
        [DataMember]
        public double FactualVolume { get; set; } // отдаём итоговое расчётное значение по замесам 

        ///// <summary>Оператор</summary>
        //[DataMember(IsRequired = true)]
        //public string OperatorName { get; set; }

        /// <summary>Оператор, создатель заявки.</summary>
        [DataMember]
        public BaseInfoApi CreatedBy { get; set; }

        /// <summary>Оператор, последний редактор заявки.</summary>
        [DataMember]
        public BaseInfoApi ModifiedBy { get; set; }

        /// <summary>Заявка завершена</summary>
        [DataMember]
        public bool Complete { get; set; }

        /// <summary>Признак заявки, выполненной в режиме тренажёра</summary>
        [DataMember]
        public bool IsTrainer { get; set; }

        ///// <summary>Рецепт</summary>
        ///// <remarks>Первый слой <see cref="Layers"/></remarks>
        //[DataMember]
        //public RecipeApi Recipe { get; set; }

        /// <summary>
        /// Данные по продукции.
        /// Данные заполнены только если заявка создавалась по продукции.
        /// </summary>
        [DataMember]
        public BaseInfoApi Product { get; set; }

        /// <summary>
        /// Список слоёв рецептов по заявке.
        /// Для заявки по рецепту всего 1 слой, для заявки по продукции слоёв может быть > 1.
        /// </summary>
        [DataMember(IsRequired = true)]
        public List<LayerApplicationApi> Layers { get; set; }

        /// <summary>Замесы</summary>
        [DataMember(IsRequired = true)]
        public BatchReportApi[] Batches { get; set; }

        /// <summary>
        /// Собирает информацию по заявке с доп. информацией по бункерам расхода.
        /// </summary>
        /// <param name="obj">Информация по заявке.</param>
        /// <param name="bunkerMapping">Словарь сопоставления бункеров, где ключом является номер бункера SCADA, а значением - внешний номер бункера UID</param>
        /// <returns>Расширенная информация по заявке.</returns>
        public static ApplicationReportApi ConvertFrom(ApplicationReport obj, Dictionary<int, int> bunkerMapping)
        {
            if (obj == null) return null;

            var model = new ApplicationReportApi()
            {
                Id = obj.Id,

                WayBill = obj.WayBill,
                MixerNumber = obj.MixerNumber,

                CreatedBy = BaseInfoApi.ConvertFrom<BaseInfoApi>(obj.CreatedBy, ignore: false),
                ModifiedBy = BaseInfoApi.ConvertFrom<BaseInfoApi>(obj.ModifiedBy, ignore: false),
                //OperatorName = obj.ModifiedBy?.OperatorName,

                Complete = obj.Complete,
                IsTrainer = obj.IsTrainer,

                CreateTime = obj.CreateTime.ToString(Constants.Text.DateTimePattern), // todo подключить сериализатор, чтобы значение не уходило как "StartTime": "/Date(1733300596000+0300)/",
                StartTime = obj.StartTime.ToString(Constants.Text.DateTimePattern),
                EndTime = obj.EndTime.ToString(Constants.Text.DateTimePattern),
                RunTime = obj.RunTime,

                Volume = obj.Volume,
                CompletedVolume = obj.CompletedVolume,
                FactualVolume = obj.FactualVolume,

                Client = ClientApi.ConvertFrom(obj.Client, ignore: false),
                Car = CarApi.ConvertFrom(obj.Car, ignore: false),

                Product = (BaseInfoApi)obj.Product,
                Layers = obj.Layers.ConvertAll(x => LayerApplicationApi.ConvertFrom(x, ignore: false)),

                // кастомизация
                Batches = Array.ConvertAll(obj.Batches, x => BatchReportApi.ConvertFrom(x, bunkerMapping)),
            };

            return model;
        }
    }
}
