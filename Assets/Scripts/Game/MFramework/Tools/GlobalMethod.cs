using System.Collections.Generic;
using Game.Logic.Character;
using UnityEngine;
using UnityEngine.Pool;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Game.MFramework.Tools
{
    public static class GlobalMethod
    {
        public static void SyncPool(List<GameObject> activeList, ObjectPool<GameObject> pool,int targetCount)
        {
            while (activeList.Count > targetCount)
            {
                int index = activeList.Count - 1;
                GameObject obj = activeList[index];
                pool.Release(obj);
                activeList.RemoveAt(index);
            }

            while (activeList.Count < targetCount)
            {
                GameObject obj = pool.Get();
                activeList.Add(obj);
            }
        }

        public static void ReleaseAll(List<GameObject> activeList,ObjectPool<GameObject> pool)
        {
            foreach (var obj in activeList)
            {
                pool.Release(obj);
            }
            activeList.Clear();
        } 
        
        public static T JsonDeepCopy<T>(T original)
        {
            if (original == null) return default;

            var settings = new JsonSerializerSettings
            {
                // 忽略循环引用，避免栈溢出
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                // 不保留对象引用关系，保证深拷贝
                PreserveReferencesHandling = PreserveReferencesHandling.None,
                // 序列化所有字段（包括私有字段）
                Formatting = Formatting.None,
                // 支持Unity的[SerializeField]标记的私有字段
                ContractResolver = new DefaultContractResolver
                {
                    DefaultMembersSearchFlags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance
                }
            };

            string json = JsonConvert.SerializeObject(original, settings);
            return JsonConvert.DeserializeObject<T>(json, settings);
        }
        
    }
}