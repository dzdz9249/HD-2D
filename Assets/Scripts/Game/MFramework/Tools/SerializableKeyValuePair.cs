using System;
using UnityEngine;

namespace Game.MFramework.Tools
{
    /// <summary>
    /// 可序列化的键值对（Unity 原生序列化支持）
    /// </summary>
    /// <typeparam name="TKey">键类型（必须可序列化）</typeparam>
    /// <typeparam name="TValue">值类型（必须可序列化）</typeparam>
    [Serializable]
    public struct SerializableKeyValuePair<TKey, TValue>
    {
        [SerializeField] public TKey Key;
        [SerializeField] public TValue Value;

        public SerializableKeyValuePair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
}