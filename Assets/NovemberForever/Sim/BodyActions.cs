using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    /// <summary>
    /// What a local's body is doing while they are where their day puts them. Worked out from the
    /// written activity of the schedule block by the rules in body_actions.json, so a new local
    /// gets it from the words alone; a block may also say it outright with "body" and "hands".
    /// The game layer turns it into a seat, a pose and something in the hand. No graphics here.
    /// </summary>
    public sealed class Doing
    {
        /// <summary>The whole body: "stand", "sit", "lie" or "lean".</summary>
        public string Body = BodyActions.Stand;
        /// <summary>The arms, over whatever the body does: "none", "smoke", "drink", "eat", "phone", "read" or "carry".</summary>
        public string Hands = BodyActions.NoHands;
        /// <summary>What is in the hand, by name, or empty: "cigarette", "mug", "bottle", "glass", "phone", "paper", "bag".</summary>
        public string Prop = "";
        /// <summary>How they get there: "walk", or "run" for someone out running.</summary>
        public string Pace = "walk";

        public override string ToString() { return Body + (Hands == BodyActions.NoHands ? "" : " + " + Hands) + (Prop.Length > 0 ? " (" + Prop + ")" : "") + (Pace == "run" ? ", running" : ""); }
    }

    public static class BodyActions
    {
        public const string Stand = "stand", Sit = "sit", Lie = "lie", Lean = "lean";
        /// <summary>
        /// Sitting on a stool at a counter or a bar, forearms on the top. Not written in the data: the game uses it instead
        /// of "sit" when the seat taken is a counter stool and the body has the clip.
        /// </summary>
        public const string Perch = "perch";
        public const string NoHands = "none";
        /// <summary>Whole-body actions, in the order the Animator numbers them (its Action parameter). Add at the end only.</summary>
        public static readonly string[] Bodies = { Stand, Sit, Lie, Lean, Perch };
        /// <summary>Arm actions, in the order the Animator numbers them (its Hands parameter). Add at the end only.</summary>
        public static readonly string[] HandsList = { NoHands, "smoke", "drink", "eat", "phone", "read", "carry" };

        public static int BodyIndex(string body) { return Math.Max(0, Array.IndexOf(Bodies, body)); }
        public static int HandsIndex(string hands) { return Math.Max(0, Array.IndexOf(HandsList, hands)); }
    }

    /// <summary>One rule: when the activity holds any of Words (and none of Not), it sets the body, the hands, or both.</summary>
    public sealed class BodyRule
    {
        public List<string> Words = new List<string>();
        public List<string> Not = new List<string>();
        /// <summary>Only at these places, when given.</summary>
        public List<string> Places = new List<string>();
        public string Body;
        public string Hands;
        public string Prop;
        /// <summary>"run" for an activity done at a run.</summary>
        public string Pace;
    }

    /// <summary>
    /// How one person sits at a counter: both forearms on the top, or one forearm with the other hand in the lap and the
    /// body turned toward the free side; which foot goes on the stool's ring; and a few degrees of turn of their own.
    /// </summary>
    public sealed class Sitter
    {
        public const string BothArms = "both", OneArm = "one";
        /// <summary>"both" or "one".</summary>
        public string Arms;
        /// <summary>With one arm: "right" or "left", the arm on the counter.</summary>
        public string Arm;
        /// <summary>"right" or "left": the foot on the ring. The other goes toward the floor (or the ring too, if the floor is out of reach).</summary>
        public string Ring;
        /// <summary>Degrees the body turns on the stool, to the sitter's left when positive.</summary>
        public float? Turn;

        /// <summary>Which of the three ways of sitting it is: "both", "one right" or "one left".</summary>
        [Newtonsoft.Json.JsonIgnore]
        public string Pose { get { return Arms == OneArm ? Arms + " " + Arm : Arms; } }

        public override string ToString() { return Arms + (Arms == OneArm ? " (" + Arm + ")" : "") + ", ring " + Ring + ", turn " + (Turn ?? 0f).ToString("0"); }
    }

    public sealed class BodyActionSettings
    {
        public const string FileName = "body_actions.json";

        /// <summary>
        /// How particular people sit at a counter, by local id, over what their id gives them (SitterFor). Any field left out
        /// keeps its own default.
        /// </summary>
        public Dictionary<string, Sitter> Sitters = new Dictionary<string, Sitter>();

        /// <summary>
        /// How someone sits at a counter. With nothing written for them it comes from their id alone, the same every
        /// time, so neighbours at a counter differ without anyone writing it: about half rest both forearms, half one; the
        /// ring foot is either side; and each turns a few degrees their own way. "sitters" in the data wins field by field.
        /// </summary>
        public Sitter SitterFor(string id)
        {
            uint h = Hash(id ?? "");
            var s = new Sitter
            {
                Arms = (h & 1) == 0 ? Sitter.BothArms : Sitter.OneArm,
                Arm = (h & 2) == 0 ? "right" : "left",
                Ring = (h & 4) == 0 ? "right" : "left",
            };
            // Both forearms: a small turn of their own, -8 to 8. One: about 20 degrees toward the free hand's side.
            float own = ((h >> 8) % 17) - 8f;
            s.Turn = s.Arms == Sitter.BothArms ? own : (s.Arm == "right" ? 20f : -20f) + own * 0.4f;
            Sitter w;
            if (id != null && Sitters != null && Sitters.TryGetValue(id, out w) && w != null)
            {
                if (w.Arms == Sitter.BothArms || w.Arms == Sitter.OneArm) s.Arms = w.Arms;
                if (w.Arm == "right" || w.Arm == "left") s.Arm = w.Arm;
                if (w.Ring == "right" || w.Ring == "left") s.Ring = w.Ring;
                if (w.Turn.HasValue) s.Turn = Math.Max(-45f, Math.Min(45f, w.Turn.Value));
                else if (w.Arms != null || w.Arm != null) s.Turn = s.Arms == Sitter.BothArms ? own : (s.Arm == "right" ? 20f : -20f) + own * 0.4f;
            }
            return s;
        }

        /// <summary>
        /// The same, next to other people: when someone beside them already sits the way this one would (taken holds their
        /// Pose), they take another of the three ways, so no two neighbours at a counter hold the same pose. What the data
        /// says for a local is left alone.
        /// </summary>
        public Sitter SitterBeside(string id, ICollection<string> taken)
        {
            var s = SitterFor(id);
            if (taken == null || !taken.Contains(s.Pose) || (id != null && Sitters != null && Sitters.ContainsKey(id))) return s;
            float own = (s.Turn ?? 0f) % 8f;
            var ways = new[]
            {
                new Sitter { Arms = Sitter.OneArm, Arm = s.Arm, Ring = s.Ring, Turn = (s.Arm == "right" ? 20f : -20f) + own * 0.4f },
                new Sitter { Arms = Sitter.OneArm, Arm = s.Arm == "right" ? "left" : "right", Ring = s.Ring, Turn = (s.Arm == "right" ? -20f : 20f) + own * 0.4f },
                new Sitter { Arms = Sitter.BothArms, Arm = s.Arm, Ring = s.Ring, Turn = own },
            };
            foreach (var w in ways) if (!taken.Contains(w.Pose)) return w;
            return s;
        }

        /// <summary>FNV-1a over the id's characters, spread: the same on every machine and every run, unlike string.GetHashCode.</summary>
        static uint Hash(string text)
        {
            uint h = 2166136261;
            foreach (char c in text) { h ^= c; h *= 16777619; }
            h ^= h >> 15; h *= 0x2c1b3c6d; h ^= h >> 12; h *= 0x297a2d39; h ^= h >> 15;
            return h;
        }

        /// <summary>Read top to bottom. The first rule that says anything about the body decides the body; the same for the hands.</summary>
        public List<BodyRule> Rules = new List<BodyRule>();

        /// <summary>
        /// Whether people use the town's seats. While false everyone stands where they would have sat, and the
        /// player is not offered a seat; what each body is doing is still worked out the same. Off in the data
        /// until the seated poses have passed evaluation. The game can be started with -nf-seats to look at them.
        /// In the data "seats" is true, false, or a list of seat kinds (TownSeats' names, such as "seat:stool" and
        /// "bar_stool"): then only those are used and every other kind is as if seats were off.
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        public bool Seats
        {
            get { return seatKinds != null ? seatKinds.Count > 0 : seatsOn; }
            set { seatsOn = value; seatKinds = null; }
        }

        /// <summary>The seat kinds in use, when "seats" is a list; null when it is true or false.</summary>
        [Newtonsoft.Json.JsonIgnore]
        public IList<string> SeatKinds { get { return seatKinds; } }

        /// <summary>May someone sit on a seat of this kind? Always false when seats are off.</summary>
        public bool SeatKindOpen(string kind)
        {
            if (seatKinds == null) return seatsOn;
            return kind != null && seatKinds.Contains(kind);
        }

        bool seatsOn = true;
        List<string> seatKinds;

        [Newtonsoft.Json.JsonProperty("seats")]
        Newtonsoft.Json.Linq.JToken SeatsData
        {
            get { return seatKinds != null ? (Newtonsoft.Json.Linq.JToken)new Newtonsoft.Json.Linq.JArray(seatKinds) : new Newtonsoft.Json.Linq.JValue(seatsOn); }
            set
            {
                seatKinds = null;
                if (value == null) return;
                if (value.Type == Newtonsoft.Json.Linq.JTokenType.Boolean) seatsOn = (bool)value;
                else if (value.Type == Newtonsoft.Json.Linq.JTokenType.Array)
                {
                    seatKinds = new List<string>();
                    foreach (var k in value) if (k.Type == Newtonsoft.Json.Linq.JTokenType.String) seatKinds.Add((string)k);
                    seatsOn = seatKinds.Count > 0;
                }
                else throw new FormatException("\"seats\" is true, false or a list of seat kinds");
            }
        }

        public static BodyActionSettings Load(string dataDir, out string problem)
        {
            problem = null;
            if (string.IsNullOrEmpty(dataDir)) return new BodyActionSettings();
            string path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return new BodyActionSettings();
            try
            {
                var s = Json.Parse<BodyActionSettings>(File.ReadAllText(path)) ?? new BodyActionSettings();
                if (s.Rules == null) s.Rules = new List<BodyRule>();
                if (s.Sitters == null) s.Sitters = new Dictionary<string, Sitter>();
                s.Rules.RemoveAll(r => r == null);
                foreach (var r in s.Rules)
                {
                    if (r.Words == null) r.Words = new List<string>();
                    if (r.Not == null) r.Not = new List<string>();
                    if (r.Places == null) r.Places = new List<string>();
                }
                return s;
            }
            catch (Exception e)
            {
                problem = FileName + " could not be read, so everyone just stands: " + e.Message;
                return new BodyActionSettings();
            }
        }

        /// <summary>
        /// What someone doing this is doing with their body. body and hands are what the schedule
        /// block says outright, when it does; they win over the rules.
        /// </summary>
        public Doing For(string activity, string place, string body = null, string hands = null)
        {
            var doing = new Doing();
            bool bodySet = false, handsSet = false;
            if (!string.IsNullOrEmpty(body) && Array.IndexOf(BodyActions.Bodies, body) >= 0) { doing.Body = body; bodySet = true; }
            if (!string.IsNullOrEmpty(hands) && Array.IndexOf(BodyActions.HandsList, hands) >= 0) { doing.Hands = hands; handsSet = true; }
            string text = activity ?? "";
            foreach (var rule in Rules)
            {
                bool wantsBody = !bodySet && !string.IsNullOrEmpty(rule.Body);
                bool wantsHands = !handsSet && !string.IsNullOrEmpty(rule.Hands);
                bool wantsPace = rule.Pace == "run" && doing.Pace != "run";
                if (!wantsBody && !wantsHands && !wantsPace) continue;
                if (rule.Places.Count > 0 && !rule.Places.Contains(place ?? "")) continue;
                if (!HasAny(text, rule.Words) || HasAny(text, rule.Not)) continue;
                if (wantsPace) doing.Pace = "run";
                if (wantsBody && Array.IndexOf(BodyActions.Bodies, rule.Body) >= 0) { doing.Body = rule.Body; bodySet = true; }
                if (wantsHands && Array.IndexOf(BodyActions.HandsList, rule.Hands) >= 0)
                {
                    doing.Hands = rule.Hands; handsSet = true;
                    doing.Prop = rule.Prop ?? "";
                }
            }
            // Hands a block names outright still hold what the rules give those hands: a cigarette for "smoke".
            if (doing.Hands != BodyActions.NoHands && doing.Prop.Length == 0)
                foreach (var rule in Rules)
                    if (rule.Hands == doing.Hands && !string.IsNullOrEmpty(rule.Prop)) { doing.Prop = rule.Prop; break; }
            // Nobody holds a cup over their face lying down.
            if (doing.Body == BodyActions.Lie) { doing.Hands = BodyActions.NoHands; doing.Prop = ""; }
            return doing;
        }

        static bool HasAny(string text, List<string> phrases)
        {
            foreach (var p in phrases) if (HasPhrase(text, p)) return true;
            return false;
        }

        /// <summary>Whole words only, any case: "tea" is not in "steam", "bed" is not in "bedroom".</summary>
        public static bool HasPhrase(string text, string phrase)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(phrase)) return false;
            int at = 0;
            while ((at = text.IndexOf(phrase, at, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                int end = at + phrase.Length;
                bool startOk = at == 0 || !char.IsLetterOrDigit(text[at - 1]);
                bool endOk = end >= text.Length || !char.IsLetterOrDigit(text[end]);
                if (startOk && endOk) return true;
                at++;
            }
            return false;
        }
    }
}
