using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Logic.UI.Popup
{
    public class TipsPopup : UIBase
    {
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button confirmBtn;
        
        public void Setup(string message,UnityAction onConfirm)
        {
            Debug.Log("Setup TipsPopup");
            messageText.text = message;
            confirmBtn.onClick.RemoveAllListeners();
            confirmBtn.onClick.AddListener(() =>
            {
                CloseSelf();
                onConfirm.Invoke();
            });
            CurrentSelectedBtn = confirmBtn;
            SetDefaultSelectionBtn();
        }
        
        protected override void CloseSelf()
        {
            Debug.Log("关闭TipsPopup");
            base.CloseSelf();
        }
    }
}