using System;

namespace Game.MFramework.HFSM
{
    /// <summary>
    /// 可嵌套的分层状态基类（Hierarchical State Base）
    /// 支持持有子状态机，自动驱动子状态的生命周期与事件冒泡
    /// 子类只需重写受保护的业务方法，无需关心层级调度逻辑
    /// </summary>
    /// <typeparam name="TStateId">状态标识类型</typeparam>
    /// <typeparam name="TContext">上下文类型</typeparam>
    public abstract class State<TStateId, TContext> : IState<TStateId, TContext>
        where TContext : IStateContext
    {
        /// <summary>
        /// 状态唯一标识，构造时指定，运行期不可修改
        /// </summary>
        public TStateId Id { get; }

        /// <summary>
        /// 子状态机实例，叶子状态为null
        /// 父状态的生命周期会自动同步子状态机的启动与停止
        /// </summary>
        protected StateMachine<TStateId, TContext> SubStateMachine { get; private set; }

        /// <summary>
        /// 构造函数，强制子类传入状态ID
        /// </summary>
        /// <param name="id">当前状态的唯一标识</param>
        protected State(TStateId id)
        {
            Id = id;
        }

        /// <summary>
        /// 为当前状态绑定子状态机，构建层级关系
        /// 通常在父状态的构造函数中调用
        /// </summary>
        /// <param name="subMachine">已配置完成的子状态机</param>
        /// <exception cref="ArgumentNullException">传入 null 时抛出</exception>
        protected void SetSubStateMachine(StateMachine<TStateId, TContext> subMachine)
        {
            if (subMachine == null)
                throw new ArgumentNullException(nameof(subMachine), "Sub state machine cannot be null");
            SubStateMachine = subMachine;
        }

        /// <summary>
        /// 进入状态：先执行父状态自身的进入逻辑，再启动子状态机
        /// 不建议子类重写，如需自定义进入逻辑请重写OnEnterState
        /// </summary>
        public virtual void OnEnter(TContext context)
        {
            // 先执行当前状态自身的进入逻辑
            OnEnterState(context);
            // 父状态进入完成后，自动启动子状态机并进入子状态默认值
            SubStateMachine?.Start();
        }

        /// <summary>
        /// 帧更新：先执行父状态自身的更新逻辑，再驱动子状态机更新
        /// 不建议子类重写，如需自定义更新逻辑请重写OnUpdateState
        /// </summary>
        public virtual void OnUpdate(TContext context, float deltaTime)
        {
            OnUpdateState(context, deltaTime);
            SubStateMachine?.Update(deltaTime);
        }

        /// <summary>
        /// 退出状态：先停止子状态机并清理子状态，再执行父状态自身的退出逻辑
        /// 保证资源释放顺序与进入顺序相反
        /// 不建议子类重写，如需自定义退出逻辑请重写OnExitState
        /// </summary>
        public virtual void OnExit(TContext context)
        {
            // 先停止子状态机，保证子状态先退出
            SubStateMachine?.Stop();
            // 再执行当前状态自身的退出逻辑
            OnExitState(context);
        }

        /// <summary>
        /// 事件处理：遵循「内层优先，向外冒泡」的HSM标准规则
        /// 子状态未处理的事件，才会交给父状态兜底处理
        /// </summary>
        public virtual bool HandleEvent(TContext context, string eventName, object args)
        {
            // 事件优先交给子状态机处理
            if (SubStateMachine != null && SubStateMachine.SendEvent(eventName, args))
                return true;

            // 子状态未处理，则由当前状态自身处理
            return HandleStateEvent(context, eventName, args);
        }

        /// <summary>
        /// 子类重写：进入状态时的业务逻辑
        /// </summary>
        protected virtual void OnEnterState(TContext context)
        {
        }

        /// <summary>
        /// 子类重写：每帧更新的业务逻辑
        /// </summary>
        protected virtual void OnUpdateState(TContext context, float deltaTime)
        {
        }

        /// <summary>
        /// 子类重写：退出状态时的业务逻辑
        /// </summary>
        protected virtual void OnExitState(TContext context)
        {
        }

        /// <summary>
        /// 子类重写：处理当前状态关心的事件
        /// </summary>
        /// <returns>事件是否被处理</returns>
        protected virtual bool HandleStateEvent(TContext context, string eventName, object args) => false;
    }
}