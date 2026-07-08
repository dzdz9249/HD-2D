using System;
using System.Collections.Generic;
using Game.Logic.Battle.Components;
using Game.Logic.Battle.HFSM.Data;
using UnityEngine;

namespace Game.Logic.Battle
{
    public class BattleFieldLayout : MonoBehaviour
    {
        [SerializeField] private Transform initTrans;
        [SerializeField] private Transform playerTopTrans;
        [SerializeField] private Transform playerBottonTrans;
        [SerializeField] private Transform playerActionTrans;
        
        [SerializeField] private Transform enemyTopTrans;
        [SerializeField] private Transform enemyBottonTrans;
        
        
        [SerializeField] private Transform enemyBossTrans;
        [SerializeField] private Transform minorTopTrans;
        [SerializeField] private Transform minorBottonTrans;

        public Vector3 GetPlayerSlotPos(int index,int count)
        {
            return LerpByMidPointRule(playerTopTrans.position, playerBottonTrans.position, index, count);
        }
        
        public Vector3 GetPlayerInitSlotPos()
        {
            return initTrans.position;
        }
        
        public Vector3 GetEnemySlotPos(int index,int count,EnemyLayoutFormation formation)
        {
            switch (formation)
            {
                case EnemyLayoutFormation.Line:
                    return LerpByMidPointRule(enemyTopTrans.position,enemyBottonTrans.position,index, count);
                case EnemyLayoutFormation.BossTriangle:
                    return GetEnemyBossTrianglePos(index, count);
                default:
                    return Vector3.zero;
            }
        }

        private Vector3 GetEnemyBossTrianglePos(int index,int count)
        {
            if (index == 0)
            {
                return enemyBossTrans.position;
            }
            return LerpByMidPointRule(minorTopTrans.position,minorBottonTrans.position,index, count);
        }

        private Vector3 LerpByMidPointRule(Vector3 start, Vector3 end, int index, int count)
        {
            float t = (index + 0.5f) / count;
            return Vector3.Lerp(start, end, t);
        }
        
        
    }
}