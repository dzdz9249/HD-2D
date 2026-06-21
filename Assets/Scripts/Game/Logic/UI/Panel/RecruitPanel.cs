using System;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.MapCommands;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Logic.UI.Panel
{
    public class RecruitPanel : UIBase
    {
        [SerializeField] private Image characterAvatar;
        [SerializeField] private TMP_Text characterName;
        [SerializeField] private TMP_Text characterLevel;
        [SerializeField] private Button confirmBtn;
        [SerializeField] private Button cancelBtn;
        [SerializeField] private Image commandIcon;
        private RecruitUICommand _recruitUICommand;
        public ICommandBase CurrentCommand { get; private set; }
        public void Setup(ICommandBase command)
        {
            CurrentCommand =  command;
            commandIcon.sprite = command.CommandData.icon;
            InitConfirmBtn();
            InitCancelBtn();
            CurrentSelectedBtn = confirmBtn;
            SetDefaultSelectionBtn();
            
            _recruitUICommand = command as RecruitUICommand;
            ApplyCommandMessage(_recruitUICommand);
        }

        private void ApplyCommandMessage(RecruitUICommand recruitUICommand)
        {
            ProfessionDefSO professionDefSo = recruitUICommand.CharacterData as ProfessionDefSO;
            characterAvatar.sprite = professionDefSo.Icon;
            characterName.text = professionDefSo.Name;
            characterLevel.text = professionDefSo.Level.ToString();
        }

        private void InitConfirmBtn()
        {
            ReBindButton(confirmBtn, () =>
            {
                RecruitUICommand recruitUICommand =  CurrentCommand as RecruitUICommand;
                
                bool isSuccess = recruitUICommand.RecruitCommand.ExecuteCommand(new RecruitCommandData(recruitUICommand.CharacterData,recruitUICommand.gameObject));
                if (isSuccess)
                {
                   CloseSelf();
                }

            });
        }
        
        private void InitCancelBtn()
        {
            ReBindButton(cancelBtn, CloseSelf);
        }
    }
    

}