namespace Game.MFramework.HFSM
{
    /// <summary>
    /// 状态机上下文空接口
    /// 用于约束状态间共享的数据类型，业务侧可实现该接口自定义上下文数据
    /// </summary>
    public interface IStateContext
    {
    }

    /// <summary>
    /// 泛型状态接口，定义所有状态必须具备的基础能力
    /// </summary>
    /// <typeparam name="TStateId">状态唯一标识的类型，支持枚举、int、string等可比较类型</typeparam>
    /// <typeparam name="TContext">状态机上下文类型，必须实现IStateContext</typeparam>
    public interface IState<TStateId, TContext>
        where TContext : IStateContext
    {
        /// <summary>状态唯一标识</summary>
        TStateId Id { get; }

        /// <summary>
        /// 进入状态时触发，用于初始化状态资源、播放动画、注册事件等
        /// </summary>
        /// <param name="context">状态机共享上下文</param>
        void OnEnter(TContext context);

        /// <summary>
        /// 状态帧更新逻辑，每帧调用
        /// </summary>
        /// <param name="context">状态机共享上下文</param>
        /// <param name="deltaTime">距上一帧的时间间隔（秒）</param>
        void OnUpdate(TContext context, float deltaTime);

        /// <summary>
        /// 退出状态时触发，用于清理资源、注销事件、重置数据等
        /// </summary>
        /// <param name="context">状态机共享上下文</param>
        void OnExit(TContext context);

        /// <summary>
        /// 处理外部事件，支持事件冒泡机制
        /// </summary>
        /// <param name="context">状态机共享上下文</param>
        /// <param name="eventName">事件名称</param>
        /// <param name="args">事件携带参数</param>
        /// <returns>事件是否已被处理，返回true则停止冒泡</returns>
        bool HandleEvent(TContext context, string eventName, object args);
    }
    
}