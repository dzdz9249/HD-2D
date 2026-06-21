using Game.Logic.Character;
using Game.MFramework.Attribute;
using UnityEngine;

namespace Game.Logic.Inventory.MScriptableObject
{
    [CreateAssetMenu(menuName = "MyGame/Inventory/EquipItem")]
    public class EquipItemSO : ItemDefinitionSO
    {
        public EquipmentType EquipmentType;
        [ShowIf("EquipmentType", EquipmentType.Weapon)]
        public WeaponType WeaponType;
        public PropertyBlock PropertyBlock;
        
        
    }
}