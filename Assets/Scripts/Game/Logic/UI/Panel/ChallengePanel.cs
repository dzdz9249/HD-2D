using System.Collections.Generic;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.MapCommands;
using Game.Logic.Party;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Logic.UI.Panel
{
    public class ChallengePanel : UIBase
    {
        [SerializeField] private Image characterAvatar;
        [SerializeField] private TMP_Text difficultyText;
        [SerializeField] private Button confirmBtn;
        [SerializeField] private Button cancelBtn;
        [SerializeField] private Image commandIcon;

       
        public void Setup(ICommandBase command)
        {
            ChallengeUICommand challengeUICommand = command as ChallengeUICommand;
            commandIcon.sprite = command.CommandData.icon;
            InitConfirmBtn(challengeUICommand);
            InitCancelBtn();
            SetDefaultSelectionBtn(confirmBtn);
            
            ApplyCommandMessage(challengeUICommand);
        }

        private void ApplyCommandMessage(ChallengeUICommand challengeUICommand)
        {
            List<CharacterRuntimeData> players = PartyManager.Instance.Members;
            int playerPower = EvaluateTeamPower(players);
            int enemyPower = EvaluateTeamPower(challengeUICommand.Enemys);
            int difficultyInt = EvaluateDifficulty(playerPower,enemyPower);
            string difficulty = difficultyInt switch
            {
                >= 10 => "非常困难",
                >= 5 => "困难",
                >= 3 => "普通",
                _ => "简单"
            };

            difficultyText.text = difficulty;
            characterAvatar.sprite = challengeUICommand.CurrentCharacter.Icon;
        }

        private int EvaluateTeamPower(List<CharacterRuntimeData> characters)
        {
            int power = 0;
            foreach (CharacterRuntimeData character in characters)
            {
                power += character.CalculateFightPow();
            }

            return power;
        }
        private int EvaluateDifficulty(int playerPower,int enemyPower)
        {
            float ratio = enemyPower /  (float)playerPower;
            if (ratio < 0.5f) return 1;  //简单
            if (ratio < 0.6f) return 2;
            if (ratio < 0.7f) return 3;  //普通
            if (ratio < 0.8f) return 4;
            if (ratio < 0.9f) return 5;  //困难
            if (ratio < 1f)   return 6;
            if (ratio < 1.3f) return 7;
            if (ratio < 1.6f) return 8;
            if (ratio < 1.9f) return 9;  //非常困难
            return 10;
        }
        
        private void InitConfirmBtn(ChallengeUICommand challengeUICommand)
        {
            ReBindButton(confirmBtn, () =>
            {
                
                bool isSuccess = challengeUICommand.ChallengeCommand.ExecuteCommand(challengeUICommand);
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