namespace BSU.API.Data.Reporting
{
    using System.Reflection;
    using System.Runtime.Serialization;

    /// <summary>
    /// Представляет класс описания расширенных данных о показаниях датчика расхода по бункеру.
    /// </summary>
    [DataContract]
    public class BunkerConsumptionReportExt : BunkerConsumptionReport
    {
        /// <summary>
        /// Возвращает или задаёт наименование бункера.
        /// </summary>
        [DataMember]
        public string BunkerName { get; set; }

        /// <summary>
        /// Возвращает или задаёт номер бункера.
        /// </summary>
        [DataMember]
        public int BunkerNumber { get; set; }

        /// <summary>
        ///  Возвращает или задаёт номер сенсора.
        /// </summary>
        [DataMember]
        public int SensorNumber { get; set; }

        /// <summary>
        /// Создаёт объект по указанным параметрам.
        /// </summary>
        /// <param name="src">Данные по расходу бункера.</param>
        /// <param name="bunkerInfo">Информация по бункеру.</param>
        /// <returns>Расширенные данные по датчикам расхода материала.</returns>
        public static BunkerConsumptionReportExt ConvertFrom (BunkerConsumptionReport src, BunkerConsumptionTemplate bunkerInfo)
        {
            BunkerConsumptionReportExt bcre = new BunkerConsumptionReportExt()
            {
                BunkerName = bunkerInfo.Text,
                BunkerNumber = bunkerInfo.NumberBunker,
                SensorNumber = bunkerInfo.SensorNum
            };

            PropertyInfo[] inPropInfos = src.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            PropertyInfo[] propInfos = bcre.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            for (int i = 0; i < inPropInfos.Length; i++)
            {
                if (!inPropInfos[i].CanWrite) continue;

                for (int j = 0; j < propInfos.Length; j++)
                {
                    if (propInfos[j].Name == inPropInfos[i].Name)
                    {
                        propInfos[j].SetValue(bcre, inPropInfos[i].GetValue(src, null), null);
                        break;
                    }
                }
            }

            return bcre;
        }
    }
}
