using System;
using System.Collections.Generic;
using Game.MFramework.Event;
using Game.MFramework.Singleton;
using Game.MFramework.Time.Config;
using Game.MFramework.Time.Event;
using UnityEngine;

namespace Game.MFramework.Time
{
    /// <summary>
    /// 全局时间管理器。<br/>
    /// - 显示/维护游戏内当前时间（年/月/日/时/分/秒）
    /// - 现实↔游戏时间流速比例
    /// - 跳过指定小时/天
    /// - 注册并触发“指定日期xx时”的计划事件
    /// </summary>
    [DefaultExecutionOrder(-500)]
    public class TimeManager : SingletonMono<TimeManager>
    {
        [Header("配置")]
        [Tooltip("时间系统配置。需在场景中预设或运行时由业务代码注入。")]
        public TimeConfigSO config;

        [Header("调试")]
        [Tooltip("运行时是否自动启动。")]
        public bool autoStart = true;
        [Tooltip("是否在控制台打印推进/触发日志。")]
        public bool verboseLog = false;

        // -------- 内部状态 --------
        private GameTime _current;
        private TimeOfDay _currentPhase;
        private float _timeScale = 1f;
        private float _gameSecondAccumulator;     // 当前秒内的累计游戏秒
        private bool _running;
        private readonly Dictionary<string, ScheduledEntry> _scheduled = new();
        private readonly Dictionary<string, RuntimeScheduledEvent> _runtimeScheduled = new();

        // 进度发生变化的回调（高频）
        public event Action<GameTime, GameTime> OnTimeAdvanced; // (old, new)
        // 跨日/跨月/跨年/跨时段由 EventBus 派发；此处仅提供便捷 .NET 事件
        public event Action<GameTime, GameTime> OnDayChanged;   // (old, new)
        public event Action<GameTime, GameTime> OnMonthChanged;
        public event Action<GameTime, GameTime> OnYearChanged;
        public event Action<TimeOfDay, TimeOfDay> OnPhaseChanged; // (old, new)
        public event Action<float, float> OnTimeScaleChanged;     // (old, new)
        public event Action<string, ScheduledEventSO, GameTime> OnScheduledEventTriggered;

        /// <summary>当前游戏时间（值类型，返回的是当前快照）。</summary>
        public GameTime CurrentTime => _current;
        public TimeOfDay CurrentPhase => _currentPhase;
        public float TimeScale => _timeScale;
        public bool IsRunning => _running;

        // ---------------------------------------------------------------
        //  生命周期
        // ---------------------------------------------------------------
        protected override void Awake()
        {
            base.Awake();
            InitFromConfig();
        }

        private void Start()
        {
            if (autoStart) StartTime();
        }

        private void OnDestroy()
        {
            StopTime();
        }

        private void InitFromConfig()
        {
            if (config == null)
            {
                Debug.LogWarning("[TimeManager] 未设置 TimeConfigSO，使用默认起始时间和默认流速。");
                _current = new GameTime(1, 1, 1, 8, 0, 0);
                _timeScale = Constant.DefaultTimeScale;
            }
            else
            {
                _current = config.BuildStartTime();
                _timeScale = config.defaultTimeScale;
            }
            _currentPhase = ResolvePhase(_current);
            _gameSecondAccumulator = 0f;
        }

        // ---------------------------------------------------------------
        //  流速控制
        // ---------------------------------------------------------------
        public void StartTime()
        {
            _running = true;
            if (verboseLog) Debug.Log($"[TimeManager] Start @ {_current}");
        }

        public void StopTime() => _running = false;
        public void Pause() => StopTime();

        public void SetTimeScale(float scale)
        {
            float s = Mathf.Clamp(scale, Constant.MinTimeScale, Constant.MaxTimeScale);
            if (Mathf.Approximately(s, _timeScale)) return;
            float old = _timeScale;
            _timeScale = s;
            EventBus.Push(new TimeScaleChangedEvent(old, s));
            OnTimeScaleChanged?.Invoke(old, s);
        }

        public void MultiplyTimeScale(float factor) => SetTimeScale(_timeScale * factor);

