using System.Collections.Generic;
using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 敌人行动阶段
    /// AI自动决策并执行行动
    /// </summary>
    public class EnemyTurnState : BattleStateBase
    {
        private float _ai思考时间 = 0.5f;
        private float _思考计时器;

        public EnemyTurnState(MonoBehaviour mono) : base(BattleState.EnemyTurn,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            _思考计时器 = 0f;

            // TODO: 播放敌人回合提示UI
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            _思考计时器 += deltaTime;

            if (_思考计时器 >= _ai思考时间)
            {
                // AI决策并执行
                ExecuteEnemyAI(context);
            }
        }

        private void ExecuteEnemyAI(BattleContext context)
        {
            var enemies = context.GetAliveEntities(BattleSide.Enemy);
            if (enemies.Count == 0)
            {
                ChangeState(BattleState.RoundEnd);
                return;
            }

            // TODO: 更复杂的AI决策逻辑
            // 简化为：每个敌人随机攻击一个玩家单位
            foreach (var enemy in enemies)
            {
                var targets = context.GetAliveEntities(BattleSide.Player);
                if (targets.Count > 0)
                {
                    context.CurrentActor = enemy;
                    context.CurrentTarget = targets[Random.Range(0, targets.Count)];
                    
                    // TODO: 计算伤害并应用
                    // 这里直接进入动作执行阶段
                    ChangeState(BattleState.ExecuteAction);
                    return;
                }
            }

            // 没有可行动的目标，跳到回合结束
            ChangeState(BattleState.RoundEnd);
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "SkipAI":
                    ChangeState(BattleState.RoundEnd);
                    return true;
                default:
                    return false;
            }
        }
    }
}
