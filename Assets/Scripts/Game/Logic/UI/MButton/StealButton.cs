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
    public class StealButton : MonoBehaviour
    {
        public Image ItemImage;
        public TMP_Text ItemNameText;
        public TMP_Text ItemCountText;
        public TMP_Text StealProbabilityText;

        public Button StealBtn { get;private set; }
        private SwapItemData  _swapItemData;
        private UnityAction<SwapItemData> _confirmAction;
        public void Awake()
        {
            StealBtn = GetComponent<Button>();
            StealBtn.onClick.AddListener(OnClick);
        }

        public void Init(SwapItemData swapItemData,UnityAction<SwapItemData> confirmAction)
        {
            ItemDefinitionSO itemData = swapItemData.ItemSlotData.ItemDefinition;
            ItemImage.sprite = itemData.ItemIcon;
            ItemNameText.text = itemData.ItemName;
            StealProbabilityText.text = itemData.StealProbability + "%";
            ItemCountText.text = swapItemData.ItemSlotData.Count.ToString();
          
            _swapItemData =  swapItemData;
            _confirmAction = confirmAction;
        }

        public void OnClick()
        {
            EventBus.Push(new ConfirmPopupRequestEvent($"是否要偷取{_swapItemData.ItemSlotData.ItemDefinition.ItemName}?",() =>
            {
                _confirmAction.Invoke(_swapItemData);
                // _stolenData.StealCommand.ExecuteCommand(_stolenData);
            }));
        }

        
        
    }
}