        // ---------------------------------------------------------------
        //  Update 主循环
        // ---------------------------------------------------------------
        private void Update()
        {
            if (!_running) return;
            if (config == null) return;

            // 现实秒 -> 游戏秒：realSecondsPerGameHour 小时 = realSecondsPerGameHour * 3600 游戏秒
            float gameSecondsPerRealSecond = (config.realSecondsPerGameHour * 3600f) * _timeScale;
            _gameSecondAccumulator += gameSecondsPerRealSecond * UnityEngine.Time.deltaTime;

            // 一次最多推进若干秒，避免大跨度时反复触发秒事件
            const int maxSecondsPerFrame = 600; // 10 游戏分钟
            int secondsToAdvance = Mathf.Min((int)_gameSecondAccumulator, maxSecondsPerFrame);
            if (secondsToAdvance > 0)
            {
                _gameSecondAccumulator -= secondsToAdvance;
                AdvanceSecondsInternal(secondsToAdvance, fireSecondTick: true);
            }
        }

        // ---------------------------------------------------------------
        //  推进 API
        // ---------------------------------------------------------------

        /// <summary>推进指定游戏秒数。期间会触发对应秒/小时/日/月/年/相位 事件以及计划事件检查。</summary>
        public void SkipSeconds(int seconds)
        {
            if (seconds < 0)
            {
                SkipSecondsReverse(-seconds);
                return;
            }
            AdvanceSecondsInternal(seconds, fireSecondTick: true);
        }

        /// <summary>推进指定游戏分钟。</summary>
        public void SkipMinutes(int minutes) => SkipSeconds(minutes * 60);

        /// <summary>推进指定游戏小时。等于把时间跳到 (年/月/日, hour+hourAdd, 0:00)。</summary>
        public void SkipHours(int hours)
        {
            if (hours == 0) return;
            int abs = Math.Abs(hours);
            int sign = hours >= 0 ? 1 : -1;
            // 每次推进 1 小时，逐个检查计划事件，保证事件仍能触发
            for (int i = 0; i < abs; i++)
            {
                AdvanceSecondsInternal(sign * 3600, fireSecondTick: false);
            }
        }

        /// <summary>推进指定游戏天数（直接跳到 +N 天的同一小时:00:00）。</summary>
        public void SkipDays(int days)
        {
            if (days == 0) return;
            int abs = Math.Abs(days);
            int sign = days >= 0 ? 1 : -1;
            for (int i = 0; i < abs; i++)
            {
                AdvanceSecondsInternal(sign * 86400, fireSecondTick: false);
            }
        }

        /// <summary>跳到下一个指定小时（保持同一天，hour = h）。</summary>
        public void SkipToHour(int h)
        {
            h = ((h % 24) + 24) % 24;
            var target = new GameTime(_current.Year, _current.Month, _current.Day, h, 0, 0);
            long diff = GameTime.TotalSecondsBetween(_current, target, Dpm, Mpy);
            if (diff > 0) SkipSeconds((int)diff);
            else if (diff < 0) SkipToNextDayHour(h); // 当天已过，跳到次日
        }

        /// <summary>跳到下一个“明天 xx:00”。</summary>
        public void SkipToNextDayHour(int h)
        {
            h = ((h % 24) + 24) % 24;
            var tomorrow = _current.AddDays(1, Dpm, Mpy);
            var target = new GameTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, h, 0, 0);
            long diff = GameTime.TotalSecondsBetween(_current, target, Dpm, Mpy);
            if (diff > 0) SkipSeconds((int)diff);
        }

        /// <summary>直接设置当前时间到目标点（绝对跳转），并触发相应事件。</summary>
        public void SetCurrentTime(GameTime target)
        {
            long diff = GameTime.TotalSecondsBetween(_current, target, Dpm, Mpy);
            if (diff == 0) return;
            if (diff > 0) SkipSeconds((int)diff);
            else SkipSecondsReverse((int)-diff);
        }

        /// <summary>倒带 N 秒（不会重新触发已消费的计划事件，但会发月/年变化事件，谨慎使用）。</summary>
        public void SkipSecondsReverse(int seconds)
        {
            if (seconds <= 0) return;
            // 直接设置（仅触发 OnTimeAdvanced、PhaseChanged；不重发 Hour/Day/Month/Year 事件）
            GameTime old = _current;
            _current = _current.AddSeconds(-seconds, Dpm, Mpy);
            _currentPhase = ResolvePhase(_current);
            OnTimeAdvanced?.Invoke(old, _current);
            if (verboseLog) Debug.Log($"[TimeManager] Reverse {seconds}s: {old} -> {_current}");
        }

