using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Logic.UI.Popup
{
    public class ConfirmPopup : UIBase
    {
        [SerializeField]private TMP_Text _messageText;
        public Button ConfirmButton;
        public Button CancelButton;
        
        public void Setup(string message,UnityAction confirmAction, UnityAction cancelAction)
        {
            _messageText.text = message;
            CurrentSelectedBtn = ConfirmButton;
            SetConfirmAction(confirmAction);
            SetCancelAction(cancelAction);
            gameObject.SetActive(true);
            SetDefaultSelectionBtn();
        }
        
        private void SetConfirmAction(UnityAction confirmAction)
        {
            ConfirmButton.onClick.RemoveAllListeners();
            ConfirmButton.onClick.AddListener(() =>
            {
                CloseSelf();
                confirmAction?.Invoke();
            });
        }
        
        private void SetCancelAction(UnityAction cancelAction)
        {
            CancelButton.onClick.RemoveAllListeners();
            CancelButton.onClick.AddListener(cancelAction ?? CloseSelf);
        }

        // protected override void CloseSelf()
        // {
        //     Debug.Log("关闭ConfirmPopup");
        //     base.CloseSelf();
        // }
    }
}