using Game.Logic.Inventory;
using Game.Logic.MapCommands;
using Game.MFramework.Event;
using UnityEngine.Events;

namespace Game.Logic.UI.Events
{
    public struct ConfirmPopupRequestEvent : IEvent
    {
        public string Message;
        public UnityAction ConfirmAction;
        public UnityAction CancelAction;

        public ConfirmPopupRequestEvent(string meesage,UnityAction confirmAction)
        {
            Message = meesage;
            ConfirmAction = confirmAction;
            CancelAction = null;
        }
        
        public ConfirmPopupRequestEvent(string meesage,UnityAction confirmAction,UnityAction cancelAction)
        {
            Message = meesage;
            ConfirmAction = confirmAction;
            CancelAction = cancelAction;
        }
    }
    
    public struct InquireRequestEvent : IEvent
    {
        public readonly ICommandBase Command;
        
        public InquireRequestEvent(ICommandBase cmd)
        {
            Command = cmd;
         
        }
    }
    
    public struct RecruitUIRequestEvent : IEvent
    {
        public readonly ICommandBase Command;
        
        public RecruitUIRequestEvent(ICommandBase cmd)
        {
            Command = cmd;
         
        }
    }
    
    public struct StealUIRequestEvent : IEvent
    {
        public readonly ICommandBase Command;
        
        public StealUIRequestEvent(ICommandBase cmd)
        {
            Command = cmd;
         
        }
    }
    
    public struct StealUIRefreshEvent : IEvent
    {
        
    }
    
    public struct TipsPopupRequestEvent : IEvent
    {
        public string Message;
        public UnityAction ConfirmDone;

        public TipsPopupRequestEvent(string message,UnityAction confirmDone)
        {
            Message = message;
            ConfirmDone = confirmDone;
        }
    }
    public struct ShopUIRequestEvent : IEvent
    {
        public InventoryData ShopInventory;

        public ShopUIRequestEvent(InventoryData shopInventory)
        {
            ShopInventory = shopInventory;
        }
    }
}