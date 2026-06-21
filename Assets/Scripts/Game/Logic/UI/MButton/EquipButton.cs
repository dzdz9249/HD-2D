using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI.MButton
{
    public class EquipButton : MonoBehaviour
    {
        public Image EquipIcon;
        public Image EquipIconBg;
        public TMP_Text EquipName;
        public Button EquipBtn;

        public void Setup(Sprite sprite,string equipName,UnityAction clickAction)
        {
            EquipIcon.enabled = sprite != null;
            EquipIconBg.enabled = sprite != null;
         
            EquipIcon.sprite = sprite;
            EquipName.text = equipName;
            EquipBtn.onClick.RemoveAllListeners();
            EquipBtn.onClick.AddListener(clickAction);
            
        }
    }
}