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
        /// <summary>A few words for it in a sentence, such as "the bus". Left out, the label is used.</summary>
        public string Short = "";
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
        /// <summary>The goal line while someone is waiting to leave with the player.</summary>
        public string Goal = "Meet {name} at {place} with a bag, to leave by {way}";
        /// <summary>Said once a local would come but nothing is settled yet.</summary>
        public string Would = "{name} would come. How, and when?";
        public string CalledOff = "You tell {name} it is off. {name} nods as if it was always going to be.";
        public string CalledOffFact = "{me} asked me to leave town with them, and then called it off before the day came.";
    }

    /// <summary>
    /// What is said in a conversation about the big asks: a floor for the night, leaving together,
    /// and being told to your face. The game decides the answer; these lines only tell the local
    /// what it is, so the voice matches, and give the player's side of it a plain line.
    /// </summary>
    public class AskTalk
    {
        public string Intro = "BIG ASKS\nIf {player_name} clearly does one of these in what they just said, answer the way it says here, in your own words, and add \"asked\": \"the word in brackets\" to your reply. Only when it is clear from their own words. Leave asked out otherwise.";
        public string StayYes = "- Asks to sleep at your place, because they have nowhere (\"stay\"): you say yes, for a few nights.";
        public string StayNo = "- Asks to sleep at your place, because they have nowhere (\"stay\"): you say no. {why}";
        public string ComeYes = "- Asks you to leave {town} with them, for good (\"come\"): you would go. Say so, and ask how and when.";
        public string ComeNo = "- Asks you to leave {town} with them, for good (\"come\"): you will not go. {why}";
        public string Leaving = "- Tells you they are leaving {town} for good (\"leaving\"): react as yourself.";
        /// <summary>The reason for a no, as the local would know it, by the game's reason code.</summary>
        public Dictionary<string, string> Why = new Dictionary<string, string>
        {
            { "feelings", "You do not know them or trust them well enough for that." },
            { "minor", "You are a child. It is not yours to decide." },
            { "household", "You have lost the same roof they have." },
            { "worn_out", "They stayed with you not long ago and you had to ask them to go." },
            { "stood_up", "You stood waiting with a bag once already and they never came." },
            { "away", "You are not in a position to have anyone." },
        };
        /// <summary>What the player says when they ask from the list, and the bracketed note the local gets with it.</summary>
        public string SayStay = "Could I sleep at yours for a few nights? I have nowhere.";
        public string SayCome = "Come with me. {way}, {weekday} at {time}. For good.";
        public string SayComeOpen = "Would you leave with me? Out of here, for good.";
        public string SayLeaving = "I'm leaving {town}. For good. I wanted you to hear it from me.";
        public string SayCallOff = "About leaving together. I'm calling it off.";
        public string DecidedYes = "{player_name} has just asked you that, and you have already decided: yes. {what}";
        public string DecidedNo = "{player_name} has just asked you that, and you have already decided: no. {why}";
        public string DecidedTold = "{player_name} has just told you, to your face, that they are leaving {town} for good.";
        public string DecidedCallOff = "{player_name} is calling off leaving town together.";
    }

    /// <summary>One time and way the player could offer someone, to leave town together.</summary>
    public class AlongSlot
    {
        public WayOutDef Way;
        public int Day;
        public int Minute;
        public string Place;
    }

    public class WaysOutDef
    {
        public List<WayOutDef> Ways = new List<WayOutDef>();
        public AlongDef Along = new AlongDef();
        public EndingDef Ending = new EndingDef();
        public AskTalk Talk = new AskTalk();

        public const string FileName = "ways_out.json";

        public static WaysOutDef Load(string dataDir)
        {
            var def = DataFile.Read<WaysOutDef>(dataDir, FileName) ?? new WaysOutDef();
            if (def.Along == null) def.Along = new AlongDef();
            if (def.Ending == null) def.Ending = new EndingDef();
            if (def.Talk == null) def.Talk = new AskTalk();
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
            var would = WouldCome(localId);
            if (!would.Yes) return would;
            var local = g.Residents.Defs[localId];
            Func<string, string, AlongAnswer> no = (why, line) => new AlongAnswer { Why = why, Line = Fill.In(string.IsNullOrWhiteSpace(line) ? rules.No : line, "name", local.Name, "me", g.Player.Name) };
            if (way == null || !way.Companions || !g.Story.Holds(way.If)) return no("way", null);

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

        /// <summary>
        /// Whether this local would leave with the player at all, with nothing changed and no way or
        /// time yet: the rules of AskAlong that are about the person. Yes means the line asks how and when.
        /// </summary>
        public AlongAnswer WouldCome(string localId)
        {
            var rules = Def.Along;
            LocalDef local;
            if (!Active || g.Ending != null || !g.Residents.Defs.TryGetValue(localId ?? "", out local))
                return new AlongAnswer { Why = "unknown", Line = "There is nobody to ask." };
            Func<string, string, AlongAnswer> no = (why, line) => new AlongAnswer { Why = why, Line = Fill.In(string.IsNullOrWhiteSpace(line) ? rules.No : line, "name", local.Name, "me", g.Player.Name) };

            if (!local.IsAdult) return no("minor", rules.Minor);
            AlongRule own;
            rules.Locals.TryGetValue(localId, out own);
            if (own != null && own.Never) return no("never", own.Says);
            if (State.StoodUp.Contains(localId)) return no("stood_up", null);
            if (own != null && !g.Story.Holds(own.If)) return no("not_yet", own.Says);

            var s = g.Residents.States[localId];
            int minWarmth = own != null && own.MinWarmth.HasValue ? own.MinWarmth.Value : rules.MinWarmth;
            int minTrust = own != null && own.MinTrust.HasValue ? own.MinTrust.Value : rules.MinTrust;
            if (s.Warmth < minWarmth || s.Trust < minTrust) return no("feelings", own == null ? null : own.Says);
            return new AlongAnswer { Yes = true, Why = "would", Line = Fill.In(rules.Would, "name", local.Name, "me", g.Player.Name) };
        }

        /// <summary>
        /// Times and ways the player could offer someone, soonest first, within the rules of AskAlong:
        /// far enough off for them to be ready, and inside the week. A way with a timetable offers its
        /// departures; one without offers the next hour and two set times tomorrow.
        /// </summary>
        public List<AlongSlot> Slots(int perWay = 3)
        {
            var list = new List<AlongSlot>();
            if (!Active || g.Ending != null) return list;
            var rules = Def.Along;
            double now = g.Clock.AbsMinute, soonest = now + rules.NoticeMinutes, latest = now + rules.WithinDays * (double)GameClock.MinutesPerDay;
            int today = g.Clock.Day;
            foreach (var way in Open())
            {
                if (!way.Companions) continue;
                string place = !string.IsNullOrEmpty(way.Meet) ? way.Meet : way.From.Count > 0 ? way.From[0] : g.Player.Home;
                var times = new List<double>();
                if (way.Departs.Count > 0)
                {
                    for (int day = today; day <= today + 2; day++)
                        foreach (var t in way.Departs) times.Add(GameClock.Abs(day, TimeUtil.ParseHm(t)));
                    times.Sort();
                }
                else
                {
                    times.Add(Math.Ceiling(soonest / 60.0) * 60.0);
                    times.Add(GameClock.Abs(today + 1, 7 * 60));
                    times.Add(GameClock.Abs(today + 1, 21 * 60));
                    times.Sort();
                }
                int n = 0;
                foreach (var at in times)
                {
                    if (n >= perWay) break;
                    if (at < soonest || at > latest || list.Exists(x => x.Way == way && Math.Abs(GameClock.Abs(x.Day, x.Minute) - at) < 1)) continue;
                    if (GameClock.MinuteOf(at) >= GameClock.MinutesPerDay) continue;
                    list.Add(new AlongSlot { Way = way, Day = GameClock.DayOf(at), Minute = GameClock.MinuteOf(at), Place = place });
                    n++;
                }
            }
            return list;
        }

        /// <summary>How a way is said in a sentence.</summary>
        public static string ShortName(WayOutDef way)
        {
            if (way == null) return "";
            return string.IsNullOrWhiteSpace(way.Short) ? way.Label : way.Short;
        }

        /// <summary>The player calls off leaving together, before the day. It is remembered, but it is not standing them up.</summary>
        public string CallOff()
        {
            var a = State.Along;
            if (a == null) return null;
            Release(a);
            State.Along = null;
            if (!g.Residents.Defs.ContainsKey(a.Local)) return null;
            string name = g.Residents.Defs[a.Local].Name;
            g.Residents.Adjust(a.Local, -2, -4, null);
            g.Residents.AddFact(a.Local, Fill.In(Def.Along.CalledOffFact, "me", g.Player.Name), "life", true);
            return Fill.In(Def.Along.CalledOff, "name", name);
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
