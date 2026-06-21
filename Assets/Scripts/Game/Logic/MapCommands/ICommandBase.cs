using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Logic.MapCommands
{
    public interface ICommandBase
    {
        public CommandData CommandData { get; }

        public bool CanShow(object interactor)
        {
            return IsMatchProfession(interactor);
        }

        public bool ExecuteCommand(object interactor);
        
        protected bool IsMatchProfession(object interactor)
        {
            if (CommandData.beAllowProfession == CharacterProfession.Any)
            {
                return true;
            }

            List<CharacterProfession> professions = interactor as List<CharacterProfession>;
            foreach (var profession in professions)
            {
                if (profession == CommandData.beAllowProfession) return true;
            }

            return false;
        }
    }
    
    [System.Serializable]
    public struct CommandData
    {
        [FormerlySerializedAs("BeAllowProfession")] [Header("允许交互的职业")]
        public CharacterProfession  beAllowProfession;
        [FormerlySerializedAs("DisplayName")] [Header("显示名称")]
        public string displayName;
        [FormerlySerializedAs("Icon")] [Header("图标")]
        public Sprite icon;
        [FormerlySerializedAs("Order")] [Header("排序")]
        public int order;
    }
}