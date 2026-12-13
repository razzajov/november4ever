using System;
using System.Collections.Generic;
using System.Text;

namespace NovemberForever.Sim
{
    /// <summary>Something that has come due on the clock, waiting to be run in time order.</summary>
    public struct Pending
    {
        public double Abs;
        public Action Run;
        public Pending(double abs, Action run) { Abs = abs; Run = run; }
    }

    /// <summary>
    /// The story calendar: flags for what has been decided, the fixed events of each day, the
    /// choices left open with locals, the things in the flat, and what the player has been told.
    /// </summary>
    public sealed class Story
    {
        public const int MaxJournal = 80;
        public const int MaxLately = 4;

        readonly GameSession g;
        public StoryState State = new StoryState();
        /// <summary>Counts up every time something that should stop a wait is told to the player.</summary>
        public int Interrupts { get; private set; }
        public JournalEntry LastInterrupt { get; private set; }

        public Story(GameSession session) { g = session; }

        LifeDef Life { get { return g.Life; } }

        // ---- Flags ----

        public string Flag(string name)
        {
            string v;
            return State.Flags.TryGetValue(name, out v) ? v : null;
        }

        public bool Is(string name, string value) { return Flag(name) == value; }
        public void Set(string name, string value) { State.Flags[name] = value; }
        public bool Holds(List<string> conditions) { return Conditions.Hold(conditions, State.Flags); }

        // ---- Telling the player ----

        public JournalEntry Tell(string kind, string text, bool interrupt, int day, int minute)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            var entry = new JournalEntry { Day = day, Minute = minute, Kind = kind, Text = text.Trim(), Interrupt = interrupt };
            State.Journal.Add(entry);
            State.JournalTotal++;
            while (State.Journal.Count > MaxJournal) State.Journal.RemoveAt(0);
            if (interrupt) { Interrupts++; LastInterrupt = entry; }
            return entry;
        }

