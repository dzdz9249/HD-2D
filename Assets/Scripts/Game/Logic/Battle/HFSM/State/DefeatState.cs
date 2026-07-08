using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 战斗失败阶段
    /// 播放失败动画、显示游戏结束或重新挑战选项
    /// </summary>
    public class DefeatState : BattleStateBase
    {
        public DefeatState(MonoBehaviour mono) : base(BattleState.Defeat,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            // TODO: 播放失败BGM
            // TODO: 播放失败动画
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 等待失败动画播放完成
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "ShowGameOver":
                    // 显示游戏结束界面
                    return true;
                case "RetryBattle":
                    // 重新挑战
                    ChangeState(BattleState.Prepare);
                    return true;
                case "ReturnToMap":
                    // 返回地图
                    ChangeState(BattleState.End);
                    return true;
                default:
                    return false;
            }
        }
    }
}
