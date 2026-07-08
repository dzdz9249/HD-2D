using System.Collections;
using System.Threading;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using UnityEngine;

namespace Game.Logic.Battle.Components
{
    /// <summary>
    /// 战斗实体，表示战场上的一个单位
    /// </summary>
    public class BattleEntity
    {
        // 使用原子操作保证线程安全
        private static int _nextInstanceId = 1;

        public int InstanceId { get; }
        public CharacterRuntimeData RuntimeData { get; }
        public CharacterDefSO CharacterDef => RuntimeData.CharacterDef;
        public BattleSide Side { get; }
        public Vector3 SpawnPosition { get; set; }
        public Vector3 TargetPosition { get; set; }
        public BattleUnit View { get; set; }

        /// <summary>当前HP / 最大HP</summary>
        public (int current, int max) Hp => (RuntimeData.CurrentHp, RuntimeData.MaxHp);

        /// <summary>是否存活</summary>
        public bool IsAlive => RuntimeData.CurrentHp > 0;

        /// <summary>是否可以行动</summary>
        public bool CanAct => IsAlive && !IsStunned;

        /// <summary>是否处于眩晕状态</summary>
        public bool IsStunned { get; set; }

        public BattleEntity(CharacterRuntimeData runtimeData, BattleSide side, Vector3 spawnPosition,Vector3 targetPosition)
        {
            // Interlocked.Increment 是原子操作，保证线程安全
            InstanceId = Interlocked.Increment(ref _nextInstanceId);
            RuntimeData = runtimeData;
            Side = side;
            SpawnPosition = spawnPosition;
            TargetPosition = targetPosition;
            IsStunned = false;
        }

        /// <summary>
        /// 重置实例ID计数器（仅在需要完全重置时调用，如场景切换）
        /// </summary>
        public static void ResetInstanceIdCounter()
        {
            Interlocked.Exchange(ref _nextInstanceId, 1);
        }

        /// <summary>
        /// 受到伤害
        /// </summary>
        /// <param name="damage">伤害值（已计算防御）</param>
        /// <returns>是否死亡</returns>
        public bool TakeDamage(int damage)
        {
            RuntimeData.CurrentHp = Mathf.Max(0, RuntimeData.CurrentHp - damage);
            return !IsAlive;
        }

        /// <summary>
        /// 治疗
        /// </summary>
        /// <param name="heal">治疗量</param>
        public void Heal(int heal)
        {
            RuntimeData.CurrentHp = Mathf.Min(RuntimeData.MaxHp, RuntimeData.CurrentHp + heal);
        }

        public IEnumerator Entrance()
        {
           yield return MoveTo(TargetPosition);
        }

        public IEnumerator MoveTo(Vector3 targetPos,float duration = 0.5f)
        {
            View.Animator.SetBool("isMoving", true);
            
            Vector3 startPos = View.transform.position;
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                float t = elapsedTime / duration;
                View.transform.position = Vector3.Lerp(startPos, targetPos, t);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            View.transform.position = targetPos;
            View.Animator.SetBool("isMoving", false);
        }
    }
}
