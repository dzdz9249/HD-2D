using Game.Logic.Battle.Components;
using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 回合结束阶段
    /// 更新BUFF持续时间、检查战斗结果、处理回合转换
    /// </summary>
    public class RoundEndState : BattleStateBase
    {
        public RoundEndState(MonoBehaviour mono) : base(BattleState.RoundEnd,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            // TODO: 更新所有BUFF的持续时间
            // TODO: 移除到期的BUFF
            // TODO: 结算持续伤害/治疗效果

            // 检查是否达到最大回合数
            if (context.CurrentRound >= context.Config.MaxRound)
            {
                // 达到最大回合，根据剩余血量判断胜负
                var playerHp = GetTotalHp(context.GetAliveEntities(BattleSide.Player));
                var enemyHp = GetTotalHp(context.GetAliveEntities(BattleSide.Enemy));

                if (playerHp > enemyHp)
                    context.Result = BattleResult.Victory;
                else if (enemyHp > playerHp)
                    context.Result = BattleResult.Defeat;
                else
                    context.Result = BattleResult.Draw;

                ChangeState(BattleState.End);
                return;
            }
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 回合结束动画播放完成后，进入下一回合
            // 简化处理：直接进入回合开始
            ChangeState(BattleState.RoundStart);
        }

        private int GetTotalHp(System.Collections.Generic.List<BattleEntity> entities)
        {
            int total = 0;
            foreach (var entity in entities)
            {
                total += entity.RuntimeData.CurrentHp;
            }
            return total;
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "AnimationComplete":
                    ChangeState(BattleState.RoundStart);
                    return true;
                case "ForceEndBattle":
                    ChangeState(BattleState.End);
                    return true;
                default:
                    return false;
            }
        }
    }
}
