using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.MFramework.Tools
{
    [Serializable]
    public class SerializableDictionary<TKey, TValue> : ISerializationCallbackReceiver,
        IEnumerable<KeyValuePair<TKey, TValue>>
    {
        [SerializeField] private List<SerializableKeyValuePair<TKey, TValue>> _items = new();

        private Dictionary<TKey, TValue> _runtimeDict = new();

        public Dictionary<TKey, TValue> Dictionary => _runtimeDict;

        public List<SerializableKeyValuePair<TKey, TValue>> Items => _items;
        
        public TValue this[TKey key]
        {
            get => _runtimeDict[key];
            set
            {
                _runtimeDict[key] = value;

                int index = _items.FindIndex(p => EqualityComparer<TKey>.Default.Equals(p.Key, key));
                if (index >= 0)
                {
                    _items[index] = new SerializableKeyValuePair<TKey, TValue>(key, value);
                }
                else
                {
                    _items.Add(new SerializableKeyValuePair<TKey, TValue>(key, value));
                }
            }
        }

        public void Add(TKey key, TValue value)
        {
            _runtimeDict.Add(key, value);
            _items.Add(new SerializableKeyValuePair<TKey, TValue>(key, value));
        }

        public bool Remove(TKey key)
        {
            if (_runtimeDict.Remove(key))
            {
                _items.RemoveAll(p => EqualityComparer<TKey>.Default.Equals(p.Key, key));
                return true;
            }

            return false;
        }

        public void Clear()
        {
            _runtimeDict.Clear();
            _items.Clear();
        }

        public bool ContainsKey(TKey key) => _runtimeDict.ContainsKey(key);

        public bool ContainsValue(TValue value) => _runtimeDict.ContainsValue(value);

        public bool TryGetValue(TKey key, out TValue value) => _runtimeDict.TryGetValue(key, out value);

        public int Count => _runtimeDict.Count;

        public Dictionary<TKey, TValue>.KeyCollection Keys => _runtimeDict.Keys;

        public Dictionary<TKey, TValue>.ValueCollection Values => _runtimeDict.Values;

        public void OnBeforeSerialize()
        {
            // 空实现，编辑器直接修改_items
        }

        public void OnAfterDeserialize()
        {
            _runtimeDict.Clear();
            foreach (var item in _items)
            {
                if (item.Key == null) continue;
                if (!_runtimeDict.ContainsKey(item.Key))
                {
                    _runtimeDict[item.Key] = item.Value;
                }
            }
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return _runtimeDict.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}