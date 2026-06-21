using System;
using System.Collections.Generic;
using Game.Logic.Inventory;
using Game.Logic.Inventory.MScriptableObject;
using Game.MFramework.Tools;
using UnityEngine;

namespace Game.Logic.Character.MScriptableObject
{
    public class CharacterDefSO:ScriptableObject
    {
        [Header("ID")]
        public string ID;
        [Header("名字")]
        public string Name;
        [Header("描述")]
        public string Description;
        [Header("立绘")]
        public Sprite Icon;
        
        [Header("等级")]
        public int Level = 1;
        [Header("人物属性")]
        public PropertyBlock PropertyBlock;
        
        public AnimatorOverrideController ExploreAnimator;
        public AnimatorOverrideController BattleAnimator;

        public SerializableDictionary<EquipmentSlotType, EquipItemSO> InitEquipDic;
        public InventoryData InitInventoryData;
    } 
    
    [Serializable]
    public class EquipEntry
    {
        public EquipmentSlotType equipmentSlotType;
        public EquipItemSO EquipItemSO;
    }

}