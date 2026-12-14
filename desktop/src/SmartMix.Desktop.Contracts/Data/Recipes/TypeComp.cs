namespace BSU.API.Data.Recipes
{
    using System;
    using System.Runtime.Serialization;

    [DataContract]
    public class TypeComp : ICloneable<TypeComp>, IComparable<TypeComp>
    {
        [DataMember(IsRequired = true)]
        public int Id { get; set; }

        [DataMember(IsRequired = true)]
        public string Name { get; set; }

        /// <inheritdoc/>
        public TypeComp Clone()
        {
            return new TypeComp
            {
                Id = Id,
                Name = Name
            };
        }

        public int CompareTo(TypeComp other) => Id > other.Id ? 1 : 0;
    }
}