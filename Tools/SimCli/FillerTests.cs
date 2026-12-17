using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    static partial class Tests
    {
        static readonly string[] MovingKinds = { "walk" };

        /// <summary>The rest of the population: named people on routines who are never talked to and never call the model.</summary>
        static void FillerChecks()
        {
            var g = Town(new ScriptedLlm(), 11);
            var f = g.Fillers;
            Check(f != null && f.Problem == null, "fillers.json loads clean: " + (f == null ? "no fillers" : f.Problem ?? "ok"));
            if (f == null || f.Count == 0) { Check(false, "there are fillers to check"); return; }
            Check(f.Count >= 40, "the town has at least forty people besides the locals: " + f.Count);
            var friends = Enumerable.Range(0, f.Count).Where(i => f.KnowsPlayer(i)).ToList();
            Check(friends.Count > 0 && friends.Count < f.Count && friends.All(i => f.Def(i).Knows.Contains("player")) && !f.KnowsPlayer(-1) && !f.KnowsPlayer(f.Count),
                "some of them know the player and get a name over them, the rest are strangers: " + friends.Count + " of " + f.Count);

            // ---- Who they are ----
            var localNames = new HashSet<string>(g.Residents.Defs.Values.Select(d => d.Name.Split(' ').Last()), StringComparer.OrdinalIgnoreCase);
            if (g.Self != null) localNames.Add(g.Self.Name);
            Check(Enumerable.Range(0, f.Count).All(i => !localNames.Contains(f.Def(i).Name)), "no filler shares a first name with a local");
            string written = string.Join("\n", Directory.GetFiles(Path.Combine(Path.GetDirectoryName(EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 6)), "Assets", "StreamingAssets", "Data", "locals"), "*.json").Select(File.ReadAllText));
            var taken = Enumerable.Range(0, f.Count).Where(i => System.Text.RegularExpressions.Regex.IsMatch(written, "\\b" + f.Def(i).Name + "\\b")).Select(i => f.Def(i).Name).ToList();
            Check(taken.Count == 0, "no filler has the name of someone the locals' files already speak of: " + string.Join(", ", taken));
            Check(Enumerable.Range(0, f.Count).Select(i => f.Def(i).Name).Distinct().Count() == f.Count, "every filler has a name of their own");
            Check(Enumerable.Range(0, f.Count).All(i => f.JobOf(i).Length > 0 && f.Def(i).Card.Length > 0), "every filler has a job and one line about them");
            var known = new HashSet<string>(g.World.Locals) { "player" };
            for (int i = 0; i < f.Count; i++) known.Add(f.Def(i).Id);
            var strangers = Enumerable.Range(0, f.Count).SelectMany(i => f.Def(i).Knows.Where(k => !known.Contains(k)).Select(k => f.Def(i).Id + " knows " + k)).ToList();
            Check(strangers.Count == 0, "everyone a filler greets by name exists: " + string.Join(", ", strangers));
            var places = new HashSet<string>(g.World.Places.Select(p => p.Id));
            Check(f.Settings.Venues.Keys.All(v => places.Contains(v) || places.Contains(f.Settings.Venues[v].Place)), "every venue is a place the world knows");
            Check(f.Settings.Venues.Keys.All(v => g.Daylight.Rooms.Hours.ContainsKey(v)), "every venue has opening hours in daylight.json");

            // ---- Where they live ----
            var homes = f.Settings.Homes;
            Check(homes.Count >= 100, "the town plan has houses to live in: " + homes.Count + " front doors");
            var lost = Enumerable.Range(0, f.Count).Where(i => f.HomeOf(i) == null && !f.Def(i).Home.StartsWith("flats_")).Select(i => f.Def(i).Id + " at " + f.Def(i).Home).ToList();
            Check(lost.Count == 0, "everyone lives behind a real front door, a house or the flats: " + string.Join(", ", lost));
            var housed = Enumerable.Range(0, f.Count).Where(i => f.HomeOf(i) != null).ToList();
            Check(housed.Count >= f.Count / 2, "at least half of them have a house of their own: " + housed.Count + " of " + f.Count);
            Check(housed.Select(i => f.Def(i).Home).Distinct().Count() == housed.Count, "no two of them have the same house");
            Check(f.Settings.People.GroupBy(p => p.Home).All(grp => !grp.Key.StartsWith("flats_") || grp.Count() <= 4), "no flats door has more than four of them behind it");
            Check(housed.All(i => { var h = f.HomeOf(i); double d = Math.Sqrt(Math.Pow(h.StepX - h.DoorX, 2) + Math.Pow(h.StepZ - h.DoorZ, 2)); return Math.Abs(d - FillerHomes.StepOut) < 0.01; }), "each doorstep is a pace in front of its door");
            {
                // A house the lots file gives outright: lot_272 faces down the map (yaw about 180), so its step is on the low-z side of its wall.
                var h = homes.Find("lot_272");
                Check(h != null && Math.Abs(h.DoorZ - 95.3) < 0.1 && h.StepZ < h.DoorZ - 1.0 && Math.Abs(h.DoorX - (-60.03 + 1.43)) < 0.1, "a door is worked out the way the town builds it: " + (h == null ? "no lot_272" : h.DoorX.ToString("0.00") + ", " + h.DoorZ.ToString("0.00") + " step " + h.StepZ.ToString("0.00")));
            }
            {
                int ends = 0, walksHome = 0, wrongDoor = 0, barNights = 0, homeNights = 0, both = 0;
                for (int i = 0; i < f.Count; i++)
                {
                    bool bar = false, straight = false;
                    for (int d = g.Clock.Day; d < g.Clock.Day + 14; d++)
                    {
                        var steps = f.Day(i, d);
                        if (steps.Any(s => s.Kind == "home" && s.To - s.From >= 120)) ends++;
                        foreach (var s in steps)
                        {
                            if (s.Kind == "walk" && s.Home) { walksHome++; if (s.Spot != f.Def(i).Home) wrongDoor++; }
                            if (s.Kind == "home" && (s.Spot != f.Def(i).Home || s.Visible)) wrongDoor++;
                        }
                        bool drank = steps.Any(s => s.Place == "bar" && s.Kind == "drink");
                        if (drank) { barNights++; bar = true; } else { homeNights++; straight = true; }
                    }
                    if (bar && straight) both++;
                }
                Check(ends == f.Count * 14, "everyone is home for a good stretch of every day of a fortnight, night shift included: " + ends + " of " + f.Count * 14);
                Check(walksHome > f.Count * 14 && wrongDoor == 0, "every walk home is to their own door, and once in they are not seen: " + walksHome + " walks, " + wrongDoor + " wrong");
                Check(both >= 10 && barNights > 0 && homeNights > barNights, "some nights the bar, more nights straight home, the same people doing both: " + both + " people, " + barNights + " bar nights, " + homeNights + " nights in");
            }

            // ---- A week, minute by minute ----
            int day0 = g.Clock.Day;
            double from = GameClock.Abs(day0, Fillers.DayStartsAt), to = from + 7 * GameClock.MinutesPerDay;
            bool whole = true, ordered = true, shut = false, full = false, flicker = false;
            var kinds = new HashSet<string>();
            var seenOut = new HashSet<int>();
            int peakOut = 0, quietOut = int.MaxValue, peakDiner = 0, peakBar = 0;
            for (int i = 0; i < f.Count; i++)
                for (int d = 0; d < 7; d++)
                {
                    var steps = f.Day(i, day0 + d);
                    double start = GameClock.Abs(day0 + d, Fillers.DayStartsAt);
                    if (steps.Count == 0 || Math.Abs(steps[0].From - start) > 1e-6 || Math.Abs(steps[steps.Count - 1].To - (start + GameClock.MinutesPerDay)) > 1e-6) whole = false;
                    for (int k = 0; k < steps.Count; k++)
                    {
                        kinds.Add(steps[k].Kind);
                        if (steps[k].To <= steps[k].From) ordered = false;
                        if (k > 0 && Math.Abs(steps[k].From - steps[k - 1].To) > 1e-6) ordered = false;
                        if (steps[k].To - steps[k].From < 1 && steps[k].Kind != "walk") flicker = true;
                        if (steps[k].Visible) seenOut.Add(i);
                    }
                }
            Check(whole, "every filler's day runs from 04:00 to 04:00 with nothing missing");
            Check(ordered, "the steps of a day follow one another with no gaps and no overlaps");
            Check(!flicker, "nobody does anything for less than a minute");

            string shutWhere = "";
            for (double t = from; t < to; t += 5)
            {
                int outNow = 0;
                var inside = new Dictionary<string, int>();
                for (int i = 0; i < f.Count; i++)
                {
                    var s = f.At(i, t);
                    if (s.Visible) outNow++;
                    if (!s.Inside) continue;
                    int n; inside.TryGetValue(s.Place, out n); inside[s.Place] = n + 1;
                    if (!g.Daylight.RoomOpen(s.Place, GameClock.MinuteOf(t))) { shut = true; shutWhere = f.Def(i).Name + " in " + s.Place + " at " + TimeUtil.FormatHm(GameClock.MinuteOf(t)); }
                }
                foreach (var kv in inside)
                {
                    var venue = f.Settings.Venues[kv.Key];
                    if (kv.Value > venue.Room) full = true;
                    if (kv.Key == "diner") peakDiner = Math.Max(peakDiner, kv.Value);
                    if (kv.Key == "bar") peakBar = Math.Max(peakBar, kv.Value);
                }
                int minute = GameClock.MinuteOf(t);
                if (minute >= 12 * 60 && minute < 13 * 60) peakOut = Math.Max(peakOut, outNow);
                if (minute >= 3 * 60 && minute < 4 * 60) quietOut = Math.Min(quietOut, outNow);
            }
            Check(!shut, "nobody is ever inside a place that is shut: " + shutWhere);
            Check(!full, "no room ever holds more fillers than it has room for");
            Check(peakDiner >= 3 && peakBar >= 3, "the diner and the bar both fill up at some point in the week: " + peakDiner + " and " + peakBar);
            Check(peakOut >= 8, "at midday there are people about: " + peakOut);
            Check(quietOut <= 3, "at three in the morning the streets are all but empty: " + quietOut);
            Check(seenOut.Count == f.Count, "every filler is seen out at some point in the week");
            foreach (var kind in new[] { "order", "eat", "drink", "pay", "work", "browse", "walk", "sit", "home" })
                Check(kinds.Contains(kind), "somebody does this in a week: " + kind);

            // ---- Ordering, eating, drinking, in that order ----
            bool mealsRight = true, drinksRight = true, meals = false, drinks = false;
            for (int i = 0; i < f.Count; i++)
            {
                var steps = f.Day(i, day0);
                for (int k = 0; k < steps.Count; k++)
                {
                    if (steps[k].Kind == "eat")
                    {
                        meals = true;
                        if (k < 2 || steps[k - 2].Kind != "order" || steps[k - 1].Kind != "wait" || k + 1 >= steps.Count || steps[k + 1].Kind != "pay" || steps[k].Item.Length == 0 || steps[k].Item != steps[k - 2].Item) mealsRight = false;
                    }
                    if (steps[k].Kind == "drink")
                    {
                        drinks = true;
                        if (k < 1 || steps[k - 1].Kind != "order" || steps[k].Item.Length == 0) drinksRight = false;
                    }
                }
            }
            Check(meals && mealsRight, "a meal is ordered at the counter, waited for, eaten and paid for, and it is the thing that was ordered");
            Check(drinks && drinksRight, "a drink is ordered before it is drunk");

            // ---- The yard's tides ----
            int yardIn = 0, yardOut = 0, yard = 0;
            for (int i = 0; i < f.Count; i++)
            {
                if (f.Def(i).Role != "yard_first") continue;
                yard++;
                if (f.At(i, GameClock.Abs(day0, 10 * 60)).Kind == "work" && !f.At(i, GameClock.Abs(day0, 10 * 60)).Visible) yardIn++;
                if (f.At(i, GameClock.Abs(day0, 14 * 60 + 2)).Visible) yardOut++;
            }
            Check(yard > 0 && yardIn == yard, "the first shift is through the yard gate and out of sight at ten in the morning: " + yardIn + " of " + yard);
            Check(yardOut == yard, "and all of them come out onto the street at two: " + yardOut + " of " + yard);

            // ---- The same day twice, and a different day ----
            var again = Town(new ScriptedLlm(), 11);
            bool same = true, differs = false;
            for (int i = 0; i < f.Count; i++)
            {
                var a = f.Day(i, day0 + 1); var b = again.Fillers.Day(i, day0 + 1);
                if (a.Count != b.Count) { same = false; continue; }
                for (int k = 0; k < a.Count; k++) if (a[k].Kind != b[k].Kind || a[k].Spot != b[k].Spot || a[k].From != b[k].From || a[k].Item != b[k].Item) same = false;
                var c = f.Day(i, day0 + 2);
                if (c.Count != a.Count || c.Where((s, k) => s.Kind != a[k].Kind || s.From - GameClock.MinutesPerDay != a[k].From).Any()) differs = true;
            }
            Check(same, "the same day is the same every time it is worked out");
            Check(differs, "but one day is not a copy of the day before");

            // ---- They never crowd the locals out ----
            var small = Town(new ScriptedLlm(), 11);
            small.Fillers.Settings.Venues["diner"].Room = 0;
            small.Fillers.Forget();
            bool anyInside = false;
            for (double t = from; t < from + GameClock.MinutesPerDay; t += 5) if (small.Fillers.Inside("diner", t) > 0) anyInside = true;
            Check(!anyInside, "a room with no space left gets no fillers at all");
            int lunch = (int)GameClock.Abs(day0, 12 * 60 + 15);
            int localsAtLunch = g.Residents.Defs.Keys.Count(id => g.Residents.WhereIs(id, lunch).Place == "diner");
            Check(f.Inside("diner", lunch) + localsAtLunch <= f.Settings.Venues["diner"].Room + 1, "locals count toward the room first: " + localsAtLunch + " locals and " + f.Inside("diner", lunch) + " fillers in the diner at 12:15");

            // ---- Walking takes as long as the town says ----
            var far = Town(new ScriptedLlm(), 11);
            far.Fillers.Distance = (a, b) => 400;
            far.Fillers.Forget();
            int nearWalk = f.WalkMinutes("diner_counter", "bar_counter"), farWalk = far.Fillers.WalkMinutes("diner_counter", "bar_counter");
            Check(farWalk > nearWalk && farWalk >= 20, "a walk is as long as the distance the town gives: " + nearWalk + " minutes by default, " + farWalk + " for 400 metres");

            // ---- What they say ----
            int lineKinds = f.Settings.Lines.Kinds();
            Check(lineKinds >= 20, "there are at least twenty kinds of line: " + lineKinds);
            int stosh = f.IndexOf("stosh");
            double morning = GameClock.Abs(day0, 8 * 60);
            Check(stosh >= 0 && f.BrushOff(stosh, morning) == f.BrushOff(stosh, morning), "spoken to, a filler answers with one line, the same one at the same moment");
            Check(stosh >= 0 && f.Def(stosh).Own.Contains(f.BrushOff(stosh, morning)), "someone with lines of their own uses them: " + f.BrushOff(stosh, morning));
            var answers = new HashSet<string>();
            for (int i = 0; i < f.Count; i++) answers.Add(f.BrushOff(i, morning));
            Check(answers.Count >= 15, "they do not all brush the player off the same way: " + answers.Count + " different answers");
            bool named = false, plain = false, silent = false;
            for (int h = 0; h < 48 && stosh >= 0; h++)
            {
                string known1 = f.Hello(stosh, "marcus", "Marcus", morning + h * 60), stranger = f.Hello(stosh, "priya", "Priya", morning + h * 60);
                if (known1 != null && known1.Contains("Marcus")) named = true;
                if (stranger != null && !stranger.Contains("Priya")) plain = true;
                if (known1 == null || stranger == null) silent = true;
            }
            Check(named, "a filler greets someone they know by name");
            Check(plain, "and someone they do not, without one");
            Check(silent, "and does not say hello every single time");
            bool orders = false, filled = true;
            for (int i = 0; i < f.Count; i++)
                foreach (var s in f.Day(i, day0))
                {
                    string line = f.Says(i, s);
                    if (line == null) continue;
                    if (line.Contains("{")) filled = false;
                    if (s.Kind == "order" && line.IndexOf(s.Item, StringComparison.OrdinalIgnoreCase) >= 0) orders = true;
                    if (char.IsLower(line[0])) filled = false;
                }
            Check(orders && filled, "ordering, they ask for the thing by name, with nothing left unfilled");
            Check(Enumerable.Range(0, f.Count).All(i => f.Describe(f.At(i, morning)).Length > 0 && !f.Describe(f.At(i, morning)).Contains("{")), "what each one is doing can be put in words");

            // ---- No model, and nothing the town's own life notices ----
            int callsBefore = g.Meter.Calls;
            for (double t = from; t < from + GameClock.MinutesPerDay; t += 30) for (int i = 0; i < f.Count; i++) { f.At(i, t); f.Remark(i, t); }
            Check(g.Meter.Calls == callsBefore, "a whole day of fillers makes no model calls");

            // ---- A broken file switches them off and says why ----
            string dir = Path.Combine(Path.GetTempPath(), "nf-fillers-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, FillerSettings.FileName), "{ \"people\": [ { \"id\": \"x\", \"name\": \"X\", \"role\": \"nobody\", \"home\": \"h\", \"look\": { \"base\": \"kyle\" } } ] }");
            string problem;
            var broken = FillerSettings.Load(dir, out problem);
            Check(!broken.Enabled && problem != null && problem.Contains("nobody"), "a person with a role that does not exist turns the fillers off and says so: " + problem);
            var none = FillerSettings.Load(Path.Combine(dir, "missing"), out problem);
            Check(!none.Enabled && problem == null, "no fillers.json at all is a town without fillers, not an error");
            Directory.Delete(dir, true);
        }
    }
}
