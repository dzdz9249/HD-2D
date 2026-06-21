using Game.MFramework.Tools;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SerializableDictionary<,>), true)]
public class SerializableDictionaryDrawer : PropertyDrawer
{
    // 布局常量
    private const float HeaderHeight = 22f;
    private const float RowHeight = 20f;
    private const float ButtonWidth = 25f;
    private const float Padding = 4f;
    private const float KeyWidth = 110f;
    private const float LabelWidth = 150f;

    // 样式颜色
    private static readonly Color BorderColor = new(0.3f, 0.3f, 0.3f);
    private static readonly Color HeaderBgColor = new(0.25f, 0.25f, 0.25f);
    private static readonly Color EvenRowColor = new(0.22f, 0.22f, 0.22f);
    private static readonly Color OddRowColor = new(0.18f, 0.18f, 0.18f);
    private static readonly Color DuplicateKeyColor = new(1f, 0f, 0f, 0.3f);

    private SerializedProperty _itemsProp;
    private bool _hasDuplicateKeys;

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        Init(property);
        int count = _itemsProp?.arraySize ?? 0;
        float totalHeight = HeaderHeight + count * RowHeight + Padding * 2;
        if (_hasDuplicateKeys) totalHeight += RowHeight;
        return totalHeight;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        Init(property);
        position = EditorGUI.IndentedRect(position);
        GUI.BeginGroup(position);

        DrawBorder(new Rect(0, 0, position.width, position.height));

        var contentRect = new Rect(Padding, Padding, position.width - Padding * 2, position.height - Padding * 2);

        DrawHeader(contentRect, property, label);
        contentRect.y += HeaderHeight;

        if (_itemsProp.arraySize == 0)
            DrawEmptyHint(contentRect);
        else
            DrawDictionaryRows(contentRect);

        if (_hasDuplicateKeys)
        {
            var errorRect = new Rect(0, contentRect.y + _itemsProp.arraySize * RowHeight, contentRect.width, RowHeight);
            EditorGUI.HelpBox(errorRect, "Duplicate Keys Are Not Allowed!", MessageType.Error);
        }

        GUI.EndGroup();
        EditorGUI.EndProperty();
    }

    private void Init(SerializedProperty property)
    {
        _itemsProp = property.FindPropertyRelative("_items");
        _hasDuplicateKeys = false;
    }

    private void DrawBorder(Rect rect)
    {
        EditorGUI.DrawRect(rect, BorderColor);
        EditorGUI.DrawRect(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), EvenRowColor);
    }

    private void DrawHeader(Rect rect, SerializedProperty property, GUIContent label)
    {
        EditorGUI.DrawRect(new Rect(0, 0, rect.width, HeaderHeight), HeaderBgColor);

        var labelRect = new Rect(4, 0, LabelWidth, HeaderHeight);
        EditorGUI.LabelField(labelRect, label, EditorStyles.boldLabel);

        float rightEdge = rect.width - ButtonWidth - 10;
        var keyTitleRect = new Rect(rightEdge - KeyWidth, 0, KeyWidth, HeaderHeight);
        EditorGUI.LabelField(keyTitleRect, "Key", EditorStyles.centeredGreyMiniLabel);

        var valueTitleRect = new Rect(LabelWidth + 10, 0, keyTitleRect.x - LabelWidth - 15, HeaderHeight);
        EditorGUI.LabelField(valueTitleRect, "Value", EditorStyles.centeredGreyMiniLabel);

        var addBtnRect = new Rect(rect.width - ButtonWidth - 4, 2, ButtonWidth - 2, HeaderHeight - 4);
        if (GUI.Button(addBtnRect, "+", EditorStyles.miniButton))
        {
            _itemsProp.arraySize++;
            property.serializedObject.ApplyModifiedProperties();
        }
    }

    private void DrawEmptyHint(Rect rect)
    {
        var hintRect = new Rect(0, 0, rect.width, RowHeight);
        EditorGUI.LabelField(hintRect, "Empty Dictionary", EditorStyles.centeredGreyMiniLabel);
    }

    private void DrawDictionaryRows(Rect rect)
    {
        float buttonX = rect.width - ButtonWidth;
        float keyX = buttonX - KeyWidth;

        for (int i = 0; i < _itemsProp.arraySize; i++)
        {
            var rowRect = new Rect(0, rect.y + i * RowHeight, rect.width, RowHeight);
            EditorGUI.DrawRect(rowRect, i % 2 == 0 ? EvenRowColor : OddRowColor);

            var pairProp = _itemsProp.GetArrayElementAtIndex(i);
            var keyProp = pairProp.FindPropertyRelative("Key");
            var valueProp = pairProp.FindPropertyRelative("Value");

            // 检测重复键
            bool isDuplicate = CheckDuplicateKey(i, keyProp);
            if (isDuplicate)
            {
                _hasDuplicateKeys = true;
                EditorGUI.DrawRect(new Rect(keyX - 1, rowRect.y, KeyWidth + 2, RowHeight), DuplicateKeyColor);
            }

            // Value输入框
            var valueRect = new Rect(0, rowRect.y + 1, keyX - 4, RowHeight - 2);
            EditorGUI.PropertyField(valueRect, valueProp, GUIContent.none);

            // Key输入框
            var keyRect = new Rect(keyX, rowRect.y + 1, KeyWidth - 2, RowHeight - 2);
            EditorGUI.PropertyField(keyRect, keyProp, GUIContent.none);

            // 删除按钮
            var deleteBtnRect = new Rect(buttonX, rowRect.y + 1, ButtonWidth - 2, RowHeight - 3);
            if (GUI.Button(deleteBtnRect, "-", EditorStyles.miniButton))
            {
                _itemsProp.DeleteArrayElementAtIndex(i);
                break;
            }
        }
    }

    private bool CheckDuplicateKey(int currentIndex, SerializedProperty currentKey)
    {
        for (int i = 0; i < _itemsProp.arraySize; i++)
        {
            if (i == currentIndex) continue;
            var otherKey = _itemsProp.GetArrayElementAtIndex(i).FindPropertyRelative("Key");
            if (SerializedProperty.DataEquals(otherKey, currentKey))
            {
                return true;
            }
        }
        return false;
    }
}