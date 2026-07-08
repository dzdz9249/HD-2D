using Game.Logic.Battle.Components;
using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 执行动作阶段
    /// 播放攻击/技能/道具动画，计算伤害并结算
    /// </summary>
    public class ExecuteActionState : BattleStateBase
    {
        public ExecuteActionState(MonoBehaviour mono) : base(BattleState.ExecuteAction,mono)
        {
        }

        protected override void OnEnterState(BattleContext context)
        {
            // 获取当前行动者和目标
            var actor = context.CurrentActor;
            var target = context.CurrentTarget;

            if (actor == null || target == null)
            {
                ChangeState(BattleState.ActionResult);
                return;
            }

            // TODO: 播放攻击动画
            // TODO: 计算伤害值
            // TODO: 应用伤害到目标
            if (target.TakeDamage(CalculateDamage(actor, target)))
            {
                // 目标死亡
                // TODO: 播放死亡动画
            }

            // 记录操作
            context.OperationHistory.Add(new BattleOperation
            {
                Round = context.CurrentRound,
                Actor = actor,
                Target = target,
                Type = BattleOperationType.Attack
            });
        }

        protected override void OnUpdateState(BattleContext context, float deltaTime)
        {
            // 等待动画播放完成
            // 简化处理：直接进入结算阶段
            ChangeState(BattleState.ActionResult);
        }

        private int CalculateDamage(BattleEntity attacker, BattleEntity target)
        {
            // TODO: 接入完整的伤害计算公式
            // 这里简化为：攻击力 * (1 - 防御率)
            int baseDamage = attacker.RuntimeData.TotalPropertyBlock.PAtk;
            int defense = target.RuntimeData.TotalPropertyBlock.PDef;
            return System.Math.Max(1, baseDamage - defense / 2);
        }

        protected override bool HandleStateEvent(BattleContext context, string eventName, object args)
        {
            switch (eventName)
            {
                case "AnimationComplete":
                    ChangeState(BattleState.ActionResult);
                    return true;
                default:
                    return false;
            }
        }
    }
}
