using BSU.API.Data.Recipes;
using BSU.API.Data.Reporting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace BSU.API.Data
{
    public class ProtocolBatchReport
    {
        /// <summary>
        /// Заявка
        /// </summary>
        public Application Application { get; set; }
        /// <summary>
        /// Номер заявки
        /// </summary>
        public int ApplicationNumber { get; set; }
        /// <summary>
        /// Номер завода
        /// </summary>
        public int LineNumber { get; set; }
        /// <summary>
        /// Время замеса
        /// </summary>
        public TimeSpan MixTime { get; set; }
        /// <summary>
        /// Номер накладной
        /// </summary>
        public string WayBill { get; set; }
        /// <summary>
        /// Дата выполнения заявки в формате 22.12.2021
        /// </summary>
        public DateTime ApplicationCompleteDate { get; set; }
        /// <summary>
        /// Номер миксера
        /// </summary>
        public int MixerNumber { get; set; }
        /// <summary>
        /// Количество замесов
        /// </summary>
        public int BatchCount => MixerCurrentValues.Count();
        /// <summary>
        /// Корректировка воды
        /// </summary>
        public float WaterCorrect => Application.CorrectWaterPanel;
        
        /// <summary>
        /// Фактически заданный
        /// </summary>
        public double FactVolume => Application.FactVolume;
        
        /// <summary>
        /// Возвращает текущий объём, куб.м
        /// </summary>
        public double CurrentVolume => Application.VolumeCurrent;
        
        /// <summary>
        /// Возвращает планируемый объём, куб.м.
        /// </summary>
        public double Volume => Application.Volume;

        /// <summary>
        /// Номер машины
        /// </summary>
        public int CarNumber => Application.Car.Id;
        /// <summary>
        /// Классы прочности
        /// </summary>
        public Endurance Endurance { get; set; }
        /// <summary>
        /// слои
        /// </summary>
        public IEnumerable<LayerApplication> Layers => Application.Layers.AsEnumerable();
        /// <summary>
        /// Все рецепты в слоях
        /// </summary>
        public IEnumerable<Recipe> Recipes => Layers?.Select(x => x.Recipe);
        /// <summary>
        /// Информация по замесам
        /// </summary>
        public BatchReport[] BatchReports { get; set; }
        /// <summary>
        /// Название класса прочности
        /// </summary>
        public string EnduranceClass => Endurance?.Class;
        /// <summary>
        /// Номер рецепта
        /// </summary>
        public int RecipeNumber => Recipe.Id;
        /// <summary>
        /// Название рецепта
        /// </summary>
        public string RecipeName => Recipe?.Name;
        /// <summary>
        /// Рецепт. Модель.
        /// </summary>
        public Recipe Recipe => Recipes.FirstOrDefault();
        public IEnumerable<RecipeStructure> RecipeStructures { get; set; }
        /// <summary>
        /// Компоненты используемые в замесе
        /// </summary>
        public IEnumerable<Component> Components => Recipe?.Structures?.Select(x => x.Component);
        /// <summary>
        /// Максимальная зернистость
        /// </summary>
        public float? MaxGranularity => 0;// Recipe?.MaxGranularityValue;
        /// <summary>
        /// Данные о потреблении тока во время замеса
        /// </summary>
        public IEnumerable<MixerCurrentValues> MixerCurrentValues { get; set; }
        /// <summary>
        /// Название продукта
        /// </summary>
        public string ProductName => string.Format("{0} {1} {2}", RecipeNumber, EnduranceClass, RecipeName);
        /// <summary>
        /// Показатели температуры воздуха
        /// </summary>
        public IEnumerable<Temperature> Temperatures { get; set; }
        /// <summary>
        /// Показатели графика выбранные как эталон
        /// </summary>
        public MixerCurrentValues PerfectValues { get; set; }
    }

    public class Endurance
    {
        /// <summary>
        /// Номер в таблице
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }
        /// <summary>
        /// Название класса прочности <list type="table">B3.5, B10, B15 ... B120</list>
        /// </summary>
        [DataMember(IsRequired = true)]
        public string Class { get; set; }
    }

    /// <summary>
    /// Данные о потреблении тока во время замеса
    /// </summary>
    [DataContract]
    public class MixerCurrentValues : ICloneable<MixerCurrentValues>
    {
        /// <summary>
        /// id
        /// </summary>
        [DataMember(IsRequired = true)]
        public int Id { get; set; }
        /// <summary>
        /// Номер миксера
        /// </summary>
        [DataMember(IsRequired = true)]
        public int MixerNumber { get; set; }
        /// <summary>
        /// Номер замеса
        /// </summary>
        [DataMember(IsRequired = true)]
        public int BatchNumber { get; set; }
        /// <summary>
        /// Начало записи 
        /// </summary>
        [DataMember(IsRequired = true)]
        public DateTime RecordTimeStart { get; set; }
        /// <summary>
        /// Конец записи
        /// </summary>
        [DataMember(IsRequired = true)]
        public DateTime RecordTimeEnd { get; set; }
        /// <summary>
        /// Продолжительность записи в секундах
        /// </summary>
        [DataMember(IsRequired = true)]
        public TimeSpan RecordDuration { get; set; }
        /// <summary>
        /// Номер заявки
        /// </summary>
        [DataMember(IsRequired = true)]
        public int ApplicationNumber { get; set; }
        /// <summary>
        /// Идентификатор рецепта
        /// </summary>
        [DataMember(IsRequired = true)]
        public int RecipeId { get; set; }
        /// <summary>
        /// Показатели графика тока по оси X
        /// </summary>
        [DataMember(IsRequired = true)]
        public byte[] CurrentValuesX { get; set; }
        /// <summary>
        /// Показатели графика тока по оси Y
        /// </summary>
        [DataMember(IsRequired = true)]
        public byte[] CurrentValuesY { get; set; }
        /// <summary>
        /// Выбран как эталонный график
        /// </summary>
        [DataMember(IsRequired = true)]
        public bool IsSelectedAsPerfect { get; set; }
        /// <summary>
        /// Каге бунше нон джутцы
        /// техника теневого клонирования
        /// </summary>
        /// <returns></returns>
        public MixerCurrentValues Clone()
        {
            return new MixerCurrentValues()
            {
                ApplicationNumber = ApplicationNumber,
                BatchNumber = BatchNumber,
                CurrentValuesX = CurrentValuesX,
                CurrentValuesY = CurrentValuesY,
                Id = Id,
                MixerNumber = MixerNumber,
                RecordDuration = RecordDuration,
                RecordTimeEnd = RecordTimeEnd,
                RecordTimeStart = RecordTimeStart
            };
        }
    }

    [DataContract]
    public class Temperature
    {
        [DataMember(IsRequired = true)]
        public int Id { get; set; }
        [DataMember(IsRequired = true)]
        public DateTime UpdateDateTime { get; set; }
        [DataMember(IsRequired = true)]
        public double Value { get; set; }
    }
    
}
