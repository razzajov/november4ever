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
        public const string NoHands = "none";
        /// <summary>Whole-body actions, in the order the Animator numbers them (its Action parameter). Add at the end only.</summary>
        public static readonly string[] Bodies = { Stand, Sit, Lie, Lean };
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

    public sealed class BodyActionSettings
    {
        public const string FileName = "body_actions.json";

        /// <summary>Read top to bottom. The first rule that says anything about the body decides the body; the same for the hands.</summary>
        public List<BodyRule> Rules = new List<BodyRule>();

        /// <summary>
        /// Whether people use the town's seats. While false everyone stands where they would have sat, and the
        /// player is not offered a seat; what each body is doing is still worked out the same. Off in the data
        /// until the seated poses have passed evaluation. The game can be started with -nf-seats to look at them.
        /// </summary>
        public bool Seats = true;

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
