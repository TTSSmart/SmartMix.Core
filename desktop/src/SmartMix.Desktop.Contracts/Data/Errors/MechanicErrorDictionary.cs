using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace BSU.API.Data.Errors
{
    /// <summary><inheritdoc/></summary>
    [CollectionDataContract(ItemName = "error", KeyName = "errorName", ValueName = "errors")]
    public class ErrorDictionary : IDictionary<int, List<string>>, IEnumerable<KeyValuePair<int, List<string>>>
    {
        private Dictionary<int, List<string>> _errors;
        /// <summary><inheritdoc/></summary>
        public ErrorDictionary(Dictionary<int, List<string>> errors)
        {
            _errors = new Dictionary<int, List<string>>(errors);
        }
        /// <summary><inheritdoc/></summary>
        public ErrorDictionary()
        {
            _errors = new Dictionary<int, List<string>>();
        }
        /// <summary><inheritdoc/></summary>
        public List<string> this[int key]
        {
            get => _errors[key];
            set => _errors[key] = value;
        }
        /// <summary><inheritdoc/></summary>
        public ICollection<int> Keys => _errors.Keys;
        /// <summary><inheritdoc/></summary>
        public ICollection<List<string>> Values => _errors.Values;
        /// <summary><inheritdoc/></summary>
        public int Count => _errors.Count;
        /// <summary><inheritdoc/></summary>
        public bool IsReadOnly => true;
        /// <summary><inheritdoc/></summary>
        public void Add(int key, List<string> value) => _errors.Add(key, value);
        /// <summary><inheritdoc/></summary>
        public void Add(KeyValuePair<int, List<string>> item) => _errors.Add(item.Key, item.Value);
        /// <summary><inheritdoc/></summary>
        public void Clear() => _errors.Clear();
        /// <summary><inheritdoc/></summary>
        public bool Contains(KeyValuePair<int, List<string>> item) => _errors.Contains(item);
        /// <summary><inheritdoc/></summary>
        public bool ContainsKey(int key) => _errors.ContainsKey(key);
        /// <summary><inheritdoc/></summary>        
        public void CopyTo(KeyValuePair<int, List<string>>[] array, int arrayIndex) => array.CopyTo(_errors.ToArray(), arrayIndex);
        /// <summary><inheritdoc/></summary>
        public IEnumerator<KeyValuePair<int, List<string>>> GetEnumerator() => _errors.GetEnumerator();
        /// <summary><inheritdoc/></summary>
        public bool Remove(int key) => _errors.Remove(key);
        /// <summary><inheritdoc/></summary>
        public bool Remove(KeyValuePair<int, List<string>> item) => _errors.Remove(item.Key);
        /// <summary><inheritdoc/></summary>
        public bool TryGetValue(int key, out List<string> value) => _errors.TryGetValue(key, out value);
        /// <summary><inheritdoc/></summary>
        IEnumerator IEnumerable.GetEnumerator() => _errors.GetEnumerator();
    }

    /// <summary><inheritdoc/></summary>
    [CollectionDataContract(Name = "MechanicErrors", ItemName = "mechanicError", KeyName = "mechanicType", ValueName = "textErrors")]
    public class MechanicErrorDictionary : IDictionary<Elements, ErrorDictionary>, IEnumerable<KeyValuePair<Elements, ErrorDictionary>>
    {
        private Dictionary<Elements, ErrorDictionary> _errors;
        /// <summary><inheritdoc/></summary>
        public MechanicErrorDictionary(Dictionary<Elements, ErrorDictionary> errors)
        {
            _errors = new Dictionary<Elements, ErrorDictionary>(errors);
        }
        /// <summary><inheritdoc/></summary>
        public MechanicErrorDictionary()
        {
            _errors = new Dictionary<Elements, ErrorDictionary>();
        }
        /// <summary><inheritdoc/></summary>
        public ErrorDictionary this[Elements key]
        {
            get => _errors[key];
            set => _errors[key] = value;
        }
        /// <summary><inheritdoc/></summary>
        public ICollection<Elements> Keys => _errors.Keys;
        /// <summary><inheritdoc/></summary>
        public ICollection<ErrorDictionary> Values => _errors.Values;
        /// <summary><inheritdoc/></summary>
        public int Count => _errors.Count;
        /// <summary><inheritdoc/></summary>
        public bool IsReadOnly => true;
        /// <summary><inheritdoc/></summary>
        public void Add(Elements key, ErrorDictionary value) => _errors.Add(key, value);
        /// <summary><inheritdoc/></summary>
        public void Add(KeyValuePair<Elements, ErrorDictionary> item) => _errors.Add(item.Key, item.Value);
        /// <summary><inheritdoc/></summary>
        public void Clear() => _errors.Clear();
        /// <summary><inheritdoc/></summary>
        public bool Contains(KeyValuePair<Elements, ErrorDictionary> item) => _errors.Contains(item);
        /// <summary><inheritdoc/></summary>
        public bool ContainsKey(Elements key) => _errors.ContainsKey(key);
        /// <summary><inheritdoc/></summary>        
        public void CopyTo(KeyValuePair<Elements, ErrorDictionary>[] array, int arrayIndex) => array.CopyTo(_errors.ToArray(), arrayIndex);
        /// <summary><inheritdoc/></summary>
        public IEnumerator<KeyValuePair<Elements, ErrorDictionary>> GetEnumerator() => _errors.GetEnumerator();
        /// <summary><inheritdoc/></summary>
        public bool Remove(Elements key) => _errors.Remove(key);
        /// <summary><inheritdoc/></summary>
        public bool Remove(KeyValuePair<Elements, ErrorDictionary> item) => _errors.Remove(item.Key);
        /// <summary><inheritdoc/></summary>
        public bool TryGetValue(Elements key, out ErrorDictionary value) => _errors.TryGetValue(key, out value);
        /// <summary><inheritdoc/></summary>
        IEnumerator IEnumerable.GetEnumerator() => _errors.GetEnumerator();
    }
}
