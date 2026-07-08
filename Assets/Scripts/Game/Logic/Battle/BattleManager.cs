using System;
using System.Collections.Generic;
using Game.Logic.Battle.Components;
using Game.Logic.Battle.HFSM.Data;
using Game.Logic.Battle.HFSM.State;
using Game.Logic.Battle.HFSM.StateMachine;
using Game.Logic.Character;
using Game.Logic.MScene;
using Game.MFramework.HFSM;
using Game.MFramework.MSystem;
using Game.MFramework.Singleton;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Logic.Battle
{
    public class BattleManager : SingletonMono<BattleManager>
    {
        private BattleService _battleService;
        private BattleStateMachine _battleStateMachine;
        private BattleContext _battleContext;

        [SerializeField] private GameObject battleUnitPrefab;
        /// <summary>
        /// 战斗状态机访问接口（外部系统查询战斗状态用）
        /// </summary>
        public IStateMachine<BattleState, BattleContext> StateMachine => _battleStateMachine;

        /// <summary>
        /// 战斗上下文访问接口
        /// </summary>
        public BattleContext Context => _battleContext;

        private void Start()
        {
            _battleService = new BattleService();
        }

        private void Update()
        {
            _battleStateMachine?.Update(Time.deltaTime);
        }

        /// <summary>
        /// 开始战斗
        /// </summary>
        public void StartBattle(
            List<CharacterRuntimeData> members,
            List<CharacterRuntimeData> enemies,
            EnemyLayoutFormation enemiesFormation,
            AssetReference battleScene,
            TransitionType transitionType,
            string spawnPointId)
        {
            _battleService.StartBattle(
                members,
                enemies,
                enemiesFormation,
                battleScene,
                transitionType,
                spawnPointId,
                OnSceneLoaded);
            GameSystemManager.Instance.EnterSystem(SystemType.Battle);
        }

        /// <summary>
        /// 场景加载完成回调，初始化状态机
        /// </summary>
        private void OnSceneLoaded()
        {
            var payload = _battleService.BattlePendingPayload;
            InitBattleContext(payload);
            InitStateMachine(payload);
        }

        /// <summary>
        /// 初始化战斗上下文
        /// </summary>
        private void InitBattleContext(BattlePendingPayload payload)
        {
            _battleContext = new BattleContext
            {
                Config = new BattleConfig()
            };
            
        }

        /// <summary>
        /// 初始化状态机并注册所有状态
        /// </summary>
        private void InitStateMachine(BattlePendingPayload payload)
        {
            _battleStateMachine = new BattleStateMachine(_battleContext);
            BattleFieldLayout battleFieldLayout = FindAnyObjectByType<BattleFieldLayout>();
            // 注册所有战斗状态
            _battleStateMachine.AddStates(
                new PrepareState(this,payload,battleFieldLayout,battleUnitPrefab),
                new RoundStartState(this),
                new PlayerTurnState(this),
                new EnemyTurnState(this),
                new ExecuteActionState(this),
                new ActionResultState(this),
                new RoundEndState(this),
                new VictoryState(this),
                new DefeatState(this),
                new BattleEndState(this)
            );

            // 设置默认状态为准备阶段
            _battleStateMachine.SetDefaultState(BattleState.Prepare);
            _battleStateMachine.Start();
        }

        /// <summary>
        /// 切换到指定状态
        /// </summary>
        public void ChangeState(BattleState state)
        {
            _battleStateMachine?.ChangeState(state);
        }

        /// <summary>
        /// 发送事件到状态机
        /// </summary>
        public bool SendEvent(string eventName, object args = null)
        {
            return _battleStateMachine?.SendEvent(eventName, args) ?? false;
        }

        /// <summary>
        /// 结束战斗，清理资源
        /// </summary>
        public void EndBattle()
        {
            _battleStateMachine?.Stop();
            _battleContext?.Clear();
        }

        /// <summary>
        /// 获取指定阵营的所有存活实体
        /// </summary>
        public List<BattleEntity> GetAliveEntities(BattleSide side)
        {
            return _battleContext?.GetAliveEntities(side) ?? new List<BattleEntity>();
        }
    }
}
