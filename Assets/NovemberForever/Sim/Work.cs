using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- Keeping the job: read from Data/work.json. No-shows add up to a warning and then the sack. ----

    /// <summary>The wording and effects of losing one life's job. Anything left out falls back to the general wording.</summary>
    public class LifeWork
    {
        public int? WarnAfter;
        public int? FireAfter;
        public int? BackAboveTrust;
        /// <summary>What the boss texts at the warning, and at the end.</summary>
        public string WarnText;
        public string FiredText;
        public string Fired;
        public string Quit;
        public string BackYes;
        public string BackNo;
        public string FiredFact;
        public string QuitFact;
        public string BackFact;
        public List<EffectDef> OnFired = new List<EffectDef>();
        public List<EffectDef> OnQuit = new List<EffectDef>();
        public List<EffectDef> OnBack = new List<EffectDef>();
    }

    public class WorkDef
    {
        public bool Enabled = true;
        /// <summary>No-shows inside the window that bring a warning, and that end the job. Shifts missed from a hospital bed do not count.</summary>
        public int WarnAfter = 2;
        public int FireAfter = 3;
        public int WindowDays = 14;
        public int FiredWarmth = -4;
        public int FiredTrust = -8;
        /// <summary>The boss's trust at or above which they would take the player back, once.</summary>
        public int BackAboveTrust = 40;
        public string Fired = "You do not work at {place} any more.";
        public string Quit = "You tell {boss} you are done. {boss} does not argue.";
        public string NotHere = "You do not work here any more.";
        public string BackYes = "{boss} says you can come back. One more no-show and that is it.";
        public string BackNo = "{boss} is not having you back.";
        public string FiredFact = "I let {me} go on day {day}. {count} shifts with no call inside two weeks.";
        public string QuitFact = "{me} quit on day {day}.";
        public string BackFact = "I gave {me} the job back on day {day}. Once. I said so.";
        public Dictionary<string, LifeWork> Lives = new Dictionary<string, LifeWork>();

        public const string FileName = "work.json";

        public static WorkDef Load(string dataDir)
        {
            return DataFile.Read<WorkDef>(dataDir, FileName) ?? new WorkDef { Enabled = false };
        }
    }

    public class WorkState
    {
        /// <summary>"" while employed, "warned", "lost", "quit", or "back" once taken on again.</summary>
        public string Status = "";
        /// <summary>The last day that was still a working day. 0 while employed.</summary>
        public int LostDay;
        /// <summary>The day the boss took the player back. Shifts start again the day after.</summary>
        public int BackDay;
        /// <summary>No-shows on or before this day have been dealt with and are not counted again.</summary>
        public int CountedThroughDay;
        public bool WasTakenBack;
    }

    public class WorkAnswer
    {
        public bool Yes;
        /// <summary>"yes", "employed", "no_boss", "once" or "trust".</summary>
        public string Why;
        public string Line;
    }

    /// <summary>
    /// Whether the player still has the job in their life file. Missing shifts without a word
    /// brings a warning, then the sack. The boss may take them back once, if the boss still
    /// trusts them enough to. With the job go the wage, the shifts and the staff meal.
    /// </summary>
    public sealed class Employment
    {
        readonly GameSession g;
        public readonly WorkDef Def;
        public WorkState State = new WorkState();

        public Employment(GameSession session, WorkDef def) { g = session; Def = def ?? new WorkDef { Enabled = false }; }

        JobDef Job { get { return g.Life == null ? null : g.Life.Job; } }
        public bool Active { get { return Def.Enabled && Job != null; } }
        LifeWork Mine
        {
            get
            {
                LifeWork mine;
                return g.Life != null && Def.Lives.TryGetValue(g.Life.Id ?? "", out mine) ? mine : new LifeWork();
            }
        }
        public bool Employed { get { return Job != null && !Lost(g.Clock.Day + 1); } }

        /// <summary>Whether the job was gone on this day, so there is no shift to work or miss.</summary>
        public bool Lost(int day)
        {
            if (State.LostDay <= 0 || day <= State.LostDay) return false;
            return State.BackDay <= 0 || day <= State.BackDay;
        }

        string Boss { get { return Job == null || string.IsNullOrEmpty(Job.Boss) || !g.Residents.States.ContainsKey(Job.Boss) ? null : Job.Boss; } }

        string Say(string own, string general, int count = 0)
        {
            string boss = Boss == null ? "The boss" : g.Residents.Defs[Boss].Name;
            return Fill.In(string.IsNullOrWhiteSpace(own) ? general : own, "boss", boss, "me", g.Player.Name,
                "place", g.Residents.PlaceName(Job.Place), "day", g.Clock.Day.ToString(), "count", count.ToString());
        }

        /// <summary>Call after the clock moves and shifts have been resolved.</summary>
        public void Advance(double now)
        {
            if (!Active || g.Ending != null || Lost(GameClock.DayOf(now) + 1)) return;
            var mine = Mine;
            int warnAfter = mine.WarnAfter ?? Def.WarnAfter, fireAfter = State.WasTakenBack ? 1 : mine.FireAfter ?? Def.FireAfter;
            int count = 0, last = 0;
            foreach (var s in g.Economy.State.Shifts)
            {
                if (s.Status != "missed" || s.Day <= State.CountedThroughDay) continue;
                if (s.Day <= GameClock.DayOf(now) - Def.WindowDays) continue;
                count++;
                if (s.Day > last) last = s.Day;
            }
            if (count == 0) return;
            int from, to;
            g.Economy.ShiftOn(last, out from, out to);
            int minute = Math.Max(0, to);

            if (fireAfter > 0 && count >= fireAfter)
            {
                State.Status = "lost";
                State.LostDay = last;
                State.BackDay = 0;
                State.CountedThroughDay = last;
                g.Story.Set("job", "lost");
                g.Story.Tell("work", Say(mine.Fired, Def.Fired, count), false, last, minute);
                if (Boss != null)
                {
                    g.Residents.Adjust(Boss, Def.FiredWarmth, Def.FiredTrust, null);
                    g.Residents.AddFact(Boss, Fill.In(string.IsNullOrWhiteSpace(mine.FiredFact) ? Def.FiredFact : mine.FiredFact, "me", g.Player.Name, "day", last.ToString(), "count", count.ToString()), "life", true, last, minute);
                    Text(mine.FiredText, last, minute);
                }
                g.Story.Apply(mine.OnFired, last, minute);
            }
            else if (warnAfter > 0 && count >= warnAfter && State.Status == "")
            {
                State.Status = "warned";
                g.Story.Set("job", "warned");
                Text(mine.WarnText, last, minute);
            }
        }

        /// <summary>A text from the boss that does not pull the player out of whatever they are doing.</summary>
        void Text(string text, int day, int minute)
        {
            if (Boss == null || string.IsNullOrWhiteSpace(text)) return;
            g.Phone.Receive(Boss, text, day, minute, null, false);
            g.Story.Tell("text", g.Phone.NameOf(Boss) + ": " + text.Trim(), false, day, minute);
        }

        /// <summary>Walk away from the job. Returns what is wrong, or null.</summary>
        public string Quit()
        {
            if (!Active || g.Ending != null) return "You do not have a job.";
            if (!Employed) return Def.NotHere;
            if (g.Economy.OnShift) g.Economy.ClockOut();
            var mine = Mine;
            State.Status = "quit";
            State.LostDay = g.Clock.Day;
            State.BackDay = 0;
            g.Story.Set("job", "quit");
            g.Story.Tell("work", Say(mine.Quit, Def.Quit));
            if (Boss != null) g.Residents.AddFact(Boss, Fill.In(string.IsNullOrWhiteSpace(mine.QuitFact) ? Def.QuitFact : mine.QuitFact, "me", g.Player.Name, "day", g.Clock.Day.ToString()), "life", true);
            g.Story.Apply(mine.OnQuit, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
            return null;
        }

        /// <summary>
        /// Ask the boss for the job back. The game decides: only once, and only while the boss
        /// still trusts the player enough. Shifts start again tomorrow, and the next no-show is the last.
        /// </summary>
        public WorkAnswer AskBack()
        {
            if (!Active || g.Ending != null) return new WorkAnswer { Why = "no_boss", Line = "There is nobody to ask." };
            var mine = Mine;
            if (Employed) return new WorkAnswer { Why = "employed", Line = "You still work there." };
            if (Boss == null) return new WorkAnswer { Why = "no_boss", Line = "There is nobody to ask." };
            if (State.WasTakenBack) return new WorkAnswer { Why = "once", Line = Say(mine.BackNo, Def.BackNo) };
            if (g.Residents.States[Boss].Trust < (mine.BackAboveTrust ?? Def.BackAboveTrust)) return new WorkAnswer { Why = "trust", Line = Say(mine.BackNo, Def.BackNo) };
            State.Status = "back";
            State.BackDay = g.Clock.Day;
            State.WasTakenBack = true;
            State.CountedThroughDay = g.Clock.Day;
            g.Story.Set("job", "back");
            g.Residents.AddFact(Boss, Fill.In(string.IsNullOrWhiteSpace(mine.BackFact) ? Def.BackFact : mine.BackFact, "me", g.Player.Name, "day", g.Clock.Day.ToString()), "life", true);
            g.Story.Apply(mine.OnBack, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
            return new WorkAnswer { Yes = true, Why = "yes", Line = Say(mine.BackYes, Def.BackYes) };
        }
    }
}
