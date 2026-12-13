using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- The work of a job: read from Data/shiftwork/<id>.json, never changed at runtime. ----

    /// <summary>
    /// What a shift is made of when it is worked by hand: orders that come in at the pace of the
    /// counter, and a few chores with a time they are wanted by. There is no score. The boss
    /// notices a pattern of slips, not a single one.
    /// </summary>
    public class ShiftWorkDef
    {
        /// <summary>For this many days from the start of the life, a whole shift cannot be skipped: each order has to be done.</summary>
        public int HandsOnDays = 1;
        /// <summary>Minutes a basket takes in the oil before it can come up.</summary>
        public int Cook = 2;
        /// <summary>Minutes a done basket can be left down before it burns.</summary>
        public int Hold = 3;
        /// <summary>Minutes from an order coming in to it going out before it counts as late.</summary>
        public int Patience = 10;
        /// <summary>Minutes from an order coming in before the boss does it himself.</summary>
        public int Cover = 15;
        /// <summary>How many baskets can be down at once.</summary>
        public int Baskets = 2;
        /// <summary>How many slips in one shift before the boss says something.</summary>
        public int Noticed = 3;
        /// <summary>Where each station is, as an anchor in the town: "fryer", "pass" and whatever the chores name.</summary>
        public Dictionary<string, string> Stations = new Dictionary<string, string>();
        /// <summary>The steady orders of a busy stretch.</summary>
        public List<RoundDef> Rounds = new List<RoundDef>();
        /// <summary>Orders for someone in particular, on their day.</summary>
        public List<OrderDef> Orders = new List<OrderDef>();
        public List<ChoreDef> Chores = new List<ChoreDef>();

        /// <summary>What the player is told. {item} and {for} are filled in.</summary>
        public string OrderNote = "Order up: {item}.";
        public string OrderForNote = "Order up: {item}, for {for}.";
        public string ReadyNote = "The basket is done.";
        public string BurnNote = "The basket has gone dark. It goes in the bin.";
        public string LateNote = "It goes out late.";
        public string CoverNote = "The order is done. You did not do it.";
        /// <summary>What happens when the slips add up. Left empty, the boss cools a little and remembers the day.</summary>
        public List<EffectDef> OnNoticed = new List<EffectDef>();
    }

    public class RoundDef
    {
        public string From;
        public string To;
        /// <summary>Minutes between orders.</summary>
        public int Every = 30;
        /// <summary>What comes off the fryer, taken in turn.</summary>
        public List<string> Items = new List<string>();
        /// <summary>Weekdays it runs on. Empty for every working day.</summary>
        public List<string> Days = new List<string>();
    }

    public class OrderDef
    {
        public string Id;
        /// <summary>The day of the life it comes in on, or 0 for every working day.</summary>
        public int Day;
        public string Time;
        /// <summary>Who it is for, as the played character would say it: "Walt", "Mum's table".</summary>
        public string For = "";
        public string Item;
        public List<string> If;
        /// <summary>Told instead of the usual order line.</summary>
        public string Note;
    }

    public class ChoreDef
    {
        public string Id;
        public string Label;
        /// <summary>Weekdays it is wanted on. Empty for every working day.</summary>
        public List<string> Days = new List<string>();
        public string From;
        public string By;
        public List<string> If;
        /// <summary>Told when it becomes wanted.</summary>
        public string Note;
        public List<ChoreStep> Steps = new List<ChoreStep>();
        public string DoneNote;
        public string MissedNote;
        public List<EffectDef> OnMissed = new List<EffectDef>();
    }

    public class ChoreStep
    {
        public string Station;
        /// <summary>What the player is offered there: "Pick up the oil".</summary>
        public string Label;
        /// <summary>Told once it is done.</summary>
        public string Note;
    }

    // ---- State: lives on the day's ShiftState, so it is saved with the wallet. ----

    public class TicketState
    {
        public string Id;
        /// <summary>The minute of the day it came in.</summary>
        public int Minute;
        public string Item;
        public string For = "";
        /// <summary>"up" waiting for a basket, "down" in the oil, "basket" in hand, "served", or "covered" when the boss did it.</summary>
        public string Stage = "up";
        public double DownAbs;
        public bool ReadyTold;
        /// <summary>Told when it came in, instead of the usual order line.</summary>
        public string Note;
    }

    public class ChoreState
    {
        public string Id;
        /// <summary>How many of its steps are done.</summary>
        public int Step;
        public bool Done;
        public bool Missed;
    }

    /// <summary>One thing the player could do right now, and the station it is done at.</summary>
    public sealed class WorkStep
    {
        /// <summary>Hand this back to Do.</summary>
        public string Key;
        public string Station;
        public string Label;
        /// <summary>Null when it can be done now; otherwise why not yet.</summary>
        public string NotYet;
    }

    /// <summary>
    /// The shift worked by hand. The game layer asks Steps what can be done and where, and calls
    /// Do when the player does it. Everything else runs on the clock: orders come in, a basket left
    /// down burns, an order left too long is done by the boss. Skipping time on shift does the
    /// work unseen, as it always did.
    /// </summary>
    public sealed class ShiftWork
    {
        readonly GameSession g;
        /// <summary>The work of the played character's job, or null when the job has none written.</summary>
        public ShiftWorkDef Def;
        /// <summary>The name of the file Def was read from. The work only applies while the job still names it.</summary>
        public string DefId;
        bool headDown;

        public ShiftWork(GameSession session) { g = session; }

        public bool Has { get { return Def != null && g.Life != null && g.Life.Job != null && g.Life.Job.ShiftWork == DefId; } }

        ShiftState Today { get { return Has && g.Economy.OnShift ? g.Economy.Shift(g.Economy.WorkingDay) : null; } }

        /// <summary>Whether a whole shift can be skipped today. Not in the first days: the player does the job before they are let off it.</summary>
        public bool CanSkipShift
        {
            get { return !Has || g.Clock.Day >= g.Life.StartDay + Def.HandsOnDays; }
        }

        /// <summary>Orders that have come in and not gone out, oldest first.</summary>
        public List<TicketState> Open()
        {
            var list = new List<TicketState>();
            var s = Today;
            if (s == null) return list;
            foreach (var t in s.Tickets) if (IsOpen(t)) list.Add(t);
            return list;
        }

        static bool IsOpen(TicketState t) { return t.Stage == "up" || t.Stage == "down" || t.Stage == "basket"; }

        /// <summary>The town anchor a station stands at, or null when the work file does not place it.</summary>
        public string AnchorOf(string station)
        {
            string anchor;
            return Has && station != null && Def.Stations.TryGetValue(station, out anchor) ? anchor : null;
        }

        // ---- What the player can do ----

        /// <summary>Everything that could be done right now, orders first and oldest first.</summary>
        public List<WorkStep> Steps()
        {
            var steps = new List<WorkStep>();
            var s = Today;
            if (s == null) return steps;
            double now = g.Clock.AbsMinute;
            int down = 0;
            foreach (var t in s.Tickets) if (t.Stage == "down") down++;
            foreach (var t in s.Tickets)
            {
                if (t.Stage == "up")
                    steps.Add(new WorkStep { Key = "ticket:" + t.Id, Station = "fryer", Label = "Drop a basket of " + t.Item, NotYet = down >= Def.Baskets ? "Both baskets are down." : null });
                else if (t.Stage == "down")
                    steps.Add(new WorkStep { Key = "ticket:" + t.Id, Station = "fryer", Label = "Pull the " + t.Item, NotYet = now < t.DownAbs + Def.Cook ? "Not done yet." : null });
                else if (t.Stage == "basket")
                    steps.Add(new WorkStep { Key = "ticket:" + t.Id, Station = "pass", Label = "Plate the " + t.Item + (t.For.Length > 0 ? " for " + t.For : "") });
            }
            foreach (var c in s.Chores)
            {
                if (c.Done || c.Missed) continue;
                var def = Chore(c.Id);
                if (def == null || c.Step >= def.Steps.Count) continue;
                steps.Add(new WorkStep { Key = "chore:" + c.Id, Station = def.Steps[c.Step].Station, Label = def.Steps[c.Step].Label });
            }
            return steps;
        }

        /// <summary>Do one step. Returns what is wrong, or null when it was done. The game layer checks the player is at the station.</summary>
        public string Do(string key)
        {
            var s = Today;
            if (s == null) return "You are not on the clock.";
            if (key == null) return "There is nothing to do.";
            double now = g.Clock.AbsMinute;
            if (key.StartsWith("ticket:", StringComparison.Ordinal))
            {
                if (g.PlayerPlace != g.Life.Job.Place) return "You have to be at " + g.Residents.PlaceName(g.Life.Job.Place) + ".";
                string id = key.Substring(7);
                var t = s.Tickets.Find(x => x.Id == id);
                if (t == null || !IsOpen(t)) return "That order has gone.";
                if (t.Stage == "up")
                {
                    int down = 0;
                    foreach (var other in s.Tickets) if (other.Stage == "down") down++;
                    if (down >= Def.Baskets) return "Both baskets are down.";
                    t.Stage = "down"; t.DownAbs = now; t.ReadyTold = false;
                    return null;
                }
                if (t.Stage == "down")
                {
                    if (now < t.DownAbs + Def.Cook) return "Not done yet.";
                    if (now > t.DownAbs + Def.Cook + Def.Hold) { Burn(s, t); return "It has burnt."; }
                    t.Stage = "basket";
                    return null;
                }
                t.Stage = "served";
                s.Served++; s.ByHand++;
                if (now > GameClock.Abs(s.Day, t.Minute) + Def.Patience) { s.Late++; g.Story.Tell("work", Def.LateNote); }
                return null;
            }
            if (key.StartsWith("chore:", StringComparison.Ordinal))
            {
                string id = key.Substring(6);
                var c = s.Chores.Find(x => x.Id == id);
                var def = Chore(id);
                if (c == null || def == null || c.Done || c.Missed) return "That is not wanted now.";
                g.Story.Tell("work", def.Steps[c.Step].Note);
                c.Step++;
                if (c.Step >= def.Steps.Count) { c.Done = true; g.Story.Tell("work", def.DoneNote); }
                return null;
            }
            return "There is nothing to do.";
        }

        // ---- On the clock ----

        /// <summary>Called once a game minute. Brings orders in, burns what was left down, and lets the boss cover what was left.</summary>
        public void Advance(double now)
        {
            var s = Today;
            if (s == null) return;
            int from, to;
            if (!g.Economy.ShiftOn(s.Day, out from, out to)) return;
            int minute = GameClock.DayOf(now) > s.Day ? to : GameClock.MinuteOf(now);

            foreach (var due in Scheduled(s.Day))
            {
                if (due.Minute < s.InMinute || due.Minute > minute || due.Minute >= to) continue;
                if (s.Tickets.Exists(x => x.Id == due.Id)) continue;
                s.Tickets.Add(due);
                if (headDown) { due.Stage = "served"; s.Served++; continue; }
                string note = !string.IsNullOrEmpty(due.Note) ? due.Note : due.For.Length > 0 ? Def.OrderForNote : Def.OrderNote;
                g.Story.Tell("work", Fill(note, due), true, s.Day, due.Minute);
            }

            foreach (var t in s.Tickets)
            {
                if (!IsOpen(t)) continue;
                if (t.Stage == "down" && now > t.DownAbs + Def.Cook + Def.Hold) Burn(s, t);
                else if (t.Stage == "down" && !t.ReadyTold && now >= t.DownAbs + Def.Cook) { t.ReadyTold = true; g.Story.Tell("work", Def.ReadyNote, true); }
                if (now >= GameClock.Abs(s.Day, t.Minute) + Def.Cover)
                {
                    t.Stage = "covered";
                    s.Covered++;
                    g.Story.Tell("work", Fill(Def.CoverNote, t));
                }
            }

            foreach (var def in Def.Chores)
            {
                if (!WantedOn(def, s.Day)) continue;
                int start = TimeUtil.ParseHm(def.From), by = TimeUtil.ParseHm(def.By);
                var c = s.Chores.Find(x => x.Id == def.Id);
                if (c == null)
                {
                    if (minute < start || minute >= by) continue;
                    c = new ChoreState { Id = def.Id };
                    s.Chores.Add(c);
                    if (headDown) c.Done = true;
                    else g.Story.Tell("work", def.Note, true, s.Day, Math.Max(start, s.InMinute));
                }
                if (!c.Done && !c.Missed && minute >= by) Miss(s, c, def, by);
            }
        }

        /// <summary>Head down: everything open is done unseen, and so is whatever comes in until Raise.</summary>
        public void Lower()
        {
            headDown = true;
            var s = Today;
            if (s == null) return;
            foreach (var t in s.Tickets) if (IsOpen(t)) { t.Stage = "served"; s.Served++; }
            foreach (var c in s.Chores) if (!c.Missed) c.Done = true;
        }

        public void Raise() { headDown = false; }

        /// <summary>The shift is over. What was left is counted, and the boss says something if the day was bad.</summary>
        public void Close(ShiftState s, int outMinute)
        {
            if (!Has || s == null) return;
            foreach (var def in Def.Chores)
            {
                if (!WantedOn(def, s.Day) || TimeUtil.ParseHm(def.From) > outMinute) continue;
                var c = s.Chores.Find(x => x.Id == def.Id);
                if (c == null) { c = new ChoreState { Id = def.Id }; s.Chores.Add(c); }
                if (!c.Done && !c.Missed) Miss(s, c, def, outMinute);
            }
            s.Tickets.Clear();
            int slips = s.Covered + s.Late + s.Burnt;
            if (slips < Def.Noticed || s.Noticed) return;
            s.Noticed = true;
            g.Story.Set("slow." + s.Day, slips.ToString());
            if (Def.OnNoticed.Count > 0) { g.Story.Apply(Def.OnNoticed, s.Day, outMinute); return; }
            string boss = g.Life.Job.Boss;
            if (string.IsNullOrEmpty(boss) || !g.Residents.States.ContainsKey(boss)) return;
            g.Residents.Adjust(boss, -1, -2, null);
            g.Residents.AddFact(boss, g.Player.Name + " was behind all shift on day " + s.Day + ": " + s.Covered + " orders I did myself, " + s.Late + " out late, " + s.Burnt + " baskets burnt.", "life", false, s.Day, outMinute);
        }

        void Burn(ShiftState s, TicketState t)
        {
            t.Stage = "up";
            s.Burnt++;
            g.Story.Tell("work", Def.BurnNote);
        }

        void Miss(ShiftState s, ChoreState c, ChoreDef def, int minute)
        {
            c.Missed = true;
            g.Story.Tell("work", def.MissedNote, false, s.Day, minute);
            g.Story.Apply(def.OnMissed, s.Day, minute);
        }

        ChoreDef Chore(string id) { return Def.Chores.Find(x => x.Id == id); }

        bool WantedOn(ChoreDef def, int day)
        {
            string weekday = g.Clock.Weekdays[(day - 1) % g.Clock.Weekdays.Length];
            return (def.Days.Count == 0 || def.Days.Contains(weekday)) && g.Story.Holds(def.If);
        }

        static string Fill(string note, TicketState t)
        {
            return (note ?? "").Replace("{item}", t.Item ?? "").Replace("{for}", t.For ?? "");
        }

        /// <summary>Every order of one day, in time order. The same day always gives the same orders, so a save loads into the same shift.</summary>
        public List<TicketState> Scheduled(int day)
        {
            var list = new List<TicketState>();
            if (!Has) return list;
            string weekday = g.Clock.Weekdays[(day - 1) % g.Clock.Weekdays.Length];
            for (int r = 0; r < Def.Rounds.Count; r++)
            {
                var round = Def.Rounds[r];
                if (round.Days.Count > 0 && !round.Days.Contains(weekday)) continue;
                int from = TimeUtil.ParseHm(round.From), to = TimeUtil.ParseHm(round.To);
                int n = 0;
                for (int m = from; m < to; m += Math.Max(5, round.Every), n++)
                    list.Add(new TicketState { Id = "r" + r + "_" + m, Minute = m, Item = round.Items[(day + n) % round.Items.Count] });
            }
            foreach (var o in Def.Orders)
            {
                if (o.Day != 0 && o.Day != day) continue;
                if (!g.Story.Holds(o.If)) continue;
                list.Add(new TicketState { Id = o.Id, Minute = TimeUtil.ParseHm(o.Time), Item = o.Item, For = o.For ?? "", Note = o.Note });
            }
            list.Sort((a, b) => a.Minute.CompareTo(b.Minute));
            return list;
        }

        /// <summary>Returns what is wrong with a work file, or null when it is usable.</summary>
        public static string Validate(ShiftWorkDef def)
        {
            if (def == null) return "is empty";
            if (!def.Stations.ContainsKey("fryer") || !def.Stations.ContainsKey("pass")) return "stations must place the fryer and the pass";
            if (def.Cook < 1 || def.Hold < 1 || def.Baskets < 1) return "cook, hold and baskets must be at least 1";
            if (def.Cover <= def.Patience) return "cover must be longer than patience";
            foreach (var r in def.Rounds)
            {
                if (TimeUtil.ParseHm(r.From) < 0 || TimeUtil.ParseHm(r.To) <= TimeUtil.ParseHm(r.From)) return "a round has hours that are not a valid time range";
                if (r.Items.Count == 0) return "a round needs at least one item";
            }
            var ids = new HashSet<string>();
            foreach (var o in def.Orders)
            {
                if (string.IsNullOrEmpty(o.Id) || !ids.Add("order." + o.Id)) return "every order needs its own id (" + o.Id + ")";
                if (TimeUtil.ParseHm(o.Time) < 0 || string.IsNullOrEmpty(o.Item)) return "order '" + o.Id + "' needs a time and an item";
            }
            foreach (var c in def.Chores)
            {
                if (string.IsNullOrEmpty(c.Id) || !ids.Add("chore." + c.Id)) return "every chore needs its own id (" + c.Id + ")";
                if (TimeUtil.ParseHm(c.From) < 0 || TimeUtil.ParseHm(c.By) <= TimeUtil.ParseHm(c.From)) return "chore '" + c.Id + "' needs from and by times, in that order";
                if (c.Steps.Count == 0) return "chore '" + c.Id + "' needs at least one step";
                foreach (var step in c.Steps)
                    if (string.IsNullOrEmpty(step.Label) || !def.Stations.ContainsKey(step.Station ?? "")) return "chore '" + c.Id + "' has a step with no label or a station that is not placed";
            }
            return null;
        }
    }
}
