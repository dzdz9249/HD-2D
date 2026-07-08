using System.Collections.Generic;
using Game.Logic.Battle.Components;
using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 玩家回合阶段
    /// 等待玩家选择操作：攻击、技能、道具、防御、逃跑
    /// </summary>
    public class PlayerTurnState : BattleStateBase
    {
        public PlayerTurnState(MonoBehaviour mono) : base(BattleState.PlayerTurn,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            // 标记玩家开始行动
            // TODO: 显示操作菜单
            // TODO: 高亮可选择的目标
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 玩家回合由UI驱动，不在这里做自动逻辑
        }

        protected override void OnExitState(BattleContext context)
        {
            // 隐藏操作菜单
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "SelectTarget":
                    // 玩家选择了目标
                    if (args is BattleEntity target)
                    {
                        context.CurrentTarget = target;
                    }
                    return true;

                case "ConfirmAttack":
                    // 确认攻击
                    ChangeState(BattleState.ExecuteAction);
                    return true;

                case "ConfirmSkill":
                    // 确认使用技能
                    ChangeState(BattleState.ExecuteAction);
                    return true;

                case "UseItem":
                    // 使用道具
                    ChangeState(BattleState.ExecuteAction);
                    return true;

                case "Flee":
                    TryFlee(context);
                    return true;

                case "EndTurn":
                    // 跳过行动
                    ChangeState(BattleState.RoundEnd);
                    return true;

                default:
                    return false;
            }
        }

        private void TryFlee(BattleContext context)
        {
            if (!context.Config.AllowFlee)
            {
                // 不允许逃跑
                return;
            }

            // TODO: 计算逃跑成功率
            // 这里简化为50%成功率
            bool success = Random.value > 0.5f;
            context.Result = success ? BattleResult.FleeSuccess : BattleResult.FleeFail;

            if (success)
            {
                ChangeState(BattleState.End);
            }
            else
            {
                // 逃跑失败，继续玩家回合
                ChangeState(BattleState.EnemyTurn);
            }
        }
    }
}
