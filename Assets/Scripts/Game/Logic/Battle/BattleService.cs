using System.Collections.Generic;
using Game.Logic.Character;
using Game.Logic.MScene;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;

namespace Game.Logic.Battle
{
    public class BattleService
    {
        public BattlePendingPayload BattlePendingPayload { get; private set; }

        public void StartBattle(List<CharacterRuntimeData> members,List<CharacterRuntimeData> enemies,EnemyLayoutFormation enemiesFormation,AssetReference battleScene,TransitionType transitionType,string spawnPointId,UnityAction callBack)
        {
            BattlePendingPayload = new BattlePendingPayload(members, enemies, enemiesFormation);
            SceneLoadRequest request = new SceneLoadRequest(battleScene,transitionType,GameModeEnum.Battle,spawnPointId,callBack);
            SceneLoadManager.Instance.LoadScene(request);
        }
    }

    public class BattlePendingPayload
    {
        public List<CharacterRuntimeData> Members;
        public List<CharacterRuntimeData> Enemies;
        public EnemyLayoutFormation EnemiesFormation;

        public BattlePendingPayload(List<CharacterRuntimeData> members, List<CharacterRuntimeData> enemies, EnemyLayoutFormation enemiesFormation)
        {
            Members = members;
            Enemies = enemies;
            EnemiesFormation = enemiesFormation;
        }
    }
}