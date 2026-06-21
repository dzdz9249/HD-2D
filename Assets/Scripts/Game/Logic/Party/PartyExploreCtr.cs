using System;
using System.Collections.Generic;
using Game.Logic.Character.MScriptableObject;
using Game.MFramework.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Logic.Party
{
    public class PartyExploreCtr
    {
        private Transform followersParent;
        private GameObject exploreFollowerPrefab;
        private Transform playerTransform;

        private Func<GameObject, Vector3, Quaternion, Transform, GameObject> InstantiateObj;

        private List<ExploreFollower> _exploreFollowers = new List<ExploreFollower>();

        //自己写的环形缓存用来性能上优化 Queue无法随机访问数据 list头插入或头删除高频调用性能消耗大
        private IndexableQueue<Vector3> _trail = new IndexableQueue<Vector3>(Constant.NeedRecordTrailCount + 1);

        public PartyExploreCtr(Transform followersParent, GameObject exploreFollowerPrefab, Transform playerTransform,
            Func<GameObject, Vector3, Quaternion, Transform, GameObject> instantiateObj)
        {
            this.followersParent = followersParent;
            this.exploreFollowerPrefab = exploreFollowerPrefab;
            this.playerTransform = playerTransform;
            InstantiateObj = instantiateObj;
        }

        public void LateUpdate()
        {
            UpdateLeaderTrail();
            UpdateFollowerPosition();
        }

        public void AddFollower(CharacterDefSO partyMember)
        {
            int currentIndex = _exploreFollowers.Count;
            var pos = GetFollowersPosition(playerTransform.position, currentIndex);
            GameObject obj = InstantiateObj(exploreFollowerPrefab, pos, Quaternion.identity, followersParent);
            ExploreFollower follower = obj.GetComponent<ExploreFollower>();
            follower.Setup(partyMember);

            //贴到玩家身上
            //follower.SnapTo(GetFollowersPosition(playerTransform.position,currentIndex));
            _exploreFollowers.Add(follower);
        }

        private Vector3 GetFollowersPosition(Vector3 followerPos, int index)
        {
            //需要留一个玩家的位置所以index + 1
            followerPos.z = Constant.PartyMemberZOffset * (index + 1);

            return followerPos;
        }

        //记录玩家行走过的位置
        private void UpdateLeaderTrail()
        {
            Vector3 leaderPos = playerTransform.position;
            if (_trail.Count == 0)
            {
                _trail.Enqueue(leaderPos);
                return;
            }

            float distance = Vector3.Distance(leaderPos, _trail[^1]);
            if (distance > Constant.NeedRecordMaxDistance)
            {
                //_trail.Add(leaderPos);
                _trail.Enqueue(leaderPos);
                if (_trail.Count > Constant.NeedRecordTrailCount)
                {
                    _trail.Dequeue();
                    //_trail.RemoveAt(0);
                }
            }
        }

        private Vector3 GetPointAtDistance(float distanceFormLeader)
        {
            if (_trail.Count == 0) return playerTransform.position;
            //累计距离
            float accumulated = 0f;
            //最新的轨迹是在_trail末尾存放 所以直接去找最新的位置
            for (int i = _trail.Count - 1; i > 0; i--)
            {
                Vector3 a = _trail[i];
                Vector3 b = _trail[i - 1];
                float distance = Vector3.Distance(a, b);

                //如果累计距离 + 当前线段距离 大于等于 目标距离

                if (accumulated + distance >= distanceFormLeader)
                {
                    //true 表示目标点就在 a 和 b 这一段线段上

                    //计算目标点在线段 a-b 上的比例 c
                    float c = (distanceFormLeader - accumulated) / distance;
                    //用 Lerp 插值，返回线段上对应的点
                    return Vector3.Lerp(a, b, c);
                }

                accumulated += distance;
            }

            //如果所有线段长度之和小于目标距离,返回路径最后一个点
            return _trail[0];
        }

        private void UpdateFollowerPosition()
        {
            for (int i = 0; i < _exploreFollowers.Count; i++)
            {
                var follower = _exploreFollowers[i];
                float targetDistance = Constant.FollowerDistance * (i + 1);
                Vector3 targetPos = GetPointAtDistance(targetDistance);
                follower.MoveTo(targetPos, Constant.FollowSpeed);
            }
        }

        // private void RebuildTrailAndSnapFollowers()
        // {
        //     _trail.Clear();
        //
        //     for (int i = 0; i < _exploreFollowers.Count; i++)
        //     {
        //         _exploreFollowers[i].SnapTo(GetFollowersPosition(playerTransform.position,i));
        //     }
        //     UpdateLeaderTrail();
        // }
    }
}