using System.Collections.Generic;
using System.Linq;
using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.Inventory.Data;
using Game.Logic.UI;
using Game.Logic.UI.Panel;
using Game.MFramework.Singleton;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.Logic.Party
{
    public class PartyManager : SingletonMono<PartyManager>
    {
     
        [SerializeField] private Transform followersParent;
        [SerializeField] private GameObject exploreFollowerPrefab;
        
        private List<CharacterRuntimeData> _members = new List<CharacterRuntimeData>();
        public List<CharacterRuntimeData> Members => _members;
        private PartyExploreCtr _partyExploreCtr;

        
        private void LateUpdate()
        {
            _partyExploreCtr?.LateUpdate();
        }

        public void Init(CharacterRuntimeData player,Transform playerTransform)
        {
            Members.Add(player);
            _partyExploreCtr = new PartyExploreCtr(followersParent, exploreFollowerPrefab, playerTransform, Instantiate);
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
    }
}