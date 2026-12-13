using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace NovemberForever.Sim
{
    /// <summary>
    /// The big asks in a conversation: a floor for the night, leaving town together, and being told
    /// to your face that the player is going. The game decides each answer by its own rules before
    /// the local is asked, and the prompt tells the local what that answer is, so what they say
    /// matches. The local reports the ask with the "asked" tag; the game then does it for real.
    /// The wording is under talk in Data/ways_out.json.
    /// </summary>
    public sealed partial class ConversationEngine
    {
        /// <summary>The local the asks were last offered to, face to face, and which.</summary>
        string asksFor;
        readonly HashSet<string> asksOffered = new HashSet<string>();

        AskTalk Talk { get { return Game == null || Game.Leaving == null ? null : Game.Leaving.Def.Talk; } }

        /// <summary>
        /// The lines that tell the local how they answer the big asks, for the prompt. Only face to
        /// face, only in a played life, and only the asks that could come up now.
        /// </summary>
        string AskLines(string localId, Dictionary<string, string> v, bool texting)
        {
            // Prompts are built for other people too (a text, someone overhearing): those leave the asks alone.
            if (texting || LocalId != localId) return "";
            asksFor = null;
            asksOffered.Clear();
            var talk = Talk;
            if ( || talk == null || Game.Life == null || Game.Ending != null || !Game.Leaving.Active) return "";
            string town = sim.World.TownName;
            var lines = new List<string>();

            var housing = Game.Housing;
            if (housing != null && housing.NeedsFloor && housing.Host != localId)
            {
                var stay = housing.WouldHost(localId);
                if (stay.Why != "unknown")
                {
                    lines.Add(stay.Yes ? talk.StayYes : Fill.In(talk.StayNo, "why", WhyWords(talk, stay.Why, stay.Line)));
                    asksOffered.Add("stay");
                }
            }

            var along = Game.Leaving.State.Along;
            if (along == null || along.Local != localId)
            {
                var come = Game.Leaving.WouldCome(localId);
                if (come.Why != "unknown")
                {
                    lines.Add(Fill.In(come.Yes ? talk.ComeYes : talk.ComeNo, "town", town, "why", WhyWords(talk, come.Why, come.Line)));
                    asksOffered.Add("come");
                }
            }

            if (!Game.Leaving.State.Told.Contains(localId))
            {
                lines.Add(Fill.In(talk.Leaving, "town", town));
                asksOffered.Add("leaving");
            }

            if (lines.Count == 0) return "";
            asksFor = localId;
            var sb = new StringBuilder();
            sb.Append(PromptTemplates.Fill(talk.Intro, v)).Append("\n");
            foreach (var line in lines) sb.Append(PromptTemplates.Fill(line, v)).Append("\n");
            return sb.ToString();
        }

        /// <summary>Why a local says no, as they would put it to themselves.</summary>
        static string WhyWords(AskTalk talk, string why, string line)
        {
            string words;
            if (talk.Why != null && talk.Why.TryGetValue(why ?? "", out words) && !string.IsNullOrWhiteSpace(words)) return words;
            // A local's own reason ("never", "not_yet") is written for the player to read; it does as a reason here too.
            return string.IsNullOrWhiteSpace(line) ? "" : line;
        }

        /// <summary>
        /// The "asked" tag. Only an ask that was offered in this local's prompt counts. The game
        /// then does it by its own rules: the floor is given or not, the player is remembered as
        /// having told them, or the local is ready to be asked how and when.
        /// </summary>
        void ParseAsked(JObject o, string localId, Reply reply)
        {
            var token = o["asked"];
            if (token == null || token.Type == JTokenType.Null) return;
            string kind = token.Type == JTokenType.String ? ((string)token).Trim().ToLowerInvariant() : null;
            if (string.IsNullOrEmpty(kind) || kind == "none" || kind == "null") return;
            if (Game == null || asksFor != localId || !asksOffered.Contains(kind) || LocalId != localId)
            {
                reply.Notes.Add("asked '" + kind + "' ignored: it was not one of the asks offered here.");
                return;
            }
            reply.Asked = kind;
            if (kind == "leaving")
            {
                Game.Leaving.Tell(localId);
                reply.AskedYes = true;
                reply.Notes.Add("asked leaving: " + sim.Defs[localId].Name + " now knows, from the player's own mouth.");
            }
            else if (kind == "stay")
            {
                var answer = Game.Housing.AskToStay(localId);
                reply.AskedYes = answer.Yes;
                reply.AskedWhy = answer.Why;
                reply.AskedLine = answer.Line;
                reply.Notes.Add("asked stay: " + (answer.Yes ? "yes" : "no (" + answer.Why + ")") + ".");
            }
            else if (kind == "come")
            {
                var answer = Game.Leaving.WouldCome(localId);
                reply.AskedYes = answer.Yes;
                reply.AskedWhy = answer.Why;
                reply.AskedLine = answer.Line;
                reply.Notes.Add("asked come: " + (answer.Yes ? "they would go; the player is asked how and when" : "no (" + answer.Why + ")") + ".");
            }
            asksOffered.Remove(kind);
        }

        /// <summary>
        /// The player says a line with something the game has already decided attached in brackets,
        /// for the local to answer as themselves. Used when the player asks from the list.
        /// </summary>
        public Task<Reply> SayDecided(string playerLine, string decided, CancellationToken cancel = default(CancellationToken))
        {
            if (!Active) throw new InvalidOperationException("Not in a conversation");
            sim.NotePlayerWith(LocalId);
            string said = CleanPlayerLine(playerLine);
            string note = (decided ?? "").Trim().Replace("\n", " ").Replace('[', '(').Replace(']', ')');
            return Exchange(note.Length == 0 ? said : said + "\n[" + note + "]", said, cancel);
        }

        /// <summary>The bracketed note for an ask already decided: yes with what was agreed, or no with why.</summary>
        public string Decided(string localId, bool yes, string why, string line, string what = "")
        {
            var talk = Talk;
            if (talk == null || !sim.Defs.ContainsKey(localId)) return "";
            var v = BaseValues(sim.Defs[localId]);
            v["town"] = sim.World.TownName;
            return yes ? PromptTemplates.Fill(talk.DecidedYes, v, "what", what ?? "")
                       : PromptTemplates.Fill(talk.DecidedNo, v, "why", WhyWords(talk, why, line));
        }

        /// <summary>Fills one of the talk lines with the usual names.</summary>
        public string TalkLine(string localId, string template, params string[] extra)
        {
            if (string.IsNullOrEmpty(template)) return "";
            var v = sim.Defs.ContainsKey(localId ?? "") ? BaseValues(sim.Defs[localId]) : new Dictionary<string, string>();
            v["town"] = sim.World.TownName;
            return PromptTemplates.Fill(template, v, extra);
        }
    }
}
