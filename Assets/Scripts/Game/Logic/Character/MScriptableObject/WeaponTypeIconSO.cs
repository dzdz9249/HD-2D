using System;
using System.Collections.Generic;
using Game.MFramework.Tools;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Logic.Character.MScriptableObject
{  
    [CreateAssetMenu(menuName = "MyGame/Setting/WeaponTypeIconSO")]
    public class WeaponTypeIconSO : ScriptableObject
    {
        public List<WeaponTypeData> WeaponDataList;
    }

    [Serializable]
    public struct WeaponTypeData
    {
        public WeaponType WeaponType;
        public string Name;
        public Sprite Icon;
    }
    
}