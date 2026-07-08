using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.MFramework.HFSM
{
    /// <summary>
    /// 泛型分层状态机核心实现
    /// 支持状态注册、状态切换、分层嵌套、事件分发与历史回退栈能力
    /// 每层状态机持有独立的历史栈，父子层级互不干扰
    /// </summary>
    /// <typeparam name="TStateId">状态标识类型</typeparam>
    /// <typeparam name="TContext">上下文类型</typeparam>
    public class StateMachine<TStateId, TContext> : IStateMachine<TStateId, TContext>
        where TContext : IStateContext
    {
        // 所有已注册状态的字典，通过状态ID快速查找
        private readonly Dictionary<TStateId, IState<TStateId, TContext>> _states = new();

        // 状态历史回退栈，存储压入的状态ID，用于Pop回退
        private readonly Stack<TStateId> _stateHistory = new();

        // 状态机共享上下文，所有状态共用同一份数据
        private readonly TContext _context;

        /// <summary>当前激活的状态实例</summary>
        public IState<TStateId, TContext> CurrentState { get; private set; }

        /// <summary>当前状态的唯一标识，无当前状态时返回类型默认值</summary>
        public TStateId CurrentStateId => CurrentState != null ? CurrentState.Id : default;

        /// <summary>是否存在可回退的历史状态，用于外部控制返回按钮可用性</summary>
        public bool CanPop => _stateHistory.Count > 0;

        /// <summary>历史栈当前深度，便于调试与边界判断</summary>
        public int HistoryCount => _stateHistory.Count;

        // 状态机启动后默认进入的状态ID
        private TStateId _defaultStateId;

        // 状态机运行标记，防止重复启动/停止
        private bool _isRunning;

        /// <summary>
        /// 构造函数，必须传入共享上下文
        /// </summary>
        /// <param name="context">状态机全局共享上下文实例</param>
        public StateMachine(TContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 向状态机注册一个状态实例
        /// 重复注册相同ID的状态会覆盖旧值
        /// </summary>
        /// <param name="state">待注册的状态实例</param>
        /// <exception cref="ArgumentNullException">状态实例为 null 时抛出</exception>
        public void AddState(IState<TStateId, TContext> state)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state), "State cannot be null");

            _states[state.Id] = state;
        }

        /// <summary>
        /// 批量注册状态，适用于初始化阶段
        /// </summary>
        /// <param name="states">待注册的状态数组</param>
        public void AddStates(params IState<TStateId, TContext>[] states)
        {
            foreach (var state in states)
            {
                AddState(state);
            }
        }

        /// <summary>
        /// 检查指定状态是否已注册
        /// </summary>
        /// <param name="stateId">状态ID</param>
        /// <returns>是否已注册</returns>
        public bool HasState(TStateId stateId)
        {
            return _states.ContainsKey(stateId);
        }

        /// <summary>
        /// 设置状态机启动时默认进入的状态
        /// 必须在Start调用前配置
        /// </summary>
        /// <param name="stateId">默认状态的ID</param>
        public void SetDefaultState(TStateId stateId)
        {
            _defaultStateId = stateId;
        }

        /// <summary>
        /// 启动状态机，进入默认状态并清空历史栈
        /// 重复调用无效
        /// </summary>
        public void Start()
        {
            if (_isRunning) return;

            _isRunning = true;
            _stateHistory.Clear();
            InternalChangeState(_defaultStateId);
        }

        /// <summary>
        /// 停止状态机，退出当前状态并清空所有历史记录
        /// 重复调用无效
        /// </summary>
        public void Stop()
        {
            if (!_isRunning) return;

            try
            {
                CurrentState?.OnExit(_context);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
            finally
            {
                CurrentState = null;
                _stateHistory.Clear();
                _isRunning = false;
            }
        }

        /// <summary>
        /// 永久切换状态：直接跳转目标状态，清空所有历史回退记录
        /// 适用于主流程跳转，中断回退链路
        /// </summary>
        /// <param name="stateId">目标状态ID</param>
        /// <exception cref="ArgumentException">目标状态未注册时抛出</exception>
        public void ChangeState(TStateId stateId)
        {
            if (!_isRunning) return;

            // 永久跳转意味着回退链路中断，清空历史栈
            _stateHistory.Clear();
            InternalChangeState(stateId);
        }

        /// <summary>
        /// 压栈跳转：将当前状态存入历史栈，再切换到目标状态
        /// 适用于临时分支、模态界面等需要回退的场景
        /// 相同状态不会重复压栈
        /// </summary>
        /// <param name="stateId">目标状态ID</param>
        /// <exception cref="InvalidOperationException">状态机未运行时抛出</exception>
        public void PushState(TStateId stateId)
        {
            if (!_isRunning || CurrentState == null)
                throw new InvalidOperationException("Cannot push state: state machine is not running.");

            // 目标与当前状态一致时，不执行任何操作
            if (EqualityComparer<TStateId>.Default.Equals(CurrentState.Id, stateId))
                return;

            // 当前状态压入历史栈，保留回退路径
            _stateHistory.Push(CurrentState.Id);
            // 执行状态切换
            InternalChangeState(stateId);
        }

        /// <summary>
        /// 回退到上一个历史状态
        /// 栈为空时返回false，不抛出异常
        /// </summary>
        /// <returns>回退成功返回true，栈为空返回false</returns>
        public bool PopState()
        {
            if (!_isRunning || _stateHistory.Count == 0)
                return false;

            // 弹出栈顶的上一个状态ID
            var previousStateId = _stateHistory.Pop();
            InternalChangeState(previousStateId);
            return true;
        }

        /// <summary>
        /// 查看栈顶状态但不弹出，用于预判回退目标
        /// </summary>
        /// <param name="stateId">输出栈顶状态ID</param>
        /// <returns>栈是否非空</returns>
        public bool TryPeekHistory(out TStateId stateId)
        {
            if (_stateHistory.Count > 0)
            {
                stateId = _stateHistory.Peek();
                return true;
            }

            stateId = default;
            return false;
        }

        /// <summary>
        /// 手动清空所有历史回退记录
        /// 不会影响当前状态
        /// </summary>
        public void ClearHistory() => _stateHistory.Clear();

        /// <summary>
        /// 帧更新入口，驱动当前状态的更新逻辑
        /// </summary>
        /// <param name="deltaTime">帧间隔时间</param>
        public void Update(float deltaTime)
        {
            if (!_isRunning || CurrentState == null) return;
            CurrentState.OnUpdate(_context, deltaTime);
        }

        /// <summary>
        /// 向当前状态发送事件
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="args">事件参数</param>
        /// <returns>事件是否被处理</returns>
        public bool SendEvent(string eventName, object args = null)
        {
            if (!_isRunning || CurrentState == null) return false;
            return CurrentState.HandleEvent(_context, eventName, args);
        }

        /// <summary>
        /// 内部核心状态切换方法，所有对外切换最终都会走到这里
        /// 只负责纯状态切换逻辑，不操作历史栈，保证职责单一
        /// 严格执行「旧状态Exit → 新状态Enter」的生命周期顺序
        /// </summary>
        /// <param name="stateId">目标状态ID</param>
        /// <exception cref="ArgumentException">目标状态未注册时抛出</exception>
        private void InternalChangeState(TStateId stateId)
        {
            // 校验目标状态是否存在
            if (!_states.TryGetValue(stateId, out var nextState))
                throw new ArgumentException($"State {stateId} not found");

            // 目标与当前状态一致时，不重复执行生命周期
            if (CurrentState != null && EqualityComparer<TStateId>.Default.Equals(CurrentState.Id, stateId))
                return;

            // 先退出旧状态
            CurrentState?.OnExit(_context);
            // 切换当前状态引用
            CurrentState = nextState;
            // 再进入新状态
            CurrentState.OnEnter(_context);
        }
    }
}