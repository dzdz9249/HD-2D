using System;
using System.Collections.Generic;
using System.Linq;
using Game.Logic.Inventory.MScriptableObject;
using UnityEngine;

namespace Game.Logic.Inventory
{
    [Serializable]
    public class InventoryData 
    {
        [SerializeField]private List<InventoryItemSlot> _currentItemSlots;
        
        public List<InventoryItemSlot> CurrentItems => _currentItemSlots;

        [SerializeField]private int money;
        public int Money => money;
        
        public InventoryData(int money)
        {
            _currentItemSlots = new List<InventoryItemSlot>();
            this.money = money;
        }

        public void AddCurrentItemSlot(InventoryItemSlot itemSlot)
        {
            _currentItemSlots.Add(itemSlot);
        }

        //获取item总数 不管堆叠
        public Dictionary<int,InventoryItemSlot> GetItemCountDic()
        {
            Dictionary<int,InventoryItemSlot> itemDic = new Dictionary<int, InventoryItemSlot>();
            foreach (var itemSlot in _currentItemSlots)
            {
                //需要拷贝一份数据
                InventoryItemSlot newSlot = new InventoryItemSlot(itemSlot.ItemDefinition, itemSlot.Count);
                int itemId = itemSlot.ItemDefinition.ItemID;
           
                if (itemDic.TryGetValue(itemId, out InventoryItemSlot item))
                {
                    item.Count += itemSlot.Count;
                }
                else
                {
                    itemDic[itemId] = newSlot;
                }
            }
            return itemDic;
        }

        public void AddMoney(int increment)
        {
            money += increment;
        }

        public List<InventoryItemSlot> GetInventoryItemSlotsByType(ItemType itemType)
        {
            return itemType == ItemType.All ? _currentItemSlots : _currentItemSlots.Where(slot => slot.ItemDefinition.ItemType == itemType).ToList();
        }

        public List<InventoryItemSlot> GetInventoryEquipItemSlotsByType(EquipmentType equipmentType,WeaponType weaponType)
        {
            List<InventoryItemSlot> result = new List<InventoryItemSlot>();
   
            foreach (var itemSlot in _currentItemSlots)
            {
                EquipItemSO equipItemSo = itemSlot.ItemDefinition as EquipItemSO;
                if (equipItemSo == null) continue;
                
                if (equipmentType == EquipmentType.Weapon)
                {
                    if (equipItemSo.EquipmentType == equipmentType && equipItemSo.WeaponType == weaponType)
                    {
                        result.Add(itemSlot);
                    }
                }
                else
                {
                    if (equipItemSo.EquipmentType == equipmentType)
                    {
                        result.Add(itemSlot);
                    }
                }
            }
            
            return result;
        }
    }
}