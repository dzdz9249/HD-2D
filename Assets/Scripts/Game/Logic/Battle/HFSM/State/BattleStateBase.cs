using Game.Logic.Battle.HFSM.Data;
using Game.MFramework.HFSM;
using UnityEngine;

namespace Game.Logic.Battle.HFSM.State
{
    /// <summary>
    /// 战斗状态基类
    /// </summary>
    public abstract class BattleStateBase : State<BattleState, BattleContext>
    {
        protected MonoBehaviour mono;
        protected BattleStateBase(BattleState id,MonoBehaviour mono) : base(id)
        {
            this.mono = mono;
        }

        /// <summary>
        /// 状态机实例，用于在子状态中切换到其他状态
        /// </summary>
        protected IStateMachine<BattleState, BattleContext> StateMachine => SubStateMachine;

        /// <summary>
        /// 切换到指定状态
        /// </summary>
        protected void ChangeState(BattleState stateId)
        {
            SubStateMachine?.ChangeState(stateId);
        }

        /// <summary>
        /// 发送事件到状态机
        /// </summary>
        protected bool SendEvent(string eventName, object args = null)
        {
            return SubStateMachine?.SendEvent(eventName, args) ?? false;
        }
    }
}
