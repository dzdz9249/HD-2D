using System;
using System.Collections.Generic;
using Game.Logic.UI.Events;
using Game.MFramework.Event;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Logic.MapCommands
{
    public class InquireCommand :MonoBehaviour, ICommandBase
    {
       [SerializeField] private List<InquireCommandData> InquireCommands = new List<InquireCommandData>();
       [SerializeField] private CommandData _commandData; 
       public CommandData CommandData => _commandData;
       private string _uiName = "InquirePanel";
       
       public int GetRandomCommandIndex() => Random.Range(0, InquireCommands.Count);

       public bool TryGetInquireCommand(int index, out InquireCommandData inquireCommand)
       {
           if (index >= 0 && index < InquireCommands.Count)
           {
               inquireCommand = InquireCommands[index];
               return true;
           }

           inquireCommand = null;
           return false;
       }
       
       public bool ExecuteCommand(object interactor)
       {
           EventBus.Push(new InquireRequestEvent(this));
           return true;
       }
       
    }

    [Serializable]
    public class InquireCommandData
    {
        [Header("标题")] public string title;
        [Header("人物名称")] public string personName;
        [Header("详细信息")] public string content;
        [Header("头像")] public Sprite portrait;
    }
}