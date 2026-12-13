using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    static partial class Tests
    {
        /// <summary>Let the town run to a time with nobody playing: ten game minutes at a go.</summary>
        internal static void TownTo(GameSession g, int day, int minute)
        {
            double target = GameClock.Abs(day, minute);
            while (g.Clock.AbsMinute < target - 0.001)
            {
                g.Clock.AdvanceMinutes(Math.Min(10, target - g.Clock.AbsMinute));
                g.Tick();
            }
        }

        static GameSession Town(ScriptedLlm llm, int seed, string save = null)
        {
            var g = New(llm, save);
            g.Town.Reseed(seed);
            return g;
        }

        static List<string> TownWeek(GameSession g, int days = 7)
        {
            var log = new List<string>();
            g.Town.Happened += e => log.Add(e.Day + " " + e.Minute + " " + e.Kind + " " + e.A + " " + e.B + " " + e.Place);
            TownTo(g, g.Clock.Day + days, 6 * 60);
            return log;
        }

        static async Task TownLifeChecks()
        {
            // ---- How they feel about each other is theirs, and not the same both ways ----
            var llm = new ScriptedLlm();
            var g = Town(llm, 7);
            var town = g.Town;
            Check(town.Know("deb", "tyler") && town.Know("tyler", "deb"), "locals who are in each other's files know each other");
            Check(!town.Know("deb", "deb") && town.Feel("deb", "nobody") == 0, "nobody has a feeling about a stranger");
            bool lopsided = false;
            foreach (var a in g.Residents.Defs.Keys)
                foreach (var b in g.Residents.Defs.Keys)
                    if (a != b && town.Know(a, b) && town.Feel(a, b) != town.Feel(b, a)) lopsided = true;
            Check(lopsided, "how one local feels about another is not always how the other feels back");
            Check(town.Feel("deb", "tyler") >= 60, "Deb's own note about her son starts her close to him");
            Check(town.Standings("deb").Count == 0, "before anything has happened there is nothing new to say about where she stands with people");

            Check(town.Settings.MeetPlaces.Count == town.Settings.MeetPlaces.Distinct().Count() && town.Settings.Lines["warm"].Count == town.Settings.Lines["warm"].Distinct().Count() && town.Settings.Standing.Count == 5, "town_life.json is read as written, nothing doubled");

            // ---- A week with nobody playing: the town lives, and the model is never asked ----
            var feels = new Dictionary<string, int>();
            foreach (var a in g.Residents.Defs.Keys) foreach (var b in g.Residents.Defs.Keys) if (town.Know(a, b)) feels[a + ">" + b] = town.Feel(a, b);
            int warmUp = 0, warmSeen = 0, rowDown = 0, rowSeen = 0, rowUneven = 0;
            town.Happened += e =>
            {
                if (e.B == null || !town.Know(e.A, e.B)) return;
                int ab = town.Feel(e.A, e.B), ba = town.Feel(e.B, e.A), ab0 = feels[e.A + ">" + e.B], ba0 = feels[e.B + ">" + e.A];
                if (e.Kind == "warm" || e.Kind == "meetup") { warmSeen++; if (ab >= ab0 && ba >= ba0 && ab + ba > ab0 + ba0) warmUp++; }
                if (e.Kind == "friction" || e.Kind == "friction_player") { rowSeen++; if (ab < ab0 && ba < ba0) rowDown++; if (ab0 - ab != ba0 - ba) rowUneven++; }
                feels[e.A + ">" + e.B] = ab; feels[e.B + ">" + e.A] = ba;
            };
            var week = TownWeek(g);
            Check(llm.Calls.Count == 0, "a week of the town's own life makes no model call at all");
            Check(town.State.Encounters > 30, "locals who know each other and are in the same place do talk (" + town.State.Encounters + " times in a week)");
            Check(week.Exists(l => l.Contains(" warm ")) && week.Exists(l => l.Contains(" friction")) && week.Exists(l => l.Contains(" small ")), "some meetings are good, some go badly, most are nothing much");
            Check(warmSeen > 0 && warmUp == warmSeen, "a good talk leaves both feeling closer");
            Check(rowSeen > 0 && rowDown == rowSeen && rowUneven == rowSeen, "a row costs both of them, and the one on the receiving end more");
            int around = g.Residents.States.Values.Count(s => s.Around.Count > 0);
            Check(around >= 10, "what happened is in their own notes, a line each (" + around + " locals have some)");
            Check(g.Residents.States.Values.All(s => s.Around.Count <= TownLife.MaxAround), "and only the latest few are kept");
            string someone = g.Residents.States.Values.First(s => s.Around.Count > 0).Id;
            string prompt = g.Conversation.BuildSystemPrompt(someone);
            Check(prompt.Contains("Lately, between you and other people in town:") && prompt.Contains(g.Residents.States[someone].Around[0]), "and it is in their prompt the next time the player talks to them");
            string shifted = g.Residents.Defs.Keys.FirstOrDefault(id => town.Standings(id).Count > 0);
            Check(shifted != null && g.Conversation.BuildSystemPrompt(shifted).Contains("Where you stand with people you know"), "where they now stand with someone reaches the prompt once it has shifted");

            // ---- Meeting up ----
            var plans = week.Where(l => l.Contains(" plan ")).ToList();
            Check(plans.Count >= 3, "close pairs arrange to meet (" + plans.Count + " times in a week)");
            Check(week.Exists(l => l.Contains(" meetup ")), "and they do sit down together");
            bool kidsLeftOut = true, nobodyPulledOffShift = true;
            foreach (var m in town.State.Meetups)
            {
                if (!g.Residents.Defs[m.A].IsAdult || !g.Residents.Defs[m.B].IsAdult) kidsLeftOut = false;
                foreach (var id in new[] { m.A, m.B })
                    foreach (var b in g.Residents.Defs[id].Schedule)
                        if (b.Fixed && TimeUtil.ParseHm(b.To) > m.From && TimeUtil.ParseHm(b.From) < m.To) nobodyPulledOffShift = false;
                var place = g.World.Place(m.Place);
                if (place == null || !place.Public || !place.Visible) nobodyPulledOffShift = false;
            }
            Check(kidsLeftOut, "nobody arranges to meet a child");
            Check(nobodyPulledOffShift, "a meetup never pulls anyone off a shift, and is somewhere public");

            // ---- The same town and the same player go the same way. A different game does not. ----
            var again = TownWeek(Town(new ScriptedLlm(), 7));
            Check(again.SequenceEqual(week), "the same seed with nobody doing anything differently plays out the same");
            var other = TownWeek(Town(new ScriptedLlm(), 8));
            Check(!other.SequenceEqual(week), "a new game does not repeat the last one");

            // What the player has done changes how the town goes, with the same seed.
            var soured = Town(new ScriptedLlm(), 7);
            foreach (var id in new[] { "deb", "tyler", "rick", "dani", "elena" })
            {
                soured.Residents.States[id].Mood = "hurt";
                soured.Residents.States[id].Warmth = 15;
                soured.Residents.States[id].LastTalkAbs = soured.Clock.AbsMinute;
            }
            var souredWeek = TownWeek(soured);
            Check(!souredWeek.SequenceEqual(week), "people the player has hurt have a different week with each other");

            // ---- Standing someone up for the player ----
            var h = Town(new ScriptedLlm(), 7);
            Meetup next = null;
            for (int day = h.Clock.Day; day < h.Clock.Day + 12 && next == null; day++)
            {
                TownTo(h, day + 1, 6 * 60 + 10);
                next = h.Town.State.Meetups.FirstOrDefault(m => m.Day == h.Clock.Day && !m.Closed);
            }
            Check(next != null, "a meetup is on the day's plan from the morning");
            if (next != null)
            {
                Check(h.Residents.WhereIs(next.A, GameClock.Abs(next.Day, next.From + 10)).Place == next.Place
                   && h.Residents.WhereIs(next.B, GameClock.Abs(next.Day, next.From + 10)).Place == next.Place, "both of them will be there at the time");
                // The player asks one of them to be somewhere else right then.
                string elsewhere = new[] { "bus_stop", "bench", "park", "diner" }.First(p => p != next.Place);
                h.Residents.States[next.A].Appointments.RemoveAll(a => a.Day == next.Day);   // they drop it for the player
                var accepted = h.Residents.TryAcceptPlan(next.A, new PlanProposal { Place = elsewhere, Day = "today", Time = TimeUtil.FormatHm(next.From + 10) });
                Check(accepted.Accepted != null, "the player can still make a plan with someone who had one of their own");
                int feelBefore = h.Town.Feel(next.B, next.A), warmthBefore = h.Residents.States[next.B].Warmth;
                TownTo(h, next.Day, next.To + 40);
                Check(h.Town.Feel(next.B, next.A) == feelBefore - 5, "the one left waiting thinks less of the friend who did not come");
                Check(h.Residents.States[next.B].Warmth == warmthBefore - 1, "and a little less of the player, who was the reason");
                Check(h.Residents.States[next.B].Around.Exists(l => l.Contains(h.Player.Name) && l.Contains("never came")), "and remembers why");
                Check(h.Residents.States[next.B].Mood == "hurt", "and it shows");
            }

            // ---- What people think of the player travels between people who are close ----
            var w = Town(new ScriptedLlm(), 7);
            string teller = null, listener = null;
            foreach (var a in w.Residents.Defs.Keys)
                foreach (var b in w.Residents.Defs.Keys)
                    if (teller == null && a != b && w.Town.Know(a, b) && w.Town.Feel(b, a) >= w.Town.Settings.WordBond) { teller = a; listener = b; }
            Check(teller != null, "somebody takes somebody else's word for things");
            w.Clock.Set(2, 11 * 60);
            w.Residents.States[teller].Warmth = 85;
            w.Residents.States[listener].Warmth = 45;
            w.Residents.AddFact(teller, w.Player.Name + " fixed my sink and would not take a cent.", "direct");
            w.Town.SawTogether(teller, listener, "diner");
            var ls = w.Residents.States[listener];
            Check(ls.Warmth == 46, "a good word from someone they trust warms them to the player a little");
            Check(ls.Facts.Exists(f => f.Kind == "gossip" && f.Text.Contains("fixed my sink")), "and what the teller knew about the player is passed on");
            Check(ls.Facts.Exists(f => f.Text.Contains("spoke well of")), "and they remember who said it");
            w.Clock.Set(2, 17 * 60);
            w.Town.SawTogether(teller, listener, "diner");
            Check(ls.Warmth == 46, "but only once in a day");
            w.Clock.Set(3, 11 * 60);
            w.Town.SawTogether(teller, listener, "diner");
            Check(ls.Warmth == 46, "nor again the next day, while the teller still thinks the same");
            w.Clock.Set(4, 11 * 60);
            w.Residents.States[teller].Warmth = 10;
            w.Town.SawTogether(teller, listener, "diner");
            Check(ls.Warmth == 45 && ls.Facts.Exists(f => f.Text.Contains("sore at")), "someone the player has hurt complains to their friends, and it costs the player with them");
            string stranger = w.Residents.Defs.Keys.First(id => id != teller && !w.Town.Know(teller, id));
            int strangerWarmth = w.Residents.States[stranger].Warmth;
            w.Town.SawTogether(teller, stranger, "diner");
            Check(w.Residents.States[stranger].Warmth == strangerWarmth, "people who do not know each other pass nothing on");

            // ---- Overhearing two locals costs nothing ----
            var o = Town(new ScriptedLlm(), 7);
            Check(o.Town.Overheard("deb", "tyler", "diner", "Rick, I can't lose Thursday."), "someone who knows the speaker notes what they heard");
            Check(o.Residents.States["deb"].Overheard.Exists(l => l.Contains("Thursday") && l.Contains("Tyler")), "as it was said");
            string notKnown = o.Residents.Defs.Keys.First(id => id != "tyler" && !o.Town.Know(id, "tyler"));
            Check(!o.Town.Overheard(notKnown, "tyler", "diner", "Rick, I can't lose Thursday."), "a stranger's talk goes in one ear and out the other");

            // The player's own conversations still get a reaction, up to a daily number.
            var b2 = Town(new ScriptedLlm(), 7);
            var b2llm = new ScriptedLlm();
            b2 = Town(b2llm, 7);
            b2.Conversation.OverhearCallsPerDay = 2;
            var lines = new List<HeardLine> { new HeardLine { Speaker = b2.Player.Name, Text = "I can cover it." } };
            for (int i = 0; i < 3; i++) b2llm.Replies.Enqueue(Heard("Hm.", "neutral"));
            await b2.Conversation.Overhear("elena", "diner", lines, true, new[] { "tyler" });
            await b2.Conversation.Overhear("rick", "diner", lines, true, new[] { "tyler" });
            var third = await b2.Conversation.Overhear("deb", "diner", lines, true, new[] { "tyler" });
            Check(b2llm.Calls.Count == 2 && third.Failed && b2.Conversation.OverhearCallsToday == 2, "bystander reactions stop calling the model past the day's number");
            Check(b2.Meter.Calls == 2 && b2.Meter.CharsIn > 1000 && b2.Meter.Summary().Contains("2 model calls"), "the meter counts every call and what it cost");

            // ---- Save and load ----
            string path = Path.Combine(Path.GetTempPath(), "nf-town-" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var s1 = Town(new ScriptedLlm(), 7, path);
                TownTo(s1, 3, 12 * 60);
                s1.Save();
                var s2 = Town(new ScriptedLlm(), 99, path);
                Check(s2.TryLoadSave(), "a save with the town in it loads");
                Check(s2.Town.State.Seed == 7 && s2.Town.State.Encounters == s1.Town.State.Encounters, "the town's own state comes back");
                bool same = true;
                foreach (var a in s1.Residents.Defs.Keys) foreach (var b in s1.Residents.Defs.Keys) if (s1.Town.Feel(a, b) != s2.Town.Feel(a, b)) same = false;
                Check(same, "everyone feels about everyone as they did");
                Check(s2.Residents.States.Values.Sum(s => s.Around.Count) == s1.Residents.States.Values.Sum(s => s.Around.Count), "and remembers the same things");
                TownTo(s1, 5, 6 * 60); TownTo(s2, 5, 6 * 60);
                same = true;
                foreach (var a in s1.Residents.Defs.Keys) foreach (var b in s1.Residents.Defs.Keys) if (s1.Town.Feel(a, b) != s2.Town.Feel(a, b)) same = false;
                Check(same, "and the loaded game carries on the way the saved one would have");
            }
            finally { if (File.Exists(path)) File.Delete(path); }

            // A save from before the town had a life of its own.
            var old = Town(new ScriptedLlm(), 7);
            old.Town.Restore(null);
            Check(old.Town.State.Seed != 0 && old.Town.Feel("deb", "tyler") >= 60, "an older save starts the town's life from how people were written");

            // ---- Nobody is stood in the road ----
            var roads = new Roads();
            string townFile = Path.Combine(Path.GetDirectoryName(EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 6)), "Assets", "StreamingAssets", "Data", "town", "harlan_mills.json");
            foreach (var street in (Newtonsoft.Json.Linq.JArray)Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(townFile))["streets"])
            {
                var pts = street["points"] as Newtonsoft.Json.Linq.JArray;
                if (pts == null || pts.Count < 2) pts = new Newtonsoft.Json.Linq.JArray(street["start"], street["end"]);
                for (int i = 0; i + 1 < pts.Count; i++)
                    roads.Add((double)pts[i][0], (double)pts[i][1], (double)pts[i + 1][0], (double)pts[i + 1][1], (double)street["road_width"]);
            }
            Check(roads.Count >= 10, "the town's streets are read");
            Check(roads.OnRoad(0, 0) && roads.OnRoad(2, 0), "the middle of Mill and Court is in the road");
            Check(roads.OnRoad(14, 2.7), "where the bus driver used to stand is in the road");
            Check(!roads.OnRoad(14, 6.5) && !roads.OnRoad(-9.8, 6.2), "the sidewalk is not");
            double rx = 14, rz = 2.7;
            Check(roads.OffRoad(ref rx, ref rz) && !roads.OnRoad(rx, rz, 0.5) && Math.Abs(rx - 14) < 0.01 && rz > 4 && rz < 6, "someone in a street is put on its nearer kerb");
            rx = 1; rz = 0.5;
            Check(roads.OffRoad(ref rx, ref rz) && !roads.OnRoad(rx, rz, 0.5) && Math.Abs(rx - 1) < 7 && Math.Abs(rz - 0.5) < 7, "someone in a junction is put on the corner");
            rx = 14; rz = 6.5;
            Check(!roads.OffRoad(ref rx, ref rz) && rx == 14 && rz == 6.5, "someone on the sidewalk is left where they are");

            // ---- Places with no spot of their own say where people are last seen ----
            foreach (var id in new[] { "care_home", "corbin_falls_high", "lindqvist_farm_door", "bus" })
            {
                var place = g.World.Place(id);
                Check(place != null && !place.Visible && !string.IsNullOrEmpty(place.At) && g.World.Place(place.At) != null, id + " names somewhere in town people go to instead");
            }
        }
    }
}
