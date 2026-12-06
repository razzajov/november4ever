using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    /// <summary>
    /// Time of day and the day counter. The month is always November, so there is no date,
    /// only a day number and a weekday. Fires named daily events as time crosses them.
    /// </summary>
    public sealed class GameClock
    {
        public const int MinutesPerDay = 1440;

        public int Day { get; private set; }
        public double MinuteOfDay { get; private set; }
        /// <summary>Real seconds one in-game day takes at normal speed.</summary>
        public double RealSecondsPerDay = 24 * 60;
        public bool Paused;
        public string[] Weekdays = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public event Action<int> DayStarted;
        /// <summary>Event id and the day it fired on.</summary>
        public event Action<string, int> Fired;

        readonly List<KeyValuePair<int, string>> daily = new List<KeyValuePair<int, string>>();

        public GameClock(int day = 1, double minuteOfDay = 0) { Set(day, minuteOfDay); }

        public double AbsMinute { get { return (Day - 1) * (double)MinutesPerDay + MinuteOfDay; } }
        public string Weekday { get { return Weekdays[(Day - 1) % Weekdays.Length]; } }
        public string Label { get { return "Day " + Day + ", " + Weekday + " " + TimeUtil.FormatHm(MinuteOfDay); } }

        public static double Abs(int day, int minute) { return (day - 1) * (double)MinutesPerDay + minute; }
        public static int DayOf(double abs) { return (int)Math.Floor(abs / MinutesPerDay) + 1; }
        public static int MinuteOf(double abs) { return (int)Math.Floor(abs - Math.Floor(abs / MinutesPerDay) * MinutesPerDay); }

        /// <summary>Set the time with no events fired. Used on load.</summary>
        public void Set(int day, double minuteOfDay)
        {
            Day = Math.Max(1, day);
            MinuteOfDay = Math.Max(0, Math.Min(MinutesPerDay - 0.0001, minuteOfDay));
        }

        public void AddDaily(string hm, string id)
        {
            int m = TimeUtil.ParseHm(hm);
            if (m < 0 || m >= MinutesPerDay) throw new ArgumentException("Bad time for daily event: " + hm);
            daily.Add(new KeyValuePair<int, string>(m, id));
        }

        /// <summary>Advance by real time. scale below 1 slows the game (typing).</summary>
        public void Advance(double realSeconds, double scale = 1.0)
        {
            if (Paused || realSeconds <= 0 || scale <= 0) return;
            AdvanceMinutes(realSeconds * scale * MinutesPerDay / RealSecondsPerDay);
        }

        public void SkipTo(int day, int minute)
        {
            double delta = Abs(day, minute) - AbsMinute;
            if (delta > 0) AdvanceMinutes(delta);
        }

        public void AdvanceMinutes(double minutes)
        {
            double remaining = minutes;
            while (remaining > 0)
            {
                double next = MinutesPerDay;
                for (int i = 0; i < daily.Count; i++)
                    if (daily[i].Key > MinuteOfDay && daily[i].Key < next) next = daily[i].Key;

                double step = next - MinuteOfDay;
                if (step > remaining) { MinuteOfDay += remaining; return; }

                remaining -= step;
                if (next >= MinutesPerDay)
                {
                    Day++;
                    MinuteOfDay = 0;
                    if (DayStarted != null) DayStarted(Day);
                    FireAt(0);
                }
                else
                {
                    MinuteOfDay = next;
                    FireAt((int)next);
                }
            }
        }

        void FireAt(int minute)
        {
            if (Fired == null) return;
            for (int i = 0; i < daily.Count; i++)
                if (daily[i].Key == minute) Fired(daily[i].Value, Day);
        }
    }
}
