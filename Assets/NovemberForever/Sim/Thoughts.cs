using System.Collections.Generic;

namespace NovemberForever.Sim
{
    /// <summary>One line a local said, with what they privately thought behind it.</summary>
    public class ThoughtEntry
    {
        public string LocalId;
        public string When;
        public bool ByText;
        /// <summary>For a text: when the answer reaches the player's phone. The thought comes first.</summary>
        public string Arrives;
        /// <summary>What the player had just said or texted. Empty when the local spoke first.</summary>
        public string After;
        public string Say;
        public string Think;
        public string Mood;
        /// <summary>The feel the model gave, and what the game let it count for.</summary>
        public int Feel, FeelCounted;
        /// <summary>Warmth and trust once this line was applied.</summary>
        public int Warmth, Trust;
        public int WarmthBefore;
        public string Plan;
        /// <summary>What this line said they meant to do about the player afterwards (Intents.Kinds), or null.</summary>
        public string Means;
        public bool Failed;
        /// <summary>Set when this was not said to the player but overheard: who they heard, and where. Say is then what they muttered, if anything.</summary>
        public string Overheard;
        public List<string> Notes = new List<string>();
    }

    /// <summary>
    /// The locals' recent private thoughts, for the in-game thoughts view (T). Kept for this run of
    /// the game only and never saved: memory is the summary and facts, not a transcript.
    /// </summary>
    public sealed class ThoughtLog
    {
        public const int PerLocal = 40;

        readonly Dictionary<string, List<ThoughtEntry>> byLocal = new Dictionary<string, List<ThoughtEntry>>();
        /// <summary>Goes up by one with every entry, so a view knows when to redraw.</summary>
        public int Version { get; private set; }

        public void Add(ThoughtEntry entry)
        {
            List<ThoughtEntry> list;
            if (!byLocal.TryGetValue(entry.LocalId, out list)) byLocal[entry.LocalId] = list = new List<ThoughtEntry>();
            list.Add(entry);
            if (list.Count > PerLocal) list.RemoveAt(0);
            Version++;
        }

        /// <summary>Oldest first. Empty, never null.</summary>
        public IList<ThoughtEntry> For(string localId)
        {
            List<ThoughtEntry> list;
            return localId != null && byLocal.TryGetValue(localId, out list) ? (IList<ThoughtEntry>)list.AsReadOnly() : new ThoughtEntry[0];
        }

        public ThoughtEntry Latest(string localId)
        {
            var list = For(localId);
            return list.Count > 0 ? list[list.Count - 1] : null;
        }

        public void Clear() { byLocal.Clear(); Version++; }
    }
}
