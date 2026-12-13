using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- Keeping the job: read from Data/work.json. No-shows add up to a warning and then the sack. ----

    /// <summary>The wording and effects of losing one life's job. Anything left out falls back to the general wording.</summary>
    public class LifeWork
    {
        public int? WarnAfter;
        public int? FireAfter;
        public int? BackAboveTrust;
        /// <summary>What the boss texts at the warning, and at the end.</summary>
        public string WarnText;
        public string FiredText;
        public string Fired;
        public string Quit;
        public string BackYes;
        public string BackNo;
        public string FiredFact;
        public string QuitFact;
        public string BackFact;
        public List<EffectDef> OnFired = new List<EffectDef>();
        public List<EffectDef> OnQuit = new List<EffectDef>();
        public List<EffectDef> OnBack = new List<EffectDef>();
    }

    /// <summary>
    /// Someone whose word makes a boss easier to ask. They have to be asked for it, and they only
    /// give it if they trust the player enough. If the job is then lost, it costs them, and they
    /// know who cost them.
    /// </summary>
    public class VouchDef
    {
        public string Local;
        /// <summary>How far they must trust the player before they would say anything.</summary>
        public int MinTrust = 50;
        /// <summary>How much lower the boss's warmth and trust can be with their word.</summary>
        public int Eases = 10;
        public string Yes = "{name} says they will have a word with {boss}.";
        public string No = "{name} would rather not put their name to it.";
        public string Fact = "I put a word in for {me} with {boss}. It is my name on that now.";
        public string LetDownFact = "I vouched for {me} with {boss} and {me} lost the job anyway. That was my word.";
        public int LetDownWarmth = -2;
        public int LetDownTrust = -8;
    }

    /// <summary>
    /// Other work in town. It is asked for, from a person, and the game decides from how that
    /// person feels about the player. Hours that end at or before they start run into the next
    /// morning: "22:00" to "06:00" is a night shift.
    /// </summary>
    public class JobOffer : JobDef
    {
        public string Id;
        /// <summary>The lives this job can be asked for in. Left out, any life.</summary>
        public List<string> Lives;
        /// <summary>Story flags that must hold before the boss would consider it.</summary>
        public List<string> If;
        public int MinWarmth = 45;
        public int MinTrust = 35;
        public List<VouchDef> Vouch = new List<VouchDef>();
        /// <summary>Whether the job feeds whoever works a shift.</summary>
        public bool ShiftMeal;
        /// <summary>
        /// False where nobody is expected: the days and hours are when there is work to turn up
        /// for. A day not worked is not a no-show, and nobody minds the time of arriving or going.
        /// </summary>
        public bool Rota = true;
        /// <summary>
        /// Dollars for a full day, in cash when the day ends, in place of an hourly wage and a
        /// payday. Between the two it is what the boss feels like: the low figure at no warmth
        /// toward the player, the high one at 100. A day cut short pays its share.
        /// </summary>
        public double DayPayLow;
        public double DayPayHigh;
        public string Paid = "{boss} pays you {amount} for the day, in cash.";
        /// <summary>
        /// What turning up does: the boss's trust goes up by this for each day worked on time
        /// and for at least half its hours, until it reaches WorkedTrustUpTo.
        /// </summary>
        public int WorkedTrust;
        public int WorkedTrustUpTo = 60;
        /// <summary>
        /// For night work: going to bed after a shift sleeps until this time of the same day, and
        /// the next shift cannot be started without having slept since the last.
        /// </summary>
        public string SleepUntil;
        public string NoSleep = "You have not slept since the last shift. {boss} would send you home.";
        public string Yes = "{boss} says you can start tomorrow.";
        public string No = "{boss} has nothing for you.";
        public string NotYet;
        public string TakenFact = "I took {me} on from day {day}.";
        public string RefusedFact = "{me} asked me for work on day {day}. I said no.";
        /// <summary>What taking the job does to other people: who hears, and what they make of it.</summary>
        public List<EffectDef> OnTaken = new List<EffectDef>();
        /// <summary>The wording of warnings, the sack and being taken back, for this job.</summary>
        public LifeWork Work = new LifeWork();
    }

    public class WorkDef
    {
        public List<JobOffer> Jobs = new List<JobOffer>();
        public string LastCheque = "The last of what {place} owed you: {amount}.";
        public bool Enabled = true;
        /// <summary>No-shows inside the window that bring a warning, and that end the job. Shifts missed from a hospital bed do not count.</summary>
        public int WarnAfter = 2;
        public int FireAfter = 3;
        public int WindowDays = 14;
        public int FiredWarmth = -4;
        public int FiredTrust = -8;
        /// <summary>The boss's trust at or above which they would take the player back, once.</summary>
        public int BackAboveTrust = 40;
        public string Fired = "You do not work at {place} any more.";
        public string Quit = "You tell {boss} you are done. {boss} does not argue.";
        public string NotHere = "You do not work here any more.";
        public string BackYes = "{boss} says you can come back. One more no-show and that is it.";
        public string BackNo = "{boss} is not having you back.";
        public string FiredFact = "I let {me} go on day {day}. {count} shifts with no call inside two weeks.";
        public string QuitFact = "{me} quit on day {day}.";
        public string BackFact = "I gave {me} the job back on day {day}. Once. I said so.";
        public Dictionary<string, LifeWork> Lives = new Dictionary<string, LifeWork>();

        public const string FileName = "work.json";

        public static WorkDef Load(string dataDir)
        {
            return DataFile.Read<WorkDef>(dataDir, FileName) ?? new WorkDef { Enabled = false };
        }
    }

    public class WorkState
    {
        /// <summary>"" while employed, "warned", "lost", "quit", or "back" once taken on again.</summary>
        public string Status = "";
        /// <summary>The last day that was still a working day. 0 while employed.</summary>
        public int LostDay;
        /// <summary>The day the boss took the player back. Shifts start again the day after.</summary>
        public int BackDay;
        /// <summary>No-shows on or before this day have been dealt with and are not counted again.</summary>
        public int CountedThroughDay;
        public bool WasTakenBack;
        /// <summary>The job held now: empty for the one in the life file, otherwise the id of one from work.json.</summary>
        public string JobId = "";
        /// <summary>The day another job was taken. Its shifts start the day after.</summary>
        public int StartDay;
        /// <summary>Whoever put a word in for the job held now.</summary>
        public string Voucher = "";
        /// <summary>Who has said they will put a word in, by the job it is for.</summary>
        public Dictionary<string, string> Words = new Dictionary<string, string>();
        /// <summary>The day each boss last said no, by job.</summary>
        public Dictionary<string, int> Refused = new Dictionary<string, int>();
        /// <summary>When the player last went to bed. -1 for not yet.</summary>
        public double SleptAbs = -1;
        /// <summary>The life's own boss has taken the player back once already, however long ago.</summary>
        public bool OwnTakenBack;
    }

    public class WorkAnswer
    {
        public bool Yes;
        /// <summary>"yes", "employed", "no_boss", "once", "trust", "unknown", "not_yet", "feelings", "not_theirs" or "already".</summary>
        public string Why;
        public string Line;
    }

    /// <summary>
    /// Whether the player still has the job in their life file. Missing shifts without a word
    /// brings a warning, then the sack. The boss may take them back once, if the boss still
    /// trusts them enough to. With the job go the wage, the shifts and the staff meal.
    /// </summary>
    public sealed class Employment
    {
        readonly GameSession g;
        public readonly WorkDef Def;
        public WorkState State = new WorkState();

        /// <summary>The job the life file gives, kept so it can be gone back to.</summary>
        public readonly JobDef OwnJob;

        public Employment(GameSession session, WorkDef def)
        {
            g = session;
            Def = def ?? new WorkDef { Enabled = false };
            OwnJob = g.Life == null ? null : g.Life.Job;
            foreach (var o in Def.Jobs)
            {
                if (string.IsNullOrEmpty(o.Id) || o.Id == "own") throw new System.IO.InvalidDataException(WorkDef.FileName + ": every job needs its own id");
                if (g.World.Place(o.Place ?? "") == null) throw new System.IO.InvalidDataException(WorkDef.FileName + ": job '" + o.Id + "' is at '" + o.Place + "', which is not a place in world.json");
                if (TimeUtil.ParseHm(o.From) < 0 || TimeUtil.ParseHm(o.To) < 0) throw new System.IO.InvalidDataException(WorkDef.FileName + ": job '" + o.Id + "' needs hours like 09:00 to 16:00");
                if (o.SleepUntil != null && TimeUtil.ParseHm(o.SleepUntil) < 0) throw new System.IO.InvalidDataException(WorkDef.FileName + ": job '" + o.Id + "' has a bad sleep_until");
                if (o.DayPayHigh < o.DayPayLow) o.DayPayHigh = o.DayPayLow;
            }
        }

        /// <summary>The job held now when it is one from work.json, or null for the life's own.</summary>
        public JobOffer Held { get { return Offer(State.JobId); } }

        /// <summary>Whether the job held now expects the player at set times.</summary>
        public bool OnRota { get { var held = Held; return held == null || held.Rota; } }

        public bool PaidByTheDay { get { var held = Held; return held != null && held.DayPayHigh > 0; } }

        /// <summary>What a full day would pay right now, in cents. 0 for a job that pays by the hour.</summary>
        public long DayPay()
        {
            var held = Held;
            if (held == null || held.DayPayHigh <= 0) return 0;
            int warmth = Boss == null ? 50 : Math.Max(0, Math.Min(100, g.Residents.States[Boss].Warmth));
            return (long)Math.Round(held.DayPayLow + (held.DayPayHigh - held.DayPayLow) * warmth / 100.0) * 100;
        }

        /// <summary>Called as a shift ends. True when it was paid for there and then, so it is not owed on payday.</summary>
        public bool PayForDay(int workedMinutes, int fullMinutes, int day, int minute)
        {
            if (!PaidByTheDay) return false;
            long pay = fullMinutes <= 0 ? 0 : (long)Math.Round(DayPay() / 100.0 * Math.Min(1.0, workedMinutes / (double)fullMinutes)) * 100;
            if (pay <= 0) return true;
            g.Economy.Add(pay, "A day at " + g.Residents.PlaceName(Job.Place), day, minute);
            g.Story.Tell("money", Fill.In(Held.Paid, "boss", Boss == null ? "The boss" : g.Residents.Defs[Boss].Name, "amount", Money.Format(pay)), false, day, minute);
            return true;
        }

        /// <summary>Called as a shift ends. Turning up and staying is how a boss comes to rely on someone.</summary>
        public void Worked(string status, int workedMinutes, int fullMinutes)
        {
            var held = Held;
            if (held == null || Boss == null || held.WorkedTrust <= 0 || status != "worked" || workedMinutes * 2 < fullMinutes) return;
            int room = held.WorkedTrustUpTo - g.Residents.States[Boss].Trust;
            if (room > 0) g.Residents.Adjust(Boss, 0, Math.Min(held.WorkedTrust, room), null);
        }

        /// <summary>The time today that bed is slept in until, having come off a night shift this morning. -1 otherwise.</summary>
        public int WakeAfterNight()
        {
            var held = Held;
            if (held == null || string.IsNullOrEmpty(held.SleepUntil)) return -1;
            var last = g.Economy.Shift(g.Clock.Day - 1);
            int wake = TimeUtil.ParseHm(held.SleepUntil);
            return last != null && last.OutMinute > GameClock.MinutesPerDay && g.Clock.MinuteOfDay < wake ? wake : -1;
        }

        /// <summary>Why the shift cannot be started even though the player is there on time, or null. Night work needs sleep in between.</summary>
        public string CannotStart()
        {
            var held = Held;
            if (held == null || string.IsNullOrEmpty(held.SleepUntil)) return null;
            foreach (var s in g.Economy.State.Shifts)
                if (s.Day > State.StartDay && s.OutMinute >= 0 && GameClock.Abs(s.Day, s.OutMinute) > State.SleptAbs)
                    return Fill.In(held.NoSleep, "boss", Boss == null ? "The boss" : g.Residents.Defs[Boss].Name);
            return null;
        }

        /// <summary>The flag that says how the job held now is going: "job" for the life's own, "job.<id>" for any other.</summary>
        void Flag(string value) { g.Story.Set(State.JobId == "" ? "job" : "job." + State.JobId, value); }

        JobOffer Offer(string id)
        {
            foreach (var o in Def.Jobs) if (o.Id == id) return o;
            return null;
        }

        /// <summary>Whether the job held now feeds its staff. lifeSays is what the life file's own job does.</summary>
        public bool ShiftMeal(bool lifeSays)
        {
            var offer = Offer(State.JobId);
            return offer == null ? lifeSays : offer.ShiftMeal;
        }

        JobDef Job { get { return g.Life == null ? null : g.Life.Job; } }
        public bool Active { get { return Def.Enabled && Job != null; } }
        LifeWork Mine
        {
            get
            {
                var offer = Offer(State.JobId);
                if (offer != null) return offer.Work ?? new LifeWork();
                LifeWork mine;
                return g.Life != null && Def.Lives.TryGetValue(g.Life.Id ?? "", out mine) ? mine : new LifeWork();
            }
        }
        public bool Employed { get { return Job != null && !Lost(g.Clock.Day + 1); } }

        /// <summary>Whether the job was gone on this day, so there is no shift to work or miss.</summary>
        public bool Lost(int day)
        {
            if (State.JobId != "" && day <= State.StartDay) return true;
            if (State.LostDay <= 0 || day <= State.LostDay) return false;
            return State.BackDay <= 0 || day <= State.BackDay;
        }

        string Boss { get { return Job == null || string.IsNullOrEmpty(Job.Boss) || !g.Residents.States.ContainsKey(Job.Boss) ? null : Job.Boss; } }

        string Say(string own, string general, int count = 0)
        {
            string boss = Boss == null ? "The boss" : g.Residents.Defs[Boss].Name;
            return Fill.In(string.IsNullOrWhiteSpace(own) ? general : own, "boss", boss, "me", g.Player.Name,
                "place", g.Residents.PlaceName(Job.Place), "day", g.Clock.Day.ToString(), "count", count.ToString());
        }

        /// <summary>Call after the clock moves and shifts have been resolved.</summary>
        public void Advance(double now)
        {
            if (!Active || g.Ending != null || Lost(GameClock.DayOf(now) + 1)) return;
            var mine = Mine;
            int warnAfter = mine.WarnAfter ?? Def.WarnAfter, fireAfter = State.WasTakenBack ? 1 : mine.FireAfter ?? Def.FireAfter;
            int count = 0, last = 0;
            foreach (var s in g.Economy.State.Shifts)
            {
                if (s.Status != "missed" || s.Day <= State.CountedThroughDay) continue;
                if (s.Day <= GameClock.DayOf(now) - Def.WindowDays) continue;
                count++;
                if (s.Day > last) last = s.Day;
            }
            if (count == 0) return;
            int from, to;
            g.Economy.ShiftOn(last, out from, out to);
            // A night shift is counted on the day it started and is over the morning after.
            int lastShift = last;
            last += Math.Max(0, to) / GameClock.MinutesPerDay;
            int minute = Math.Max(0, to) % GameClock.MinutesPerDay;

            if (fireAfter > 0 && count >= fireAfter)
            {
                State.Status = "lost";
                State.LostDay = lastShift;
                State.BackDay = 0;
                State.CountedThroughDay = lastShift;
                Flag("lost");
                g.Story.Tell("work", Say(mine.Fired, Def.Fired, count), false, last, minute);
                if (Boss != null)
                {
                    g.Residents.Adjust(Boss, Def.FiredWarmth, Def.FiredTrust, null);
                    g.Residents.AddFact(Boss, Fill.In(string.IsNullOrWhiteSpace(mine.FiredFact) ? Def.FiredFact : mine.FiredFact, "me", g.Player.Name, "day", last.ToString(), "count", count.ToString()), "life", true, last, minute);
                    Text(mine.FiredText, last, minute);
                }
                g.Story.Apply(mine.OnFired, last, minute);
                LetDownVoucher(last, minute);
            }
            else if (warnAfter > 0 && count >= warnAfter && State.Status == "")
            {
                State.Status = "warned";
                Flag("warned");
                Text(mine.WarnText, last, minute);
            }
        }

        /// <summary>A text from the boss that does not pull the player out of whatever they are doing.</summary>
        void Text(string text, int day, int minute)
        {
            if (Boss == null || string.IsNullOrWhiteSpace(text)) return;
            g.Phone.Receive(Boss, text, day, minute, null, false);
            g.Story.Tell("text", g.Phone.NameOf(Boss) + ": " + text.Trim(), false, day, minute);
        }

        /// <summary>Walk away from the job. Returns what is wrong, or null.</summary>
        public string Quit()
        {
            if (!Active || g.Ending != null) return "You do not have a job.";
            if (!Employed) return Def.NotHere;
            if (g.Economy.OnShift) g.Economy.ClockOut();
            var mine = Mine;
            State.Status = "quit";
            State.LostDay = g.Clock.Day;
            State.BackDay = 0;
            Flag("quit");
            g.Story.Tell("work", Say(mine.Quit, Def.Quit));
            if (Boss != null) g.Residents.AddFact(Boss, Fill.In(string.IsNullOrWhiteSpace(mine.QuitFact) ? Def.QuitFact : mine.QuitFact, "me", g.Player.Name, "day", g.Clock.Day.ToString()), "life", true);
            g.Story.Apply(mine.OnQuit, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
            return null;
        }

        /// <summary>
        /// Ask the boss for the job back. The game decides: only once, and only while the boss
        /// still trusts the player enough. Shifts start again tomorrow, and the next no-show is the last.
        /// </summary>
        public WorkAnswer AskBack()
        {
            if (!Active || g.Ending != null) return new WorkAnswer { Why = "no_boss", Line = "There is nobody to ask." };
            var mine = Mine;
            if (Employed) return new WorkAnswer { Why = "employed", Line = "You still work there." };
            if (Boss == null) return new WorkAnswer { Why = "no_boss", Line = "There is nobody to ask." };
            if (State.WasTakenBack || (State.JobId == "" && State.OwnTakenBack)) return new WorkAnswer { Why = "once", Line = Say(mine.BackNo, Def.BackNo) };
            if (g.Residents.States[Boss].Trust < (mine.BackAboveTrust ?? Def.BackAboveTrust)) return new WorkAnswer { Why = "trust", Line = Say(mine.BackNo, Def.BackNo) };
            State.Status = "back";
            State.BackDay = g.Clock.Day;
            State.WasTakenBack = true;
            if (State.JobId == "") State.OwnTakenBack = true;
            State.CountedThroughDay = g.Clock.Day;
            Flag("back");
            g.Residents.AddFact(Boss, Fill.In(string.IsNullOrWhiteSpace(mine.BackFact) ? Def.BackFact : mine.BackFact, "me", g.Player.Name, "day", g.Clock.Day.ToString()), "life", true);
            g.Story.Apply(mine.OnBack, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
            return new WorkAnswer { Yes = true, Why = "yes", Line = Say(mine.BackYes, Def.BackYes) };
        }
        // ---- Other work ----

        bool Open(JobOffer o)
        {
            if (o.Lives != null && o.Lives.Count > 0 && !o.Lives.Contains(g.Life.Id ?? "")) return false;
            return g.Residents.Defs.ContainsKey(o.Boss ?? "");
        }

        /// <summary>
        /// Every other job this life could ask someone for, whether or not they would say yes
        /// today. There is no board: each one is a person.
        /// </summary>
        public List<JobOffer> Offers()
        {
            var list = new List<JobOffer>();
            if (!Def.Enabled || g.Life == null) return list;
            foreach (var o in Def.Jobs) if (Open(o) && !(o.Id == State.JobId && Employed)) list.Add(o);
            return list;
        }

        /// <summary>Who has said they will put a word in for a job, or null.</summary>
        public string WordFor(string jobId)
        {
            string who;
            return State.Words.TryGetValue(jobId ?? "", out who) && g.Residents.States.ContainsKey(who) ? who : null;
        }

        /// <summary>
        /// Ask someone to put a word in with a boss. The game decides: they have to be someone
        /// that boss listens to, and they have to trust the player enough to put their name to it.
        /// One word per job. It makes the boss easier to ask, and it is theirs to lose.
        /// </summary>
        public WorkAnswer AskWord(string jobId, string localId)
        {
            var offer = Offer(jobId);
            LocalDef local;
            if (!Def.Enabled || g.Life == null || g.Ending != null || offer == null || !Open(offer) || !g.Residents.Defs.TryGetValue(localId ?? "", out local))
                return new WorkAnswer { Why = "unknown", Line = "There is nobody to ask." };
            string boss = g.Residents.Defs[offer.Boss].Name;
            VouchDef word = null;
            foreach (var v in offer.Vouch) if (v.Local == localId) word = v;
            if (word == null) return new WorkAnswer { Why = "not_theirs", Line = local.Name + " has no say with " + boss + "." };
            Func<string, string> say = t => Fill.In(t, "name", local.Name, "boss", boss, "me", g.Player.Name, "place", g.Residents.PlaceName(offer.Place));
            if (WordFor(jobId) != null) return new WorkAnswer { Why = "already", Line = g.Residents.Defs[WordFor(jobId)].Name + " has already said they will speak to " + boss + "." };
            if (g.Residents.States[localId].Trust < word.MinTrust) return new WorkAnswer { Why = "trust", Line = say(word.No) };
            State.Words[jobId] = localId;
            g.Residents.AddFact(localId, say(word.Fact), "life", true);
            return new WorkAnswer { Yes = true, Why = "yes", Line = say(word.Yes) };
        }

        /// <summary>
        /// Ask a boss for a job. The game decides from how that boss feels about the player, eased
        /// by a word from someone who agreed to give one. "own" asks the life's first boss for the
        /// old job back after working somewhere else. A yes starts tomorrow; any hours owed by
        /// the last job are paid out.
        /// </summary>
        public WorkAnswer AskFor(string jobId)
        {
            if (!Def.Enabled || g.Life == null || g.Ending != null) return new WorkAnswer { Why = "unknown", Line = "There is nobody to ask." };
            if (Employed) return new WorkAnswer { Why = "employed", Line = "You have a job. You would have to leave it first." };
            if (jobId == "own" || (jobId ?? "") == State.JobId)
            {
                if ((jobId ?? "") == State.JobId || State.JobId == "") return AskBack();
                string oldBoss = OwnJob == null ? null : OwnJob.Boss;
                if (OwnJob == null || string.IsNullOrEmpty(oldBoss) || !g.Residents.States.ContainsKey(oldBoss)) return new WorkAnswer { Why = "no_boss", Line = "There is nobody to ask." };
                LifeWork own;
                if (!Def.Lives.TryGetValue(g.Life.Id ?? "", out own)) own = new LifeWork();
                string bossName = g.Residents.Defs[oldBoss].Name;
                if (State.OwnTakenBack) return new WorkAnswer { Why = "once", Line = Fill.In(string.IsNullOrWhiteSpace(own.BackNo) ? Def.BackNo : own.BackNo, "boss", bossName) };
                if (g.Residents.States[oldBoss].Trust < (own.BackAboveTrust ?? Def.BackAboveTrust)) return new WorkAnswer { Why = "trust", Line = Fill.In(string.IsNullOrWhiteSpace(own.BackNo) ? Def.BackNo : own.BackNo, "boss", bossName) };
                Start("", OwnJob, "");
                State.WasTakenBack = State.OwnTakenBack = true;
                State.Status = "back";
                Flag("back");
                g.Residents.AddFact(oldBoss, Fill.In(string.IsNullOrWhiteSpace(own.BackFact) ? Def.BackFact : own.BackFact, "me", g.Player.Name, "day", g.Clock.Day.ToString()), "life", true);
                g.Story.Apply(own.OnBack, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
                return new WorkAnswer { Yes = true, Why = "yes", Line = Fill.In(string.IsNullOrWhiteSpace(own.BackYes) ? Def.BackYes : own.BackYes, "boss", bossName) };
            }

            var offer = Offer(jobId);
            if (offer == null || !Open(offer)) return new WorkAnswer { Why = "unknown", Line = "There is no such job to ask for." };
            string boss = g.Residents.Defs[offer.Boss].Name, place = g.Residents.PlaceName(offer.Place);
            Func<string, string> say = t => Fill.In(t, "boss", boss, "me", g.Player.Name, "place", place, "day", g.Clock.Day.ToString());
            if (!g.Story.Holds(offer.If)) return new WorkAnswer { Why = "not_yet", Line = say(string.IsNullOrWhiteSpace(offer.NotYet) ? offer.No : offer.NotYet) };

            VouchDef word = null;
            string who = WordFor(jobId);
            foreach (var v in offer.Vouch) if (v.Local == who) word = v;
            var s = g.Residents.States[offer.Boss];
            int eases = word == null ? 0 : word.Eases;
            if (s.Warmth < offer.MinWarmth - eases || s.Trust < offer.MinTrust - eases)
            {
                // They remember being asked, once a day at most.
                int refused;
                if (!State.Refused.TryGetValue(jobId, out refused) || refused != g.Clock.Day) g.Residents.AddFact(offer.Boss, say(offer.RefusedFact), "life", false);
                State.Refused[jobId] = g.Clock.Day;
                return new WorkAnswer { Why = "feelings", Line = say(offer.No) };
            }

            // Their name is only on it when it was their word that did it.
            bool needed = word != null && (s.Warmth < offer.MinWarmth || s.Trust < offer.MinTrust);
            Start(offer.Id, offer, needed ? word.Local : "");
            State.Words.Remove(jobId);
            g.Story.Set("works_at", offer.Id);
            g.Residents.AddFact(offer.Boss, say(offer.TakenFact), "life", true);
            g.Story.Apply(offer.OnTaken, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
            string line = say(offer.Yes);
            if (needed) line += " " + g.Residents.Defs[word.Local].Name + " put a word in.";
            return new WorkAnswer { Yes = true, Why = "yes", Line = line };
        }

        /// <summary>Changes the job held. Hours the last job still owed are paid now, at its rate.</summary>
        void Start(string jobId, JobDef job, string voucher)
        {
            var old = g.Life.Job;
            var econ = g.Economy.State;
            if (old != null && econ.UnpaidMinutes > 0)
            {
                long pay = (long)Math.Round(econ.UnpaidMinutes / 60.0 * old.NetHourly * 100.0);
                econ.UnpaidMinutes = 0;
                if (pay > 0)
                {
                    g.Economy.Add(pay, "Last wages, " + old.Title);
                    g.Story.Tell("money", Fill.In(Def.LastCheque, "place", g.Residents.PlaceName(old.Place), "amount", Money.Format(pay)));
                }
            }
            int today = g.Clock.Day;
            g.Life.Job = job;
            State.JobId = jobId;
            State.StartDay = today;
            State.Status = "";
            State.LostDay = 0;
            State.BackDay = 0;
            State.CountedThroughDay = today;
            State.WasTakenBack = false;
            State.Voucher = voucher ?? "";
            econ.ShiftsResolvedThrough = Math.Max(econ.ShiftsResolvedThrough, today);
            econ.PaidThroughDay = Math.Max(econ.PaidThroughDay, today);
            g.Story.State.Flags.Remove("job." + jobId);
            // Going back to the life's own job: it also starts tomorrow.
            if (jobId == "") { State.LostDay = today - 1; State.BackDay = today; g.Story.State.Flags.Remove("works_at"); }
        }

        void LetDownVoucher(int day, int minute)
        {
            if (string.IsNullOrEmpty(State.Voucher) || !g.Residents.States.ContainsKey(State.Voucher)) return;
            var offer = Offer(State.JobId);
            VouchDef word = null;
            if (offer != null) foreach (var v in offer.Vouch) if (v.Local == State.Voucher) word = v;
            if (word != null)
            {
                g.Residents.Adjust(word.Local, word.LetDownWarmth, word.LetDownTrust, null);
                g.Residents.AddFact(word.Local, Fill.In(word.LetDownFact, "me", g.Player.Name, "boss", Boss == null ? "them" : g.Residents.Defs[Boss].Name), "life", true, day, minute);
            }
            State.Voucher = "";
        }

        // ---- Save and load ----

        public void Restore(WorkState saved)
        {
            State = saved ?? new WorkState();
            if (State.JobId == null) State.JobId = "";
            if (State.Voucher == null) State.Voucher = "";
            if (State.Status == null) State.Status = "";
            if (State.Words == null) State.Words = new Dictionary<string, string>();
            if (State.Refused == null) State.Refused = new Dictionary<string, int>();
            var offer = Offer(State.JobId);
            if (offer == null) State.JobId = "";
            if (g.Life != null) g.Life.Job = offer ?? OwnJob;
        }
    }
}
