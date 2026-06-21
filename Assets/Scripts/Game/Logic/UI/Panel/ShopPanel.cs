using System.Collections.Generic;
using Game.Logic.Inventory;
using Game.Logic.Inventory.Data;
using Game.Logic.Inventory.Events;
using Game.Logic.Inventory.MScriptableObject;
using Game.Logic.UI.MButton;
using Game.MFramework.Event;
using Game.MFramework.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Game.Logic.UI.Panel
{
    public class ShopPanel : UIBase
    {

        [SerializeField] private Button buyBtn;
        [SerializeField] private Button sellBtn;
    
        [SerializeField] private TMP_Text playerMoneyText;
     
        
        private InventoryData _shopInventory;
        private ShopAction _currentShopAction = ShopAction.Buy;
        protected override void Awake()
        {
            base.Awake();
            buyBtn.onClick.AddListener(OnBuyBtnClick);
            sellBtn.onClick.AddListener(OnSellBtnClick);
        }
        
        public void Setup(InventoryData shopInventory)
        {
            _shopInventory =  shopInventory;
            CurrentSelectedBtn = buyBtn;
            SetDefaultSelectionBtn();
            playerMoneyText.text = PlayerInventory.PlayerInventoryData.Money.ToString();
        }

        
        private void OnBuyBtnClick()
        {
            CurrentSelectedBtn = buyBtn;
            _currentShopAction = ShopAction.Buy;
            OpenShopContentPanel();
        }
        
        private void OnSellBtnClick()
        {
            CurrentSelectedBtn = sellBtn;
            _currentShopAction = ShopAction.Sell;
            OpenShopContentPanel();
        }

        private void OpenShopContentPanel()
        {
            SetAllBtnInteractable(false);
            ShopContentPanel shopContentPanel = UIManager.Instance.ShowUI<ShopContentPanel>();
            shopContentPanel.Setup(_shopInventory,_currentShopAction,RefreshMoney, () =>
            {
                SetAllBtnInteractable(true);
                SetDefaultSelectionBtn();
            });
        }

        private void SetAllBtnInteractable(bool value)
        {
            buyBtn.interactable = value;
            sellBtn.interactable = value;
        }

        private void RefreshMoney()
        {
            playerMoneyText.text = PlayerInventory.PlayerInventoryData.Money.ToString();
        }
    }
}