using System.Collections.Generic;
using UnityEngine;

namespace Game.MFramework.Time.Config
{
    /// <summary>
    /// 时间系统全局配置（ScriptableObject）。<br/>
    /// - 现实 ↔ 游戏 流速比例
    /// - 时段划分阈值
    /// - 日历结构（每月天数 / 每年月数 / 每周天数）
    /// - 默认起始时间
    /// </summary>
    [CreateAssetMenu(menuName = "MyGame/Time/TimeConfig", fileName = "TimeConfig")]
    public class TimeConfigSO : ScriptableObject
    {
        [Header("流速")]
        [Tooltip("1 现实秒 = 多少游戏小时（=3600 游戏秒）。默认 1。")]
        public float realSecondsPerGameHour = Constant.DefaultRealSecondsPerGameHour;

        [Tooltip("默认流速倍率。可在运行时通过 TimeManager.SetTimeScale 调整。")]
        public float defaultTimeScale = Constant.DefaultTimeScale;

        [Header("日历")]
        [Min(1)] public int daysPerMonth = Constant.DefaultDaysPerMonth;
        [Min(1)] public int monthsPerYear = Constant.DefaultMonthsPerYear;
        [Min(1)] public int daysPerWeek = Constant.DefaultDaysPerWeek;

        [Header("起始时间")]
        public int startYear = 1;
        [Range(1, 12)] public int startMonth = 1;
        [Range(1, 31)] public int startDay = 1;
        [Range(0, 23)] public int startHour = 8;
        [Range(0, 59)] public int startMinute = 0;
        [Range(0, 59)] public int startSecond = 0;

        [Header("时段划分（可自定义）")]
        [Tooltip("从指定小时开始属于该时段；范围为 [StartHour, StartHour+Length)（跨天可设 StartHour+Length>24）。")]
        public List<DayPhaseRange> dayPhaseRanges = new()
        {
            new() { phase = TimeOfDay.Dawn,      startHour = 5,  lengthHours = 2 },
            new() { phase = TimeOfDay.Morning,   startHour = 7,  lengthHours = 5 },
            new() { phase = TimeOfDay.Noon,      startHour = 12, lengthHours = 1 },
            new() { phase = TimeOfDay.Afternoon, startHour = 13, lengthHours = 4 },
            new() { phase = TimeOfDay.Evening,   startHour = 17, lengthHours = 2 },
            new() { phase = TimeOfDay.Night,     startHour = 19, lengthHours = 10 },
        };

        /// <summary>把当前时间映射到 TimeOfDay。如未匹配则返回 Night。</summary>
        public TimeOfDay GetTimeOfDay(int hour)
        {
            if (dayPhaseRanges == null || dayPhaseRanges.Count == 0)
                return DefaultByHour(hour);
            foreach (var p in dayPhaseRanges)
            {
                int start = ((p.startHour % 24) + 24) % 24;
                int len = Mathf.Max(1, p.lengthHours);
                int end = start + len; // 允许跨天
                int h24 = hour;
                if (start <= h24 && h24 < end && end <= 24) return p.phase;
                // 跨天段
                if (end > 24 && (h24 >= start || h24 < (end % 24))) return p.phase;
            }
            return TimeOfDay.Night;
        }

        private static TimeOfDay DefaultByHour(int h)
        {
            if (h >= 5 && h < 7) return TimeOfDay.Dawn;
            if (h >= 7 && h < 12) return TimeOfDay.Morning;
            if (h >= 12 && h < 13) return TimeOfDay.Noon;
            if (h >= 13 && h < 17) return TimeOfDay.Afternoon;
            if (h >= 17 && h < 19) return TimeOfDay.Evening;
            return TimeOfDay.Night;
        }

        /// <summary>生成起始 GameTime。</summary>
        public GameTime BuildStartTime()
        {
            int m = Mathf.Clamp(startMonth, 1, monthsPerYear);
            int d = Mathf.Clamp(startDay, 1, daysPerMonth);
            int h = Mathf.Clamp(startHour, 0, 23);
            int mi = Mathf.Clamp(startMinute, 0, 59);
            int s = Mathf.Clamp(startSecond, 0, 59);
            return new GameTime(startYear, m, d, h, mi, s);
        }
    }

    [System.Serializable]
    public struct DayPhaseRange
    {
        public TimeOfDay phase;
        [Range(0, 23)] public int startHour;
        [Min(1)] public int lengthHours;
    }
}
