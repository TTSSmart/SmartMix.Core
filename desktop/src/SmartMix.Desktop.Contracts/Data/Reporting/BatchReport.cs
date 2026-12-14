using System;
using System.Linq;
using System.Runtime.Serialization;

namespace BSU.API.Data.Reporting
{
    /// <summary>Информация по замесу</summary>
    [DataContract]
    public class BatchReport : IEquatable<BatchReport>, ICloneable<BatchReport>
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public BatchReport()
        {
            BatchMaterials = Array.Empty<BatchReportMaterial>();
            CurrentPlot = new StoredDataColumn();
        }

        /// <summary>Номер заявки</summary>
        [DataMember(IsRequired = true)]
        public int ApplicationReportId { get; set; } // todo плохое название

        /// <summary>Порядковый номер замеса в заявке</summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>
        /// Индекс слоя заявки для текущего экземпляра замеса.
        /// Необходим для связи с составом рецепта.
        /// </summary>
        /// <value>Значение 1 для заявки по рецепту; порядковый номер слоя для заявки по продукции.</value>
        [DataMember]
        public int LayerNumber { get; set; }

        /// <summary>Планируемый объем замеса по заявке, куб.м.</summary>
        [DataMember(IsRequired = true)]
        public double Volume { get; set; }

        /// <summary>
        /// Выполненный расчётный объём замеса без учёта плотности материалов, куб.м.
        /// Значение рассчитывается по материалам замеса <see cref="BatchMaterials"/>.
        /// </summary>
        public double CurVolumeC
        {
            get
            {
                double totalActualWeight = 0, totalWeight = 0;
                foreach (BatchReportMaterial item in BatchMaterials)
                {
                    totalActualWeight += item.Real;
                    totalWeight += item.Need;
                }
                return totalWeight == 0
                    ? 0
                    : Math.Round((totalActualWeight / totalWeight) * this.Volume, 3);
            }
        }

        /// <summary>
        /// Фактический объём замеса с учётом плотности материалов, куб.м.
        /// Хранимый реквизит.
        /// </summary>
        [DataMember]
        public double RealVolume { get; set; }

        /// <summary>Температура</summary>
        [DataMember]
        public double Temperature { get; set; }

        /// <summary>Влажность по рецепту</summary>
        [DataMember]
        public float HumidityByRecipe { get; set; }

        /// <summary>Влажность фактическая</summary>
        [DataMember]
        public float ActualHumidity { get; set; }

        /// <summary>Фактическое время перемешивания на смесителе, в секундах</summary>
        [DataMember]
        public int ActualMixingTime { get; set; }

        /// <summary>Ток смесителя перед выгрузкой замеса, в амперах</summary>
        [DataMember]
        public float MixerCurrent { get; set; }

        /// <summary>Дата и время начала замеса</summary>
        [DataMember(IsRequired = true)]
        public DateTime StartTime { get; set; }

        /// <summary>Дата и время окончания замеса</summary>
        [DataMember(IsRequired = true)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Общее время выполнения замеса, в секундах.
        /// </summary>
        /// <remarks>Отсутствует у ручных замесов и незавершённых заявок.</remarks>
        public double? TotalSecond
        {
            get
            {
                if (EndTime != DateTime.MinValue && StartTime != DateTime.MinValue && EndTime > StartTime)
                    return EndTime.Subtract(StartTime).TotalSeconds;

                return null; // замес ещё не был выполнен
            }
        }

        /// <summary>
        /// Время приготовления в секундах.
        /// Время нахождения в смесителе: загрузка-перемешивание-выгрузка
        /// </summary>
        [DataMember]
        public double PureTime { get; set; }

        /// <summary>График тока</summary>
        [DataMember]
        public StoredDataColumn CurrentPlot { get; set; }

        /// <summary>Набор данных по материалам, участвующим в замесе</summary>
        [DataMember(IsRequired = true)]
        public BatchReportMaterial[] BatchMaterials { get; set; }

        /// <summary>
        /// Сравнение объектов
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(BatchReport other)
        {
            return this.Number == other.Number && this.ApplicationReportId == other.ApplicationReportId;
        }

        /// <inheritdoc/>
        public BatchReport Clone()
        {
            BatchReport bathReport = (BatchReport)MemberwiseClone();

            bathReport.BatchMaterials = BatchMaterials.Select(b => b.Clone()).ToArray();
            bathReport.CurrentPlot = CurrentPlot.Clone();

            return bathReport;
        }
    }
}