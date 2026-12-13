using System;
using System.IO;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>The shift worked by hand: orders, baskets, chores, and what Rick makes of a bad day. No graphics, no model.</summary>
    static partial class Tests
    {
        static void ShiftWorkChecks()
        {
            OrdersComeFromTheData();
            AnOrderByHand();
            SlipsAreNoticed();
            HeadDownDoesTheWork();
            TheOilOnTuesday();
            SaveWithABasketDown();
            WorkFilesAreChecked();
        }

        /// <summary>Tyler at the fryer on the first morning, clocked in at six.</summary>
        static GameSession AtTheFryer(string save = null)
        {
            var g = Tyler(new ScriptedLlm(), save);
            Go(g, 1, 360, "diner");
            Check(g.Economy.ClockIn() == null, "he clocks in at six");
            return g;
        }

        static ShiftState Today(GameSession g) { return g.Economy.Shift(g.Clock.Day); }

        static WorkStep StepAt(GameSession g, string station)
        {
            return g.Shift.Steps().Find(s => s.Station == station);
        }

        static void OrdersComeFromTheData()
        {
            var g = Tyler(new ScriptedLlm());
            Check(g.Shift.Has && g.Life.Job.ShiftWork == "diner_fryer", "Tyler's job names its work file and it loads");
            var monday = g.Shift.Scheduled(1);
            Check(monday.Count == 9, "Monday has nine orders: " + monday.Count);
            Check(monday.Exists(t => t.Id == "dani_hash" && t.Minute == 7 * 60 + 24 && t.For == "Dani"), "one of them is Dani's, four minutes after she and Deb sit down");
            Check(monday.Exists(t => t.Id == "walt_fries") && monday.Exists(t => t.Id == "sam_rings"), "Walt and Sam each have one while they are at the counter");
            var again = g.Shift.Scheduled(1);
            bool same = again.Count == monday.Count;
            for (int i = 0; same && i < again.Count; i++) same = again[i].Id == monday[i].Id && again[i].Item == monday[i].Item;
            Check(same, "the same day always gives the same orders");
            Check(g.Shift.Scheduled(2).Count == 6, "Tuesday has only the steady ones: " + g.Shift.Scheduled(2).Count);
            Check(g.Shift.AnchorOf("fryer") == "diner_kitchen" && g.Shift.AnchorOf("pass") == "diner_pass", "the stations are placed by the data");
            Check(!g.Shift.CanSkipShift, "the first shift cannot be skipped whole");
            Check(g.Shift.Steps().Count == 0 && g.Shift.Do("ticket:dani_hash") != null, "nothing can be done off the clock");

            string fryer = g.Life.Job.ShiftWork;
            g.Life.Job.ShiftWork = null;
            Check(!g.Shift.Has && g.Shift.Scheduled(1).Count == 0, "a job that names no work has no orders, even with the fryer's file loaded");
            g.Life.Job.ShiftWork = fryer;

            var none = GameSession.Load(DataRoot(), null, null, new ScriptedLlm(), GameSession.NoLife);
            Check(none.Shift != null && !none.Shift.Has && none.Shift.Steps().Count == 0, "with no life there is no shift work and nothing breaks");
        }

        static void AnOrderByHand()
        {
            var g = AtTheFryer();
            var stop = g.Work(14 * 60, true);
            int guard = 0;
            while (g.Shift.Open().Count == 0 && guard++ < 20) stop = g.Work(14 * 60, true);
            Check(g.Clock.Day == 1 && Math.Abs(g.Clock.MinuteOfDay - 390) < 0.01, "working by hand stops when the first order comes in, at half six: " + TimeUtil.FormatHm(g.Clock.MinuteOfDay));
            Check(stop.Reason == "event" && stop.Entry != null && stop.Entry.Kind == "work" && stop.Entry.Text.Contains("down the rail"), "and he is told what it is");
            var step = StepAt(g, "fryer");
            Check(g.Shift.Steps().Count == 1 && step != null && step.Label.StartsWith("Drop a basket") && step.NotYet == null, "the one thing to do is drop a basket, at the fryer");
            Check(g.Shift.Do(step.Key) == null && Today(g).Tickets[0].Stage == "down", "the basket goes down");
            Check(StepAt(g, "fryer").NotYet != null && g.Shift.Do(step.Key) == "Not done yet.", "it cannot come up before it is done");

            stop = g.Work(14 * 60, true);
            Check(Math.Abs(g.Clock.MinuteOfDay - 392) < 0.01 && stop.Entry != null && stop.Entry.Text.Contains("basket is done"), "two minutes later the oil goes quiet and he is told");
            Check(g.Shift.Do(step.Key) == null && StepAt(g, "fryer") == null && StepAt(g, "pass") != null, "he pulls it, and the next step is at the pass");
            Check(g.Shift.Do(step.Key) == null, "he plates it");
            var s = Today(g);
            Check(s.Served == 1 && s.ByHand == 1 && s.Late == 0 && s.Burnt == 0 && g.Shift.Open().Count == 0, "one order out, by hand, on time");

            // One basket at a time when that is all the kitchen has.
            g.Shift.Def.Baskets = 1;
            Go(g, 1, 7 * 60 + 25, "diner");
            var open = g.Shift.Open();
            Check(open.Count == 2, "by 07:25 the 07:20 order and Dani's are both up: " + open.Count);
            Check(g.Shift.Do("ticket:" + open[0].Id) == null && g.Shift.Do("ticket:" + open[1].Id) == "Both baskets are down.", "a second basket cannot go down when there is only one");

            // Out late.
            Go(g, 1, 7 * 60 + 36, "diner");
            Check(s.Burnt == 1 && Told(g, "gone dark"), "the basket left down while he waited has burnt");
            Check(open[0].Stage == "covered" && s.Covered == 1 && Told(g, "does the hash browns himself"), "and Rick has done the oldest order himself");
            Check(g.Shift.Do("ticket:" + open[1].Id) == null, "Dani's goes down at 07:36");
            Go(g, 1, 7 * 60 + 38, "diner");
            Check(g.Shift.Do("ticket:" + open[1].Id) == null && g.Shift.Do("ticket:" + open[1].Id) == null, "and out at 07:38");
            Check(s.Late == 1 && Told(g, "goes out late"), "fourteen minutes is late, and it is said");
        }

        static void SlipsAreNoticed()
        {
            // He clocks in and stands at the counter all morning.
            var g = AtTheFryer();
            int trust = g.Residents.States["rick"].Trust, warmth = g.Residents.States["rick"].Warmth;
            Go(g, 1, 8 * 60 + 30, "diner");
            var s = Today(g);
            Check(s.Covered == 4 && s.Served == 0, "four orders came in and Rick did all four: " + s.Covered);
            Check(g.Residents.States["rick"].Trust == trust, "he says nothing while the shift is on");
            RunTo(g, 1, 14 * 60 + 5, true);
            Check(s.Status == "worked" && s.Tickets.Count == 0, "the shift still counts as worked, and its orders are cleared away");
            Check(s.Noticed && g.Story.Flag("slow.1") == "4", "the day is marked as a slow one");
            Check(g.Residents.States["rick"].Trust == trust - 2 && g.Residents.States["rick"].Warmth == warmth - 1, "Rick thinks a little less of him");
            Check(Knows(g, "rick", "somewhere else all shift") && Told(g, "Wherever your head was"), "he remembers it, and says one thing while wiping down");

            // Two slips are not a pattern.
            var h = AtTheFryer();
            int before = h.Residents.States["rick"].Trust;
            Go(h, 1, 7 * 60 + 15, "diner");
            RunTo(h, 1, 14 * 60 + 5, true);
            var hs = h.Economy.Shift(1);
            Check(hs.Covered == 1 && !hs.Noticed && h.Residents.States["rick"].Trust == before && h.Story.Flag("slow.1") == null, "one missed order is not noticed");
        }

        static void HeadDownDoesTheWork()
        {
            var g = AtTheFryer();
            int trust = g.Residents.States["rick"].Trust;
            RunTo(g, 1, 14 * 60 + 5, true);
            var s = g.Economy.Shift(1);
            Check(s.Served == 9 && s.ByHand == 0 && s.Covered == 0 && s.Late == 0 && s.Burnt == 0, "skipping the shift does all nine orders unseen: " + s.Served);
            Check(!Told(g, "down the rail") && !Told(g, "flat-top"), "and tells him about none of it");
            Check(s.Chores.Exists(c => c.Id == "scrape" && c.Done && !c.Missed) && !Knows(g, "rick", "flat-top"), "the flat-top is scraped");
            Check(g.Residents.States["rick"].Trust == trust && !s.Noticed, "Rick has nothing to say");
            Check(Told(g, "Mum and Dani") && Told(g, "Walt Marsh"), "the people at the counter still stop the skip");
            Go(g, 2, 5 * 60, g.Life.Home);
            Check(g.Shift.CanSkipShift, "from Tuesday a whole shift can be skipped");

            // Head down part of the way: what was open is finished, and the rest is his.
            var h = AtTheFryer();
            Go(h, 1, 6 * 60 + 31, "diner");
            Check(h.Shift.Open().Count == 1, "an order is up");
            h.Work(7 * 60);
            Check(h.Shift.Open().Count == 0 && h.Economy.Shift(1).Served == 1 && h.Economy.Shift(1).Covered == 0, "going back to the fryer does it");
            Go(h, 1, 7 * 60 + 21, "diner");
            Check(h.Shift.Open().Count == 1, "and the next one waits for him again");

            // The flat-top, by hand and not at all.
            Go(h, 1, 13 * 60 + 31, "diner");
            var step = StepAt(h, "flat_top");
            Check(Told(h, "wants scraping down") && step != null && h.Shift.AnchorOf(step.Station) == "diner_griddle", "at half one the flat-top is wanted");
            Check(h.Shift.Do(step.Key) == null && Told(h, "Scraped, oiled, done") && StepAt(h, "flat_top") == null, "one step and it is done");
            var k = AtTheFryer();
            k.Work(13 * 60 + 20);
            int guard = 0;
            while (k.Clock.MinuteOfDay < 13 * 60 + 20 - 0.01 && guard++ < 50) k.Work(13 * 60 + 20);
            int kt = k.Residents.States["rick"].Trust;
            Go(k, 1, 14 * 60 + 5, "diner");
            Check(Knows(k, "rick", "left the flat-top") && k.Residents.States["rick"].Trust < kt && Told(k, "did not get scraped"), "left undone, Rick scrapes it and remembers");
        }

        static void TheOilOnTuesday()
        {
            var g = Tyler(new ScriptedLlm());
            RunTo(g, 2, 6 * 60, true);
            g.PlayerPlace = "diner";
            Check(g.Clock.Weekday == "Tue" && g.Economy.ClockIn() == null, "Tuesday, six, clocked in");
            g.Work(8 * 60 + 25);
            int guard = 0;
            while (g.Clock.MinuteOfDay < 8 * 60 + 25 - 0.01 && guard++ < 50) g.Work(8 * 60 + 25);
            Check(StepAt(g, "delivery") == null, "the oil is not wanted before half eight");
            Go(g, 2, 8 * 60 + 31, "diner");
            var step = StepAt(g, "delivery");
            Check(Told(g, "on the sidewalk where the driver left it") && step != null && step.Label == "Pick up the oil" && g.Shift.AnchorOf("delivery") == "diner_door", "at half eight it is out front, waiting");
            g.PlayerPlace = "diner_door";
            Check(g.Shift.Do(step.Key) == null && Told(g, "handle that cuts"), "he picks it up out front");
            var down = StepAt(g, "fryer");
            Check(down != null && down.Label == "Set the oil down" && down.Key == step.Key, "and the next step is at the fryer");
            g.PlayerPlace = "diner";
            Check(g.Shift.Do(down.Key) == null && Told(g, "The oil is in.") && Today(g).Chores.Exists(c => c.Id == "oil" && c.Done), "he sets it down and it is done");
            Go(g, 2, 9 * 60 + 35, "diner");
            Check(!Knows(g, "rick", "oil"), "Rick has nothing to remember about the oil");

            var h = Tyler(new ScriptedLlm());
            RunTo(h, 2, 6 * 60, true);
            h.PlayerPlace = "diner";
            h.Economy.ClockIn();
            int trust = h.Residents.States["rick"].Trust;
            Go(h, 2, 9 * 60 + 31, "diner");
            Check(Told(h, "carried the oil in himself") && Knows(h, "rick", "walked past it") && h.Residents.States["rick"].Trust < trust, "walked past, Rick carries it in himself and remembers");
            Check(StepAt(h, "delivery") == null, "and it is no longer there to do");

            var monday = AtTheFryer();
            Go(monday, 1, 8 * 60 + 40, "diner");
            Check(StepAt(monday, "delivery") == null, "there is no oil on a Monday");
        }

        static void SaveWithABasketDown()
        {
            string path = Path.Combine(Path.GetTempPath(), "nf-shift-" + Guid.NewGuid().ToString("N") + ".json");
            var g = AtTheFryer(path);
            Go(g, 1, 6 * 60 + 31, "diner");
            string key = "ticket:" + g.Shift.Open()[0].Id;
            g.Shift.Do(key);
            g.Save();

            var h = Tyler(new ScriptedLlm(), path);
            Check(h.TryLoadSave(), "a save taken with a basket down loads");
            var open = h.Shift.Open();
            Check(h.Economy.OnShift && open.Count == 1 && open[0].Stage == "down", "he is still on shift and the basket is still down");
            h.PlayerPlace = "diner";   // The game layer says where he is standing; the save does not.
            string early = h.Shift.Do(key);
            Check(early == "Not done yet.", "it is no more done than it was: " + early + " at " + h.Clock.Label + ", down at " + open[0].DownAbs);
            Go(h, 1, 6 * 60 + 34, "diner");
            Check(h.Shift.Do(key) == null && h.Shift.Do(key) == null && h.Economy.Shift(1).ByHand == 1, "and it comes up and goes out after the load");
            Go(h, 1, 7 * 60 + 5, "diner");
            Check(h.Economy.Shift(1).Tickets.Count == 1, "the order that already went out does not come in twice");
            File.Delete(path);
        }

        static void WorkFilesAreChecked()
        {
            var g = Tyler(new ScriptedLlm());
            Check(ShiftWork.Validate(g.Shift.Def) == null, "the Lamplight's work file is valid");
            var bad = Json.Parse<ShiftWorkDef>(Json.Write(g.Shift.Def));
            bad.Stations.Remove("pass");
            Check(ShiftWork.Validate(bad) != null, "a work file has to place the pass");
            bad = Json.Parse<ShiftWorkDef>(Json.Write(g.Shift.Def));
            bad.Chores[0].Steps[0].Station = "roof";
            Check(ShiftWork.Validate(bad) != null, "a chore step cannot be at a station that is not placed");
            bad = Json.Parse<ShiftWorkDef>(Json.Write(g.Shift.Def));
            bad.Cover = bad.Patience;
            Check(ShiftWork.Validate(bad) != null, "Rick cannot cover an order before it is late");
            bad = Json.Parse<ShiftWorkDef>(Json.Write(g.Shift.Def));
            bad.Orders.Add(new OrderDef { Id = "walt_fries", Time = "09:00", Item = "fries" });
            Check(ShiftWork.Validate(bad) != null, "two orders cannot share an id");
        }
    }
}
