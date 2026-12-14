namespace BSU.API.Models
{
    using BSU.API.Data.Phase;
    using BSU.API.Data.Reporting;
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Класс описания результирующих данных для отчетов <see cref="ReportType.DoserReport"/>, <see cref="ReportType.DosingReport"/>
    /// </summary>
    public class DoserReportResult
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса по указанным параметрам.
        /// </summary>
        /// <param name="appReports">Набор данных по заявкам</param>
        /// <param name="batchDictionary">Словарь по загрузке/выгрузке материала на дозаторах, где ключом является номер заявки, а значением - информация по дозированию по замесам</param>
        /// <param name="mechPhases">Набор данных по смене состояний дозирующих устройств</param>
        public DoserReportResult(ApplicationReport[] appReports, Dictionary<int, List<DosingBatchReport>> batchDictionary, MechanicPhase[] mechPhases)
        {
            this.AppReports = appReports ?? Array.Empty<ApplicationReport>();
            this.BatchDictionary = batchDictionary;
            this.MechPhases = mechPhases ?? Array.Empty<MechanicPhase>();
        }

        /// <summary>
        /// Набор данных по заявкам.
        /// </summary>
        public ApplicationReport[] AppReports { get; set; }

        /// <summary>
        /// Словарь по загрузке/выгрузке материала на дозаторах, где ключом является номер заявки, а значением - информация по дозированию по замесам.
        /// </summary>
        public Dictionary<int, List<DosingBatchReport>> BatchDictionary { get; set; }

        /// <summary>
        /// Набор данных по фазам дозирующих механизмов.
        /// </summary>
        public MechanicPhase[] MechPhases { get; set; }
    }
}