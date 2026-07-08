using Game.Logic.Battle.HFSM.Data;
using Game.Logic.MScene;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 战斗结束阶段
    /// 清理战斗资源、返回探索场景
    /// </summary>
    public class BattleEndState : BattleStateBase
    {
        public BattleEndState(MonoBehaviour mono) : base(BattleState.End,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            // TODO: 保存战斗结果
            // TODO: 释放战斗场景资源
            // TODO: 通知场景管理器切换回探索场景

            // 根据战斗结果处理不同逻辑
            switch (context.Result)
            {
                case BattleResult.Victory:
                    HandleVictory(context);
                    break;
                case BattleResult.Defeat:
                    HandleDefeat(context);
                    break;
                case BattleResult.FleeSuccess:
                    HandleFleeSuccess(context);
                    break;
                case BattleResult.FleeFail:
                    // 逃跑失败应该不会进入End状态，这里做容错处理
                    break;
            }
        }

        private void HandleVictory(BattleContext context)
        {
            // TODO: 保存经验、金币等奖励
            // TODO: 播放获得奖励特效
        }

        private void HandleDefeat(BattleContext context)
        {
            // TODO: 保存游戏进度（可能需要惩罚机制）
        }

        private void HandleFleeSuccess(BattleContext context)
        {
            // 逃跑成功，直接返回地图，不获得奖励也不受惩罚
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 等待资源释放和场景切换动画完成
        }

        protected override void OnExitState(BattleContext context)
        {
            // 确保战斗上下文被清理
            context.Clear();
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "SceneTransitionComplete":
                    // 场景切换完成
                    // TODO: 通知外部系统战斗完全结束
                    return true;
                default:
                    return false;
            }
        }
    }
}
