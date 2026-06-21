using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace Game.MFramework.Event
{
    public class EventBus
    {
        private static readonly Dictionary<Type, List<object>> EventDic = new();

        public static void Subscribe<T>(IEventReceiver<T> receiver) where T : IEvent
        {
            Type eventType = typeof(T);

            if (!EventDic.TryGetValue(eventType,out var recxeivers))
            {
                recxeivers = new List<object>();
                EventDic.Add(eventType, recxeivers);
            }

            if (!recxeivers.Contains(receiver))
            {
                recxeivers.Add(receiver);
            }
        }

        public static void UnSubscribe<T>(IEventReceiver<T> receiver) where T : IEvent
        {
            Type eventType = typeof(T);
            if (EventDic.TryGetValue(eventType, out var recxeivers))
            {
                recxeivers.Remove(receiver);
                if (recxeivers.Count == 0)
                {
                    EventDic.Remove(eventType);
                }
            }
        }
    
        public static void Push<T>(T evt) where T : IEvent
        {
            Type eventType = typeof(T);
            //Debug.Log($"[EventBus Push]: {eventType}");
            if (EventDic.TryGetValue(eventType, out var recxeivers))
            {
                //函数中存在remove集合 不能用foreach Remove
                for (int i = 0; i < recxeivers.Count; i++)
                {
                    var obj = recxeivers[i];
                
                    if (obj is UnityEngine.Object unityObject && unityObject == null)
                    {
                        recxeivers.RemoveAt(i);
                        continue;
                    }
                    ((IEventReceiver<T>)recxeivers[i]).OnEvent(evt);
                }
                
            }

            if (recxeivers == null)
            {
                Debug.LogWarning($"No recxeivers found for {eventType}");
            }
            else
            {
                if (recxeivers.Count == 0)
                {
                    EventDic.Remove(eventType);
                }
            }
        }
    }
}