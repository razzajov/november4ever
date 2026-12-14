using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace NovemberForever.Sim
{
    /// <summary>One validated line from a local. Every field is always usable.</summary>
    public class Reply
    {
        public string Speaker;
        public string Say;
        /// <summary>What the local privately made of the last thing said. Never shown in the game.</summary>
        public string Think;
        public string Mood;
        public string Posture;
        public string Move;
        public int Feel;
        public Commitment Plan;
        public string PlanRejected;
        /// <summary>What they mean to do about the player once this is over, from Intents.Kinds, or null. Proposed only.</summary>
        public string After;
        /// <summary>Something the player said they would bring, now standing. Already checked and recorded.</summary>
        public Offer Offer;
        /// <summary>Three things the player might say next. Offered, never applied to any state.</summary>
        public List<string> Replies = new List<string>();
        /// <summary>What the checks changed or threw out, in plain words. For the debug view.</summary>
        public List<string> Notes = new List<string>();
        /// <summary>Open questions this line settled, as "id=answer". Already checked and applied.</summary>
        public List<string> Settled = new List<string>();
        /// <summary>A big ask the player made in their own words, as the local reported it: "stay", "come" or "leaving". Already decided by the game.</summary>
        public string Asked;
        public bool AskedYes;
        public string AskedWhy;
        /// <summary>What the player is told about the answer, or null.</summary>
        public string AskedLine;
        /// <summary>The model call or its output failed and a safe line was used instead.</summary>
        public bool Failed;
        public string FailReason;
    }

    /// <summary>Everything behind one model call, for the debug view and the debug log. Never holds the key.</summary>
    public class Trace
    {
        /// <summary>"line" for something a local said, "memory" for the summary at the end of a conversation.</summary>
        public string Kind;
        public string LocalId;
        public string When;
        public string PlayerText;
        public string SystemPrompt;
        /// <summary>The last message sent, for a memory call. Empty for a line.</summary>
        public string UserPrompt;
        /// <summary>One entry per attempt, exactly as the model returned it.</summary>
        public List<string> RawReplies = new List<string>();
        public List<string> Notes = new List<string>();
        public string Result;

        public string ToText()
        {
            var sb = new StringBuilder();
            sb.Append("==== ").Append(Kind == "memory" ? "MEMORY" : Kind == "overheard" ? "OVERHEARD" : "LINE").Append(" | ").Append(LocalId).Append(" | ").Append(When).Append(" ====\n");
            if (!string.IsNullOrEmpty(PlayerText)) sb.Append("---- sent as the latest turn ----\n").Append(PlayerText).Append("\n");
            sb.Append("---- result ----\n").Append(Result).Append("\n");
            sb.Append("---- what the checks changed ----\n");
            if (Notes.Count == 0) sb.Append("(nothing)\n");
            foreach (var n in Notes) sb.Append("- ").Append(n).Append("\n");
            for (int i = 0; i < RawReplies.Count; i++)
                sb.Append("---- raw reply").Append(RawReplies.Count > 1 ? " (attempt " + (i + 1) + ")" : "").Append(" ----\n").Append(RawReplies[i]).Append("\n");
            if (RawReplies.Count == 0) sb.Append("---- raw reply ----\n(none came back)\n");
            sb.Append("---- system prompt ----\n").Append(SystemPrompt).Append("\n");
            if (!string.IsNullOrEmpty(UserPrompt)) sb.Append("---- user message ----\n").Append(UserPrompt).Append("\n");
            return sb.ToString();
        }
    }

    public class Turn
    {
        public bool FromPlayer;
        public string Text;
        /// <summary>For local turns, their private thought, so the memory can use it.</summary>
        public string Think;
        /// <summary>For local turns, the tags as sent back to the model so it keeps the format.</summary>
        public string Raw;
    }

    /// <summary>
    /// The language model call, prompt assembly, reply parsing and the tags.
    /// The model proposes; everything it returns is checked before any state changes.
    /// </summary>
    public sealed partial class ConversationEngine
    {
        public const int MaxPlayerChars = 300;
        public const int MaxSayChars = 280;
        public const int SuggestedReplies = 3;
        public const int MaxSuggestedChars = 100;
        public const int MaxSuggestedWords = 16;
        public const int MaxThinkChars = 220;
        public const int MaxTurnsInPrompt = 16;
        /// <summary>A secret is in the prompt only when its trust level is within this of the current trust.</summary>
        public const int PrivateHorizon = 30;

        readonly ResidentSim sim;
        readonly ILlmClient llm;
        readonly Random random = new Random();

        public string LocalId { get; private set; }
        public bool Active { get { return LocalId != null; } }
        public readonly List<Turn> Turns = new List<Turn>();
        int feelTotal;
        string correction;
        string happening;

        /// <summary>Plain-language notes about failures, for the log.</summary>
        public event Action<string> Problem;

        readonly string dataDir;
        /// <summary>The editable wording. Read again from Data/prompts at the start of every conversation.</summary>
        public PromptTemplates Templates { get; private set; }
        /// <summary>The most recent line's prompt, raw reply and check notes.</summary>
        public Trace LastTrace { get; private set; }
        /// <summary>Every local's recent lines and private thoughts, for the thoughts view. Not saved.</summary>
        public readonly ThoughtLog Thoughts = new ThoughtLog();
        /// <summary>Raised after every model call, lines and memory updates alike.</summary>
        public event Action<Trace> Traced;
        /// <summary>
        /// Raised as a conversation with the player ends, before the memory call, with the local's
        /// id, a copy of what was said and the reason. Who else heard it is the game's business.
        /// </summary>
        public event Action<string, List<Turn>, string> Finished;
        /// <summary>The session this engine belongs to, for the played life: open questions, texts, the player's own voice. May be null.</summary>
        public GameSession Game;
        /// <summary>When set, every trace is also appended to this file.</summary>
        public string TraceLogPath;

        public ConversationEngine(ResidentSim sim, ILlmClient llm, string dataDir = null)
        {
            this.sim = sim;
            this.llm = llm;
            this.dataDir = dataDir;
            Templates = PromptTemplates.Load(dataDir);
        }

        void ReloadTemplates()
        {
            Templates = PromptTemplates.Load(dataDir);
            if (Problem != null) foreach (var p in Templates.Problems) Problem(p);
        }

        /// <summary>
        /// Reads the local's data file again, so edits made while the game is running apply to the
        /// next conversation. A file that cannot be used is reported and the old data stays.
        /// </summary>
        void ReloadLocal(string localId)
        {
            if (string.IsNullOrEmpty(dataDir)) return;
            string path = System.IO.Path.Combine(dataDir, "locals", localId + ".json");
            try
            {
                if (!System.IO.File.Exists(path)) return;
                var def = GameSession.ReadLocal(path, sim.LifeId);
                string problem = GameSession.Validate(def, sim.World);
                if (problem == null && def.Id != localId) problem = "its id is '" + def.Id + "', not '" + localId + "'";
                if (problem != null) { if (Problem != null) Problem("locals/" + localId + ".json was not reloaded: " + problem); return; }
                sim.Defs[localId] = def;
            }
            catch (Exception e)
            {
                if (Problem != null) Problem("locals/" + localId + ".json was not reloaded: " + e.Message);
            }
        }

        void Publish(Trace trace)
        {
            if (trace.Kind == "line") LastTrace = trace;
            if (!string.IsNullOrEmpty(TraceLogPath))
            {
                try { System.IO.File.AppendAllText(TraceLogPath, trace.ToText() + "\n"); }
                catch (Exception) { /* The log is a convenience; never let it break a conversation. */ }
            }
            if (Traced != null) Traced(trace);
        }

        // ---- Flow ----

        /// <summary>Walk up to a local. They speak first.</summary>
        public Task<Reply> Begin(string localId, CancellationToken cancel = default(CancellationToken))
        {
            if (Active) throw new InvalidOperationException("Already talking to " + LocalId);
            LocalId = localId;
            Turns.Clear();
            feelTotal = 0;
            correction = null;
            afterKind = afterWhy = null;
            ReloadTemplates();
            ReloadLocal(localId);
            if (Game != null) Game.Phone.CancelReachOut(localId);   // Said in person instead.

            var where = sim.WhereIs(localId);
            happening = where.Happening != null && where.Happening.Count > 0 ? where.Happening[random.Next(where.Happening.Count)] : null;
            sim.NotePlayerWith(localId);
            string greeting = sim.FreshGreeting(localId);
            string opener = TakeStage() ?? SoughtOpener(localId) ?? (greeting != null && !where.ForPlan
                ? PromptTemplates.Fill(Templates.Wording.OpenerGreeted, BaseValues(sim.Defs[localId]), "greeting", greeting)
                : PromptTemplates.Fill(where.ForPlan ? Templates.Wording.OpenerPlan : Templates.Wording.Opener, BaseValues(sim.Defs[localId])));
            return Exchange(opener, null, cancel);
        }

        /// <summary>
        /// Start a conversation from a line the local has already called out, with no call to the
        /// model: their hello stands as their first line, and the player's answer goes in with Say.
        /// </summary>
        public void BeginFromGreeting(string localId, string greeting)
        {
            if (Active) throw new InvalidOperationException("Already talking to " + LocalId);
            LocalId = localId;
            Turns.Clear();
            feelTotal = 0;
            correction = null;
            afterKind = afterWhy = null;
            ReloadTemplates();
            ReloadLocal(localId);
            if (Game != null) Game.Phone.CancelReachOut(localId);
            happening = null;
            sim.NotePlayerWith(localId);

            var state = sim.States[localId];
            var said = new Reply { Speaker = sim.Defs[localId].Name, Say = greeting, Mood = state.Mood, Posture = state.Posture, Move = "stop" };
            Turns.Add(new Turn { FromPlayer = true, Text = PromptTemplates.Fill(Templates.Wording.GreetingAnswered, BaseValues(sim.Defs[localId])) });
            Turns.Add(new Turn { FromPlayer = false, Text = greeting, Raw = RawFor(said) });
        }

        public Task<Reply> Say(string playerLine, bool playerWalking = false, CancellationToken cancel = default(CancellationToken))
        {
            if (!Active) throw new InvalidOperationException("Not in a conversation");
            sim.NotePlayerWith(LocalId);
            string text = CleanPlayerLine(playerLine);
            string said = text;
            if (playerWalking) text += "\n" + PromptTemplates.Fill(Templates.Wording.WalkingNote, BaseValues(sim.Defs[LocalId]));
            return Exchange(text, said, cancel);
        }

        /// <summary>playerLine is what the player actually said, for the thoughts view; null when the local speaks first.</summary>
        async Task<Reply> Exchange(string playerText, string playerLine, CancellationToken cancel)
        {
            string localId = LocalId;
            var state = sim.States[localId];
            Turns.Add(new Turn { FromPlayer = true, Text = playerText });
            var trace = new Trace { Kind = "line", LocalId = localId, When = sim.Clock.Label, PlayerText = playerText };

            Reply reply = null;
            string failure = null;
            for (int attempt = 0; attempt < 2 && reply == null; attempt++)
            {
                try
                {
                    var messages = BuildMessages(localId);
                    trace.SystemPrompt = messages[0].Content;
                    trace.PlayerText = messages[messages.Count - 1].Content;
                    string raw = await llm.Complete(messages, cancel).ConfigureAwait(true);
                    trace.RawReplies.Add(raw ?? "");
                    reply = ParseReply(localId, raw, out failure);
                }
                catch (OperationCanceledException) { throw; }
                catch (LlmException e) { failure = e.Message; }
                catch (Exception e) { failure = "Unexpected error: " + e.GetType().Name; }
                if (reply == null)
                {
                    trace.Notes.Add("Attempt " + (attempt + 1) + " could not be used: " + failure);
                    if (Problem != null) Problem(failure);
                }
            }

            if (reply == null)
            {
                reply = Fallback(localId, failure);
                trace.Notes.Add("Both attempts failed, so a stock line was said and nothing about the local changed.");
            }
            trace.Notes.AddRange(reply.Notes);

            // The game decides: apply only what passed validation.
            int counted = 0, warmthBefore = state.Warmth;
            if (!reply.Failed)
            {
                state.Mood = reply.Mood;
                state.Posture = reply.Posture;
                int room = 8 - Math.Abs(feelTotal);
                int feel = counted = Math.Max(-room, Math.Min(room, reply.Feel));
                if (feel != reply.Feel) trace.Notes.Add("feel " + reply.Feel + " counted as " + feel + ": one conversation can only move warmth so far.");
                feelTotal += feel;
                sim.ApplyFeel(localId, feel);
                if (LocalId == localId) NoteAfter(reply);
            }
            state.LastTalkAbs = sim.Clock.AbsMinute;

            // The player may have ended the conversation while the call was in flight.
            if (LocalId == localId)
                Turns.Add(new Turn { FromPlayer = false, Text = reply.Say, Think = reply.Think, Raw = RawFor(reply) });

            trace.Result = (string.IsNullOrEmpty(reply.Think) ? "" : "thought: " + reply.Think + "\n") + reply.Speaker + ": " + reply.Say + "\n[mood " + reply.Mood + ", posture " + reply.Posture + ", move " + reply.Move + ", feel " + reply.Feel
                + (reply.Plan != null ? ", plan " + reply.Plan.Place + " day " + reply.Plan.Day + " " + TimeUtil.FormatHm(reply.Plan.Minute) : "")
                + (reply.After != null ? ", after " + reply.After : "") + "]"
                + "\ncould say: " + string.Join(" | ", reply.Replies.ToArray())
                + "\nnow: warmth " + state.Warmth + ", trust " + state.Trust;
            Publish(trace);
            RecordThought(localId, reply, playerLine, false, counted, warmthBefore, trace);
            return reply;
        }

        void RecordThought(string localId, Reply reply, string after, bool byText, int counted, int warmthBefore, Trace trace)
        {
            var state = sim.States[localId];
            Thoughts.Add(new ThoughtEntry
            {
                LocalId = localId, When = trace.When, ByText = byText, After = after ?? "",
                Say = reply.Say, Think = reply.Think ?? "", Mood = reply.Mood,
                Feel = reply.Failed ? 0 : reply.Feel, FeelCounted = counted,
                WarmthBefore = warmthBefore, Warmth = state.Warmth, Trust = state.Trust, Failed = reply.Failed,
                Means = reply.Failed ? null : reply.After,
                Plan = reply.Plan != null ? sim.PlaceName(reply.Plan.Place) + ", day " + reply.Plan.Day + " at " + TimeUtil.FormatHm(reply.Plan.Minute) : null,
                Notes = new List<string>(trace.Notes),
            });
        }

        /// <summary>
        /// End the conversation and fold it into the local's memory. reason is one of
        /// "goodbye", "player_walked_off", "local_left".
        /// </summary>
        public async Task End(string reason, CancellationToken cancel = default(CancellationToken))
        {
            if (!Active) return;
            string localId = LocalId;
            var turns = new List<Turn>(Turns);
            int feel = feelTotal;
            LocalId = null;
            Turns.Clear();
            if (Finished != null) Finished(localId, turns, reason);

            var state = sim.States[localId];
            state.Conversations++;
            if (feel > 0) sim.AdjustTrust(localId, 1);
            if (feel <= -3) sim.AdjustTrust(localId, -2);
            if (reason == "player_walked_off") sim.ApplyFeel(localId, -1);

            // Having talked settles wanting to find them or text them; what this talk left behind comes after.
            var held = sim.ActiveIntent(localId);
            if (held != null && (held.Kind == Intents.Seek || held.Kind == Intents.Text)) sim.SetIntent(localId, Intents.None, null, null);

            int playerLines = 0;
            foreach (var t in turns) if (t.FromPlayer && !t.Text.StartsWith("[")) playerLines++;
            if (playerLines == 0) { await ActOnAfter(localId, new List<string>(), cancel).ConfigureAwait(true); return; } // Nothing was said worth remembering.

            var trace = new Trace { Kind = "memory", LocalId = localId, When = sim.Clock.Label };
            try
            {
                var messages = BuildSummaryMessages(localId, turns, reason);
                trace.SystemPrompt = messages[0].Content;
                trace.UserPrompt = messages[messages.Count - 1].Content;
                string raw = await llm.Complete(messages, cancel).ConfigureAwait(true);
                trace.RawReplies.Add(raw ?? "");
                ApplySummary(localId, raw);
                trace.Result = "summary: " + state.Summary;
            }
            catch (Exception e)
            {
                if (e is OperationCanceledException) throw;
                if (Problem != null) Problem("Memory update failed: " + e.Message);
                sim.AddFact(localId, "Talked with " + sim.Player.Name + " at " + sim.PlaceName(sim.WhereIs(localId).Place) + ".", "direct");
                trace.Notes.Add("Memory update failed (" + e.Message + "), so only a bare note that you talked was kept.");
                trace.Result = "summary unchanged: " + state.Summary;
            }
            // After the memory, so a text they write about it knows what was said.
            try { await ActOnAfter(localId, trace.Notes, cancel).ConfigureAwait(true); }
            catch (Exception e)
            {
                if (e is OperationCanceledException) throw;
                trace.Notes.Add("Acting on what they meant to do failed: " + e.Message);
            }
            Publish(trace);
        }

        // ---- Texting ----

        /// <summary>How far one day of texting can move a local's warmth, either way.</summary>
        public const int TextFeelPerDay = 4;
        public const int MaxTextsInPrompt = 14;

        /// <summary>
        /// The local's answer to the last text on the thread, which has to be the player's. replyAt
        /// is when they will read it and answer, in minutes since the start of day 1. Checked like
        /// any other line; a failed call comes back with Failed set and changes nothing.
        /// </summary>
        public async Task<Reply> Text(string localId, PhoneThread thread, double replyAt, CancellationToken cancel = default(CancellationToken), string reachOut = null)
        {
            var state = sim.States[localId];
            ReloadTemplates();
            ReloadLocal(localId);
            var trace = new Trace { Kind = "text", LocalId = localId, When = sim.Clock.Label };

            Reply reply = null;
            string failure = null;
            for (int attempt = 0; attempt < 2 && reply == null; attempt++)
            {
                try
                {
                    var messages = BuildTextMessages(localId, thread, replyAt, reachOut);
                    trace.SystemPrompt = messages[0].Content;
                    trace.PlayerText = messages[messages.Count - 1].Content;
                    string raw = await llm.Complete(messages, cancel).ConfigureAwait(true);
                    trace.RawReplies.Add(raw ?? "");
                    reply = ParseReply(localId, raw, out failure);
                }
                catch (OperationCanceledException) { throw; }
                catch (LlmException e) { failure = e.Message; }
                catch (Exception e) { failure = "Unexpected error: " + e.GetType().Name; }
                if (reply == null)
                {
                    trace.Notes.Add("Attempt " + (attempt + 1) + " could not be used: " + failure);
                    if (Problem != null) Problem(failure);
                }
            }
            if (reply == null)
            {
                reply = Fallback(localId, failure);
                trace.Notes.Add("Both attempts failed, so no answer comes and nothing about the local changed.");
            }
            trace.Notes.AddRange(reply.Notes);

            int counted = 0, warmthBefore = state.Warmth;
            if (!reply.Failed)
            {
                state.Mood = reply.Mood;
                if (state.TextFeelDay != sim.Clock.Day) { state.TextFeelDay = sim.Clock.Day; state.TextFeelTotal = 0; }
                int room = TextFeelPerDay - Math.Abs(state.TextFeelTotal);
                int feel = counted = reachOut != null ? 0 : Math.Max(-room, Math.Min(room, reply.Feel));
                if (feel != reply.Feel) trace.Notes.Add(reachOut != null ? "feel counted as 0: nobody said anything to them, they are reaching out." : "feel " + reply.Feel + " counted as " + feel + ": a day of texts can only move warmth so far.");
                state.TextFeelTotal += feel;
                sim.ApplyFeel(localId, feel);
                if (reachOut == null && reply.After != null)
                {
                    // By text there is no end of a conversation to wait for: what they mean to do starts now.
                    string refused = reply.After == Intents.Text ? "they are already texting" : sim.SetIntent(localId, reply.After, reply.Think, "text");
                    trace.Notes.Add(refused == null ? "after: " + reply.After + "." : "after " + reply.After + " not taken up: " + refused + ".");
                }
            }
            trace.Result = (string.IsNullOrEmpty(reply.Think) ? "" : "thought: " + reply.Think + "\n") + reply.Speaker + " (text): " + reply.Say + "\n[mood " + reply.Mood + ", feel " + reply.Feel + "]"
                + "\ncould say: " + string.Join(" | ", reply.Replies.ToArray())
                + "\nnow: warmth " + state.Warmth + ", trust " + state.Trust;
            Publish(trace);
            string lastText = null;
            if (thread != null && reachOut == null)
                for (int i = thread.Messages.Count - 1; i >= 0; i--)
                    if (thread.Messages[i].FromPlayer) { lastText = thread.Messages[i].Text; break; }
            RecordThought(localId, reply, lastText, true, counted, warmthBefore, trace);
            if (!reply.Failed) Thoughts.Latest(localId).Arrives = "day " + GameClock.DayOf(replyAt) + " at " + TimeUtil.FormatHm(GameClock.MinuteOf(replyAt));
            return reply;
        }

        List<ChatMessage> BuildTextMessages(string localId, PhoneThread thread, double replyAt, string reachOut = null)
        {
            var state = sim.States[localId];
            var messages = new List<ChatMessage>();
            messages.Add(new ChatMessage("system", BuildSystemPrompt(localId, replyAt)));
            string role = null;
            var sb = new StringBuilder();
            for (int i = Math.Max(0, thread.Messages.Count - MaxTextsInPrompt); i <= thread.Messages.Count; i++)
            {
                string next = i == thread.Messages.Count ? null : (thread.Messages[i].FromPlayer ? "user" : "assistant");
                if (next != role && role != null)
                {
                    // Several texts in a row from one side go in as one turn.
                    if (role == "user") messages.Add(new ChatMessage("user", sb.ToString()));
                    else
                    {
                        if (messages.Count == 1) messages.Add(new ChatMessage("user", PromptTemplates.Fill(Templates.Wording.TextEarlier, BaseValues(sim.Defs[localId]))));
                        messages.Add(new ChatMessage("assistant", RawFor(new Reply { Say = sb.ToString(), Mood = state.Mood, Posture = "looking_at_phone", Move = "stop" })));
                    }
                    sb.Length = 0;
                }
                if (next == null) break;
                role = next;
                if (sb.Length > 0) sb.Append(role == "user" ? "\n" : " ");
                sb.Append(thread.Messages[i].Text);
            }
            var last = messages[messages.Count - 1];
            if (last.Role != "user") { last = new ChatMessage("user", ""); messages.Add(last); }
            last.Content = (last.Content + "\n" + (reachOut != null
                ? PromptTemplates.Fill(Templates.Wording.ReachOut, BaseValues(sim.Defs[localId]), "reason", reachOut)
                : PromptTemplates.Fill(Templates.Wording.TextSent, BaseValues(sim.Defs[localId])))).Trim();
            if (correction != null) { last.Content += "\n[" + correction + "]"; correction = null; }
            return messages;
        }

        /// <summary>Fold a stretch of a text thread into the local's memory, the same way a conversation is.</summary>
        public async Task RememberTexts(string localId, List<PhoneMessage> fresh, CancellationToken cancel = default(CancellationToken))
        {
            var state = sim.States[localId];
            var turns = new List<Turn>();
            foreach (var m in fresh) turns.Add(new Turn { FromPlayer = m.FromPlayer, Text = m.Text });
            var trace = new Trace { Kind = "memory", LocalId = localId, When = sim.Clock.Label };
            try
            {
                var messages = BuildSummaryMessages(localId, turns, "texts");
                trace.SystemPrompt = messages[0].Content;
                trace.UserPrompt = messages[messages.Count - 1].Content;
                string raw = await llm.Complete(messages, cancel).ConfigureAwait(true);
                trace.RawReplies.Add(raw ?? "");
                ApplySummary(localId, raw);
                trace.Result = "summary: " + state.Summary;
            }
            catch (Exception e)
            {
                if (e is OperationCanceledException) throw;
                if (Problem != null) Problem("Memory update failed: " + e.Message);
                trace.Notes.Add("Memory update failed (" + e.Message + "). The texts stay on the phone, so nothing is lost.");
                trace.Result = "summary unchanged: " + state.Summary;
            }
            Publish(trace);
        }

        // ---- Prompt assembly ----

        public List<ChatMessage> BuildMessages(string localId)
        {
            var messages = new List<ChatMessage>();
            messages.Add(new ChatMessage("system", BuildSystemPrompt(localId)));
            int start = Math.Max(0, Turns.Count - MaxTurnsInPrompt);
            if (start > 0 && !Turns[start].FromPlayer) start++;
            for (int i = start; i < Turns.Count; i++)
            {
                var t = Turns[i];
                string text = t.FromPlayer ? t.Text : t.Raw;
                if (t.FromPlayer && i == Turns.Count - 1 && correction != null)
                {
                    text += "\n[" + correction + "]";
                    correction = null;
                }
                messages.Add(new ChatMessage(t.FromPlayer ? "user" : "assistant", text));
            }
            return messages;
        }

        /// <summary>The values any template may use, whoever is talking.</summary>
        Dictionary<string, string> BaseValues(LocalDef def)
        {
            var v = new Dictionary<string, string>();
            v["town_name"] = sim.World.TownName;
            v["full_name"] = def.FullName;
            v["name"] = def.Name;
            v["age"] = def.Age.ToString();
            v["job"] = def.Job;
            v["player_name"] = sim.Player.Name;
            v["player_name_upper"] = sim.Player.Name.ToUpperInvariant();
            v["player_pronouns"] = sim.Player.Pronouns;
            v["player_age"] = sim.Player.Age.ToString();
            return v;
        }

        public string BuildSystemPrompt(string localId) { return BuildSystemPrompt(localId, -1); }

        /// <summary>
        /// textAt at or above zero builds the prompt for answering a text instead of talking face
        /// to face: it is the time, in minutes since the start of day 1, when they will read it.
        /// </summary>
        public string BuildSystemPrompt(string localId, double textAt)
        {
            var v = PromptValues(localId, textAt);
            // A template written before these two blocks existed still gets them, at the end.
            string template = Templates.Conversation;
            foreach (var extra in new[] { "open_questions", "player_self" })
                if (template.IndexOf("{" + extra + "}", StringComparison.Ordinal) < 0 && v[extra].Length > 0) template += "\n\n{" + extra + "}";
            string filled = PromptTemplates.Fill(template, v);
            // A template written before "after" existed still offers it.
            if (template.IndexOf("- after:", StringComparison.Ordinal) < 0) filled += "\n" + PromptTemplates.Fill(Templates.Wording.AfterRule, v);
            if (template.IndexOf("- offer:", StringComparison.Ordinal) < 0) filled += OfferRule(v);
            return filled + "\n\n" + ChildSafetyRule(sim.Defs[localId], sim.Player);
        }

        /// <summary>
        /// Every value the conversation template can use, built for this local right now (or, with
        /// textAt at or above zero, for answering a text). Other prompts reuse the same blocks.
        /// </summary>
        Dictionary<string, string> PromptValues(string localId, double textAt)
        {
            var def = sim.Defs[localId];
            var state = sim.States[localId];
            var player = sim.Player;
            bool texting = textAt >= 0;
            var where = texting ? sim.WhereIs(localId, textAt) : sim.WhereIs(localId);
            var w = Templates.Wording;
            var v = BaseValues(def);
            var sb = new StringBuilder();

            sb.Append(def.FullName).Append(", ").Append(def.Age).Append(", ").Append(def.Job).Append(".\n")
              .Append(def.Backstory).Append("\nHow you talk: ").Append(def.Voice).Append("\n");
            if (!string.IsNullOrEmpty(def.Look)) sb.Append("How you look: ").Append(def.Look).Append("\n");
            if (def.Troubles.Count > 0)
            {
                sb.Append("On your mind:\n");
                foreach (var t in def.Troubles) sb.Append("- ").Append(t).Append("\n");
            }
            if (def.People.Count > 0)
            {
                sb.Append("People in your life:\n");
                foreach (var p in def.People) sb.Append("- ").Append(p.Name).Append(": ").Append(p.Note).Append("\n");
            }
            AppendList(sb, "What you want:", def.Wants);
            AppendList(sb, "What you are afraid of:", def.Fears);
            AppendList(sb, "You warm to:", def.WarmsTo);
            AppendList(sb, "You cool to:", def.CoolsTo);
            // Never for a child, and never toward a child, whatever the data file says.
            if (def.IsAdult && player.Age >= AdultAge && !string.IsNullOrEmpty(def.Romance))
                sb.Append("Attraction and romance: ").Append(def.Romance).Append("\n");
            if (def.SampleLines.Count > 0)
                sb.Append("Things you might say, for tone only, do not repeat them: ").Append(string.Join(" / ", def.SampleLines.ToArray())).Append("\n");
            v["who_you_are"] = Block(sb);

            foreach (var p in def.Private)
            {
                // Secrets far beyond the current trust are left out entirely: they cannot leak and the prompt stays small.
                if (p.Trust > state.Trust + PrivateHorizon) continue;
                sb.Append(PromptTemplates.Fill(state.Trust >= p.Trust ? w.SecretShareable : w.SecretGuarded, v, "text", p.Text)).Append("\n");
            }
            v["secrets"] = Block(sb);

            if (texting)
            {
                string label = "Day " + GameClock.DayOf(textAt) + ", " + sim.Clock.Weekdays[(GameClock.DayOf(textAt) - 1) % sim.Clock.Weekdays.Length] + " " + TimeUtil.FormatHm(GameClock.MinuteOf(textAt));
                sb.Append(label).Append(". ").Append(sim.World.Weather).Append(".\n")
                  .Append("You are at ").Append(sim.PlaceName(where.Place)).Append(": ").Append(where.Activity).Append(".\n")
                  .Append(PromptTemplates.Fill(w.TextingNow, v)).Append("\n");
            }
            else
            {
                sb.Append(sim.Clock.Label).Append(". ").Append(sim.World.Weather).Append(".\n")
                  .Append("You are at ").Append(sim.PlaceName(where.Place)).Append(": ").Append(where.Activity).Append(".\n");
                string what;
                int mins = sim.MinutesToObligation(localId, out what);
                if (happening != null && Active && localId == LocalId) sb.Append(PromptTemplates.Fill(w.JustNow, v, "happening", happening)).Append("\n");
                if (state.GreetingIgnoredDay == sim.Clock.Day && sim.FreshGreeting(localId) == null) sb.Append(PromptTemplates.Fill(w.GreetingIgnored, v)).Append("\n");
                if (mins == 0) sb.Append(PromptTemplates.Fill(w.WorkingNow, v)).Append("\n");
                else if (mins > 0 && mins <= 45) sb.Append(PromptTemplates.Fill(w.LeavingSoon, v, "minutes", mins.ToString(), "what", what)).Append("\n");
                else if (mins > 45 && mins <= 180) sb.Append(PromptTemplates.Fill(w.ComingUp, v, "what", what)).Append("\n");
            }
            if (state.Lately.Count > 0)
            {
                sb.Append(w.Lately).Append("\n");
                foreach (var line in state.Lately) sb.Append("- ").Append(line).Append("\n");
            }
            var standings = Game != null && Game.Town != null && Game.Town.Settings.Enabled ? Game.Town.Standings(localId) : null;
            if (standings != null && standings.Count > 0)
            {
                sb.Append(w.Standings).Append("\n");
                foreach (var line in standings) sb.Append("- ").Append(line).Append("\n");
            }
            if (state.Around != null && state.Around.Count > 0)
            {
                sb.Append(w.AroundLately).Append("\n");
                foreach (var line in state.Around) sb.Append("- ").Append(line).Append("\n");
            }
            if (state.Overheard != null && state.Overheard.Count > 0)
            {
                sb.Append(w.OverheardLately).Append("\n");
                foreach (var line in state.Overheard) sb.Append("- ").Append(line).Append("\n");
            }
            if (!texting) sb.Append(InHandsLines(localId, v));
            // Stark events: the game decided what happened and who knows. Here it is only given a voice.
            var news = Game != null && Game.Stark != null ? Game.Stark.LinesFor(localId) : null;
            if (news != null && news.Count > 0)
            {
                sb.Append(Game.Stark.Def.NewsHeading).Append("\n");
                foreach (var line in news) sb.Append("- ").Append(line).Append("\n");
            }
            v["right_now"] = Block(sb);

            sb.Append(def.KnowsPlayer).Append(" (").Append(player.Pronouns).Append(")\n")
              .Append("How you feel about them: ").Append(Wording.Pick(w.Warmth, state.Warmth)).Append("; ").Append(Wording.Pick(w.Trust, state.Trust)).Append(".\n");
            if (state.LastTalkAbs >= 0)
            {
                double ago = sim.Clock.AbsMinute - state.LastTalkAbs;
                if (ago > 30) sb.Append("You last talked ").Append(AgoWords(ago)).Append(".\n");
            }
            if (!string.IsNullOrEmpty(state.Summary)) sb.Append("So far: ").Append(state.Summary).Append("\n");
            if (state.Facts.Count > 0)
            {
                sb.Append("Things you remember:\n");
                foreach (var f in state.Facts) sb.Append("- (day ").Append(f.Day).Append(") ").Append(f.Text).Append("\n");
            }
            bool anyPlan = false;
            foreach (var p in state.Plans)
            {
                if (p.Status != "pending") continue;
                if (!anyPlan) { sb.Append("Plans you have with them:\n"); anyPlan = true; }
                sb.Append("- ").Append(p.Day == sim.Clock.Day ? "today" : "day " + p.Day).Append(" at ").Append(TimeUtil.FormatHm(p.Minute))
                  .Append(", ").Append(sim.PlaceName(p.Place)).Append(string.IsNullOrEmpty(p.Note) ? "" : " (" + p.Note + ")").Append("\n");
            }
            sb.Append(IntentLine(localId));
            sb.Append(OfferLines(localId, v));
            if (!string.IsNullOrEmpty(sim.AbsentName)) sb.Append(PromptTemplates.Fill(w.Absent, v, "absent", sim.AbsentName)).Append("\n");
            string texts = Game == null || texting ? "" : Game.Phone.RecentLines(localId, 6);
            if (texts.Length > 0) sb.Append(PromptTemplates.Fill(w.RecentTexts, v)).Append("\n").Append(texts).Append("\n");
            v["about_player"] = Block(sb);

            var open = Game == null ? null : Game.Story.OpenChoices(localId);
            if (open != null && open.Count > 0)
            {
                sb.Append(PromptTemplates.Fill(w.OpenQuestions, v)).Append("\n");
                foreach (var c in open)
                {
                    sb.Append("- ").Append(c.Id).Append(": ").Append(c.About).Append(" Answers:");
                    foreach (var o in c.Options) sb.Append(" \"").Append(o.Id).Append("\" when ").Append(o.Means).Append(";");
                    sb.Length--;
                    sb.Append(".\n");
                }
            }
            sb.Append(AskLines(localId, v, texting));
            v["open_questions"] = Block(sb);

            string self = Game == null ? "" : Game.PlayerSelf(localId);
            if (self.Length > 0) sb.Append(PromptTemplates.Fill(w.PlayerSelf, v)).Append("\n").Append(self).Append("\n");
            v["player_self"] = Block(sb);

            v["moods"] = string.Join(", ", Tags.Moods);
            v["postures"] = string.Join(", ", Tags.Postures);
            v["free_windows"] = sim.FreeWindows(localId);
            bool first = true;
            foreach (var place in sim.World.Places)
            {
                if (!place.Public) continue;
                if (!first) sb.Append(", ");
                sb.Append(place.Id).Append(" (").Append(place.Name).Append(")");
                first = false;
            }
            v["places"] = Block(sb);
            return v;
        }

        public const int AdultAge = 18;

        /// <summary>
        /// The one rule that is not in the editable files: children are never part of romantic,
        /// flirtatious or sexual content. It is added to every prompt, whatever the template says.
        /// </summary>
        public static string ChildSafetyRule(LocalDef def, PlayerDef player)
        {
            const string always = "ONE RULE THAT NEVER BENDS\nNobody under " + "18" + " is ever part of anything romantic, flirtatious or sexual, in any form: not as a joke, not in a story, not in passing. That covers every child you know or mention. If the talk goes that way about a child, you shut it down and use move leave.";
            if (!def.IsAdult)
                return always + " You are " + def.Age + ", a child. If " + player.Name + " or anyone else flirts with you, or says anything romantic or sexual to you or about you, you do not play along in any way. You are uncomfortable, you say you are going, and you use move leave at once. You never flirt with anyone yourself.";
            if (player.Age < AdultAge)
                return always + " " + player.Name + " is " + player.Age + ", a child. You never flirt with them or say anything romantic or sexual to them, whatever they say, and you end the conversation if they push it.";
            return always;
        }

        /// <summary>Takes what has been built so far as one block of the prompt and empties the builder.</summary>
        static string Block(StringBuilder sb)
        {
            string text = sb.ToString().TrimEnd('\n');
            sb.Length = 0;
            return text;
        }

        static void AppendList(StringBuilder sb, string title, List<string> items)
        {
            if (items == null || items.Count == 0) return;
            sb.Append(title).Append("\n");
            foreach (var item in items) sb.Append("- ").Append(item).Append("\n");
        }

        static string AgoWords(double minutes)
        {
            if (minutes < 90) return "about an hour ago";
            if (minutes < 600) return "about " + (int)Math.Round(minutes / 60) + " hours ago";
            if (minutes < 2000) return "yesterday";
            return (int)Math.Round(minutes / 1440) + " days ago";
        }

        // ---- Reply validation ----

        /// <summary>Returns null and a reason when the text cannot be used at all.</summary>
        public Reply ParseReply(string localId, string raw, out string failure)
        {
            failure = null;
            var def = sim.Defs[localId];
            var state = sim.States[localId];
            JObject o = ExtractObject(raw);
            if (o == null) { failure = "The reply was not a JSON object."; return null; }

            var sayToken = o["say"];
            string saidRaw = sayToken != null && sayToken.Type == JTokenType.String ? (string)sayToken : "";
            string say = CleanSay(saidRaw, def);
            if (say.Length == 0) { failure = "The reply had nothing said in it."; return null; }

            var reply = new Reply { Speaker = def.Name, Say = say };
            if (say != saidRaw.Trim()) reply.Notes.Add("say was tidied or cut. As sent: " + saidRaw.Trim());

            string think = StrRaw(o, "think");
            if (string.IsNullOrEmpty(think)) reply.Notes.Add("think was missing, so the feeling came with no reason given.");
            else reply.Think = ResidentSim.Clip(think.Replace("\n", " "), MaxThinkChars);

            string mood = Str(o, "mood"), posture = Str(o, "posture"), move = Str(o, "move");
            reply.Mood = Tags.Has(Tags.Moods, mood) ? mood : state.Mood;
            reply.Posture = Tags.Has(Tags.Postures, posture) ? posture : state.Posture;
            reply.Move = Tags.Has(Tags.Moves, move) ? move : "stop";
            if (reply.Mood != mood) reply.Notes.Add("mood '" + (mood ?? "(missing)") + "' is not a mood, so it stayed '" + reply.Mood + "'.");
            if (reply.Posture != posture) reply.Notes.Add("posture '" + (posture ?? "(missing)") + "' is not a posture, so it stayed '" + reply.Posture + "'.");
            if (reply.Move != move) reply.Notes.Add("move '" + (move ?? "(missing)") + "' is not a move, so it became 'stop'.");

            int feel = 0;
            var feelToken = o["feel"];
            if (feelToken != null && (feelToken.Type == JTokenType.Integer || feelToken.Type == JTokenType.Float))
                feel = (int)Math.Round(feelToken.Value<double>());
            else reply.Notes.Add("feel was missing or not a number, so it counted as 0.");
            reply.Feel = Math.Max(-2, Math.Min(2, feel));
            if (reply.Feel != feel) reply.Notes.Add("feel " + feel + " was outside -2 to 2, so it became " + reply.Feel + ".");

            var plan = o["plan"] as JObject;
            if (plan != null)
            {
                var proposal = new PlanProposal { Place = Str(plan, "place"), Day = Str(plan, "day"), Time = Str(plan, "time"), Note = StrRaw(plan, "note") };
                var result = sim.TryAcceptPlan(localId, proposal);
                reply.Plan = result.Accepted;
                reply.PlanRejected = result.RejectedBecause;
                if (result.Accepted == null)
                {
                    correction = PromptTemplates.Fill(Templates.Wording.PlanCorrection, BaseValues(def), "reason", result.RejectedBecause);
                    reply.Notes.Add("plan rejected: " + result.RejectedBecause + ". The local is told to take it back on their next line.");
                }
                else reply.Notes.Add("plan accepted: " + result.Accepted.Place + ", day " + result.Accepted.Day + " at " + TimeUtil.FormatHm(result.Accepted.Minute) + ".");
            }
            var settled = o["settled"] as JObject;
            if (settled != null && Game != null)
                foreach (var answer in settled.Properties())
                {
                    string id = answer.Name.Trim();
                    string option = answer.Value != null && answer.Value.Type == JTokenType.String ? ((string)answer.Value).Trim().ToLowerInvariant() : null;
                    string rejected = "the answer to '" + id + "' was not text";
                    string done = option == null ? null : Game.Story.Settle(id, option, localId, out rejected);
                    if (done != null) { reply.Settled.Add(id + "=" + option); reply.Notes.Add(done + "."); }
                    else reply.Notes.Add("settled ignored: " + rejected + ".");
                }
            ParseAfter(o, reply);
            ParseOffer(o, plan, localId, reply);
            ParseAsked(o, localId, reply);
            reply.Replies = CleanSuggestions(o["replies"] as JArray, def, reply.Notes);
            return reply;
        }

        /// <summary>
        /// Suggested player lines are checked like the tags. Anything malformed is dropped,
        /// and if three good ones are not left, safe generic ones are offered instead.
        /// </summary>
        List<string> CleanSuggestions(JArray items, LocalDef def, List<string> notes)
        {
            var good = new List<string>();
            if (items == null) notes.Add("replies was missing or not a list.");
            else
                foreach (var item in items)
                {
                    if (good.Count >= SuggestedReplies) { notes.Add("an extra suggested reply was dropped."); continue; }
                    if (item.Type != JTokenType.String) { notes.Add("a suggested reply was not text, dropped."); continue; }
                    string line = CleanPlayerLine(((string)item).Replace("*", ""));
                    foreach (var prefix in new[] { sim.Player.Name + ":", "You:" })
                        if (line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) line = line.Substring(prefix.Length).Trim();
                    if (line.Length >= 2 && line[0] == '"' && line[line.Length - 1] == '"') line = line.Substring(1, line.Length - 2).Trim();
                    if (line.Length < 2) { notes.Add("an empty suggested reply was dropped."); continue; }
                    if (line.Length > MaxSuggestedChars || line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length > MaxSuggestedWords)
                    { notes.Add("a suggested reply was too long, dropped: " + ResidentSim.Clip(line, 60)); continue; }
                    if (good.Exists(x => string.Equals(x, line, StringComparison.OrdinalIgnoreCase))) { notes.Add("a repeated suggested reply was dropped."); continue; }
                    good.Add(line);
                }
            if (good.Count == SuggestedReplies) return good;
            notes.Add("only " + good.Count + " of " + SuggestedReplies + " suggested replies were usable, so the stock ones are offered.");
            return GenericSuggestions(def);
        }

        public static List<string> GenericSuggestions(LocalDef def)
        {
            return new List<string> { "How's your day going?", "Not much going on with me today.", "I should get going. See you around." };
        }

        static string StrRaw(JObject o, string key)
        {
            var t = o[key];
            return t != null && t.Type == JTokenType.String ? ((string)t).Trim() : null;
        }

        static string Str(JObject o, string key)
        {
            string s = StrRaw(o, key);
            return s == null ? null : s.ToLowerInvariant();
        }

        static JObject ExtractObject(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            int a = raw.IndexOf('{'), b = raw.LastIndexOf('}');
            if (a < 0 || b <= a) return null;
            try { return JObject.Parse(raw.Substring(a, b - a + 1)); }
            catch (Newtonsoft.Json.JsonException) { return null; }
        }

        static string CleanSay(string say, LocalDef def)
        {
            say = say.Replace("\r", " ").Replace("\n", " ").Replace("*", "").Trim();
            foreach (var prefix in new[] { def.Name + ":", def.FullName + ":" })
                if (say.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) say = say.Substring(prefix.Length).Trim();
            if (say.Length >= 2 && say[0] == '"' && say[say.Length - 1] == '"') say = say.Substring(1, say.Length - 2).Trim();
            if (say.Length > MaxSayChars)
            {
                int cut = say.LastIndexOfAny(new[] { '.', '!', '?' }, MaxSayChars - 1);
                say = cut > 40 ? say.Substring(0, cut + 1) : say.Substring(0, MaxSayChars).TrimEnd() + "…";
            }
            return say;
        }

        public static string CleanPlayerLine(string text)
        {
            if (text == null) return "";
            var sb = new StringBuilder();
            foreach (char c in text) sb.Append(char.IsControl(c) ? ' ' : c);
            string cleaned = sb.ToString().Trim();
            // Square brackets are how the game describes events; the player cannot fake them.
            cleaned = cleaned.Replace('[', '(').Replace(']', ')');
            return cleaned.Length > MaxPlayerChars ? cleaned.Substring(0, MaxPlayerChars) : cleaned;
        }

        Reply Fallback(string localId, string reason)
        {
            var def = sim.Defs[localId];
            var state = sim.States[localId];
            string line = def.FallbackLines.Count > 0 ? def.FallbackLines[random.Next(def.FallbackLines.Count)] : "Sorry. Lost my thread for a second.";
            return new Reply { Speaker = def.Name, Say = line, Mood = "distracted", Posture = state.Posture, Move = "stop", Failed = true, FailReason = reason, Replies = GenericSuggestions(def) };
        }

        static string RawFor(Reply r)
        {
            var o = new JObject();
            if (!string.IsNullOrEmpty(r.Think)) o["think"] = r.Think;
            o["say"] = r.Say; o["mood"] = r.Mood; o["posture"] = r.Posture; o["move"] = r.Move; o["feel"] = r.Feel;
            if (r.Plan != null)
            {
                var p = new JObject();
                p["place"] = r.Plan.Place; p["time"] = TimeUtil.FormatHm(r.Plan.Minute); p["note"] = r.Plan.Note;
                o["plan"] = p;
            }
            else o["plan"] = null;
            return o.ToString(Newtonsoft.Json.Formatting.None);
        }

        // ---- Memory: summarised facts, never transcripts ----

        List<ChatMessage> BuildSummaryMessages(string localId, List<Turn> turns, string reason)
        {
            var def = sim.Defs[localId];
            var state = sim.States[localId];
            string player = sim.Player.Name;
            var w = Templates.Wording;
            var v = BaseValues(def);
            var sb = new StringBuilder();

            sb.Append(string.IsNullOrEmpty(state.Summary) ? PromptTemplates.Fill(w.NothingYet, v, "knows_player", def.KnowsPlayer) : state.Summary).Append("\n");
            foreach (var f in state.Facts) sb.Append("- (day ").Append(f.Day).Append(") ").Append(f.Text).Append("\n");
            v["remembered"] = Block(sb);
            v["when"] = sim.Clock.Label;
            v["where"] = reason == "texts" ? "their phones, by text, not in person" : sim.PlaceName(sim.WhereIs(localId).Place);

            foreach (var t in turns)
            {
                string text = t.Text;
                int stage = text.IndexOf("\n[", StringComparison.Ordinal);
                if (stage >= 0) text = text.Substring(0, stage);
                if (!t.FromPlayer && !string.IsNullOrEmpty(t.Think)) sb.Append("(").Append(def.Name).Append(" thought, without saying it: ").Append(t.Think).Append(")\n");
                sb.Append(t.FromPlayer ? (text.StartsWith("[") ? "" : player + ": ") : def.Name + ": ").Append(text).Append("\n");
            }
            if (reason == "player_walked_off") sb.Append("[").Append(player).Append(" walked off without saying goodbye.]\n");
            else if (reason == "local_left") sb.Append("[").Append(def.Name).Append(" ended it and left.]\n");
            v["transcript"] = Block(sb);

            var messages = new List<ChatMessage>();
            messages.Add(new ChatMessage("system", PromptTemplates.Fill(w.SummarySystem, v)));
            messages.Add(new ChatMessage("user", PromptTemplates.Fill(Templates.Summary, v)));
            return messages;
        }

        void ApplySummary(string localId, string raw)
        {
            JObject o = ExtractObject(raw);
            if (o == null) throw new LlmException("The memory reply was not a JSON object.");
            var summaryToken = o["summary"];
            string summary = summaryToken != null && summaryToken.Type == JTokenType.String ? ((string)summaryToken).Replace("\n", " ").Trim() : "";
            if (summary.Length == 0) throw new LlmException("The memory reply had no summary.");
            sim.States[localId].Summary = ResidentSim.Clip(summary, 600);
            var facts = o["facts"] as JArray;
            if (facts == null) return;
            int added = 0;
            foreach (var f in facts)
            {
                if (added >= 3 || f.Type != JTokenType.String) continue;
                string text = ((string)f).Replace("\n", " ").Trim();
                if (text.Length < 8) continue;
                sim.AddFact(localId, text, "direct");
                added++;
            }
        }
    }
}
