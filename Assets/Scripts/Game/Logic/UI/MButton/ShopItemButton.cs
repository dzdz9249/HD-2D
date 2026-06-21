using Game.Logic.Inventory;
using Game.Logic.Inventory.MScriptableObject;
using Game.Logic.UI.Events;
using Game.Logic.UI.Panel;
using Game.MFramework.Event;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI.MButton
{
    public class ShopItemButton : MonoBehaviour
    {
        public Image ItemImage;
        public TMP_Text ItemNameText;
        public TMP_Text ItemCountText;
        public TMP_Text ItemPrice;
        public Button ShopItemBtn { get;private set; }
        private SwapItemData  _swapItemData;
        private UnityAction<SwapItemData> _confirmAction;
        private ShopAction _currentShopAction;
        public void Awake()
        {
            ShopItemBtn = GetComponent<Button>();
            ShopItemBtn.onClick.AddListener(OnClick);
        }

        public void Init(SwapItemData swapItemData,ShopAction shopAction,UnityAction<SwapItemData> confirmAction)
        {
            _swapItemData = swapItemData;
            ItemDefinitionSO itemData = _swapItemData.ItemSlotData.ItemDefinition;
            ItemImage.sprite = itemData.ItemIcon;
            ItemNameText.text = itemData.ItemName;
            _currentShopAction = shopAction;
            if (_currentShopAction == ShopAction.Buy)
            {
                ItemPrice.text = itemData.BuyPrice + "￥";
            }
            else
            {
                ItemPrice.text = itemData.SellPrice + "￥";
            }
            
            ItemCountText.text = _swapItemData.ItemSlotData.Count.ToString();
          
            _swapItemData =  swapItemData;
            _confirmAction = confirmAction;
        }

        public void OnClick()
        {
            string typeMsg = _currentShopAction == ShopAction.Buy ? "购买" : "出售";
            ItemDefinitionSO itemData = _swapItemData.ItemSlotData.ItemDefinition;
            EventBus.Push(new ConfirmPopupRequestEvent($"是否要{typeMsg}{itemData.ItemName}?",() =>
            {
                _confirmAction.Invoke(_swapItemData);
                // _stolenData.StealCommand.ExecuteCommand(_stolenData);
            }));
        }

        
        
    }
}