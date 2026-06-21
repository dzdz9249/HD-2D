using UnityEngine;

namespace Game.Logic.Inventory.MScriptableObject
{
    [CreateAssetMenu(menuName = "MyGame/Inventory/MedicineItemSO")]
    public class MedicineItemSO  : ConsumableItemSO
    {
        [Min(0)] public int RestoreHpAmount;
        [Min(0)] public int RestoreSpAmount;

        private void Awake()
        { 
            ItemType = ItemType.Consumable;
        }
    }
}