using Game.Logic.Character;
using Game.Logic.Character.MScriptableObject;
using Game.Logic.UI.Events;
using Game.MFramework.Event;
using UnityEngine;

namespace Game.Logic.MapCommands
{
    //TODO:命令不该继承MonoBehaviour 不应该依赖框架 需要做一个类去包装Command
    public class RecruitUICommand: MonoBehaviour,ICommandBase
    {
        [SerializeField] private CommandData _commandData; 
        public CommandData CommandData => _commandData;
        public CharacterDefSO CharacterData { get; private set; }
        public RecruitCommand RecruitCommand { get; private set; }

        private void Awake()
        {
            CharacterIdentity characterIdentity = GetComponent<CharacterIdentity>();
            CharacterData = characterIdentity.CharacterDefSO;
            RecruitCommand = new RecruitCommand();
        }
        
        public bool ExecuteCommand(object interactor)
        {
            EventBus.Push(new RecruitUIRequestEvent(this));
            return true;
        }
        
    }
}