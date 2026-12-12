using System.Linq;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    static partial class Tests
    {
        /// <summary>The observer's feed (F8 in the game): what it records, how it words it, and what it leaves out.</summary>
        static void TownWatchChecks()
        {
            var g = Town(new ScriptedLlm(), 11);
            var watch = g.Watch;
            Check(watch != null && watch.Entries.All(e => e.Kind == "plan"), "the observer's feed starts with nothing but the day's arrangements");
            Check(g.Town.Settings.WatchLines.ContainsKey("friction") && g.Town.Settings.MoodWords["sigh"] == "low", "the feed's wording comes from town_life.json, with defaults for what it leaves out");

            TownTo(g, g.Clock.Day + 3, 6 * 60);
            var meetings = watch.Entries.Where(e => e.Kind == "warm" || e.Kind == "friction" || e.Kind == "meetup" || e.Kind == "small" || e.Kind == "made_up" || e.Kind == "comfort" || e.Kind == "friction_player").ToList();
            Check(meetings.Count > 0, "three days of the town fill the feed with meetings");
            Check(meetings.All(e => !e.Text.Contains(": " + e.Kind + " at")), "meetings are put in words, not as the debug log has them");
            Check(meetings.All(e => e.Detail.Contains(" feels ")), "each meeting says where the two now stand");
            Check(watch.Entries.All(e => e.Text.Length > 0 && !e.Text.Contains("{")), "every line is filled in");
            Check(watch.Entries.Count(e => e.Kind != "mood" && e.Kind != "said") == g.Town.State.Log.Count || g.Town.State.Log.Count == TownLife.MaxLog, "everything the town did is in the feed");

            string someone = meetings[0].A;
            var mine = watch.Latest(50, someone, true);
            Check(mine.Count > 0 && mine.All(e => e.Involves(someone)), "following one local shows only what involves them");
            Check(watch.Latest(500).All(e => !TownWatch.IsSmallTalk(e.Kind)), "small talk is left out unless asked for");

            // A mood that changes while the clock runs is news; one that changed over a long jump is not.
            var state = g.Residents.States["deb"];
            string other = state.Mood == "hurt" ? "warm" : "hurt";
            state.Mood = other;
            g.Clock.AdvanceMinutes(5); g.Tick();
            var last = watch.Entries.LastOrDefault(e => e.Kind == "mood" && e.A == "deb");
            Check(last != null && last.Text.Contains(g.Town.Settings.MoodWords[other]), "a local's mood changing shows in the feed: " + (last == null ? "nothing" : last.Text));
            int before = watch.Entries.Count(e => e.Kind == "mood");
            state.Mood = other == "hurt" ? "warm" : "hurt";
            g.Clock.AdvanceMinutes(8 * 60); g.Tick();
            Check(watch.Entries.Count(e => e.Kind == "mood") == before, "moods that moved over a sleep or a long wait are not reported one by one");

            watch.Said("deb", "tyler", "diner", "Eat something.");
            Check(watch.Entries.Last().Kind == "said" && watch.Entries.Last().Text == "Deb to Tyler: \"Eat something.\"", "a line locals say to each other out loud goes in the feed as said");
            Check(watch.Entries.Count <= TownWatch.MaxEntries, "the feed keeps a bounded number of entries");
        }
    }
}
