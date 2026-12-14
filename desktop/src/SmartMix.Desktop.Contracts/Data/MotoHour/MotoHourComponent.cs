namespace BSU.API.Data.MotoHour
{
    using System.Runtime.Serialization;

    /// <summary>Связка компонента и марки элементов для моточасов.</summary>   
    [DataContract]
    public class MotoHourComponent : BaseInfo, ICloneable<MotoHourComponent>
    {
        /// <summary>Тип элемента </summary>
        [DataMember(IsRequired = true)]
        public TypeElementMotoHour Type { get; set; }

        /// <summary>Марка элемента </summary>
        [DataMember(IsRequired = true)]
        public MarkElement Mark { get; set; }

        /// <summary>Тип моточасов</summary>
        [DataMember(IsRequired = true)]
        public MotoHoursType TypeMotoHour { get; set; }

        /// <summary>Порядковый номер объекта</summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns></returns>
        public new MotoHourComponent Clone()
        {
            var component = (MotoHourComponent)MemberwiseClone();
            component.Type = Type.Clone();
            component.Mark = Mark.Clone();
            return component;
        }
    }
}
