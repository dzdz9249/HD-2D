using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Logic.UI
{
    public class UIBase : MonoBehaviour
    {
        [HideInInspector]public Button CurrentSelectedBtn;
        [HideInInspector]public string uiTypeName;
        [HideInInspector]public UIType uiType;
        [HideInInspector]public int uiPriority;
        
        protected virtual void Awake()
        {
            // uiTypeName =  GetType().Name;
        }

        public virtual void Show()
        {
            Debug.Log($"UI: UIBase Show {uiTypeName}");
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            Debug.Log($"UI: UIBase Hide {uiTypeName}");
            gameObject.SetActive(false);
        }

        public virtual void OnClose()
        {
            
        }

        protected void ReBindButton(Button button,UnityAction buttonAction)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(buttonAction);
        }

        protected virtual void CloseSelf()
        {
            UIManager.Instance.CloseUI(this);
        }
        
        public void SetDefaultSelectionBtn(Button button)
        {
            CurrentSelectedBtn = button;
            CurrentSelectedBtn.Select();
            EventSystem.current.SetSelectedGameObject(CurrentSelectedBtn.gameObject);
        }
        
        public void SetDefaultSelectionBtn()
        {
            if (!CurrentSelectedBtn) return;
            CurrentSelectedBtn.Select();
            EventSystem.current.SetSelectedGameObject(CurrentSelectedBtn.gameObject);
        }

        public virtual void EnableButtonInteractor(bool enable)
        {
            
        }
    }
}