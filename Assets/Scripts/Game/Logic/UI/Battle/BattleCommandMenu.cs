using UnityEngine;
using UnityEngine.UI;

namespace Game.Logic.UI.Battle
{
    public class BattleCommandMenu : UIBase
    {
        [SerializeField]private Button atkButton; 
        [SerializeField]private Button defButton; 
        [SerializeField]private Button skillButton; 
        [SerializeField]private Button itemButton; 
        [SerializeField]private Button escapeButton; 
        
        protected override void Awake()
        {
            base.Awake();
            atkButton.onClick.AddListener(OnAtkBtnClick);
            defButton.onClick.AddListener(OnDefBtnClick);
            skillButton.onClick.AddListener(OnSkillBtnClick);
            itemButton.onClick.AddListener(OnItemBtnClick);
            escapeButton.onClick.AddListener(OnEscapeBtnClick);
            SetDefaultSelectionBtn(atkButton);
        }

        private void OnAtkBtnClick()
        {
            
        }
        private void OnDefBtnClick()
        {
            
        }
        private void OnSkillBtnClick()
        {
            
        }
        private void OnItemBtnClick()
        {
            
        }
        private void OnEscapeBtnClick()
        {
            
        }
    }
}