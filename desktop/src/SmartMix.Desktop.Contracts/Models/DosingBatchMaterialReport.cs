namespace BSU.API.Models
{
    using BSU.API.Data;
    using System;

    /// <summary>
    /// Представляет класс описания загрузки/выгрузки материала замеса в отчете по работе дозатора.
    /// </summary>
    public class DosingBatchMaterialReport
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса.
        /// </summary>
        public DosingBatchMaterialReport()
        {
            Doser = new Mechanic() { MechanicType = MechanicsType.Doser };
        }

        /// <summary>
        /// Возвращает или задаёт данные по материалу дозатора.
        /// </summary>
        public BaseComponent Component { get; set; }

        /// <summary>Дозатор компонента</summary>
        public Mechanic Doser { get; set; }

        /// <summary>Дата и время начала загрузки/выгрузки материала в дозатор.</summary>
        public DateTime StartTime { get; set; }

        /// <summary>Дата и время окончания загрузки/выгрузки материала в дозатор.</summary>
        public DateTime EndTime { get; set; }
    }
}