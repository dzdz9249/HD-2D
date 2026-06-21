using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI.MButton
{
    public class ItemSlotBtn : MonoBehaviour
    {
        [SerializeField] private TMP_Text itemNameText;
        [SerializeField] private TMP_Text itemCountText;
        [SerializeField] public Button slotBtn;

        public void Setup(string itemName,string itemCount,UnityAction onSlotBtnClick)
        {
            itemNameText.text = itemName;
            itemCountText.text = itemCount;
            slotBtn.onClick.RemoveAllListeners();
            slotBtn.onClick.AddListener(onSlotBtnClick);
        }
    }
}