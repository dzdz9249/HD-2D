using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 战斗胜利阶段
    /// 播放胜利动画、计算奖励、显示结算界面
    /// </summary>
    public class VictoryState : BattleStateBase
    {
        public VictoryState(MonoBehaviour mono) : base(BattleState.Victory,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            // TODO: 播放胜利BGM
            // TODO: 播放胜利动画
            // TODO: 计算战斗奖励（经验、金币、掉落物品）
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 等待胜利动画播放完成
        }

        protected override void OnExitState(BattleContext context)
        {
            // TODO: 关闭战斗场景UI
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "ShowReward":
                    // 显示奖励界面
                    return true;
                case "ConfirmReward":
                    // 确认奖励，进入结束阶段
                    ChangeState(BattleState.End);
                    return true;
                default:
                    return false;
            }
        }
    }
}
