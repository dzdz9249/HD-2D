using UnityEngine;
namespace Game.MFramework.Attribute
{
    /// <summary>
    /// 标记字段：当指定条件满足时，才在 Inspector 中显示
    /// </summary>
    public class ShowIfAttribute : PropertyAttribute
    {
        /// <summary>
        /// 条件字段的名称（如 "EquipmentType"）
        /// </summary>
        public string ConditionFieldName;

        /// <summary>
        /// 条件字段需要匹配的值（如 EquipmentType.Weapon）
        /// </summary>
        public object CompareValue;

        public ShowIfAttribute(string conditionFieldName, object compareValue)
        {
            ConditionFieldName = conditionFieldName;
            CompareValue = compareValue;
        }
    }
}