        public JournalEntry Tell(string kind, string text, bool interrupt = false)
        {
            return Tell(kind, text, interrupt, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
        }

        /// <summary>Entries the interface has not shown yet, oldest first. seen is how many it has shown in total.</summary>
        public List<JournalEntry> Unseen(int seen)
        {
            var list = new List<JournalEntry>();
            int fresh = Math.Min(State.Journal.Count, Math.Max(0, State.JournalTotal - seen));
            for (int i = State.Journal.Count - fresh; i < State.Journal.Count; i++) list.Add(State.Journal[i]);
            return list;
        }

        // ---- Effects: the one way a life file changes anything ----

        public void Apply(List<EffectDef> effects, int day, int minute, bool notesInterrupt = false)
        {
            if (effects == null) return;
            foreach (var e in effects) Apply(e, day, minute, notesInterrupt);
        }

        public void Apply(EffectDef e, int day, int minute, bool notesInterrupt = false)
        {
            if (e == null || !Holds(e.If)) return;
            if (!string.IsNullOrEmpty(e.Local) && g.Residents.States.ContainsKey(e.Local))
            {
                g.Residents.Adjust(e.Local, e.Warmth, e.Trust, e.Mood);
                if (!string.IsNullOrEmpty(e.Fact)) g.Residents.AddFact(e.Local, e.Fact, "life", true, day, minute);
            }
            if (e.Set != null) foreach (var kv in e.Set) Set(kv.Key, kv.Value);
            if (e.Money != 0) g.Economy.Add(Money.Cents(e.Money), e.MoneyNote ?? "", day, minute);
            if (e.Text != null && !string.IsNullOrEmpty(e.Text.From)) g.Phone.Receive(e.Text.From, e.Text.Text, day, minute, e.Text.Replies, true);
            if (e.Appointment != null) g.Residents.AddAppointment(e.Appointment);
            if (!string.IsNullOrEmpty(e.Note)) Tell("event", e.Note, notesInterrupt, day, minute);
        }

        // ---- Choices: the model proposes that one is settled, this decides ----

        public ChoiceDef Choice(string id)
        {
            if (Life == null) return null;
            foreach (var c in Life.Choices) if (c.Id == id) return c;
            return null;
        }

        bool IsOpen(ChoiceDef c, double now)
        {
            if (State.Flags.ContainsKey(c.Id) || !Holds(c.If)) return false;
            if (now < GameClock.Abs(c.OpensDay, Math.Max(0, TimeUtil.ParseHm(c.OpensTime)))) return false;
            return c.ByDay <= 0 || now <= GameClock.Abs(c.ByDay, Math.Max(0, TimeUtil.ParseHm(c.ByTime)));
        }

        /// <summary>What is still unanswered between the player and this local right now.</summary>
        public List<ChoiceDef> OpenChoices(string localId)
        {
            var open = new List<ChoiceDef>();
            if (Life == null) return open;
            double now = g.Clock.AbsMinute;
            foreach (var c in Life.Choices) if (c.With == localId && IsOpen(c, now)) open.Add(c);
            return open;
        }

        /// <summary>Returns what happened in plain words, or null with a reason when the answer is not accepted.</summary>
        public string Settle(string choiceId, string optionId, string viaLocal, out string rejected)
        {
            rejected = null;
            var c = Choice(choiceId);
            if (c == null) { rejected = "there is no open question called '" + choiceId + "'"; return null; }
            if (viaLocal != null && c.With != viaLocal) { rejected = "'" + choiceId + "' is not theirs to settle"; return null; }
            if (!IsOpen(c, g.Clock.AbsMinute)) { rejected = "'" + choiceId + "' is not open"; return null; }
            OptionDef option = null;
            foreach (var o in c.Options) if (o.Id == optionId) option = o;
            if (option == null) { rejected = "'" + optionId + "' is not one of the answers to '" + choiceId + "'"; return null; }
            Set(c.Id, option.Id);
            Apply(option.Effects, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
            return choiceId + " settled as " + option.Id;
        }

        // ---- Things in the flat ----

        public List<ThingDef> ThingsAt(string placeId)
        {
            var list = new List<ThingDef>();
            if (Life == null) return list;
            foreach (var t in Life.Things)
                if ((string.IsNullOrEmpty(t.Place) || t.Place == placeId) && Holds(t.If)) list.Add(t);
            return list;
        }

        public List<ThingAction> ActionsFor(ThingDef thing)
        {
            var list = new List<ThingAction>();
            foreach (var a in thing.Actions)
                if (Holds(a.If) && !State.Flags.ContainsKey("did." + thing.Id + "." + a.Id)) list.Add(a);
            return list;
        }

        /// <summary>Look at a thing: the character's own line about it.</summary>
        public string Look(string thingId)
        {
            foreach (var t in Life.Things)
                if (t.Id == thingId)
                {
                    Set("looked." + t.Id, "yes");
                    return t.Look;
                }
            return null;
        }

        public bool Act(string thingId, string actionId)
        {
            foreach (var t in Life.Things)
            {
                if (t.Id != thingId || !Holds(t.If)) continue;
                foreach (var a in ActionsFor(t))
                {
                    if (a.Id != actionId) continue;
                    if (Cost(a) > g.Economy.Cents) return false;
                    Set("did." + t.Id + "." + a.Id, "yes");
                    Apply(a.Effects, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
                    return true;
                }
            }
            return false;
        }

        /// <summary>What an action takes out of the wallet, in cents. It cannot be done without that much.</summary>
        public long Cost(ThingAction action)
        {
            long cost = 0;
            foreach (var e in action.Effects) if (e.Money < 0 && Holds(e.If)) cost += -Money.Cents(e.Money);
            return cost;
        }

        /// <summary>The character's one line about a local, the first time they see them. Null after that.</summary>
        public string InnerVoice(string localId)
        {
            string line;
            if (Life == null || Life.InnerVoice == null || !Life.InnerVoice.TryGetValue(localId, out line)) return null;
            if (State.Flags.ContainsKey("seen." + localId)) return null;
            Set("seen." + localId, "yes");
            return line;
        }

        // ---- The clock ----

        public void Collect(double now, List<Pending> into)
        {
            if (Life != null)
            {
                foreach (var ev in Life.Calendar)
                {
                    double at = GameClock.Abs(ev.Day, Math.Max(0, TimeUtil.ParseHm(ev.Time)));
                    if (at > now || State.Fired.Contains("event." + ev.Id)) continue;
                    var e = ev;
                    into.Add(new Pending(at, () => Fire(e)));
                }
                foreach (var text in Life.Texts)
                {
                    double at = GameClock.Abs(text.Day, Math.Max(0, TimeUtil.ParseHm(text.Time)));
                    if (at > now || State.Fired.Contains("text." + text.Id)) continue;
                    var t = text;
                    into.Add(new Pending(at, () =>
                    {
                        State.Fired.Add("text." + t.Id);
                        if (Holds(t.If)) g.Phone.Receive(t.From, t.Text, t.Day, Math.Max(0, TimeUtil.ParseHm(t.Time)), t.Replies, true);
                    }));
                }
                foreach (var choice in Life.Choices)
                {
                    if (choice.ByDay <= 0 || string.IsNullOrEmpty(choice.Default) || State.Flags.ContainsKey(choice.Id)) continue;
                    double at = GameClock.Abs(choice.ByDay, Math.Max(0, TimeUtil.ParseHm(choice.ByTime)));
                    if (at > now) continue;
                    var c = choice;
                    into.Add(new Pending(at, () => Lapse(c)));
                }
            }

            // Locals' own dated stories resolve by themselves.
            foreach (var def in g.Residents.Defs.Values)
                foreach (var beat in def.Story)
                {
                    string key = "beat." + def.Id + "." + beat.Id;
                    double at = GameClock.Abs(beat.Day, Math.Max(0, TimeUtil.ParseHm(beat.Time)));
                    if (at > now || State.Fired.Contains(key)) continue;
                    var d = def; var b = beat;
                    into.Add(new Pending(at, () => Resolve(d, b, key)));
                }
        }

        void Fire(EventDef ev)
        {
            State.Fired.Add("event." + ev.Id);
            if (!Holds(ev.If)) return;
            int minute = Math.Max(0, TimeUtil.ParseHm(ev.Time));
            if (!string.IsNullOrEmpty(ev.Note)) Tell("event", ev.Note, ev.Interrupt, ev.Day, minute);
            Apply(ev.Effects, ev.Day, minute, ev.Interrupt);
            if (ev.At != null && ev.At.Count > 0)
                Apply(ev.At.Contains(g.PlayerPlace ?? "") ? ev.IfThere : ev.IfNotThere, ev.Day, minute, ev.Interrupt);
        }

        void Lapse(ChoiceDef c)
        {
            if (State.Flags.ContainsKey(c.Id)) return;
            if (!Holds(c.If)) { Set(c.Id, "void"); return; }
            foreach (var o in c.Options)
                if (o.Id == c.Default)
                {
                    Set(c.Id, o.Id);
                    Apply(o.Effects, c.ByDay, Math.Max(0, TimeUtil.ParseHm(c.ByTime)));
                    return;
                }
            Set(c.Id, c.Default);
        }

        void Resolve(LocalDef def, StoryBeat beat, string key)
        {
            State.Fired.Add(key);
            if (Life != null && Life.Replaces.Contains(def.Id + "." + beat.Id)) return;
            // Nothing more is written for someone who has died.
            if (g.Residents.IsDead(def.Id)) return;
            // A death the story holds is a death the town reacts to.
            if (g.Stark != null) g.Stark.WrittenBeat(def.Id, beat.Id, beat.Day, Math.Max(0, TimeUtil.ParseHm(beat.Time)));
            string text = (beat.Default ?? "").Trim();
            // A beat that depends on an earlier outcome cannot be judged yet, so it is left out.
            if (text.Length == 0 || text.StartsWith("Only if", StringComparison.OrdinalIgnoreCase)) return;
            var lately = g.Residents.States[def.Id].Lately;
            lately.Add("Day " + beat.Day + ", " + beat.Title + ": " + text);
            while (lately.Count > MaxLately) lately.RemoveAt(0);
        }
    }

    /// <summary>The player's wallet, wages, shifts and what is owed.</summary>
    public sealed class Economy
    {
        public const int MaxLedger = 60;
        /// <summary>How long before a shift the player can clock in.</summary>
        public const int EarlyMinutes = 60;

        readonly GameSession g;
        public EconomyState State = new EconomyState();

        public Economy(GameSession session) { g = session; }

        JobDef Job { get { return g.Life == null ? null : g.Life.Job; } }
        public long Cents { get { return State.Cents; } }

        public void Add(long cents, string note, int day, int minute)
        {
            if (cents == 0) return;
            State.Cents += cents;
            State.Ledger.Add(new LedgerEntry { Day = day, Minute = minute, Cents = cents, Note = note ?? "" });
            while (State.Ledger.Count > MaxLedger) State.Ledger.RemoveAt(0);
        }

        public void Add(long cents, string note) { Add(cents, note, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute)); }

        /// <summary>False, and nothing changes, when there is not enough.</summary>
        public bool Spend(long cents, string note)
        {
            if (cents <= 0 || cents > State.Cents) return false;
            Add(-cents, note);
            return true;
        }

        // ---- What is owed ----

        public DueDef DueDef(string id)
        {
            if (g.Life == null) return null;
            foreach (var d in g.Life.Owed) if (d.Id == id) return d;
            return null;
        }

        public DueState Due(string id)
        {
            foreach (var d in State.Dues) if (d.Id == id) return d;
            if (DueDef(id) == null) return null;
            var s = new DueState { Id = id };
            State.Dues.Add(s);
            return s;
        }

        /// <summary>Whether this debt exists right now.</summary>
        public bool Active(DueDef def) { return def != null && g.Story.Holds(def.If); }

        /// <summary>When it is wanted by, as things stand.</summary>
        public double DueAbs(DueDef def)
        {
            foreach (var m in def.Moved)
                if (g.Story.Holds(m.If)) return GameClock.Abs(m.Day, Math.Max(0, TimeUtil.ParseHm(m.Time)));
            return GameClock.Abs(def.Day, Math.Max(0, TimeUtil.ParseHm(def.Time)));
        }

        public long Remaining(string id)
        {
            var def = DueDef(id);
            return !Active(def) ? 0 : Math.Max(0, Money.Cents(def.Amount) - Due(id).PaidCents);
        }

        public long TotalOwed()
        {
            long total = 0;
            if (g.Life != null) foreach (var d in g.Life.Owed) total += Remaining(d.Id);
            return total;
        }

        /// <summary>
        /// Hand over money toward something owed. Returns what is wrong, or null when it went through.
        /// personThere is whether the person it is owed to is with the player right now.
        /// </summary>
        public string Pay(string dueId, long cents, bool personThere)
        {
            var def = DueDef(dueId);
            if (!Active(def)) return "There is nothing owed called '" + dueId + "'.";
            var state = Due(dueId);
            long left = Remaining(dueId);
            if (left <= 0) return "That is already paid.";
            if (def.InPerson && !personThere) return "They have to be there to take it.";
            if (cents <= 0) return "Nothing to pay.";
            if (cents > left) cents = left;
            if (cents > State.Cents) return "You do not have " + Money.Format(cents) + ".";

            Add(-cents, def.Label);
            state.PaidCents += cents;
            int day = g.Clock.Day, minute = GameClock.MinuteOf(g.Clock.AbsMinute);
            bool hasLocal = !string.IsNullOrEmpty(def.To) && g.Residents.States.ContainsKey(def.To);
            if (Remaining(dueId) > 0)
            {
                if (hasLocal) g.Residents.AddFact(def.To, g.Player.Name + " gave me " + Money.Format(cents) + " toward " + def.Label + " on day " + day + ". " + Money.Format(Remaining(dueId)) + " still to come.", "life", true, day, minute);
                return null;
            }

            bool late = state.Status == "late";
            state.Status = "paid";
            g.Story.Set("paid." + dueId, late ? "late" : "yes");
            if (def.OnPaid.Count > 0) g.Story.Apply(def.OnPaid, day, minute);
            else if (hasLocal)
            {
                g.Residents.Adjust(def.To, late ? 0 : 2, late ? 1 : 4, null);
                g.Residents.AddFact(def.To, g.Player.Name + " paid me the " + Money.Format(Money.Cents(def.Amount)) + " for " + def.Label + (late ? ", late," : "") + " on day " + day + ".", "life", true, day, minute);
            }
            return null;
        }

        void Miss(DueDef def)
        {
            var state = Due(def.Id);
            if (state.Status != "open") return;
            state.Status = "late";
            g.Story.Set("missed." + def.Id, "yes");
            double at = DueAbs(def);
            int day = GameClock.DayOf(at), minute = GameClock.MinuteOf(at);
            g.Story.Tell("money", char.ToUpper(def.Label[0]) + def.Label.Substring(1) + " was due. " + Money.Format(Remaining(def.Id)) + " of it is still owed.", false, day, minute);
            if (def.OnMissed.Count > 0) g.Story.Apply(def.OnMissed, day, minute);
            else if (!string.IsNullOrEmpty(def.To) && g.Residents.States.ContainsKey(def.To))
            {
                g.Residents.Adjust(def.To, -3, -6, null);
                g.Residents.AddFact(def.To, g.Player.Name + " did not have " + def.Label + " when it was due on day " + day + ".", "life", true, day, minute);
            }
        }

        // ---- Shifts ----

        /// <summary>
        /// The start and end of the shift on a day, in minutes, or false when it is a day off. A
        /// night shift belongs to the day it starts on, and its end is past 24:00 (06:00 the next
        /// morning is 30 hours).
        /// </summary>
        public bool ShiftOn(int day, out int from, out int to)
        {
            from = to = -1;
            if (Job == null || day < 1 || g.Employment.Lost(day)) return false;
            string weekday = g.Clock.Weekdays[(day - 1) % g.Clock.Weekdays.Length];
            bool works = Job.Days.Contains(weekday);
            from = TimeUtil.ParseHm(Job.From); to = TimeUtil.ParseHm(Job.To);
            foreach (var change in Job.Changes)
            {
                if (change.Day != day || !g.Story.Holds(change.If)) continue;
                if (change.Off) works = false;
                else
                {
                    works = true;
                    if (TimeUtil.ParseHm(change.From) >= 0) from = TimeUtil.ParseHm(change.From);
                    if (TimeUtil.ParseHm(change.To) >= 0) to = TimeUtil.ParseHm(change.To);
                }
            }
            if (from >= 0 && to >= 0 && to <= from && g.Employment.Held != null) to += GameClock.MinutesPerDay;
            return works && from >= 0 && to > from;
        }

        /// <summary>The day of the shift the player is on the clock for, or 0. After midnight on a night shift it is yesterday.</summary>
        public int WorkingDay
        {
            get { foreach (var s in State.Shifts) if (s.Status == "working") return s.Day; return 0; }
        }

        /// <summary>Minutes since midnight on the morning of a day: past 1440 once that day's night shift has run into the next.</summary>
        int MinuteSince(int day) { return (int)Math.Floor(g.Clock.AbsMinute - GameClock.Abs(day, 0)); }

        /// <summary>The shift that matters right now: last night's while it is still running, otherwise today's.</summary>
        bool ShiftNow(out int day, out int from, out int to)
        {
            day = g.Clock.Day - 1;
            if (ShiftOn(day, out from, out to) && MinuteSince(day) < to) return true;
            day = g.Clock.Day;
            return ShiftOn(day, out from, out to);
        }

        static string Clock(int minute) { return TimeUtil.FormatHm(minute % GameClock.MinutesPerDay); }

        public ShiftState Shift(int day, bool create = false)
        {
            foreach (var s in State.Shifts) if (s.Day == day) return s;
            if (!create) return null;
            var made = new ShiftState { Day = day };
            State.Shifts.Add(made);
            while (State.Shifts.Count > 21) State.Shifts.RemoveAt(0);
            return made;
        }

        public bool OnShift
        {
            get { return WorkingDay > 0; }
        }

        /// <summary>Null when the player could clock in right now; otherwise why not.</summary>
        public string CannotClockIn()
        {
            int day, from, to;
            if (Job == null) return "You do not have a job.";
            if (g.Employment.Lost(g.Clock.Day)) return g.Employment.Def.NotHere;
            if (!ShiftNow(out day, out from, out to)) return "You are not on today.";
            int now = MinuteSince(day);
            var s = Shift(day);
            if (s != null && s.InMinute >= 0) return s.Status == "working" ? "You are already clocked in." : "You have already worked today.";
            if (now < from - EarlyMinutes) return "Your shift is not until " + Clock(from) + ".";
            if (now >= to) return "Your shift is over.";
            if (g.PlayerPlace != Job.Place) return "You have to be at " + g.Residents.PlaceName(Job.Place) + ".";
            return g.Employment.CannotStart();
        }

        /// <summary>Returns what is wrong, or null when the player is now on the clock.</summary>
        public string ClockIn()
        {
            string problem = CannotClockIn();
            if (problem != null) return problem;
            int day, from, to;
            ShiftNow(out day, out from, out to);
            int now = MinuteSince(day);
            var s = Shift(day, true);
            s.InMinute = now;
            s.Status = "working";
            int late = now - from;
            if (late > Job.Grace && g.Employment.OnRota)
            {
                g.Story.Set("late." + day, late.ToString());
                if (!string.IsNullOrEmpty(Job.Boss) && g.Residents.States.ContainsKey(Job.Boss))
                {
                    g.Residents.Adjust(Job.Boss, late > 30 ? -2 : -1, late > 30 ? -4 : -2, null);
                    g.Residents.AddFact(Job.Boss, g.Player.Name + " clocked in " + late + " minutes late on day " + day + ".", "life", false);
                }
                g.Story.Tell("work", "You clock in " + late + " minutes late.");
            }
            return null;
        }

        /// <summary>Stop working now. Leaving well before the end is noticed.</summary>
        public string ClockOut()
        {
            var s = Shift(WorkingDay);
            if (s == null || s.Status != "working") return "You are not on the clock.";
            int from, to;
            ShiftOn(s.Day, out from, out to);
            Finish(s, from, to, Math.Min(to, MinuteSince(s.Day)));
            return null;
        }

        void Finish(ShiftState s, int from, int to, int outMinute)
        {
            s.OutMinute = outMinute;
            int worked = Math.Max(0, outMinute - Math.Max(from, s.InMinute));
            int outDay = s.Day + outMinute / GameClock.MinutesPerDay, outAt = outMinute % GameClock.MinutesPerDay;
            // Cash in the hand at the end of the day, or hours toward payday.
            if (!g.Employment.PayForDay(worked, to - from, outDay, outAt)) State.UnpaidMinutes += worked;
            bool rota = g.Employment.OnRota;
            bool early = rota && outMinute < to - Job.Grace;
            bool late = rota && s.InMinute > from + Job.Grace;
            s.Status = early ? "left_early" : late ? "late" : "worked";
            g.Story.Set("shift." + s.Day, s.Status);
            g.Shift.Close(s, outMinute);
            g.Employment.Worked(s.Status, worked, to - from);
            if (early && !string.IsNullOrEmpty(Job.Boss) && g.Residents.States.ContainsKey(Job.Boss))
            {
                g.Residents.Adjust(Job.Boss, -2, -4, null);
                g.Residents.AddFact(Job.Boss, g.Player.Name + " walked off shift at " + Clock(outMinute) + " on day " + outDay + ", " + (to - outMinute) + " minutes early.", "life", true, outDay, outAt);
            }
        }

        void ResolveShift(int day, int from, int to)
        {
            // With no rota nobody was expecting anyone: a day not worked is only a day not paid.
            if (!g.Employment.OnRota && Shift(day) == null) return;
            var s = Shift(day, true);
            int endDay = day + to / GameClock.MinutesPerDay, endAt = to % GameClock.MinutesPerDay;
            if (s.Status == "working") Finish(s, from, to, to);
            else if (s.InMinute < 0)
            {
                s.Status = "missed";
                g.Story.Set("shift." + day, "missed");
                g.Story.Tell("work", "You missed your shift at " + g.Residents.PlaceName(Job.Place) + ".", false, endDay, endAt);
                if (!string.IsNullOrEmpty(Job.Boss) && g.Residents.States.ContainsKey(Job.Boss))
                {
                    g.Residents.Adjust(Job.Boss, -5, -10, "irritated");
                    g.Residents.AddFact(Job.Boss, g.Player.Name + " did not show for the " + Clock(from) + " shift on day " + day + ". No call.", "life", true, endDay, endAt);
                }
            }
        }

        void PayWages(int day, int minute)
        {
            long pay = (long)Math.Round(State.UnpaidMinutes / 60.0 * Job.NetHourly * 100.0);
            double hours = Math.Round(State.UnpaidMinutes / 60.0, 1);
            State.UnpaidMinutes = 0;
            State.PaidThroughDay = day;
            g.Story.Set("payday." + day, Money.Format(pay));
            if (pay > 0) Add(pay, "Wages, " + hours + " hours", day, minute);
            g.Story.Tell("money", pay > 0 ? "Payday. " + Money.Format(pay) + " for " + hours + " hours." : "Payday, and nothing in it. You did not work a shift.", true, day, minute);
        }

        public void Collect(double now, List<Pending> into)
        {
            if (g.Life == null) return;
            foreach (var def in g.Life.Owed)
            {
                if (!Active(def)) continue;
                double at = DueAbs(def);
                if (at > now || Due(def.Id).Status != "open" || Remaining(def.Id) <= 0) continue;
                var d = def;
                into.Add(new Pending(at, () => Miss(d)));
            }
            if (Job == null) return;

            int today = GameClock.DayOf(now);
            for (int day = Math.Max(1, State.ShiftsResolvedThrough + 1); day <= today; day++)
            {
                int from, to;
                if (!ShiftOn(day, out from, out to)) { if (day < today) State.ShiftsResolvedThrough = day; continue; }
                double end = GameClock.Abs(day, to);
                if (end > now) break;
                int d = day, f = from, t = to;
                into.Add(new Pending(end, () => { ResolveShift(d, f, t); State.ShiftsResolvedThrough = Math.Max(State.ShiftsResolvedThrough, d); }));
            }

            int payMinute = Math.Max(0, TimeUtil.ParseHm(Job.PayTime));
            for (int day = Math.Max(1, State.PaidThroughDay + 1); day <= today; day++)
            {
                if (g.Clock.Weekdays[(day - 1) % g.Clock.Weekdays.Length] != Job.Payday) continue;
                double at = GameClock.Abs(day, payMinute) + 0.001;   // After a shift that ends on the same minute.
                if (at > now) break;
                // With the job gone there is one last payday for the hours already worked, and then none.
                // A job that pays cash by the day has no payday of its own either.
                if ((g.Employment.Lost(day) || g.Employment.PaidByTheDay) && State.UnpaidMinutes == 0) { State.PaidThroughDay = day; continue; }
                int d = day;
                into.Add(new Pending(at, () => { if (State.PaidThroughDay < d) PayWages(d, payMinute); }));
            }
        }
    }

    /// <summary>Text threads with locals. Scheduled texts and replies arrive on the clock.</summary>
    public sealed class Phone
    {
        public const int MaxMessages = 40;

        readonly GameSession g;
        public PhoneState State = new PhoneState();

        public Phone(GameSession session) { g = session; }

        public PhoneThread Thread(string with, bool create = false)
        {
            foreach (var t in State.Threads) if (t.With == with) return t;
            if (!create) return null;
            var made = new PhoneThread { With = with };
            State.Threads.Add(made);
            return made;
        }

        /// <summary>Whether the player has this local's number.</summary>
        public bool CanText(string localId)
        {
            if (g.Life == null || !g.Residents.Defs.ContainsKey(localId)) return false;
            return Thread(localId) != null || g.Life.Contacts.Contains(localId);
        }

        public int Unread(string with)
        {
            var t = Thread(with);
            int n = 0;
            if (t != null) foreach (var m in t.Messages) if (!m.FromPlayer && !m.Read) n++;
            return n;
        }

        public int UnreadTotal()
        {
            int n = 0;
            foreach (var t in State.Threads) n += Unread(t.With);
            return n;
        }

        public void MarkRead(string with)
        {
            var t = Thread(with);
            if (t != null) foreach (var m in t.Messages) if (!m.FromPlayer) m.Read = true;
        }

        public string NameOf(string with)
        {
            LocalDef def;
            return g.Residents.Defs.TryGetValue(with, out def) ? def.Name : with;
        }

        /// <summary>A text arrives from a local.</summary>
        public void Receive(string from, string text, int day, int minute, List<string> replies, bool announce)
        {
            if (string.IsNullOrWhiteSpace(text) || !g.Residents.Defs.ContainsKey(from)) return;
            var t = Thread(from, true);
            // Their answer shows they have seen what was sent.
            foreach (var m in t.Messages) if (m.FromPlayer) m.Read = true;
            t.Messages.Add(new PhoneMessage { Day = day, Minute = minute, Text = text.Trim() });
            Trim(t);
            t.Suggestions = replies != null ? new List<string>(replies) : new List<string>();
            if (announce) g.Story.Tell("text", NameOf(from) + ": " + text.Trim(), true, day, minute);
        }

        /// <summary>The player's own message goes on the thread at once.</summary>
        public PhoneMessage AddFromPlayer(string with, string text)
        {
            var t = Thread(with, true);
            MarkRead(with);
            var m = new PhoneMessage { Day = g.Clock.Day, Minute = GameClock.MinuteOf(g.Clock.AbsMinute), FromPlayer = true, Text = text };
            t.Messages.Add(m);
            Trim(t);
            t.Suggestions.Clear();
            return m;
        }

        void Trim(PhoneThread t)
        {
            while (t.Messages.Count > MaxMessages)
            {
                t.Messages.RemoveAt(0);
                if (t.Remembered > 0) t.Remembered--;
            }
        }

        /// <summary>
        /// How long until this local answers a text sent now, in game minutes. Asleep, they answer
        /// when they are up. On a shift, when they get a minute. Otherwise in a few minutes.
        /// </summary>
        public double ReplyDelay(string localId)
        {
            double now = g.Clock.AbsMinute;
            var thread = Thread(localId);
            int vary = thread == null ? 0 : thread.Messages.Count;
            if (g.Residents.IsAsleep(localId, now))
            {
                for (double t = now + 10; t < now + 14 * 60; t += 10)
                    if (!g.Residents.IsAsleep(localId, t)) return t - now + 4 + vary % 7;
                return 8 * 60;
            }
            // Someone keeping away from the player leaves them on read for a while.
            double cold = g.Residents.Stance(localId) == "avoid" ? Intents.AvoidTextDelay : 0;
            if (g.Residents.WhereIs(localId, now).Fixed) return cold + 18 + (vary * 7) % 25;
            return cold + 2 + (vary * 3) % 5;
        }

        public void Queue(string with, double deliverAbs, string text, List<string> suggestions, bool reachOut = false)
        {
            State.Pending.Add(new PendingText { With = with, DeliverAbs = deliverAbs, Text = text, Suggestions = suggestions ?? new List<string>(), ReachOut = reachOut });
        }

        /// <summary>Drops a text this local was going to send first, because it no longer fits. True when one was dropped.</summary>
        public bool CancelReachOut(string with)
        {
            return State.Pending.RemoveAll(p => p.With == with && p.ReachOut) > 0;
        }

        /// <summary>The last few messages of a thread, for a prompt. "me" is the local the prompt is written to.</summary>
        public string RecentLines(string with, int count)
        {
            var t = Thread(with);
            if (t == null || t.Messages.Count == 0) return "";
            var sb = new StringBuilder();
            for (int i = Math.Max(0, t.Messages.Count - count); i < t.Messages.Count; i++)
            {
                var m = t.Messages[i];
                sb.Append("- ").Append(m.FromPlayer ? g.Player.Name : "You").Append(": ").Append(m.Text).Append("\n");
            }
            return sb.ToString().TrimEnd('\n');
        }

        public void Collect(double now, List<Pending> into)
        {
            foreach (var pending in State.Pending)
            {
                if (pending.DeliverAbs > now) continue;
                var p = pending;
                into.Add(new Pending(p.DeliverAbs, () =>
                {
                    State.Pending.Remove(p);
                    Receive(p.With, p.Text, GameClock.DayOf(p.DeliverAbs), GameClock.MinuteOf(p.DeliverAbs), p.Suggestions, true);
                    // Sent: the text they meant to send is no longer on their mind.
                    var meant = p.ReachOut ? g.Residents.ActiveIntent(p.With) : null;
                    if (meant != null && meant.Kind == Intents.Text) g.Residents.SetIntent(p.With, Intents.None, null, null);
                }));
            }
        }

        public void Seed(LifeDef life)
        {
            foreach (var seed in life.Threads)
            {
                if (!g.Residents.Defs.ContainsKey(seed.With ?? "")) continue;
                var t = Thread(seed.With, true);
                for (int i = 0; i < seed.Messages.Count; i++)
                {
                    var m = seed.Messages[i];
                    bool mine = m.From == "me";
                    t.Messages.Add(new PhoneMessage { Day = 0, Minute = 0, FromPlayer = mine, Text = m.Text, When = m.When ?? "", Read = mine || i < seed.Messages.Count - seed.Unread });
                }
                t.Suggestions = new List<string>(seed.Replies);
                t.Remembered = 0;
            }
        }
    }
}
