using System;
using Game.Logic.MapCommands;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Logic.UI.Panel
{
    public class InquirePanel : UIBase
    {
        [SerializeField] private TMP_Text npcNameText;
        [SerializeField] private Image npcAvatar;
        [SerializeField] private TMP_Text messageTitleText;
        [SerializeField] private TMP_Text messageContentText;
        [SerializeField] private Image commandIcon;
        
        private InquireCommand _inquireCommand;
        private int _currentIndex = -1;
        [SerializeField] private Button confirmButton;
        public ICommandBase CurrentCommand { get; private set; }

        public void Setup(ICommandBase command)
        {
            CurrentCommand =  command;
            commandIcon.sprite = command.CommandData.icon;
            InitConfirmBtn();
            CurrentSelectedBtn = confirmButton;
            SetDefaultSelectionBtn();
            
            _inquireCommand = command as InquireCommand;
            ApplyCommandMessage(_inquireCommand.GetRandomCommandIndex());
        }

        private void ApplyCommandMessage(int index)
        {
            if (_inquireCommand.TryGetInquireCommand(index, out var  inquireCommandData ))
            {
                _currentIndex = index;
                npcNameText.text = inquireCommandData.personName;
                npcAvatar.sprite = inquireCommandData.portrait;
                messageTitleText.text = inquireCommandData.title;
                messageContentText.text = inquireCommandData.content;
            }
        }

        private void InitConfirmBtn()
        {
            ReBindButton(confirmButton, CloseSelf);
        }
        
    }
}