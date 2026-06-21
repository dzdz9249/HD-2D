using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.Interactor;
using Game.Logic.Party;
using Game.MFramework.Event;
using UnityEngine;

namespace Game.Logic.MapCommands
{
    public class RecruitCommand : ICommandBase
    {
        public CommandData CommandData { get; set; }
        
        public bool ExecuteCommand(object interactor)
        {
            RecruitCommandData data = (RecruitCommandData)interactor;
            NpcManager.Instance.RemoveNpcById(data.CharacterDefSo.ID);
            PartyManager.Instance.RecruitCommand(new CharacterRuntimeData(data.CharacterDefSo));
            //TODO:通知一个人物管理模块 隐藏某个人
            data.HideGameObject.SetActive(false);
            EventBus.Push(new InteractorRefreshData());
            return true;
        }
        
    }
    public struct RecruitCommandData
    {
        public CharacterDefSO CharacterDefSo;
        public GameObject HideGameObject;

        public RecruitCommandData(CharacterDefSO characterDefSo, GameObject hideGameObject)
        {
            CharacterDefSo = characterDefSo;
            HideGameObject = hideGameObject;
        }
    }
}