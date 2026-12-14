using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- The first moments: read from Data/onboarding.json. One quiet key hint at a time, gone for good once the key is used. ----

    /// <summary>
    /// One key hint. It is offered while every word in When describes the moment, and it is
    /// retired once the player has done what Learn names, or has had it in front of them long enough.
    /// </summary>
    public class HintDef
    {
        public string Id;
        /// <summary>The key, as it is printed: "W A S D", "Tab". Empty for a line with no key.</summary>
        public string Keys = "";
        public string Text = "";
        /// <summary>What has to be true of the moment. A word starting with ! has to be untrue.</summary>
        public List<string> When = new List<string>();
        /// <summary>Story flags that have to hold, as everywhere else in a life file.</summary>
        public List<string> If;
        /// <summary>What the player does that retires this. Left out, it is the hint's own id.</summary>
        public string Learn;
        /// <summary>How many times they do it before the hint goes.</summary>
        public int Times = 1;
        /// <summary>Real seconds the moment has to last before the hint is offered, so nothing is said to someone already doing it.</summary>
        public double After;
        /// <summary>Real seconds on screen, in total, after which it stops being offered whether or not they did it. 0 uses the file's give_up.</summary>
        public double GiveUp;
    }

    /// <summary>One thing a step says, once the player has stalled on it this many real seconds. Later lines are plainer.</summary>
    public class StepLine
    {
        public double After;
        public string Text = "";
    }

    /// <summary>
    /// One thing to do in a life's first moments, written in the life file under guide. The first
    /// step that is not done and fits is the one the player is told about, more plainly the longer
    /// they leave it. Conditions are story flags, or now.word for what is true of the moment.
    /// </summary>
    public class StepDef
    {
        public string Id;
        /// <summary>All of these have to hold for the step to be the current one.</summary>
        public List<string> If;
        /// <summary>Any one of these holding finishes the step for good.</summary>
        public List<string> Done = new List<string>();
        public List<StepLine> Lines = new List<StepLine>();
    }

    /// <summary>One line of the list of keys on the pause menu.</summary>
    public class KeyLine
    {
        public string Keys = "";
        public string Text = "";
    }

    public class OnboardingDef
    {
        public bool Enabled = true;
        /// <summary>Real seconds a hint can be on screen, in total, before it is dropped unlearned.</summary>
        public double GiveUp = 40;
        /// <summary>Real seconds of nothing after one hint goes before the next is offered.</summary>
        public double Gap = 2.5;
        /// <summary>In order: the first one that fits the moment is the one shown.</summary>
        public List<HintDef> Hints = new List<HintDef>();
        /// <summary>The player's keys, listed on the pause menu.</summary>
        public List<KeyLine> Keys = new List<KeyLine>();
        /// <summary>Our own keys for looking under the game, listed apart from the player's.</summary>
        public List<KeyLine> Tools = new List<KeyLine>();

        public const string FileName = "onboarding.json";

        public static OnboardingDef Load(string dataDir)
        {
            var def = DataFile.Read<OnboardingDef>(dataDir, FileName) ?? new OnboardingDef { Enabled = false };
            string problem = def.Problem();
            if (problem != null) throw new System.IO.InvalidDataException(FileName + ": " + problem);
            return def;
        }

        /// <summary>What is wrong with the file, or null.</summary>
        public string Problem()
        {
            var seen = new HashSet<string>();
            foreach (var h in Hints)
            {
                if (string.IsNullOrWhiteSpace(h.Id)) return "a hint has no id";
                if (!seen.Add(h.Id)) return "two hints are called '" + h.Id + "'";
                if (string.IsNullOrWhiteSpace(h.Text)) return "hint '" + h.Id + "' has no text";
                if (h.When == null || h.When.Count == 0) return "hint '" + h.Id + "' has no when, so it would always be on screen";
                if (h.Times < 1) return "hint '" + h.Id + "' has times below 1";
                if (h.After < 0 || h.GiveUp < 0) return "hint '" + h.Id + "' has a time below 0";
            }
            if (GiveUp <= 0) return "give_up has to be above 0";
            return null;
        }
    }

    /// <summary>
    /// Which hint, if any, fits this moment. The game says what is true of the moment and what the
    /// player has just done; this decides, and remembers in the story flags, which are saved.
    /// </summary>
    public sealed class Onboarding
    {
        readonly GameSession g;
        public readonly OnboardingDef Def;
        readonly Dictionary<string, double> held = new Dictionary<string, double>();
        double quiet;

        /// <summary>The hint on screen now, or null.</summary>
        public HintDef Current { get; private set; }

        public Onboarding(GameSession session, OnboardingDef def)
        {
            g = session;
            Def = def ?? new OnboardingDef { Enabled = false };
        }

        Dictionary<string, string> Flags { get { return g.Story.State.Flags; } }

        static string ActionOf(HintDef h) { return string.IsNullOrEmpty(h.Learn) ? h.Id : h.Learn; }

        /// <summary>How many times the player has done this.</summary>
        public int Count(string action)
        {
            string v; int n;
            return Flags.TryGetValue("used." + action, out v) && int.TryParse(v, out n) ? n : 0;
        }

        /// <summary>The player did something: walked, opened the phone, said a line.</summary>
        public void Used(string action)
        {
            if (string.IsNullOrEmpty(action)) return;
            int n = Count(action);
            if (n < 99) Flags["used." + action] = (n + 1).ToString();
            if (Current != null && Retired(Current)) { Current = null; quiet = Def.Gap; }
        }

        double Shown(HintDef h)
        {
            string v; double s;
            return Flags.TryGetValue("hint." + h.Id, out v) && double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out s) ? s : 0;
        }

        /// <summary>True once a hint will never be offered again.</summary>
        public bool Retired(HintDef h)
        {
            if (Count(ActionOf(h)) >= h.Times) return true;
            return Shown(h) >= (h.GiveUp > 0 ? h.GiveUp : Def.GiveUp);
        }

        static bool Fits(HintDef h, ICollection<string> moment)
        {
            foreach (var word in h.When)
            {
                if (string.IsNullOrEmpty(word)) continue;
                bool not = word[0] == '!';
                if (moment.Contains(not ? word.Substring(1) : word) == not) return false;
            }
            return true;
        }

        /// <summary>
        /// Called as real time passes with the words that describe the moment. Returns the hint to
        /// show, or null. A hint already up stays up while it still fits, so two never trade places.
        /// </summary>
        public HintDef Pick(ICollection<string> moment, double seconds)
        {
            if (!Def.Enabled || moment == null) { Current = null; return null; }
            seconds = Math.Max(0, seconds);

            HintDef ready = null;
            foreach (var h in Def.Hints)
            {
                bool fits = !Retired(h) && Fits(h, moment) && g.Story.Holds(h.If);
                double t;
                held.TryGetValue(h.Id, out t);
                t = fits ? t + seconds : 0;
                held[h.Id] = t;
                if (fits && ready == null && t >= h.After) ready = h;
            }

            if (Current != null && (Retired(Current) || held[Current.Id] <= 0)) { Current = null; quiet = Def.Gap; }
            if (Current == null)
            {
                if (quiet > 0) { quiet -= seconds; return null; }
                Current = ready;
            }
            if (Current != null)
            {
                double shown = Shown(Current) + seconds;
                Flags["hint." + Current.Id] = shown.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            }
            return Current;
        }

        // ---- What to do now: the life's own first steps, said more plainly the longer they are left ----

        string stepId;
        double stalled;
        /// <summary>How plain the line on screen is: 0 for a step's first line, 1 for its second, and so on.</summary>
        public int StepLevel { get; private set; }

        bool Now(string condition, ICollection<string> moment)
        {
            if (string.IsNullOrWhiteSpace(condition)) return true;
            string c = condition.Trim();
            bool not = c[0] == '!';
            string word = not ? c.Substring(1).Trim() : c;
            if (word.StartsWith("now.", StringComparison.Ordinal)) return moment.Contains(word.Substring(4)) != not;
            return Conditions.Holds(c, Flags);
        }

        /// <summary>
        /// The line that says what to do now, or null. Time only counts against the player while
        /// the moment is "free": nobody is hurried through a conversation or a menu.
        /// </summary>
        public string Step(ICollection<string> moment, double seconds)
        {
            StepLevel = 0;
            if (!Def.Enabled || g.Life == null || g.Life.Guide == null || moment == null) return null;
            StepDef current = null;
            foreach (var step in g.Life.Guide)
            {
                if (string.IsNullOrEmpty(step.Id) || Flags.ContainsKey("step." + step.Id)) continue;
                bool done = false;
                foreach (var d in step.Done) if (Now(d, moment)) done = true;
                if (done) { Flags["step." + step.Id] = "done"; continue; }
                bool fits = true;
                if (step.If != null) foreach (var c in step.If) if (!Now(c, moment)) fits = false;
                if (fits) { current = step; break; }
            }
            if (current == null) { stepId = null; stalled = 0; return null; }
            if (current.Id != stepId) { stepId = current.Id; stalled = 0; }
            if (moment.Contains("free")) stalled += Math.Max(0, seconds);

            string text = null;
            for (int i = 0; i < current.Lines.Count; i++)
                if (stalled >= current.Lines[i].After) { text = current.Lines[i].Text; StepLevel = i; }
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }

        /// <summary>The step the player is on, or null.</summary>
        public string StepId { get { return stepId; } }

        /// <summary>Hints not yet retired, for the debug view and the tests.</summary>
        public List<string> Open()
        {
            var list = new List<string>();
            foreach (var h in Def.Hints) if (!Retired(h)) list.Add(h.Id);
            return list;
        }
    }
}