        // ---------------------------------------------------------------
        //  内部推进
        // ---------------------------------------------------------------
        private int Dpm => config != null ? config.daysPerMonth : Constant.DefaultDaysPerMonth;
        private int Mpy => config != null ? config.monthsPerYear : Constant.DefaultMonthsPerYear;

        private void AdvanceSecondsInternal(int totalSeconds, bool fireSecondTick)
        {
            if (totalSeconds == 0) return;
            bool forward = totalSeconds > 0;
            int abs = Math.Abs(totalSeconds);
            int remaining = abs;

            // 为避免逐秒遍历过慢，按整小时/整日切分触发粒度
            // 简单策略：先推进到下一个整点，再按整点推进
            int secondOfDay = _current.Hour * 3600 + _current.Minute * 60 + _current.Second;

            if (forward)
            {
                // 1) 推进到下一个整点（如不在整点）
                int toNextHour = (3600 - secondOfDay) % 3600;
                if (toNextHour == 0) toNextHour = 0;
                if (toNextHour > 0 && remaining >= toNextHour)
                {
                    ApplyChunk(toNextHour, fireSecondTick);
                    remaining -= toNextHour;
                }
                // 2) 推进完整的小时块
                int fullHours = remaining / 3600;
                for (int h = 0; h < fullHours; h++)
                {
                    ApplyChunk(3600, fireSecondTick);
                }
                remaining -= fullHours * 3600;
                // 3) 推进剩余秒数
                if (remaining > 0) ApplyChunk(remaining, fireSecondTick);
            }
            else
            {
                // 倒退：按整点
                int toPrevHour = secondOfDay % 3600;
                if (toPrevHour > 0 && remaining >= toPrevHour)
                {
                    ApplyChunk(-toPrevHour, fireSecondTick);
                    remaining -= toPrevHour;
                }
                int fullHours = remaining / 3600;
                for (int h = 0; h < fullHours; h++) ApplyChunk(-3600, fireSecondTick);
                remaining -= fullHours * 3600;
                if (remaining > 0) ApplyChunk(-remaining, fireSecondTick);
            }
        }

        /// <summary>应用一段秒数，并触发所有相关事件 + 计划事件检查。</summary>
        private void ApplyChunk(int seconds, bool fireSecondTick)
        {
            GameTime old = _current;
            TimeOfDay oldPhase = _currentPhase;
            _current = _current.AddSeconds(seconds, Dpm, Mpy);
            _currentPhase = ResolvePhase(_current);

            OnTimeAdvanced?.Invoke(old, _current);
            if (fireSecondTick)
                EventBus.Push(new SecondTickEvent(old, _current, oldPhase, _currentPhase));

            // 跨小时（整点）
            if (old.Hour != _current.Hour && _current.Minute == 0 && _current.Second == 0)
            {
                EventBus.Push(new HourChangedEvent(old, _current, oldPhase, _currentPhase));
                // 跨日
                if (old.Day != _current.Day)
                {
                    EventBus.Push(new DayChangedEvent(old, _current, oldPhase, _currentPhase));
                    OnDayChanged?.Invoke(old, _current);
                }
                // 跨月
                if (old.Month != _current.Month)
                {
                    EventBus.Push(new MonthChangedEvent(old, _current, oldPhase, _currentPhase));
                    OnMonthChanged?.Invoke(old, _current);
                }
                // 跨年
                if (old.Year != _current.Year)
                {
                    EventBus.Push(new YearChangedEvent(old, _current, oldPhase, _currentPhase));
                    OnYearChanged?.Invoke(old, _current);
                }
            }

            // 跨相位
            if (oldPhase != _currentPhase)
            {
                EventBus.Push(new TimeOfDayChangedEvent(oldPhase, _currentPhase, _current));
                OnPhaseChanged?.Invoke(oldPhase, _currentPhase);
            }

            // 计划事件检查
            CheckScheduledEvents(old, _current);

            if (verboseLog && seconds >= 3600)
                Debug.Log($"[TimeManager] {old} -> {_current}");
        }

        private TimeOfDay ResolvePhase(GameTime t)
        {
            return config != null ? config.GetTimeOfDay(t.Hour) : t.GetTimeOfDay();
        }

