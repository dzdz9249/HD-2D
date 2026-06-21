using System;
using System.Collections.Generic;
using Game.Logic.Character;
using Game.Logic.Inventory.Data;
using Game.Logic.Inventory.Events;
using Game.Logic.Inventory.MScriptableObject;
using Game.Logic.UI.Events;
using Game.Logic.UI.Panel;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace Game.Logic.Inventory
{
    public class InventoryManager : SingletonMono<InventoryManager> , IEventReceiver<SwapRequestEvent>
    {
        // [SerializeField]private GameObject player;

        private void OnEnable()
        {
            EventBus.Subscribe<SwapRequestEvent>(this);
        }
        private void OnDisable()
        {
            EventBus.UnSubscribe<SwapRequestEvent>(this);
        }

        protected override void Awake()
        {
            base.Awake();
          
            // PlayerInventory.PlayerInventoryData = player.GetComponent<InventoryData>();
            //currentItemTypeSlotDic = new Dictionary<ItemType, List<InventoryItemSlot>>();
        }

        public void AddPlayerItem(ItemDefinitionSO itemData, int count)
        {
            AddItem(PlayerInventory.PlayerInventoryData.CurrentItems,itemData,count);
        }

        public bool AddItem(List<InventoryItemSlot> itemSlots, ItemDefinitionSO itemData, int count)
        {
            // 安全判断
            if (itemData == null || count <= 0) 
                return false;

            int remaining = count;

            // ==========================
            // 第一步：先填满已有堆叠槽
            // ==========================
            if (itemData.IsStackable)
            {
                foreach (var slot in itemSlots)
                {
                    if (slot.IsEmpty) 
                        continue;

                    if (slot.ItemDefinition.ItemID == itemData.ItemID)
                    {
                        int canAdd = Mathf.Min(remaining, itemData.MaxStack - slot.Count);

                        slot.Count += canAdd;
                        remaining -= canAdd;

                        if (remaining <= 0)
                            return true;
                    }
                }
            }

            // ==========================
            // 第二步：剩下的 → 开新槽
            // ==========================
            while (remaining > 0)
            {
                int addAmount = itemData.IsStackable 
                    ? Mathf.Min(remaining, itemData.MaxStack) 
                    : 1;

                // 动态加格子，没有最大数量限制
                itemSlots.Add(new InventoryItemSlot(itemData, addAmount));

                remaining -= addAmount;
            }

            return true;
        }

        
        public void RemovePlayerItem(ItemDefinitionSO itemData, int count)
        {
            RemoveItem(PlayerInventory.PlayerInventoryData.CurrentItems,itemData,count);
        }
        public bool RemoveItem(List<InventoryItemSlot> itemSlots,ItemDefinitionSO itemData, int count)
        {
           return RemoveItemByItemId(itemSlots,itemData.ItemID, count);
        }
        public bool RemoveItemByItemId(List<InventoryItemSlot> itemSlots,int itemId, int removeCount)
        {
            // 非法参数拦截
            if (removeCount <= 0) return false;

            int needRemove = removeCount;

            // 倒序遍历，删除元素不会打乱前面索引
            for (int i = itemSlots.Count - 1; i >= 0; i--)
            {
                var slot = itemSlots[i];
                if (slot.IsEmpty) continue;
                if (slot.ItemDefinition.ItemID != itemId) continue;

                // 当前槽数量足够直接扣
                if (slot.Count >= needRemove)
                {
                    slot.Count -= needRemove;
                    // 数量归零直接移除整个槽（动态背包精简空位）
                    if (slot.Count <= 0)
                    {
                        itemSlots.RemoveAt(i);
                    }
                    return true;
                }
                // 当前槽不够，全清继续删
                else
                {
                    needRemove -= slot.Count;
                    itemSlots.RemoveAt(i);
                }

                // 删完提前退出
                if (needRemove <= 0) break;
            }

            // 数量不足删除失败
            return needRemove <= 0;
        }

        // public void RemoveEquip(CharacterRuntimeData member,)
        // {
        //     
        // }



        public void OnEvent(SwapRequestEvent evt)
        {
            SwapItemData swapData = evt.SwapItemData;
            ItemDefinitionSO swapItemData = swapData.ItemSlotData.ItemDefinition;
            InventoryData targetInventory = swapData.TargetInventory;
            InventoryData sourceInventory = swapData.SourceInventory;
            switch (evt.SwapType)
            {
                case SwapType.Steal:
                    Steal(swapItemData,targetInventory,sourceInventory,swapData.Count,evt.SwapDone);
                    break;
                case SwapType.Shop:
                    int totalPrice;
                    switch (evt.ShopSwapAction)
                    {
                        case ShopAction.Buy:
                            totalPrice = swapItemData.BuyPrice * swapData.Count;
                            if (targetInventory.Money >= totalPrice)
                            {
                                targetInventory.AddMoney(-totalPrice);
                                sourceInventory.AddMoney(totalPrice);
                                ShopSwap(swapItemData,targetInventory,sourceInventory,swapData.Count,evt.ShopSwapAction,evt.SwapDone);
                            }
                            else
                            {
                                EventBus.Push(new TipsPopupRequestEvent($"购买{swapItemData.ItemName}失败,当前金币不足!",evt.SwapDone));
                            }
                            break;
                        case ShopAction.Sell:
                            totalPrice = swapItemData.SellPrice *  swapData.Count;
                            if (targetInventory.Money >= totalPrice)
                            {
                                targetInventory.AddMoney(-totalPrice);
                                sourceInventory.AddMoney(totalPrice);
                                ShopSwap(swapItemData,targetInventory,sourceInventory,swapData.Count,evt.ShopSwapAction,evt.SwapDone);
                            }
                            else
                            {
                                EventBus.Push(new TipsPopupRequestEvent($"出售{swapItemData.ItemName}失败,当前Npc金币不足!",evt.SwapDone));
                            }
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                   
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        private void Steal(ItemDefinitionSO stealItemData, InventoryData stealInventory,InventoryData stolenInventory,int stealCount,UnityAction swapDone )
        {
            float randomValue = Random.Range(0,100);
            
            if (randomValue <= stealItemData.StealProbability)
            {
                // AddItem(stealInventory.CurrentItems,stealItemData,1);
                // RemoveItem(stolenInventory.CurrentItems,stealItemData,1);
                SwapItem(stealInventory,stolenInventory,stealItemData,stealCount);
                EventBus.Push(new TipsPopupRequestEvent($"偷取{stealItemData.ItemName}成功",swapDone));
            }
            else
            {
                EventBus.Push(new TipsPopupRequestEvent($"偷取{stealItemData.ItemName}失败",swapDone));
            }
        }

        private void ShopSwap(ItemDefinitionSO swapItemData, InventoryData targetInventory,InventoryData sourceInventory,int count,ShopAction shopAction,UnityAction done)
        {
            string msg1 = shopAction == ShopAction.Buy ? "购买" : "出售";
            bool isSwap = SwapItem(targetInventory,sourceInventory,swapItemData,count);
            if (isSwap)
            {
                EventBus.Push(new TipsPopupRequestEvent($"{msg1}{swapItemData.ItemName}成功",done));
            }
            else
            {
                EventBus.Push(new TipsPopupRequestEvent($"{msg1}{swapItemData.ItemName}失败",done));
            }
        }
        
        private bool SwapItem(InventoryData targetInventory,InventoryData sourceInventory, ItemDefinitionSO itemData,int count)
        {
            int sourceInventoryItemTotalCount = GetInventoryItemTotalCountByItemId(sourceInventory.CurrentItems,itemData.ItemID);
            if (sourceInventoryItemTotalCount >= count)
            {
                AddItem(targetInventory.CurrentItems,itemData,count);
                RemoveItem(sourceInventory.CurrentItems,itemData,count);
                return true;
            }
            return false;
        }

        private int GetInventoryItemTotalCountByItemId(List<InventoryItemSlot> itemSlots,int itemId)
        {
            int totalCount = 0;
            foreach (var slot in itemSlots)
            {
                if (!slot.IsEmpty && slot.ItemDefinition.ItemID == itemId)
                {
                    totalCount += slot.Count;
                }
            }
            return totalCount;
        }
    }
}