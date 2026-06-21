using UnityEditor;
using UnityEngine;

namespace Game.MFramework.Attribute
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfPropertyDrawer : PropertyDrawer
    {
        // 控制字段的高度：不显示时高度为 0，避免占用空间
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return ShouldShow(property) ? EditorGUI.GetPropertyHeight(property, label, true) : 0;
        }

        // 绘制逻辑：条件满足时才绘制字段
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (ShouldShow(property))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        // 判断是否满足显示条件
        private bool ShouldShow(SerializedProperty property)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;
            SerializedProperty conditionProp = property.serializedObject.FindProperty(showIf.ConditionFieldName);

            if (conditionProp == null)
            {
                Debug.LogError($"[ShowIf] 找不到条件字段：{showIf.ConditionFieldName}");
                return true;
            }

            // 支持枚举和 bool 类型的条件（可根据需求扩展）
            if (conditionProp.propertyType == SerializedPropertyType.Enum)
            {
                return conditionProp.enumValueIndex == (int)showIf.CompareValue;
            }
            if (conditionProp.propertyType == SerializedPropertyType.Boolean)
            {
                return conditionProp.boolValue == (bool)showIf.CompareValue;
            }

            // 其他类型默认显示，可自行扩展（如 int、float 等）
            return true;
        }
    }
}
