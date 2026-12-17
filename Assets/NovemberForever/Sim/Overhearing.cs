using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace NovemberForever.Sim
{
    /// <summary>One line someone said out loud, as a bystander heard it.</summary>
    public class HeardLine
    {
        public string Speaker;
        public string Text;
    }

    /// <summary>What a bystander made of something they overheard. Already checked and applied.</summary>
    public class OverhearReaction
    {
        public string ListenerId;
        public string Think;
        public string Mood;
        /// <summary>The feel the model gave, and what the game let it count for. Always 0 when the player was not talking.</summary>
        public int Feel, FeelCounted;
        public string Remember;
        /// <summary>Something they muttered, or null. The game decides whether anyone sees it.</summary>
        public string Aside;
        /// <summary>"seek", "avoid" or "none".</summary>
        public string Intent = "none";
        public bool Failed;
        public List<string> Notes = new List<string>();
    }

    /// <summary>Two locals talking to each other out loud, with written lines. No model call.</summary>
    public class LocalExchange
    {
        public string PlaceId;
        /// <summary>Who spoke first, and who they spoke to.</summary>
        public string From, To;
        public string Line;
        /// <summary>The answer, or null when the other one has nothing written to say back.</summary>
        public string Answer;
        /// <summary>Idle small talk from idle.json, not something either of them wrote: nobody overhearing it makes anything of it.</summary>
        public bool Generic;

        public List<HeardLine> Heard(ResidentSim sim)
        {
            var heard = new List<HeardLine> { new HeardLine { Speaker = sim.Defs[From].Name, Text = Line } };
            if (!string.IsNullOrEmpty(Answer)) heard.Add(new HeardLine { Speaker = sim.Defs[To].Name, Text = Answer });
            return heard;
        }
    }

    /// <summary>
    /// Locals overhearing what is said near them, and saying things to each other out loud.
    /// A bystander's reaction is one model call that proposes a thought, a face, a small feel toward
    /// the player, something to remember and maybe a mutter. The game checks it before anything changes.
    /// </summary>
    public sealed partial class ConversationEngine
    {
        public const int MaxHeardLines = 8;
        /// <summary>At most this many bystanders react to one conversation, so a crowded diner costs a few calls, not ten.</summary>
        public const int MaxOverhearListeners = 2;
        /// <summary>How far overhearing the player can move one local's warmth in a day, either way.</summary>
        public const int OverheardFeelPerDay = 2;
        public const int MaxAsideWords = 15;
        public const int MaxOverheardLately = 4;
        /// <summary>Game minutes between two locals talking to each other anywhere near the player.</summary>
        public const double LocalExchangeGapMinutes = 15;

        /// <summary>
        /// Set by whoever owns local intentions: (local id, "seek" or "avoid", reason) to a refusal
        /// reason, or null when accepted. Left unset, an overheard intent is noted and nothing else.
        /// </summary>
        public Func<string, string, string, string> SetIntent;

        /// <summary>
        /// At most this many bystander reactions call the model in one game day. Past it, people
        /// still hear, and it is noted for them by rule, but nobody is asked what they make of it.
        /// </summary>
        public int OverhearCallsPerDay = 6;
        int overhearDay, overhearCalls;

        /// <summary>How many bystander reactions have called the model today.</summary>
        public int OverhearCallsToday { get { return overhearDay == sim.Clock.Day ? overhearCalls : 0; } }

        readonly Dictionary<string, int> exchangedDay = new Dictionary<string, int>();
        double lastExchangeAbs = -1e9;

        /// <summary>
        /// Who could have overheard people talking at this place, without a 3D world: everyone else
        /// whose schedule has them here, awake, and not the ones talking. People who know one of the
        /// speakers come first. The game narrows this down by distance when there is a world.
        /// </summary>
        public List<string> InEarshot(string placeId, params string[] speakers)
        {
            var near = new List<string>();
            foreach (var id in sim.Defs.Keys)
            {
                if (Array.IndexOf(speakers, id) >= 0 || id == LocalId) continue;
                if (sim.WhereIs(id).Place != placeId || sim.IsAsleep(id, sim.Clock.AbsMinute)) continue;
                near.Add(id);
            }
            near.Sort((a, b) =>
            {
                int ka = KnowsAny(a, speakers) ? 0 : 1, kb = KnowsAny(b, speakers) ? 0 : 1;
                return ka != kb ? ka - kb : string.CompareOrdinal(a, b);
            });
            return near;
        }

        bool KnowsAny(string localId, string[] others)
        {
            foreach (var rel in sim.Defs[localId].People)
                if (!string.IsNullOrEmpty(rel.Id) && Array.IndexOf(others, rel.Id) >= 0) return true;
            return false;
        }

        /// <summary>The lines of a conversation with the player that a bystander could have heard: spoken words only, the last few.</summary>
        public List<HeardLine> HeardFrom(string localId, List<Turn> turns)
        {
            var heard = new List<HeardLine>();
            string name = sim.Defs[localId].Name;
            foreach (var t in turns)
            {
                string text = t.Text ?? "";
                int stage = text.IndexOf("\n[", StringComparison.Ordinal);
                if (stage >= 0) text = text.Substring(0, stage);
                text = text.Trim();
                if (text.Length == 0 || text.StartsWith("[")) continue;   // the game describing things, not speech
                heard.Add(new HeardLine { Speaker = t.FromPlayer ? sim.Player.Name : name, Text = text });
            }
            if (heard.Count > MaxHeardLines) heard.RemoveRange(0, heard.Count - MaxHeardLines);
            return heard;
        }

        /// <summary>
        /// One bystander's reaction to what they overheard at placeId. speakers are the local ids
        /// who were talking; playerSpoke is true when the player was one of the voices. A failed
        /// call comes back with Failed set and changes nothing.
        /// </summary>
        public async Task<OverhearReaction> Overhear(string listenerId, string placeId, List<HeardLine> heard, bool playerSpoke, string[] speakers, CancellationToken cancel = default(CancellationToken))
        {
            var r = new OverhearReaction { ListenerId = listenerId };
            var state = sim.States[listenerId];
            if (heard == null || heard.Count == 0) { r.Failed = true; r.Notes.Add("nothing was heard"); return r; }
            // Locals talking among themselves are never worth a model call: what was heard is noted by rule.
            if (!playerSpoke)
            {
                r.Failed = true;
                r.Notes.Add("no model call: " + sim.Player.Name + " was not part of this.");
                if (Game != null && Game.Town != null && speakers != null)
                    for (int i = 0; i < heard.Count && i < speakers.Length; i++)
                        if (Game.Town.Overheard(listenerId, speakers[i], placeId, heard[i].Text)) break;
                return r;
            }
            if (overhearDay != sim.Clock.Day) { overhearDay = sim.Clock.Day; overhearCalls = 0; }
            if (overhearCalls >= OverhearCallsPerDay)
            {
                r.Failed = true;
                r.Notes.Add("no model call: bystanders have already reacted " + OverhearCallsPerDay + " times today.");
                return r;
            }
            overhearCalls++;
            if (Templates == null) ReloadTemplates();
            string who = SpeakersText(speakers, playerSpoke);
            var trace = new Trace { Kind = "overheard", LocalId = listenerId, When = sim.Clock.Label };

            JObject o = null;
            string failure = null;
            for (int attempt = 0; attempt < 2 && o == null; attempt++)
            {
                try
                {
                    var messages = BuildOverhearMessages(listenerId, placeId, heard, playerSpoke, who);
                    trace.SystemPrompt = messages[0].Content;
                    trace.PlayerText = messages[messages.Count - 1].Content;
                    string raw = await llm.Complete(messages, cancel).ConfigureAwait(true);
                    trace.RawReplies.Add(raw ?? "");
                    o = ExtractObject(raw);
                    if (o == null) failure = "The reply was not a JSON object.";
                    else if (string.IsNullOrEmpty(StrRaw(o, "think"))) { o = null; failure = "The reply had no thought in it."; }
                }
                catch (OperationCanceledException) { throw; }
                catch (LlmException e) { failure = e.Message; }
                catch (Exception e) { failure = "Unexpected error: " + e.GetType().Name; }
                if (o == null) trace.Notes.Add("Attempt " + (attempt + 1) + " could not be used: " + failure);
            }

            if (o == null)
            {
                r.Failed = true;
                r.Notes.Add("Both attempts failed, so they made nothing of it and nothing about them changed.");
                if (Problem != null) Problem(failure);
            }
            else ApplyOverheard(r, o, playerSpoke, who, placeId);

            trace.Notes.AddRange(r.Notes);
            trace.Result = r.Failed ? "(no reaction)" : "thought: " + r.Think + (r.Aside != null ? "\n" + sim.Defs[listenerId].Name + " (aside): " + r.Aside : "")
                + "\n[mood " + r.Mood + ", feel " + r.Feel + " counted " + r.FeelCounted + ", intent " + r.Intent + "]"
                + (r.Remember != null ? "\nremembers: " + r.Remember : "")
                + "\nnow: warmth " + state.Warmth + ", trust " + state.Trust;
            Publish(trace);

            var last = heard[heard.Count - 1];
            Thoughts.Add(new ThoughtEntry
            {
                LocalId = listenerId, When = trace.When, Overheard = who + " at " + sim.PlaceName(placeId),
                After = last.Speaker + ": " + last.Text, Say = r.Aside ?? "", Think = r.Think ?? "", Mood = r.Mood ?? state.Mood,
                Feel = r.Feel, FeelCounted = r.FeelCounted, WarmthBefore = state.Warmth - r.FeelCounted,
                Warmth = state.Warmth, Trust = state.Trust, Failed = r.Failed, Notes = new List<string>(r.Notes),
            });
            return r;
        }

        void ApplyOverheard(OverhearReaction r, JObject o, bool playerSpoke, string who, string placeId)
        {
            string id = r.ListenerId;
            var def = sim.Defs[id];
            var state = sim.States[id];

            r.Think = ResidentSim.Clip(StrRaw(o, "think").Replace("\n", " "), MaxThinkChars);
            string mood = Str(o, "mood");
            r.Mood = Tags.Has(Tags.Moods, mood) ? mood : state.Mood;
            if (r.Mood != mood) r.Notes.Add("mood '" + (mood ?? "(missing)") + "' is not a mood, so it stayed '" + r.Mood + "'.");
            state.Mood = r.Mood;

            int feel = 0;
            var feelToken = o["feel"];
            if (feelToken != null && (feelToken.Type == JTokenType.Integer || feelToken.Type == JTokenType.Float))
                feel = (int)Math.Round(feelToken.Value<double>());
            r.Feel = Math.Max(-1, Math.Min(1, feel));
            if (r.Feel != feel) r.Notes.Add("feel " + feel + " was outside -1 to 1, so it became " + r.Feel + ".");
            if (!playerSpoke && r.Feel != 0) { r.Notes.Add("feel " + r.Feel + " ignored: " + sim.Player.Name + " was not one of the voices."); r.Feel = 0; }
            if (r.Feel != 0)
            {
                if (state.OverheardFeelDay != sim.Clock.Day) { state.OverheardFeelDay = sim.Clock.Day; state.OverheardFeelTotal = 0; }
                int room = OverheardFeelPerDay - Math.Abs(state.OverheardFeelTotal);
                r.FeelCounted = Math.Max(-room, Math.Min(room, r.Feel));
                if (r.FeelCounted != r.Feel) r.Notes.Add("feel " + r.Feel + " counted as " + r.FeelCounted + ": overhearing can only move warmth so far in a day.");
                state.OverheardFeelTotal += r.FeelCounted;
                sim.ApplyFeel(id, r.FeelCounted);
            }

            string remember = StrRaw(o, "remember");
            if (!string.IsNullOrEmpty(remember))
            {
                remember = remember.Replace("\n", " ").Trim();
                if (remember.Length < 8) r.Notes.Add("remember was too short to mean anything, dropped.");
                else
                {
                    r.Remember = ResidentSim.Clip(remember, 200);
                    if (playerSpoke)
                    {
                        // About the player: a fact like any other, which can travel with the four o'clock gossip.
                        sim.AddFact(id, "Overheard " + who + " at " + sim.PlaceName(placeId) + ": " + r.Remember, "overheard");
                    }
                    else
                    {
                        state.Overheard.Add("Day " + sim.Clock.Day + ", " + who + " at " + sim.PlaceName(placeId) + ": " + r.Remember);
                        while (state.Overheard.Count > MaxOverheardLately) state.Overheard.RemoveAt(0);
                    }
                }
            }

            string aside = StrRaw(o, "aside");
            if (!string.IsNullOrEmpty(aside))
            {
                string said = CleanSay(aside, def);
                int words = said.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
                if (said.Length == 0) { }
                else if (words > MaxAsideWords) r.Notes.Add("aside was more than " + MaxAsideWords + " words, so they kept it to themselves: " + ResidentSim.Clip(said, 60));
                else r.Aside = said;
            }

            string intent = Str(o, "intent") ?? "none";
            if (intent != "seek" && intent != "avoid" && intent != "none") { r.Notes.Add("intent '" + intent + "' is not an intent, so it became 'none'."); intent = "none"; }
            if (intent != "none" && !playerSpoke) { r.Notes.Add("intent '" + intent + "' ignored: " + sim.Player.Name + " was not one of the voices."); intent = "none"; }
            r.Intent = intent;
            if (intent != "none")
            {
                string reason = "overheard " + who + ": " + r.Think;
                if (SetIntent == null) r.Notes.Add("wants to " + intent + " " + sim.Player.Name + "; nothing acts on that yet.");
                else
                {
                    string refused = SetIntent(id, intent, reason);
                    r.Notes.Add(refused == null ? "intent " + intent + " accepted." : "intent " + intent + " refused: " + refused + ".");
                    if (refused != null) r.Intent = "none";
                }
            }
        }

        string SpeakersText(string[] speakers, bool playerSpoke)
        {
            var names = new List<string>();
            if (playerSpoke) names.Add(sim.Player.Name);
            foreach (var s in speakers) if (sim.Defs.ContainsKey(s)) names.Add(sim.Defs[s].Name);
            if (names.Count == 0) return "someone";
            if (names.Count == 1) return names[0] + " talking";
            return names[0] + " talking with " + string.Join(" and ", names.GetRange(1, names.Count - 1).ToArray());
        }

        List<ChatMessage> BuildOverhearMessages(string listenerId, string placeId, List<HeardLine> heard, bool playerSpoke, string who)
        {
            var def = sim.Defs[listenerId];
            var v = PromptValues(listenerId, -1);
            var sb = new StringBuilder();
            foreach (var h in heard) sb.Append(h.Speaker).Append(": ").Append(h.Text).Append("\n");
            v["heard"] = sb.ToString().TrimEnd('\n');
            v["heard_where"] = sim.PlaceName(placeId);
            v["speakers"] = who;
            v["about_player_heard"] = playerSpoke
                ? "how this changes how you see " + sim.Player.Name + ", a whole number from -1 (it put you off them) to 1 (it made you think better of them). 0 when it does not, which is most of the time."
                : "always 0. " + sim.Player.Name + " was not part of this.";
            string system = PromptTemplates.Fill(Templates.Overheard, v) + "\n\n" + ChildSafetyRule(def, sim.Player);
            return new List<ChatMessage>
            {
                new ChatMessage("system", system),
                new ChatMessage("user", "[You overheard " + who + ". What do you make of it?]"),
            };
        }

        // ---- Locals talking to each other ----

        /// <summary>
        /// Two locals at the same place may say one of their written lines to each other. present
        /// is who is there and could be heard (the game passes the ones near the player). Returns
        /// null when nobody says anything: each pair talks at most once a day, the player's own
        /// conversation partner is busy, and there is a gap between any two exchanges.
        /// </summary>
        public LocalExchange TryLocalExchange(string placeId, IList<string> present)
        {
            if (present == null || present.Count < 2) return null;
            if (sim.Clock.AbsMinute - lastExchangeAbs < LocalExchangeGapMinutes) return null;
            var options = new List<KeyValuePair<string, string>>();
            foreach (var a in present)
            {
                if (!Usable(a)) continue;
                foreach (var b in present)
                {
                    if (a == b || !Usable(b)) continue;
                    int day;
                    if (exchangedDay.TryGetValue(PairKey(a, b), out day) && day == sim.Clock.Day) continue;
                    if (LinesFor(a, b).Count > 0) options.Add(new KeyValuePair<string, string>(a, b));
                }
            }
            if (options.Count == 0) return null;
            var pick = options[random.Next(options.Count)];
            var said = LinesFor(pick.Key, pick.Value);
            var back = LinesFor(pick.Value, pick.Key);
            var ex = new LocalExchange
            {
                PlaceId = placeId, From = pick.Key, To = pick.Value,
                Line = said[random.Next(said.Count)],
                Answer = back.Count > 0 ? back[random.Next(back.Count)] : null,
            };
            exchangedDay[PairKey(pick.Key, pick.Value)] = sim.Clock.Day;
            lastExchangeAbs = sim.Clock.AbsMinute;
            return ex;
        }

        bool Usable(string id)
        {
            return sim.Defs.ContainsKey(id) && id != LocalId && !sim.IsAsleep(id, sim.Clock.AbsMinute);
        }

        static string PairKey(string a, string b) { return string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a; }

        /// <summary>What a has written to say to b when both are around. Lines gated on something the player must know, or naming someone absent, are left out.</summary>
        List<string> LinesFor(string a, string b)
        {
            var barks = sim.Defs[a].Barks;
            var present = barks == null ? null : barks["other_local_present"] as JObject;
            var lines = present == null ? new List<string>() : ResidentSim.BarkLines(present[b]);
            if (!string.IsNullOrEmpty(sim.AbsentName)) lines.RemoveAll(l => l.IndexOf(sim.AbsentName, StringComparison.OrdinalIgnoreCase) >= 0);
            return lines;
        }
    }
}
