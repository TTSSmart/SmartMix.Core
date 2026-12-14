using BSU.API.Data.Recipes;
using BSU.API.Data.Reporting;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace BSU.API.Data.RestObjects
{
    /// <summary>
    /// Отчет по компоненту в замесе
    /// </summary>
    [DataContract]
    public class BatchReportMaterialApi
    {
        /// <summary>Название материала</summary>

        [DataMember(IsRequired = true)]
        public string Material { get; set; }

        /// <summary>
        /// Ссылка на ID материала в таблице component
        /// </summary>
        /// <remarks>old_id в таблице 11_archive_component</remarks>
        [DataMember(IsRequired = true)]
        public int idMaterial { get; set; }

        /// <summary>Числовое значение типа материала <see cref="ComponentType"/></summary>
        [DataMember(IsRequired = true)]
        public int Type { get; set; }

        /// <summary>Планируемый вес по рецепту, кг</summary>
        [DataMember(IsRequired = true)]
        public double Need { get; set; }

        /// <summary>Вес фактический, кг</summary>
        /// <remarks>Является суммой значений <see cref="Auto"/> и <see cref="Manual"/></remarks>
        [DataMember(IsRequired = true)]
        public double Real { get; set; }

        /// <summary>Расчётный вес замеса, кг</summary>
        [DataMember(IsRequired = true)]
        public double Auto { get; set; }

        /// <summary>Вес замеса, установленный в ручном режиме, кг</summary>
        [DataMember(IsRequired = true)]
        public double Manual { get; set; }

        /// <summary>Корректировка автоматическая, кг</summary>
        [DataMember(IsRequired = true)]
        public double AutoCorrection { get; set; }

        /// <summary>Корректировка ручная, кг</summary>
        [DataMember(IsRequired = true)]
        public double ManualCorrection { get; set; }

        /// <summary>Корректировка по влажности, кг</summary>
        [DataMember(IsRequired = true)]
        public double HumidityCorrection { get; set; }

        /// <summary>Погрешность, кг</summary>
        /// <value>Рассчитывается по формуле (Auto - Need - AutoCorrection - ManualCorrection - HumidityCorrection)</value>
        [DataMember(IsRequired = true)]
        public double BalanceError { get; set; }

        /// <summary>Погрешность в процентах [0,1]</summary>
        [DataMember(IsRequired = true)]
        public double BalanceErrorPercent { get; set; }

        /// <summary>Погрешность фактическая, кг</summary>
        /// <value>Рассчитывается по формуле (Real - Need - AutoCorrection - ManualCorrection - HumidityCorrection)</value>
        [DataMember(IsRequired = true)]
        public double FactBalanceError { get; set; }

        /// <summary>Погрешность фактическая в процентах [0,1]</summary>
        [DataMember(IsRequired = true)]
        public double FactBalanceErrorPercent { get; set; }

        /// <summary>
        /// GUID из 1С
        /// </summary>
        ///<value>Значение по умолчанию: <see cref="Guid.Empty"/></value>
        [DataMember]
        public Guid _1CGuid { get; set; }

        /// <summary>
        /// Информация по бункерам, с которых происходила дозирование материала.
        /// </summary>
        [DataMember]
        public BunkerData[] BunkerData { get; set; }

        /// <summary>
        /// Приводит объект типа <see cref="BatchReportMaterial"/> к модели <see cref="BatchReportMaterialApi"/>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="bunkerMapping">Словарь сопоставления бункеров, где ключом является номер бункера SCADA, а значением - внешний номер бункера UID</param>
        /// <returns></returns>
        public static BatchReportMaterialApi ConvertFrom<T>(T obj, Dictionary<int, int> bunkerMapping)
            where T : BatchReportMaterial
        {
            var model = ConvertFrom(obj);
            if (obj == null) return null;

            if (obj is BatchReportMaterialExt objExt && objExt.BunkerNumber > 0)
            {
                if (bunkerMapping.TryGetValue(objExt.BunkerNumber, out int uid))
                    model.BunkerData = new[] { new BunkerData() { UID = uid, Bunkers = new[] { objExt.BunkerNumber } } };
            }

            return model;
        }

        /// <summary>
        /// Приводит объект типа <see cref="BatchReportMaterial"/> к модели <see cref="BatchReportMaterialApi"/>
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static BatchReportMaterialApi ConvertFrom(BatchReportMaterial obj)
        {
            if (obj == null) return null;

            var model = new BatchReportMaterialApi()
            {
                Material = obj.Material,
                idMaterial = obj.idMaterial_Old, // отдаём ID компонента из справочника
                Type = obj.Type,

                Need = Math.Round(obj.Need, 2),

                Auto = Math.Round(obj.Auto, 2),
                Manual = Math.Round(obj.Manual, 2),
                Real = obj.Real, // как сумма

                AutoCorrection = Math.Round(obj.AutoCorrection, 2),
                ManualCorrection = Math.Round(obj.ManualCorrection, 2),
                HumidityCorrection = Math.Round(obj.HumidityCorrection, 2),

                BalanceError = obj.BalanceError,
                BalanceErrorPercent = obj.BalanceErrorPercent,
                FactBalanceError = obj.FactBalanceError,
                FactBalanceErrorPercent = obj.FactBalanceErrorPercent,
                _1CGuid = obj._1CGuid,

                BunkerData = Array.Empty<BunkerData>()
            };

            return model;
        }
    }
}