namespace BSU.API.Data
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Базовая информация по устройству/прибору. 
    /// </summary>
    [DataContract]
    public class Mechanic : BusinessObject, IEquatable<Mechanic>
    {
        /// <summary>Тип механизма</summary>
        [DataMember]
        public MechanicsType MechanicType { get; set; }

        /// <summary>Номер механизма </summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        #region IEquatable Members

        //for lookup linq
        public override int GetHashCode()
        {
            return Number ^ (int)MechanicType;
        }

        public bool Equals(Mechanic other)
        {
            if (other == null) return false;
            return MechanicType == other.MechanicType && Number == other.Number;
        }

        public override bool Equals(object obj)
        {
            return Equals((Mechanic)obj);
        }

        #endregion IEquatable Members

        /// <inheritdoc/>
        public override string ToString()
        {
            return $"{nameof(MechanicType)} = {MechanicType}, {nameof(Number)} = {Number}"; // для логирования
        }
    }
}