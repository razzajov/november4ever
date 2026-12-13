using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    // ---- How a playthrough ends: the character leaves town, or dies. Nothing else ends it. ----

    /// <summary>The end of a playthrough. Saved, so a finished game stays finished.</summary>
    public class EndingState
    {
        /// <summary>"left" or "died".</summary>
        public string Kind;
        /// <summary>The way out taken, or what the character died of.</summary>
        public string Way;
        /// <summary>The local who went too, or empty.</summary>
        public string With = "";
        public int Day;
        public int Minute;
        public string Title = "";
        /// <summary>What the ending shows, in order: how it went, then the people left behind, then what was left unpaid.</summary>
        public List<string> Lines = new List<string>();
    }

    /// <summary>What is said about one person at the end, by whether they were told to their face.</summary>
    public class PersonLines
    {
        /// <summary>Story flags that must hold for these lines to be the ones used. The first entry that holds and has the line wins.</summary>
        public List<string> If;
        public string Told;
        public string Untold;
        /// <summary>When they are the one who came along.</summary>
        public string With;
        /// <summary>When the character died.</summary>
        public string Died;
    }

    /// <summary>The wording and limits of the ending, from ways_out.json.</summary>
    public class EndingDef
    {
        /// <summary>How many people who are owed nothing and were promised nothing still get a line. People with lines written for them come first.</summary>
        public int MaxPeople = 5;
        /// <summary>Warmth at or above which someone gets a line without being owed anything.</summary>
        public int KnownAbove = 55;
        public string TitleLeft = "You left {town}.";
        public string TitleDied = "{me} died in {town}.";
        public string Told = "{name} heard it from you.";
        public string Untold = "{name} hears it from someone else.";
        public string With = "{name} is beside you.";
        public string Died = "{name} is told.";
        public string Plan = "You were due at {place} on {weekday} at {time}.";
        public string Owed = "You still owed {amount} for {label}.";
        public string Waiting = "{name} is at {place} at {time} on {weekday} with a bag. Nobody comes.";
        public string Money = "You go with {amount}.";
        public string Debts = "{amount} stays behind, unpaid.";
        public string Last = "November goes on.";
        /// <summary>Lines written for particular people, by life id and then local id.</summary>
        public Dictionary<string, Dictionary<string, List<PersonLines>>> Lives = new Dictionary<string, Dictionary<string, List<PersonLines>>>();
    }

    public static class Endings
    {
        /// <summary>
        /// Writes the ending from the state of the game: who was close, who was told, who was
        /// promised something, and who is owed. opening is how it went, in a line or two.
        /// </summary>
        public static EndingState Build(GameSession g, EndingDef def, string kind, string way, string with, List<string> opening, ICollection<string> told, AlongState leftWaiting)
        {
            def = def ?? new EndingDef();
            double now = g.Clock.AbsMinute;
            var end = new EndingState { Kind = kind, Way = way ?? "", With = with ?? "", Day = g.Clock.Day, Minute = GameClock.MinuteOf(now) };
            end.Title = Fill.In(kind == "died" ? def.TitleDied : def.TitleLeft, "town", g.World.TownName, "me", g.Player.Name);
            if (opening != null) foreach (var line in opening) if (!string.IsNullOrWhiteSpace(line)) end.Lines.Add(line.Trim());

            Dictionary<string, List<PersonLines>> written = null;
            if (g.Life != null) def.Lives.TryGetValue(g.Life.Id ?? "", out written);

            var tied = new List<KeyValuePair<int, string>>();
            var close = new List<KeyValuePair<int, string>>();
            var closeWritten = new List<KeyValuePair<int, string>>();
            foreach (var id in g.Residents.Defs.Keys)
            {
                var local = g.Residents.Defs[id];
                var state = g.Residents.States[id];
                List<PersonLines> own = null;
                if (written != null) written.TryGetValue(id, out own);

                bool isWith = id == with;
                bool wasTold = told != null && told.Contains(id);
                string which = isWith ? "with" : kind == "died" ? "died" : wasTold ? "told" : "untold";
                string authored = Written(g, own, which);
                string line = authored ?? (isWith ? def.With : kind == "died" ? def.Died : wasTold ? def.Told : def.Untold);
                line = Fill.In(line, "name", local.Name, "me", g.Player.Name);

                var ties = new List<string>();
                if (!isWith)
                {
                    if (leftWaiting != null && leftWaiting.Local == id)
                        line = Fill.In(def.Waiting, "name", local.Name, "place", g.Residents.PlaceName(leftWaiting.Place),
                            "time", TimeUtil.FormatHm(leftWaiting.Minute), "weekday", Weekday(g, leftWaiting.Day));
                    foreach (var p in state.Plans)
                        if (p.Status == "pending" && GameClock.Abs(p.Day, p.Minute) > now)
                            ties.Add(Fill.In(def.Plan, "place", g.Residents.PlaceName(p.Place), "weekday", Weekday(g, p.Day), "time", TimeUtil.FormatHm(p.Minute)));
                    if (g.Life != null)
                    {
                        // Several debts of the same name, such as two months of rent, are said once.
                        var labels = new List<string>();
                        var sums = new Dictionary<string, long>();
                        foreach (var due in g.Life.Owed)
                        {
                            long left = due.To == id ? g.Economy.Remaining(due.Id) : 0;
                            if (left <= 0) continue;
                            if (!sums.ContainsKey(due.Label)) { sums[due.Label] = 0; labels.Add(due.Label); }
                            sums[due.Label] += left;
                        }
                        foreach (var label in labels) ties.Add(Fill.In(def.Owed, "amount", Money.Format(sums[label]), "label", label));
                    }
                }
                bool waiting = leftWaiting != null && leftWaiting.Local == id;
                if (ties.Count > 0) line += " " + string.Join(" ", ties);

                int weight = state.Warmth * 2 + state.Trust;
                if (isWith) end.Lines.Add(line);
                else if (ties.Count > 0 || waiting) tied.Add(new KeyValuePair<int, string>(weight, line));
                else if (state.Warmth >= def.KnownAbove) (authored != null ? closeWritten : close).Add(new KeyValuePair<int, string>(weight, line));
            }

            // Everyone owed or promised something is named. After them, the closest few.
            tied.Sort((a, b) => b.Key.CompareTo(a.Key));
            close.Sort((a, b) => b.Key.CompareTo(a.Key));
            closeWritten.Sort((a, b) => b.Key.CompareTo(a.Key));
            closeWritten.AddRange(close);
            var people = new List<KeyValuePair<int, string>>(tied);
            for (int i = 0; i < closeWritten.Count && i < def.MaxPeople; i++) people.Add(closeWritten[i]);
            people.Sort((a, b) => b.Key.CompareTo(a.Key));
            foreach (var p in people) end.Lines.Add(p.Value);

            if (kind != "died" && g.Economy != null && g.Economy.Cents > 0) end.Lines.Add(Fill.In(def.Money, "amount", Money.Format(g.Economy.Cents)));
            long owed = g.Economy == null ? 0 : g.Economy.TotalOwed();
            if (owed > 0) end.Lines.Add(Fill.In(def.Debts, "amount", Money.Format(owed)));
            if (!string.IsNullOrWhiteSpace(def.Last)) end.Lines.Add(def.Last);
            return end;
        }

        /// <summary>The line written for this person for this case, from the first entry whose conditions hold and that has one. Null when there is none.</summary>
        static string Written(GameSession g, List<PersonLines> own, string which)
        {
            if (own == null) return null;
            foreach (var lines in own)
            {
                if (lines == null || !g.Story.Holds(lines.If)) continue;
                string line = which == "with" ? lines.With : which == "died" ? lines.Died : which == "told" ? lines.Told : lines.Untold;
                if (!string.IsNullOrWhiteSpace(line)) return line;
            }
            return null;
        }

        static string Weekday(GameSession g, int day)
        {
            return Fill.Weekday(g.Clock.Weekdays[(Math.Max(1, day) - 1) % g.Clock.Weekdays.Length]);
        }
    }

    /// <summary>Small helpers for the wording kept in data files.</summary>
    public static class Fill
    {
        /// <summary>Replaces {key} with its value. Pairs are key, value, key, value.</summary>
        public static string In(string template, params string[] pairs)
        {
            if (string.IsNullOrEmpty(template)) return "";
            string s = template;
            for (int i = 0; i + 1 < pairs.Length; i += 2) s = s.Replace("{" + pairs[i] + "}", pairs[i + 1] ?? "");
            return s;
        }

        public static string Weekday(string shortName)
        {
            switch (shortName)
            {
                case "Mon": return "Monday";
                case "Tue": return "Tuesday";
                case "Wed": return "Wednesday";
                case "Thu": return "Thursday";
                case "Fri": return "Friday";
                case "Sat": return "Saturday";
                case "Sun": return "Sunday";
                default: return shortName ?? "";
            }
        }

    }

    public static class DataFile
    {
        /// <summary>Reads one settings file from the data folder. Null when it is missing; a bad file is an error.</summary>
        public static T Read<T>(string dataDir, string fileName) where T : class
        {
            if (string.IsNullOrEmpty(dataDir)) return null;
            string path = Path.Combine(dataDir, fileName);
            if (!File.Exists(path)) return null;
            try { return Json.Parse<T>(File.ReadAllText(path)); }
            catch (Exception e) { throw new InvalidDataException(fileName + ": " + e.Message); }
        }
    }

    /// <summary>Chance that plays the same way again from the same save. No shared random state.</summary>
    public static class Chance
    {
        /// <summary>0 to 99, the same every time for the same seed, slot and key.</summary>
        public static int Roll(int seed, long slot, string key)
        {
            unchecked
            {
                uint h = 2166136261;
                h = (h ^ (uint)seed) * 16777619;
                h = (h ^ (uint)slot) * 16777619;
                h = (h ^ (uint)(slot >> 32)) * 16777619;
                foreach (char c in key ?? "") h = (h ^ c) * 16777619;
                h ^= h >> 15; h *= 2246822519; h ^= h >> 13;
                return (int)(h % 100);
            }
        }
    }

    /// <summary>
    /// Money owed that the game itself adds while a life is played: the next month's rent, a
    /// hospital bill. They join the life's own list so the wallet treats them like any other.
    /// </summary>
    public static class RuntimeDues
    {
        public static void Ensure(GameSession g, DueDef def)
        {
            if (g.Life == null || def == null || string.IsNullOrEmpty(def.Id)) return;
            foreach (var d in g.Life.Owed) if (d.Id == def.Id) return;
            g.Life.Owed.Add(def);
        }
    }
}
