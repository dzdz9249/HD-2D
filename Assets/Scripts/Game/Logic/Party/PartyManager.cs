using System;
using System.Collections.Generic;
using System.Linq;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.Inventory.Data;
using Game.Logic.MScene;
using Game.Logic.MScene.Events;
using Game.Logic.UI;
using Game.Logic.UI.Panel;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using Unity.VisualScripting;
using UnityEngine;
using EventBus = Game.MFramework.Event.EventBus;

namespace Game.Logic.Party
{
    public class PartyManager : SingletonMono<PartyManager> , IEventReceiver<SceneLoadWillChangeEvent>
    {
     
        // [SerializeField] private Transform followersParent;
        [SerializeField] private GameObject exploreFollowerPrefab;
        
        private List<CharacterRuntimeData> _members = new List<CharacterRuntimeData>();
        public List<CharacterRuntimeData> Members => _members;
        private PartyExploreCtr _partyExploreCtr;
        private bool isRunning;
        
        private void LateUpdate()
        {
            if (isRunning)
            {
                _partyExploreCtr?.LateUpdate();
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<SceneLoadWillChangeEvent>(this);
        }

        private void OnDisable()
        {
            EventBus.UnSubscribe<SceneLoadWillChangeEvent>(this);
        }

        public void Init(CharacterRuntimeData player,Transform playerTransform)
        {
            isRunning = true;
            GameObject followerSpawn = GameObject.FindWithTag("FollowerSpawn");
            Members.Add(player);
            _partyExploreCtr = new PartyExploreCtr(followerSpawn.transform, exploreFollowerPrefab, playerTransform, Instantiate);
        }

        private void AddMember(CharacterRuntimeData member)
        {
            Members.Add(member);
            _partyExploreCtr.AddFollower(member.CharacterDef);
        }

        public CharacterRuntimeData GetMemberById(string memberId)
        {
            return Members.FirstOrDefault(member => member.CharacterDef.ID == memberId);
        }

        public void RecruitCommand(CharacterRuntimeData member)
        {
            TransitionManager.Instance.DefaultTransition(0.5f, 0.5f, () => { AddMember(member); }, null);
        }


        public List<CharacterProfession> GetPartyAllProfession()
        {
            List<CharacterProfession> professions = new List<CharacterProfession>();
            foreach (CharacterRuntimeData member in Members)
            {
                ProfessionDefSO professionDefSo = member.CharacterDef as ProfessionDefSO;
                professions.Add(professionDefSo.Profession);
            }

            return professions;
        }


        // private void RefreshExploreMembers()
        // {
        //     List<CharacterDefSO> defs = new List<CharacterDefSO>();
        //     foreach (CharacterRuntimeData member in Members)
        //     {
        //         defs.Add(member.CharacterDef);
        //     }
        //     _partyExploreCtr.UpdateFollowers(defs);
        // }
        public void OnEvent(SceneLoadWillChangeEvent evt)
        {
            if (evt.TargetGameMode == GameModeEnum.Explore)
            {
                isRunning = true;
            }
            else
            {
                isRunning = false;
            }
            Debug.Log($"0622 SceneLoadCompleteEvent evt.TargetGameMode = {evt.TargetGameMode} , isRunning =  {isRunning}");
        }
    }
}