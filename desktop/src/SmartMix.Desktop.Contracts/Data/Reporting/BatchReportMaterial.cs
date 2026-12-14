using BSU.API.Data.Recipes;
using BSU.Utils.Helpers;
using System;
using System.Runtime.Serialization;

namespace BSU.API.Data.Reporting
{
    /// <summary>Представляет класс описания информации по материалу замеса.</summary>
    [KnownType(typeof(BatchReportMaterialExt))]
    [DataContract]
    public class BatchReportMaterial : ICloneable<BatchReportMaterial>
    {
        /// <summary>Название материала</summary>
        [DataMember]
        public string Material { get; set; }

        /// <summary>Ссылка на ID материала в таблице 11_archive_component</summary>
        [DataMember]
        public int idMaterial { get; set; }

        /// <summary>
        /// Ссылка на ID материла в таблице component
        /// </summary>
        /// <remarks>old_id в таблице 11_archive_component</remarks>
        [DataMember]
        public int idMaterial_Old { get; set; }

        /// <summary>Тип материала типа <see cref="ComponentType"/></summary>
        [DataMember]
        public int Type { get; set; }

        /// <summary>Планируемый по рецепту вес, кг</summary>
        /// <value>Значение рассчитывается как произведение количества компонента <see cref=RecipeStructure.Amount"/> на планируемый объём замеса <see cref="BatchReport.Volume"/>.</value>
        [DataMember]
        public double Need { get; set; }

        /// <summary>Фактический расчётный вес, кг</summary>
        public double Real 
        {
            get 
            {
                return Math.Round(Auto + Manual, 3); 
            } 
        }

        /// <summary>Расчётный вес замеса, кг</summary>
        [DataMember]
        public double Auto { get; set; }

        /// <summary>Вес замеса, установленный в ручном режиме, кг</summary>
        [DataMember]
        public double Manual { get; set; }

        /// <summary>Корректировка автоматическая, кг</summary>
        [DataMember]
        public double AutoCorrection { get; set; }

        /// <summary>Корректировка ручная, кг</summary>
        [DataMember]
        public double ManualCorrection { get; set; }

        /// <summary>Корректировка по влажности, кг</summary>
        [DataMember]
        public double HumidityCorrection { get; set; }

        /// <summary>Погрешность, кг</summary>
        public double BalanceError
        {
            get { return Math.Round(Auto - Need - AutoCorrection - ManualCorrection - HumidityCorrection, 2); }
        }

        /// <summary>Погрешность в процентах [0,1]</summary>
        public double BalanceErrorPercent
        {
            get { return Need > 0.01 ? CheckValue(BalanceError) : 0; }
        }

        /// <summary>Погрешность фактическая, кг</summary>
        public double FactBalanceError
        {
            get { return Math.Round(Real - Need - AutoCorrection - ManualCorrection - HumidityCorrection, 2); }
        }

        /// <summary>Погрешность фактическая в процентах [0,1]</summary>
        public double FactBalanceErrorPercent
        {
            get { return Need > 0.01 ? CheckValue(FactBalanceError) : 0; }
        }

        /// <summary>
        /// GUID из 1С
        /// </summary>
        ///<value>Значение по умолчанию: <see cref="Guid.Empty"/></value>
        [DataMember]
        public Guid _1CGuid { get; set; }

        /// <summary>
        /// Проверка на пустоту и бесконечность при вычислении
        /// </summary>
        /// <param name="inputValue">Входное значение.</param>
        /// <returns>Обработанное значение</returns>
        private double CheckValue(double inputValue)
        {
            float value = (float)(Math.Abs(inputValue) / (Need + AutoCorrection + ManualCorrection + HumidityCorrection));
            return Math.Round(CommonHelper.CheckValue(value, 0), 2);
        }

        /// <inheritdoc/>
        public BatchReportMaterial Clone()
        {
            return (BatchReportMaterial)MemberwiseClone();
        }

        #region Для отчета технологу
        /// <summary>Влажность материала</summary>
        [DataMember]
        public double Humidity { get; set; }

        /// <summary>Рабочий состав на 1 м3 (с учетом влажности)</summary>
        [DataMember]
        public double WorkHumidity { get; set; }

        /// <summary>Рабочий состав на 1 м3 (с учетом рециклинга)</summary>
        [DataMember]
        public double WorkRecycle { get; set; }

        /// <summary>Рабочий состав за заявку/замес</summary>
        [DataMember]
        public double Work { get; set; }


        /// <summary>Факт.расход на 1 м3 с коэфф.выхода</summary>
        [DataMember]
        public double RealCubKoef { get; set; }

        /// <summary>Факт.расход на(на сухие) на у.е.</summary>
        [DataMember]
        public double RealCubDry { get; set; }

        /// <summary>Факт.расход(на влажные) на у.е.</summary>
        [DataMember]
        public double RealCubWet { get; set; }

        /// <summary>Отклонение по заданию на взвешивание</summary>
        [DataMember]
        public double DiffWork { get; set; }

        /// <summary>Отклонение по рецепту</summary>
        [DataMember]
        public double DiffRecipe { get; set; }
        #endregion
    }
}