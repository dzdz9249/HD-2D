using System.Collections.Generic;
using Game.Logic.Battle.Grid;
using Game.Logic.Battle.HFSM.Data;
using Game.Logic.Battle.HFSM.State;
using Game.Logic.Battle.HFSM.StateMachine;
using Game.Logic.Character;
using Game.Logic.MScene;
using Game.MFramework.Singleton;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Logic.Battle
{
    public class BattleManager : SingletonMono<BattleManager>
    {
        private BattleService _battleService;
        private BattleStateMachine _battleStateMachine;
        private BattleContext _battleContext;

        private void Start()
        {
            _battleService = new BattleService();
            
        }

        private void Update()
        {
            _battleStateMachine?.Update(Time.deltaTime);
        }

        public void StartBattle(
            List<CharacterRuntimeData> members,
            List<CharacterRuntimeData> enemies,
            BattleLayoutFormation enemiesFormation,
            AssetReference battleScene,
            TransitionType transitionType,
            string spawnPointId)
        {
            _battleService.StartBattle(
                members,
                enemies,
                enemiesFormation,
                battleScene,
                transitionType,
                spawnPointId,
                InitStateMachine);
        }

        private void InitStateMachine()
        {
            _battleStateMachine = new BattleStateMachine(null);
            _battleStateMachine.AddState(new PrepareState(BattleState.Prepare));
            _battleStateMachine.SetDefaultState(BattleState.Prepare);
            _battleStateMachine.Start();
        }
        
    }
}
