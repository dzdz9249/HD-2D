using System;
using Game.Logic.UI.Panel;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Logic.UI.Menu
{
    public class BagMenu : UIBase
    {
        [SerializeField] private Button _equipBtn;
        [SerializeField] private Button _itemBtn;

        protected override void Awake()
        {
            base.Awake();
            _equipBtn.onClick.AddListener(OnEquipBtnClick);
            _itemBtn.onClick.AddListener(OnItemBtnClick);
        }

        public void Setup()
        {
            Refresh();
        }

        public void Refresh()
        {
            SetDefaultSelectionBtn(_equipBtn);
        }

        private void OnEquipBtnClick()
        {
            PropertyPanel propertyPanel = UIManager.Instance.ShowUI<PropertyPanel>();
            propertyPanel.Setup(() =>
            {
                EnableButtonInteractor(true);
                SetDefaultSelectionBtn();
            });
            EnableButtonInteractor(false);
        }
        
        private void OnItemBtnClick()
        {
            
        }
        
        public override void EnableButtonInteractor(bool enable)
        {
            base.EnableButtonInteractor(enable);
            _equipBtn.interactable = enable;
            _itemBtn.interactable = enable;
        }
    }
}