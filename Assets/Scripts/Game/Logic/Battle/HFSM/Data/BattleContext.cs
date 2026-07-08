using System;
using System.Collections.Generic;
using Game.Logic.Battle.Components;
using Game.Logic.Character;
using Game.MFramework.HFSM;

namespace Game.Logic.Battle.HFSM.Data
{
    /// <summary>
    /// 战斗状态机上下文，存储战斗全流程共享数据
    /// 所有 BattleState 都通过此上下文访问战斗数据
    /// </summary>
    public class BattleContext : IStateContext
    {
        /// <summary>玩家方战斗实体列表</summary>
        public List<BattleEntity> PlayerEntities { get; } = new();
        
        /// <summary>敌方战斗实体列表</summary>
        public List<BattleEntity> EnemyEntities { get; } = new();
        
        /// <summary>敌方阵型</summary>
        public EnemyLayoutFormation EnemiesFormation;
        
        /// <summary>当前回合数</summary>
        public int CurrentRound { get; set; }
        
        /// <summary>战斗结果</summary>
        public BattleResult Result { get; set; } = BattleResult.None;
        
        /// <summary>战斗配置数据</summary>
        public BattleConfig Config { get; set; }
        
        /// <summary>当前等待操作的实体（行动者）</summary>
        public BattleEntity CurrentActor { get; set; }
        
        /// <summary>当前选中的目标实体</summary>
        public BattleEntity CurrentTarget { get; set; }
        
        /// <summary>操作历史记录</summary>
        public List<BattleOperation> OperationHistory { get; } = new();

        /// <summary>
        /// 清除所有战斗数据，准备进入下一场战斗
        /// </summary>
        public void Clear()
        {
            PlayerEntities.Clear();
            EnemyEntities.Clear();
            CurrentRound = 0;
            Result = BattleResult.None;
            CurrentActor = null;
            CurrentTarget = null;
            OperationHistory.Clear();
        }

        /// <summary>
        /// 获取指定阵营的所有存活实体
        /// </summary>
        public List<BattleEntity> GetAliveEntities(BattleSide side)
        {
            var entities = side == BattleSide.Player ? PlayerEntities : EnemyEntities;
            var result = new List<BattleEntity>();
            foreach (var entity in entities)
            {
                if (entity.IsAlive)
                    result.Add(entity);
            }
            return result;
        }

        /// <summary>
        /// 检查战斗是否结束
        /// </summary>
        public bool IsBattleOver()
        {
            return GetAliveEntities(BattleSide.Player).Count == 0 || 
                   GetAliveEntities(BattleSide.Enemy).Count == 0;
        }
    }

    /// <summary>
    /// 战斗结果枚举
    /// </summary>
    public enum BattleResult
    {
        None,
        Victory,    // 胜利
        Defeat,     // 失败
        Draw,       // 平局
        FleeSuccess,    // 逃跑成功
        FleeFail         // 逃跑失败
    }

    /// <summary>
    /// 战斗配置数据
    /// </summary>
    [Serializable]
    public class BattleConfig
    {
        public int MaxRound = 99;
        public bool AllowFlee = true;
        public int FleeBaseChance = 50;
    }

    /// <summary>
    /// 战斗操作记录
    /// </summary>
    public class BattleOperation
    {
        public int Round;
        public BattleEntity Actor;
        public BattleEntity Target;
        public BattleOperationType Type;
        public object Data;
    }

    /// <summary>
    /// 战斗操作类型
    /// </summary>
    public enum BattleOperationType
    {
        None,
        Attack,
        Skill,
        Item,
        Flee
    }
}
