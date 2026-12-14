using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- A playable life: read from Data/lives/<id>.json, never changed at runtime. ----

    /// <summary>
    /// One hand-written life the player wakes up in. It names the local being played, and holds
    /// everything Day 1 seeding needs: money, the job, what is owed, phone threads, the things in
    /// the flat, and the story calendar of fixed events and open choices.
    /// </summary>
    public class LifeDef
    {
        public string Id;
        /// <summary>The local this life plays. That local is taken out of the town while it is played.</summary>
        public string Local;
        public string Name;
        public int Age;
        public string Pronouns = "they/them";
        public string Home;
        public string About = "";
        /// <summary>How the player character talks. Shapes the suggested replies so the player speaks in character.</summary>
        public string Voice = "";
        /// <summary>Someone the locals' files mention who is not in town in this life. Their out-loud lines are skipped.</summary>
        public string Absent = "";

        public int StartDay = 1;
        public string StartTime = "07:00";
        public string WakeTime = "07:00";
        /// <summary>Where the player stands when the life starts. Left out, it is the home.</summary>
        public string StartPlace;

        /// <summary>Dollars in hand on the first morning, cash and bank together.</summary>
        public double Money;
        /// <summary>
        /// The job held now. It starts as the one written in the life file, and it is the one part
        /// of a life that changes in play: Employment swaps it when another job is taken, and
        /// keeps the first so it can be gone back to. Null for a life with no work.
        /// </summary>
        public JobDef Job;
        public List<DueDef> Owed = new List<DueDef>();
        public List<string> Contacts = new List<string>();
        public List<ThreadSeed> Threads = new List<ThreadSeed>();
        public List<TextDef> Texts = new List<TextDef>();
        public List<ChoiceDef> Choices = new List<ChoiceDef>();
        public List<EventDef> Calendar = new List<EventDef>();
        public List<ThingDef> Things = new List<ThingDef>();
        public List<AppointmentDef> Appointments = new List<AppointmentDef>();
        /// <summary>Locals' own story beats ("deb.slip") that this life's calendar plays instead, because they are about the played character.</summary>
        public List<string> Replaces = new List<string>();
        /// <summary>One dry line in the character's head the first time they see a local, by local id.</summary>
        public Dictionary<string, string> InnerVoice = new Dictionary<string, string>();
        /// <summary>The first things to do in this life, in order, each said more plainly the longer it is left. See Onboarding.</summary>
        public List<StepDef> Guide = new List<StepDef>();
    }

    public class JobDef
    {
        public string Title = "";
        public string Place;
        /// <summary>The local who notices lateness and missed shifts.</summary>
        public string Boss;
        /// <summary>Weekdays worked, as the clock names them: "Mon", "Tue" and so on.</summary>
        public List<string> Days = new List<string>();
        public string From = "09:00";
        public string To = "17:00";
        /// <summary>Dollars per hour after tax.</summary>
        public double NetHourly;
        public string Payday = "Fri";
        public string PayTime = "14:00";
        /// <summary>How many minutes after the start still counts as on time.</summary>
        public int Grace = 10;
        /// <summary>One-off changes to a single day's shift.</summary>
        public List<ShiftChange> Changes = new List<ShiftChange>();
        /// <summary>The file under Data/shiftwork that says what the shift is made of when it is worked by hand. Left out, a shift is only time.</summary>
        public string ShiftWork;
    }

    public class ShiftChange
    {
        public int Day;
        public string From;
        public string To;
        public bool Off;
        public List<string> If;
    }

    /// <summary>Money someone is waiting for, with a day it is wanted by.</summary>
    public class DueDef
    {
        public string Id;
        /// <summary>The local it is owed to, or empty for a company.</summary>
        public string To = "";
        public string Label;
        public double Amount;
        public int Day;
        public string Time = "20:00";
        /// <summary>It can only be handed over with the person there.</summary>
        public bool InPerson;
        /// <summary>The debt only exists while these hold.</summary>
        public List<string> If;
        /// <summary>Other dates it is wanted by, when their conditions hold. The first that holds wins.</summary>
        public List<DueMove> Moved = new List<DueMove>();
        public List<EffectDef> OnPaid = new List<EffectDef>();
        public List<EffectDef> OnMissed = new List<EffectDef>();
    }

    public class DueMove
    {
        public List<string> If;
        public int Day;
        public string Time = "20:00";
    }

    public class ThreadSeed
    {
        public string With;
        public List<SeedMessage> Messages = new List<SeedMessage>();
        /// <summary>How many of the last messages have not been read yet.</summary>
        public int Unread;
        /// <summary>Ready-made answers in the character's voice, offered until the thread moves on.</summary>
        public List<string> Replies = new List<string>();
    }

    public class SeedMessage
    {
        /// <summary>"them" or "me".</summary>
        public string From = "them";
        public string Text;
        /// <summary>Shown beside it, such as "Sun 21:40".</summary>
        public string When = "";
    }

    /// <summary>A text that arrives on its day whatever the player does.</summary>
    public class TextDef
    {
        public string Id;
        public int Day;
        public string Time;
        public string From;
        public string Text;
        public List<string> If;
        public List<string> Replies = new List<string>();
    }

    /// <summary>
    /// Something left open between the player and a local, such as "Thursday, yes or no". The
    /// model says when a conversation or a text has settled it, and the game checks the answer
    /// is one of the options before anything changes.
    /// </summary>
    public class ChoiceDef
    {
        public string Id;
        public string With;
        /// <summary>What is open, written to the local: the model reads this.</summary>
        public string About;
        public int OpensDay = 1;
        public string OpensTime = "00:00";
        public int ByDay;
        public string ByTime = "23:59";
        public List<string> If;
        public List<OptionDef> Options = new List<OptionDef>();
        /// <summary>The option taken when the deadline passes with nothing said.</summary>
        public string Default;
    }

    public class OptionDef
    {
        public string Id;
        /// <summary>What the player would have to say or do for this to be the answer.</summary>
        public string Means;
        public List<EffectDef> Effects = new List<EffectDef>();
    }

    /// <summary>One fixed thing on the calendar. It happens at its time whether or not the player is ready.</summary>
    public class EventDef
    {
        public string Id;
        public int Day;
        public string Time;
        public string Title = "";
        /// <summary>What the player is told when it happens. Empty for something they do not witness.</summary>
        public string Note = "";
        public List<string> If;
        /// <summary>Places the player has to be for IfThere; anywhere else gets IfNotThere.</summary>
        public List<string> At;
        public List<EffectDef> Effects = new List<EffectDef>();
        public List<EffectDef> IfThere = new List<EffectDef>();
        public List<EffectDef> IfNotThere = new List<EffectDef>();
        /// <summary>Pulls the player out of a wait or a shift when it happens.</summary>
        public bool Interrupt = true;
    }

    /// <summary>The one way anything in a life file changes the game. Every part is optional.</summary>
    public class EffectDef
    {
        public List<string> If;
        public string Local;
        public int Warmth;
        public int Trust;
        public string Mood;
        /// <summary>Something the local now remembers.</summary>
        public string Fact;
        public Dictionary<string, string> Set;
        /// <summary>Dollars in (positive) or out (negative).</summary>
        public double Money;
        public string MoneyNote;
        public TextDef Text;
        /// <summary>A line told to the player.</summary>
        public string Note;
        /// <summary>Puts a local somewhere for a stretch of one day.</summary>
        public AppointmentDef Appointment;
    }

    /// <summary>A local being somewhere they would not normally be, for part of one day.</summary>
    public class AppointmentDef
    {
        public string Local;
        public int Day;
        public string From;
        public string To;
        public string Place;
        public string Activity;
        public List<string> Happening;
    }

    /// <summary>An object in the flat. Looking at it gives one line of inner voice; some can be acted on.</summary>
    public class ThingDef
    {
        public string Id;
        public string Name;
        public string Place;
        /// <summary>The character's own thought on looking at it.</summary>
        public string Look;
        public List<string> If;
        public List<ThingAction> Actions = new List<ThingAction>();
    }

    public class ThingAction
    {
        public string Id;
        public string Label;
        public List<string> If;
        public List<EffectDef> Effects = new List<EffectDef>();
    }

    // ---- State: changes during play and is saved. ----

    public class JournalEntry
    {
        public int Day;
        public int Minute;
        /// <summary>"event", "text", "money", "work" or "thought".</summary>
        public string Kind = "event";
        public string Text;
        public bool Interrupt;
    }

    public class StoryState
    {
        public Dictionary<string, string> Flags = new Dictionary<string, string>();
        /// <summary>Ids of calendar events, scheduled texts and local beats that have happened.</summary>
        public List<string> Fired = new List<string>();
        /// <summary>What the player has been told, oldest first. The interface shows the new ones.</summary>
        public List<JournalEntry> Journal = new List<JournalEntry>();
        public int JournalTotal;
    }

    public class LedgerEntry
    {
        public int Day;
        public int Minute;
        public long Cents;
        public string Note;
    }

    public class DueState
    {
        public string Id;
        public long PaidCents;
        /// <summary>"open", "late" or "paid".</summary>
        public string Status = "open";
    }

    public class ShiftState
    {
        public int Day;
        public int InMinute = -1;
        public int OutMinute = -1;
        /// <summary>"", "working", "worked", "late", "left_early" or "missed".</summary>
        public string Status = "";

        // The shift worked by hand. Orders are dropped once the shift is over; the counts stay.
        public List<TicketState> Tickets = new List<TicketState>();
        public List<ChoreState> Chores = new List<ChoreState>();
        /// <summary>Orders that went out, by the player's hand or unseen.</summary>
        public int Served;
        /// <summary>Orders the player plated themselves.</summary>
        public int ByHand;
        public int Late;
        /// <summary>Orders left so long the boss did them.</summary>
        public int Covered;
        public int Burnt;
        /// <summary>The boss has said something about this shift.</summary>
        public bool Noticed;
    }

    public class EconomyState
    {
        public long Cents;
        public List<LedgerEntry> Ledger = new List<LedgerEntry>();
        public List<DueState> Dues = new List<DueState>();
        public List<ShiftState> Shifts = new List<ShiftState>();
        /// <summary>Minutes worked since the last payday.</summary>
        public int UnpaidMinutes;
        public int ShiftsResolvedThrough;
        public int PaidThroughDay;
    }

    public class PhoneMessage
    {
        public int Day;
        public int Minute;
        public bool FromPlayer;
        public string Text;
        public bool Read;
        /// <summary>For messages from before the game started: what to show instead of a time.</summary>
        public string When;
    }

    public class PhoneThread
    {
        public string With;
        public List<PhoneMessage> Messages = new List<PhoneMessage>();
        public List<string> Suggestions = new List<string>();
        /// <summary>How many messages have already been folded into the local's memory.</summary>
        public int Remembered;
    }

    public class PendingText
    {
        public string With;
        public double DeliverAbs;
        public string Text;
        public List<string> Suggestions = new List<string>();
        /// <summary>A text they decided to send first, not an answer. Dropped if the two meet before it arrives.</summary>
        public bool ReachOut;
    }

    public class PhoneState
    {
        public List<PhoneThread> Threads = new List<PhoneThread>();
        public List<PendingText> Pending = new List<PendingText>();
    }

    public static class Money
    {
        public static long Cents(double dollars) { return (long)Math.Round(dollars * 100.0); }

        public static string Format(long cents)
        {
            bool negative = cents < 0;
            if (negative) cents = -cents;
            string s = "$" + (cents / 100) + "." + (cents % 100).ToString("00");
            return negative ? "-" + s : s;
        }
    }

    /// <summary>Conditions on story flags: "flag", "!flag", "flag=value", "flag!=value". All must hold.</summary>
    public static class Conditions
    {
        public static bool Hold(List<string> conditions, Dictionary<string, string> flags)
        {
            if (conditions == null) return true;
            foreach (var c in conditions) if (!Holds(c, flags)) return false;
            return true;
        }

        public static bool Holds(string condition, Dictionary<string, string> flags)
        {
            if (string.IsNullOrWhiteSpace(condition)) return true;
            string c = condition.Trim();
            string value;
            int ne = c.IndexOf("!=", StringComparison.Ordinal);
            if (ne > 0) return !(flags.TryGetValue(c.Substring(0, ne).Trim(), out value) && value == c.Substring(ne + 2).Trim());
            int eq = c.IndexOf('=');
            if (eq > 0) return flags.TryGetValue(c.Substring(0, eq).Trim(), out value) && value == c.Substring(eq + 1).Trim();
            if (c[0] == '!') return !flags.ContainsKey(c.Substring(1).Trim());
            return flags.ContainsKey(c);
        }
    }
}
