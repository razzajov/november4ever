using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- A roof: read from Data/housing.json. Rent missed, a notice, the locks changed, and then whose floor. ----

    /// <summary>The home a life starts in: which debt is its rent, how it repeats, and who else lives there.</summary>
    public class LifeHousing
    {
        /// <summary>The id of the life's own first rent, under owed in the life file.</summary>
        public string RentDue;
        /// <summary>After that first one the rent repeats by itself: this much, this often.</summary>
        public double Amount;
        public int EveryDays = 28;
        public string Label = "the rent";
        /// <summary>The local it is handed to, or empty for a landlord nobody meets.</summary>
        public string To = "";
        public string Time = "21:00";
        public bool InPerson;
        /// <summary>Days from the notice to the locks, for this home. Left out, the general number.</summary>
        public int? NoticeDays;
        /// <summary>The locks are never changed before this day, whatever was missed. For a notice the story has already served with its own date.</summary>
        public int LockoutNotBeforeDay;
        /// <summary>Locals who live there too. They lose the place with the player, and cannot take the player in.</summary>
        public List<string> Household = new List<string>();
        /// <summary>Where the household goes when the home is lost.</summary>
        public string HouseholdTo;
        public string Notice;
        public string Evicted;
        public string Cleared;
        public List<EffectDef> OnNotice = new List<EffectDef>();
        public List<EffectDef> OnEvicted = new List<EffectDef>();
        public List<EffectDef> OnCleared = new List<EffectDef>();
    }

    /// <summary>A room that can be rented once the home is gone. Money instead of a favour.</summary>
    public class RoomDef
    {
        public string Id;
        public string Name;
        public string Place;
        public double Amount;
        public int EveryDays = 7;
        /// <summary>Paid once, up front, with the first stretch of rent.</summary>
        public double Deposit;
        public string Label = "the room";
        public string To = "";
        public string Time = "18:00";
        public List<string> If;
        public string Taken = "";
    }

    /// <summary>Whether one local would have the player to stay. Anything left out falls back to the general rule.</summary>
    public class HostRule
    {
        public bool Never;
        public string Says;
        public int? MinWarmth;
        public int? MinTrust;
        public int? MaxNights;
        public bool? Meals;
        public List<string> If;
    }

    public class HostRules
    {
        public int MinWarmth = 62;
        public int MinTrust = 55;
        /// <summary>Nights that cost nothing. After them every night that is not paid for wears on the host.</summary>
        public int WelcomeNights = 3;
        public int MaxNights = 10;
        public int StrainWarmth = 2;
        public int StrainTrust = 1;
        /// <summary>The host asks the player to go when their warmth falls below this.</summary>
        public int LeaveBelowWarmth = 48;
        /// <summary>Days before someone who asked the player to go would have them back.</summary>
        public int CooldownDays = 14;
        /// <summary>Dollars that cover one night, when the player puts money toward their keep.</summary>
        public double NightValue = 12;
        /// <summary>Whether a guest is fed.</summary>
        public bool Meals = true;
        public Dictionary<string, HostRule> Locals = new Dictionary<string, HostRule>();
    }

    public class HousingWording
    {
        public string Notice = "A notice to quit is taped to the door. {amount} in rent is owed. The locks change on {weekday}, day {day}.";
        public string Cleared = "The rent is paid up. The notice comes off the door.";
        public string Evicted = "The locks have been changed at {home}. What was inside is in black bags on the landing.";
        public string HostYes = "{name} says you can stay. {place}.";
        public string HostNo = "{name} cannot have you.";
        public string HostHousehold = "{name} has lost the same roof you have.";
        public string HostMinor = "{name} is a child. It is not their door to open.";
        public string HostWorn = "{name} has already had you once. Not again this soon.";
        public string HostAsksToGo = "{name} says it, kindly and without looking at you: it is time you found somewhere else.";
        public string HostFact = "I told {me} they could sleep at mine for a few nights. They have nowhere else.";
        public string HostGoneFact = "I had {me} at mine for {nights} nights and then I had to ask them to go. I did not like doing it.";
        public string ChipInFact = "{me} put {amount} toward their keep while staying with me. They did not have to be asked.";
        public string Rough = "You sleep at {place}. It is not sleep.";
        public string SeenRoughFact = "{me} was asleep at {place} at {time} on day {day}, in yesterday's clothes. They have nowhere to go.";
        public string RoomTaken = "You take {room}. {amount} down, and {rent} every {days} days.";
        /// <summary>What the player reads on their own door while the notice is up.</summary>
        public string DoorNotice = "Taped to the door at eye height: {amount} owed. The locks change on {weekday}, day {day}, at {time}.";
        /// <summary>What happens at the door of a home that has been lost.</summary>
        public string DoorLocked = "The key goes in and does not turn. The lock is new, brass, too bright for the door.";
        /// <summary>The goal line while the notice is up.</summary>
        public string GoalNotice = "Find {amount} for the rent, or the locks change";
        /// <summary>The goal line with no home and nobody's floor.</summary>
        public string GoalOut = "Find somewhere to sleep tonight";
        public string StatusHost = "Sleeping on {name}'s floor. Night {nights}; the welcome is good for about {max}.";
        public string StatusOut = "No key to anywhere.";
    }

    public class HousingDef
    {
        public bool Enabled = true;
        /// <summary>Rents missed before a notice goes on the door.</summary>
        public int NoticeAfterMissed = 1;
        /// <summary>Rents missed and still unpaid at which the locks change at once, whatever the notice says.</summary>
        public int EvictAfterMissed = 2;
        /// <summary>Days from the notice to the locks being changed, if the rent is still not paid.</summary>
        public int NoticeDays = 10;
        public string NoticeTime = "09:00";
        public string LockoutTime = "10:00";
        public HostRules Hosts = new HostRules();
        public List<RoomDef> Rooms = new List<RoomDef>();
        public Dictionary<string, LifeHousing> Lives = new Dictionary<string, LifeHousing>();
        public HousingWording Wording = new HousingWording();

        public const string FileName = "housing.json";

        public static HousingDef Load(string dataDir)
        {
            var def = DataFile.Read<HousingDef>(dataDir, FileName);
            if (def == null) return new HousingDef { Enabled = false };
            if (def.Hosts == null) def.Hosts = new HostRules();
            if (def.Wording == null) def.Wording = new HousingWording();
            return def;
        }
    }

    // ---- State ----

    /// <summary>A rent the game added by itself, so it can be put back on the life's list after a load.</summary>
    public class RentDue
    {
        public string Id;
        /// <summary>"life" for the home the life starts in, otherwise a room's id, "@" and the day it was taken.</summary>
        public string Tenancy;
        public int Day;
    }

    public class HousingState
    {
        /// <summary>"home", "notice" or "out".</summary>
        public string Status = "home";
        /// <summary>"life", a room's id, or empty with no home.</summary>
        public string Tenancy = "life";
        public string HomePlace;
        public int TenancyStartDay;
        public double NoticeAbs = -1;
        public double LockoutAbs = -1;
        public bool NoticeTold;
        public int EvictedDay;
        public List<RentDue> Rents = new List<RentDue>();
        /// <summary>The local the player is staying with, or empty.</summary>
        public string Host = "";
        public int HostNights;
        /// <summary>Nights already paid for with money toward their keep.</summary>
        public int PaidNights;
        /// <summary>The day each local asked the player to go.</summary>
        public Dictionary<string, int> AskedToGo = new Dictionary<string, int>();
        public int RoughNights;
        /// <summary>Locals who lost the home too, and where they are staying.</summary>
        public Dictionary<string, string> Rehomed = new Dictionary<string, string>();
    }

    public class StayAnswer
    {
        public bool Yes;
        /// <summary>"yes", "minor", "household", "never", "not_yet", "worn_out", "feelings" or "unknown".</summary>
        public string Why;
        public string Line;
    }

    /// <summary>
    /// Whether the player has a home, and where they sleep. Missed rent brings a notice, the
    /// notice brings a lockout, and after that it is a local who will have them, a rented room,
    /// or a bench. A host's welcome wears out a night at a time.
    /// </summary>
    public sealed class Housing
    {
        readonly GameSession g;
        public readonly HousingDef Def;
        public HousingState State = new HousingState();

        public Housing(GameSession session, HousingDef def)
        {
            g = session;
            Def = def ?? new HousingDef { Enabled = false };
            State.HomePlace = g.Life == null ? null : g.Life.Home;
            if (LifeRules == null) State.Tenancy = "";
        }

        public bool Active { get { return Def.Enabled && g.Life != null; } }
        /// <summary>The rules for the home this life starts in, or null when the life has no rent to miss.</summary>
        public LifeHousing LifeRules
        {
            get
            {
                LifeHousing rules;
                return g.Life != null && Def.Lives.TryGetValue(g.Life.Id ?? "", out rules) ? rules : null;
            }
        }
        public bool Housed { get { return State.Status != "out"; } }
        public string HomePlace { get { return Housed ? State.HomePlace : null; } }
        public string Host { get { return string.IsNullOrEmpty(State.Host) ? null : State.Host; } }

        RoomDef Room(string id)
        {
            foreach (var r in Def.Rooms) if (r.Id == id) return r;
            return null;
        }

        /// <summary>One stay in one home. Taking the same room a second time is a new one.</summary>
        string TenancyKey { get { return State.Tenancy == "life" ? "life" : State.Tenancy + "@" + State.TenancyStartDay; } }

        string Weekday(int day) { return Fill.Weekday(g.Clock.Weekdays[(Math.Max(1, day) - 1) % g.Clock.Weekdays.Length]); }

        // ---- Rent that repeats ----

        /// <summary>Call before money owed is looked at. Adds the next rent of the current home once it is a rent-length away.</summary>
        public void EnsureDues(double now)
        {
            if (!Active || !Housed || string.IsNullOrEmpty(State.Tenancy)) return;
            int today = GameClock.DayOf(now);
            for (int guard = 0; guard < 400; guard++)
            {
                int n = 0;
                foreach (var r in State.Rents) if (r.Tenancy == TenancyKey) n++;
                int every, day;
                if (State.Tenancy == "life")
                {
                    var rules = LifeRules;
                    var first = rules == null ? null : g.Economy.DueDef(rules.RentDue ?? "");
                    if (rules == null || first == null || rules.Amount <= 0 || rules.EveryDays <= 0) return;
                    every = rules.EveryDays;
                    day = first.Day + (n + 1) * every;
                }
                else
                {
                    var room = Room(State.Tenancy);
                    if (room == null || room.Amount <= 0 || room.EveryDays <= 0) return;
                    every = room.EveryDays;
                    day = State.TenancyStartDay + (n + 1) * every;
                }
                if (day > today + every) return;
                var rent = new RentDue { Id = "rent." + TenancyKey + "." + (n + 1), Tenancy = TenancyKey, Day = day };
                State.Rents.Add(rent);
                RuntimeDues.Ensure(g, DueFor(rent));
            }
        }

        DueDef DueFor(RentDue rent)
        {
            if (rent.Tenancy == "life")
            {
                var rules = LifeRules;
                if (rules == null) return null;
                return new DueDef { Id = rent.Id, To = rules.To ?? "", Label = rules.Label, Amount = rules.Amount, Day = rent.Day, Time = rules.Time, InPerson = rules.InPerson };
            }
            int cut = rent.Tenancy.IndexOf('@');
            var room = Room(cut < 0 ? rent.Tenancy : rent.Tenancy.Substring(0, cut));
            if (room == null) return null;
            return new DueDef { Id = rent.Id, To = room.To ?? "", Label = room.Label, Amount = room.Amount, Day = rent.Day, Time = room.Time };
        }

        /// <summary>Rents of the current home that came due and are still not paid in full, oldest first.</summary>
        public List<DueDef> Arrears()
        {
            var list = new List<DueDef>();
            if (!Active || string.IsNullOrEmpty(State.Tenancy)) return list;
            var ids = new List<string>();
            if (State.Tenancy == "life" && LifeRules != null && !string.IsNullOrEmpty(LifeRules.RentDue)) ids.Add(LifeRules.RentDue);
            foreach (var r in State.Rents) if (r.Tenancy == TenancyKey) ids.Add(r.Id);
            foreach (var id in ids)
            {
                var def = g.Economy.DueDef(id);
                if (def == null || !g.Economy.Active(def) || g.Economy.Remaining(id) <= 0) continue;
                if (g.Economy.Due(id).Status == "late") list.Add(def);
            }
            list.Sort((a, b) => g.Economy.DueAbs(a).CompareTo(g.Economy.DueAbs(b)));
            return list;
        }

        public long ArrearsCents()
        {
            long total = 0;
            foreach (var d in Arrears()) total += g.Economy.Remaining(d.Id);
            return total;
        }

        int NoticeDays
        {
            get
            {
                var mine = State.Tenancy == "life" ? LifeRules : null;
                return mine != null && mine.NoticeDays.HasValue ? mine.NoticeDays.Value : Def.NoticeDays;
            }
        }

        /// <summary>The first moment at this time of day that is after the given moment.</summary>
        static double NextAt(double after, string hm)
        {
            int minute = Math.Max(0, TimeUtil.ParseHm(hm));
            double at = GameClock.Abs(GameClock.DayOf(after), minute);
            return at > after ? at : at + GameClock.MinutesPerDay;
        }

        /// <summary>Call after the clock moves and money owed has been looked at.</summary>
        public void Advance(double now)
        {
            if (!Active || g.Ending != null) return;
            if (Housed && !string.IsNullOrEmpty(State.Tenancy))
            {
                var late = Arrears();
                if (late.Count == 0)
                {
                    if (State.NoticeTold) Clear();
                    State.NoticeAbs = State.LockoutAbs = -1;
                    State.NoticeTold = false;
                }
                else
                {
                    if (State.NoticeAbs < 0 && late.Count >= Math.Max(1, Def.NoticeAfterMissed))
                    {
                        State.NoticeAbs = NextAt(g.Economy.DueAbs(late[Math.Max(1, Def.NoticeAfterMissed) - 1]), Def.NoticeTime);
                        State.LockoutAbs = GameClock.Abs(GameClock.DayOf(State.NoticeAbs) + Math.Max(1, NoticeDays), Math.Max(0, TimeUtil.ParseHm(Def.LockoutTime)));
                    }
                    if (Def.EvictAfterMissed > 0 && late.Count >= Def.EvictAfterMissed)
                    {
                        double atOnce = NextAt(g.Economy.DueAbs(late[Def.EvictAfterMissed - 1]), Def.LockoutTime);
                        if (State.LockoutAbs < 0 || atOnce < State.LockoutAbs) State.LockoutAbs = atOnce;
                    }
                    var mine = State.Tenancy == "life" ? LifeRules : null;
                    if (mine != null && mine.LockoutNotBeforeDay > 0 && State.LockoutAbs >= 0)
                        State.LockoutAbs = Math.Max(State.LockoutAbs, GameClock.Abs(mine.LockoutNotBeforeDay, Math.Max(0, TimeUtil.ParseHm(Def.LockoutTime))));
                    if (State.NoticeAbs >= 0 && !State.NoticeTold && now >= State.NoticeAbs) Notice();
                    if (State.LockoutAbs >= 0 && now >= State.LockoutAbs) Evict(State.LockoutAbs);
                }
            }
        }

        void Notice()
        {
            State.NoticeTold = true;
            State.Status = "notice";
            g.Story.Set("housing", "notice");
            int day = GameClock.DayOf(State.NoticeAbs), minute = GameClock.MinuteOf(State.NoticeAbs), outDay = GameClock.DayOf(State.LockoutAbs);
            var rules = State.Tenancy == "life" ? LifeRules : null;
            string text = rules != null && !string.IsNullOrWhiteSpace(rules.Notice) ? rules.Notice : Def.Wording.Notice;
            g.Story.Tell("money", Fill.In(text, "amount", Money.Format(ArrearsCents()), "weekday", Weekday(outDay), "day", outDay.ToString()), false, day, minute);
            if (rules != null) g.Story.Apply(rules.OnNotice, day, minute);
        }

        void Clear()
        {
            State.Status = "home";
            g.Story.Set("housing", "home");
            var rules = State.Tenancy == "life" ? LifeRules : null;
            string text = rules != null && !string.IsNullOrWhiteSpace(rules.Cleared) ? rules.Cleared : Def.Wording.Cleared;
            g.Story.Tell("money", text);
            if (rules != null) g.Story.Apply(rules.OnCleared, g.Clock.Day, GameClock.MinuteOf(g.Clock.AbsMinute));
        }

        void Evict(double at)
        {
            int day = GameClock.DayOf(at), minute = GameClock.MinuteOf(at);
            var rules = State.Tenancy == "life" ? LifeRules : null;
            string home = g.Residents.PlaceName(State.HomePlace);
            // Rent that had not come due yet goes with the home. What was already missed is still owed.
            string key = TenancyKey;
            foreach (var rent in State.Rents.FindAll(r => r.Tenancy == key && GameClock.Abs(r.Day, 0) > at))
            {
                State.Rents.Remove(rent);
                g.Life.Owed.RemoveAll(d => d.Id == rent.Id);
                g.Economy.State.Dues.RemoveAll(d => d.Id == rent.Id);
            }
            State.Status = "out";
            State.EvictedDay = day;
            State.NoticeAbs = State.LockoutAbs = -1;
            State.NoticeTold = false;
            g.Story.Set("housing", "evicted");
            string text = rules != null && !string.IsNullOrWhiteSpace(rules.Evicted) ? rules.Evicted : Def.Wording.Evicted;
            g.Story.Tell("event", Fill.In(text, "home", home), true, day, minute);
            if (rules != null)
            {
                if (!string.IsNullOrEmpty(rules.HouseholdTo) && g.World.Place(rules.HouseholdTo) != null)
                    foreach (var id in rules.Household)
                        if (g.Residents.Defs.ContainsKey(id)) State.Rehomed[id] = rules.HouseholdTo;
                ApplyRehomed();
                g.Story.Apply(rules.OnEvicted, day, minute);
            }
        }

        void ApplyRehomed()
        {
            g.Residents.Rehomed.Clear();
            foreach (var kv in State.Rehomed) g.Residents.Rehomed[kv.Key] = kv.Value;
        }

        // ---- Whose floor ----

        HostRule RuleFor(string localId)
        {
            HostRule own;
            return Def.Hosts.Locals.TryGetValue(localId ?? "", out own) ? own : null;
        }

        /// <summary>
        /// Ask a local for a place to sleep. The game decides: an adult with their own door, close
        /// enough, who has not just had the player and asked them to go. A yes makes them the
        /// host from tonight.
        /// </summary>
        public StayAnswer AskToStay(string localId)
        {
            var answer = WouldHost(localId);
            if (!answer.Yes) return answer;
            if (State.Host != localId) { State.Host = localId; State.HostNights = 0; State.PaidNights = 0; }
            g.Story.Set("staying_with", localId);
            g.Residents.AddFact(localId, Fill.In(Def.Wording.HostFact, "me", g.Player.Name), "life", true);
            return answer;
        }

        /// <summary>
        /// What a local would say if asked for a floor right now, with nothing changed. The same
        /// rules as AskToStay, so a conversation can be told the answer before it is asked.
        /// </summary>
        public StayAnswer WouldHost(string localId)
        {
            var w = Def.Wording;
            LocalDef local;
            if (!Active || g.Ending != null || !g.Residents.Defs.TryGetValue(localId ?? "", out local))
                return new StayAnswer { Why = "unknown", Line = "There is nobody to ask." };
            Func<string, string, StayAnswer> no = (why, line) => new StayAnswer { Why = why, Line = Fill.In(string.IsNullOrWhiteSpace(line) ? w.HostNo : line, "name", local.Name, "me", g.Player.Name) };

            if (g.Residents.IsAway(localId)) return no("away", null);
            if (!local.IsAdult) return no("minor", w.HostMinor);
            var life = LifeRules;
            if (life != null && life.Household.Contains(localId)) return no("household", Housed ? null : w.HostHousehold);
            var own = RuleFor(localId);
            if (own != null && own.Never) return no("never", own.Says);
            int asked;
            if (State.AskedToGo.TryGetValue(localId, out asked) && g.Clock.Day < asked + Def.Hosts.CooldownDays) return no("worn_out", w.HostWorn);
            if (own != null && !g.Story.Holds(own.If)) return no("not_yet", own.Says);
            var s = g.Residents.States[localId];
            int minWarmth = own != null && own.MinWarmth.HasValue ? own.MinWarmth.Value : Def.Hosts.MinWarmth;
            int minTrust = own != null && own.MinTrust.HasValue ? own.MinTrust.Value : Def.Hosts.MinTrust;
            if (s.Warmth < minWarmth || s.Trust < minTrust) return no("feelings", own == null ? null : own.Says);
            return new StayAnswer { Yes = true, Why = "yes", Line = Fill.In(w.HostYes, "name", local.Name, "place", Capital(g.Residents.PlaceName(local.Home))) };
        }

        /// <summary>Whether this local could be asked for a floor at all: the player needs one, and it is not already theirs.</summary>
        public bool NeedsFloor { get { return Active && (State.Status != "home" || Host != null) && g.Ending == null; } }

        /// <summary>The home that was lost, while the player has none. Null otherwise.</summary>
        public string LostHome { get { return Active && !Housed ? State.HomePlace : null; } }

        /// <summary>The most nights the current host will have the player.</summary>
        public int HostMaxNights
        {
            get
            {
                if (Host == null) return 0;
                var own = RuleFor(State.Host);
                return own != null && own.MaxNights.HasValue ? own.MaxNights.Value : Def.Hosts.MaxNights;
            }
        }

        /// <summary>What the player finds on their own door: the notice while it is up, the new lock once it has been changed. Null when there is nothing.</summary>
        public string DoorLine(string placeId)
        {
            if (!Active || string.IsNullOrEmpty(placeId)) return null;
            if (!Housed && placeId == State.HomePlace) return Def.Wording.DoorLocked;
            if (State.Status == "notice" && State.NoticeTold && placeId == State.HomePlace && State.LockoutAbs >= 0)
            {
                int day = GameClock.DayOf(State.LockoutAbs);
                return Fill.In(Def.Wording.DoorNotice, "amount", Money.Format(ArrearsCents()), "weekday", Weekday(day), "day", day.ToString(), "time", TimeUtil.FormatHm(GameClock.MinuteOf(State.LockoutAbs)));
            }
            return null;
        }

        static string Capital(string s) { return string.IsNullOrEmpty(s) ? "" : char.ToUpper(s[0]) + s.Substring(1); }

        /// <summary>Stop staying with the host, by the player's own choice. Nothing is held against them.</summary>
        public void LeaveHost()
        {
            State.Host = "";
            State.HostNights = State.PaidNights = 0;
            g.Story.State.Flags.Remove("staying_with");
        }

        /// <summary>Put money toward the host's bills. Each stretch of it covers a night that would otherwise wear on them.</summary>
        public string ChipIn(long cents)
        {
            if (!Active || Host == null) return "You are not staying with anyone.";
            long night = Money.Cents(Def.Hosts.NightValue);
            if (cents <= 0 || night <= 0) return "Nothing to give.";
            if (!g.Economy.Spend(cents, "Toward my keep at " + g.Residents.Defs[State.Host].Name + "'s")) return "You do not have " + Money.Format(cents) + ".";
            int nights = (int)(cents / night);
            State.PaidNights += nights;
            if (nights > 0) g.Residents.Adjust(State.Host, 1, 2, null);
            g.Residents.AddFact(State.Host, Fill.In(Def.Wording.ChipInFact, "me", g.Player.Name, "amount", Money.Format(cents)), "life", true);
            return null;
        }

        /// <summary>Whether tonight's host feeds a guest.</summary>
        public bool HostFeeds
        {
            get
            {
                if (Host == null) return false;
                var own = RuleFor(State.Host);
                return own != null && own.Meals.HasValue ? own.Meals.Value : Def.Hosts.Meals;
            }
        }

        // ---- A rented room ----

        public List<RoomDef> RoomsToLet()
        {
            var list = new List<RoomDef>();
            if (!Active) return list;
            foreach (var r in Def.Rooms)
                if (g.Story.Holds(r.If) && g.World.Place(r.Place ?? "") != null && State.Tenancy != r.Id) list.Add(r);
            return list;
        }

        /// <summary>Take a room: the deposit and the first stretch of rent, now. Returns what is wrong, or null.</summary>
        public string RentRoom(string roomId)
        {
            if (!Active || g.Ending != null) return "There is no room to take.";
            RoomDef room = null;
            foreach (var r in RoomsToLet()) if (r.Id == roomId) room = r;
            if (room == null) return "There is no room called '" + roomId + "' to let.";
            if (Housed) return "You have a place already.";
            long cost = Money.Cents(room.Deposit) + Money.Cents(room.Amount);
            if (cost > g.Economy.Cents) return "You do not have " + Money.Format(cost) + ".";
            g.Economy.Add(-cost, "Deposit and first rent, " + room.Name);
            State.Status = "home";
            State.Tenancy = room.Id;
            State.TenancyStartDay = g.Clock.Day;
            State.HomePlace = room.Place;
            State.NoticeAbs = State.LockoutAbs = -1;
            State.NoticeTold = false;
            LeaveHost();
            g.Story.Set("housing", "home");
            string text = string.IsNullOrWhiteSpace(room.Taken) ? Def.Wording.RoomTaken : room.Taken;
            g.Story.Tell("money", Fill.In(text, "room", room.Name, "amount", Money.Format(cost), "rent", Money.Format(Money.Cents(room.Amount)), "days", room.EveryDays.ToString()));
            EnsureDues(g.Clock.AbsMinute);
            return null;
        }

        // ---- Nights ----

        /// <summary>Where tonight is slept: "host", "home" or "rough". Sets where the player is.</summary>
        public string Bed()
        {
            if (!Active) { if (g.Life != null) g.PlayerPlace = g.Life.Home; return "home"; }
            if (Host != null) { g.PlayerPlace = g.Residents.Defs[State.Host].Home; return "host"; }
            if (Housed) { g.PlayerPlace = State.HomePlace; return "home"; }
            if (string.IsNullOrEmpty(g.PlayerPlace)) g.PlayerPlace = g.Body.Def.Cold.DefaultPlace;
            return "rough";
        }

        /// <summary>The morning after. kind is what Bed returned the night before.</summary>
        public void Morning(string kind)
        {
            if (!Active || g.Ending != null) return;
            int day = g.Clock.Day, minute = GameClock.MinuteOf(g.Clock.AbsMinute);
            if (kind == "rough")
            {
                State.RoughNights++;
                string place = g.Residents.PlaceName(g.PlayerPlace);
                g.Body.NightOutside(g.PlayerPlace);
                g.Story.Tell("event", Fill.In(Def.Wording.Rough, "place", place), false, day, minute);
                foreach (var id in g.Residents.Defs.Keys)
                {
                    if (g.Residents.WhereIs(id).Place != g.PlayerPlace || g.Residents.IsAsleep(id, g.Clock.AbsMinute)) continue;
                    g.Residents.AddFact(id, Fill.In(Def.Wording.SeenRoughFact, "me", g.Player.Name, "place", place, "time", TimeUtil.FormatHm(minute), "day", day.ToString()), "direct", false, day, minute);
                }
                return;
            }
            g.Body.NightInBed();
            if (kind != "host" || Host == null) return;

            string host = State.Host;
            var rules = Def.Hosts;
            var own = RuleFor(host);
            State.HostNights++;
            if (State.HostNights > rules.WelcomeNights)
            {
                if (State.PaidNights > 0) State.PaidNights--;
                else g.Residents.Adjust(host, -rules.StrainWarmth, -rules.StrainTrust, null);
            }
            int max = own != null && own.MaxNights.HasValue ? own.MaxNights.Value : rules.MaxNights;
            if (State.HostNights < max && g.Residents.States[host].Warmth >= rules.LeaveBelowWarmth) return;

            string name = g.Residents.Defs[host].Name;
            g.Residents.AddFact(host, Fill.In(Def.Wording.HostGoneFact, "me", g.Player.Name, "nights", State.HostNights.ToString()), "life", true, day, minute);
            g.Story.Tell("event", Fill.In(Def.Wording.HostAsksToGo, "name", name), true, day, minute);
            State.AskedToGo[host] = day;
            LeaveHost();
        }

        // ---- Save and load ----

        public void Restore(HousingState saved)
        {
            if (saved == null) return;
            State = saved;
            if (State.Rents == null) State.Rents = new List<RentDue>();
            if (State.AskedToGo == null) State.AskedToGo = new Dictionary<string, int>();
            if (State.Rehomed == null) State.Rehomed = new Dictionary<string, string>();
            if (State.Host == null) State.Host = "";
            if (string.IsNullOrEmpty(State.HomePlace) && g.Life != null) State.HomePlace = g.Life.Home;
            foreach (var rent in State.Rents) RuntimeDues.Ensure(g, DueFor(rent));
            ApplyRehomed();
        }
    }
}
