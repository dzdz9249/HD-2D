using UnityEditor;
using UnityEngine;

namespace Game.MFramework.Time.EditorTools
{
    /// <summary>
    /// TimeManager Play 模式下的 Inspector。<br/>
    /// - 显示当前时间 / 流速 / 时段
    /// - 提供「跳过 1h / 3h / 半天 / 1天 / 3天 / 7天」按钮
    /// - 提供「跳到下一时:00」按钮
    /// - 提供「×0 / ×1 / ×2 / ×4 / ×8 / ×16」倍率按钮
    /// </summary>
    [CustomEditor(typeof(TimeManager))]
    public class TimeManagerInspector : Editor
    {
        private int _skipHours = 1;
        private int _skipDays = 1;
        private int _skipToHour = 12;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var tm = (TimeManager)target;
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("进入 Play 模式后可使用时间系统调试按钮。", MessageType.Info);
                return;
            }

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("调试面板 (Play 模式)", EditorStyles.boldLabel);

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.LabelField("当前时间", tm.FormatCurrentFull());
                EditorGUILayout.LabelField("时段", tm.CurrentPhase.ToString());
                EditorGUILayout.LabelField("流速倍率", tm.TimeScale.ToString("F2"));
            }

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("跳过小时", EditorStyles.miniBoldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("+1h")) tm.SkipHours(1);
                if (GUILayout.Button("+3h")) tm.SkipHours(3);
                if (GUILayout.Button("+6h")) tm.SkipHours(6);
                if (GUILayout.Button("+12h")) tm.SkipHours(12);
            }

            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("跳过天", EditorStyles.miniBoldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("+1d")) tm.SkipDays(1);
                if (GUILayout.Button("+3d")) tm.SkipDays(3);
                if (GUILayout.Button("+7d")) tm.SkipDays(7);
                if (GUILayout.Button("+30d")) tm.SkipDays(30);
            }

            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("跳到指定时刻", EditorStyles.miniBoldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                _skipToHour = EditorGUILayout.IntSlider("目标小时", _skipToHour, 0, 23);
                if (GUILayout.Button("跳到当日 hh:00")) tm.SkipToHour(_skipToHour);
                if (GUILayout.Button("跳到次日 hh:00")) tm.SkipToNextDayHour(_skipToHour);
            }

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("流速倍率", EditorStyles.miniBoldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("×0")) tm.SetTimeScale(0f);
                if (GUILayout.Button("×1")) tm.SetTimeScale(1f);
                if (GUILayout.Button("×2")) tm.SetTimeScale(2f);
                if (GUILayout.Button("×4")) tm.SetTimeScale(4f);
                if (GUILayout.Button("×8")) tm.SetTimeScale(8f);
                if (GUILayout.Button("×16")) tm.SetTimeScale(16f);
            }

            EditorGUILayout.Space(2);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("暂停")) tm.Pause();
                if (GUILayout.Button("继续")) tm.StartTime();
                if (GUILayout.Button("打印状态")) tm.LogStatus();
            }

            if (GUI.changed) Repaint();
        }
    }
}
