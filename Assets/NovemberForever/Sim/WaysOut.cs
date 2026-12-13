using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- Leaving town: read from Data/ways_out.json. Adding a way out is a writing task. ----

    /// <summary>One way to leave town for good.</summary>
    public class WayOutDef
    {
        public string Id;
        /// <summary>What the player is offered, such as "Take the bus to Corbin Falls and stay on".</summary>
        public string Label = "";
        /// <summary>Places it can be started from. Empty for anywhere.</summary>
        public List<string> From = new List<string>();
        /// <summary>Where someone coming along waits. Left out, it is the first place under From.</summary>
        public string Meet;
        /// <summary>Times it goes. Empty for whenever the player likes.</summary>
        public List<string> Departs = new List<string>();
        /// <summary>How long before a departure the player can already be counted as on it.</summary>
        public int BoardMinutes = 15;
        /// <summary>Dollars it costs. Nothing gates leaving, so this stays small or nothing.</summary>
        public double Fare;
        public string FareNote = "";
        /// <summary>Game minutes from setting off to being past the town line.</summary>
        public int Minutes;
        /// <summary>Story flags that must hold, such as a car that runs.</summary>
        public List<string> If;
        /// <summary>What the player is told when If does not hold.</summary>
        public string Unavailable = "";
        /// <summary>Whether a local can come along this way.</summary>
        public bool Companions = true;
        /// <summary>What can go wrong, checked in order against one roll.</summary>
        public List<RiskDef> Risks = new List<RiskDef>();
        /// <summary>How the ending opens when the player goes alone, and with someone ({name}).</summary>
        public List<string> Ending = new List<string>();
        public List<string> EndingWith = new List<string>();
    }

    public class RiskDef
    {
        /// <summary>"caught": stopped, still in town. "hurt": the hospital. "dead": the game ends.</summary>
        public string Outcome;
        /// <summary>Chances out of 100.</summary>
        public int Chance;
        public string Note = "";
        /// <summary>Game minutes it takes up, for a try that goes nowhere.</summary>
        public int Minutes;
        public List<EffectDef> Effects = new List<EffectDef>();
    }

    /// <summary>Whether one local would leave with the player. Anything left out falls back to the general rule.</summary>
    public class AlongRule
    {
        public bool Never;
        /// <summary>Why not, in the character's own noticing, when they will not.</summary>
        public string Says;
        public int? MinWarmth;
        public int? MinTrust;
        /// <summary>Story flags that must hold before they would even consider it.</summary>
        public List<string> If;
    }

    public class AlongDef
    {
        public int MinWarmth = 82;
        public int MinTrust = 75;
        /// <summary>The soonest they can be ready, in minutes from being asked.</summary>
        public int NoticeMinutes = 60;
        public int WithinDays = 7;
        /// <summary>How early they are there, and how long they wait past the time.</summary>
        public int ArrivesMinutes = 20;
        public int WaitsMinutes = 45;
        public int StoodUpWarmth = -15;
        public int StoodUpTrust = -25;
        public string Yes = "{name} says yes. {place}, {weekday} at {time}.";
        public string No = "{name} is not coming with you.";
        public string Minor = "{name} is a child. This is not theirs to decide, and not yours.";
        public string StoodUp = "{name} waited at {place} with a bag until {time}. You did not come.";
        public string AgreedFact = "I told {me} I would leave town with them. {place}, {weekday} at {time}. I have not told anyone.";
        public string StoodUpFact = "I stood at {place} with a bag on day {day}, ready to leave town with {me}. They never came.";
        public string ToldFact = "{me} told me to my face that they are leaving town.";
        public Dictionary<string, AlongRule> Locals = new Dictionary<string, AlongRule>();
    }

    public class WaysOutDef
    {
        public List<WayOutDef> Ways = new List<WayOutDef>();
        public AlongDef Along = new AlongDef();
        public EndingDef Ending = new EndingDef();

        public const string FileName = "ways_out.json";

        public static WaysOutDef Load(string dataDir)
        {
            var def = DataFile.Read<WaysOutDef>(dataDir, FileName) ?? new WaysOutDef();
            if (def.Along == null) def.Along = new AlongDef();
            if (def.Ending == null) def.Ending = new EndingDef();
            var ids = new HashSet<string>();
            foreach (var w in def.Ways)
            {
                if (string.IsNullOrEmpty(w.Id) || !ids.Add(w.Id)) throw new System.IO.InvalidDataException(FileName + ": every way out needs its own id (" + w.Id + ")");
                foreach (var t in w.Departs) if (TimeUtil.ParseHm(t) < 0) throw new System.IO.InvalidDataException(FileName + ": way '" + w.Id + "' has a bad departure time '" + t + "'");
                int total = 0;
                foreach (var r in w.Risks) total += r.Chance;
                if (total > 100) throw new System.IO.InvalidDataException(FileName + ": the risks of '" + w.Id + "' add up to more than 100");
            }
            return def;
        }
    }

    // ---- State ----

    /// <summary>A local who has agreed to leave with the player, and where and when they will be.</summary>
    public class AlongState
    {
        public string Local;
        public string Way;
        public int Day;
        public int Minute;
        public string Place;
    }

    public class LeavingState
    {
        public AlongState Along;
        /// <summary>Locals the player has told to their face that they are going.</summary>
        public List<string> Told = new List<string>();
        /// <summary>Locals who agreed to come and were left standing. They will not agree again.</summary>
        public List<string> StoodUp = new List<string>();
        /// <summary>How many times a risky way out has been tried, so each try is its own roll.</summary>
        public int Attempts;
    }

    public class AlongAnswer
    {
        public bool Yes;
        /// <summary>"yes", "minor", "never", "not_yet", "feelings", "stood_up", "way", "time" or "unknown".</summary>
        public string Why;
        /// <summary>What the player is told.</summary>
        public string Line;
    }

    public class LeaveResult
    {
        /// <summary>Why it cannot be done right now. Null when something happened.</summary>
        public string Problem;
        /// <summary>"left", "caught", "hurt" or "dead".</summary>
        public string Outcome;
        public string Note;
        public EndingState Ending;
    }

    /// <summary>
    /// The ways out of town. Nothing gates leaving: the bus fare is the most it ever costs. What
    /// it costs is in the ending, which is written from who was close, who was told and who was owed.
    /// </summary>
    public sealed class WaysOut
    {
        readonly GameSession g;
        public readonly WaysOutDef Def;
        public LeavingState State = new LeavingState();

        public WaysOut(GameSession session, WaysOutDef def) { g = session; Def = def ?? new WaysOutDef(); }

        public bool Active { get { return g.Life != null && Def.Ways.Count > 0; } }

        public WayOutDef Way(string id)
        {
            foreach (var w in Def.Ways) if (w.Id == id) return w;
            return null;
        }

        /// <summary>Ways out whose conditions hold right now, wherever the player is.</summary>
        public List<WayOutDef> Open()
        {
            var list = new List<WayOutDef>();
            if (!Active) return list;
            foreach (var w in Def.Ways) if (g.Story.Holds(w.If)) list.Add(w);
            return list;
        }

        /// <summary>The next time this way goes, at or after now, as an absolute minute. now itself for a way with no timetable.</summary>
        public double NextDeparture(WayOutDef way, double now)
        {
            if (way.Departs.Count == 0) return now;
            double best = double.MaxValue;
            int today = GameClock.DayOf(now);
            for (int day = today; day <= today + 1; day++)
                foreach (var t in way.Departs)
                {
                    double at = GameClock.Abs(day, TimeUtil.ParseHm(t));
                    if (at >= now - 0.001 && at < best) best = at;
                }
            return best;
        }

        /// <summary>Null when the player could leave this way right now; otherwise why not.</summary>
        public string CannotLeave(string wayId)
        {
            if (g.Ending != null) return "It is over.";
            var way = Way(wayId);
            if (!Active || way == null) return "There is no way out called '" + wayId + "'.";
            if (!g.Story.Holds(way.If)) return string.IsNullOrEmpty(way.Unavailable) ? "That is not possible yet." : way.Unavailable;
            if (way.From.Count > 0 && !way.From.Contains(g.PlayerPlace ?? ""))
                return "You have to be at " + g.Residents.PlaceName(way.From[0]) + ".";
            if (way.Departs.Count > 0)
            {
                double now = g.Clock.AbsMinute, next = NextDeparture(way, now);
                if (next - now > way.BoardMinutes) return "The next one is at " + TimeUtil.FormatHm(GameClock.MinuteOf(next)) + ".";
            }
            long fare = Money.Cents(way.Fare);
            if (fare > g.Economy.Cents) return "You do not have " + Money.Format(fare) + ".";
            return null;
        }

        // ---- Telling people, and asking someone to come ----

        /// <summary>The player has told this local to their face that they are going. They remember it, and it gets around.</summary>
        public void Tell(string localId)
        {
            if (!Active || !g.Residents.States.ContainsKey(localId) || State.Told.Contains(localId)) return;
            State.Told.Add(localId);
            g.Residents.AddFact(localId, Fill.In(Def.Along.ToldFact, "me", g.Player.Name), "direct", true);
        }

        /// <summary>The local who has agreed to come and is standing with the player right now, or null.</summary>
        public string CompanionHere(WayOutDef way)
        {
            var a = State.Along;
            if (a == null || way == null || a.Way != way.Id || !g.Residents.States.ContainsKey(a.Local)) return null;
            double now = g.Clock.AbsMinute, at = GameClock.Abs(a.Day, a.Minute);
            if (now < at - Def.Along.ArrivesMinutes || now > at + Def.Along.WaitsMinutes) return null;
            return g.PlayerPlace == a.Place ? a.Local : null;
        }

        /// <summary>
        /// Ask a local to leave town with the player, by a way and at a time. The game decides by
        /// its own rules: an adult, close enough, with nothing that holds them here. A yes puts
        /// them at the meeting place at that time. Standing them up is not forgiven.
        /// </summary>
        public AlongAnswer AskAlong(string localId, string wayId, int day, int minute)
        {
            var rules = Def.Along;
            var way = Way(wayId);
            LocalDef local;
            if (!Active || g.Ending != null || !g.Residents.Defs.TryGetValue(localId ?? "", out local))
                return new AlongAnswer { Why = "unknown", Line = "There is nobody to ask." };
            Func<string, string, AlongAnswer> no = (why, line) => new AlongAnswer { Why = why, Line = Fill.In(string.IsNullOrWhiteSpace(line) ? rules.No : line, "name", local.Name, "me", g.Player.Name) };

            if (!local.IsAdult) return no("minor", rules.Minor);
            if (way == null || !way.Companions || !g.Story.Holds(way.If)) return no("way", null);
            AlongRule own;
            rules.Locals.TryGetValue(localId, out own);
            if (own != null && own.Never) return no("never", own.Says);
            if (State.StoodUp.Contains(localId)) return no("stood_up", null);
            if (own != null && !g.Story.Holds(own.If)) return no("not_yet", own.Says);

            var s = g.Residents.States[localId];
            int minWarmth = own != null && own.MinWarmth.HasValue ? own.MinWarmth.Value : rules.MinWarmth;
            int minTrust = own != null && own.MinTrust.HasValue ? own.MinTrust.Value : rules.MinTrust;
            if (s.Warmth < minWarmth || s.Trust < minTrust) return no("feelings", own == null ? null : own.Says);

            double now = g.Clock.AbsMinute, at = GameClock.Abs(day, minute);
            if (at < now + rules.NoticeMinutes || at > now + rules.WithinDays * (double)GameClock.MinutesPerDay) return no("time", "{name} cannot be ready by then.");
            if (way.Departs.Count > 0 && !way.Departs.Exists(t => TimeUtil.ParseHm(t) == minute)) return no("time", "Nothing goes at that time.");

            string place = !string.IsNullOrEmpty(way.Meet) ? way.Meet : way.From.Count > 0 ? way.From[0] : g.Player.Home;
            if (State.Along != null) Release(State.Along);
            State.Along = new AlongState { Local = localId, Way = way.Id, Day = day, Minute = minute, Place = place };
            int from = Math.Max(0, minute - rules.ArrivesMinutes), to = Math.Min(24 * 60, minute + rules.WaitsMinutes);
            g.Residents.AddAppointment(new AppointmentDef { Local = localId, Day = day, From = TimeUtil.FormatHm(from), To = to >= 24 * 60 ? "24:00" : TimeUtil.FormatHm(to), Place = place, Activity = "waiting for " + g.Player.Name + " with one bag, not looking at anyone" });
            string weekday = Fill.Weekday(g.Clock.Weekdays[(day - 1) % g.Clock.Weekdays.Length]);
            g.Residents.AddFact(localId, Fill.In(rules.AgreedFact, "me", g.Player.Name, "place", g.Residents.PlaceName(place), "weekday", weekday, "time", TimeUtil.FormatHm(minute)), "life", true);
            if (!State.Told.Contains(localId)) State.Told.Add(localId);
            return new AlongAnswer { Yes = true, Why = "yes", Line = Fill.In(rules.Yes, "name", local.Name, "place", g.Residents.PlaceName(place), "weekday", weekday, "time", TimeUtil.FormatHm(minute)) };
        }

        /// <summary>Takes back an arrangement before its time, without the cost of standing someone up.</summary>
        void Release(AlongState a)
        {
            LocalState s;
            if (g.Residents.States.TryGetValue(a.Local, out s))
                s.Appointments.RemoveAll(x => x.Day == a.Day && x.Place == a.Place && x.Activity != null && x.Activity.StartsWith("waiting for " + g.Player.Name + " with one bag"));
        }

        /// <summary>Call after the clock moves. Someone who agreed to come and was left waiting finds out.</summary>
        public void Advance(double now)
        {
            var a = State.Along;
            if (!Active || a == null || g.Ending != null) return;
            double gaveUp = GameClock.Abs(a.Day, a.Minute) + Def.Along.WaitsMinutes;
            if (now < gaveUp) return;
            State.Along = null;
            if (!g.Residents.States.ContainsKey(a.Local)) return;
            State.StoodUp.Add(a.Local);
            int day = GameClock.DayOf(gaveUp), minute = GameClock.MinuteOf(gaveUp);
            string name = g.Residents.Defs[a.Local].Name, place = g.Residents.PlaceName(a.Place);
            g.Residents.Adjust(a.Local, Def.Along.StoodUpWarmth, Def.Along.StoodUpTrust, "hurt");
            g.Residents.AddFact(a.Local, Fill.In(Def.Along.StoodUpFact, "me", g.Player.Name, "place", place, "day", day.ToString()), "life", true, day, minute);
            g.Story.Tell("event", Fill.In(Def.Along.StoodUp, "name", name, "place", place, "time", TimeUtil.FormatHm(minute)), true, day, minute);
        }

        // ---- Going ----

        /// <summary>
        /// Leave town this way, now. On a way with a timetable the player waits for it to go. A
        /// risky way can end somewhere else: caught and still here, hurt and in the hospital, or dead.
        /// </summary>
        public LeaveResult Leave(string wayId)
        {
            string problem = CannotLeave(wayId);
            if (problem != null) return new LeaveResult { Problem = problem };
            var way = Way(wayId);
            string with = way.Companions ? CompanionHere(way) : null;

            if (way.Departs.Count > 0)
            {
                double next = NextDeparture(way, g.Clock.AbsMinute);
                g.Clock.SkipTo(GameClock.DayOf(next), GameClock.MinuteOf(next));
                g.Tick();
                if (g.Ending != null) return new LeaveResult { Outcome = "dead", Ending = g.Ending };
            }
            long fare = Money.Cents(way.Fare);
            if (fare > 0) g.Economy.Add(-fare, string.IsNullOrEmpty(way.FareNote) ? way.Label : way.FareNote);

            if (way.Risks.Count > 0)
            {
                State.Attempts++;
                int roll = Chance.Roll(g.Town == null ? 1 : g.Town.State.Seed, State.Attempts, "way." + way.Id), upTo = 0;
                foreach (var risk in way.Risks)
                {
                    upTo += risk.Chance;
                    if (roll >= upTo) continue;
                    return GoWrong(way, risk);
                }
            }

            if (way.Minutes > 0)
            {
                g.PlayerPlace = null;
                g.Clock.AdvanceMinutes(way.Minutes);
                g.Tick();
                if (g.Ending != null) return new LeaveResult { Outcome = "dead", Ending = g.Ending };
            }

            // Whoever agreed to come and is not here is left where they are standing.
            AlongState waiting = State.Along != null && State.Along.Local != with ? State.Along : null;
            var opening = new List<string>();
            string withName = with == null ? "" : g.Residents.Defs[with].Name;
            foreach (var line in with != null && way.EndingWith.Count > 0 ? way.EndingWith : way.Ending)
                opening.Add(Fill.In(line, "name", withName, "me", g.Player.Name, "town", g.World.TownName));
            g.Ending = Endings.Build(g, Def.Ending, "left", way.Id, with, opening, State.Told, waiting);
            g.Story.Set("ending", "left");
            g.Story.Tell("event", g.Ending.Title, true);
            return new LeaveResult { Outcome = "left", Ending = g.Ending };
        }

        LeaveResult GoWrong(WayOutDef way, RiskDef risk)
        {
            int day = g.Clock.Day, minute = GameClock.MinuteOf(g.Clock.AbsMinute);
            var result = new LeaveResult { Outcome = risk.Outcome, Note = risk.Note };
            g.Story.Set("tried." + way.Id, risk.Outcome);
            if (risk.Outcome == "dead")
            {
                g.Body.Die(way.Id, risk.Note);
                result.Ending = g.Ending;
                return result;
            }
            g.Story.Apply(risk.Effects, day, minute);
            if (risk.Outcome == "hurt") g.Body.Injure(risk.Note);
            else
            {
                if (risk.Minutes > 0) { g.Clock.AdvanceMinutes(risk.Minutes); g.Tick(); }
                g.Story.Tell("event", risk.Note, true);
            }
            if (g.Ending != null) { result.Outcome = "dead"; result.Ending = g.Ending; }
            return result;
        }
    }
}
