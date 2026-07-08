using System;
using System.Collections;
using System.Collections.Generic;
using Game.Logic.Battle.Components;
using Game.Logic.Battle.HFSM.Data;
using Game.Logic.UI;
using Game.Logic.UI.Battle;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 战斗准备阶段
    /// 负责加载战斗资源、初始化阵型、显示战斗UI
    /// </summary>
    public class PrepareState : BattleStateBase
    {
        private BattleFieldLayout _battleFieldLayout;
        private GameObject _battleUnitPrefab;
        private BattlePendingPayload _payload;

    
        public PrepareState(MonoBehaviour mono,BattlePendingPayload payload,BattleFieldLayout battleFieldLayout,GameObject battleUnitPrefab) : base(BattleState.Prepare,mono)
        {
            _battleFieldLayout =  battleFieldLayout;
            _battleUnitPrefab = battleUnitPrefab;
            _payload = payload;
        }

        protected override void OnEnterState(BattleContext context)
        {
            // TODO: 加载战斗特效资源
            // TODO: 实例化战斗单位模型
            CreateBattleUnit(context);
            // TODO: 播放战斗入场动画
            mono.StartCoroutine(PlayerEntrance(context));
            // 准备完成后进入回合开始阶段
            ChangeState(BattleState.RoundStart);
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 准备阶段的加载进度更新逻辑
        }

        protected override void OnExitState(BattleContext context)
        {
            // 清理准备阶段的加载资源
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "PrepareComplete":
                    return true;
                default:
                    return false;
            }
        }

        private void CreateBattleUnit(BattleContext context)
        { 
            GameObject playerRoot = new GameObject("PlayerRoot");
            GameObject enemyRoot = new GameObject("EnemyRoot");

            int memberCount = _payload.Members.Count;
            for (int i = 0; i <  memberCount; i++)
            {
                
                Vector3 targetPos = _battleFieldLayout.GetPlayerSlotPos(i, memberCount);
                Vector3 spawnPos = _battleFieldLayout.GetPlayerInitSlotPos();
                GameObject obj = Object.Instantiate(_battleUnitPrefab, spawnPos, Quaternion.identity, playerRoot.transform);
                BattleUnit battleUnit = obj.GetComponent<BattleUnit>();
                BattleEntity battleEntity = new BattleEntity(_payload.Members[i], BattleSide.Player, spawnPos,targetPos);
                obj.name = $"Player_{battleEntity.InstanceId}";
                battleUnit.Bind(battleEntity);
                context.PlayerEntities.Add(battleEntity);
            }
           
            int enemyCount = _payload.Enemies.Count;
            for (int i = 0; i <  enemyCount; i++)
            {
                Vector3 targetPos = _battleFieldLayout.GetEnemySlotPos(i, memberCount,_payload.EnemiesFormation);
                GameObject obj = Object.Instantiate(_battleUnitPrefab, targetPos, Quaternion.identity, enemyRoot.transform);
                BattleUnit battleUnit = obj.GetComponent<BattleUnit>();
                BattleEntity battleEntity = new BattleEntity(_payload.Enemies[i], BattleSide.Enemy, targetPos,targetPos);
                obj.name = $"Enemy_{battleEntity.InstanceId}";
                battleUnit.Bind(battleEntity);
                context.EnemyEntities.Add(battleEntity);
            }
        }

        private IEnumerator PlayerEntrance(BattleContext context)
        {
            yield return new WaitForSeconds(0.2f);
            foreach (var playerEntity in context.PlayerEntities)
            {
              yield return mono.StartCoroutine(playerEntity.Entrance());
            }
        }
    }
}
