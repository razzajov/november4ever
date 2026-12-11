using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovemberForever.Sim
{
    /// <summary>
    /// What a local means to do about the player because of something they thought: go and find
    /// them, keep away from them, or text them later. Saved with the local. The model proposes it
    /// (the "after" tag on a line, or an overheard reaction); ResidentSim.SetIntent decides.
    /// </summary>
    public class Intent
    {
        /// <summary>One of Intents.Kinds.</summary>
        public string Kind = Intents.None;
        /// <summary>Their own private thought behind it, in their words.</summary>
        public string Reason = "";
        /// <summary>What set it: "talk", "text", "overheard", "plan".</summary>
        public string Source = "";
        public double SetAbs = -1;
        public double UntilAbs = -1;
    }

    public static class Intents
    {
        public const string None = "none", Seek = "seek", Avoid = "avoid", Text = "text";
        public static readonly string[] Kinds = { None, Seek, Avoid, Text };

        /// <summary>How long each lasts once set, in game hours. A text lasts until it is sent.</summary>
        public const double SeekHours = 10, AvoidHours = 18, TextHours = 8;
        /// <summary>Below this warmth they will not go looking for the player, or text them first.</summary>
        public const int SeekLeastWarmth = 30, TextLeastWarmth = 25;
        /// <summary>At or above this warmth they are too fond to keep away, unless they are hurt or angry.</summary>
        public const int AvoidMostWarmth = 70;
        /// <summary>Warmth bands for how they carry themselves when no intent is set.</summary>
        public const int ColdBelow = 25, WarmFrom = 65;
        /// <summary>They do not walk over again this soon after talking, in game minutes.</summary>
        public const double SeekAfterTalkMinutes = 20;
        /// <summary>A reach-out text is sent this long after the conversation, in game minutes, give or take.</summary>
        public const int ReachOutSoonest = 40, ReachOutLatest = 150;
        /// <summary>Someone keeping away takes this much longer to answer a text, in game minutes.</summary>
        public const int AvoidTextDelay = 90;
    }

    public sealed partial class ResidentSim
    {
        /// <summary>The intent that still holds, or null.</summary>
        public Intent ActiveIntent(string localId)
        {
            LocalState s;
            if (!States.TryGetValue(localId ?? "", out s) || s.Intent == null || s.Intent.Kind == Intents.None) return null;
            if (s.Intent.UntilAbs >= 0 && Clock.AbsMinute > s.Intent.UntilAbs) return null;
            return s.Intent;
        }

        /// <summary>
        /// A local means to do something about the player. Returns null when accepted, or why not in
        /// plain words. kind is one of Intents.Kinds; "none" clears it. source is a short tag such as
        /// "talk", "text", "overheard" or "plan". The latest accepted intent replaces the one before.
        /// </summary>
        public string SetIntent(string localId, string kind, string reason, string source)
        {
            LocalState s;
            if (localId == null || !States.TryGetValue(localId, out s)) return "there is no local '" + localId + "'";
            kind = (kind ?? "").Trim().ToLowerInvariant();
            if (!Tags.Has(Intents.Kinds, kind)) return "'" + kind + "' is not something they can mean to do";
            if (kind == Intents.None) { s.Intent = new Intent(); return null; }

            string name = Player.Name;
            bool sore = s.Mood == "hurt" || s.Mood == "irritated";
            if (kind == Intents.Seek && s.Warmth < Intents.SeekLeastWarmth) return "they do not like " + name + " enough to go looking for them";
            if (kind == Intents.Text && s.Warmth < Intents.TextLeastWarmth) return "they would not text someone they dislike";
            if (kind == Intents.Avoid && s.Warmth >= Intents.AvoidMostWarmth && !sore) return "they are too fond of " + name + " to keep away over this";

            double hours = kind == Intents.Seek ? Intents.SeekHours : kind == Intents.Avoid ? Intents.AvoidHours : Intents.TextHours;
            s.Intent = new Intent
            {
                Kind = kind,
                Reason = Clip((reason ?? "").Replace("\n", " "), 200),
                Source = Clip(source ?? "", 20),
                SetAbs = Clock.AbsMinute,
                UntilAbs = Clock.AbsMinute + hours * 60,
            };
            return null;
        }

        /// <summary>
        /// How they carry themselves toward the player right now: "seek", "avoid", "cold", "warm" or
        /// "neutral". The world reads this for who comes over, who looks up, and who keeps away.
        /// </summary>
        public string Stance(string localId)
        {
            LocalState s;
            if (!States.TryGetValue(localId ?? "", out s)) return "neutral";
            var intent = ActiveIntent(localId);
            if (intent != null && intent.Kind == Intents.Avoid) return "avoid";
            if (intent != null && intent.Kind == Intents.Seek) return "seek";
            if (s.Warmth < Intents.ColdBelow) return "cold";
            if (s.Warmth >= Intents.WarmFrom) return "warm";
            return "neutral";
        }

        /// <summary>
        /// Whether they would walk over to the player now, if they could see them. Not while working,
        /// asleep, waiting on a plan, or just after talking, and once a day at most.
        /// </summary>
        public bool WantsToApproach(string localId)
        {
            if (Stance(localId) != "seek") return false;
            var s = States[localId];
            if (s.SoughtDay == Clock.Day) return false;
            if (s.LastTalkAbs >= 0 && Clock.AbsMinute - s.LastTalkAbs < Intents.SeekAfterTalkMinutes) return false;
            if (IsAsleep(localId, Clock.AbsMinute)) return false;
            var where = WhereIs(localId);
            if (where.Fixed || where.ForPlan) return false;
            string what;
            return MinutesToObligation(localId, out what) != 0;
        }

        /// <summary>They have set off toward the player. Counts as their one walk-over for the day.</summary>
        public void Approached(string localId)
        {
            LocalState s;
            if (States.TryGetValue(localId ?? "", out s)) s.SoughtDay = Clock.Day;
        }

        /// <summary>
        /// The player has stayed near someone who is keeping away from them. If they are only passing
        /// time where they are, they go home until their next part of the day. Returns true when they
        /// leave. Never off a shift, a plan, or their own home, and once a day at most.
        /// </summary>
        public bool StepAwayFromPlayer(string localId)
        {
            if (Stance(localId) != "avoid") return false;
            var def = Defs[localId];
            var s = States[localId];
            if (s.LeftDay == Clock.Day) return false;
            var where = WhereIs(localId);
            if (where.Fixed || where.ForPlan || where.Place == def.Home || World.Place(def.Home ?? "") == null) return false;
            if (IsAsleep(localId, Clock.AbsMinute)) return false;

            int now = GameClock.MinuteOf(Clock.AbsMinute);
            int until = Math.Min(now + 120, GameClock.MinutesPerDay - 1);
            var block = BlockAt(def, now);
            if (block != null)
            {
                int end = TimeUtil.ParseHm(block.To);
                if (end > now) until = end;
            }
            if (until - now < 10) return false;
            AddAppointment(new AppointmentDef
            {
                Local = localId, Day = Clock.Day, From = TimeUtil.FormatHm(now), To = TimeUtil.FormatHm(until),
                Place = def.Home, Activity = "went home early, out of " + Player.Name + "'s way",
            });
            s.LeftDay = Clock.Day;
            Note(def.Name + " leaves when you come in.");
            return true;
        }
    }

    public sealed partial class ConversationEngine
    {
        /// <summary>The latest "after" from this conversation and the thought behind it. Applied when it ends.</summary>
        string afterKind, afterWhy;
        /// <summary>Set by BeginSought for the next Begin: the local came over on purpose.</summary>
        bool soughtNext;

        /// <summary>The local walked over to the player on purpose. They speak first, about what was on their mind.</summary>
        public Task<Reply> BeginSought(string localId, CancellationToken cancel = default(CancellationToken))
        {
            soughtNext = true;
            try { return Begin(localId, cancel); }
            finally { soughtNext = false; }
        }

        /// <summary>The opener for a local who came over on purpose, or null for the usual one.</summary>
        string SoughtOpener(string localId)
        {
            if (!soughtNext) return null;
            var intent = sim.ActiveIntent(localId);
            sim.SetIntent(localId, Intents.None, null, null);   // Going over to them is the seeking done.
            string reason = intent != null && intent.Kind == Intents.Seek && intent.Reason.Length > 0 ? intent.Reason : "you wanted to talk to them";
            return PromptTemplates.Fill(Templates.Wording.OpenerSought, BaseValues(sim.Defs[localId]), "reason", reason);
        }

        /// <summary>The line in the prompt about what they have been meaning to do, or "".</summary>
        string IntentLine(string localId)
        {
            var intent = sim.ActiveIntent(localId);
            if (intent == null) return "";
            var w = Templates.Wording;
            string template = intent.Kind == Intents.Avoid ? w.IntentAvoid : intent.Kind == Intents.Seek ? w.IntentSeek : intent.Kind == Intents.Text ? w.IntentText : null;
            if (string.IsNullOrEmpty(template)) return "";
            string reason = intent.Reason.Length > 0 ? intent.Reason : "you would rather not say";
            return PromptTemplates.Fill(template, BaseValues(sim.Defs[localId]), "reason", reason) + "\n";
        }

        /// <summary>Reads the optional "after" tag. Checked for shape only here; SetIntent decides when it is applied.</summary>
        static void ParseAfter(Newtonsoft.Json.Linq.JObject o, Reply reply)
        {
            var token = o["after"];
            if (token == null || token.Type == Newtonsoft.Json.Linq.JTokenType.Null) return;
            string kind = token.Type == Newtonsoft.Json.Linq.JTokenType.String ? ((string)token).Trim().ToLowerInvariant() : null;
            if (kind == "seek_out") kind = Intents.Seek;
            if (kind == "text_later") kind = Intents.Text;
            if (kind == null || !Tags.Has(Intents.Kinds, kind)) { reply.Notes.Add("after '" + token + "' is not something they can mean to do, so it was ignored."); return; }
            reply.After = kind;
        }

        /// <summary>A line came back with an "after": keep the newest, to act on when the conversation ends.</summary>
        void NoteAfter(Reply reply)
        {
            if (reply.Failed || reply.After == null) return;
            afterKind = reply.After;
            afterWhy = reply.Think ?? "";
        }

        /// <summary>
        /// The conversation is over: whatever they last meant to do about the player starts now.
        /// A text is written at once and arrives later, the way answers to texts do.
        /// </summary>
        async Task ActOnAfter(string localId, List<string> notes, CancellationToken cancel)
        {
            string kind = afterKind, why = afterWhy;
            afterKind = afterWhy = null;
            if (kind == null) return;
            string refused = sim.SetIntent(localId, kind, why, "talk");
            if (refused != null) { notes.Add("after " + kind + " not taken up: " + refused + "."); return; }
            if (kind != Intents.Text) { notes.Add("after: " + kind + " (" + why + ")."); return; }
            if (Game == null || !Game.Phone.CanText(localId))
            {
                sim.SetIntent(localId, Intents.None, null, null);
                notes.Add("after text dropped: " + sim.Player.Name + " does not have their number.");
                return;
            }
            var sent = await ReachOut(localId, why, cancel).ConfigureAwait(true);
            notes.Add(sent != null && !sent.Failed ? "after: text, written now to arrive later (" + why + ")." : "after: text, but writing it failed, so none will come.");
        }

        /// <summary>
        /// The local texts the player first, about what was on their mind. Written now and queued to
        /// arrive a while later, when they are awake. Cancelled if the two meet or the player texts first.
        /// </summary>
        public async Task<Reply> ReachOut(string localId, string why, CancellationToken cancel = default(CancellationToken))
        {
            if (Game == null || !Game.Phone.CanText(localId)) return null;
            double at = ReachOutTime(localId);
            var thread = Game.Phone.Thread(localId) ?? new PhoneThread { With = localId };
            var reply = await Text(localId, thread, at, cancel, string.IsNullOrEmpty(why) ? "you wanted to check in" : why).ConfigureAwait(true);
            if (reply == null || reply.Failed) { sim.SetIntent(localId, Intents.None, null, null); return reply; }
            Game.Phone.Queue(localId, at, reply.Say, reply.Replies, true);
            return reply;
        }

        double ReachOutTime(string localId)
        {
            int spread = Intents.ReachOutLatest - Intents.ReachOutSoonest;
            double at = sim.Clock.AbsMinute + Intents.ReachOutSoonest + random.Next(spread + 1);
            for (int i = 0; i < 90 && sim.IsAsleep(localId, at); i++) at += 10;
            return at;
        }
    }
}
