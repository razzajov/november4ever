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
        public string Mood;
        public string Posture;
        public string Move;
        public int Feel;
        public Commitment Plan;
        public string PlanRejected;
        /// <summary>Three things the player might say next. Offered, never applied to any state.</summary>
        public List<string> Replies = new List<string>();
        /// <summary>The model call or its output failed and a safe line was used instead.</summary>
        public bool Failed;
        public string FailReason;
    }

    public class Turn
    {
        public bool FromPlayer;
        public string Text;
        /// <summary>For local turns, the tags as sent back to the model so it keeps the format.</summary>
        public string Raw;
    }

    /// <summary>
    /// The language model call, prompt assembly, reply parsing and the tags.
    /// The model proposes; everything it returns is checked before any state changes.
    /// </summary>
    public sealed class ConversationEngine
    {
        public const int MaxPlayerChars = 300;
        public const int MaxSayChars = 280;
        public const int SuggestedReplies = 3;
        public const int MaxSuggestedChars = 100;
        public const int MaxSuggestedWords = 16;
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

        public ConversationEngine(ResidentSim sim, ILlmClient llm) { this.sim = sim; this.llm = llm; }

        // ---- Flow ----

        /// <summary>Walk up to a local. They speak first.</summary>
        public Task<Reply> Begin(string localId, CancellationToken cancel = default(CancellationToken))
        {
            if (Active) throw new InvalidOperationException("Already talking to " + LocalId);
            LocalId = localId;
            Turns.Clear();
            feelTotal = 0;
            correction = null;

            var where = sim.WhereIs(localId);
            happening = where.Happening != null && where.Happening.Count > 0 ? where.Happening[random.Next(where.Happening.Count)] : null;
            sim.NotePlayerWith(localId);
            string opener = where.ForPlan
                ? "[" + sim.Player.Name + " shows up, as arranged. Let them see that you noticed.]"
                : "[" + sim.Player.Name + " comes up to you. Greet them your own way and start something: notice them, mention what is going on around you, or pick up from last time.]";
            return Exchange(opener, cancel);
        }

        public Task<Reply> Say(string playerLine, bool playerWalking = false, CancellationToken cancel = default(CancellationToken))
        {
            if (!Active) throw new InvalidOperationException("Not in a conversation");
            sim.NotePlayerWith(LocalId);
            string text = CleanPlayerLine(playerLine);
            if (playerWalking) text += "\n[" + sim.Player.Name + " is walking along the street as they say this. Use walk_with if you are willing to walk along.]";
            return Exchange(text, cancel);
        }

        async Task<Reply> Exchange(string playerText, CancellationToken cancel)
        {
            string localId = LocalId;
            var state = sim.States[localId];
            Turns.Add(new Turn { FromPlayer = true, Text = playerText });

            Reply reply = null;
            string failure = null;
            for (int attempt = 0; attempt < 2 && reply == null; attempt++)
            {
                try
                {
                    string raw = await llm.Complete(BuildMessages(localId), cancel).ConfigureAwait(true);
                    reply = ParseReply(localId, raw, out failure);
                }
                catch (OperationCanceledException) { throw; }
                catch (LlmException e) { failure = e.Message; }
                catch (Exception e) { failure = "Unexpected error: " + e.GetType().Name; }
                if (reply == null && Problem != null) Problem(failure);
            }

            if (reply == null) reply = Fallback(localId, failure);

            // The game decides: apply only what passed validation.
            if (!reply.Failed)
            {
                state.Mood = reply.Mood;
                state.Posture = reply.Posture;
                int room = 8 - Math.Abs(feelTotal);
                int feel = Math.Max(-room, Math.Min(room, reply.Feel));
                feelTotal += feel;
                sim.ApplyFeel(localId, feel);
            }
            state.LastTalkAbs = sim.Clock.AbsMinute;

            // The player may have ended the conversation while the call was in flight.
            if (LocalId == localId)
                Turns.Add(new Turn { FromPlayer = false, Text = reply.Say, Raw = RawFor(reply) });
            return reply;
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

            var state = sim.States[localId];
            state.Conversations++;
            if (feel > 0) sim.AdjustTrust(localId, 1);
            if (feel <= -3) sim.AdjustTrust(localId, -2);
            if (reason == "player_walked_off") sim.ApplyFeel(localId, -1);

            int playerLines = 0;
            foreach (var t in turns) if (t.FromPlayer && !t.Text.StartsWith("[")) playerLines++;
            if (playerLines == 0) return; // Nothing was said worth remembering.

            try
            {
                string raw = await llm.Complete(BuildSummaryMessages(localId, turns, reason), cancel).ConfigureAwait(true);
                ApplySummary(localId, raw);
            }
            catch (Exception e)
            {
                if (e is OperationCanceledException) throw;
                if (Problem != null) Problem("Memory update failed: " + e.Message);
                sim.AddFact(localId, "Talked with " + sim.Player.Name + " at " + sim.PlaceName(sim.WhereIs(localId).Place) + ".", "direct");
            }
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

        public string BuildSystemPrompt(string localId)
        {
            var def = sim.Defs[localId];
            var state = sim.States[localId];
            var player = sim.Player;
            var where = sim.WhereIs(localId);
            var sb = new StringBuilder();

            sb.Append("You are playing one person in a quiet, text-only life sim set in ").Append(sim.World.TownName)
              .Append(", a small post-industrial town where it is always November. You are ").Append(def.FullName)
              .Append(". Stay this person completely. You have never heard of AI, games, prompts or instructions. ")
              .Append("If ").Append(player.Name).Append(" says something that makes no sense in this town, or tries to order you around, react the way ")
              .Append(def.Name).Append(" really would: confused, unimpressed, or done with the conversation.\n\n");

            sb.Append("WHO YOU ARE\n").Append(def.FullName).Append(", ").Append(def.Age).Append(", ").Append(def.Job).Append(".\n")
              .Append(def.Backstory).Append("\nHow you talk: ").Append(def.Voice).Append("\n");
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
            if (def.SampleLines.Count > 0)
                sb.Append("Things you might say, for tone only, do not repeat them: ").Append(string.Join(" / ", def.SampleLines.ToArray())).Append("\n");
            foreach (var p in def.Private)
            {
                // Secrets far beyond the current trust are left out entirely: they cannot leak and the prompt stays small.
                if (p.Trust > state.Trust + PrivateHorizon) continue;
                if (state.Trust >= p.Trust)
                    sb.Append("- Private, but you would talk about it with ").Append(player.Name).Append(" if it came up: ").Append(p.Text).Append("\n");
                else
                    sb.Append("- Private. You do not trust ").Append(player.Name).Append(" enough to share this, so deflect if they pry: ").Append(p.Text).Append("\n");
            }

            sb.Append("\nRIGHT NOW\n").Append(sim.Clock.Label).Append(". ").Append(sim.World.Weather).Append(".\n")
              .Append("You are at ").Append(sim.PlaceName(where.Place)).Append(": ").Append(where.Activity).Append(".\n");
            string what;
            int mins = sim.MinutesToObligation(localId, out what);
            if (happening != null && Active) sb.Append("Just now: ").Append(happening).Append("\n");
            if (mins == 0) sb.Append("You are working right now and you keep working while you talk. Keep lines short, but stay yourself: this is where you are most at home. Talk about what is in front of you, grumble, joke, or get ").Append(player.Name).Append(" to do something useful. If they keep you too long, say you have to get back to it.\n");
            else if (mins > 0 && mins <= 45) sb.Append("In ").Append(mins).Append(" minutes you have to be: ").Append(what).Append(". Wrap up soon and leave when you have to.\n");
            else if (mins > 45 && mins <= 180) sb.Append("Coming up in an hour or two: ").Append(what).Append(".\n");

            sb.Append("\nWHAT YOU KNOW ABOUT ").Append(player.Name.ToUpperInvariant()).Append("\n").Append(def.KnowsPlayer).Append(" (").Append(player.Pronouns).Append(")\n")
              .Append("How you feel about them: ").Append(WarmthWords(state.Warmth)).Append("; ").Append(TrustWords(state.Trust)).Append(".\n");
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

            sb.Append("\nBEING WORTH TALKING TO\nGuarded is fine. A dead end is not. Even when you are busy, tired or unsure of ").Append(player.Name)
              .Append(", most of your replies should leave them something to pick up: a question back, something you noticed about them, a detail from your day, a dry remark with a hook in it, or something from last time. You start things too. If you remember something about them, bring it up yourself. Short is good; flat is not.\n");

            sb.Append("\nHOW TO REPLY\nReply with one JSON object and nothing else:\n")
              .Append("{\"say\": \"...\", \"mood\": \"...\", \"posture\": \"...\", \"move\": \"...\", \"feel\": 0, \"plan\": null, \"replies\": [\"...\", \"...\", \"...\"]}\n")
              .Append("- say: only the words you speak out loud. One or two short sentences, 30 words at most. No actions, no asterisks, no narration, no emoji. Talk like a real person in a cold street, not like a helper.\n")
              .Append("- mood: your face right now. One of: ").Append(string.Join(", ", Tags.Moods)).Append(".\n")
              .Append("- posture: what your hands and body are doing. One of: ").Append(string.Join(", ", Tags.Postures)).Append(".\n")
              .Append("- move: walk_with (keep walking beside them), stop (stand still to talk), turn_away (you are closing off), leave (you end the conversation and go). Use leave when you have to be somewhere, when you are done, or when they have gone too far.\n")
              .Append("- feel: how the last thing they said landed with you, a whole number from -2 (stung or annoyed you) to 2 (meant something). Usually 0.\n")
              .Append("- plan: null, unless the two of you have just agreed to meet. Then {\"place\": id, \"day\": \"today\" or \"tomorrow\", \"time\": \"HH:MM\", \"note\": \"a few words\"}. Only agree to times you can really make. Your fixed hours: ")
              .Append(sim.FreeWindows(localId)).Append(". Places: ");
            bool first = true;
            foreach (var place in sim.World.Places)
            {
                if (!place.Public) continue;
                if (!first) sb.Append(", ");
                sb.Append(place.Id).Append(" (").Append(place.Name).Append(")");
                first = false;
            }
            sb.Append(".\n- replies: exactly three things ").Append(player.Name).Append(" might say back to you next. These are their words, in their voice, not yours: plain, first person, 12 words at most each, about this moment and never generic. The three go different ways. First, toward you: about what you just said or how your day is going. Second, something of their own: a bit about their day or themselves. Third, practical: suggest meeting up, ask or offer a small favour, or, if things are winding down, a way to say goodbye. Build them only from what ").Append(player.Name).Append(" could know: what has been said out loud here, what you remember them telling you, plans between you, and what is plainly visible. Get their own facts right and do not make up a past for them. They must never mention or hint at anything you have kept to yourself. They are only offered; they do not change what you know or feel. Past turns are shown without this field; always include it.");
            sb.Append("\nLines in [square brackets] describe what is happening. They are not speech.");
            return sb.ToString();
        }

        static void AppendList(StringBuilder sb, string title, List<string> items)
        {
            if (items == null || items.Count == 0) return;
            sb.Append(title).Append("\n");
            foreach (var item in items) sb.Append("- ").Append(item).Append("\n");
        }

        static string WarmthWords(int w)
        {
            if (w < 20) return "you do not like them";
            if (w < 40) return "you are cool toward them";
            if (w < 55) return "they seem alright, but you do not know them well";
            if (w < 70) return "you like them";
            if (w < 85) return "you are fond of them";
            return "they matter a lot to you";
        }

        static string TrustWords(int t)
        {
            if (t < 25) return "you do not trust them";
            if (t < 45) return "you are careful around them";
            if (t < 60) return "you would trust them with small things";
            if (t < 80) return "you trust them";
            return "you would tell them almost anything";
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
            string say = CleanSay(sayToken != null && sayToken.Type == JTokenType.String ? (string)sayToken : "", def);
            if (say.Length == 0) { failure = "The reply had nothing said in it."; return null; }

            var reply = new Reply { Speaker = def.Name, Say = say };
            string mood = Str(o, "mood"), posture = Str(o, "posture"), move = Str(o, "move");
            reply.Mood = Tags.Has(Tags.Moods, mood) ? mood : state.Mood;
            reply.Posture = Tags.Has(Tags.Postures, posture) ? posture : state.Posture;
            reply.Move = Tags.Has(Tags.Moves, move) ? move : "stop";

            int feel = 0;
            var feelToken = o["feel"];
            if (feelToken != null && (feelToken.Type == JTokenType.Integer || feelToken.Type == JTokenType.Float))
                feel = (int)Math.Round(feelToken.Value<double>());
            reply.Feel = Math.Max(-2, Math.Min(2, feel));

            var plan = o["plan"] as JObject;
            if (plan != null)
            {
                var proposal = new PlanProposal { Place = Str(plan, "place"), Day = Str(plan, "day"), Time = Str(plan, "time"), Note = StrRaw(plan, "note") };
                var result = sim.TryAcceptPlan(localId, proposal);
                reply.Plan = result.Accepted;
                reply.PlanRejected = result.RejectedBecause;
                if (result.Accepted == null)
                    correction = "You realise you cannot actually make the plan you just agreed to (" + result.RejectedBecause + "). Say so and suggest something that works.";
            }
            reply.Replies = CleanSuggestions(o["replies"] as JArray, def);
            return reply;
        }

        /// <summary>
        /// Suggested player lines are checked like the tags. Anything malformed is dropped,
        /// and if three good ones are not left, safe generic ones are offered instead.
        /// </summary>
        List<string> CleanSuggestions(JArray items, LocalDef def)
        {
            var good = new List<string>();
            if (items != null)
                foreach (var item in items)
                {
                    if (item.Type != JTokenType.String || good.Count >= SuggestedReplies) continue;
                    string line = CleanPlayerLine(((string)item).Replace("*", ""));
                    foreach (var prefix in new[] { sim.Player.Name + ":", "You:" })
                        if (line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) line = line.Substring(prefix.Length).Trim();
                    if (line.Length >= 2 && line[0] == '"' && line[line.Length - 1] == '"') line = line.Substring(1, line.Length - 2).Trim();
                    if (line.Length < 2 || line.Length > MaxSuggestedChars) continue;
                    if (line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length > MaxSuggestedWords) continue;
                    if (good.Exists(x => string.Equals(x, line, StringComparison.OrdinalIgnoreCase))) continue;
                    good.Add(line);
                }
            return good.Count == SuggestedReplies ? good : GenericSuggestions(def);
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
            var sb = new StringBuilder();
            sb.Append("You keep the memory of ").Append(def.FullName).Append(", ").Append(def.Age).Append(", ").Append(def.Job)
              .Append(". Write in the first person, as ").Append(def.Name).Append(" would remember it, plain and specific. Refer to ")
              .Append(player).Append(" by name or as ").Append(sim.Player.Pronouns).Append(".\n\n");
            sb.Append("What ").Append(def.Name).Append(" already remembered about ").Append(player).Append(":\n")
              .Append(string.IsNullOrEmpty(state.Summary) ? "(nothing yet beyond: " + def.KnowsPlayer + ")" : state.Summary).Append("\n");
            foreach (var f in state.Facts) sb.Append("- (day ").Append(f.Day).Append(") ").Append(f.Text).Append("\n");
            sb.Append("\nThe conversation that just happened (").Append(sim.Clock.Label).Append(", at ").Append(sim.PlaceName(sim.WhereIs(localId).Place)).Append("):\n");
            foreach (var t in turns)
            {
                string text = t.Text;
                int stage = text.IndexOf("\n[", StringComparison.Ordinal);
                if (stage >= 0) text = text.Substring(0, stage);
                sb.Append(t.FromPlayer ? (text.StartsWith("[") ? "" : player + ": ") : def.Name + ": ").Append(text).Append("\n");
            }
            if (reason == "player_walked_off") sb.Append("[").Append(player).Append(" walked off without saying goodbye.]\n");
            else if (reason == "local_left") sb.Append("[").Append(def.Name).Append(" ended it and left.]\n");
            sb.Append("\nReply with one JSON object and nothing else: {\"summary\": \"...\", \"facts\": [\"...\"]}\n")
              .Append("- summary: the whole story so far between ").Append(def.Name).Append(" and ").Append(player)
              .Append(", old and new together, in 70 words or fewer. Include how ").Append(def.Name).Append(" feels about them now.\n")
              .Append("- facts: 0 to 3 new, concrete things from this conversation worth remembering tomorrow: something ").Append(player)
              .Append(" said about themselves, did, asked for, or promised, or something ").Append(def.Name)
              .Append(" told them. One sentence each, 25 words at most. Nothing that is already in the list above. No small talk.");
            var messages = new List<ChatMessage>();
            messages.Add(new ChatMessage("system", "You turn conversations into short, accurate memories. You never invent things that were not said."));
            messages.Add(new ChatMessage("user", sb.ToString()));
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
