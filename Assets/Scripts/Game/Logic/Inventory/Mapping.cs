using System;
using System.Collections.Generic;

namespace Game.Logic.Inventory
{
    public static class Mapping
    {
        private static readonly Dictionary<EquipmentSlotType, (EquipmentType equipType, WeaponType weaponType)> _slotMapping = new()
        {
            { EquipmentSlotType.Sword, (EquipmentType.Weapon, WeaponType.Sword) },
            { EquipmentSlotType.Spear, (EquipmentType.Weapon, WeaponType.Spear) },
            { EquipmentSlotType.Dagger, (EquipmentType.Weapon, WeaponType.Dagger) },
            { EquipmentSlotType.Axe, (EquipmentType.Weapon, WeaponType.Axe) },
            { EquipmentSlotType.Bow, (EquipmentType.Weapon, WeaponType.Bow) },
            { EquipmentSlotType.Staff, (EquipmentType.Weapon, WeaponType.Staff) },
            { EquipmentSlotType.Shield, (EquipmentType.Shield, default) },
            { EquipmentSlotType.Head, (EquipmentType.Head, default) },
            { EquipmentSlotType.Body, (EquipmentType.Body, default) },
            { EquipmentSlotType.Accessory1, (EquipmentType.Accessory, default) },
            { EquipmentSlotType.Accessory2, (EquipmentType.Accessory, default) }
        };

        /// <summary>
        /// 根据装备槽类型获取对应的装备类型和武器子类型
        /// </summary>
        public static (EquipmentType equipType, WeaponType weaponType) GetEquipmentMapping(EquipmentSlotType slotType)
        {
            if (_slotMapping.TryGetValue(slotType, out var result))
            {
                return result;
            }
            throw new ArgumentOutOfRangeException(nameof(slotType), slotType, null);
        }
    }
}