using System.Linq;
using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 动作结算阶段
    /// 显示伤害数字、更新血条、处理死亡逻辑
    /// </summary>
    public class ActionResultState : BattleStateBase
    {
        public ActionResultState(MonoBehaviour mono) : base(BattleState.ActionResult,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            // TODO: 显示伤害数字
            // TODO: 更新血条UI
            // TODO: 检查是否有单位死亡，处理死亡逻辑
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 检查战斗是否结束
            if (context.IsBattleOver())
            {
                // 战斗结束，跳到对应结果状态
                var playerAlive = context.GetAliveEntities(BattleSide.Player).Any();
                var enemyAlive = context.GetAliveEntities(BattleSide.Enemy).Any();

                if (!enemyAlive)
                {
                    context.Result = BattleResult.Victory;
                    ChangeState(BattleState.Victory);
                }
                else if (!playerAlive)
                {
                    context.Result = BattleResult.Defeat;
                    ChangeState(BattleState.Defeat);
                }
                return;
            }

            // TODO: 等待结算动画播放完成
            
            // 继续回合流程
            // 这里可以扩展连击逻辑、多目标逻辑等
            ChangeState(BattleState.RoundEnd);
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "ShowDamage":
                    // 显示伤害数字
                    return true;
                case "UnitDead":
                    // 单位死亡处理
                    return true;
                default:
                    return false;
            }
        }
    }
}
