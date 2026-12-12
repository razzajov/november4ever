using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    /// <summary>One thing the observer's feed shows: who, where, when, and a line an onlooker would put it in.</summary>
    public class WatchEntry
    {
        public int Day;
        public int Minute;
        /// <summary>A TownEvent kind ("warm", "friction", "meetup", "stood_up" and so on), "mood", or "said" for a line overheard in the street.</summary>
        public string Kind;
        public string A, B, Place;
        public string Text;
        /// <summary>Where the two now stand with each other, after a meeting; empty otherwise.</summary>
        public string Detail = "";

        public bool Involves(string id) { return id != null && (A == id || B == id); }
    }

    /// <summary>
    /// What the observer mode watches: everything the town's own life does, put the way an onlooker
    /// would see it, plus each local's mood as it changes. It only reads the simulation and changes
    /// nothing. Kept for the session, not saved. Runs without graphics, like the rest of the sim.
    /// </summary>
    public sealed class TownWatch
    {
        public const int MaxEntries = 300;
        /// <summary>A jump of the clock longer than this (sleep, waiting) re-reads everyone's mood without reporting it: overnight changes are not news.</summary>
        public const double JumpMinutes = 90;

        readonly GameSession g;
        public readonly List<WatchEntry> Entries = new List<WatchEntry>();
        /// <summary>Raised for each new entry.</summary>
        public event Action<WatchEntry> Added;

        readonly Dictionary<string, string> moods = new Dictionary<string, string>();
        double lastPoll = -1;

        public TownWatch(GameSession session)
        {
            g = session;
            if (g.Town != null) g.Town.Happened += FromTown;
        }

        TownLifeSettings Settings { get { return g.Town != null ? g.Town.Settings : TownLifeSettings.Defaults(); } }

        string Name(string id)
        {
            LocalDef def;
            return id != null && g.Residents.Defs.TryGetValue(id, out def) ? def.Name : id ?? "";
        }

        string Fill(string text, string a, string b, string place, string mood)
        {
            return text.Replace("{a}", Name(a)).Replace("{b}", Name(b))
                .Replace("{place}", string.IsNullOrEmpty(place) ? "somewhere" : g.Residents.PlaceName(place))
                .Replace("{player}", g.Residents.Player != null ? g.Residents.Player.Name : "you")
                .Replace("{mood}", mood ?? "");
        }

        void FromTown(TownEvent e)
        {
            string line;
            string text = Settings.WatchLines.TryGetValue(e.Kind, out line) && !string.IsNullOrEmpty(line) ? Fill(line, e.A, e.B, e.Place, null) : e.Text;
            string detail = "";
            if (e.A != null && e.B != null && g.Town.Know(e.A, e.B) && e.Kind != "plan" && e.Kind != "word" && e.Kind != "good_word" && e.Kind != "complaint")
                detail = Name(e.A) + " feels " + g.Town.Feel(e.A, e.B) + " toward " + Name(e.B) + ", " + Name(e.B) + " " + g.Town.Feel(e.B, e.A) + " back.";
            Add(new WatchEntry { Day = e.Day, Minute = e.Minute, Kind = e.Kind, A = e.A, B = e.B, Place = e.Place, Text = text, Detail = detail });
            // The meeting moved their moods; that is part of this entry, not news of its own.
            if (e.A != null && g.Residents.States.ContainsKey(e.A)) moods[e.A] = g.Residents.States[e.A].Mood;
            if (e.B != null && g.Residents.States.ContainsKey(e.B)) moods[e.B] = g.Residents.States[e.B].Mood;
        }

        /// <summary>A line two locals said to each other out loud, seen in the game.</summary>
        public void Said(string from, string to, string place, string line)
        {
            if (string.IsNullOrEmpty(line)) return;
            Add(new WatchEntry
            {
                Day = g.Clock.Day, Minute = (int)g.Clock.MinuteOfDay, Kind = "said", A = from, B = to, Place = place,
                Text = Name(from) + " to " + Name(to) + ": \"" + line + "\"",
            });
        }

        /// <summary>Take everyone's mood as it is now without reporting it. For after a save is read.</summary>
        public void Resync() { lastPoll = -1; Poll(); }

        /// <summary>Look for moods that have changed since the last look. Cheap; call as often as the clock moves.</summary>
        public void Poll()
        {
            double now = g.Clock.AbsMinute;
            bool jumped = lastPoll < 0 || now - lastPoll > JumpMinutes;
            lastPoll = now;
            foreach (var kv in g.Residents.States)
            {
                string was, mood = kv.Value.Mood;
                bool known = moods.TryGetValue(kv.Key, out was);
                moods[kv.Key] = mood;
                if (jumped || !known || was == mood) continue;
                string word;
                if (!Settings.MoodWords.TryGetValue(mood ?? "", out word) || string.IsNullOrEmpty(word)) word = mood;
                string line;
                if (!Settings.WatchLines.TryGetValue("mood", out line) || string.IsNullOrEmpty(line)) line = "{a} seems {mood} now.";
                string with = g.Conversation != null && g.Conversation.LocalId == kv.Key ? " (talking with " + Fill("{player}", null, null, null, null) + ")" : "";
                Add(new WatchEntry
                {
                    Day = g.Clock.Day, Minute = (int)g.Clock.MinuteOfDay, Kind = "mood", A = kv.Key,
                    Place = g.Residents.WhereIs(kv.Key).Place, Text = Fill(line, kv.Key, null, null, word) + with,
                });
            }
        }

        void Add(WatchEntry e)
        {
            Entries.Add(e);
            if (Entries.Count > MaxEntries) Entries.RemoveRange(0, Entries.Count - MaxEntries);
            if (Added != null) Added(e);
        }

        /// <summary>The newest entries first, at most count, only those about one local when id is given, and without small talk unless asked.</summary>
        public List<WatchEntry> Latest(int count, string id = null, bool smallTalk = false)
        {
            var list = new List<WatchEntry>();
            for (int i = Entries.Count - 1; i >= 0 && list.Count < count; i--)
            {
                var e = Entries[i];
                if (id != null && !e.Involves(id)) continue;
                if (!smallTalk && IsSmallTalk(e.Kind)) continue;
                list.Add(e);
            }
            return list;
        }

        /// <summary>Kinds that happen all day and drown the rest out.</summary>
        public static bool IsSmallTalk(string kind) { return kind == "small" || kind == "word"; }
    }
}
