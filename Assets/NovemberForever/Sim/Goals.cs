using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    /// <summary>
    /// One thing the player has on: something with a deadline that the game is holding them to, or
    /// how things stand (a host's floor, hunger) that the player should be able to look up.
    /// </summary>
    public class GoalLine
    {
        /// <summary>"stark_check_on", "stark_attend", "stark_tell", "rent", "roof", "along", "eat", "staying".</summary>
        public string Kind;
        public string Text = "";
        /// <summary>The deadline as an absolute minute, or -1 for none.</summary>
        public double ByAbs = -1;
        /// <summary>Where it is done, by place id, or empty.</summary>
        public string Place = "";
        /// <summary>Who it is about, by local id, or empty.</summary>
        public string Who = "";
        /// <summary>How things stand rather than something to do. Never on the goal line, only in the notes.</summary>
        public bool Status;
    }

    /// <summary>
    /// Everything the player has on, gathered from the systems that hold it: the stark events'
    /// goals, the rent notice, a night with no roof, someone waiting to leave with them, and the
    /// body. Reads only. The game shows the first on the goal line and all of them in the notes.
    /// </summary>
    public static class Goals
    {
        /// <summary>A goal this close to its deadline is drawn as urgent.</summary>
        public const int UrgentMinutes = 180;

        /// <summary>What the player has on now: goals with a deadline first, soonest first, then goals without, then how things stand.</summary>
        public static List<GoalLine> Now(GameSession g)
        {
            var list = new List<GoalLine>();
            if (g == null || g.Life == null || g.Ending != null) return list;
            double now = g.Clock.AbsMinute;

            if (g.Stark != null)
                foreach (var goal in g.Stark.OpenGoals())
                {
                    if (goal.ByAbs < now) continue;
                    string place = goal.Place;
                    if (string.IsNullOrEmpty(place) && !string.IsNullOrEmpty(goal.Target) && g.Residents.Defs.ContainsKey(goal.Target) && goal.Kind == "tell")
                        place = g.Residents.WhereIs(goal.Target).Place;
                    list.Add(new GoalLine { Kind = "stark_" + goal.Kind, Text = goal.Title, ByAbs = goal.ByAbs, Place = place ?? "", Who = goal.Target ?? "" });
                }

            var housing = g.Housing;
            if (housing != null && housing.Active)
            {
                var w = housing.Def.Wording;
                var st = housing.State;
                if (st.Status == "notice" && st.NoticeTold && st.LockoutAbs >= 0)
                    list.Add(new GoalLine { Kind = "rent", Text = Fill.In(w.GoalNotice, "amount", Money.Format(housing.ArrearsCents())), ByAbs = st.LockoutAbs, Place = st.HomePlace ?? "" });
                else if (!housing.Housed && housing.Host == null)
                    list.Add(new GoalLine { Kind = "roof", Text = w.GoalOut });
                if (housing.Host != null)
                    list.Add(new GoalLine
                    {
                        Kind = "staying", Status = true, Who = st.Host, Place = g.Residents.Defs[st.Host].Home,
                        Text = Fill.In(w.StatusHost, "name", g.Residents.Defs[st.Host].Name, "nights", Math.Max(1, st.HostNights + 1).ToString(), "max", housing.HostMaxNights.ToString()),
                    });
                else if (!housing.Housed)
                    list.Add(new GoalLine { Kind = "out", Status = true, Text = w.StatusOut });
            }

            var along = g.Leaving == null ? null : g.Leaving.State.Along;
            if (along != null && g.Residents.Defs.ContainsKey(along.Local))
            {
                double at = GameClock.Abs(along.Day, along.Minute);
                list.Add(new GoalLine
                {
                    Kind = "along", ByAbs = at, Place = along.Place, Who = along.Local,
                    Text = Fill.In(g.Leaving.Def.Along.Goal, "name", g.Residents.Defs[along.Local].Name, "place", g.Residents.PlaceName(along.Place), "way", WaysOut.ShortName(g.Leaving.Way(along.Way))),
                });
            }

            var body = g.Body;
            if (body != null && body.Active)
            {
                if (body.Hunger >= body.Def.WeakAt) list.Add(new GoalLine { Kind = "eat", Text = body.Def.Wording.GoalEat });
                else if (body.Hunger >= body.Def.HungryAt) list.Add(new GoalLine { Kind = "eat", Text = body.Def.Wording.GoalEat, Status = true });
            }

            // Deadlines first and soonest first; the rest keep the order they were added in.
            var ordered = new List<GoalLine>();
            var timed = list.FindAll(x => !x.Status && x.ByAbs >= 0);
            timed.Sort((a, b) => a.ByAbs.CompareTo(b.ByAbs));
            ordered.AddRange(timed);
            ordered.AddRange(list.FindAll(x => !x.Status && x.ByAbs < 0));
            ordered.AddRange(list.FindAll(x => x.Status));
            return ordered;
        }

        /// <summary>The goals with no status lines: what goes on the goal line.</summary>
        public static List<GoalLine> Open(GameSession g)
        {
            return Now(g).FindAll(x => !x.Status);
        }

        public static bool Urgent(GameSession g, GoalLine goal)
        {
            return goal != null && !goal.Status && (goal.ByAbs >= 0 && goal.ByAbs - g.Clock.AbsMinute <= UrgentMinutes || goal.Kind == "roof" && g.Clock.MinuteOfDay >= 20 * 60 || goal.Kind == "eat");
        }

        /// <summary>A deadline in plain words: "by 07:00", "by 07:00 tomorrow", "by Thursday 09:00". Empty for none.</summary>
        public static string By(GameSession g, double abs)
        {
            if (abs < 0) return "";
            int day = GameClock.DayOf(abs), today = g.Clock.Day;
            string time = TimeUtil.FormatHm(GameClock.MinuteOf(abs));
            if (day == today) return "by " + time;
            if (day == today + 1) return "by " + time + " tomorrow";
            return "by " + Fill.Weekday(g.Clock.Weekdays[(Math.Max(1, day) - 1) % g.Clock.Weekdays.Length]) + " " + time;
        }

        /// <summary>A goal as one line: what, and by when.</summary>
        public static string Line(GameSession g, GoalLine goal)
        {
            if (goal == null) return "";
            // A gathering already says when it is; its deadline is only when it ends.
            string by = goal.Kind == "stark_attend" ? "" : By(g, goal.ByAbs);
            string text = goal.Text.TrimEnd('.');
            return by.Length == 0 ? text : text + ", " + by;
        }
    }
}
