using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace NovemberForever.Sim
{
    // ---- Definitions: Data/stark.json. Every kind of stark event, who it can hit, and what follows, is written there. ----

    /// <summary>Who a kind of event can happen to. Every part that is given has to hold.</summary>
    public class StarkWho
    {
        /// <summary>Only these locals. Empty for anyone the rest allows.</summary>
        public List<string> Ids = new List<string>();
        public List<string> Not = new List<string>();
        /// <summary>Their job line has one of these in it.</summary>
        public List<string> JobHas = new List<string>();
        public int MinAge, MaxAge;
        /// <summary>They are at one of these places when it happens.</summary>
        public List<string> AtPlaces = new List<string>();
        /// <summary>They are not on a shift or other fixed obligation when it happens.</summary>
        public bool Free;
        /// <summary>They are at work when it happens: on a fixed block somewhere other than home.</summary>
        public bool OnShift;
        /// <summary>They live behind a door of their own in town: not a care home, not over a bar, not the player's flat.</summary>
        public bool OwnDoor;
    }

    /// <summary>One thing that follows an event, some days later. Kind is "bring", "blame" or "gather".</summary>
    public class StarkBeatDef
    {
        public string Kind;
        public int AfterDays = 1;
        public string Time = "17:30";

        // bring: people who are close do something for someone. To is "kin" (whoever was closest to
        // the one it happened to), "subject", or "old" (the oldest people in town, for a storm).
        public string To = "kin";
        public int Max = 3;
        public int FromAbove = 60;
        /// <summary>How far the one it was done for warms to the one who did it, and the other way.</summary>
        public int Warms = 5, WarmsBack = 2;
        public string Did, Got;

        // blame: the people nearest hold someone responsible. Ids are tried in order; Else is
        // "coworker" (someone on shift at the same place) or "closest" (whoever was nearest of all).
        public int Chance = 60;
        public List<string> Ids = new List<string>();
        public string Else = "";
        public int Cools = 12, CoolsBack = 4;
        public string Blames, Blamed;

        // gather: a funeral. Everyone close enough really goes there.
        public string Place, From, Until, Title = "";
        public int ComeAbove = 50;
        public List<string> Always = new List<string>();
        public string Going, Came, StayedAway, Missed, Told, PlayerCame, PlayerMissed;

        /// <summary>How the observer's feed puts it.</summary>
        public string Watch;
    }

    /// <summary>
    /// Something a town-wide event asks of the player, with a clock on it: someone old and alone
    /// who needs looking in on. Met by going to them. Missed, it costs them, and it is remembered.
    /// </summary>
    public class StarkGoalDef
    {
        /// <summary>"check_on" is the only kind an outcome can carry. Funerals and unexplained deaths make their own.</summary>
        public string Kind = "check_on";
        public int MinAge = 60;
        /// <summary>Only someone who thinks at least this well of the player.</summary>
        public int WarmthAbove = 50;
        /// <summary>The time, the morning after, by which it has to be done.</summary>
        public string By = "07:00";
        public string Title, Open, Met, Failed, MetFact, FailedFact;
        /// <summary>What happens to them if nobody comes: a kind and an outcome from this file.</summary>
        public string FailKind, FailOutcome;
    }

    /// <summary>
    /// An unexplained death. The seed decides who was responsible, who saw a piece of it, and who
    /// the town settles on instead. The deputy charges someone when the days run out: the right
    /// one only if the player has brought her enough of what the witnesses saw.
    /// </summary>
    public class StarkMysteryDef
    {
        public int Days = 7;
        public string Deputy = "alicia";
        /// <summary>How many witnesses' pieces the deputy has to be told.</summary>
        public int Need = 2;
        public StarkWho Culprit = new StarkWho();
        /// <summary>Who the town is readiest to blame, most likely first. Whoever is left when these do not fit is the one fewest people know.</summary>
        public List<string> Scapegoats = new List<string>();
        /// <summary>The trust each witness needs in the player before saying what they saw, first witness first.</summary>
        public int[] WitnessTrust = { 45, 58 };
        /// <summary>What each witness saw, first witness first. {culprit} is filled in.</summary>
        public List<string> Pieces = new List<string>();
        public int AwayDays = 400;
        public string AwayPlace = "county_lockup";
        public string AwayActivity = "";

        // In a local's prompt.
        public string CulpritLine, CulpritWrong, ScapegoatLine, DeputyLine, DeputyHas, Talk, Leads, ClueGuarded, ClueOpen, ClueGiven, RightLine, WrongLine;
        // Told to the player.
        public string Title, Open, ClueTold, ClueKept, ToldDeputy, Right, Wrong, WrongHeld;
        // The question left open with the deputy.
        public string ChoiceAbout, ChoiceTold, ChoiceNothing;
        // What people remember about the player afterwards.
        public string RightFact, RightGrudge, WrongFact, CulpritKnows;
        public string WatchRight, WatchWrong;
    }

    /// <summary>One way a kind of event can turn out.</summary>
    /// <summary>
    /// Something left behind where it happened, for a while: boards on a burned door, flowers on a step,
    /// tape on the ramp. The simulation says what is where and until when. The 3D town draws it.
    /// </summary>
    public class StarkMarkDef
    {
        public string Id;
        /// <summary>What the town draws, from StarkProps: flowers, wreath, boarded_door, tape, glass, red_tag, power_out.</summary>
        public string Prop;
        /// <summary>"home" (their door), "place" (where it happened), "gather" (where the funeral is) or "town" (everywhere).</summary>
        public string At = "place";
        /// <summary>Days after the event before it appears.</summary>
        public int AfterDays;
        /// <summary>How many days it stays. Not used when "until" is set.</summary>
        public int Days = 3;
        /// <summary>"back" (until they are home, back at work or moved back in), "flags" (until the power is back) or "gather" (from when the funeral is called until the end of its day).</summary>
        public string Until = "";
        /// <summary>What the player is told the first time they stand there while it lasts.</summary>
        public string Seen = "";
    }

    /// <summary>One thing left in the town right now.</summary>
    public class StarkMark
    {
        public int Event;
        public string Mark, Prop;
        /// <summary>The place it is at. Empty for the whole town.</summary>
        public string Place = "";
        public double Until;
        public string Seen = "";
        /// <summary>Stays the same for as long as the mark does: for whatever is drawing it.</summary>
        public string Key { get { return Event + "." + Mark + "." + Place; } }
    }

    public static class StarkProps
    {
        public static readonly string[] All = { "flowers", "wreath", "boarded_door", "tape", "glass", "red_tag", "power_out" };
    }

    public class StarkOutcomeDef
    {
        public string Id;
        public int Weight = 1;
        /// <summary>What is left to see afterwards.</summary>
        public List<StarkMarkDef> Marks = new List<StarkMarkDef>();
        /// <summary>The one it happens to dies. Never a child, whatever this file says.</summary>
        public bool Grave;
        /// <summary>The place they are kept at for a while (a hospital, the lockup), by id, and for how many days, least and most.</summary>
        public string Away;
        public string AwayActivity = "";
        public int[] AwayDays;
        public bool NoPhone;
        /// <summary>Out of work for this many days: wherever a shift would have put them, they are at home instead.</summary>
        public int[] IdleDays;
        public string IdleActivity = "";
        /// <summary>Their household loses its home for a while and stays with whoever is closest.</summary>
        public bool Displaced;
        /// <summary>It happens to the whole household: everyone living there remembers it as their own.</summary>
        public bool Shared;
        public int[] DisplacedDays;
        public string DisplacedWhy = "";
        /// <summary>For a town-wide event: story flags set while it lasts, what they go back to, and how many hours, least and most.</summary>
        public Dictionary<string, string> Flags;
        public Dictionary<string, string> FlagsAfter;
        public int[] FlagHours;
        /// <summary>How far people who like them warm to them on hearing, and how far people who do not cool.</summary>
        public int Sympathy, Talk;
        /// <summary>The mood it puts the people nearest in, and for how many mornings it comes back.</summary>
        public string Mood;
        public int MoodDays = 3;

        // Wording. {name}, {full}, {place}, {day}, {host_place}, {teller}, {back_day} are filled in.
        /// <summary>The observer's feed.</summary>
        public string Watch;
        /// <summary>In a local's prompt, by how close they are: the one it happened to, someone near, someone who knows them, anyone.</summary>
        public string Self, Near, Far, Town;
        /// <summary>Told to the player: when they are there, when someone tells them, when a text comes.</summary>
        public string Witness, Heard, Text;
        /// <summary>The feed, and the prompt, when they come back or it is over. Over is told to the player for a town-wide event.</summary>
        public string Back, BackLine, Over;
        public List<StarkBeatDef> After = new List<StarkBeatDef>();
        /// <summary>Something it asks of the player, with a deadline. Town-wide events only.</summary>
        public StarkGoalDef Goal;
        /// <summary>For a death nobody can explain.</summary>
        public StarkMysteryDef Mystery;

        /// <summary>Whether it takes them out of their usual places.</summary>
        public bool Moves { get { return Grave || !string.IsNullOrEmpty(Away) || IdleDays != null || Displaced; } }
    }

    public class StarkKindDef
    {
        public string Id;
        /// <summary>How likely against the other kinds. 0 for one that only ever happens because a story says so.</summary>
        public int Weight = 1;
        /// <summary>"person", or "town" for something that happens to everyone at once.</summary>
        public string Scope = "person";
        /// <summary>How people refer to it afterwards, as in "told her about the fire".</summary>
        public string What = "it";
        /// <summary>A place id; "home" for their own home; empty for wherever they are.</summary>
        public string Place = "";
        /// <summary>What the place is called in the wording, when the place's own name does not fit.</summary>
        public string PlaceName = "";
        public string From = "06:00", To = "22:00";
        /// <summary>How many days people go on talking about it.</summary>
        public int TalkDays = 10;
        /// <summary>Word of it only spreads from person to person. Nobody reads it in the paper.</summary>
        public bool Quiet;
        /// <summary>Chance in 100 that it is passed on when two people talk. Lower for things people keep to themselves.</summary>
        public int PassChance = 100;
        public StarkWho Who = new StarkWho();
        public List<StarkOutcomeDef> Outcomes = new List<StarkOutcomeDef>();

        public StarkOutcomeDef Outcome(string id)
        {
            foreach (var o in Outcomes) if (o.Id == id) return o;
            return null;
        }
    }

    /// <summary>A death that a local's own story calendar already holds. When that beat resolves, the town reacts as it would to any other.</summary>
    public class StarkWritten
    {
        public string Local, Beat, Kind, Outcome;
    }

    public class StarkDef
    {
        public bool Enabled = true;
        /// <summary>Nothing happens by chance before this day.</summary>
        public int FirstDay = 3;
        /// <summary>Chance in 100, each day, that something happens.</summary>
        public double DailyChance = 7;
        /// <summary>After anything happens, at least this many days pass before the next.</summary>
        public int QuietDays = 5;
        /// <summary>At least this many days between two deaths by chance.</summary>
        public int GraveQuietDays = 28;
        /// <summary>Until this day, anyone the played life's own file leans on stays where their story needs them.</summary>
        public int CastSafeUntilDay = 15;
        /// <summary>After this many days everyone has heard, whoever they talk to. 0 for never.</summary>
        public int AllKnowAfterDays = 3;
        /// <summary>How close someone has to be to count as near: their feeling, plus 30 for living together and 25 for family.</summary>
        public int NearAbove = 65;
        /// <summary>Never the one a stark event happens to. For people whose end is already written.</summary>
        public List<string> Never = new List<string>();
        /// <summary>Can be hurt, never killed.</summary>
        public List<string> Keep = new List<string>();
        public string DeadPlace = "churchyard";
        public string NewsHeading = "What has happened in town lately. It is on your mind:";
        public string WordLine = "{teller} told {listener} about {what}.";
        public List<StarkWritten> Written = new List<StarkWritten>();
        public List<StarkKindDef> Kinds = new List<StarkKindDef>();

        public const string FileName = "stark.json";

        public StarkKindDef Kind(string id)
        {
            foreach (var k in Kinds) if (k.Id == id) return k;
            return null;
        }

        /// <summary>Reads Data/stark.json. Null when the file is missing: then nothing stark ever happens.</summary>
        public static StarkDef Load(string dataDir)
        {
            if (string.IsNullOrEmpty(dataDir)) return null;
            string path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return null;
            StarkDef def;
            try { def = Json.Parse<StarkDef>(File.ReadAllText(path)); }
            catch (Exception e) { throw new InvalidDataException(FileName + ": " + e.Message); }
            if (def == null) return null;
            if (def.Never == null) def.Never = new List<string>();
            if (def.Keep == null) def.Keep = new List<string>();
            if (def.Written == null) def.Written = new List<StarkWritten>();
            if (def.Kinds == null) def.Kinds = new List<StarkKindDef>();
            foreach (var k in def.Kinds)
            {
                if (k.Who == null) k.Who = new StarkWho();
                if (k.Outcomes == null) k.Outcomes = new List<StarkOutcomeDef>();
                foreach (var o in k.Outcomes) if (o.After == null) o.After = new List<StarkBeatDef>();
                foreach (var o in k.Outcomes) if (o.Marks == null) o.Marks = new List<StarkMarkDef>();
            }
            return def;
        }

        /// <summary>What is wrong with the file against this world, or null. Checked by the offline tests.</summary>
        public string Problem(WorldDef world, ICollection<string> locals)
        {
            var ids = new HashSet<string>();
            if (world.Place(DeadPlace ?? "") == null) return "dead_place '" + DeadPlace + "' is not a place in world.json";
            foreach (var k in Kinds)
            {
                if (string.IsNullOrEmpty(k.Id) || !ids.Add(k.Id)) return "every kind needs its own id (" + k.Id + ")";
                string at = "kind '" + k.Id + "'";
                if (k.Scope != "person" && k.Scope != "town") return at + " has scope '" + k.Scope + "'; it is person or town";
                if (!string.IsNullOrEmpty(k.Place) && k.Place != "home" && world.Place(k.Place) == null) return at + " names place '" + k.Place + "', which is not in world.json";
                int from = TimeUtil.ParseHm(k.From), to = TimeUtil.ParseHm(k.To);
                if (from < 0 || to <= from) return at + " needs a time window like 06:00 to 22:00";
                if (k.Outcomes.Count == 0) return at + " has no outcomes";
                foreach (var id in k.Who.Ids) if (!locals.Contains(id)) return at + " names '" + id + "', who is not a local";
                foreach (var p in k.Who.AtPlaces) if (world.Place(p) == null) return at + " names place '" + p + "', which is not in world.json";
                var outs = new HashSet<string>();
                foreach (var o in k.Outcomes)
                {
                    if (string.IsNullOrEmpty(o.Id) || !outs.Add(o.Id)) return at + ": every outcome needs its own id";
                    string oat = at + " outcome '" + o.Id + "'";
                    if (string.IsNullOrWhiteSpace(o.Watch) || string.IsNullOrWhiteSpace(o.Town)) return oat + " needs watch and town wording";
                    if (k.Scope == "person" && (string.IsNullOrWhiteSpace(o.Near) || string.IsNullOrWhiteSpace(o.Far) || string.IsNullOrWhiteSpace(o.Heard))) return oat + " needs near, far and heard wording";
                    if (k.Scope == "person" && !o.Grave && string.IsNullOrWhiteSpace(o.Self)) return oat + " needs self wording: they live to remember it";
                    if (k.Scope == "town" && (o.Grave || o.Moves)) return oat + ": a town-wide event cannot move or kill one person";
                    if (!string.IsNullOrEmpty(o.Away) && world.Place(o.Away) == null) return oat + " keeps them at '" + o.Away + "', which is not in world.json";
                    if (!string.IsNullOrEmpty(o.Away) && !Range(o.AwayDays)) return oat + " needs away_days, least and most";
                    if (o.IdleDays != null && !Range(o.IdleDays)) return oat + " needs idle_days, least and most";
                    if (o.Displaced && !Range(o.DisplacedDays)) return oat + " needs displaced_days, least and most";
                    if (o.Flags != null && !Range(o.FlagHours)) return oat + " needs flag_hours, least and most";
                    if (!string.IsNullOrEmpty(o.Mood) && !Tags.Has(Tags.Moods, o.Mood)) return oat + " has mood '" + o.Mood + "', which is not a mood";
                    var markIds = new HashSet<string>();
                    foreach (var m in o.Marks)
                    {
                        if (string.IsNullOrEmpty(m.Id) || !markIds.Add(m.Id)) return oat + ": every mark needs its own id";
                        string mat = oat + " mark '" + m.Id + "'";
                        if (Array.IndexOf(StarkProps.All, m.Prop) < 0) return mat + " has prop '" + m.Prop + "'; it is one of " + string.Join(", ", StarkProps.All);
                        if (m.At != "home" && m.At != "place" && m.At != "gather" && m.At != "town") return mat + " is at '" + m.At + "'; it is home, place, gather or town";
                        if (m.Until != "" && m.Until != "back" && m.Until != "flags" && m.Until != "gather") return mat + " lasts until '" + m.Until + "'; it is back, flags, gather or nothing";
                        if (m.Until == "" && m.Days < 1) return mat + " needs days, or an until";
                        if (m.AfterDays < 0) return mat + " cannot appear before the event";
                        if (k.Scope == "town" && m.At != "town") return mat + ": a town-wide event leaves its mark on the town";
                        if (k.Scope == "person" && m.At == "town") return mat + ": only a town-wide event marks the whole town";
                        if (m.Until == "flags" && o.Flags == null) return mat + " lasts until flags end, and the outcome sets none";
                        if (m.Until == "back" && string.IsNullOrEmpty(o.Away) && o.IdleDays == null && !o.Displaced) return mat + " lasts until they are back, and nobody goes anywhere";
                        if ((m.Until == "gather" || m.At == "gather") && !o.After.Exists(b => b.Kind == "gather")) return mat + " needs a gathering, and the outcome has none";
                    }
                    if (o.Goal != null)
                    {
                        if (k.Scope != "town" || o.Goal.Kind != "check_on") return oat + ": only a town-wide event carries a goal, and its kind is check_on";
                        if (TimeUtil.ParseHm(o.Goal.By) < 0 || string.IsNullOrWhiteSpace(o.Goal.Title) || string.IsNullOrWhiteSpace(o.Goal.Open) || string.IsNullOrWhiteSpace(o.Goal.Met) || string.IsNullOrWhiteSpace(o.Goal.Failed)) return oat + " goal needs by, title, open, met and failed";
                        if (!string.IsNullOrEmpty(o.Goal.FailKind))
                        {
                            var fk = Kind(o.Goal.FailKind);
                            if (fk == null || fk.Outcome(o.Goal.FailOutcome ?? "") == null) return oat + " goal fails into '" + o.Goal.FailKind + "/" + o.Goal.FailOutcome + "', which is not here";
                        }
                    }
                    if (o.Mystery != null)
                    {
                        var m = o.Mystery;
                        if (!o.Grave) return oat + ": only a death can be unexplained";
                        if (!locals.Contains(m.Deputy ?? "")) return oat + " mystery names deputy '" + m.Deputy + "', who is not a local";
                        if (world.Place(m.AwayPlace ?? "") == null) return oat + " mystery keeps people at '" + m.AwayPlace + "', which is not in world.json";
                        if (m.Days < 2 || m.Need < 1 || m.WitnessTrust == null || m.WitnessTrust.Length < m.Need || m.Pieces.Count < m.WitnessTrust.Length) return oat + " mystery needs at least two days, and a trust and a piece for every witness";
                        foreach (var id in m.Scapegoats) if (!locals.Contains(id)) return oat + " mystery names '" + id + "', who is not a local";
                        foreach (var line in new[] { m.CulpritLine, m.ScapegoatLine, m.DeputyLine, m.Talk, m.ClueGuarded, m.ClueOpen, m.ClueGiven, m.RightLine, m.WrongLine, m.Title, m.Open, m.ClueTold, m.ToldDeputy, m.Right, m.Wrong, m.ChoiceAbout, m.ChoiceTold, m.ChoiceNothing, m.WatchRight, m.WatchWrong })
                            if (string.IsNullOrWhiteSpace(line)) return oat + " mystery is missing some of its wording";
                    }
                    foreach (var b in o.After)
                    {
                        string bat = oat + " after '" + b.Kind + "'";
                        if (b.Kind != "bring" && b.Kind != "blame" && b.Kind != "gather") return bat + ": the kinds are bring, blame and gather";
                        if (b.AfterDays < 0) return bat + " cannot come before the event";
                        if (string.IsNullOrWhiteSpace(b.Watch)) return bat + " needs watch wording";
                        if (b.Kind == "gather")
                        {
                            if (world.Place(b.Place ?? "") == null) return bat + " is at '" + b.Place + "', which is not in world.json";
                            if (TimeUtil.ParseHm(b.From) < 0 || TimeUtil.ParseHm(b.Until) <= TimeUtil.ParseHm(b.From)) return bat + " needs from and until";
                            if (string.IsNullOrWhiteSpace(b.Going) || string.IsNullOrWhiteSpace(b.Came) || string.IsNullOrWhiteSpace(b.Told)) return bat + " needs going, came and told wording";
                            foreach (var id in b.Always) if (!locals.Contains(id)) return bat + " names '" + id + "', who is not a local";
                        }
                        else
                        {
                            if (TimeUtil.ParseHm(b.Time) < 0) return bat + " needs a time";
                            if (b.Kind == "bring" && (b.To != "kin" && b.To != "subject" && b.To != "old")) return bat + " goes to '" + b.To + "'; it is kin, subject or old";
                            if (b.Kind == "bring" && k.Scope == "town" && b.To != "old") return bat + ": a town-wide event has no one person to bring anything to";
                            if (b.Kind == "bring" && (string.IsNullOrWhiteSpace(b.Did) || string.IsNullOrWhiteSpace(b.Got))) return bat + " needs did and got wording";
                            if (b.Kind == "blame" && (string.IsNullOrWhiteSpace(b.Blames) || string.IsNullOrWhiteSpace(b.Blamed))) return bat + " needs blames and blamed wording";
                            if (b.Kind == "blame" && b.Else != "" && b.Else != "coworker" && b.Else != "closest") return bat + " has else '" + b.Else + "'; it is coworker or closest";
                            foreach (var id in b.Ids) if (!locals.Contains(id)) return bat + " names '" + id + "', who is not a local";
                        }
                    }
                }
            }
            foreach (var w in Written)
            {
                var k = Kind(w.Kind ?? "");
                if (k == null || k.Outcome(w.Outcome ?? "") == null) return "written entry for '" + w.Local + "' names kind '" + w.Kind + "' outcome '" + w.Outcome + "', which is not here";
                if (!locals.Contains(w.Local ?? "")) return "written entry names '" + w.Local + "', who is not a local";
            }
            foreach (var id in Never) if (!locals.Contains(id)) return "never names '" + id + "', who is not a local";
            foreach (var id in Keep) if (!locals.Contains(id)) return "keep names '" + id + "', who is not a local";
            return null;
        }

        static bool Range(int[] r) { return r != null && r.Length == 2 && r[0] >= 1 && r[1] >= r[0]; }
    }

    // ---- State: changes during play and is saved. ----

    /// <summary>A funeral: when, where, who meant to come and who did.</summary>
    public class StarkGathering
    {
        public int Beat;
        public int Day, From, To;
        public string Place;
        public List<string> Asked = new List<string>();
        public List<string> Came = new List<string>();
        /// <summary>People the bereaved knows who could have come and did not.</summary>
        public List<string> StayedAway = new List<string>();
        public bool Called, Closed, PlayerCame;
    }

    /// <summary>Who did it, who saw, who is being blamed, and how much of it the player has carried to the deputy.</summary>
    public class StarkMystery
    {
        public string Culprit = "", Scapegoat = "", Deputy = "";
        public List<string> Witnesses = new List<string>();
        /// <summary>Witnesses who have told the player what they saw, and those who let it show that they are holding something.</summary>
        public List<string> Held = new List<string>();
        public List<string> Hinted = new List<string>();
        /// <summary>How many witnesses' pieces the deputy has been told.</summary>
        public int ToldCount;
        public int DeadlineDay;
        /// <summary>"" while it is open, then "right" or "wrong", and the day.</summary>
        public string Result = "";
        public int ResultDay;
    }

    /// <summary>Something a stark event has asked of the player, and how it stands.</summary>
    public class StarkGoal
    {
        public int Id, Event;
        /// <summary>"check_on", "attend" or "tell".</summary>
        public string Kind;
        public string Title = "";
        public string Target = "", Place = "";
        public double ByAbs;
        /// <summary>"open", "met" or "failed".</summary>
        public string Status = "open";
    }

    /// <summary>One stark event that has happened, and everything that has followed from it so far.</summary>
    public class StarkEvent
    {
        public int Id;
        public string Kind, Outcome;
        /// <summary>Who it happened to. Empty for something town-wide.</summary>
        public string Subject = "";
        public string Place = "";
        public int Day, Minute;
        public bool Grave;
        /// <summary>True when a local's own story held it, and chance had no part.</summary>
        public bool Written;
        /// <summary>Who has heard, and the day they did.</summary>
        public Dictionary<string, int> Knows = new Dictionary<string, int>();
        public bool PlayerKnows, PlayerSaw;
        /// <summary>Whoever was closest to them: the one the food is brought to.</summary>
        public string Kin = "";
        public List<string> Near = new List<string>();
        public List<string> Household = new List<string>();
        /// <summary>Where a burned-out household is staying, and with whom.</summary>
        public string Host = "", HostPlace = "";
        public List<string> Blamers = new List<string>();
        public string Blamed = "";
        public int BlameBeat = -1;
        /// <summary>Who did something for whom, as "beat:from>to".</summary>
        public List<string> Brought = new List<string>();
        public StarkGathering Gather;
        /// <summary>The day they came back, were taken back on, or moved back in. 0 while it lasts, or when there is nothing to come back from.</summary>
        public int BackDay;
        public double Until = -1;
        public StarkMystery Mystery;
        /// <summary>The marks the player has already stood in front of.</summary>
        public List<string> SeenMarks = new List<string>();
    }

    /// <summary>Something that follows an event, waiting for its time.</summary>
    public class StarkDue
    {
        public int Event;
        /// <summary>"beat", "call", "close", "back", "flags_end", "text", "verdict" or "goal_end".</summary>
        public string Step;
        public int Beat = -1;
        public double Abs;
        public bool Done;
    }

    public class StarkState
    {
        /// <summary>The last day whose chances have been played out.</summary>
        public int ResolvedDay;
        public int UpkeepDay;
        public int LastEventDay = -1000, LastGraveDay = -1000;
        public int NextId = 1;
        public List<StarkEvent> Events = new List<StarkEvent>();
        public List<StarkDue> Due = new List<StarkDue>();
        /// <summary>What the player has been asked to do, newest last.</summary>
        public List<StarkGoal> Goals = new List<StarkGoal>();
        /// <summary>Who has died, and the day.</summary>
        public Dictionary<string, int> Dead = new Dictionary<string, int>();
    }

    /// <summary>What is going to happen on a day, if anything: worked out from the seed alone.</summary>
    public class StarkPlan
    {
        public int Day, Minute;
        /// <summary>The kinds in the order they are tried. The first that has someone it can happen to is the one.</summary>
        public List<string> Order = new List<string>();
    }

    /// <summary>
    /// Stark events: the harsh things no calendar holds. A death, an accident at the yard, a layoff,
    /// a fire, an arrest, an overdose, a crash, a shutoff, a storm. The game decides all of it from
    /// the town's saved seed: whether anything happens on a day, what, and to whom. The model is
    /// never asked. It only finds the facts in each local's prompt and gives them a voice.
    ///
    /// Each event is a chain over days, not a moment. The people nearest know at once; everyone
    /// else hears as people meet and talk. Food is brought. Somebody is blamed. A funeral is held
    /// and people really walk to it, and who came is remembered. All of it moves what the locals
    /// feel about each other for good. Runs with no graphics and no model.
    /// </summary>
    public sealed class StarkEvents
    {
        /// <summary>Set by a harness that needs every run to go the same way whatever the seed: new sessions start with stark events off.</summary>
        public static bool OffByDefault;
        public const int MaxEvents = 24;
        public const int MaxLines = 6;

        readonly GameSession g;
        readonly ResidentSim sim;
        public readonly StarkDef Def;
        public StarkState State = new StarkState();
        public bool Enabled;
        /// <summary>Raised when something happens, for a harness that wants to print it.</summary>
        public event Action<StarkEvent> Happened;

        HashSet<string> cast;

        public StarkEvents(GameSession session, StarkDef def)
        {
            g = session;
            sim = session.Residents;
            Def = def ?? new StarkDef { Enabled = false };
            Enabled = def != null && def.Enabled && !OffByDefault;
            State.ResolvedDay = sim.Clock.Day - 1;
            State.UpkeepDay = sim.Clock.Day;
        }

        int Seed { get { return g.Town == null ? 1 : g.Town.State.Seed; } }
        int Roll(long slot, string key) { return Chance.Roll(Seed, slot, "stark." + key); }
        int Roll10k(long slot, string key) { return Roll(slot, key + ".a") * 100 + Roll(slot, key + ".b"); }
        int Between(int[] range, long slot, string key) { return range[0] + Roll10k(slot, key) % (range[1] - range[0] + 1); }

        string Name(string id) { LocalDef d; return id != null && sim.Defs.TryGetValue(id, out d) ? d.Name : id ?? ""; }
        bool Alive(string id) { return sim.Defs.ContainsKey(id ?? "") && !sim.IsDead(id); }
        bool Around(string id, double abs) { return sim.Defs.ContainsKey(id ?? "") && !sim.IsAway(id, abs); }

        public StarkEvent Event(int id)
        {
            foreach (var e in State.Events) if (e.Id == id) return e;
            return null;
        }

        StarkOutcomeDef OutcomeOf(StarkEvent e, out StarkKindDef kind)
        {
            kind = Def.Kind(e.Kind ?? "");
            return kind == null ? null : kind.Outcome(e.Outcome ?? "");
        }

        // ---- Who is protected ----

        /// <summary>Everyone the played life's own file names: by id anywhere in it, or by first name in its text.</summary>
        HashSet<string> Cast()
        {
            if (cast != null) return cast;
            cast = new HashSet<string>();
            if (g.Life == null) return cast;
            string text = Json.Write(g.Life);
            foreach (var def in sim.Defs.Values)
                if (text.Contains("\"" + def.Id + "\"") || Regex.IsMatch(text, "\\b" + Regex.Escape(def.Name) + "\\b")) cast.Add(def.Id);
            return cast;
        }

        /// <summary>While the played life's written days last, the people in them stay where those days need them.</summary>
        public bool CastSafe(string id, int day) { return day < Def.CastSafeUntilDay && Cast().Contains(id); }

        /// <summary>Their own story still has something dated to come.</summary>
        bool StoryAhead(string id, int day)
        {
            foreach (var beat in sim.Defs[id].Story) if (beat.Day >= day) return true;
            return false;
        }

        /// <summary>Why this local cannot die by chance on this day, or null when they can. A child never can.</summary>
        public string CannotDie(string id, int day)
        {
            LocalDef def;
            if (!sim.Defs.TryGetValue(id ?? "", out def)) return "not a local";
            if (!def.IsAdult) return "a child";
            if (Def.Never.Contains(id) || Def.Keep.Contains(id)) return "kept";
            if (CastSafe(id, day)) return "in the played life's written days";
            if (StoryAhead(id, day)) return "their own story is not finished";
            return null;
        }

        bool OwnDoor(LocalDef def)
        {
            var home = sim.World.Place(def.Home ?? "");
            return home != null && !home.Visible && string.IsNullOrEmpty(home.At) && def.Home != (sim.Player == null ? null : sim.Player.Home);
        }

        List<string> HouseholdOf(string id)
        {
            var list = new List<string>();
            string home = sim.Defs[id].Home;
            foreach (var d in sim.Defs.Values) if (d.Home == home && Alive(d.Id)) list.Add(d.Id);
            list.Sort(string.CompareOrdinal);
            return list;
        }

        /// <summary>Why this outcome cannot happen to this local on this day, or null.</summary>
        public string Refuses(StarkKindDef kind, StarkOutcomeDef o, string id, int day)
        {
            LocalDef def;
            if (!sim.Defs.TryGetValue(id ?? "", out def)) return "not a local";
            if (sim.IsDead(id)) return "dead";
            if (Def.Never.Contains(id)) return "never";
            // Whatever the file says about ages, nothing stark is aimed at a child. They can lose someone; that is all.
            if (!def.IsAdult) return "a child";
            if (o.Grave) return CannotDie(id, day);
            if (!o.Moves) return null;
            if (CastSafe(id, day)) return "in the played life's written days";
            if (o.Displaced)
            {
                if (!OwnDoor(def)) return "no door of their own";
                foreach (var other in HouseholdOf(id)) if (CastSafe(other, day)) return "lives with someone in the played life's written days";
            }
            return null;
        }

        // ---- How close people are ----

        static bool KinNote(string note)
        {
            string text = (note ?? "").ToLowerInvariant();
            foreach (var w in TownLife.KinWords) if (text.Contains(w)) return true;
            return false;
        }

        string NoteOn(string from, string about)
        {
            foreach (var rel in sim.Defs[from].People) if (rel.Id == about) return rel.Note;
            return null;
        }

        /// <summary>How tied x is to s: their feeling, more for living together, more for family. 0 for strangers.</summary>
        public int Tie(string x, string s)
        {
            if (x == s || !sim.Defs.ContainsKey(x) || !sim.Defs.ContainsKey(s)) return 0;
            if (!g.Town.Know(x, s)) return 0;
            int tie = g.Town.Feel(x, s);
            if (sim.Defs[x].Home == sim.Defs[s].Home) tie += 30;
            if (KinNote(NoteOn(x, s)) || KinNote(NoteOn(s, x))) tie += 25;
            return tie;
        }

        List<string> ByTie(string s, double abs, bool adultsOnly)
        {
            var list = new List<string>();
            foreach (var d in sim.Defs.Values)
                if (d.Id != s && Around(d.Id, abs) && Tie(d.Id, s) > 0 && (!adultsOnly || d.IsAdult)) list.Add(d.Id);
            list.Sort((a, b) => { int c = Tie(b, s).CompareTo(Tie(a, s)); return c != 0 ? c : string.CompareOrdinal(a, b); });
            return list;
        }

        bool PlayerClose(string subject)
        {
            if (string.IsNullOrEmpty(subject) || !sim.States.ContainsKey(subject)) return false;
            if (sim.States[subject].Warmth >= 60) return true;
            return g.Life != null && (g.Life.Contacts.Contains(subject) || sim.Defs[subject].Home == g.Life.Home);
        }

        // ---- The clock ----

        /// <summary>Call after the clock moves. Everything that has come due since the last call happens in the order of its own time.</summary>
        public void Advance(double now)
        {
            if (!Enabled || g.Town == null) return;
            int today = GameClock.DayOf(now);
            for (int guard = 0; guard < 400; guard++)
            {
                StarkPlan plan = null;
                double fireAt = double.MaxValue;
                while (State.ResolvedDay < today)
                {
                    int d = State.ResolvedDay + 1;
                    plan = PlanFor(d);
                    if (plan == null) { State.ResolvedDay = d; continue; }
                    fireAt = GameClock.Abs(d, plan.Minute);
                    break;
                }
                StarkDue due = null;
                foreach (var x in State.Due) if (!x.Done && x.Abs <= now && (due == null || x.Abs < due.Abs)) due = x;
                if (plan != null && fireAt <= now && (due == null || fireAt <= due.Abs))
                {
                    State.ResolvedDay = plan.Day;
                    Happen(plan, fireAt);
                    continue;
                }
                if (due != null) { due.Done = true; Run(due); continue; }
                break;
            }
            State.Due.RemoveAll(x => x.Done);
            if (State.UpkeepDay < today) { State.UpkeepDay = today; Upkeep(today, now); }
            WatchPlayer(now);
        }

        /// <summary>
        /// What chance holds for a day: nothing, or a time and the kinds in the order they will be
        /// tried. The same for the same seed and the same history; nothing is stored until it happens.
        /// </summary>
        public StarkPlan PlanFor(int day)
        {
            if (!Enabled || day < Def.FirstDay || day - State.LastEventDay <= Def.QuietDays) return null;
            // What is written is given room on both sides: chance does not crowd Hal's death.
            foreach (var w in Def.Written)
            {
                LocalDef def;
                if (!sim.Defs.TryGetValue(w.Local ?? "", out def)) continue;
                foreach (var beat in def.Story)
                    if (beat.Id == w.Beat && Math.Abs(day - beat.Day) <= Def.QuietDays) return null;
            }
            if (Roll10k(day, "day") >= (int)Math.Round(Def.DailyChance * 100)) return null;
            var order = new List<KeyValuePair<double, StarkKindDef>>();
            foreach (var k in Def.Kinds)
                if (k.Weight > 0) order.Add(new KeyValuePair<double, StarkKindDef>((Roll10k(day, "kind." + k.Id) + 1) / (double)k.Weight, k));
            if (order.Count == 0) return null;
            order.Sort((a, b) => { int c = a.Key.CompareTo(b.Key); return c != 0 ? c : string.CompareOrdinal(a.Value.Id, b.Value.Id); });
            var first = order[0].Value;
            int from = Math.Max(0, TimeUtil.ParseHm(first.From)), to = Math.Max(from, TimeUtil.ParseHm(first.To));
            var plan = new StarkPlan { Day = day, Minute = Math.Min(GameClock.MinutesPerDay - 1, from + Roll10k(day, "minute") % ((to - from) / 10 + 1) * 10) };
            foreach (var kv in order) plan.Order.Add(kv.Value.Id);
            return plan;
        }

        void Happen(StarkPlan plan, double abs)
        {
            foreach (var kindId in plan.Order)
            {
                var kind = Def.Kind(kindId);
                int from = TimeUtil.ParseHm(kind.From), to = TimeUtil.ParseHm(kind.To);
                if (plan.Minute < from || plan.Minute > to) continue;
                if (kind.Scope == "town")
                {
                    var o = Pick(kind, null, plan.Day);
                    if (o == null) continue;
                    Start(kind, o, null, abs, false);
                    return;
                }
                var who = Candidates(kind, abs);
                who.Sort((a, b) => { int c = Roll10k(plan.Day, "who." + kind.Id + "." + a).CompareTo(Roll10k(plan.Day, "who." + kind.Id + "." + b)); return c != 0 ? c : string.CompareOrdinal(a, b); });
                foreach (var id in who)
                {
                    var o = Pick(kind, id, plan.Day);
                    if (o == null) continue;
                    Start(kind, o, id, abs, false);
                    return;
                }
            }
            // A day when chance called and nobody was standing where it looked. Nothing happens, and it does not try again.
        }

        /// <summary>Everyone this kind of event could happen to at this moment, before the outcome is known.</summary>
        public List<string> Candidates(StarkKindDef kind, double abs)
        {
            var list = new List<string>();
            var who = kind.Who;
            int day = GameClock.DayOf(abs);
            foreach (var def in sim.Defs.Values)
            {
                string id = def.Id;
                if (!def.IsAdult || Def.Never.Contains(id) || sim.IsAway(id, abs)) continue;
                if (who.Ids.Count > 0 && !who.Ids.Contains(id)) continue;
                if (who.Not.Contains(id)) continue;
                if (who.MinAge > 0 && def.Age < who.MinAge) continue;
                if (who.MaxAge > 0 && def.Age > who.MaxAge) continue;
                if (who.OwnDoor && !OwnDoor(def)) continue;
                if (who.JobHas.Count > 0)
                {
                    bool has = false;
                    foreach (var j in who.JobHas) if ((def.Job ?? "").IndexOf(j, StringComparison.OrdinalIgnoreCase) >= 0) has = true;
                    if (!has) continue;
                }
                var where = sim.WhereIs(id, abs);
                if (who.AtPlaces.Count > 0 && !who.AtPlaces.Contains(where.Place)) continue;
                if (who.Free && (where.Fixed || where.ForPlan)) continue;
                if (who.OnShift && (!where.Fixed || where.Place == def.Home)) continue;
                if (kind.Place == "" && sim.World.Place(where.Place ?? "") == null) continue;
                // One thing at a time: nobody is hit twice while the town is still talking about the first.
                bool already = false;
                foreach (var e in State.Events) if (e.Subject == id && day - e.Day <= 30) already = true;
                if (already) continue;
                list.Add(id);
            }
            list.Sort(string.CompareOrdinal);
            return list;
        }

        StarkOutcomeDef Pick(StarkKindDef kind, string subject, int day)
        {
            var open = new List<StarkOutcomeDef>();
            int total = 0;
            foreach (var o in kind.Outcomes)
            {
                if (o.Weight <= 0) continue;
                if (subject != null && Refuses(kind, o, subject, day) != null) continue;
                if (o.Grave && day - State.LastGraveDay < Def.GraveQuietDays) continue;
                open.Add(o);
                total += o.Weight;
            }
            if (total == 0) return null;
            int roll = Roll10k(day, "out." + kind.Id + "." + (subject ?? "")) % total;
            foreach (var o in open) { if (roll < o.Weight) return o; roll -= o.Weight; }
            return open[open.Count - 1];
        }

        /// <summary>
        /// Make one happen now, whatever chance says. For tests and for reading a chain in the
        /// harness. The rules about who can be hit still hold; why is set when they refuse.
        /// </summary>
        public StarkEvent Force(string kindId, string subject, string outcomeId, out string why)
        {
            why = null;
            var kind = Def.Kind(kindId ?? "");
            if (kind == null) { why = "no kind called '" + kindId + "'"; return null; }
            var o = string.IsNullOrEmpty(outcomeId) ? null : kind.Outcome(outcomeId);
            int day = sim.Clock.Day;
            if (kind.Scope == "town") return Start(kind, o ?? kind.Outcomes[0], null, sim.Clock.AbsMinute, false);
            if (string.IsNullOrEmpty(subject))
            {
                var who = Candidates(kind, sim.Clock.AbsMinute);
                who.Sort((a, b) => { int c = Roll10k(day, "who." + kind.Id + "." + a).CompareTo(Roll10k(day, "who." + kind.Id + "." + b)); return c != 0 ? c : string.CompareOrdinal(a, b); });
                foreach (var id in who)
                    if (o == null ? Pick(kind, id, day) != null : Refuses(kind, o, id, day) == null) { subject = id; break; }
                if (subject == null) { why = "there is nobody it could happen to right now"; return null; }
            }
            if (o == null) o = Pick(kind, subject, day);
            if (o == null) { why = "no outcome of '" + kindId + "' can happen to " + subject + " today"; return null; }
            why = Refuses(kind, o, subject, day);
            if (why != null) return null;
            if (sim.IsAway(subject)) { why = "not in town"; return null; }
            return Start(kind, o, subject, sim.Clock.AbsMinute, false);
        }

        /// <summary>A local's own story held this death. The town reacts as it would to any other; chance is not charged for it.</summary>
        public void WrittenBeat(string localId, string beatId, int day, int minute)
        {
            if (!Enabled || g.Town == null || sim.IsDead(localId)) return;
            foreach (var w in Def.Written)
            {
                if (w.Local != localId || w.Beat != beatId) continue;
                var kind = Def.Kind(w.Kind ?? "");
                var o = kind == null ? null : kind.Outcome(w.Outcome ?? "");
                if (o == null || !sim.Defs.ContainsKey(localId)) return;
                Start(kind, o, localId, GameClock.Abs(day, minute), true);
                return;
            }
        }

        // ---- It happens ----

        StarkEvent Start(StarkKindDef kind, StarkOutcomeDef o, string subject, double abs, bool written)
        {
            int day = GameClock.DayOf(abs), minute = GameClock.MinuteOf(abs);
            bool town = kind.Scope == "town" || subject == null;
            var e = new StarkEvent { Id = State.NextId++, Kind = kind.Id, Outcome = o.Id, Subject = subject ?? "", Day = day, Minute = minute, Grave = o.Grave && !town, Written = written };
            if (!town)
            {
                var where = sim.WhereIs(subject, abs);
                e.Place = kind.Place == "home" ? sim.Defs[subject].Home : string.IsNullOrEmpty(kind.Place) ? where.Place : kind.Place;
                e.Household = HouseholdOf(subject);
                e.Household.Remove(subject);
                var tied = ByTie(subject, abs, false);
                if (tied.Count > 0) e.Kin = tied[0];
                foreach (var id in tied) if (Tie(id, subject) >= Def.NearAbove) e.Near.Add(id);
                // Somebody is always rung: the closest they have, however close that is.
                if (e.Near.Count == 0 && !string.IsNullOrEmpty(e.Kin)) e.Near.Add(e.Kin);
            }
            State.Events.Add(e);
            while (State.Events.Count > MaxEvents) { int gone = State.Events[0].Id; State.Events.RemoveAt(0); State.Due.RemoveAll(x => x.Event == gone); }
            if (!written) State.LastEventDay = day;
            if (e.Grave && !written) State.LastGraveDay = day;

            // What it does to them.
            if (!town)
            {
                if (o.Grave) Kill(subject, day);
                else if (!string.IsNullOrEmpty(o.Away))
                {
                    e.Until = abs + Between(o.AwayDays, e.Id, "away." + subject + day) * (double)GameClock.MinutesPerDay;
                    // Sent home in the morning, not at whatever hour it happened.
                    e.Until = GameClock.Abs(GameClock.DayOf(e.Until), 10 * 60);
                    Leave(subject);
                    sim.Away[subject] = new Absence { Place = o.Away, Activity = o.AwayActivity, Until = e.Until, NoPhone = o.NoPhone };
                    State.Due.Add(new StarkDue { Event = e.Id, Step = "back", Abs = e.Until });
                }
                else if (o.IdleDays != null)
                {
                    e.Until = GameClock.Abs(day + Between(o.IdleDays, e.Id, "idle." + subject + day), 6 * 60);
                    sim.OutOfWork[subject] = new Staying { Activity = o.IdleActivity, Until = e.Until };
                    State.Due.Add(new StarkDue { Event = e.Id, Step = "back", Abs = e.Until });
                }
                else if (o.Displaced)
                {
                    e.Until = GameClock.Abs(day + Between(o.DisplacedDays, e.Id, "home." + subject + day), 12 * 60);
                    foreach (var id in ByTie(subject, abs, true))
                    {
                        // Somebody with a door of their own, that is not the door that burned.
                        var host = sim.Defs[id];
                        var home = sim.World.Place(host.Home ?? "");
                        if (home == null || host.Home == sim.Defs[subject].Home || !string.IsNullOrEmpty(home.At)) continue;
                        e.Host = id; e.HostPlace = host.Home;
                        break;
                    }
                    if (e.Host != "")
                    {
                        var all = new List<string>(e.Household) { subject };
                        foreach (var id in all) sim.Displaced[id] = new Staying { Place = e.HostPlace, Activity = o.DisplacedWhy, Until = e.Until };
                        g.Town.Shift(subject, e.Host, 6);
                    }
                    State.Due.Add(new StarkDue { Event = e.Id, Step = "back", Abs = e.Until });
                }
            }
            else if (o.Flags != null)
            {
                foreach (var kv in o.Flags) g.Story.Set(kv.Key, kv.Value);
                e.Until = abs + Between(o.FlagHours, e.Id, "flags" + day) * 60.0;
                State.Due.Add(new StarkDue { Event = e.Id, Step = "flags_end", Abs = e.Until });
            }

            // Who knows at once: the one it happened to, the people nearest, and whoever was standing there.
            bool live = Math.Abs(sim.Clock.AbsMinute - abs) <= 30;
            if (town)
            {
                foreach (var id in sim.Defs.Keys) if (Around(id, abs)) Learn(e, o, id, day);
            }
            else
            {
                if (!o.Grave) e.Knows[subject] = day;
                foreach (var id in e.Near) Learn(e, o, id, day);
                foreach (var id in sim.Defs.Keys)
                    if (id != subject && Around(id, abs) && !sim.IsAsleep(id, abs) && sim.WhereIs(id, abs).Place == e.Place) Learn(e, o, id, day);
                if (!string.IsNullOrEmpty(o.Mood))
                    foreach (var id in e.Near) if (Around(id, abs)) sim.States[id].Mood = o.Mood;
                if (!o.Grave && !string.IsNullOrEmpty(o.Mood)) sim.States[subject].Mood = o.Mood;
            }

            // The player: there to see it, or not.
            bool there = live && g.Story != null && (town || (g.PlayerPlace != null && g.PlayerPlace == e.Place));
            if (there && g.Ending == null && !string.IsNullOrWhiteSpace(o.Witness))
            {
                e.PlayerKnows = e.PlayerSaw = true;
                g.Story.Tell("event", Fill(o.Witness, e, kind, o), true, day, minute);
            }
            else if (town) e.PlayerKnows = true;
            else if (!string.IsNullOrWhiteSpace(o.Text) && PlayerClose(subject))
                State.Due.Add(new StarkDue { Event = e.Id, Step = "text", Abs = abs + 25 + Roll10k(e.Id, "text") % 70 });

            // What follows.
            for (int i = 0; i < o.After.Count; i++)
            {
                var b = o.After[i];
                if (b.Kind == "gather")
                {
                    if (e.Gather != null) continue;
                    e.Gather = new StarkGathering { Beat = i, Day = day + Math.Max(1, b.AfterDays), From = TimeUtil.ParseHm(b.From), To = TimeUtil.ParseHm(b.Until), Place = b.Place };
                    State.Due.Add(new StarkDue { Event = e.Id, Step = "call", Beat = i, Abs = GameClock.Abs(e.Gather.Day, 5) });
                    State.Due.Add(new StarkDue { Event = e.Id, Step = "close", Beat = i, Abs = GameClock.Abs(e.Gather.Day, e.Gather.To) });
                }
                else State.Due.Add(new StarkDue { Event = e.Id, Step = "beat", Beat = i, Abs = Math.Max(abs + 30, GameClock.Abs(day + b.AfterDays, Math.Max(0, TimeUtil.ParseHm(b.Time)))) });
            }
            if (e.PlayerSaw) TellGathering(e, kind, o, day, minute);
            if (o.Mystery != null && !town) OpenMystery(e, kind, o, abs);
            if (o.Goal != null && town && live) OpenCheckOn(e, kind, o, abs);

            g.Town.Report("stark", town ? null : subject, e.Kin == "" ? null : e.Kin, e.Place == "" ? null : e.Place, abs, Fill(o.Watch, e, kind, o));
            if (Happened != null) Happened(e);
            return e;
        }

        /// <summary>Someone is taken out of town, for good or for a while: whatever they had arranged is off.</summary>
        void Leave(string id)
        {
            var s = sim.States[id];
            s.Plans.RemoveAll(p => p.Status == "pending");
            s.Appointments.Clear();
            s.Intent = new Intent();
            g.Town.Withdraw(id);
            if (g.Phone != null) g.Phone.CancelReachOut(id);
            if (g.Housing != null && g.Housing.Host == id) g.Housing.LeaveHost();
        }

        void Kill(string id, int day)
        {
            Leave(id);
            State.Dead[id] = day;
            sim.Away[id] = new Absence { Dead = true, Place = Def.DeadPlace, Activity = "dead", NoPhone = true };
            sim.OutOfWork.Remove(id);
            sim.Displaced.Remove(id);
        }

        /// <summary>Someone hears. People who like the one it happened to feel for them; where there is talk, people who do not think less.</summary>
        void Learn(StarkEvent e, StarkOutcomeDef o, string id, int day)
        {
            if (e.Knows.ContainsKey(id) || id == e.Subject || !sim.Defs.ContainsKey(id)) return;
            e.Knows[id] = day;
            if (e.Subject == "" || e.Grave || !g.Town.Know(id, e.Subject)) return;
            int feel = g.Town.Feel(id, e.Subject);
            if (feel >= 45 && o.Sympathy != 0) g.Town.Shift(id, e.Subject, o.Sympathy);
            else if (feel < 45 && o.Talk != 0) g.Town.Shift(id, e.Subject, -o.Talk);
        }

        bool Live(StarkEvent e, StarkKindDef kind, int day)
        {
            return kind != null && day - e.Day <= kind.TalkDays;
        }

        /// <summary>Two locals talked. Whatever one of them knows and the other does not is passed on. Called by the town's own life.</summary>
        public void Talked(string a, string b, string place, double abs)
        {
            if (!Enabled) return;
            int day = GameClock.DayOf(abs);
            for (int i = State.Events.Count - 1; i >= 0; i--)
            {
                var e = State.Events[i];
                StarkKindDef kind;
                var o = OutcomeOf(e, out kind);
                if (o == null || !Live(e, kind, day)) continue;
                bool ka = e.Knows.ContainsKey(a) || e.Subject == a, kb = e.Knows.ContainsKey(b) || e.Subject == b;
                if (ka == kb) continue;
                string teller = ka ? a : b, listener = ka ? b : a;
                if (kind.PassChance < 100 && Roll((long)(abs / 30), "pass." + e.Id + teller + listener) >= kind.PassChance) continue;
                Learn(e, o, listener, day);
                g.Town.Report("stark_word", teller, listener, place, abs, Fill(Def.WordLine, e, kind, o, "teller", Name(teller), "listener", Name(listener), "what", What(e, kind)));
            }
        }

        string What(StarkEvent e, StarkKindDef kind)
        {
            if (e.Subject == "") return kind.What;
            return e.Grave ? Name(e.Subject) + "'s death" : kind.What == "it" || kind.What == "what happened" ? "what happened to " + Name(e.Subject) : kind.What;
        }

        /// <summary>Once a day: the news reaches whoever it has not, and the people nearest wake up to it again.</summary>
        void Upkeep(int day, double now)
        {
            foreach (var e in State.Events)
            {
                StarkKindDef kind;
                var o = OutcomeOf(e, out kind);
                if (o == null) continue;
                if (Def.AllKnowAfterDays > 0 && !kind.Quiet && day >= e.Day + Def.AllKnowAfterDays && Live(e, kind, day))
                    foreach (var id in sim.Defs.Keys) if (Around(id, now)) Learn(e, o, id, day);
                if (!string.IsNullOrEmpty(o.Mood) && day <= e.Day + o.MoodDays)
                    foreach (var id in e.Near)
                        if (Around(id, now) && sim.States[id].Mood == sim.Defs[id].StartMood) sim.States[id].Mood = e.Grave ? "sigh" : o.Mood;
            }
        }

        // ---- The player hears ----

        void WatchPlayer(double now)
        {
            if (g.Story == null || g.Ending != null) return;
            int day = GameClock.DayOf(now), minute = GameClock.MinuteOf(now);
            WatchMarks(now);
            foreach (var goal in State.Goals)
            {
                if (goal.Status != "open" || goal.Kind != "check_on" || now > goal.ByAbs) continue;
                var ge = Event(goal.Event);
                StarkKindDef gk;
                var go = ge == null ? null : OutcomeOf(ge, out gk);
                if (go == null || go.Goal == null || !Around(goal.Target, now)) continue;
                if (g.PlayerPlace == goal.Place || g.PlayerPlace == sim.WhereIs(goal.Target, now).Place) CheckOnMet(goal, go, day, minute);
            }
            foreach (var e in new List<StarkEvent>(State.Events))
            {
                StarkKindDef kind;
                var o = OutcomeOf(e, out kind);
                if (o == null) continue;
                WatchMystery(e, kind, o, now);
                var gather = e.Gather;
                if (gather != null && gather.Called && !gather.Closed && gather.Day == day && minute >= gather.From && minute < gather.To && g.PlayerPlace == gather.Place)
                {
                    gather.PlayerCame = true;
                    e.PlayerKnows = true;
                }
                if (e.PlayerKnows || !Live(e, kind, day) || string.IsNullOrWhiteSpace(o.Heard) || string.IsNullOrEmpty(g.PlayerPlace)) continue;
                // Whoever is standing where the player is, and knows, says so. The nearest to it first.
                string teller = null;
                foreach (var id in sim.Defs.Keys)
                {
                    if (!e.Knows.ContainsKey(id) || !sim.Defs[id].IsAdult || !Around(id, now) || sim.IsAsleep(id, now)) continue;
                    if (sim.WhereIs(id, now).Place != g.PlayerPlace) continue;
                    if (teller == null || Tie(id, e.Subject) > Tie(teller, e.Subject) || (Tie(id, e.Subject) == Tie(teller, e.Subject) && string.CompareOrdinal(id, teller) < 0)) teller = id;
                }
                if (teller == null) continue;
                e.PlayerKnows = true;
                g.Story.Tell("event", Fill(o.Heard, e, kind, o, "teller", Name(teller)), true, day, minute);
                TellGathering(e, kind, o, day, minute);
            }
        }

        void TellGathering(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, int day, int minute)
        {
            if (e.Gather == null || e.Gather.Closed || g.Story == null) return;
            var b = o.After[e.Gather.Beat];
            if (!string.IsNullOrWhiteSpace(b.Told)) g.Story.Tell("event", Fill(b.Told, e, kind, o), false, day, minute);
            // For someone the player was close to, or whose family thinks well of the player, being there is asked of them.
            bool asked = PlayerClose(e.Subject) || (sim.States.ContainsKey(e.Kin ?? "") && sim.States[e.Kin].Warmth >= 60);
            if (asked && g.Life != null && GoalFor(e.Id, "attend") == null)
                AddGoal(e, "attend", Fill(b.Told, e, kind, o), "", e.Gather.Place, GameClock.Abs(e.Gather.Day, e.Gather.To));
        }

        // ---- What follows ----

        void Run(StarkDue due)
        {
            var e = Event(due.Event);
            if (e == null) return;
            StarkKindDef kind;
            var o = OutcomeOf(e, out kind);
            if (o == null) return;
            int day = GameClock.DayOf(due.Abs), minute = GameClock.MinuteOf(due.Abs);
            var beat = due.Beat >= 0 && due.Beat < o.After.Count ? o.After[due.Beat] : null;
            switch (due.Step)
            {
                case "beat":
                    if (beat == null) return;
                    if (beat.Kind == "bring") Bring(e, kind, o, beat, due);
                    else if (beat.Kind == "blame") Blame(e, kind, o, beat, due);
                    break;
                case "call": if (beat != null) Call(e, kind, o, beat, due.Abs); break;
                case "close": if (beat != null) Close(e, kind, o, beat, due.Abs); break;
                case "back":
                    e.BackDay = day;
                    if (e.Subject != "" && sim.IsDead(e.Subject)) break;
                    sim.OutOfWork.Remove(e.Subject);
                    Absence gone;
                    if (sim.Away.TryGetValue(e.Subject, out gone) && !gone.Dead) sim.Away.Remove(e.Subject);
                    foreach (var id in new List<string>(e.Household) { e.Subject }) sim.Displaced.Remove(id);
                    if (!string.IsNullOrWhiteSpace(o.Back)) g.Town.Report("stark", e.Subject, null, null, due.Abs, Fill(o.Back, e, kind, o));
                    break;
                case "flags_end":
                    e.BackDay = day;
                    if (o.FlagsAfter != null) foreach (var kv in o.FlagsAfter) g.Story.Set(kv.Key, kv.Value);
                    if (!string.IsNullOrWhiteSpace(o.Over) && g.Ending == null) g.Story.Tell("event", Fill(o.Over, e, kind, o), false, day, minute);
                    if (!string.IsNullOrWhiteSpace(o.Back)) g.Town.Report("stark", null, null, null, due.Abs, Fill(o.Back, e, kind, o));
                    break;
                case "verdict": Verdict(e, kind, o, due.Abs); break;
                case "goal_end":
                    StarkGoal ended = null;
                    foreach (var x in State.Goals) if (x.Id == due.Beat) ended = x;
                    CheckOnEnd(e, o, ended, due.Abs);
                    break;
                case "text":
                    if (e.PlayerKnows || g.Life == null || g.Ending != null) break;
                    string sender = null;
                    foreach (var id in ByTie(e.Subject, due.Abs, true))
                        if (e.Knows.ContainsKey(id) && g.Phone.CanText(id) && !sim.Unreachable(id, due.Abs)) { sender = id; break; }
                    if (sender == null) break;
                    e.PlayerKnows = true;
                    g.Phone.Receive(sender, Fill(o.Text, e, kind, o), day, minute, null, true);
                    TellGathering(e, kind, o, day, minute);
                    break;
            }
        }

        /// <summary>People who are close do something for someone: a dish on the step, an hour by a hospital bed, a look in on the old after a storm.</summary>
        void Bring(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, StarkBeatDef b, StarkDue due)
        {
            double abs = due.Abs;
            int day = GameClock.DayOf(abs);
            var receivers = new List<string>();
            if (b.To == "old")
            {
                var old = new List<LocalDef>();
                foreach (var d in sim.Defs.Values) if (d.Age >= 70 && Around(d.Id, abs)) old.Add(d);
                old.Sort((x, y) => { int c = y.Age.CompareTo(x.Age); return c != 0 ? c : string.CompareOrdinal(x.Id, y.Id); });
                foreach (var d in old) if (receivers.Count < b.Max) receivers.Add(d.Id);
            }
            else
            {
                // Something for the one it happened to, while they can be reached; otherwise for whoever was closest to them.
                string to = b.To == "subject" && Alive(e.Subject) && !sim.Unreachable(e.Subject, abs) ? e.Subject : b.To == "subject" && Alive(e.Subject) && sim.IsAway(e.Subject, abs) ? "" : e.Kin;
                if (b.To == "kin" && (!Alive(e.Kin) || sim.IsAway(e.Kin, abs))) to = "";
                if (!string.IsNullOrEmpty(to)) receivers.Add(to);
            }
            var taken = new HashSet<string>();
            foreach (var to in receivers)
            {
                var from = new List<string>();
                foreach (var d in sim.Defs.Values)
                {
                    string id = d.Id;
                    if (id == to || id == e.Subject || !d.IsAdult || !Around(id, abs) || taken.Contains(id)) continue;
                    // The old are the ones being looked in on, not the ones out on the ice.
                    if (b.To == "old" && d.Age >= 70) continue;
                    if (!g.Town.Know(id, to) || g.Town.Feel(id, to) < b.FromAbove) continue;
                    // Whoever shares the house is already there. It is the ones who come to the door that count.
                    if (sim.Defs[id].Home == sim.Defs[to].Home && !sim.IsAway(to, abs)) continue;
                    from.Add(id);
                }
                from.Sort((x, y) => { int c = g.Town.Feel(y, to).CompareTo(g.Town.Feel(x, to)); return c != 0 ? c : string.CompareOrdinal(x, y); });
                int max = b.To == "old" ? 1 : b.Max;
                for (int i = 0; i < from.Count && i < max; i++)
                {
                    string id = from[i];
                    taken.Add(id);
                    Learn(e, o, id, day);
                    g.Town.Shift(to, id, b.Warms);
                    g.Town.Shift(id, to, b.WarmsBack);
                    e.Brought.Add(due.Beat + ":" + id + ">" + to);
                    g.Town.Report("stark", id, to, null, abs, Fill(b.Watch, e, kind, o, "from", Name(id), "to", Name(to)));
                }
            }
        }

        /// <summary>The people nearest hold someone responsible, and say so. It costs both sides.</summary>
        void Blame(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, StarkBeatDef b, StarkDue due)
        {
            double abs = due.Abs;
            int day = GameClock.DayOf(abs);
            if (e.Blamed != "" || Roll(e.Id, "blame." + e.Day + e.Subject) >= b.Chance) return;
            var blamers = new List<string>();
            foreach (var id in e.Near) if (Around(id, abs) && sim.Defs[id].IsAdult) blamers.Add(id);
            string target = null;
            foreach (var id in b.Ids)
                if (id != e.Subject && Around(id, abs) && !e.Household.Contains(id)) { target = id; break; }
            if (target == null && b.Else == "coworker")
            {
                var at = new List<string>();
                foreach (var d in sim.Defs.Values)
                    if (d.Id != e.Subject && d.IsAdult && Around(d.Id, abs) && BlockPlace(d, e.Minute) == e.Place) at.Add(d.Id);
                at.Sort((x, y) => { int c = Roll10k(e.Id, "co." + x).CompareTo(Roll10k(e.Id, "co." + y)); return c != 0 ? c : string.CompareOrdinal(x, y); });
                if (at.Count > 0) target = at[0];
            }
            if (target == null && b.Else == "closest" && blamers.Count >= 2) target = blamers[0];
            if (target == null) return;
            blamers.Remove(target);
            if (blamers.Count > 2) blamers.RemoveRange(2, blamers.Count - 2);
            if (blamers.Count == 0) return;
            e.Blamed = target;
            e.BlameBeat = due.Beat;
            Learn(e, o, target, day);
            foreach (var id in blamers)
            {
                e.Blamers.Add(id);
                g.Town.Shift(id, target, -b.Cools, true);
                g.Town.Shift(target, id, -b.CoolsBack, true);
                g.Town.Report("stark", id, target, null, abs, Fill(b.Watch, e, kind, o, "blamer", Name(id), "blamed", Name(target)));
            }
            if (sim.States[target].Mood == sim.Defs[target].StartMood) sim.States[target].Mood = "guarded";
        }

        static string BlockPlace(LocalDef def, int minute)
        {
            foreach (var b in def.Schedule)
            {
                int from = TimeUtil.ParseHm(b.From), to = TimeUtil.ParseHm(b.To);
                if (minute >= from && minute < to) return b.Fixed ? b.Place : null;
            }
            return null;
        }

        /// <summary>The morning of the funeral: everyone close enough arranges to be there, whatever their day was going to be.</summary>
        void Call(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, StarkBeatDef b, double abs)
        {
            var gather = e.Gather;
            if (gather == null || gather.Called) return;
            gather.Called = true;
            double mid = GameClock.Abs(gather.Day, (gather.From + gather.To) / 2);
            string kin = Alive(e.Kin) ? e.Kin : "";
            foreach (var d in sim.Defs.Values)
            {
                string id = d.Id;
                if (id == e.Subject || !Around(id, mid)) continue;
                bool near = e.Near.Contains(id), always = b.Always.Contains(id);
                int feel = g.Town.Know(id, e.Subject) ? g.Town.Feel(id, e.Subject) : 0;
                if (!always && !near && feel <= 0) continue;
                // Children come with the house they live in, not by themselves.
                if (!d.IsAdult && !near) continue;
                bool come = always || near || feel >= b.ComeAbove;
                // Someone on a shift they cannot leave is not there, and nobody holds it against them.
                var block = sim.WhereIs(id, mid);
                if (come && !near && !always && block.Fixed && block.Place != gather.Place && feel < b.ComeAbove + 8) continue;
                if (come)
                {
                    gather.Asked.Add(id);
                    Learn(e, o, id, gather.Day);
                    sim.AddAppointment(new AppointmentDef
                    {
                        Local = id, Day = gather.Day, From = TimeUtil.FormatHm(gather.From), To = TimeUtil.FormatHm(gather.To), Place = gather.Place,
                        Activity = "at " + Name(e.Subject) + "'s " + (string.IsNullOrEmpty(b.Title) ? "funeral" : b.Title.Replace("the ", "")),
                        Happening = new List<string> { "It is " + Name(e.Subject) + "'s funeral. People are in their one good coat, and nobody is talking above a murmur." },
                    });
                }
                else if (kin != "" && id != kin && g.Town.Know(kin, id) && e.Knows.ContainsKey(id)) gather.StayedAway.Add(id);
            }
            gather.Asked.Sort(string.CompareOrdinal);
            gather.StayedAway.Sort(string.CompareOrdinal);
            if (e.PlayerKnows && g.Story != null && g.Ending == null && !string.IsNullOrWhiteSpace(b.Told))
                g.Story.Tell("event", Fill(b.Told, e, kind, o), false, gather.Day, 5);
        }

        // ---- Goals: what a stark event asks of the player ----

        public StarkGoal GoalFor(int eventId, string kind)
        {
            foreach (var goal in State.Goals) if (goal.Event == eventId && goal.Kind == kind) return goal;
            return null;
        }

        /// <summary>What is being asked of the player right now, soonest deadline first.</summary>
        public List<StarkGoal> OpenGoals()
        {
            var open = State.Goals.FindAll(x => x.Status == "open");
            open.Sort((a, b) => a.ByAbs.CompareTo(b.ByAbs));
            return open;
        }

        StarkGoal AddGoal(StarkEvent e, string kind, string title, string target, string place, double byAbs)
        {
            var goal = new StarkGoal { Id = State.NextId++, Event = e.Id, Kind = kind, Title = title ?? "", Target = target ?? "", Place = place ?? "", ByAbs = byAbs };
            State.Goals.Add(goal);
            while (State.Goals.Count > 30) State.Goals.RemoveAt(0);
            return goal;
        }

        /// <summary>The lines are down. Someone old who thinks well of the player is alone in the cold, and it falls to the player to go.</summary>
        void OpenCheckOn(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, double abs)
        {
            var def = o.Goal;
            if (g.Life == null || g.Ending != null) return;
            string target = null;
            foreach (var d in sim.Defs.Values)
            {
                if (d.Age < def.MinAge || !Around(d.Id, abs) || sim.States[d.Id].Warmth < def.WarmthAbove) continue;
                // Someone with a house full of family is not alone.
                if (HouseholdOf(d.Id).Count > 1 || sim.World.Place(d.Home ?? "") == null || d.Home == g.Life.Home) continue;
                if (target == null || sim.States[d.Id].Warmth > sim.States[target].Warmth || (sim.States[d.Id].Warmth == sim.States[target].Warmth && string.CompareOrdinal(d.Id, target) < 0)) target = d.Id;
            }
            if (target == null) return;
            int day = GameClock.DayOf(abs);
            double by = GameClock.Abs(day + 1, Math.Max(0, TimeUtil.ParseHm(def.By)));
            var goal = AddGoal(e, "check_on", GoalFill(def.Title, target), target, sim.Defs[target].Home, by);
            State.Due.Add(new StarkDue { Event = e.Id, Step = "goal_end", Beat = goal.Id, Abs = by });
            g.Story.Tell("event", GoalFill(def.Open, target), true, day, GameClock.MinuteOf(abs));
        }

        string GoalFill(string template, string target)
        {
            var d = sim.Defs[target];
            return NovemberForever.Sim.Fill.In(template, "target", d.Name, "target_full", d.FullName ?? d.Name, "target_place", sim.PlaceName(d.Home), "player", sim.Player.Name);
        }

        void CheckOnMet(StarkGoal goal, StarkOutcomeDef o, int day, int minute)
        {
            goal.Status = "met";
            sim.Adjust(goal.Target, 5, 8, null);
            if (!string.IsNullOrWhiteSpace(o.Goal.MetFact)) sim.AddFact(goal.Target, GoalFill(o.Goal.MetFact, goal.Target), "life", true, day, minute);
            g.Story.Tell("event", GoalFill(o.Goal.Met, goal.Target), true, day, minute);
        }

        void CheckOnEnd(StarkEvent e, StarkOutcomeDef o, StarkGoal goal, double abs)
        {
            if (goal == null || goal.Status != "open" || o.Goal == null) return;
            int day = GameClock.DayOf(abs), minute = GameClock.MinuteOf(abs);
            goal.Status = "failed";
            if (!sim.Defs.ContainsKey(goal.Target) || sim.IsAway(goal.Target, abs)) return;
            sim.Adjust(goal.Target, -4, -8, null);
            if (!string.IsNullOrWhiteSpace(o.Goal.FailedFact)) sim.AddFact(goal.Target, GoalFill(o.Goal.FailedFact, goal.Target), "life", true, day, minute);
            if (g.Ending == null) g.Story.Tell("event", GoalFill(o.Goal.Failed, goal.Target), true, day, minute);
            // What the cold did. The rules about who can be taken out of town still hold.
            var failKind = Def.Kind(o.Goal.FailKind ?? "");
            var failOutcome = failKind == null ? null : failKind.Outcome(o.Goal.FailOutcome ?? "");
            if (failOutcome != null && Refuses(failKind, failOutcome, goal.Target, day) == null) Start(failKind, failOutcome, goal.Target, abs, true);
        }

        // ---- An unexplained death ----

        bool Fits(StarkWho who, LocalDef def)
        {
            if (who.Ids.Count > 0 && !who.Ids.Contains(def.Id)) return false;
            if (who.Not.Contains(def.Id)) return false;
            if (who.MinAge > 0 && def.Age < who.MinAge) return false;
            return who.MaxAge <= 0 || def.Age <= who.MaxAge;
        }

        /// <summary>Someone who could be taken away for it when the days run out.</summary>
        bool CanBeCharged(string id, int deadlineDay, double abs)
        {
            var def = sim.Defs[id];
            return def.IsAdult && Around(id, abs) && !Def.Never.Contains(id) && !Def.Keep.Contains(id) && !CastSafe(id, deadlineDay) && !StoryAhead(id, deadlineDay);
        }

        /// <summary>Who did it, who saw, and who the town will say it was: all from the seed, at the moment of the death.</summary>
        void OpenMystery(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, double abs)
        {
            var def = o.Mystery;
            int day = GameClock.DayOf(abs), deadline = day + def.Days;
            var m = new StarkMystery { Deputy = def.Deputy, DeadlineDay = deadline };

            // Someone who knew them, and did not much like them. Of the three coolest, the seed picks.
            var could = new List<string>();
            foreach (var d in sim.Defs.Values)
                if (d.Id != e.Subject && d.Id != def.Deputy && Fits(def.Culprit, d) && g.Town.Know(d.Id, e.Subject) && !e.Household.Contains(d.Id) && CanBeCharged(d.Id, deadline, abs)) could.Add(d.Id);
            could.Sort((a, b) => { int c = g.Town.Feel(a, e.Subject).CompareTo(g.Town.Feel(b, e.Subject)); return c != 0 ? c : string.CompareOrdinal(a, b); });
            if (could.Count == 0) return;   // Nobody it could have been. The county calls it a fall.
            if (could.Count > 3) could.RemoveRange(3, could.Count - 3);
            m.Culprit = could[Roll10k(e.Id, "culprit" + day) % could.Count];

            foreach (var id in def.Scapegoats)
                if (id != m.Culprit && id != e.Subject && id != def.Deputy && sim.Defs.ContainsKey(id) && CanBeCharged(id, deadline, abs)) { m.Scapegoat = id; break; }
            if (m.Scapegoat == "")
            {
                // Otherwise whoever fewest people would speak for.
                int fewest = int.MaxValue;
                var all = new List<string>(sim.Defs.Keys);
                all.Sort(string.CompareOrdinal);
                foreach (var id in all)
                {
                    if (id == m.Culprit || id == e.Subject || id == def.Deputy || !Fits(def.Culprit, sim.Defs[id]) || !CanBeCharged(id, deadline, abs)) continue;
                    int friends = 0;
                    foreach (var other in sim.Defs.Keys) if (g.Town.Know(other, id) && g.Town.Feel(other, id) >= 55) friends++;
                    if (friends < fewest) { fewest = friends; m.Scapegoat = id; }
                }
            }
            if (m.Scapegoat == "") return;

            // Adults who were up and about, who are none of the above. A child is never put in the middle of this.
            var saw = new List<string>();
            foreach (var d in sim.Defs.Values)
                if (d.IsAdult && d.Id != m.Culprit && d.Id != m.Scapegoat && d.Id != e.Subject && d.Id != def.Deputy && Around(d.Id, abs) && !e.Household.Contains(d.Id)) saw.Add(d.Id);
            saw.Sort((a, b) => { int c = Roll10k(e.Id, "saw." + a).CompareTo(Roll10k(e.Id, "saw." + b)); return c != 0 ? c : string.CompareOrdinal(a, b); });
            for (int i = 0; i < def.WitnessTrust.Length && i < saw.Count; i++) m.Witnesses.Add(saw[i]);
            if (m.Witnesses.Count < def.Need) return;

            e.Mystery = m;
            foreach (var id in m.Witnesses) Learn(e, o, id, day);
            Learn(e, o, m.Culprit, day); Learn(e, o, m.Scapegoat, day); Learn(e, o, m.Deputy, day);
            State.Due.Add(new StarkDue { Event = e.Id, Step = "verdict", Abs = GameClock.Abs(deadline, 9 * 60) });
            sim.States[m.Culprit].Mood = "guarded";
        }

        string MysteryFill(string template, StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, string witness = null)
        {
            var m = e.Mystery;
            var def = o.Mystery;
            int index = witness == null ? -1 : m.Witnesses.IndexOf(witness);
            string piece = index >= 0 && index < def.Pieces.Count ? NovemberForever.Sim.Fill.In(def.Pieces[index], "culprit", Name(m.Culprit), "name", Name(e.Subject)) : "";
            var others = new List<string>(m.Witnesses);
            string when = NovemberForever.Sim.Fill.Weekday(sim.Clock.Weekdays[(m.DeadlineDay - 1) % sim.Clock.Weekdays.Length]);
            return Fill(template, e, kind, o, "culprit", Name(m.Culprit), "scapegoat", Name(m.Scapegoat), "deputy", Name(m.Deputy), "witness", Name(witness), "piece", piece,
                "witnesses", Names(others), "deadline", m.DeadlineDay.ToString(), "deadline_when", when, "result_day", m.ResultDay.ToString(), "told", m.ToldCount.ToString());
        }

        string ChoiceId(StarkEvent e) { return "what_you_know_" + e.Id; }

        /// <summary>Once the player holds a piece, whether they take it to the deputy is a question left open between the two of them.</summary>
        void EnsureDeputyChoice(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o)
        {
            var m = e.Mystery;
            if (g.Life == null || m == null || m.Result != "" || m.Held.Count == 0 || !sim.Defs.ContainsKey(m.Deputy)) return;
            string id = ChoiceId(e);
            foreach (var c in g.Life.Choices) if (c.Id == id) return;
            var pieces = new List<string>();
            foreach (var w in m.Held) pieces.Add(MysteryFill("{witness}: {piece}", e, kind, o, w));
            g.Life.Choices.Add(new ChoiceDef
            {
                Id = id, With = m.Deputy, About = MysteryFill(o.Mystery.ChoiceAbout, e, kind, o) + " " + string.Join(" ", pieces.ToArray()),
                OpensDay = e.Day, ByDay = m.DeadlineDay, ByTime = "08:59",
                Options = new List<OptionDef>
                {
                    new OptionDef { Id = "told", Means = MysteryFill(o.Mystery.ChoiceTold, e, kind, o) },
                    new OptionDef { Id = "nothing", Means = MysteryFill(o.Mystery.ChoiceNothing, e, kind, o) },
                },
            });
        }

        void DropDeputyChoice(StarkEvent e)
        {
            if (g.Life != null) g.Life.Choices.RemoveAll(c => c.Id == ChoiceId(e));
        }

        /// <summary>
        /// The player and the witnesses. A witness says what they saw the first time the player
        /// talks with them while they trust the player enough: the game decides that, writes the
        /// piece down for the player, and the model only gives it a voice.
        /// </summary>
        void WatchMystery(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, double now)
        {
            var m = e.Mystery;
            if (m == null || m.Result != "" || g.Life == null || g.Ending != null) return;
            var def = o.Mystery;
            int day = GameClock.DayOf(now), minute = GameClock.MinuteOf(now);
            double since = GameClock.Abs(e.Day, e.Minute);
            if (e.PlayerKnows && GoalFor(e.Id, "tell") == null)
            {
                AddGoal(e, "tell", MysteryFill(def.Title, e, kind, o), m.Deputy, "", GameClock.Abs(m.DeadlineDay, 9 * 60));
                g.Story.Tell("event", MysteryFill(def.Open, e, kind, o), true, day, minute);
            }
            for (int i = 0; i < m.Witnesses.Count; i++)
            {
                string w = m.Witnesses[i];
                if (m.Held.Contains(w) || !Around(w, now)) continue;
                var s = sim.States[w];
                if (s.LastTalkAbs <= since) continue;
                e.PlayerKnows = true;
                if (s.Trust >= def.WitnessTrust[i])
                {
                    m.Held.Add(w);
                    sim.AdjustTrust(w, 2);
                    g.Story.Tell("event", MysteryFill(def.ClueTold, e, kind, o, w), true, day, minute);
                    // New to tell: if the deputy had been told what there was, the question is open again.
                    g.Story.State.Flags.Remove(ChoiceId(e));
                    DropDeputyChoice(e);
                }
                else if (!m.Hinted.Contains(w))
                {
                    m.Hinted.Add(w);
                    if (!string.IsNullOrWhiteSpace(def.ClueKept)) g.Story.Tell("event", MysteryFill(def.ClueKept, e, kind, o, w), false, day, minute);
                }
            }
            EnsureDeputyChoice(e, kind, o);
            if (g.Story.Flag(ChoiceId(e)) == "told" && m.ToldCount < m.Held.Count)
            {
                m.ToldCount = m.Held.Count;
                sim.Adjust(m.Deputy, 2, 4, null);
                g.Story.Tell("event", MysteryFill(def.ToldDeputy, e, kind, o), false, day, minute);
            }
        }

        /// <summary>The days have run out. The deputy charges the name she has.</summary>
        void Verdict(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, double abs)
        {
            var m = e.Mystery;
            var def = o.Mystery;
            if (m == null || m.Result != "" || def == null) return;
            int day = GameClock.DayOf(abs), minute = GameClock.MinuteOf(abs);
            bool right = m.ToldCount >= def.Need;
            m.Result = right ? "right" : "wrong";
            m.ResultDay = day;
            DropDeputyChoice(e);
            string taken = right ? m.Culprit : m.Scapegoat;
            if (Around(taken, abs))
            {
                Leave(taken);
                sim.Away[taken] = new Absence { Place = def.AwayPlace, Activity = MysteryFill(def.AwayActivity, e, kind, o), Until = abs + def.AwayDays * (double)GameClock.MinutesPerDay, NoPhone = true };
            }
            foreach (var id in sim.Defs.Keys) if (Around(id, abs)) Learn(e, o, id, day);
            // The people nearest whoever was taken do not forgive the one who took them, least of all when it is the wrong one.
            foreach (var id in ByTie(taken, abs, true))
                if (Tie(id, taken) >= Def.NearAbove && id != m.Deputy)
                {
                    g.Town.Shift(id, m.Deputy, right ? -6 : -12, true);
                    if (sim.States[id].Mood == sim.Defs[id].StartMood) sim.States[id].Mood = "hurt";
                }
            var goal = GoalFor(e.Id, "tell");
            if (goal != null) goal.Status = right ? "met" : "failed";
            if (g.Life != null && g.Ending == null)
            {
                if (right)
                {
                    if (Around(m.Scapegoat, abs))
                    {
                        sim.Adjust(m.Scapegoat, 8, 12, null);
                        if (!string.IsNullOrWhiteSpace(def.RightFact)) sim.AddFact(m.Scapegoat, MysteryFill(def.RightFact, e, kind, o), "life", true, day, minute);
                    }
                    foreach (var w in m.Held) sim.Adjust(w, 2, 4, null);
                    sim.Adjust(m.Deputy, 4, 8, null);
                    // It is not free. The people who loved the one who did it know who went to the deputy.
                    foreach (var id in ByTie(m.Culprit, abs, false))
                        if (Tie(id, m.Culprit) >= Def.NearAbove)
                        {
                            sim.Adjust(id, -6, -8, null);
                            if (!string.IsNullOrWhiteSpace(def.RightGrudge)) sim.AddFact(id, MysteryFill(def.RightGrudge, e, kind, o), "life", true, day, minute);
                        }
                    g.Story.Tell("event", MysteryFill(def.Right, e, kind, o), true, day, minute);
                }
                else
                {
                    bool held = m.Held.Count > 0;
                    foreach (var w in m.Held)
                    {
                        sim.Adjust(w, -4, -8, null);
                        if (!string.IsNullOrWhiteSpace(def.WrongFact)) sim.AddFact(w, MysteryFill(def.WrongFact, e, kind, o, w), "life", true, day, minute);
                    }
                    if (held && Around(m.Culprit, abs))
                    {
                        sim.Adjust(m.Culprit, -6, -10, "guarded");
                        if (!string.IsNullOrWhiteSpace(def.CulpritKnows)) sim.AddFact(m.Culprit, MysteryFill(def.CulpritKnows, e, kind, o), "life", true, day, minute);
                        sim.SetIntent(m.Culprit, Intents.Avoid, MysteryFill(def.CulpritKnows, e, kind, o), "plan");
                    }
                    if (e.PlayerKnows) g.Story.Tell("event", MysteryFill(held && !string.IsNullOrWhiteSpace(def.WrongHeld) ? def.WrongHeld : def.Wrong, e, kind, o), true, day, minute);
                }
            }
            g.Town.Report("stark", taken, m.Deputy, null, abs, MysteryFill(right ? def.WatchRight : def.WatchWrong, e, kind, o));
        }

        /// <summary>What an unexplained death puts in one local's mind, on top of the death itself. Null to leave the usual line alone.</summary>
        string MysteryLine(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, string localId, List<string> more)
        {
            var m = e.Mystery;
            var def = o.Mystery;
            if (m == null || def == null) return null;
            string first = null;
            bool open = m.Result == "";
            if (localId == m.Culprit) first = MysteryFill(def.CulpritLine, e, kind, o);
            if (localId == m.Culprit && m.Result == "wrong" && !string.IsNullOrWhiteSpace(def.CulpritWrong)) more.Add(MysteryFill(def.CulpritWrong, e, kind, o));
            if (localId == m.Scapegoat && open) more.Add(MysteryFill(def.ScapegoatLine, e, kind, o));
            if (localId == m.Deputy && open)
            {
                more.Add(MysteryFill(def.DeputyLine, e, kind, o));
                if (m.ToldCount > 0 && !string.IsNullOrWhiteSpace(def.DeputyHas)) more.Add(MysteryFill(def.DeputyHas, e, kind, o));
            }
            int index = m.Witnesses.IndexOf(localId);
            if (index >= 0 && open)
            {
                bool given = m.Held.Contains(localId);
                bool would = g.Life != null && sim.States[localId].Trust >= def.WitnessTrust[index];
                more.Add(MysteryFill(given ? def.ClueGiven : would ? def.ClueOpen : def.ClueGuarded, e, kind, o, localId));
            }
            if (open && localId != m.Culprit && localId != m.Scapegoat && localId != m.Deputy && index < 0)
            {
                more.Add(MysteryFill(def.Talk, e, kind, o));
                if (!string.IsNullOrWhiteSpace(def.Leads) && (e.Near.Contains(localId) || Roll(e.Id, "leads." + localId) < 50)) more.Add(MysteryFill(def.Leads, e, kind, o));
            }
            if (!open && localId != m.Culprit) more.Add(MysteryFill(m.Result == "right" ? def.RightLine : def.WrongLine, e, kind, o));
            return first;
        }

        /// <summary>The funeral is over. Who came is remembered, and so is who did not.</summary>
        void Close(StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, StarkBeatDef b, double abs)
        {
            var gather = e.Gather;
            if (gather == null || gather.Closed) return;
            if (!gather.Called) Call(e, kind, o, b, abs);
            gather.Closed = true;
            double mid = GameClock.Abs(gather.Day, (gather.From + gather.To) / 2);
            foreach (var id in gather.Asked)
            {
                var w = sim.WhereIs(id, mid);
                if (w.Place == gather.Place && !w.ForPlan) gather.Came.Add(id);
                else if (Alive(e.Kin) && id != e.Kin && g.Town.Know(e.Kin, id)) gather.StayedAway.Add(id);
            }
            string kin = Alive(e.Kin) && gather.Came.Contains(e.Kin) ? e.Kin : "";
            // Standing in the same cold church does something, a little, for everyone who was there.
            for (int i = 0; i < gather.Came.Count; i++)
                for (int j = i + 1; j < gather.Came.Count; j++)
                {
                    string a = gather.Came[i], c = gather.Came[j];
                    if (!g.Town.Know(a, c)) continue;
                    g.Town.Shift(a, c, 1); g.Town.Shift(c, a, 1);
                }
            if (kin != "")
            {
                foreach (var id in gather.Came) if (id != kin) g.Town.Shift(kin, id, 3);
                foreach (var id in gather.StayedAway) g.Town.Shift(kin, id, -4, true);
            }
            // And the player.
            var attend = GoalFor(e.Id, "attend");
            if (attend != null && attend.Status == "open") attend.Status = gather.PlayerCame ? "met" : "failed";
            string notes = Alive(e.Kin) ? e.Kin : gather.Came.Count > 0 ? gather.Came[0] : "";
            if (g.Life != null && g.Ending == null && notes != "")
            {
                if (gather.PlayerCame)
                {
                    sim.Adjust(notes, 4, 6, null);
                    if (!string.IsNullOrWhiteSpace(b.PlayerCame)) sim.AddFact(notes, Fill(b.PlayerCame, e, kind, o), "life", true, gather.Day, gather.To);
                    foreach (var id in gather.Came) if (id != notes && sim.States[id].Warmth >= 50) sim.Adjust(id, 1, 1, null);
                }
                else if (e.PlayerKnows && (PlayerClose(e.Subject) || sim.States[notes].Warmth >= 60))
                {
                    sim.Adjust(notes, -3, -4, null);
                    if (!string.IsNullOrWhiteSpace(b.PlayerMissed)) sim.AddFact(notes, Fill(b.PlayerMissed, e, kind, o), "life", true, gather.Day, gather.To);
                }
            }
            g.Town.Report("stark", e.Subject, kin == "" ? null : kin, gather.Place, abs, Fill(b.Watch, e, kind, o, "count", gather.Came.Count.ToString()));
        }

        // ---- The prompt ----

        /// <summary>
        /// What a local knows of what has happened, in lines written to them, newest first: the
        /// event as someone at their distance from it would put it, then anything they did, were
        /// blamed for, or mean to go to. This is all the model ever sees of a stark event.
        /// </summary>
        public List<string> LinesFor(string localId)
        {
            var lines = new List<string>();
            if (!Enabled || !sim.Defs.ContainsKey(localId ?? "") || sim.IsDead(localId)) return lines;
            int today = sim.Clock.Day;
            for (int i = State.Events.Count - 1; i >= 0 && lines.Count < MaxLines; i--)
            {
                var e = State.Events[i];
                StarkKindDef kind;
                var o = OutcomeOf(e, out kind);
                if (o == null) continue;
                bool pending = (e.Gather != null && !e.Gather.Closed) || (e.Mystery != null && (e.Mystery.Result == "" || today - e.Mystery.ResultDay <= kind.TalkDays));
                if (!Live(e, kind, today) && !pending) continue;
                bool self = e.Subject == localId || (o.Shared && e.Household.Contains(localId));
                if (!self && !e.Knows.ContainsKey(localId)) continue;
                string text;
                if (self) text = o.Self;
                else if (e.Subject == "") text = o.Town;
                else if (e.Near.Contains(localId) || e.Kin == localId) text = First(o.Near, o.Far, o.Town);
                else if (g.Town.Know(localId, e.Subject)) text = First(o.Far, o.Town, o.Near);
                else text = First(o.Town, o.Far, o.Near);
                if (string.IsNullOrWhiteSpace(text)) continue;
                var more = new List<string>();
                string instead = MysteryLine(e, kind, o, localId, more);
                lines.Add(instead ?? Fill(text, e, kind, o));
                lines.AddRange(more);

                if (e.BackDay > 0 && e.Subject != localId && !string.IsNullOrWhiteSpace(o.BackLine) && e.Subject != "") lines.Add(Fill(o.BackLine, e, kind, o));
                if (e.Blamed != "" && e.BlameBeat >= 0 && e.BlameBeat < o.After.Count)
                {
                    var b = o.After[e.BlameBeat];
                    if (e.Blamers.Contains(localId)) lines.Add(Fill(b.Blames, e, kind, o, "blamed", Name(e.Blamed)));
                    else if (e.Blamed == localId) lines.Add(Fill(b.Blamed, e, kind, o, "blamer", Names(e.Blamers)));
                }
                foreach (var entry in e.Brought)
                {
                    int colon = entry.IndexOf(':'), arrow = entry.IndexOf('>');
                    int beat;
                    if (colon < 0 || arrow < colon || !int.TryParse(entry.Substring(0, colon), out beat) || beat < 0 || beat >= o.After.Count) continue;
                    string from = entry.Substring(colon + 1, arrow - colon - 1), to = entry.Substring(arrow + 1);
                    if (from == localId) lines.Add(Fill(o.After[beat].Did, e, kind, o, "from", Name(from), "to", Name(to)));
                    else if (to == localId) lines.Add(Fill(o.After[beat].Got, e, kind, o, "from", Name(from), "to", Name(to)));
                }
                if (e.Gather != null && e.Gather.Beat < o.After.Count)
                {
                    var b = o.After[e.Gather.Beat];
                    var gather = e.Gather;
                    if (!gather.Closed) { if (gather.Asked.Contains(localId) || (!gather.Called && (e.Near.Contains(localId) || e.Kin == localId))) lines.Add(Fill(b.Going, e, kind, o)); }
                    else if (gather.Came.Contains(localId))
                    {
                        lines.Add(Fill(b.Came, e, kind, o));
                        if (localId == e.Kin && gather.StayedAway.Count > 0 && !string.IsNullOrWhiteSpace(b.Missed)) lines.Add(Fill(b.Missed, e, kind, o, "missed", Names(gather.StayedAway)));
                    }
                    else if (gather.StayedAway.Contains(localId) && !string.IsNullOrWhiteSpace(b.StayedAway)) lines.Add(Fill(b.StayedAway, e, kind, o));
                }
            }
            if (lines.Count > MaxLines) lines.RemoveRange(MaxLines, lines.Count - MaxLines);
            return lines;
        }

        static string First(params string[] options)
        {
            foreach (var s in options) if (!string.IsNullOrWhiteSpace(s)) return s;
            return null;
        }

        string Names(List<string> ids)
        {
            var names = new List<string>();
            foreach (var id in ids) names.Add(Name(id));
            if (names.Count <= 1) return names.Count == 0 ? "" : names[0];
            return string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
        }

        string Fill(string template, StarkEvent e, StarkKindDef kind, StarkOutcomeDef o, params string[] pairs)
        {
            if (string.IsNullOrEmpty(template)) return "";
            string s = NovemberForever.Sim.Fill.In(template, pairs);
            LocalDef subject;
            sim.Defs.TryGetValue(e.Subject ?? "", out subject);
            string place = !string.IsNullOrEmpty(kind.PlaceName) ? kind.PlaceName : string.IsNullOrEmpty(e.Place) ? "" : sim.PlaceName(e.Place);
            string when = "", gatherDay = "";
            if (e.Gather != null)
            {
                when = NovemberForever.Sim.Fill.Weekday(sim.Clock.Weekdays[(e.Gather.Day - 1) % sim.Clock.Weekdays.Length]) + " at " + TimeUtil.FormatHm(e.Gather.From);
                gatherDay = e.Gather.Day.ToString();
                // Inside a funeral's own lines, the place is where the funeral is.
                if (template.Contains("{when}") || template.Contains("{count}") || template.Contains("{gather_day}")) place = sim.PlaceName(e.Gather.Place);
            }
            return NovemberForever.Sim.Fill.In(s,
                "name", subject == null ? "" : subject.Name,
                "full", subject == null ? "" : subject.FullName ?? subject.Name,
                "place", place,
                "day", e.Day.ToString(),
                "back_day", e.BackDay.ToString(),
                "host", Name(e.Host),
                "host_place", string.IsNullOrEmpty(e.HostPlace) ? "a friend's" : sim.PlaceName(e.HostPlace),
                "when", when,
                "gather_day", gatherDay,
                "title", e.Gather != null && e.Gather.Beat < o.After.Count ? o.After[e.Gather.Beat].Title : "",
                "player", sim.Player == null ? "" : sim.Player.Name,
                "town", sim.World.TownName);
        }

        // ---- What is left to see ----

        /// <summary>
        /// Everything stark events have left in the town at this moment: worked out from the events
        /// and the file each time, so nothing extra is saved and a mark cannot outlive its reason.
        /// </summary>
        public List<StarkMark> Marks() { return Marks(sim.Clock.AbsMinute); }

        public List<StarkMark> Marks(double now)
        {
            var list = new List<StarkMark>();
            if (!Enabled) return list;
            foreach (var e in State.Events)
            {
                StarkKindDef kind;
                var o = OutcomeOf(e, out kind);
                if (o == null) continue;
                double at = GameClock.Abs(e.Day, e.Minute);
                foreach (var m in o.Marks)
                {
                    double from = at + m.AfterDays * (double)GameClock.MinutesPerDay, until;
                    string place;
                    if (m.Until == "gather" || m.At == "gather")
                    {
                        if (e.Gather == null || !e.Gather.Called) continue;
                        if (m.Until == "gather") until = GameClock.Abs(e.Gather.Day + 1, 0);
                        else until = from + m.Days * (double)GameClock.MinutesPerDay;
                    }
                    else if (m.Until == "back" || m.Until == "flags")
                    {
                        // Over the moment they are back, or the power is: BackDay is set, or the flags' hour has passed.
                        if (e.Until < 0 || (m.Until == "back" && e.BackDay > 0)) continue;
                        until = e.Until;
                    }
                    else until = from + m.Days * (double)GameClock.MinutesPerDay;
                    if (now < from || now >= until) continue;

                    if (m.At == "town") place = "";
                    else if (m.At == "gather") place = e.Gather.Place;
                    else if (m.At == "home") { LocalDef d; place = sim.Defs.TryGetValue(e.Subject ?? "", out d) ? d.Home ?? "" : ""; if (place == "") continue; }
                    else { place = e.Place ?? ""; if (place == "") continue; }
                    list.Add(new StarkMark { Event = e.Id, Mark = m.Id, Prop = m.Prop, Place = place, Until = until, Seen = Fill(m.Seen, e, kind, o) });
                }
            }
            return list;
        }

        /// <summary>The power is out across the town: no lamps, no lit windows.</summary>
        public bool PowerOut(double now) { return Marks(now).Exists(m => m.Prop == "power_out"); }

        /// <summary>The first time the player stands where something was left, they are told what they are looking at.</summary>
        void WatchMarks(double now)
        {
            if (string.IsNullOrEmpty(g.PlayerPlace)) return;
            foreach (var m in Marks(now))
            {
                if (m.Place != g.PlayerPlace || string.IsNullOrWhiteSpace(m.Seen)) continue;
                var e = Event(m.Event);
                if (e == null || e.SeenMarks.Contains(m.Mark)) continue;
                e.SeenMarks.Add(m.Mark);
                // Somebody who watched it happen does not need the boards described to them the same hour.
                if (e.PlayerSaw && now - GameClock.Abs(e.Day, e.Minute) < 120) continue;
                g.Story.Tell("event", m.Seen, true, GameClock.DayOf(now), GameClock.MinuteOf(now));
            }
        }

        // ---- Save and load ----

        /// <summary>After a save is read: who is dead, who is away, who is out of work and who is burned out are put back as the events say.</summary>
        public void Restore(StarkState saved)
        {
            bool fresh = saved == null;
            State = saved ?? new StarkState();
            if (State.Events == null) State.Events = new List<StarkEvent>();
            if (State.Due == null) State.Due = new List<StarkDue>();
            if (State.Dead == null) State.Dead = new Dictionary<string, int>();
            if (State.Goals == null) State.Goals = new List<StarkGoal>();
            foreach (var e in State.Events) if (e.SeenMarks == null) e.SeenMarks = new List<string>();
            // A save from before this existed picks up from today: nothing is made to have happened in the past.
            if (fresh) { State.ResolvedDay = sim.Clock.Day; State.UpkeepDay = sim.Clock.Day; }
            sim.Away.Clear(); sim.OutOfWork.Clear(); sim.Displaced.Clear();
            foreach (var kv in State.Dead)
                if (sim.Defs.ContainsKey(kv.Key)) sim.Away[kv.Key] = new Absence { Dead = true, Place = Def.DeadPlace, Activity = "dead", NoPhone = true };
            foreach (var e in State.Events)
            {
                if (e.Knows == null) e.Knows = new Dictionary<string, int>();
                if (e.Near == null) e.Near = new List<string>();
                if (e.Household == null) e.Household = new List<string>();
                if (e.Blamers == null) e.Blamers = new List<string>();
                if (e.Brought == null) e.Brought = new List<string>();
                StarkKindDef kind;
                var o = OutcomeOf(e, out kind);
                var m = e.Mystery;
                if (o != null && o.Mystery != null && m != null)
                {
                    if (m.Witnesses == null) m.Witnesses = new List<string>();
                    if (m.Held == null) m.Held = new List<string>();
                    if (m.Hinted == null) m.Hinted = new List<string>();
                    string taken = m.Result == "right" ? m.Culprit : m.Result == "wrong" ? m.Scapegoat : "";
                    if (taken != "" && sim.Defs.ContainsKey(taken) && !sim.IsDead(taken))
                        sim.Away[taken] = new Absence { Place = o.Mystery.AwayPlace, Activity = MysteryFill(o.Mystery.AwayActivity, e, kind, o), Until = GameClock.Abs(m.ResultDay, 9 * 60) + o.Mystery.AwayDays * (double)GameClock.MinutesPerDay, NoPhone = true };
                    EnsureDeputyChoice(e, kind, o);
                }
                if (o == null || e.BackDay > 0 || e.Until < 0 || !sim.Defs.ContainsKey(e.Subject ?? "") || sim.IsDead(e.Subject)) continue;
                if (!string.IsNullOrEmpty(o.Away)) sim.Away[e.Subject] = new Absence { Place = o.Away, Activity = o.AwayActivity, Until = e.Until, NoPhone = o.NoPhone };
                else if (o.IdleDays != null) sim.OutOfWork[e.Subject] = new Staying { Activity = o.IdleActivity, Until = e.Until };
                else if (o.Displaced && e.Host != "")
                    foreach (var id in new List<string>(e.Household) { e.Subject })
                        if (sim.Defs.ContainsKey(id)) sim.Displaced[id] = new Staying { Place = e.HostPlace, Activity = o.DisplacedWhy, Until = e.Until };
            }
        }
    }
}
