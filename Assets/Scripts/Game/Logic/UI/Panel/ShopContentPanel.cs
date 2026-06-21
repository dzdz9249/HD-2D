using System.Collections.Generic;
using Game.Logic.Inventory;
using Game.Logic.Inventory.Data;
using Game.Logic.Inventory.Events;
using Game.Logic.UI.MButton;
using Game.MFramework.Event;
using Game.MFramework.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace Game.Logic.UI.Panel
{
    public class ShopContentPanel : UIBase
    {
        [SerializeField] private GameObject shopItemPrefab;
        [SerializeField] private Transform shopContentTrans;
        [SerializeField] private TMP_Text npcMoneyText;
        
        private ObjectPool<GameObject> _shopItemPool;
        private readonly List<GameObject> _shopItemsObjs = new List<GameObject>();
        private ShopAction _currentShopAction;
        private InventoryData _shopInventory;
        private UnityAction _onShopConfirmPopupClick;
        private UnityAction _onShopContentClose;
        protected override void Awake()
        {
            base.Awake();
            InitPool();
           
        }

        public void Setup(InventoryData inventory,ShopAction shopAction,UnityAction onShopConfirmPopupClick,UnityAction onShopContentClose)
        {
            _shopInventory = inventory;
            _currentShopAction = shopAction;
            _onShopConfirmPopupClick =  onShopConfirmPopupClick;
            _onShopContentClose = onShopContentClose;
            RefreshShopItems();
        }

        public override void OnClose()
        {
            base.OnClose();
            _onShopContentClose.Invoke();
            GlobalMethod.ReleaseAll(_shopItemsObjs, _shopItemPool);
        }
        private void InitPool()
        {
            _shopItemPool = new ObjectPool<GameObject>(
                createFunc : ()=> Instantiate(shopItemPrefab, shopContentTrans),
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
        
        private void OnShopConfirmPopupClick(SwapItemData swapItemData)
        {
            EventBus.Push(new SwapRequestEvent(swapItemData, () =>
            {
                RefreshShopItems();
                _onShopConfirmPopupClick.Invoke();
            },SwapType.Shop,_currentShopAction));
        }

        
        private void RefreshShopItems()
        {
            InventoryData inventory =  _currentShopAction == ShopAction.Buy ? _shopInventory : PlayerInventory.PlayerInventoryData;
            Dictionary<int,InventoryItemSlot> inventoryDic = inventory.GetItemCountDic();
            
            GlobalMethod.SyncPool(_shopItemsObjs,_shopItemPool,inventoryDic.Count);
            InventoryData targetInventory = _currentShopAction == ShopAction.Buy
                ? PlayerInventory.PlayerInventoryData
                : _shopInventory;
            
            InventoryData sourceInventory = _currentShopAction == ShopAction.Buy
                ? _shopInventory
                : PlayerInventory.PlayerInventoryData;
            int index = 0;
            
            foreach (KeyValuePair<int, InventoryItemSlot> kvp in inventoryDic)
            {
                InventoryItemSlot itemSlot = kvp.Value;
                GameObject shopItemObj = _shopItemsObjs[index];
                ShopItemButton shopItemButton = shopItemObj.GetComponent<ShopItemButton>();
                SwapItemData swapItemData = new SwapItemData(itemSlot,targetInventory,sourceInventory,1);
                shopItemButton.Init(swapItemData,_currentShopAction, OnShopConfirmPopupClick);
                if (index == 0)
                {
                    CurrentSelectedBtn = shopItemButton.ShopItemBtn;
                }
                index++;
            }

            if (inventoryDic.Count > 0)
            {
                SetDefaultSelectionBtn();    
            }
            npcMoneyText.text = _shopInventory.Money.ToString();
        }
    }
}