using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    /// <summary>When the words of an activity hold any of Words (and none of Not), these are the things someone doing it might say to themselves.</summary>
    public class MutterRule
    {
        public List<string> Words = new List<string>();
        public List<string> Not = new List<string>();
        public List<string> Lines = new List<string>();
    }

    /// <summary>One bit of small talk and what the other one says back.</summary>
    public class SmallTalkPair
    {
        public string Say = "";
        public string Reply = "";
    }

    /// <summary>
    /// What locals do with a quiet minute, read from Data/idle.json: pottering about near where their day has put them,
    /// talking to themselves, and passing a word with whoever is standing next to them. No history and no feelings:
    /// it is the dressing round the written lives, never a replacement for them, and it never calls the model.
    /// </summary>
    public sealed class IdleSettings
    {
        public const string FileName = "idle.json";

        public bool Enabled = true;
        public int Seed = 2121;

        // ---- Pottering about ----
        /// <summary>Chance in 100 that someone standing at their place takes a turn about it.</summary>
        public int WanderChance = 65;
        /// <summary>How far from their spot, in metres, they potter.</summary>
        public float WanderRadius = 3.2f;
        /// <summary>Seconds they stand at the new spot, least and most.</summary>
        public float[] WanderPause = { 4f, 12f };
        /// <summary>Seconds they stay put between turns about the place, least and most.</summary>
        public float[] WanderRest = { 8f, 26f };
        /// <summary>Walking pace while pottering, as a share of their usual one.</summary>
        public float WanderPace = 0.55f;

        // ---- Talking to themselves ----
        /// <summary>Game minutes: each local gets at most one chance to mutter in each stretch this long.</summary>
        public int MutterMinutes = 12;
        /// <summary>Chance in 100 that the chance is taken.</summary>
        public int MutterChance = 35;
        public List<MutterRule> Mutters = new List<MutterRule>();
        /// <summary>Whole-body fallbacks, by "stand", "sit" and "lean", for an activity no rule knows.</summary>
        public Dictionary<string, List<string>> ByBody = new Dictionary<string, List<string>>();
        /// <summary>For anyone, anywhere: the weather and the month.</summary>
        public List<string> Any = new List<string>();

        // ---- Small talk ----
        /// <summary>Game minutes between one pair of idle words and the next, anywhere in the town.</summary>
        public int SmallTalkGapMinutes = 20;
        public List<SmallTalkPair> SmallTalk = new List<SmallTalkPair>();

        /// <summary>Reads Data/idle.json. A missing file gives locals who stand as before; a broken one says why and gives the same.</summary>
        public static IdleSettings Load(string dataDir, out string problem)
        {
            problem = null;
            if (string.IsNullOrEmpty(dataDir)) return new IdleSettings { Enabled = false };
            string path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return new IdleSettings { Enabled = false };
            try
            {
                var s = Json.Parse<IdleSettings>(File.ReadAllText(path)) ?? new IdleSettings { Enabled = false };
                s.Fill();
                problem = s.Problem();
                if (problem != null) { problem = FileName + ": " + problem; s.Enabled = false; }
                return s;
            }
            catch (Exception e)
            {
                problem = FileName + ": " + e.Message;
                return new IdleSettings { Enabled = false };
            }
        }

        void Fill()
        {
            if (Mutters == null) Mutters = new List<MutterRule>();
            Mutters.RemoveAll(r => r == null);
            foreach (var r in Mutters)
            {
                if (r.Words == null) r.Words = new List<string>();
                if (r.Not == null) r.Not = new List<string>();
                if (r.Lines == null) r.Lines = new List<string>();
            }
            if (ByBody == null) ByBody = new Dictionary<string, List<string>>();
            if (Any == null) Any = new List<string>();
            if (SmallTalk == null) SmallTalk = new List<SmallTalkPair>();
            SmallTalk.RemoveAll(p => p == null || string.IsNullOrWhiteSpace(p.Say));
            WanderPause = Range(WanderPause, 4f, 12f);
            WanderRest = Range(WanderRest, 8f, 26f);
            if (WanderRadius < 0.5f) WanderRadius = 0.5f;
            if (WanderPace < 0.2f) WanderPace = 0.2f;
            MutterMinutes = Math.Max(2, MutterMinutes);
            SmallTalkGapMinutes = Math.Max(1, SmallTalkGapMinutes);
        }

        static float[] Range(float[] r, float least, float most)
        {
            if (r == null || r.Length == 0) return new[] { least, most };
            if (r.Length == 1) return new[] { r[0], r[0] };
            return r[1] < r[0] ? new[] { r[0], r[0] } : new[] { r[0], r[1] };
        }

        /// <summary>What is wrong with the file, or null.</summary>
        public string Problem()
        {
            foreach (var r in Mutters)
            {
                if (r.Words.Count == 0) return "a mutter rule has no words";
                if (r.Lines.Count == 0) return "mutter rule '" + r.Words[0] + "' has no lines";
            }
            foreach (var kv in ByBody)
                if (Array.IndexOf(BodyActions.Bodies, kv.Key) < 0) return "by_body has '" + kv.Key + "', which is not an action";
            if (Any.Count == 0) return "any needs at least one line";
            return null;
        }

        /// <summary>Whether a local is likely to potter, and how often: the same each run. Some people never stand still, some barely move.</summary>
        public bool Potterer(string localId)
        {
            return Enabled && WanderChance > 0 && Pct(Seed, localId, 0) < WanderChance;
        }

        /// <summary>A number 0 to 99, the same every time for the same inputs.</summary>
        public static int Pct(int seed, string text, int salt) { return (int)((uint)Mix(seed, text, salt) % 100u); }

        public static int Mix(int seed, string text, int salt)
        {
            unchecked
            {
                uint h = 2166136261u ^ (uint)seed * 2654435761u ^ (uint)salt * 3266489917u;
                if (text != null) foreach (char c in text) { h ^= c; h *= 16777619u; }
                h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
                return (int)h;
            }
        }

        /// <summary>
        /// What someone says to themselves just now, or null. Decided from who they are and the clock, so the same minute of
        /// the same day gives the same answer however often it is asked, and a save loaded again says the same thing.
        /// body is "stand", "sit", "lean" or "lie". Nobody mutters in their sleep.
        /// </summary>
        public string Mutter(string localId, string activity, string body, double abs)
        {
            if (!Enabled || body == BodyActions.Lie) return null;
            if (!string.IsNullOrEmpty(activity) && BodyActionSettings.HasPhrase(activity, "asleep")) return null;
            int slot = (int)Math.Floor(abs / MutterMinutes);
            if (Pct(Seed, localId, slot * 7 + 1) >= MutterChance) return null;
            var lines = LinesFor(activity, body);
            if (lines.Count == 0) return null;
            return lines[(int)((uint)Mix(Seed, localId, slot * 7 + 3) % (uint)lines.Count)];
        }

        /// <summary>The lines that fit what someone is doing: the first rule that matches, else their body, else anything. Always something when the file is valid.</summary>
        public List<string> LinesFor(string activity, string body)
        {
            foreach (var rule in Mutters)
            {
                if (!HasAny(activity, rule.Words) || HasAny(activity, rule.Not)) continue;
                // A rule's own lines, and now and then the weather as well, so the same three lines do not carry a smoker all day.
                var both = new List<string>(rule.Lines);
                both.AddRange(Any);
                return both;
            }
            List<string> byBody;
            if (!string.IsNullOrEmpty(body) && ByBody.TryGetValue(body, out byBody) && byBody != null && byBody.Count > 0)
            {
                var both = new List<string>(byBody);
                both.AddRange(Any);
                return both;
            }
            return new List<string>(Any);
        }

        static bool HasAny(string text, List<string> phrases)
        {
            foreach (var p in phrases) if (BodyActionSettings.HasPhrase(text, p)) return true;
            return false;
        }
    }

    /// <summary>Idle words between locals: runs from IdleSettings and keeps only what it has to to space them out.</summary>
    public sealed class IdleLife
    {
        public readonly IdleSettings Settings;
        readonly GameSession game;
        double lastTalkAbs = -1e9;
        readonly Dictionary<string, int> talkedSlot = new Dictionary<string, int>();

        public IdleLife(GameSession game, IdleSettings settings)
        {
            this.game = game;
            Settings = settings ?? new IdleSettings { Enabled = false };
        }

        public bool Enabled { get { return Settings.Enabled; } }

        /// <summary>Whether this local is one who potters about their place: the same answer every run.</summary>
        public bool Potters(string localId) { return Settings.Potterer(localId); }

        /// <summary>What a local says to themselves right now, or null. Reads where they are and what they are doing from the town.</summary>
        public string Mutter(string localId)
        {
            if (!Settings.Enabled || !game.Residents.Defs.ContainsKey(localId)) return null;
            double abs = game.Clock.AbsMinute;
            if (game.Residents.IsAway(localId) || game.Residents.IsAsleep(localId, abs)) return null;
            var doing = game.DoingOf(localId);
            var where = game.Residents.WhereIs(localId);
            return Settings.Mutter(localId, where.Activity, doing.Body, abs);
        }

        /// <summary>
        /// Two of those present passing a word, when they have nothing written to say to each other. Null when it is too soon
        /// since the last, or when nobody is awake and on their feet. One pair at a time, and a pair at most once in a few hours.
        /// </summary>
        public LocalExchange SmallTalk(string placeId, IList<string> present)
        {
            if (!Settings.Enabled || Settings.SmallTalk.Count == 0 || present == null || present.Count < 2) return null;
            double abs = game.Clock.AbsMinute;
            if (abs - lastTalkAbs < Settings.SmallTalkGapMinutes) return null;
            var awake = new List<string>();
            foreach (var id in present)
            {
                if (!game.Residents.Defs.ContainsKey(id) || game.Residents.IsAway(id) || game.Residents.IsAsleep(id, abs)) continue;
                if (game.DoingOf(id).Body == BodyActions.Lie) continue;
                awake.Add(id);
            }
            if (awake.Count < 2) return null;
            int slot = (int)Math.Floor(abs / 180.0);
            // The first pair not yet heard this stretch, from a start that differs from place to place and hour to hour.
            int start = (int)((uint)IdleSettings.Mix(Settings.Seed, placeId, (int)Math.Floor(abs / 20.0)) % (uint)awake.Count);
            for (int i = 0; i < awake.Count; i++)
            {
                string a = awake[(start + i) % awake.Count];
                for (int j = 1; j < awake.Count; j++)
                {
                    string b = awake[(start + i + j) % awake.Count];
                    string key = string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a;
                    int seen;
                    if (talkedSlot.TryGetValue(key, out seen) && seen == slot) continue;
                    talkedSlot[key] = slot;
                    lastTalkAbs = abs;
                    var pair = Settings.SmallTalk[(int)((uint)IdleSettings.Mix(Settings.Seed, key, (int)Math.Floor(abs)) % (uint)Settings.SmallTalk.Count)];
                    return new LocalExchange
                    {
                        PlaceId = placeId, From = a, To = b,
                        Line = pair.Say,
                        Answer = string.IsNullOrWhiteSpace(pair.Reply) ? null : pair.Reply,
                        Generic = true,
                    };
                }
            }
            return null;
        }
    }
}
