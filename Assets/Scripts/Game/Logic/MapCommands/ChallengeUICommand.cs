using System.Collections.Generic;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.Party;
using Game.Logic.UI;
using Game.Logic.UI.Events;
using Game.Logic.UI.Panel;
using Game.MFramework.Event;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Logic.MapCommands
{
    public class ChallengeUICommand: MonoBehaviour,ICommandBase
    {
        [SerializeField] private CommandData _commandData; 
        public CommandData CommandData => _commandData;
     
        public ChallengeCommand ChallengeCommand { get; private set; }
        [HideInInspector] public CharacterDefSO CurrentCharacter; 
        
        
        [SerializeField] private AssetReference _battleScene; 
        public AssetReference BattleScene => _battleScene;
        
        [SerializeField] private List<CharacterDefSO> enemyTeam;
        public List<CharacterDefSO> EnemyTeam => enemyTeam;

        public BattleLayoutFormation BattleLayoutFormation = BattleLayoutFormation.Line;

        public TransitionType TransitionType = TransitionType.Wipe;
        [HideInInspector] public List<CharacterRuntimeData> Enemys;
        
      
        private void Awake()
        {
            CurrentCharacter = GetComponent<CharacterIdentity>().CharacterDefSO;
            ChallengeCommand = new ChallengeCommand();
        }

        private void Start()
        {
          
            enemyTeam ??= new List<CharacterDefSO>();
            if (!enemyTeam.Contains(CurrentCharacter))
            {
                enemyTeam.Insert(0, CurrentCharacter);
            }
            
            Enemys = new List<CharacterRuntimeData>();
            foreach (var enemy in enemyTeam)
            {
                CharacterRuntimeData enemyRuntimeData = new CharacterRuntimeData(enemy);
                Enemys.Add(enemyRuntimeData);
            }
        }

        public bool ExecuteCommand(object interactor)
        {
            ChallengePanel challengePanel = UIManager.Instance.ShowUI<ChallengePanel>();
            challengePanel.Setup(this);
            return true;
        }

        
     
    }
}