        // ---------------------------------------------------------------
        //  计划事件
        // ---------------------------------------------------------------
        public void RegisterScheduledEvent(ScheduledEventSO so)
        {
            if (so == null) return;
            string id = so.GetId();
            _scheduled[id] = new ScheduledEntry { so = so, nextFire = ComputeNextFire(so) };
            if (verboseLog) Debug.Log($"[TimeManager] Register SO '{id}' next={_scheduled[id].nextFire}");
        }

        public void UnregisterScheduledEvent(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            _scheduled.Remove(id);
            _runtimeScheduled.Remove(id);
        }

        public void RegisterRuntimeEvent(RuntimeScheduledEvent rt)
        {
            if (rt == null || string.IsNullOrEmpty(rt.Id)) return;
            rt.OnTrigger ??= (_, __) => { };
            _runtimeScheduled[rt.Id] = rt;
            if (verboseLog) Debug.Log($"[TimeManager] Register runtime '{rt.Id}'");
        }

        public void ClearAllScheduledEvents()
        {
            _scheduled.Clear();
            _runtimeScheduled.Clear();
        }

        private void CheckScheduledEvents(GameTime old, GameTime current)
        {
            // SO 资产
            if (_scheduled.Count > 0)
            {
                // 拷贝 keys 以便触发中可改集合
                var keys = new List<string>(_scheduled.Keys);
                foreach (var id in keys)
                {
                    var entry = _scheduled[id];
                    if (entry == null || entry.so == null) continue;
                    if (entry.nextFire.HasValue && old < entry.nextFire.Value && current >= entry.nextFire.Value)
                    {
                        FireScheduled(id, entry.so, entry.nextFire.Value);
                        // 处理 repeat / consume
                        if (entry.so.repeat == ScheduledEventRepeatMode.Once || entry.so.consumeAfterFire)
                        {
                            if (entry.so.repeat == ScheduledEventRepeatMode.Once)
                            {
                                _scheduled.Remove(id);
                            }
                            else
                            {
                                entry.nextFire = ComputeNextFire(entry.so);
                                if (!entry.nextFire.HasValue) _scheduled.Remove(id);
                                else _scheduled[id] = entry;
                            }
                        }
                        else
                        {
                            entry.nextFire = ComputeNextFire(entry.so);
                            if (!entry.nextFire.HasValue) _scheduled.Remove(id);
                            else _scheduled[id] = entry;
                        }
                    }
                }
            }

            // 运行时事件
            if (_runtimeScheduled.Count > 0)
            {
                var rtKeys = new List<string>(_runtimeScheduled.Keys);
                foreach (var id in rtKeys)
                {
                    var rt = _runtimeScheduled[id];
                    if (rt == null) continue;
                    var t = new GameTime(rt.Year, rt.Month, rt.Day, rt.Hour, rt.Minute, 0);
                    if (old < t && current >= t)
                    {
                        try { rt.OnTrigger?.Invoke(rt, t); }
                        catch (Exception e) { Debug.LogException(e); }
                        EventBus.Push(new ScheduledEventTriggeredEvent(id, null, t));
                        OnScheduledEventTriggered?.Invoke(id, null, t);
                        if (rt.Repeat == ScheduledEventRepeatMode.Once || rt.ConsumeAfterFire)
                        {
                            if (rt.Repeat == ScheduledEventRepeatMode.Once)
                                _runtimeScheduled.Remove(id);
                        }
                    }
                }
            }
        }

        private GameTime? ComputeNextFire(ScheduledEventSO so)
        {
            if (so == null) return null;
            return so.ComputeNextFireTime(_current, config);
        }

        private void FireScheduled(string id, ScheduledEventSO so, GameTime t)
        {
            EventBus.Push(new ScheduledEventTriggeredEvent(id, so, t));
            OnScheduledEventTriggered?.Invoke(id, so, t);
            if (verboseLog) Debug.Log($"[TimeManager] Fire scheduled '{id}' @ {t}");
        }

        // ---------------------------------------------------------------
        //  工具
        // ---------------------------------------------------------------
        public string FormatCurrentDate() => _current.ToDateString();
        public string FormatCurrentFull() => _current.ToFullString();
        public string FormatCurrentHour() => _current.ToHourString();

        public void LogStatus()
        {
            Debug.Log($"[TimeManager] {_current}  scale={_timeScale}  phase={_currentPhase}  scheduled={_scheduled.Count + _runtimeScheduled.Count}");
        }

        private class ScheduledEntry
        {
            public ScheduledEventSO so;
            public GameTime? nextFire;
        }
    }
}
