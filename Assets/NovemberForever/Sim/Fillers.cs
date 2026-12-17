using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    // ---- The rest of the town: read from Data/fillers.json, never changed at runtime. ----

    /// <summary>Somewhere fillers go in and do something: the diner, the bar, a shop. Its key is the world place id, which is also what its opening hours go by.</summary>
    public class FillerVenueDef
    {
        /// <summary>The world place locals are at when they are here, when it is not the venue's own key (the laundromat's is its door).</summary>
        public string Place = "";
        /// <summary>The most people the room holds before fillers stop coming in. Locals who are there count first, so they are never crowded out.</summary>
        public int Room = 4;
        /// <summary>Anchor on the sidewalk outside, where they are once they have left. Empty: the venue's key with "_door".</summary>
        public string Door = "";
        /// <summary>Anchor where they order and pay. Empty: the first spot.</summary>
        public string OrderAt = "";
        /// <summary>Anchors they eat, drink, browse or wait at. Several people share one, a little apart.</summary>
        public List<string> Spots = new List<string>();
        /// <summary>The spots that are seats: whoever is there sits.</summary>
        public List<string> Seats = new List<string>();
        /// <summary>How high the seats are, in metres, so a sitting body is lifted onto a stool rather than a chair.</summary>
        public float SeatHeight = 0.45f;
        /// <summary>Anchor outside where they stand for a smoke between rounds. Empty: nobody does.</summary>
        public string SmokeAt = "";
        public List<FillerMenuItem> Menu = new List<FillerMenuItem>();
    }

    public class FillerMenuItem
    {
        public string Item;
        /// <summary>Hours it is asked for. Empty: any time the place is open.</summary>
        public string From = "", To = "";
    }

    /// <summary>One thing in a filler's day. They are taken in order; one that cannot happen (shut, full, running too late) is skipped.</summary>
    public class FillerRoutineDef
    {
        /// <summary>When they set off, "HH:MM". Times before 04:00 are after midnight: the filler's day runs 04:00 to 04:00.</summary>
        public string At;
        /// <summary>Up to this many minutes later, different for each person and each day.</summary>
        public int Spread = 15;
        /// <summary>eat, drink, shop, laundry, read, work, stand, sit, bus, round or stroll.</summary>
        public string Do;
        /// <summary>Where: venue ids for eat, drink, shop, laundry and read; anchors for the rest. One is picked; a round visits them all.</summary>
        public List<string> Where = new List<string>();
        /// <summary>How long, in minutes, least and most. For a round, at each stop.</summary>
        public int[] For;
        /// <summary>For work and bus: when it ends, "HH:MM".</summary>
        public string Until = "";
        /// <summary>Chance in 100 that they do this today.</summary>
        public int Chance = 100;
        /// <summary>For drink: how many, least and most. For stroll: how many of the places they pass.</summary>
        public int[] Rounds;
        /// <summary>Through a gate and gone: they are seen arriving and leaving, not in between.</summary>
        public bool OutOfSight;
        /// <summary>What they are doing there, as an onlooker would put it. Empty: the usual wording for the kind.</summary>
        public string Detail = "";
    }

    public class FillerRoleDef
    {
        /// <summary>What they do for a living, as the town would say it.</summary>
        public string Job = "";
        /// <summary>Weekdays they follow the routine. Empty: every day. Other days they follow day_off.</summary>
        public List<string> Days = new List<string>();
        public List<FillerRoutineDef> Routine = new List<FillerRoutineDef>();
        public List<FillerRoutineDef> DayOff = new List<FillerRoutineDef>();
    }

    /// <summary>How a filler looks: one of the existing character models, tinted and resized so no two read the same.</summary>
    public class FillerLookDef
    {
        /// <summary>A character prefab under Resources/Characters.</summary>
        public string Base;
        public float[] Tint = { 1f, 1f, 1f };
        public float Height = 1f, Width = 1f;
    }

    /// <summary>
    /// One of the rest of the town. A name, a job and a routine: no history, no memory, no feelings
    /// about anyone. The player cannot talk to them. They say hello and they order, from the fixed lines.
    /// </summary>
    public class FillerDef
    {
        public string Id;
        public string Name;
        public string FullName = "";
        public int Age = 40;
        public string Role;
        public FillerLookDef Look = new FillerLookDef();
        /// <summary>The anchor they come from and go back to: a street end, or the door of a block of flats.</summary>
        public string Home;
        /// <summary>The one true thing about them. Not used by the game yet: it is what a local could be allowed to say if that is ever wanted.</summary>
        public string Card = "";
        /// <summary>How they talk: a key into the lines' manners (gruff, sunny, dry, shy and so on). It decides which hello and which one-liner they have.</summary>
        public string Manner = "";
        /// <summary>One-liners that are theirs alone, for when the player tries to talk to them. Used before the manner's.</summary>
        public List<string> Own = new List<string>();
        /// <summary>People they greet by name: locals by id, other fillers by id, and "player" for the played character.</summary>
        public List<string> Knows = new List<string>();
    }

    /// <summary>Everything a filler can say. One of each list is picked, the same one for the same person at the same time.</summary>
    public class FillerLines
    {
        /// <summary>By part of the day: morning, afternoon, evening, night.</summary>
        public Dictionary<string, List<string>> Hello = new Dictionary<string, List<string>>();
        /// <summary>A hello to someone they know. {hello} and {name} are filled in.</summary>
        public List<string> HelloByName = new List<string>();
        /// <summary>When the player tries to talk to them.</summary>
        public List<string> BrushOff = new List<string>();
        /// <summary>What they say as each thing starts, by what it is: order, drink, pay, shop, smoke, work, bus. {item} is filled in.</summary>
        public Dictionary<string, List<string>> Doing = new Dictionary<string, List<string>>();
        /// <summary>Remarks to nobody in particular while they stand or sit about.</summary>
        public List<string> Remarks = new List<string>();
        /// <summary>
        /// The same lists again for each way of talking, by manner. Whatever a manner has is used instead of
        /// the common list; whatever it leaves out falls back to it. This is all the personality a filler has.
        /// </summary>
        public Dictionary<string, FillerLines> Manners = new Dictionary<string, FillerLines>();

        public int Kinds()
        {
            int n = (HelloByName.Count > 0 ? 1 : 0) + (BrushOff.Count > 0 ? 1 : 0) + Remarks.Count;
            foreach (var kv in Hello) if (kv.Value.Count > 0) n++;
            foreach (var kv in Doing) if (kv.Value.Count > 0) n++;
            if (Manners != null) foreach (var kv in Manners) if (kv.Value != null) n += kv.Value.Kinds();
            return n;
        }
    }

    public class FillerSettings
    {
        public bool Enabled = true;
        public int Seed = 1977;
        /// <summary>The most filler bodies in the world at once. Only those near the camera are given one.</summary>
        public int MaxBodies = 24;
        /// <summary>Metres from the camera inside which a filler is given a body, and beyond which it is taken away.</summary>
        public float ShowWithin = 70f, HideBeyond = 90f;
        /// <summary>Walking pace in metres a second, and the minutes a walk is taken to be when the town has not said how far it is.</summary>
        public double Pace = 1.4;
        public int WalkMinutes = 6;
        /// <summary>Running later than this, in minutes, they give the thing up for today.</summary>
        public int TooLate = 45;
        /// <summary>Chance in 100 that they say hello to someone they pass, and game minutes before they say it to the same person again.</summary>
        public int HelloChance = 60;
        public int HelloAgainMinutes = 180;
        /// <summary>Chance in 100 that they say their line as they start something, and the game minutes between one person's idle remarks.</summary>
        public int SayChance = 70;
        public int RemarkMinutes = 40;
        /// <summary>How each thing is put in words for the debug view: by step kind. {item} and {place} are filled in.</summary>
        public Dictionary<string, string> Wording = new Dictionary<string, string>();
        public Dictionary<string, FillerVenueDef> Venues = new Dictionary<string, FillerVenueDef>();
        public Dictionary<string, FillerRoleDef> Roles = new Dictionary<string, FillerRoleDef>();
        public List<FillerDef> People = new List<FillerDef>();
        public FillerLines Lines = new FillerLines();
        /// <summary>The town's lots file, under the data folder. A person whose home is a lot id lives behind that lot's front door.</summary>
        public string LotsFile = "town/harlan_mills_lots.json";
        /// <summary>The houses read from it. Not part of fillers.json.</summary>
        [Newtonsoft.Json.JsonIgnore] public FillerHomes Homes = new FillerHomes();

        public const string FileName = "fillers.json";

        /// <summary>Reads Data/fillers.json. A missing file gives a town with no fillers; a broken one says why and gives the same.</summary>
        public static FillerSettings Load(string dataDir, out string problem)
        {
            problem = null;
            string path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return new FillerSettings { Enabled = false };
            try
            {
                var s = Json.Parse<FillerSettings>(File.ReadAllText(path)) ?? new FillerSettings { Enabled = false };
                s.Fill();
                s.Homes = FillerHomes.Load(Path.Combine(dataDir, s.LotsFile ?? ""));
                problem = s.Problem();
                if (problem != null) { problem = FileName + ": " + problem; s.Enabled = false; }
                return s;
            }
            catch (Exception e)
            {
                problem = FileName + ": " + e.Message;
                return new FillerSettings { Enabled = false };
            }
        }

        void Fill()
        {
            if (Venues == null) Venues = new Dictionary<string, FillerVenueDef>();
            if (Roles == null) Roles = new Dictionary<string, FillerRoleDef>();
            if (People == null) People = new List<FillerDef>();
            if (Lines == null) Lines = new FillerLines();
            if (Wording == null) Wording = new Dictionary<string, string>();
            MaxBodies = Math.Max(0, MaxBodies);
            WalkMinutes = Math.Max(1, WalkMinutes);
            if (Pace <= 0.1) Pace = 1.4;
            if (HideBeyond < ShowWithin + 5f) HideBeyond = ShowWithin + 5f;
        }

        static readonly HashSet<string> Kinds = new HashSet<string> { "eat", "drink", "shop", "laundry", "read", "work", "stand", "sit", "bus", "round", "stroll" };
        static readonly HashSet<string> VenueKinds = new HashSet<string> { "eat", "drink", "shop", "laundry", "read" };

        /// <summary>What is wrong with the file, or null. Checked once at load so a typo is a clear message, not a person standing in a wall.</summary>
        public string Problem()
        {
            foreach (var kv in Venues)
            {
                if (kv.Value == null || kv.Value.Spots == null || kv.Value.Spots.Count == 0) return "venue '" + kv.Key + "' needs at least one spot";
                foreach (var seat in kv.Value.Seats) if (!kv.Value.Spots.Contains(seat)) return "venue '" + kv.Key + "': seat '" + seat + "' is not one of its spots";
            }
            foreach (var kv in Roles)
            {
                if (kv.Value == null) return "role '" + kv.Key + "' is empty";
                foreach (var list in new[] { kv.Value.Routine, kv.Value.DayOff })
                {
                    if (list == null) continue;
                    foreach (var r in list)
                    {
                        string where = "role '" + kv.Key + "', " + (r == null ? "?" : r.At + " " + r.Do) + ": ";
                        if (r == null || !Kinds.Contains(r.Do ?? "")) return where + "do must be one of eat, drink, shop, laundry, read, work, stand, sit, bus, round, stroll";
                        if (Fillers.DayMinute(r.At) < 0) return where + "at is not a time";
                        if (r.Where == null || r.Where.Count == 0) return where + "needs a where";
                        if (VenueKinds.Contains(r.Do)) foreach (var v in r.Where) if (!Venues.ContainsKey(v)) return where + "'" + v + "' is not a venue";
                        if ((r.Do == "work" || r.Do == "bus") && Fillers.DayMinute(r.Until) < 0) return where + "needs an until";
                        if (r.Do == "eat" || r.Do == "drink") foreach (var v in r.Where) if (Venues[v].Menu.Count == 0) return where + "'" + v + "' has no menu";
                    }
                }
            }
            var ids = new HashSet<string>();
            foreach (var p in People)
            {
                if (p == null || string.IsNullOrEmpty(p.Id) || string.IsNullOrEmpty(p.Name)) return "every person needs an id and a name";
                if (!ids.Add(p.Id)) return "two people share the id '" + p.Id + "'";
                if (string.IsNullOrEmpty(p.Role) || !Roles.ContainsKey(p.Role)) return p.Id + ": no role called '" + p.Role + "'";
                if (string.IsNullOrEmpty(p.Home)) return p.Id + ": needs a home";
                if (FillerHomes.IsLot(p.Home) && Homes.Find(p.Home) == null) return p.Id + ": '" + p.Home + "' is not a lived-in house in " + LotsFile;
                if (p.Look == null || string.IsNullOrEmpty(p.Look.Base)) return p.Id + ": needs a look with a base";
                if (!string.IsNullOrEmpty(p.Manner) && (Lines.Manners == null || !Lines.Manners.ContainsKey(p.Manner))) return p.Id + ": no manner called '" + p.Manner + "'";
            }
            return null;
        }
    }

    /// <summary>One stretch of a filler's day: where they are, what they are doing, from when to when.</summary>
    public class FillerStep
    {
        /// <summary>In game minutes since the start of day 1, as the clock's AbsMinute.</summary>
        public double From, To;
        /// <summary>home, walk, order, wait, eat, pay, drink, smoke, browse, load, fold, read, work, stand, sit, gone.</summary>
        public string Kind;
        /// <summary>The venue, or the anchor for things out of doors.</summary>
        public string Place;
        /// <summary>The anchor they are at, or for a walk, the one they are heading to.</summary>
        public string Spot;
        /// <summary>For a walk: the anchor they set off from.</summary>
        public string FromSpot;
        /// <summary>Which of the people in the room they are.</summary>
        public int Slot;
        /// <summary>Which of the people sharing this one spot they are, so the game can stand them apart: 0 is on the spot itself.</summary>
        public int Rank;
        public string Item = "";
        /// <summary>In the world to be seen. False at home, through the yard gate, away on the bus.</summary>
        public bool Visible = true;
        public bool Sit;
        /// <summary>Carrying what they bought.</summary>
        public bool Carry;
        /// <summary>Indoors at a venue, so its opening hours and its room apply.</summary>
        public bool Inside;
        /// <summary>At home, or on the way there.</summary>
        public bool Home;
    }

    /// <summary>
    /// The rest of the population: the yard men, the freight shifts, the people in the diner who are
    /// not anybody in particular. Each has a name and a routine and nothing else. Where every one of
    /// them is at any minute is worked out from the seed, the day and their routine, so the same day
    /// always goes the same way, nothing needs saving, and a sleep or a long wait costs nothing.
    /// They never call the model. Runs without graphics, like the rest of the simulation.
    /// </summary>
    public sealed class Fillers
    {
        /// <summary>The filler's day starts at 04:00, when nearly everyone is home or mid-shift, so a night out or a night shift is one piece.</summary>
        public const int DayStartsAt = 4 * 60;
        const int KeptDays = 3;

        readonly GameSession g;
        public readonly FillerSettings Settings;
        /// <summary>
        /// Metres between two anchors, or a negative number when it is not known. The game sets this from
        /// the town; without it every walk takes Settings.WalkMinutes. Call Forget after setting it.
        /// </summary>
        public Func<string, string, double> Distance;
        /// <summary>Why the fillers are switched off, when the file was wrong. Null otherwise.</summary>
        public string Problem;

        readonly Dictionary<int, List<FillerStep>[]> days = new Dictionary<int, List<FillerStep>[]>();
        readonly Dictionary<string, int> index = new Dictionary<string, int>();

        public Fillers(GameSession session, FillerSettings settings, string problem = null)
        {
            g = session;
            Settings = settings ?? new FillerSettings { Enabled = false };
            Problem = problem;
            if (Problem == null && Settings.Enabled) Problem = Clash();
            if (Problem != null) Settings.Enabled = false;
            for (int i = 0; i < Settings.People.Count; i++) index[Settings.People[i].Id] = i;
        }

        /// <summary>A filler may not share an id or a first name with a local: the player must never wonder which Marcus.</summary>
        string Clash()
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var ids = new HashSet<string>();
            foreach (var kv in g.Residents.Defs) { ids.Add(kv.Key); names.Add(FirstName(kv.Value.Name)); }
            if (g.Self != null) { ids.Add(g.Self.Id); names.Add(FirstName(g.Self.Name)); }
            if (g.Player != null && !string.IsNullOrEmpty(g.Player.Name)) names.Add(FirstName(g.Player.Name));
            var mine = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in Settings.People)
            {
                if (ids.Contains(p.Id)) return FillerSettings.FileName + ": '" + p.Id + "' is already a local's id";
                if (names.Contains(FirstName(p.Name))) return FillerSettings.FileName + ": " + p.Name + " (" + p.Id + ") shares a first name with a local";
                if (!mine.Add(p.Name)) return FillerSettings.FileName + ": two people are called " + p.Name;
            }
            return null;
        }

        static string FirstName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            var parts = name.Trim().Split(' ');
            return parts[parts.Length > 1 && (parts[0] == "Father" || parts[0] == "Mr." || parts[0] == "Mrs.") ? 1 : 0];
        }

        public int Count { get { return Settings.Enabled ? Settings.People.Count : 0; } }
        public FillerDef Def(int i) { return Settings.People[i]; }
        public int IndexOf(string id) { int i; return id != null && index.TryGetValue(id, out i) ? i : -1; }
        /// <summary>The house they live in, or null for someone whose home is a named anchor: a flat, or a road out of town.</summary>
        public FillerHome HomeOf(int i) { return Settings.Homes.Find(Def(i).Home); }
        /// <summary>A front door somebody lives behind, by the id a step carries as its spot.</summary>
        public FillerHome House(string spot) { return FillerHomes.IsLot(spot) ? Settings.Homes.Find(spot) : null; }
        public string JobOf(int i) { FillerRoleDef role; return Settings.Roles.TryGetValue(Def(i).Role, out role) ? role.Job : ""; }

        /// <summary>Throw away the days worked out so far. For after Distance is set.</summary>
        public void Forget() { days.Clear(); }

        // ---- Time ----

        /// <summary>"HH:MM" as minutes into the filler's day, which starts at 04:00: "05:10" is 70, "01:30" is 1290. -1 when it is not a time.</summary>
        public static int DayMinute(string hm)
        {
            int m = TimeUtil.ParseHm(hm);
            if (m < 0 || m >= GameClock.MinutesPerDay) return -1;
            return m >= DayStartsAt ? m - DayStartsAt : m + GameClock.MinutesPerDay - DayStartsAt;
        }

        /// <summary>The filler day a moment belongs to: the calendar day whose 04:00 it follows.</summary>
        public static int DayOf(double abs) { return (int)Math.Floor((abs - DayStartsAt) / GameClock.MinutesPerDay) + 1; }
        static double DayStart(int day) { return GameClock.Abs(day, DayStartsAt); }

        string Weekday(int day)
        {
            var names = g.Clock.Weekdays;
            int n = names.Length;
            return names[(((day - 1) % n) + n) % n];
        }

        // ---- Chance: our own, so the game and the command line agree whatever runtime they are on. ----

        struct Rng
        {
            uint s;
            public Rng(int a, int b, int c)
            {
                unchecked
                {
                    s = (uint)a * 2654435761u ^ (uint)b * 2246822519u ^ (uint)c * 3266489917u;
                    if (s == 0) s = 0x9E3779B9u;
                    Next(); Next(); Next();
                }
            }
            public uint Next() { unchecked { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; } }
            /// <summary>0 up to but not including n.</summary>
            public int Below(int n) { return n <= 1 ? 0 : (int)(Next() % (uint)n); }
            public int Between(int[] range, int least, int most)
            {
                int a = range != null && range.Length > 0 ? range[0] : least, b = range != null && range.Length > 1 ? range[1] : (range != null && range.Length == 1 ? range[0] : most);
                if (b < a) b = a;
                return a + Below(b - a + 1);
            }
            public bool Chance(int percent) { return Below(100) < percent; }
        }

        static int Hash(string text)
        {
            unchecked
            {
                uint h = 2166136261u;
                if (text != null) foreach (char c in text) { h ^= c; h *= 16777619u; }
                return (int)h;
            }
        }

        // ---- Where everyone is ----

        /// <summary>What this filler is doing at this moment. Never null while fillers are on.</summary>
        public FillerStep At(int i, double abs)
        {
            if (i < 0 || i >= Count) return null;
            var steps = Day(i, DayOf(abs));
            // Few steps a day; the last one runs to the end of the day.
            for (int k = steps.Count - 1; k >= 0; k--) if (abs >= steps[k].From) return steps[k];
            return steps[0];
        }

        /// <summary>The whole of one filler's day, in order, with no gaps: 04:00 to 04:00.</summary>
        public List<FillerStep> Day(int i, int day)
        {
            List<FillerStep>[] all;
            if (!days.TryGetValue(day, out all))
            {
                if (days.Count >= KeptDays)
                {
                    int oldest = int.MaxValue;
                    foreach (var k in days.Keys) if (k < oldest) oldest = k;
                    days.Remove(oldest);
                }
                all = days[day] = Build(day);
            }
            return all[i];
        }

        /// <summary>How many fillers are indoors at a venue at this moment.</summary>
        public int Inside(string venue, double abs)
        {
            int n = 0;
            for (int i = 0; i < Count; i++) { var s = At(i, abs); if (s.Inside && s.Place == venue) n++; }
            return n;
        }

        /// <summary>How many fillers are out where they can be seen at this moment.</summary>
        public int Out(double abs)
        {
            int n = 0;
            for (int i = 0; i < Count; i++) if (At(i, abs).Visible) n++;
            return n;
        }

        int LocalsAt(string place, double abs)
        {
            int n = 0;
            foreach (var id in g.Residents.Defs.Keys) if (g.Residents.WhereIs(id, abs).Place == place) n++;
            return n;
        }

        bool Open(string venue, double from, double to)
        {
            if (g.Daylight == null) return true;
            // Checked at both ends and through the middle: hours can wrap past midnight.
            for (double t = from; t < to; t += 15) if (!g.Daylight.RoomOpen(venue, GameClock.MinuteOf(t))) return false;
            return g.Daylight.RoomOpen(venue, GameClock.MinuteOf(to));
        }

        /// <summary>Game minutes to walk from one anchor to another.</summary>
        public int WalkMinutes(string from, string to)
        {
            if (from == to) return 0;
            double metres = Distance != null ? Distance(from, to) : -1;
            if (metres < 0) return Settings.WalkMinutes;
            double realSeconds = metres * 1.3 / Settings.Pace;    // streets are not straight lines
            return Math.Max(1, (int)Math.Ceiling(realSeconds * GameClock.MinutesPerDay / g.Clock.RealSecondsPerDay) + 1);
        }

        // ---- Working out a day ----

        class Stay { public double From, To; public int Slot; }

        class Builder
        {
            public List<FillerStep> Steps = new List<FillerStep>();
            public double Cursor;
            public string Here;
            public bool AtHome = true, Carry;
            public string HomeSpot;
        }

        List<FillerStep>[] Build(int day)
        {
            var all = new List<FillerStep>[Settings.People.Count];
            var stays = new Dictionary<string, List<Stay>>();
            double start = DayStart(day), end = start + GameClock.MinutesPerDay;
            string weekday = Weekday(day);

            for (int i = 0; i < all.Length; i++)
            {
                var def = Settings.People[i];
                var role = Settings.Roles[def.Role];
                var rng = new Rng(Settings.Seed, Hash(def.Id), day);
                bool working = role.Days == null || role.Days.Count == 0 || role.Days.Contains(weekday);
                var routine = working ? role.Routine : role.DayOff;
                var b = new Builder { Cursor = start, Here = def.Home, HomeSpot = def.Home };

                if (routine != null)
                    foreach (var r in routine)
                    {
                        // The dice are thrown the same way whether or not the thing happens, so one person's day does not reshuffle another part of it.
                        bool wants = rng.Chance(r.Chance);
                        double leave = start + DayMinute(r.At) + rng.Below(Math.Max(0, r.Spread) + 1);
                        var sub = new Rng(Settings.Seed ^ Hash(r.At + r.Do), Hash(def.Id), day);
                        if (!wants) continue;
                        if (leave < b.Cursor)
                        {
                            if (b.Cursor - leave > Settings.TooLate && r.Do != "work") continue;
                            leave = b.Cursor;
                        }
                        if (leave >= end - 10) continue;
                        Do(b, def, r, leave, end, stays, ref sub);
                    }

                GoHome(b, def, end);
                all[i] = b.Steps;
            }
            return all;
        }

        /// <summary>Fill the time up to when they next set off: at home if they are home or have long enough to go there, otherwise hanging about where they are.</summary>
        void WaitUntil(Builder b, FillerDef def, double leave, string next)
        {
            if (leave <= b.Cursor) return;
            if (b.AtHome) { Add(b, "home", def.Home, def.Home, b.Cursor, leave, false); return; }
            int home = WalkMinutes(b.Here, def.Home), back = WalkMinutes(def.Home, next);
            if (leave - b.Cursor >= home + back + 30)
            {
                Walk(b, def.Home, def.Home, 0, b.Cursor + home);
                b.AtHome = true; b.Carry = false;
                Add(b, "home", def.Home, def.Home, b.Cursor, leave, false);
            }
            else
            {
                // Not worth going home for. They stay where they last were, outside it.
                var last = b.Steps.Count > 0 ? b.Steps[b.Steps.Count - 1] : null;
                if (last != null && !last.Inside && last.Visible && last.Kind != "walk") last.To = b.Cursor = leave;
                else Add(b, "stand", b.Here, b.Here, b.Cursor, leave, true);
            }
        }

        FillerStep Add(Builder b, string kind, string place, string spot, double from, double to, bool visible, int slot = 0)
        {
            if (to <= from) return null;
            var s = new FillerStep { From = from, To = to, Kind = kind, Place = place, Spot = spot, Visible = visible, Slot = slot, Rank = slot, Carry = b.Carry };
            b.Steps.Add(s);
            b.Cursor = to;
            if (kind != "walk") b.Here = spot;
            s.Home = kind == "home";
            return s;
        }

        void Walk(Builder b, string place, string spot, int slot, double arrive)
        {
            if (arrive <= b.Cursor) { b.Here = spot; return; }
            var s = Add(b, "walk", place, spot, b.Cursor, arrive, true, slot);
            s.FromSpot = b.Here;
            s.Home = s.Rank == 0 && b.HomeSpot == spot;
            b.Here = spot;
            b.AtHome = false;
        }

        void GoHome(Builder b, FillerDef def, double end)
        {
            if (!b.AtHome && b.Cursor < end)
            {
                // Out of the gate or off the bus with nothing else on: home. (A shift that runs past the end of the day never gets here.)
                double arrive = Math.Min(end, b.Cursor + WalkMinutes(b.Here, def.Home));
                Walk(b, def.Home, def.Home, 0, arrive);
                b.AtHome = true; b.Carry = false;
            }
            if (b.Cursor < end)
            {
                var last = b.Steps.Count > 0 ? b.Steps[b.Steps.Count - 1] : null;
                if (!b.AtHome && last != null) last.To = b.Cursor = end;
                else Add(b, "home", def.Home, def.Home, b.Cursor, end, false);
            }
            if (b.Steps.Count == 0) Add(b, "home", def.Home, def.Home, end - GameClock.MinutesPerDay, end, false);
        }

        /// <summary>The first free place in the room for the whole stay, or -1 when it is full once the locals due there are counted.</summary>
        int Claim(Dictionary<string, List<Stay>> stays, string venue, double from, double to)
        {
            var def = Settings.Venues[venue];
            string place = string.IsNullOrEmpty(def.Place) ? venue : def.Place;
            int locals = Math.Max(LocalsAt(place, from), LocalsAt(place, (from + to) * 0.5));
            int allowed = def.Room - locals;
            if (allowed <= 0) return -1;
            List<Stay> list;
            if (!stays.TryGetValue(venue, out list)) stays[venue] = list = new List<Stay>();
            for (int slot = 0; slot < allowed; slot++)
            {
                bool taken = false;
                foreach (var s in list) if (s.Slot == slot && s.From < to && from < s.To) { taken = true; break; }
                if (taken) continue;
                list.Add(new Stay { From = from, To = to, Slot = slot });
                return slot;
            }
            return -1;
        }

        string Pick(FillerVenueDef venue, double at, ref Rng rng)
        {
            var fits = new List<string>();
            int minute = GameClock.MinuteOf(at);
            foreach (var m in venue.Menu)
            {
                int from = TimeUtil.ParseHm(m.From), to = TimeUtil.ParseHm(m.To);
                bool on = from < 0 || to < 0 || (from <= to ? minute >= from && minute < to : minute >= from || minute < to);
                if (on) fits.Add(m.Item);
            }
            if (fits.Count == 0) foreach (var m in venue.Menu) fits.Add(m.Item);
            return fits.Count == 0 ? "" : fits[rng.Below(fits.Count)];
        }

        void Do(Builder b, FillerDef def, FillerRoutineDef r, double leave, double end, Dictionary<string, List<Stay>> stays, ref Rng rng)
        {
            int first = rng.Below(r.Where.Count);
            switch (r.Do)
            {
                case "work":
                case "bus":
                {
                    string spot = r.Where[first];
                    int untilMinute = DayMinute(r.Until);
                    if (untilMinute == 0) untilMinute = GameClock.MinutesPerDay;      // "04:00" as an end is the end of the day
                    double until = DayStart(DayOf(leave)) + untilMinute;
                    if (until <= leave) return;
                    // Already there at the start of the day (a night shift): no walk in.
                    bool already = b.Steps.Count == 0 && DayMinute(r.At) == 0 && r.OutOfSight;
                    WaitUntil(b, def, leave, spot);
                    if (already) { b.AtHome = false; b.Here = spot; }
                    else Walk(b, spot, spot, 0, b.Cursor + WalkMinutes(b.Here, spot));
                    if (b.Cursor >= until) return;
                    if (r.Do == "bus")
                    {
                        // A few minutes in the shelter, then away for the day.
                        double waits = Math.Min(until - 1, b.Cursor + rng.Between(r.For, 4, 10));
                        Add(b, "stand", spot, spot, b.Cursor, waits, true, rng.Below(4));
                        Add(b, "gone", spot, spot, b.Cursor, until, false);
                    }
                    else Add(b, "work", spot, spot, b.Cursor, until, !r.OutOfSight, r.OutOfSight ? 0 : rng.Below(3));
                    return;
                }
                case "stand":
                case "sit":
                {
                    string spot = r.Where[first];
                    WaitUntil(b, def, leave, spot);
                    Walk(b, spot, spot, 0, b.Cursor + WalkMinutes(b.Here, spot));
                    var s = Add(b, r.Do, spot, spot, b.Cursor, Math.Min(end, b.Cursor + rng.Between(r.For, 10, 25)), true, rng.Below(4));
                    // One person to a bench: whoever else is there stands by it.
                    if (s != null) s.Sit = r.Do == "sit" && s.Rank == 0;
                    return;
                }
                case "stroll":
                {
                    // Up the street and back: past a few of the places named, in the order they are written, a pause at some.
                    int count = Math.Min(r.Where.Count, rng.Between(r.Rounds, 3, 5));
                    bool back = rng.Chance(50);
                    WaitUntil(b, def, leave, r.Where[first]);
                    for (int k = 0; k < count; k++)
                    {
                        int n = r.Where.Count, at = back ? first - k : first + k;
                        string spot = r.Where[((at % n) + n) % n];
                        double arrive = b.Cursor + WalkMinutes(b.Here, spot);
                        if (arrive >= end - 5) break;
                        Walk(b, spot, spot, 0, arrive);
                        int pause = rng.Between(r.For, 0, 2);
                        if (pause > 0) Add(b, "stand", spot, spot, b.Cursor, Math.Min(end, b.Cursor + pause), true, 1 + rng.Below(4));
                    }
                    return;
                }
                case "round":
                {
                    WaitUntil(b, def, leave, r.Where[0]);
                    foreach (var spot in r.Where)
                    {
                        double arrive = b.Cursor + WalkMinutes(b.Here, spot);
                        if (arrive >= end - 5) break;
                        Walk(b, spot, spot, 0, arrive);
                        Add(b, "work", spot, spot, b.Cursor, Math.Min(end, b.Cursor + rng.Between(r.For, 2, 4)), true);
                    }
                    return;
                }
            }

            // Somewhere indoors. Try each place named, starting from today's pick, until one is open and has room.
            for (int n = 0; n < r.Where.Count; n++)
            {
                string id = r.Where[(first + n) % r.Where.Count];
                var venue = Settings.Venues[id];
                string door = string.IsNullOrEmpty(venue.OrderAt) ? venue.Spots[0] : venue.OrderAt;
                double arrive = Math.Max(b.Cursor, leave) + WalkMinutes(b.Here, door);

                int order = rng.Between(null, 2, 3), wait = rng.Between(null, 3, 6), pay = rng.Between(null, 1, 2);
                int rounds = r.Do == "drink" ? rng.Between(r.Rounds, 1, 2) : 1;
                var each = new List<int>();
                bool smokes = r.Do == "drink" && !string.IsNullOrEmpty(venue.SmokeAt) && rng.Chance(40);
                double length;
                if (r.Do == "eat") { each.Add(rng.Between(r.For, 14, 24)); length = order + wait + each[0] + pay; }
                else if (r.Do == "drink")
                {
                    length = 0;
                    for (int k = 0; k < rounds; k++) { each.Add(rng.Between(r.For, 20, 35)); length += order + each[k]; }
                    if (smokes && rounds > 1) length += 5;
                }
                else if (r.Do == "shop") { each.Add(rng.Between(r.For, 4, 10)); length = each[0] + pay; }
                else if (r.Do == "laundry") { each.Add(rng.Between(r.For, 30, 40)); length = 4 + each[0] + 6; }
                else { each.Add(rng.Between(r.For, 30, 60)); length = each[0]; }

                if (arrive + length > end) continue;
                if (!Open(id, arrive, arrive + length)) continue;
                int slot = Claim(stays, id, arrive, arrive + length);
                if (slot < 0) continue;

                string spotAt = venue.Spots[slot % venue.Spots.Count];
                bool seat = venue.Seats.Contains(spotAt);
                string item = venue.Menu.Count > 0 ? Pick(venue, arrive, ref rng) : "";
                WaitUntil(b, def, leave, door);
                Walk(b, id, r.Do == "eat" || r.Do == "drink" ? door : spotAt, slot, arrive);
                int firstStep = b.Steps.Count - 1;
                double t = b.Cursor;
                if (r.Do == "eat")
                {
                    In(Add(b, "order", id, door, t, t += order, true, slot), item, false);
                    In(Add(b, "wait", id, spotAt, t, t += wait, true, slot), item, seat);
                    In(Add(b, "eat", id, spotAt, t, t += each[0], true, slot), item, seat);
                    In(Add(b, "pay", id, door, t, t += pay, true, slot), item, false);
                }
                else if (r.Do == "drink")
                {
                    for (int k = 0; k < rounds; k++)
                    {
                        In(Add(b, "order", id, door, t, t += order, true, slot), item, false);
                        In(Add(b, "drink", id, spotAt, t, t += each[k], true, slot), item, seat);
                        if (smokes && k == 0 && rounds > 1) Add(b, "smoke", venue.SmokeAt, venue.SmokeAt, t, t += 5, true, slot);
                    }
                }
                else if (r.Do == "shop")
                {
                    In(Add(b, "browse", id, spotAt, t, t += each[0], true, slot), "", false);
                    In(Add(b, "pay", id, door, t, t += pay, true, slot), "", false);
                    b.Carry = true;
                }
                else if (r.Do == "laundry")
                {
                    In(Add(b, "load", id, venue.Spots[0], t, t += 4, true, slot), "", false);
                    string waitAt = venue.Spots[venue.Spots.Count > 1 ? 1 : 0];
                    In(Add(b, "wait", id, waitAt, t, t += each[0], true, slot), "", venue.Seats.Contains(waitAt));
                    In(Add(b, "fold", id, venue.Spots[venue.Spots.Count - 1], t, t += 6, true, slot), "", false);
                    b.Carry = true;
                }
                else In(Add(b, "read", id, spotAt, t, t += each[0], true, slot), "", seat);
                Ranks(b.Steps, Math.Max(0, firstStep), venue, door, spotAt, slot);
                // The walk in ends where the first thing happens.
                if (firstStep >= 0 && firstStep + 1 < b.Steps.Count && b.Steps[firstStep].Kind == "walk") b.Steps[firstStep].Rank = b.Steps[firstStep + 1].Rank;
                // Done: they are out on the sidewalk, not standing in the room after their time.
                b.Here = string.IsNullOrEmpty(venue.Door) ? id + "_door" : venue.Door;
                return;
            }
        }

        static void In(FillerStep s, string item, bool sit)
        {
            if (s == null) return;
            s.Inside = true; s.Item = item ?? ""; s.Sit = sit;   // Ranks stands up anyone who is not first at their spot
        }

        /// <summary>
        /// Where along a spot each person in the room stands. Spots are dealt out in turn, so the people sharing one
        /// are a spot-count apart in slot. At the counter they keep the place they will eat or drink at when that is
        /// the counter too; otherwise the counter has a short queue.
        /// </summary>
        static void Ranks(List<FillerStep> steps, int from, FillerVenueDef venue, string door, string spotAt, int slot)
        {
            int spots = Math.Max(1, venue.Spots.Count), rank = slot / spots;
            for (int k = from; k < steps.Count; k++)
            {
                var s = steps[k];
                if (!s.Inside) { s.Rank = 1 + slot % 4; continue; }          // out for a smoke, beside the door
                s.Rank = s.Spot == door && door != spotAt ? slot % 3 : (s.Spot == spotAt ? rank : slot % 3);
                if (s.Rank != 0) s.Sit = false;
            }
        }

        // ---- What they say. Fixed lines only: the same person at the same moment always says the same thing. ----

        static string PartOfDay(double abs)
        {
            int m = GameClock.MinuteOf(abs);
            return m < 5 * 60 ? "night" : m < 12 * 60 ? "morning" : m < 17 * 60 ? "afternoon" : m < 22 * 60 ? "evening" : "night";
        }

        string One(List<string> lines, int i, double abs, int salt)
        {
            if (lines == null || lines.Count == 0) return null;
            var rng = new Rng(Settings.Seed ^ salt, Hash(Def(i).Id), (int)Math.Floor(abs / 30));
            return lines[rng.Below(lines.Count)];
        }

        /// <summary>The lines for how this person talks, or null when they talk like anyone.</summary>
        FillerLines Manner(int i)
        {
            FillerLines m;
            string key = Def(i).Manner;
            return !string.IsNullOrEmpty(key) && Settings.Lines.Manners != null && Settings.Lines.Manners.TryGetValue(key, out m) ? m : null;
        }

        static List<string> Has(List<string> lines) { return lines != null && lines.Count > 0 ? lines : null; }
        static List<string> Has(Dictionary<string, List<string>> by, string key)
        {
            List<string> lines;
            return by != null && by.TryGetValue(key, out lines) ? Has(lines) : null;
        }

        /// <summary>
        /// A hello to someone they are passing, or null when they keep walking. other is a local's id, a
        /// filler's id or "player"; otherName is what to call them. Someone they know gets their name.
        /// </summary>
        public string Hello(int i, string other, string otherName, double abs)
        {
            if (i < 0 || i >= Count) return null;
            var def = Def(i);
            var roll = new Rng(Settings.Seed ^ Hash(other), Hash(def.Id), (int)Math.Floor(abs / 60));
            bool knows = def.Knows != null && def.Knows.Contains(other);
            if (!roll.Chance(knows ? Math.Min(100, Settings.HelloChance + 25) : Settings.HelloChance)) return null;
            var manner = Manner(i);
            string when = PartOfDay(abs);
            string hello = One((manner != null ? Has(manner.Hello, when) : null) ?? Has(Settings.Lines.Hello, when), i, abs, Hash(other));
            if (hello == null) return null;
            var byName = (manner != null ? Has(manner.HelloByName) : null) ?? Has(Settings.Lines.HelloByName);
            if (!knows || string.IsNullOrEmpty(otherName) || byName == null) return hello;
            string plain = hello.TrimEnd('.', '!');
            return One(byName, i, abs, 7).Replace("{hello}", plain).Replace("{name}", otherName);
        }

        /// <summary>They and the played character know each other ("player" in their knows list), so their name is shown over them.</summary>
        public bool KnowsPlayer(int i)
        {
            if (i < 0 || i >= Count) return false;
            var knows = Def(i).Knows;
            return knows != null && knows.Contains("player");
        }

        /// <summary>What they say when the player tries to talk to them. There is always one.</summary>
        public string BrushOff(int i, double abs)
        {
            if (i < 0 || i >= Count) return "Not now.";
            var manner = Manner(i);
            return One(Has(Def(i).Own) ?? (manner != null ? Has(manner.BrushOff) : null) ?? Has(Settings.Lines.BrushOff), i, abs, 11) ?? "Not now.";
        }

        /// <summary>What they say as a step starts (ordering, paying, lighting up), or null for nothing.</summary>
        public string Says(int i, FillerStep step)
        {
            if (step == null || i < 0 || i >= Count) return null;
            var manner = Manner(i);
            string placed = step.Kind + "_" + step.Place;      // "order_bar" before plain "order"
            var lines = (manner != null ? Has(manner.Doing, placed) ?? Has(manner.Doing, step.Kind) : null) ?? Has(Settings.Lines.Doing, placed) ?? Has(Settings.Lines.Doing, step.Kind);
            if (lines == null) return null;
            var roll = new Rng(Settings.Seed ^ 31, Hash(Def(i).Id), (int)step.From);
            if (!roll.Chance(Settings.SayChance)) return null;
            string line = One(lines, i, step.From, 13);
            if (line == null) return null;
            line = line.Replace("{item}", string.IsNullOrEmpty(step.Item) ? "the usual" : step.Item);
            return char.ToUpperInvariant(line[0]) + line.Substring(1);
        }

        /// <summary>Something said to nobody in particular while standing or sitting about, or null. Changes every RemarkMinutes.</summary>
        public string Remark(int i, double abs)
        {
            if (i < 0 || i >= Count) return null;
            var manner = Manner(i);
            var remarks = (manner != null ? Has(manner.Remarks) : null) ?? Has(Settings.Lines.Remarks);
            if (remarks == null) return null;
            int every = Math.Max(5, Settings.RemarkMinutes);
            var rng = new Rng(Settings.Seed ^ 17, Hash(Def(i).Id), (int)Math.Floor(abs / every));
            if (!rng.Chance(35)) return null;
            return remarks[rng.Below(remarks.Count)];
        }

        /// <summary>What a filler is doing, in words, for the debug view and the command line.</summary>
        public string Describe(FillerStep s)
        {
            if (s == null) return "";
            string text;
            if (s.Kind == "walk" && s.Home) return "walking home";
            if (!Settings.Wording.TryGetValue(s.Kind, out text) || string.IsNullOrEmpty(text)) text = s.Kind + " at {place}";
            var place = g.World.Place(s.Place);
            return text.Replace("{item}", string.IsNullOrEmpty(s.Item) ? "something" : s.Item)
                       .Replace("{place}", place != null && !string.IsNullOrEmpty(place.Name) ? place.Name : "the " + (s.Place ?? "").Replace("_door", "").Replace('_', ' '));
        }
    }
}
