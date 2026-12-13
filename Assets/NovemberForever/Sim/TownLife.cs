using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    /// <summary>The numbers and wording for the town's own life, from Data/town_life.json. Every field has a default.</summary>
    public class TownLifeSettings
    {
        public bool Enabled = true;
        /// <summary>How often, in game minutes, the town looks at who is standing with whom.</summary>
        public int StepMinutes = 30;
        /// <summary>Nobody stops to talk outside these hours.</summary>
        public string DayFrom = "06:00", DayTo = "23:00";
        /// <summary>Chance in 100, each step, that two people who know each other and are at the same place talk.</summary>
        public int EncounterChance = 20;
        /// <summary>Game minutes before the same two talk again.</summary>
        public int PairCooldownMinutes = 480;
        /// <summary>How close two people are before anything has happened, 0 to 100, when their files do not say.</summary>
        public int StartBond = 50;
        /// <summary>At or above this two people may arrange to meet. Below SourBelow they are not really speaking.</summary>
        public int MeetupBond = 60, SourBelow = 30;
        public int MaxMeetupsPerDay = 5;
        /// <summary>Chance in 100 that a close pair with a free hour in common meets up on a given day.</summary>
        public int MeetupChance = 35;
        public int MeetupMinutes = 60;
        public string MeetupFrom = "10:00", MeetupTo = "21:00";
        /// <summary>Public places people meet at, by id. A bar is only for two people of drinking age.</summary>
        public List<string> MeetPlaces;
        public List<string> BarPlaces;
        public int DrinkingAge = 21;
        /// <summary>What a local is doing at a meetup, by place id, with "default" for the rest. {other} is who they are with.</summary>
        public Dictionary<string, string> MeetActivity = new Dictionary<string, string>
        {
            { "diner", "having a coffee with {other} at the Lamplight" },
            { "bar", "having a drink with {other} at the Millrace" },
            { "park", "walking round the park with {other}" },
            { "bench", "sitting on the bench with {other}" },
            { "library", "at a table in the library with {other}, talking low" },
            { "default", "meeting {other}" },
        };
        /// <summary>A friend who thinks this well, or this badly, of the player says so to people close to them.</summary>
        public int GoodWordAbove = 70, ComplaintBelow = 30;
        /// <summary>How close two people have to be before one takes the other's word about the player.</summary>
        public int WordBond = 60;
        /// <summary>
        /// At most this many model calls a game day for bystanders reacting to the player's conversations.
        /// Locals talking among themselves never call the model.
        /// </summary>
        public int OverhearCallsPerDay = 6;
        /// <summary>How a local would put where they stand with someone, by how they feel about them, lowest band first.</summary>
        public List<WordBand> Standing = new List<WordBand>();
        /// <summary>
        /// What a local remembers of each kind of meeting, in their own head. One is picked. {other},
        /// {place} and {player} are filled in. Kinds: warm, friction, sour, made_up, meetup, stood_up,
        /// stood_up_player, good_word, complaint, heard, friction_player, comfort.
        /// </summary>
        public Dictionary<string, List<string>> Lines = new Dictionary<string, List<string>>();
        /// <summary>
        /// How the observer's feed (F8) puts each kind of thing that happened, as an onlooker would.
        /// {a}, {b}, {place}, {player} and {mood} are filled in. A kind with no line here is shown as the log has it.
        /// </summary>
        public Dictionary<string, string> WatchLines = new Dictionary<string, string>();
        /// <summary>How the observer's feed names each mood, as in "Deb seems {mood} now".</summary>
        public Dictionary<string, string> MoodWords = new Dictionary<string, string>();

        public static TownLifeSettings Defaults()
        {
            var s = new TownLifeSettings();
            s.FillLines();
            return s;
        }

        static readonly Dictionary<string, string[]> DefaultLines = new Dictionary<string, string[]>
        {
            { "warm", new[] { "You and {other} had a good talk at {place}.", "You ran into {other} at {place} and stood talking longer than you meant to.", "{other} made you laugh at {place}. You needed it." } },
            { "friction_player", new[] { "You and {other} had words at {place}, about {player} of all things. You do not see {player} the same way.", "{other} would not hear a word against {player} at {place}, and it turned into an argument." } },
            { "comfort", new[] { "You were low and {other} sat with you at {place}. It helped more than you let on.", "{other} could see something was wrong at {place} and did not push. You were glad of it." } },
            { "friction", new[] { "You and {other} had words at {place}. It is still sitting with you.", "{other} was short with you at {place} and you were short back.", "Something {other} said at {place} got under your skin." } },
            { "sour", new[] { "You and {other} are not really speaking at the moment." } },
            { "made_up", new[] { "You and {other} patched things up at {place}. Neither of you said sorry, exactly." } },
            { "meetup", new[] { "You met {other} at {place}, the way you had arranged. It was good to sit down with someone.", "You and {other} spent an hour at {place}. Nothing much was said and it helped anyway." } },
            { "stood_up", new[] { "{other} was meant to meet you at {place} and never came." } },
            { "stood_up_player", new[] { "{other} was meant to meet you at {place} and never came. You heard {other} was off with {player} instead." } },
            { "good_word", new[] { "{other} spoke well of {player} to me." } },
            { "complaint", new[] { "{other} is sore at {player} and told me so." } },
            { "heard", new[] { "You heard {other} at {place}: \"{line}\"" } },
        };

        static readonly Dictionary<string, string> DefaultWatchLines = new Dictionary<string, string>
        {
            { "small", "{a} and {b} passed the time of day at {place}." },
            { "warm", "{a} and {b} had a good talk at {place}." },
            { "friction", "{a} and {b} had words at {place}." },
            { "friction_player", "{a} and {b} argued about {player} at {place}." },
            { "comfort", "{a} and {b} sat together at {place}. One of them needed it." },
            { "made_up", "{a} and {b} made up at {place}." },
            { "meetup", "{a} and {b} met at {place}, as they had arranged." },
            { "mood", "{a} seems {mood} now." },
        };

        static readonly Dictionary<string, string> DefaultMoodWords = new Dictionary<string, string>
        {
            { "neutral", "settled" }, { "guarded", "guarded" }, { "smirk", "amused" }, { "irritated", "irritated" },
            { "distracted", "distracted" }, { "sigh", "low" }, { "warm", "in good spirits" }, { "hurt", "hurt" },
        };

        void FillLines()
        {
            if (WatchLines == null) WatchLines = new Dictionary<string, string>();
            foreach (var kv in DefaultWatchLines) if (!WatchLines.ContainsKey(kv.Key) || string.IsNullOrEmpty(WatchLines[kv.Key])) WatchLines[kv.Key] = kv.Value;
            if (MoodWords == null) MoodWords = new Dictionary<string, string>();
            foreach (var kv in DefaultMoodWords) if (!MoodWords.ContainsKey(kv.Key) || string.IsNullOrEmpty(MoodWords[kv.Key])) MoodWords[kv.Key] = kv.Value;
            if (Lines == null) Lines = new Dictionary<string, List<string>>();
            foreach (var kv in DefaultLines)
            {
                List<string> mine;
                if (!Lines.TryGetValue(kv.Key, out mine) || mine == null || mine.Count == 0) Lines[kv.Key] = new List<string>(kv.Value);
            }
            if (Standing == null || Standing.Count == 0 || Standing.Exists(b => b == null || b.Text == null))
                Standing = new List<WordBand>
                {
                    new WordBand { Below = 30, Text = "you are not really speaking to them" },
                    new WordBand { Below = 44, Text = "things are strained between you" },
                    new WordBand { Below = 60, Text = "you get on well enough" },
                    new WordBand { Below = 78, Text = "you are close" },
                    new WordBand { Below = 101, Text = "one of the people you lean on most" },
                };
            if (MeetActivity == null) MeetActivity = new Dictionary<string, string>();
            if (!MeetActivity.ContainsKey("default")) MeetActivity["default"] = "meeting {other}";
            if (MeetPlaces == null) MeetPlaces = new List<string> { "diner", "bar", "park", "bench", "library" };
            if (BarPlaces == null) BarPlaces = new List<string> { "bar" };
            StepMinutes = Math.Max(5, StepMinutes);
            MeetupMinutes = Math.Max(15, MeetupMinutes);
        }

        public const string FileName = "town_life.json";

        /// <summary>Reads Data/town_life.json. A missing or broken file gives the defaults; problem says why.</summary>
        public static TownLifeSettings Load(string dataDir, out string problem)
        {
            problem = null;
            if (string.IsNullOrEmpty(dataDir)) return Defaults();
            string path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return Defaults();
            try
            {
                var s = Json.Parse<TownLifeSettings>(File.ReadAllText(path)) ?? new TownLifeSettings();
                s.FillLines();
                return s;
            }
            catch (Exception e)
            {
                problem = FileName + " could not be read, so the built-in settings are used: " + e.Message;
                return Defaults();
            }
        }
    }

    /// <summary>Two locals arranged to be somewhere together.</summary>
    public class Meetup
    {
        public int Day;
        public int From, To;
        public string A, B, Place;
        /// <summary>True once they have sat down together.</summary>
        public bool Met;
        public bool Closed;
    }

    /// <summary>Something that happened between two locals, for the log and for tests.</summary>
    public class TownEvent
    {
        public int Day;
        public int Minute;
        /// <summary>"small", "warm", "friction", "made_up", "meetup", "stood_up", "plan", "good_word", "complaint" or "word".</summary>
        public string Kind;
        public string A, B, Place;
        public string Text;
    }

    /// <summary>What changes as the town lives, and is saved.</summary>
    public class TownLifeState
    {
        /// <summary>The last step that was looked at, counted in steps since day 1 midnight. -1 before the first.</summary>
        public long LastSlot = -1;
        public int PlannedDay;
        /// <summary>
        /// Drawn once when a game starts and kept. The same town with the same seed and the same
        /// player goes the same way; a new game, or a player who does anything differently, does not.
        /// </summary>
        public int Seed;
        /// <summary>How each local feels about each other one they know, 0 to 100, by "a>b": a's feeling toward b. It is not the same both ways.</summary>
        public Dictionary<string, int> Feels = new Dictionary<string, int>();
        /// <summary>When each pair last talked, in absolute game minutes.</summary>
        public Dictionary<string, double> LastMet = new Dictionary<string, double>();
        /// <summary>For "teller>listener": up to when the teller's news about the player has been passed on.</summary>
        public Dictionary<string, double> Told = new Dictionary<string, double>();
        /// <summary>For "teller>listener": what the teller thought of the player when they last said so, so it is said again only when it has changed.</summary>
        public Dictionary<string, int> ToldWarmth = new Dictionary<string, int>();
        /// <summary>The day each pair fell out, while they are still not speaking.</summary>
        public Dictionary<string, int> SourSince = new Dictionary<string, int>();
        /// <summary>The mood the town's own life last put on a local, so a good talk only lifts what a bad one caused.</summary>
        public Dictionary<string, string> MoodSet = new Dictionary<string, string>();
        public List<Meetup> Meetups = new List<Meetup>();
        /// <summary>The latest things that happened, oldest first.</summary>
        public List<TownEvent> Log = new List<TownEvent>();
        public int Encounters;
    }

    /// <summary>
    /// The locals' lives with each other, by rules alone: no model call, ever. Every half hour of
    /// game time it looks at who is standing with whom. People who know each other talk, get closer
    /// or fall out, arrange to meet, stand each other up, and pass on what they think of the player.
    /// Each local has their own feeling toward each person they know, and it is not the same both ways.
    /// How a meeting goes is weighted by those feelings, by the mood each is in, by what has happened
    /// between them lately and by how differently they see the player, so the town drifts with what
    /// the player does. What happened is written into each local's own notes in a line, so when the player does talk
    /// to them the model already knows, at no extra cost. Runs the same whether or not a 3D world is loaded.
    /// </summary>
    public sealed class TownLife
    {
        public const int MaxAround = 4, MaxLog = 60;
        /// <summary>However long the clock jumped, at most this many steps are played through.</summary>
        public const int MaxCatchUpSlots = 96;

        readonly GameSession g;
        readonly ResidentSim sim;
        public TownLifeSettings Settings;
        public TownLifeState State = new TownLifeState();
        /// <summary>Raised for everything that happens, as it happens. The game may show it; nothing depends on that.</summary>
        public event Action<TownEvent> Happened;

        readonly List<string[]> pairs = new List<string[]>();
        readonly Dictionary<string, int> startFeels = new Dictionary<string, int>();

        public TownLife(GameSession session, TownLifeSettings settings)
        {
            g = session;
            sim = session.Residents;
            Settings = settings ?? TownLifeSettings.Defaults();
            State.Seed = NewSeed();
            BuildPairs();
        }

        // ---- Who knows whom ----

        internal static readonly string[] KinWords = { "your son", "your daughter", "your mother", "your father", "your mom", "your dad", "your wife", "your husband", "your brother", "your sister", "your girl", "your boy", "your kid", "your granddaughter", "your grandson", "your grandmother", "your grandfather", "your aunt", "your uncle", "your niece", "your nephew", "your cousin" };
        static readonly string[] WarmWords = { "friend", "love", "trust", "laugh", "look out for", "looks out for", "fond", "kind to you", "rely on", "relies on" };
        static readonly string[] ColdWords = { "cannot stand", "can't stand", "do not trust", "don't trust", "do not like", "don't like", "you resent", "resents you" };

        public static string PairKey(string a, string b) { return string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a; }

        void BuildPairs()
        {
            pairs.Clear();
            startFeels.Clear();
            var seen = new HashSet<string>();
            foreach (var def in sim.Defs.Values)
                foreach (var rel in def.People)
                {
                    if (string.IsNullOrEmpty(rel.Id) || rel.Id == def.Id || !sim.Defs.ContainsKey(rel.Id)) continue;
                    startFeels[def.Id + ">" + rel.Id] = rel.Bond.HasValue ? Clamp(rel.Bond.Value) : GuessFeel(rel.Note);
                    if (seen.Add(PairKey(def.Id, rel.Id)))
                        pairs.Add(string.CompareOrdinal(def.Id, rel.Id) < 0 ? new[] { def.Id, rel.Id } : new[] { rel.Id, def.Id });
                }
            // Someone who is in another's file but did not write about them back starts out a little cooler than they are seen.
            foreach (var pair in pairs)
                for (int i = 0; i < 2; i++)
                {
                    string me = pair[i], them = pair[1 - i];
                    if (!startFeels.ContainsKey(me + ">" + them)) startFeels[me + ">" + them] = Math.Max(20, startFeels[them + ">" + me] - 8);
                }
            pairs.Sort((x, y) => string.CompareOrdinal(x[0] + "|" + x[1], y[0] + "|" + y[1]));
        }

        /// <summary>A first guess at how one person feels about another from how they write about them. A "bond" number in the file wins.</summary>
        int GuessFeel(string note)
        {
            int feel = Settings.StartBond;
            string text = (note ?? "").ToLowerInvariant();
            foreach (var w in KinWords) if (text.Contains(w)) { feel += 15; break; }
            foreach (var w in WarmWords) if (text.Contains(w)) { feel += 8; break; }
            foreach (var w in ColdWords) if (text.Contains(w)) { feel -= 12; break; }
            return Math.Max(20, Math.Min(85, feel));
        }

        public bool Know(string a, string b) { return startFeels.ContainsKey(a + ">" + b); }

        /// <summary>How a feels about b now, 0 to 100. 0 for someone they do not know.</summary>
        public int Feel(string a, string b)
        {
            int feel;
            if (State.Feels.TryGetValue(a + ">" + b, out feel)) return feel;
            return startFeels.TryGetValue(a + ">" + b, out feel) ? feel : 0;
        }

        /// <summary>How a felt about b before anything happened.</summary>
        public int StartFeel(string a, string b)
        {
            int feel;
            return startFeels.TryGetValue(a + ">" + b, out feel) ? feel : 0;
        }

        /// <summary>How close the two are, taking both sides together.</summary>
        public int Bond(string a, string b) { return (Feel(a, b) + Feel(b, a)) / 2; }

        /// <summary>Not really speaking: either one has gone cold on the other.</summary>
        public bool Sour(string a, string b) { return Know(a, b) && Math.Min(Feel(a, b), Feel(b, a)) < Settings.SourBelow; }

        /// <summary>a's feeling toward b moves. Falling out, and making up, are noticed by both.</summary>
        void MoveFeel(string a, string b, int by)
        {
            bool was = Sour(a, b);
            int feel = Feel(a, b);
            // The closer two people already are, the less one more good talk adds: nobody ends up at a hundred from coffee.
            if (by > 0) by = feel >= 88 ? 0 : feel >= 78 ? Math.Min(by, 1) : feel >= 66 ? Math.Min(by, 2) : by;
            State.Feels[a + ">" + b] = Clamp(feel + by);
            bool now = Sour(a, b);
            string key = PairKey(a, b);
            if (!was && now)
            {
                State.SourSince[key] = sim.Clock.Day;
                Remember(a, "sour", b, null);
                Remember(b, "sour", a, null);
            }
            else if (!now) State.SourSince.Remove(key);
        }

        /// <summary>
        /// Something that happened moves how a feels about b: a dish on the step, blame said out loud.
        /// Nothing happens between strangers. hard is for a blow that lands whole, however close they were.
        /// </summary>
        public void Shift(string a, string b, int by, bool hard = false)
        {
            if (by == 0 || !Know(a, b)) return;
            if (hard && by < 0)
            {
                bool was = Sour(a, b);
                State.Feels[a + ">" + b] = Clamp(Feel(a, b) + by);
                if (!was && Sour(a, b)) State.SourSince[PairKey(a, b)] = sim.Clock.Day;
                return;
            }
            MoveFeel(a, b, by);
        }

        /// <summary>Something outside the town's own meetings, for the same log and the same feed.</summary>
        public void Report(string kind, string a, string b, string place, double abs, string text)
        {
            if (!string.IsNullOrEmpty(text)) Log(kind, a, b, place, abs, text);
        }

        /// <summary>Someone has left town or died: whatever they had arranged with anyone is off, and nobody is left waiting.</summary>
        public void Withdraw(string id)
        {
            int day = sim.Clock.Day;
            foreach (var m in State.Meetups)
            {
                if (m.Day < day || m.Met || m.Closed || (m.A != id && m.B != id)) continue;
                string from = TimeUtil.FormatHm(m.From);
                foreach (var who in new[] { m.A, m.B })
                    sim.States[who].Appointments.RemoveAll(x => x.Day == m.Day && x.From == from && x.Place == m.Place);
            }
            State.Meetups.RemoveAll(m => m.Day >= day && !m.Met && !m.Closed && (m.A == id || m.B == id));
        }

        /// <summary>
        /// Where a local stands with the people they know, for their prompt: only the ones where it
        /// has shifted since the start, the most shifted first.
        /// </summary>
        public List<string> Standings(string id, int max = 6)
        {
            var found = new List<KeyValuePair<int, string>>();
            foreach (var rel in sim.Defs[id].People)
            {
                if (string.IsNullOrEmpty(rel.Id) || !Know(id, rel.Id) || sim.IsDead(rel.Id)) continue;
                int feel = Feel(id, rel.Id), shift = feel - StartFeel(id, rel.Id);
                // What has not moved is already in how they wrote about the person. Only what has changed is worth the words.
                if (Math.Abs(shift) < 6 && feel >= Settings.SourBelow) continue;
                string line = Name(rel.Id) + ": " + Wording.Pick(Settings.Standing, feel);
                if (shift <= -6) line += ", and it has got worse lately";
                else if (shift >= 6) line += ", more than you used to be";
                found.Add(new KeyValuePair<int, string>(Math.Abs(shift) * 2 + Math.Abs(feel - 52), line));
            }
            found.Sort((x, y) => y.Key != x.Key ? y.Key.CompareTo(x.Key) : string.CompareOrdinal(x.Value, y.Value));
            var lines = new List<string>();
            foreach (var f in found) { if (lines.Count >= max) break; lines.Add(f.Value); }
            return lines;
        }

        // ---- The clock ----

        /// <summary>Call after the clock moves. Plays through every step since the last call.</summary>
        public void Advance(double now)
        {
            if (!Settings.Enabled) return;
            int step = Settings.StepMinutes;
            long slot = (long)Math.Floor(now / step);
            if (State.LastSlot < 0) { State.LastSlot = slot; PlanDay(GameClock.DayOf(now), GameClock.MinuteOf(now)); return; }
            if (slot <= State.LastSlot) return;
            long from = Math.Max(State.LastSlot + 1, slot - MaxCatchUpSlots + 1);
            for (long s = from; s <= slot; s++) Step(s * (double)step, s);
            State.LastSlot = slot;
        }

        void Step(double abs, long slot)
        {
            int day = GameClock.DayOf(abs), minute = GameClock.MinuteOf(abs);
            if (State.PlannedDay < day) PlanDay(day, minute);
            CloseMeetups(abs);

            int dayFrom = Math.Max(0, TimeUtil.ParseHm(Settings.DayFrom)), dayTo = TimeUtil.ParseHm(Settings.DayTo);
            if (dayTo < 0) dayTo = GameClock.MinutesPerDay;
            if (minute < dayFrom || minute >= dayTo) return;

            // Who is where, awake.
            var where = new Dictionary<string, Whereabouts>();
            foreach (var id in sim.Defs.Keys)
            {
                if (sim.IsAway(id, abs)) continue;
                var w = sim.WhereIs(id, abs);
                if ((w.Activity ?? "").IndexOf("asleep", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                where[id] = w;
            }

            var busy = new HashSet<string>();
            // People who arranged to meet come first.
            foreach (var m in State.Meetups)
            {
                if (m.Closed || m.Met || m.Day != day || minute < m.From || minute >= m.To) continue;
                Whereabouts wa, wb;
                if (!where.TryGetValue(m.A, out wa) || !where.TryGetValue(m.B, out wb)) continue;
                if (wa.Place != m.Place || wb.Place != m.Place || wa.ForPlan || wb.ForPlan) continue;
                m.Met = true;
                busy.Add(m.A); busy.Add(m.B);
                Meet(m.A, m.B, m.Place, abs, slot, true);
            }

            foreach (var pair in pairs)
            {
                string a = pair[0], b = pair[1];
                if (busy.Contains(a) || busy.Contains(b)) continue;
                Whereabouts wa, wb;
                if (!where.TryGetValue(a, out wa) || !where.TryGetValue(b, out wb) || wa.Place != wb.Place) continue;
                // Someone waiting for the player has their mind on that.
                if (wa.ForPlan || wb.ForPlan) continue;
                string key = PairKey(a, b);
                double last;
                if (State.LastMet.TryGetValue(key, out last) && abs - last < Settings.PairCooldownMinutes) continue;
                int bond = Bond(a, b);
                int chance = Settings.EncounterChance;
                if (bond >= 65) chance = chance * 3 / 2;
                if (Sour(a, b)) chance /= 2;
                if (Roll(slot, key, 1) >= chance) continue;
                busy.Add(a); busy.Add(b);
                Meet(a, b, wa.Place, abs, slot, false);
            }
        }

        // ---- Two people talk ----

        void Meet(string a, string b, string place, double abs, long slot, bool arranged)
        {
            string key = PairKey(a, b);
            State.LastMet[key] = abs;
            State.Encounters++;
            int ab = Feel(a, b), ba = Feel(b, a), bond = (ab + ba) / 2;
            var sa = sim.States[a]; var sb = sim.States[b];
            bool aRaw = sa.Mood == "irritated" || sa.Mood == "hurt", bRaw = sb.Mood == "irritated" || sb.Mood == "hurt";
            bool aLow = sa.Mood == "hurt" || sa.Mood == "sigh", bLow = sb.Mood == "hurt" || sb.Mood == "sigh";
            // They see the player very differently, and at least one of them has had something to do with the player lately.
            bool splitOnPlayer = Math.Abs(sa.Warmth - sb.Warmth) >= 30 && (Recent(sa, abs) || Recent(sb, abs));

            // How it goes is weighted by where the two of them are, not fixed: the same pair on a different day goes differently.
            int friction = 5 + (bond < 40 ? 16 : 0) + (aRaw ? 7 : 0) + (bRaw ? 7 : 0) + (Math.Abs(ab - ba) >= 20 ? 5 : 0) + (splitOnPlayer ? 10 : 0);
            if (arranged) friction /= 2;
            int comfort = (aLow || bLow) && bond >= 55 ? 28 : 0;
            int warm = 12 + (bond >= 65 ? 12 : 0) + (sa.Mood == "warm" || sb.Mood == "warm" ? 8 : 0) + (arranged ? 30 : 0);
            int roll = Roll(slot, key, 2);
            string kind;
            int sourDay;
            if (Sour(a, b) && State.SourSince.TryGetValue(key, out sourDay) && sim.Clock.Day - sourDay >= 2 && roll < 30) kind = "made_up";
            else if (roll < friction) kind = splitOnPlayer && Roll(slot, key, 4) < 60 ? "friction_player" : "friction";
            else if (roll < friction + comfort) kind = "comfort";
            else if (roll < friction + comfort + warm) kind = arranged ? "meetup" : "warm";
            else kind = arranged ? "meetup" : "small";

            if (kind == "made_up")
            {
                int floor = Settings.SourBelow + 8;
                if (ab < floor) MoveFeel(a, b, floor - ab);
                if (ba < floor) MoveFeel(b, a, floor - ba);
                LiftMood(a); LiftMood(b);
                Remember(a, "made_up", b, place); Remember(b, "made_up", a, place);
            }
            else if (kind == "friction" || kind == "friction_player")
            {
                // Whoever was already raw starts it. The one on the receiving end takes it harder, and harder still from someone they care about.
                bool aStarted = aRaw != bRaw ? aRaw : Roll(slot, key, 3) < 50;
                string starter = aStarted ? a : b, stung = aStarted ? b : a;
                int cares = Feel(stung, starter);
                MoveFeel(starter, stung, -3);
                MoveFeel(stung, starter, cares >= 60 ? -7 : -5);
                SetMood(starter, "irritated");
                SetMood(stung, cares >= 55 ? "hurt" : "irritated");
                Remember(a, kind, b, place); Remember(b, kind, a, place);
            }
            else if (kind == "comfort")
            {
                // The one who was low remembers who sat with them.
                string low = aLow ? a : b, friend = aLow ? b : a;
                MoveFeel(low, friend, 6);
                MoveFeel(friend, low, 2);
                Remember(low, "comfort", friend, place);
                Remember(friend, "warm", low, place);
                // Company eases a hard day whoever caused it, though it does not change what they think of the player.
                if (sim.States[low].Mood == "hurt") sim.States[low].Mood = "sigh";
                else LiftMood(low);
                State.MoodSet.Remove(low);
            }
            else if (kind == "warm" || kind == "meetup")
            {
                int by = kind == "meetup" ? 4 : 3;
                MoveFeel(a, b, by); MoveFeel(b, a, by);
                LiftMood(a); LiftMood(b);
                Remember(a, kind, b, place); Remember(b, kind, a, place);
            }
            else
            {
                // Passing the time of day: it only adds up between people who are not already set in how they feel.
                if (ab < 70) MoveFeel(a, b, 1);
                if (ba < 70) MoveFeel(b, a, 1);
            }

            Log(kind, a, b, place, abs, Name(a) + " and " + Name(b) + ": " + kind + " at " + sim.PlaceName(place) + ". " + Name(a) + " feels " + Feel(a, b) + ", " + Name(b) + " feels " + Feel(b, a) + ".");
            if (kind != "friction" && kind != "friction_player")
            {
                PassWord(a, b, abs);
                PassWord(b, a, abs);
            }
            // Whatever has happened in town that one of them has heard and the other has not.
            if (g.Stark != null) g.Stark.Talked(a, b, place, abs);
        }

        /// <summary>Whether the player has been part of this local's last two days.</summary>
        static bool Recent(LocalState s, double abs)
        {
            return s.LastTalkAbs >= 0 && abs - s.LastTalkAbs < 2 * GameClock.MinutesPerDay;
        }

        /// <summary>
        /// The game saw these two say something to each other out loud near the player. It counts as
        /// them having talked: a little closer, and whatever they had to pass on is passed on.
        /// </summary>
        public void SawTogether(string a, string b, string place)
        {
            if (!Settings.Enabled || !Know(a, b)) return;
            double abs = sim.Clock.AbsMinute;
            string key = PairKey(a, b);
            double last;
            if (State.LastMet.TryGetValue(key, out last) && abs - last < Settings.PairCooldownMinutes) return;
            State.LastMet[key] = abs;
            State.Encounters++;
            if (Feel(a, b) < 70) MoveFeel(a, b, 1);
            if (Feel(b, a) < 70) MoveFeel(b, a, 1);
            Log("small", a, b, place, abs, Name(a) + " and " + Name(b) + " talked near " + sim.Player.Name + " at " + sim.PlaceName(place) + ".");
            PassWord(a, b, abs);
            PassWord(b, a, abs);
        }

        // ---- Word about the player ----

        /// <summary>
        /// The teller passes on the newest thing they learned about the player, and, to someone close,
        /// what they think of the player: a good word or a complaint, once a day at most for any listener.
        /// </summary>
        void PassWord(string teller, string listener, double abs)
        {
            string dir = teller + ">" + listener;
            double since;
            if (!State.Told.TryGetValue(dir, out since)) since = -1;
            Fact newest = null;
            foreach (var f in sim.States[teller].Facts)
            {
                if (f.Kind == "gossip" || f.Kind == "life") continue;
                if (GameClock.Abs(f.Day, f.Minute) <= since) continue;
                newest = f;
            }
            State.Told[dir] = abs;
            if (newest != null)
            {
                // The same wording the four o'clock gossip uses, so hearing it twice is hearing it once.
                sim.AddFact(listener, Name(teller) + " told me this about " + sim.Player.Name + ": " + newest.Text, "gossip");
                Log("word", teller, listener, null, abs, Name(teller) + " told " + Name(listener) + " something about " + sim.Player.Name + ".");
            }

            // Whether the listener takes it to heart depends on how they feel about the teller.
            if (Feel(listener, teller) < Settings.WordBond) return;
            var t = sim.States[teller]; var l = sim.States[listener];
            if (l.TownWordDay == sim.Clock.Day) return;
            // Said once, it is not said again until the teller's own view of the player has moved.
            int toldAt;
            if (State.ToldWarmth.TryGetValue(dir, out toldAt) && Math.Abs(t.Warmth - toldAt) < 5) return;
            if (t.Warmth >= Settings.GoodWordAbove && l.Warmth <= t.Warmth - 15)
            {
                l.TownWordDay = sim.Clock.Day;
                State.ToldWarmth[dir] = t.Warmth;
                sim.Adjust(listener, 1, 0, null);
                sim.AddFact(listener, Fill(Pick("good_word", teller + listener), teller, null), "gossip");
                Log("good_word", teller, listener, null, abs, Name(teller) + " spoke well of " + sim.Player.Name + " to " + Name(listener) + ".");
            }
            else if (t.Warmth <= Settings.ComplaintBelow && l.Warmth >= t.Warmth + 15)
            {
                l.TownWordDay = sim.Clock.Day;
                State.ToldWarmth[dir] = t.Warmth;
                sim.Adjust(listener, -1, 0, null);
                sim.AddFact(listener, Fill(Pick("complaint", teller + listener), teller, null), "gossip");
                Log("complaint", teller, listener, null, abs, Name(teller) + " complained about " + sim.Player.Name + " to " + Name(listener) + ".");
            }
        }

        // ---- Arranging to meet ----

        void PlanDay(int day, int fromMinute)
        {
            State.PlannedDay = day;
            // A night's sleep takes the edge off a mood the town's own life caused. One the player caused stays.
            foreach (var kv in new List<KeyValuePair<string, string>>(State.MoodSet))
                if (sim.States[kv.Key].Mood == kv.Value) sim.States[kv.Key].Mood = sim.Defs[kv.Key].StartMood;
            State.MoodSet.Clear();
            State.Meetups.RemoveAll(m => m.Day < day - 1);
            if (Settings.MaxMeetupsPerDay <= 0) return;
            int first = Math.Max(TimeUtil.ParseHm(Settings.MeetupFrom), fromMinute + 30);
            int last = TimeUtil.ParseHm(Settings.MeetupTo) - Settings.MeetupMinutes;
            if (first < 0 || last < first) return;
            first = (first + 29) / 30 * 30;

            // The order pairs are asked in changes by the day, so it is not always the same people.
            var order = new List<string[]>(pairs);
            order.Sort((x, y) => Roll(day, PairKey(x[0], x[1]), 7).CompareTo(Roll(day, PairKey(y[0], y[1]), 7)));
            var taken = new HashSet<string>();
            int made = 0;
            foreach (var pair in order)
            {
                if (made >= Settings.MaxMeetupsPerDay) break;
                string a = pair[0], b = pair[1];
                if (taken.Contains(a) || taken.Contains(b)) continue;
                // Both have to want to: one who has cooled on the other does not arrange anything.
                int bond = Math.Min(Feel(a, b), Feel(b, a));
                if (bond < Settings.MeetupBond) continue;
                // Nobody arranges to meet a child for coffee: children meet people where their day already puts them.
                if (!sim.Defs[a].IsAdult || !sim.Defs[b].IsAdult) continue;
                string key = PairKey(a, b);
                if (Roll(day, key, 8) >= Settings.MeetupChance + (bond >= 75 ? 20 : 0)) continue;

                int bestAt = -1, bestScore = -1;
                string bestPlace = null;
                for (int at = first; at <= last; at += 30)
                {
                    if (!FreeFor(a, day, at) || !FreeFor(b, day, at)) continue;
                    // Already together then: there is nothing to arrange.
                    var wa = sim.WhereIs(a, GameClock.Abs(day, at)); var wb = sim.WhereIs(b, GameClock.Abs(day, at));
                    if (wa.Place == wb.Place) continue;
                    string place = MeetPlace(a, b, wa.Place, wb.Place, day, key);
                    if (place == null) continue;
                    // Best when it gets both of them out of the house, then when it is one's usual haunt.
                    int score = (Hidden(wa.Place) ? 2 : 0) + (Hidden(wb.Place) ? 2 : 0) + (place == wa.Place || place == wb.Place ? 1 : 0);
                    score = score * 100 + Roll(day, key, 9 + at) % 100;
                    if (score > bestScore) { bestScore = score; bestAt = at; bestPlace = place; }
                }
                if (bestAt < 0) continue;

                int to = bestAt + Settings.MeetupMinutes;
                foreach (var id in new[] { a, b })
                {
                    string other = id == a ? b : a;
                    string activity;
                    if (!Settings.MeetActivity.TryGetValue(bestPlace, out activity)) activity = Settings.MeetActivity["default"];
                    sim.AddAppointment(new AppointmentDef
                    {
                        Local = id, Day = day, From = TimeUtil.FormatHm(bestAt), To = TimeUtil.FormatHm(to), Place = bestPlace,
                        Activity = activity.Replace("{other}", Name(other)),
                        Happening = new List<string> { Name(other) + " is here with you. You arranged to meet." },
                    });
                }
                State.Meetups.Add(new Meetup { Day = day, From = bestAt, To = to, A = a, B = b, Place = bestPlace });
                taken.Add(a); taken.Add(b);
                made++;
                Log("plan", a, b, bestPlace, GameClock.Abs(day, fromMinute), Name(a) + " and " + Name(b) + " will meet at " + sim.PlaceName(bestPlace) + " at " + TimeUtil.FormatHm(bestAt) + ".");
            }
        }

        bool Hidden(string placeId)
        {
            var p = sim.World.Place(placeId ?? "");
            return p != null && !p.Visible;
        }

        /// <summary>Free for the whole of a meetup starting then: awake, nothing fixed, nothing else arranged, no plan with the player near it.</summary>
        bool FreeFor(string id, int day, int at)
        {
            int to = at + Settings.MeetupMinutes;
            if (sim.IsAway(id, GameClock.Abs(day, at))) return false;
            foreach (var b in sim.Defs[id].Schedule)
            {
                int from = TimeUtil.ParseHm(b.From), until = TimeUtil.ParseHm(b.To);
                if (until <= at || from >= to) continue;
                if (b.Fixed || (b.Activity ?? "").IndexOf("asleep", StringComparison.OrdinalIgnoreCase) >= 0) return false;
                // Somewhere out of town cannot be left for an hour.
                var place = sim.World.Place(b.Place ?? "");
                if (place != null && !place.Visible && b.Place != sim.Defs[id].Home) return false;
            }
            foreach (var a in sim.States[id].Appointments)
            {
                if (a.Day != day) continue;
                if (TimeUtil.ParseHm(a.To) > at && TimeUtil.ParseHm(a.From) < to) return false;
            }
            foreach (var p in sim.States[id].Plans)
                if (p.Status == "pending" && Math.Abs(GameClock.Abs(p.Day, p.Minute) - GameClock.Abs(day, at)) < Settings.MeetupMinutes + 90) return false;
            return true;
        }

        string MeetPlace(string a, string b, string placeA, string placeB, int day, string key)
        {
            bool drink = sim.Defs[a].Age >= Settings.DrinkingAge && sim.Defs[b].Age >= Settings.DrinkingAge;
            var options = new List<string>();
            foreach (var id in Settings.MeetPlaces)
            {
                var place = sim.World.Place(id);
                if (place == null || !place.Public || !place.Visible) continue;
                if (Settings.BarPlaces.Contains(id) && !drink) continue;
                // Where one of them already is wins: only the other has to come.
                if (id == placeA || id == placeB) return id;
                options.Add(id);
            }
            return options.Count == 0 ? null : options[Roll(day, key, 5) % options.Count];
        }

        /// <summary>A meetup whose hour has gone: if they never sat down, somebody was stood up, and it costs.</summary>
        void CloseMeetups(double abs)
        {
            foreach (var m in State.Meetups)
            {
                if (m.Closed || abs < GameClock.Abs(m.Day, m.To)) continue;
                m.Closed = true;
                if (m.Met) continue;
                double mid = GameClock.Abs(m.Day, (m.From + m.To) / 2);
                var wa = sim.WhereIs(m.A, mid); var wb = sim.WhereIs(m.B, mid);
                bool aThere = wa.Place == m.Place && !wa.ForPlan, bThere = wb.Place == m.Place && !wb.ForPlan;
                if (aThere == bThere) continue;   // both elsewhere, or both there and never in step: nobody was left waiting
                string waited = aThere ? m.A : m.B, missing = aThere ? m.B : m.A;
                bool forPlayer = (aThere ? wb : wa).ForPlan;
                MoveFeel(waited, missing, -5);
                SetMood(waited, "hurt");
                Remember(waited, forPlayer ? "stood_up_player" : "stood_up", missing, m.Place);
                // Being the reason somebody's friend did not turn up is noticed.
                if (forPlayer) sim.Adjust(waited, -1, 0, null);
                Log("stood_up", waited, missing, m.Place, abs, Name(missing) + " did not turn up to meet " + Name(waited) + " at " + sim.PlaceName(m.Place) + (forPlayer ? ", being with " + sim.Player.Name + "." : "."));
            }
        }

        // ---- Small parts ----

        void SetMood(string id, string mood)
        {
            if (!Tags.Has(Tags.Moods, mood)) return;
            sim.States[id].Mood = mood;
            State.MoodSet[id] = mood;
        }

        /// <summary>A good talk lifts a mood the town's own life caused. A mood the player caused is theirs to mend.</summary>
        void LiftMood(string id)
        {
            string set;
            if (!State.MoodSet.TryGetValue(id, out set)) return;
            State.MoodSet.Remove(id);
            if (sim.States[id].Mood == set) sim.States[id].Mood = sim.Defs[id].StartMood;
        }

        void Remember(string id, string kind, string other, string place, string line = null)
        {
            string text = Fill(Pick(kind, id + other + sim.Clock.Day), other, place);
            if (line != null) text = text.Replace("{line}", line);
            var around = sim.States[id].Around;
            around.Add("Day " + sim.Clock.Day + ": " + text);
            while (around.Count > MaxAround) around.RemoveAt(0);
        }

        /// <summary>
        /// A bystander caught two locals saying something to each other. No model call: when they know
        /// one of the speakers, the line goes into what they overheard lately, as it was said.
        /// </summary>
        public bool Overheard(string listener, string speaker, string place, string line)
        {
            if (!sim.States.ContainsKey(listener) || !sim.Defs.ContainsKey(speaker) || string.IsNullOrEmpty(line)) return false;
            if (!Know(listener, speaker)) return false;
            string text = Fill(Pick("heard", listener + speaker), speaker, place).Replace("{line}", ResidentSim.Clip(line, 120));
            var heard = sim.States[listener].Overheard;
            heard.Add("Day " + sim.Clock.Day + ": " + text);
            while (heard.Count > ConversationEngine.MaxOverheardLately) heard.RemoveAt(0);
            return true;
        }

        string Pick(string kind, string salt)
        {
            List<string> lines;
            if (!Settings.Lines.TryGetValue(kind, out lines) || lines.Count == 0) return kind + " with {other}";
            return lines[Roll(sim.Clock.Day, salt, 11) % lines.Count];
        }

        string Fill(string text, string other, string place)
        {
            return text.Replace("{other}", Name(other)).Replace("{place}", place == null ? "" : sim.PlaceName(place)).Replace("{player}", sim.Player.Name);
        }

        string Name(string id) { return sim.Defs[id].Name; }

        void Log(string kind, string a, string b, string place, double abs, string text)
        {
            var e = new TownEvent { Day = GameClock.DayOf(abs), Minute = GameClock.MinuteOf(abs), Kind = kind, A = a, B = b, Place = place, Text = text };
            State.Log.Add(e);
            while (State.Log.Count > MaxLog) State.Log.RemoveAt(0);
            if (Happened != null) Happened(e);
        }

        /// <summary>0 to 99, the same every time for the same step, pair and purpose. No shared random state, so a save plays on the same way.</summary>
        int Roll(long slot, string key, int purpose)
        {
            unchecked
            {
                uint h = 2166136261;
                h = (h ^ (uint)State.Seed) * 16777619;
                h = (h ^ (uint)slot) * 16777619;
                h = (h ^ (uint)(slot >> 32)) * 16777619;
                foreach (char c in key) h = (h ^ c) * 16777619;
                h = (h ^ (uint)purpose) * 16777619;
                h ^= h >> 15; h *= 2246822519; h ^= h >> 13;
                return (int)(h % 100);
            }
        }

        /// <summary>Start the town's chances over from a given seed: today's arrangements are dropped and made again. For tests and for a fixed demo.</summary>
        public void Reseed(int seed)
        {
            State.Seed = seed == 0 ? 1 : seed;
            int day = sim.Clock.Day;
            foreach (var m in State.Meetups)
            {
                if (m.Day < day || m.Met) continue;
                string from = TimeUtil.FormatHm(m.From);
                foreach (var id in new[] { m.A, m.B })
                    sim.States[id].Appointments.RemoveAll(x => x.Day == m.Day && x.From == from && x.Place == m.Place);
            }
            State.Meetups.RemoveAll(m => m.Day >= day && !m.Met);
            PlanDay(day, sim.Clock.MinuteOfDay < 1 ? 0 : (int)sim.Clock.MinuteOfDay);
        }

        static int NewSeed()
        {
            int seed = Guid.NewGuid().GetHashCode();
            return seed == 0 ? 1 : seed;
        }

        static int Clamp(int v) { return Math.Max(0, Math.Min(100, v)); }

        /// <summary>After a save is read: lists a save from before this existed does not have.</summary>
        public void Restore(TownLifeState saved)
        {
            State = saved ?? new TownLifeState();
            if (State.Feels == null) State.Feels = new Dictionary<string, int>();
            if (State.Seed == 0) State.Seed = NewSeed();
            if (State.LastMet == null) State.LastMet = new Dictionary<string, double>();
            if (State.Told == null) State.Told = new Dictionary<string, double>();
            if (State.ToldWarmth == null) State.ToldWarmth = new Dictionary<string, int>();
            if (State.SourSince == null) State.SourSince = new Dictionary<string, int>();
            if (State.MoodSet == null) State.MoodSet = new Dictionary<string, string>();
            if (State.Meetups == null) State.Meetups = new List<Meetup>();
            if (State.Log == null) State.Log = new List<TownEvent>();
            // Whatever the clock says now is where it picks up: nothing is replayed.
            State.LastSlot = (long)Math.Floor(sim.Clock.AbsMinute / Settings.StepMinutes);
            if (State.PlannedDay < sim.Clock.Day && saved == null) State.PlannedDay = 0;
        }
    }
}
