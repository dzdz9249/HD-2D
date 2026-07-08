using Game.Logic.Battle.HFSM.Data;
using Game.Logic.UI;
using Game.Logic.UI.Battle;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 回合开始阶段
    /// 每回合开始时执行：回合数+1、重置行动标记、更新BUFF计时器
    /// </summary>
    public class RoundStartState : BattleStateBase
    {
        public RoundStartState(MonoBehaviour mono) : base(BattleState.RoundStart,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            context.CurrentRound++;
            // TODO: 显示战斗UI
            UIManager.Instance.ShowUI<BattleCommandMenu>();
            // 重置所有存活单位的行动状态
            foreach (var entity in context.GetAliveEntities(BattleSide.Player))
            {
                entity.IsStunned = false;
            }
            foreach (var entity in context.GetAliveEntities(BattleSide.Enemy))
            {
                entity.IsStunned = false;
            }

            // 通知UI显示回合数
            // TODO: EventDispatcher.Emit("ShowRoundNumber", context.CurrentRound);

            // 短暂延迟后进入玩家回合
            // TODO: 这里应该用协程或等待动画播放完成
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 等待回合开始动画播放完成，然后进入玩家回合
            // 简化处理：直接进入
            if (context.CurrentRound > 0)
            {
                ChangeState(BattleState.PlayerTurn);
            }
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "SkipAnimation":
                    ChangeState(BattleState.PlayerTurn);
                    return true;
                default:
                    return false;
            }
        }
    }
}
