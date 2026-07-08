using Game.MFramework.Event;
using Game.MFramework.Time.Config;

namespace Game.MFramework.Time.Event
{
    /// <summary>
    /// 通用时间变化事件基类，所有子类都提供旧/新 GameTime。
    /// </summary>
    public abstract class TimeChangeEventBase : IEvent
    {
        public GameTime OldTime { get; }
        public GameTime NewTime { get; }
        public TimeOfDay OldPhase { get; }
        public TimeOfDay NewPhase { get; }

        protected TimeChangeEventBase(GameTime oldTime, GameTime newTime, TimeOfDay oldPhase, TimeOfDay newPhase)
        {
            OldTime = oldTime;
            NewTime = newTime;
            OldPhase = oldPhase;
            NewPhase = newPhase;
        }
    }

    /// <summary>每秒钟（每游戏秒）触发。</summary>
    public class SecondTickEvent : TimeChangeEventBase
    {
        public SecondTickEvent(GameTime oldTime, GameTime newTime, TimeOfDay oldPhase, TimeOfDay newPhase)
            : base(oldTime, newTime, oldPhase, newPhase) { }
    }

    /// <summary>每整点触发（分钟和秒归零时）。</summary>
    public class HourChangedEvent : TimeChangeEventBase
    {
        public HourChangedEvent(GameTime oldTime, GameTime newTime, TimeOfDay oldPhase, TimeOfDay newPhase)
            : base(oldTime, newTime, oldPhase, newPhase) { }
    }

    /// <summary>跨日触发（hour=0 时）。</summary>
    public class DayChangedEvent : TimeChangeEventBase
    {
        public DayChangedEvent(GameTime oldTime, GameTime newTime, TimeOfDay oldPhase, TimeOfDay newPhase)
            : base(oldTime, newTime, oldPhase, newPhase) { }
    }

    /// <summary>跨月触发。</summary>
    public class MonthChangedEvent : TimeChangeEventBase
    {
        public MonthChangedEvent(GameTime oldTime, GameTime newTime, TimeOfDay oldPhase, TimeOfDay newPhase)
            : base(oldTime, newTime, oldPhase, newPhase) { }
    }

    /// <summary>跨年触发。</summary>
    public class YearChangedEvent : TimeChangeEventBase
    {
        public YearChangedEvent(GameTime oldTime, GameTime newTime, TimeOfDay oldPhase, TimeOfDay newPhase)
            : base(oldTime, newTime, oldPhase, newPhase) { }
    }

    /// <summary>时段（黎明/上午/...）切换时触发。</summary>
    public class TimeOfDayChangedEvent : IEvent
    {
        public TimeOfDay OldPhase { get; }
        public TimeOfDay NewPhase { get; }
        public GameTime CurrentTime { get; }

        public TimeOfDayChangedEvent(TimeOfDay oldPhase, TimeOfDay newPhase, GameTime currentTime)
        {
            OldPhase = oldPhase;
            NewPhase = newPhase;
            CurrentTime = currentTime;
        }
    }

    /// <summary>流速倍率（timeScale）变更时触发。</summary>
    public class TimeScaleChangedEvent : IEvent
    {
        public float OldScale { get; }
        public float NewScale { get; }
        public TimeScaleChangedEvent(float oldScale, float newScale)
        {
            OldScale = oldScale;
            NewScale = newScale;
        }
    }

    /// <summary>计划事件触发事件。</summary>
    public class ScheduledEventTriggeredEvent : IEvent
    {
        public string EventId { get; }
        public ScheduledEventSO Source { get; }
        public GameTime TriggerTime { get; }

        public ScheduledEventTriggeredEvent(string id, ScheduledEventSO source, GameTime triggerTime)
        {
            EventId = id;
            Source = source;
            TriggerTime = triggerTime;
        }
    }
}
