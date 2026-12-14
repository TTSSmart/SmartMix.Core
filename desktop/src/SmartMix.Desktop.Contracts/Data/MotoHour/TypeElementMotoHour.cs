namespace BSU.API.Data.MotoHour
{
    using System.Runtime.Serialization;

    /// <summary>Тип элемента моточасов</summary>
    [DataContract]
    public class TypeElementMotoHour : BaseInfo, ICloneable<TypeElementMotoHour>
    {
        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns></returns>
        public new TypeElementMotoHour Clone()
        {
            return (TypeElementMotoHour)MemberwiseClone();
        }
    }
}
