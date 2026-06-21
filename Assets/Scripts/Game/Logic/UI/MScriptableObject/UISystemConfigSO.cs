using System.Collections.Generic;
using Game.MFramework.MSystem;
using UnityEngine;
using UnityEngine.Assertions;

namespace Game.Logic.UI.MScriptableObject
{
   
    [System.Serializable]
    public class UISystemEntry
    {
        public string uiName;
        [Tooltip("数字越大优先级越高")]
        public int priority;
        // [Tooltip("是否模态弹窗（打开后下层不可点击）")]
        // public bool isModal;
        public UIType uiType;
    }

    [System.Serializable]
    public class UISystemGroup
    {
        public SystemType system;
        public List<UISystemEntry> uiEntries;
    }

    [CreateAssetMenu(menuName = "UI/UISystemConfig")]
    public class UISystemConfigSO : ScriptableObject
    {
        public List<UISystemGroup> groups;

        
        public List<UISystemEntry> GetUIEntries(SystemType system)
        {
            var group = groups.Find(g => g.system == system);
            return group?.uiEntries ?? new List<UISystemEntry>();
        }

        public int GetPriority(SystemType system, string uiName)
        {
            var entries = GetUIEntries(system);
            var entry = entries.Find(e => e.uiName == uiName);
            return entry != null ? entry.priority : 0;
        }

        public bool GetIsModal(SystemType system, string uiName)
        {
            var entries = GetUIEntries(system);
            var entry = entries.Find(e => e.uiName == uiName);
            return entry != null && entry.uiType == UIType.Modal;
        }
        
        public UIType GetUIType(SystemType system, string uiName)
        {
            var entries = GetUIEntries(system);
            var entry = entries.Find(e => e.uiName == uiName);
            Assert.IsNotNull(entry,$"uiName:{uiName}为null");
            return entry.uiType;
        }
    }
}