using System;
using UnityEngine;

namespace Game.MFramework.Time
{
    /// <summary>
    /// 游戏内的时间点（年/月/日/时/分/秒）。
    /// 不可变结构。每次推进会返回新的实例，避免误改历史时间。
    /// </summary>
    [Serializable]
    public readonly struct GameTime : IComparable<GameTime>, IEquatable<GameTime>
    {
        public readonly int Year;
        public readonly int Month;
        public readonly int Day;
        public readonly int Hour;
        public readonly int Minute;
        public readonly int Second;

        public GameTime(int year, int month, int day, int hour, int minute, int second)
        {
            Year = year;
            Month = month;
            Day = day;
            Hour = hour;
            Minute = minute;
            Second = second;
        }

        public GameTime(int year, int month, int day, int hour)
            : this(year, month, day, hour, 0, 0) { }

        /// <summary>该时刻一天内经过的分钟数（0-1439）。</summary>
        public int MinutesOfDay => Hour * 60 + Minute;

        /// <summary>以游戏小时为单位的小数时间（用于 UI 显示等）。</summary>
        public float HourFloat => Hour + Minute / 60f + Second / 3600f;

        /// <summary>格式化为 yyyy-MM-dd HH:mm:ss 字符串。</summary>
        public string ToFullString()
        {
            return $"{Year:0000}-{Month:00}-{Day:00} {Hour:00}:{Minute:00}:{Second:00}";
        }

        /// <summary>格式化为 yyyy-MM-dd HH:00（按小时简化显示）。</summary>
        public string ToHourString()
        {
            return $"{Year:0000}-{Month:00}-{Day:00} {Hour:00}:00";
        }

        /// <summary>格式化为 yyyy-MM-dd。</summary>
        public string ToDateString()
        {
            return $"{Year:0000}-{Month:00}-{Day:00}";
        }

        public override string ToString() => ToFullString();

        public bool Equals(GameTime other)
        {
            return Year == other.Year && Month == other.Month && Day == other.Day
                && Hour == other.Hour && Minute == other.Minute && Second == other.Second;
        }

        public override bool Equals(object obj) => obj is GameTime t && Equals(t);

        public override int GetHashCode()
        {
            unchecked
            {
                int h = 17;
                h = h * 31 + Year;
                h = h * 31 + Month;
                h = h * 31 + Day;
                h = h * 31 + Hour;
                h = h * 31 + Minute;
                h = h * 31 + Second;
                return h;
            }
        }

        public int CompareTo(GameTime other)
        {
            int c = Year.CompareTo(other.Year); if (c != 0) return c;
            c = Month.CompareTo(other.Month); if (c != 0) return c;
            c = Day.CompareTo(other.Day); if (c != 0) return c;
            c = Hour.CompareTo(other.Hour); if (c != 0) return c;
            c = Minute.CompareTo(other.Minute); if (c != 0) return c;
            return Second.CompareTo(other.Second);
        }

        public static bool operator ==(GameTime a, GameTime b) => a.Equals(b);
        public static bool operator !=(GameTime a, GameTime b) => !a.Equals(b);
        public static bool operator <(GameTime a, GameTime b) => a.CompareTo(b) < 0;
        public static bool operator >(GameTime a, GameTime b) => a.CompareTo(b) > 0;
        public static bool operator <=(GameTime a, GameTime b) => a.CompareTo(b) <= 0;
        public static bool operator >=(GameTime a, GameTime b) => a.CompareTo(b) >= 0;

        // ------------------------------------------------------------------
        //  推进 / 计算
        // ------------------------------------------------------------------

        /// <summary>
        /// 在当前时间基础上推进一定秒数，自动处理跨时/跨日/跨月/跨年进位。
        /// </summary>
        public GameTime AddSeconds(int seconds, int daysPerMonth = 0, int monthsPerYear = 0)
        {
            int dpm = daysPerMonth > 0 ? daysPerMonth : Constant.DefaultDaysPerMonth;
            int mpy = monthsPerYear > 0 ? monthsPerYear : Constant.DefaultMonthsPerYear;

            int s = Second + seconds;
            int carryMin = s / 60;
            s %= 60; if (s < 0) { s += 60; carryMin--; }

            int m = Minute + carryMin;
            int carryHour = m / 60;
            m %= 60; if (m < 0) { m += 60; carryHour--; }

            int h = Hour + carryHour;
            int carryDay = h / 24;
            h %= 24; if (h < 0) { h += 24; carryDay--; }

            // 用长路径处理 Day 进位以兼容任意 dpm
            int totalDays = Day - 1 + carryDay; // 0-based index inside month
            int mo = Month;
            int yr = Year;
            while (totalDays >= dpm) { totalDays -= dpm; mo++; if (mo > mpy) { mo = 1; yr++; } }
            while (totalDays < 0) { mo--; if (mo < 1) { mo = mpy; yr--; } totalDays += dpm; }
            int day = totalDays + 1;

            return new GameTime(yr, mo, day, h, m, s);
        }

        /// <summary>推进一定分钟。</summary>
        public GameTime AddMinutes(int minutes, int daysPerMonth = 0, int monthsPerYear = 0)
            => AddSeconds(minutes * 60, daysPerMonth, monthsPerYear);

        /// <summary>推进一定小时。</summary>
        public GameTime AddHours(int hours, int daysPerMonth = 0, int monthsPerYear = 0)
            => AddSeconds(hours * 3600, daysPerMonth, monthsPerYear);

        /// <summary>推进一定天数。</summary>
        public GameTime AddDays(int days, int daysPerMonth = 0, int monthsPerYear = 0)
            => AddSeconds(days * 86400, daysPerMonth, monthsPerYear);

        /// <summary>计算两个时间点相差的总秒数（other - self）。</summary>
        public static long TotalSecondsBetween(GameTime a, GameTime b, int daysPerMonth, int monthsPerYear)
        {
            int dpm = daysPerMonth > 0 ? daysPerMonth : Constant.DefaultDaysPerMonth;
            int mpy = monthsPerYear > 0 ? monthsPerYear : Constant.DefaultMonthsPerYear;
            long aSec = ToAbsoluteSeconds(a, dpm, mpy);
            long bSec = ToAbsoluteSeconds(b, dpm, mpy);
            return bSec - aSec;
        }

        private static long ToAbsoluteSeconds(GameTime t, int dpm, int mpy)
        {
            // 使用一个保守的 epoch（年份 1）换算，不考虑闰秒等
            long years = t.Year - 1;
            long months = t.Month - 1;
            long days = t.Day - 1;
            long totalDays = years * (long)mpy * dpm
                            + months * (long)dpm
                            + days;
            return totalDays * 86400L + t.Hour * 3600L + t.Minute * 60L + t.Second;
        }

        // ------------------------------------------------------------------
        //  时段判断
        // ------------------------------------------------------------------

        /// <summary>
        /// 判断当前时刻属于哪个时段。需要传入 (hoursPerDay, [phaseStart, phaseEnd) 列表)。
        /// 缺省使用与枚举默认定义一致的判断。
        /// </summary>
        public TimeOfDay GetTimeOfDay(int hoursPerDay = 24)
        {
            if (hoursPerDay != 24) return DefaultTimeOfDayByHour(Hour);
            return DefaultTimeOfDayByHour(Hour);
        }

        private static TimeOfDay DefaultTimeOfDayByHour(int h)
        {
            if (h >= 5 && h < 7)   return TimeOfDay.Dawn;
            if (h >= 7 && h < 12)  return TimeOfDay.Morning;
            if (h >= 12 && h < 13) return TimeOfDay.Noon;
            if (h >= 13 && h < 17) return TimeOfDay.Afternoon;
            if (h >= 17 && h < 19) return TimeOfDay.Evening;
            return TimeOfDay.Night;
        }
    }
}
