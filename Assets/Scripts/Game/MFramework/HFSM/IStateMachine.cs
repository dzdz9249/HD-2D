namespace Game.MFramework.HFSM
{
    /// <summary>
    /// 状态机对外统一接口，隔离具体实现，便于替换与单元测试
    /// </summary>
    /// <typeparam name="TStateId">状态标识类型</typeparam>
    /// <typeparam name="TContext">上下文类型</typeparam>
    public interface IStateMachine<TStateId, TContext>
        where TContext : IStateContext
    {
        /// <summary>当前状态的唯一标识</summary>
        TStateId CurrentStateId { get; }

        /// <summary>当前状态实例</summary>
        IState<TStateId, TContext> CurrentState { get; }

        /// <summary>
        /// 永久切换到指定状态，会清空历史回退栈
        /// </summary>
        /// <param name="stateId">目标状态标识</param>
        void ChangeState(TStateId stateId);

        /// <summary>
        /// 帧更新驱动，由外部统一调用
        /// </summary>
        /// <param name="deltaTime">帧间隔时间</param>
        void Update(float deltaTime);

        /// <summary>
        /// 向当前状态发送事件
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="args">事件参数</param>
        bool SendEvent(string eventName, object args = null);
    }
}