namespace BSU.API.Data.RestObjects
{
    using BSU.API.Data.Reporting;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Text.Json.Serialization;
    using System.Xml.Serialization;

    /// <summary>Замес по заявке</summary>
    [DataContract]
    public class BatchReportApi
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public BatchReportApi()
        {
            BatchMaterials = Array.Empty<BatchReportMaterialApi>();
        }

        /// <summary>Порядковый номер замеса в заявке.</summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>Номер заявки</summary>
        [DataMember(IsRequired = true)]
        public int ApplicationReportId { get; set; } // todo плохое название

        /// <summary>Планируемый объём замеса по заявке, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public double Volume { get; set; }

        /// <summary>
        /// Выполненный расчётный объём замеса по заявке без учёта плотности материалов, куб.м.
        /// Значение рассчитывается по материалам замеса.
        /// </summary>
        [JsonIgnore]
        [XmlIgnore]
        public double CurVolume { get; set; }

        /// <summary>
        /// Фактический расчётный объём замеса с учётом плотности материалов, куб.м.
        /// </summary>
        [DataMember]
        public double RealVolume { get; set; }

        /// <summary>Температура</summary>
        [DataMember(IsRequired = true)]
        public double Temperature { get; set; }

        /// <summary>Влажность по рецепту</summary>
        [DataMember(IsRequired = true)]
        public float HumidityByRecipe { get; set; }

        /// <summary>Влажность фактическая</summary>
        [DataMember(IsRequired = true)]
        public float ActualHumidity { get; set; }

        /// <summary>Фактическое время перемешивания, в секундах</summary>
        [DataMember(IsRequired = true)]
        public int ActualMixingTime { get; set; }

        /// <summary>Ток смесителя перед выгрузкой замеса, в амперах</summary>
        [DataMember(IsRequired = true)]
        public float MixerCurrent { get; set; }

        /// <summary>Дата и время начала замеса в формате yyyy-MM-dd HH:mm:ss</summary> 
        [DataMember(IsRequired = true)]
        public string StartTime { get; set; } // todo подключить сериализатор (!!)

        /// <summary>Дата и время окончания замеса в формате yyyy-MM-dd HH:mm:ss</summary>
        [DataMember(IsRequired = true)]
        public string EndTime { get; set; } // TODO 

        /// <summary>
        /// Время выполнения замеса, в секундах.
        /// </summary>
        /// <remarks>Вычисляемый реквизит. Отсутствует у ручных замесов и незавершённых заявок.</remarks>
        [DataMember(EmitDefaultValue = true)]
        public double? TotalSecond { get; set; }

        /// <summary>
        /// Общее время выполнения замеса в секундах. 
        /// Время нахождения в смесителе: загрузка-перемешивание-выгрузка
        /// </summary>
        [DataMember(IsRequired = true)]
        public double PureTime { get; set; }

        /// <summary>Набор данных по материалам, участвующим в замесе</summary>
        [DataMember(IsRequired = true)]
        public BatchReportMaterialApi[] BatchMaterials { get; set; }

