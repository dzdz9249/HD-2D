using System;
using UnityEngine;

namespace Game.Logic.Inventory.MScriptableObject
{
    [CreateAssetMenu(menuName = "MyGame/Inventory/ItemCommonIconBindSO")]
    public class ItemCommonIconBindSO : ScriptableObject
    {
        public ItemCommonIconEntry[] ItemCommonIconEntries;

        public Sprite GetItemCommonIconSprite(ItemCommonIconKey iconKey)
        {
            foreach (var key in ItemCommonIconEntries)
            {
                if (key.CommonIconKey == iconKey)
                {
                    return key.Icon;
                }
            }

            return null;
        }
    }
    
    [Serializable]
    public class ItemCommonIconEntry
    {
        public ItemCommonIconKey CommonIconKey;
        public Sprite Icon;
    }
}