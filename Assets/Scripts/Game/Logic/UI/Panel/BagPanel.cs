using System;
using System.Collections.Generic;
using Game.Logic.Character;
using Game.Logic.Inventory;
using Game.Logic.Inventory.MScriptableObject;
using Game.Logic.UI.MButton;
using Game.Logic.UI.Popup;
using Game.MFramework.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Game.Logic.UI.Panel
{
    public class BagPanel : UIBase
    {
        // [SerializeField] private Image TitleIcon;
        // [SerializeField] private TMP_Text TitleName;
        [SerializeField] private GameObject slotItemPrefab;
        [SerializeField] private Transform slotItemParent;
        [SerializeField] private GameObject emptySlotBtnObj;
        private ItemSlotBtn emptySlotBtn;
        
        private ObjectPool<GameObject> _slotItemPool;
        private readonly List<GameObject> _slotItemObjs = new List<GameObject>();
        private UnityAction _onItemUseAction;
        private UnityAction _onCloseAction;
        private ItemType _currentShowItemType;
        private EquipmentSlotType _slotType;
        private EquipmentType _equipType;
        private WeaponType _weaponType;
 
        private CharacterRuntimeData _currentMember;
        
        protected override void Awake()
        {
            base.Awake();
            InitPool();
            emptySlotBtn = emptySlotBtnObj.GetComponent<ItemSlotBtn>();
        }

        public override void OnClose()
        {
            base.OnClose();
            _onCloseAction?.Invoke();
            GlobalMethod.ReleaseAll(_slotItemObjs, _slotItemPool);
        }

        // public void Setup(InventoryData inventoryData,UnityAction onItemUseAction = null,UnityAction onCloseAction = null)
        // {
        //
        //     _currentShowItemType = ItemType.All;
        //     _onItemUseAction = onItemUseAction;
        //     _onCloseAction = onCloseAction;
        //     InitView(inventoryData.CurrentItems);
        // }

        public void SetupEquipType(CharacterRuntimeData selectedMember,EquipmentSlotType slotType,UnityAction onItemUseAction = null,UnityAction onCloseAction = null)
        {
            (EquipmentType equipmentType, WeaponType weaponType) = Mapping.GetEquipmentMapping(slotType);
            
            _currentMember = selectedMember;
            _currentShowItemType = ItemType.Equipment;
            _slotType = slotType;
            _equipType = equipmentType;
            _weaponType = weaponType;
            _onItemUseAction = onItemUseAction;
            _onCloseAction = onCloseAction;
            
            //TODO:是应该显示玩家的背包呢 还是自己的背包呢
            List<InventoryItemSlot> showList = selectedMember.InventoryData.GetInventoryEquipItemSlotsByType(equipmentType,weaponType);
            InitView(showList);

        }
        //
        // public void SetupConsumableType(InventoryData inventoryData,UnityAction onItemUseAction = null,UnityAction onCloseAction = null)
        // {
        //
        //     _currentShowItemType = ItemType.Consumable;
        //     _onItemUseAction = onItemUseAction;
        //     _onCloseAction = onCloseAction;
        //     List<InventoryItemSlot> showList = inventoryData.GetInventoryItemSlotsByType(ItemType.Consumable);
        //     InitView(showList);
        // }

        private void InitView(List<InventoryItemSlot> showList)
        {
            GlobalMethod.SyncPool(_slotItemObjs,_slotItemPool,showList.Count);
            if (_currentShowItemType == ItemType.Equipment)
            {
                emptySlotBtnObj.SetActive(true);
                emptySlotBtn.Setup("无", "-", OnEmptySlotBtnClick);
                SetDefaultSelectionBtn(emptySlotBtn.slotBtn);
            }
            else
            {
                emptySlotBtnObj.SetActive(false);
            }

            int index = 0;
            foreach (var itemSlot in showList)
            {
                ItemSlotBtn itemSlotBtn =  _slotItemObjs[index].GetComponent<ItemSlotBtn>();
                itemSlotBtn.Setup(itemSlot.ItemDefinition.ItemName,itemSlot.Count.ToString(), () =>
                {
                    OnItemSlotBtnClick(itemSlot);
                });
                index++;
            }
        }

        private void RemoveEquipSlot()
        {
            _currentMember.RemoveEquip(_slotType);
        }

        private void AddEquipSlot(EquipItemSO equipItemSo)
        {
            _currentMember.SetEquip(_slotType,equipItemSo);
        }

        private void OnEmptySlotBtnClick()
        {
            RemoveEquipSlot();
            TipsPopup tipsPopup = UIManager.Instance.ShowUI<TipsPopup>();
            tipsPopup.Setup($"卸下装备成功!", () =>
            {
                _onItemUseAction?.Invoke();
                CloseSelf();
            });
        }

        private void OnItemSlotBtnClick(InventoryItemSlot slot)
        {
            EquipItemSO equipItemSo = slot.ItemDefinition as EquipItemSO;
            Assert.IsNotNull(equipItemSo,$"{slot.ItemDefinition.ItemName} 不是装备");
            AddEquipSlot(equipItemSo);
            TipsPopup tipsPopup = UIManager.Instance.ShowUI<TipsPopup>();
            tipsPopup.Setup($"装备{slot.ItemDefinition.ItemName}成功!", () =>
            {
                _onItemUseAction?.Invoke();
                CloseSelf();
            });
        }

        private void InitPool()
        {
            _slotItemPool = new ObjectPool<GameObject>(
                createFunc : ()=> Instantiate(slotItemPrefab, slotItemParent),
                actionOnGet : (obj) =>
                {
                    obj.SetActive(true);
                    obj.transform.SetAsLastSibling();
                },
                actionOnRelease : (obj) =>
                {
                    obj.SetActive(false);
                },
                actionOnDestroy: Destroy,
                defaultCapacity: 10,
                maxSize: 50
            );
        }
        
        
    }
}