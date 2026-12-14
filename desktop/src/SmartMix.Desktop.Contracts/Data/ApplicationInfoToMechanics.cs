namespace BSU.API.Data
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Runtime.Serialization;

    /// <summary>
    /// Информация по заявке у механизмов
    /// </summary>
    [DataContract]
    public class ApplicationInfoToMechanics : ICloneable<ApplicationInfoToMechanics>
    {
        /// <summary>Номер механизма</summary>
        [DataMember(IsRequired = true)]
        public int Number { get; set; }

        /// <summary>Номер заявки</summary>
        [DataMember(IsRequired = true)]
        public int AppNumber { get; set; }

        /// <summary>Номер замеса</summary>
        [DataMember(IsRequired = true)]
        public int BatchNumber { get; set; }

        /// <summary>Объем замеса</summary>
        [DataMember(IsRequired = true)]
        public float BatchVolume { get; set; }

        /// <summary>Признак последнего замеса по заявке</summary>
        [DataMember(IsRequired = true)]
        public bool IsLast { get; set; }

        /// <summary>Номер смесителя</summary>
        [DataMember(IsRequired = true)]
        public int MixerNumber { get; set; }

        /// <summary>Быстрая заявка</summary>
        [DataMember(IsRequired = true)]
        public bool IsSpeed { get; set; }

        #region ICloneable

        /// <summary>
        /// Клонирование
        /// </summary>
        /// <returns></returns>
        public ApplicationInfoToMechanics Clone() => (ApplicationInfoToMechanics)MemberwiseClone();

        #endregion

    }

    /// <summary><inheritdoc/></summary>
    [CollectionDataContract(ItemName = "info", KeyName = "mechanicNumber", ValueName = "applicationInfo")]
    public class ApplicationInfoDictionary : IDictionary<int, ApplicationInfoToMechanics>, IEnumerable<KeyValuePair<int, ApplicationInfoToMechanics>>
    {
        private Dictionary<int, ApplicationInfoToMechanics> _info;
        /// <summary><inheritdoc/></summary>
        public ApplicationInfoDictionary(Dictionary<int, ApplicationInfoToMechanics> info)
        {
            _info = new Dictionary<int, ApplicationInfoToMechanics>(info);
        }
        /// <summary><inheritdoc/></summary>
        public ApplicationInfoDictionary()
        {
            _info = new Dictionary<int, ApplicationInfoToMechanics>();
        }
        /// <summary><inheritdoc/></summary>
        public ApplicationInfoToMechanics this[int key]
        {
            get => _info[key];
            set => _info[key] = value;
        }
        /// <summary><inheritdoc/></summary>
        public ICollection<int> Keys => _info.Keys;
        /// <summary><inheritdoc/></summary>
        public ICollection<ApplicationInfoToMechanics> Values => _info.Values;
        /// <summary><inheritdoc/></summary>
        public int Count => _info.Count;
        /// <summary><inheritdoc/></summary>
        public bool IsReadOnly => true;
        /// <summary><inheritdoc/></summary>
        public void Add(int key, ApplicationInfoToMechanics value) => _info.Add(key, value);
        /// <summary><inheritdoc/></summary>
        public void Add(KeyValuePair<int, ApplicationInfoToMechanics> item) => _info.Add(item.Key, item.Value);
        /// <summary><inheritdoc/></summary>
        public void Clear() => _info.Clear();
        /// <summary><inheritdoc/></summary>
        public bool Contains(KeyValuePair<int, ApplicationInfoToMechanics> item) => _info.ContainsValue(item.Value);
        /// <summary><inheritdoc/></summary>
        public bool ContainsKey(int key) => _info.ContainsKey(key);
        /// <summary><inheritdoc/></summary>        
        public void CopyTo(KeyValuePair<int, ApplicationInfoToMechanics>[] array, int arrayIndex) { }
        /// <summary><inheritdoc/></summary>
        public IEnumerator<KeyValuePair<int, ApplicationInfoToMechanics>> GetEnumerator() => _info.GetEnumerator();
        /// <summary><inheritdoc/></summary>
        public bool Remove(int key) => _info.Remove(key);
        /// <summary><inheritdoc/></summary>
        public bool Remove(KeyValuePair<int, ApplicationInfoToMechanics> item) => _info.Remove(item.Key);
        /// <summary><inheritdoc/></summary>
        public bool TryGetValue(int key, out ApplicationInfoToMechanics value) => _info.TryGetValue(key, out value);
        /// <summary><inheritdoc/></summary>
        IEnumerator IEnumerable.GetEnumerator() => _info.GetEnumerator();

        

    }
}
