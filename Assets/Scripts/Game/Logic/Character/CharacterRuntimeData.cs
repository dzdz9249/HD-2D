using System;
using System.Collections.Generic;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.Inventory;
using Game.Logic.Inventory.MScriptableObject;
using Game.MFramework.Tools;
using UnityEngine;

namespace Game.Logic.Character
{
    [Serializable]
    public class CharacterRuntimeData
    {
        public CharacterDefSO CharacterDef;

        public int Level;
        public int CurrentHp;
        public int MaxHp => TotalPropertyBlock.MaxHP;

        public int CurrentSP;
        public int MaxSp => TotalPropertyBlock.MaxSP;

        public int CurrentBP;
        public int CurrentExp;
        public PropertyBlock EquipProperty;
        public PropertyBlock TotalPropertyBlock;

        public SerializableDictionary<EquipmentSlotType, EquipItemSO> EquipDic;

        public InventoryData InventoryData;

        public string Name => CharacterDef.Name;

        public CharacterRuntimeData(CharacterDefSO characterDef)
        {
            CharacterDef = characterDef;

            Level = characterDef.Level;
            CurrentHp = TotalPropertyBlock.MaxHP;
            CurrentSP = TotalPropertyBlock.MaxSP;
            CurrentBP = 0;
            CurrentExp = 0;

            EquipDic = CopyEquipDic(characterDef.InitEquipDic);
            //因为InventoryData中有Sprite 所以深拷贝很麻烦 直接手写简易版的了
            InventoryData = CopyInventoryData(CharacterDef.InitInventoryData);

            EquipProperty = GetEquipPropertyBlock();
            TotalPropertyBlock = GetTotalPropertyBlock();
        }

        public void RefreshTotalPropertyBlock()
        {
            EquipProperty = GetEquipPropertyBlock();
            TotalPropertyBlock = GetTotalPropertyBlock();
        }

        public PropertyBlock GetEquipPropertyBlock()
        {
            PropertyBlock newValue = new PropertyBlock();
            foreach (var pair in EquipDic)
            {
                EquipItemSO equipItemSo = pair.Value;
                newValue += equipItemSo.PropertyBlock;
            }

            return newValue;
        }

        public PropertyBlock GetCharacterPropertyBlock()
        {
            if (CharacterDef is ICharacterPropertyProvider provider)
            {
                return provider.GetPropertyBlock(Level);
            }

            return default;
        }

        public PropertyBlock GetTotalPropertyBlock()
        {
            return GetCharacterPropertyBlock() + EquipProperty;
        }

        public InventoryData CopyInventoryData(InventoryData source)
        {
            InventoryData result = new InventoryData(source.Money);
            foreach (var item in source.CurrentItems)
            {
                InventoryItemSlot newSlot = new InventoryItemSlot(item.ItemDefinition, item.Count);
                result.AddCurrentItemSlot(newSlot);
            }

            return result;
        }

        public SerializableDictionary<EquipmentSlotType, EquipItemSO> CopyEquipDic(
            SerializableDictionary<EquipmentSlotType, EquipItemSO> source)
        {
            SerializableDictionary<EquipmentSlotType, EquipItemSO> result =
                new SerializableDictionary<EquipmentSlotType, EquipItemSO>();
            foreach (var pair in source)
            {
                result[pair.Key] = pair.Value;
            }

            return result;
        }

        #region 数据变化

        public void HealFull()
        {
            CurrentHp = TotalPropertyBlock.MaxHP;
            CurrentSP = TotalPropertyBlock.MaxSP;
        }

        public void ModifyHp(int hp)
        {
            CurrentHp += hp;
            CurrentHp = Mathf.Clamp(CurrentHp, 0, TotalPropertyBlock.MaxHP);
        }

        public void ModifySp(int sp)
        {
            CurrentSP += sp;
            CurrentSP = Mathf.Clamp(CurrentSP, 0, TotalPropertyBlock.MaxSP);
        }

        public void ResetBp()
        {
            CurrentBP = 0;
        }

        #endregion

        #region 装备

        public void SetEquip(EquipmentSlotType equipmentSlotType, EquipItemSO item)
        {
            if (EquipDic.TryGetValue(equipmentSlotType, out EquipItemSO equipItem))
            {
                InventoryManager.Instance.AddItem(InventoryData.CurrentItems, equipItem, 1);
                //InventoryManager.Instance.AddPlayerItem(equipItem, 1);
            }

            EquipDic[equipmentSlotType] = item;
            //TODO:重构代码时候懒得改了（InventoryManager应该都不存在了 仓库由玩家仓库变成每个角色都有自己独立的仓库） 偷个懒 
            InventoryManager.Instance.RemoveItem(InventoryData.CurrentItems, item, 1);
            RefreshTotalPropertyBlock();
        }

        public void RemoveEquip(EquipmentSlotType equipmentSlotType)
        {
            if (EquipDic.TryGetValue(equipmentSlotType, out EquipItemSO equipItem))
            {
                //卸下装备加给当前角色的仓库 不是全部给玩家仓库
                InventoryManager.Instance.AddItem(InventoryData.CurrentItems, equipItem, 1);
                //InventoryManager.Instance.AddPlayerItem(equipItem, 1);
            }

            EquipDic.Remove(equipmentSlotType);
            RefreshTotalPropertyBlock();
        }

        #endregion

        #region 战力

        public int CalculateFightPow()
        {
            float score = TotalPropertyBlock.MaxHP * 0.2f +
                          TotalPropertyBlock.MaxSP * 0.2f +
                          TotalPropertyBlock.PAtk * 1.5f +
                          TotalPropertyBlock.MAtk * 1.5f +
                          TotalPropertyBlock.PDef * 1f +
                          TotalPropertyBlock.MDef * 1f +
                          TotalPropertyBlock.Speed * 1.2f +
                          TotalPropertyBlock.Evasion * 0.2f;
            return Mathf.Max(1, Mathf.RoundToInt(score));
        }

        #endregion
    }
}