        /// <summary>
        /// Собирает информацию по замесу с доп. информацией по бункерам расхода.
        /// </summary>
        /// <param name="obj">Информация по заявке.</param>
        /// <param name="bunkerMapping">Словарь сопоставления бункеров, где ключом является номер бункера SCADA, а значением - внешний номер бункера UID</param>
        /// <returns>Расширенная информация по замесу.</returns> 
        public static BatchReportApi ConvertFrom(BatchReport obj, Dictionary<int, int> bunkerMapping)
        {
            if (obj == null) return null;

            var model = new BatchReportApi()
            {
                ApplicationReportId = obj.ApplicationReportId,
                Number = obj.Number,

                Volume = obj.Volume,
                CurVolume = obj.CurVolumeC,
                RealVolume = obj.RealVolume,

                ActualMixingTime = obj.ActualMixingTime,
                Temperature = obj.Temperature,
                HumidityByRecipe = obj.HumidityByRecipe,
                ActualHumidity = obj.ActualHumidity,
                MixerCurrent = obj.MixerCurrent,

                StartTime = obj.StartTime.ToString(Constants.Text.DateTimePattern),
                EndTime = obj.EndTime.ToString(Constants.Text.DateTimePattern),
                TotalSecond = obj.TotalSecond,
                PureTime = obj.PureTime,
            };

            // разбираемся с замесам
            if (obj.BatchMaterials is BatchReportMaterialExt[] rawData && rawData.Any(x => x.BunkerNumber > 0))
            {
                List<BatchReportMaterialApi> newList = new List<BatchReportMaterialApi>();

                // вначале схлопываем данные по компонентам, чтобы избежать доп.погрешности округления в вычислимых погрешностях
                var dict = rawData.GroupBy(x => x.idMaterial_Old).ToDictionary(x => x.Key, x => x.ToArray());
                foreach (KeyValuePair<int, BatchReportMaterialExt[]> kvp in dict)
                {
                    // отдельно собрали информацию по бункерам
                    int[] bunkers = kvp.Value.Select(x => x.BunkerNumber).Distinct().ToArray();
                    BunkerData[] bunkerData = ConvertToBunkerData(bunkers, bunkerMapping, out string error);

                    var summaryItem = new BatchReportMaterial()
                    {
                        idMaterial = kvp.Key,
                        idMaterial_Old = kvp.Key,
                        Material = kvp.Value[0].Material,
                        Type = kvp.Value[0].Type,
                        _1CGuid = kvp.Value[0]._1CGuid,

                        Need = kvp.Value.Sum(x => x.Need),
                        Auto = kvp.Value.Sum(x => x.Auto),
                        Manual = kvp.Value.Sum(x => x.Manual),
                        AutoCorrection = kvp.Value.Sum(x => x.AutoCorrection),
                        ManualCorrection = kvp.Value.Sum(x => x.ManualCorrection),
                        HumidityCorrection = kvp.Value.Sum(x => x.HumidityCorrection)
                    };

                    BatchReportMaterialApi item = BatchReportMaterialApi.ConvertFrom(summaryItem);
                    item.BunkerData = bunkerData;

                    //
                    newList.Add(item);
                }
                //
                model.BatchMaterials = newList.ToArray();
            }
            else
            {
                model.BatchMaterials = Array.ConvertAll(obj.BatchMaterials, x => BatchReportMaterialApi.ConvertFrom(x, bunkerMapping));
            }

            // только после присвоения материалов
            model.RealVolume = obj.RealVolume;

            return model;
        }

        /// <summary>
        /// Собирает информацию по дозирующим бункерам по указанным параметрам.
        /// </summary>
        /// <param name="data">Массив номеров бункеров SCADA.</param>
        /// <param name="bunkerMapping">Словарь сопоставления бункеров, где ключом является номер бункера SCADA, а значением - внешний номер бункера UID</param>
        /// <param name="error">Ошибка операции.</param>
        /// <returns>Набор информации по дозирующим бункерам</returns>
        private static BunkerData[] ConvertToBunkerData(int[] data, Dictionary<int, int> bunkerMapping, out string error)
        {
            int uid;
            List<string> errList = new List<string>();

            var dict = new Dictionary<int, List<int>>();
            for (int i = 0; i < data.Length; i++)
            {
                if (!bunkerMapping.TryGetValue(data[i], out uid))
                {
                    errList.Add($"Не найдено сопоставление UID для бункера N{data[i]}");
                    continue;
                }

                if (dict.ContainsKey(uid))
                    dict[uid].Add(data[i]);
                else
                    dict.Add(uid, new List<int>() { data[i] });
            }

            BunkerData[] outdata = new BunkerData[dict.Count];
            int index = 0;
            foreach (KeyValuePair<int, List<int>> item in dict)
                outdata[index++] = BunkerData.ConvertFrom(item);

            error = string.Join(";", errList);
            return outdata;
        }
    }
}