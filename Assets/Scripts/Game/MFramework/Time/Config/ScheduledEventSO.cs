using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.MFramework.Time.Config
{
    /// <summary>
    /// 一个“指定日期具体到 xx 时触发”的事件定义。<br/>
    /// 业务方创建此 SO 资产并填入 <see cref="TimeManager"/> 即可被调度。<br/>
    /// 触发后通过 <see cref="Game.MFramework.Time.Event.ScheduledEventTriggeredEvent"/> 派发。
    /// </summary>
    [CreateAssetMenu(menuName = "MyGame/Time/ScheduledEvent", fileName = "ScheduledEvent")]
    public class ScheduledEventSO : ScriptableObject
    {
        [Tooltip("事件唯一 id（留空则使用 asset 名）。用于 EventBus 区分 + 重复触发后跳过相同 id。")]
        public string eventId;

        [Header("触发时刻")]
        [Tooltip("使用绝对触发日期+时刻；优先级高于 Repeat 模式下的相对计算。")]
        public bool useAbsoluteTime = true;
        [Tooltip("触发日期。Repeat=Daily/Monthly/Yearly 时 Month/Day/Hour 可空（按规则只使用对应字段）。")]
        public int triggerYear = 1;
        [Range(0, 12)] public int triggerMonth = 1;
        [Range(0, 31)] public int triggerDay = 1;
        [Range(0, 23)] public int triggerHour = 12;
        [Range(0, 59)] public int triggerMinute = 0;

        [Header("重复规则")]
        public ScheduledEventRepeatMode repeat = ScheduledEventRepeatMode.Once;

        [Header("其他")]
        [Tooltip("触发后从调度表中移除。重复模式下，false 时仅一次性消费当前匹配项，下次仍可再次匹配。")]
        public bool consumeAfterFire = true;

        [Tooltip("可选描述，方便策划/编辑查阅。")]
        [TextArea] public string description;

        /// <summary>获取此 SO 资产实例对应的稳定 id。</summary>
        public string GetId()
        {
            if (!string.IsNullOrWhiteSpace(eventId)) return eventId;
            return name;
        }

        /// <summary>根据当前时间，计算下一次应当触发的绝对 GameTime（如果已经过期则返回 null）。</summary>
        public GameTime? ComputeNextFireTime(GameTime now, TimeConfigSO cfg)
        {
            int dpm = cfg != null ? cfg.daysPerMonth : Constant.DefaultDaysPerMonth;
            int mpy = cfg != null ? cfg.monthsPerYear : Constant.DefaultMonthsPerYear;
            int dpw = cfg != null ? cfg.daysPerWeek : Constant.DefaultDaysPerWeek;

            switch (repeat)
            {
                case ScheduledEventRepeatMode.Once:
                {
                    var t = new GameTime(
                        Mathf.Max(1, triggerYear),
                        Mathf.Clamp(triggerMonth, 1, mpy),
                        Mathf.Clamp(triggerDay, 1, dpm),
                        Mathf.Clamp(triggerHour, 0, 23),
                        Mathf.Clamp(triggerMinute, 0, 59),
                        0);
                    return t > now ? t : (GameTime?)null;
                }
                case ScheduledEventRepeatMode.Daily:
                {
                    var t = new GameTime(
                        now.Year, now.Month, now.Day,
                        Mathf.Clamp(triggerHour, 0, 23),
                        Mathf.Clamp(triggerMinute, 0, 59),
                        0);
                    if (t <= now) t = t.AddDays(1, dpm, mpy);
                    return t;
                }
                case ScheduledEventRepeatMode.Weekly:
                {
                    // 把 “第几天” 理解为 “weekDay”（0=每周第1天）。
                    int target = ((Mathf.Clamp(triggerDay, 1, dpw) - 1) % dpw + dpw) % dpw;
                    int today = ((now.Day - 1) % dpw + dpw) % dpw;
                    int delta = (target - today + dpw) % dpw;
                    if (delta == 0)
                    {
                        // 当天：看 hour/minute 是否还没到
                        var todayT = new GameTime(now.Year, now.Month, now.Day,
                            Mathf.Clamp(triggerHour, 0, 23),
                            Mathf.Clamp(triggerMinute, 0, 59), 0);
                        if (todayT <= now) delta = dpw;
                    }
                    var t = new GameTime(now.Year, now.Month, now.Day,
                        Mathf.Clamp(triggerHour, 0, 23),
                        Mathf.Clamp(triggerMinute, 0, 59), 0)
                        .AddDays(delta, dpm, mpy);
                    return t;
                }
                case ScheduledEventRepeatMode.Monthly:
                {
                    int day = Mathf.Clamp(triggerDay, 1, dpm);
                    int h = Mathf.Clamp(triggerHour, 0, 23);
                    int mi = Mathf.Clamp(triggerMinute, 0, 59);
                    var candidate = new GameTime(now.Year, now.Month, day, h, mi, 0);
                    if (candidate <= now) candidate = candidate.AddDays(dpm, dpm, mpy);
                    return candidate;
                }
                case ScheduledEventRepeatMode.Yearly:
                {
                    int mo = Mathf.Clamp(triggerMonth, 1, mpy);
                    int day = Mathf.Clamp(triggerDay, 1, dpm);
                    int h = Mathf.Clamp(triggerHour, 0, 23);
                    int mi = Mathf.Clamp(triggerMinute, 0, 59);
                    var candidate = new GameTime(now.Year, mo, day, h, mi, 0);
                    if (candidate <= now) candidate = new GameTime(now.Year + 1, mo, day, h, mi, 0);
                    return candidate;
                }
            }
            return null;
        }
    }

    /// <summary>
    /// 用于在业务代码中直接注册一条“运行时”计划事件（无需创建 SO 资产）。
    /// </summary>
    public class RuntimeScheduledEvent
    {
        public string Id;
        public ScheduledEventRepeatMode Repeat;
        public int Year, Month, Day, Hour, Minute;
        public Action<RuntimeScheduledEvent, GameTime> OnTrigger;
        public bool ConsumeAfterFire = true;
        public string Description;
        public DateTime CreatedAtUtc = DateTime.UtcNow;
    }
}
