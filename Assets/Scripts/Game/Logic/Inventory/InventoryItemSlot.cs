using System;
using Game.Logic.Inventory.MScriptableObject;

namespace Game.Logic.Inventory
{
    [Serializable]
    public class InventoryItemSlot
    {
        public ItemDefinitionSO ItemDefinition;
        public int Count;

        public InventoryItemSlot(ItemDefinitionSO itemDefinition, int count)
        {
            ItemDefinition = itemDefinition;
            Count = count;
        }
        
        public bool IsEmpty => Count == 0;
    }
}