using Game.MFramework.Attribute;
using UnityEngine;

namespace Game.Logic.Inventory.MScriptableObject
{
    public class ItemDefinitionSO : ScriptableObject
    {
        public int ItemID;
        public string ItemName;
        public ItemType ItemType;
        public Sprite ItemIcon;
        [TextArea]public string ItemDescription;

        public int BuyPrice;
        //出售系数
        public float SellCoefficient;
        public int SellPrice => (int)(BuyPrice * SellCoefficient);

        public bool IsStackable;
        //最大堆叠数量
        [ShowIf("IsStackable",true)]
        public int MaxStack;
        //稀有度
        public int Quality;
        //偷取概率
        public int StealProbability;
        
    }
}