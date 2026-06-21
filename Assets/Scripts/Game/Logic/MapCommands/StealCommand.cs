using Game.Logic.Inventory.Events;
using Game.Logic.UI.Events;
using Game.Logic.UI.Panel;
using Game.MFramework.Event;

namespace Game.Logic.MapCommands
{
    public class StealCommand: ICommandBase
    {
        public CommandData CommandData { get; set; }
        
        public bool ExecuteCommand(object interactor)
        {
            SwapItemData swapItemData = interactor as SwapItemData;
            // ItemDefinitionSO itemData = interactor as ItemDefinitionSO;
            EventBus.Push(new SwapRequestEvent(swapItemData, () =>
            {
                EventBus.Push(new StealUIRefreshEvent());
            },SwapType.Steal));
            return true;
        }
    }
}