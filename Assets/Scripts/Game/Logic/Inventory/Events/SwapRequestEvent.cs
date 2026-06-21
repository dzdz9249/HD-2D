using Game.Logic.UI.Panel;
using Game.MFramework.Event;
using UnityEngine.Events;

namespace Game.Logic.Inventory.Events
{
    public struct SwapRequestEvent : IEvent
    {
        public SwapItemData SwapItemData;
        public UnityAction SwapDone;
        public SwapType SwapType;
        public ShopAction ShopSwapAction;
        public SwapRequestEvent(SwapItemData swapItemData,UnityAction swapDone,SwapType swapType)
        {
            SwapItemData = swapItemData;
            SwapDone = swapDone;
            SwapType =  swapType;
            ShopSwapAction = ShopAction.None;
        }
        
        public SwapRequestEvent(SwapItemData swapItemData, UnityAction swapDone, SwapType swapType, ShopAction shopSwapAction)
        {
            SwapItemData = swapItemData;
            SwapDone = swapDone;
            SwapType = swapType;
            ShopSwapAction = shopSwapAction;
        }
    }
}