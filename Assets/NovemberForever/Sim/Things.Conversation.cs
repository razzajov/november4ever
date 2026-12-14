using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace NovemberForever.Sim
{
    public sealed partial class ResidentSim
    {
        /// <summary>A plain-language note for the on-screen log, from a rule that lives outside this class.</summary>
        public void Remark(string text) { Note(text); }
    }

    /// <summary>
    /// Things in a conversation: what each can see in the other's hands, what the player said they
    /// would bring, the moment something is handed over, and the "offer" tag. The model proposes
    /// an offer; Things.TryOffer decides whether it stands.
    /// </summary>
    public sealed partial class ConversationEngine
    {
        /// <summary>Something that has just happened, to open the next conversation with in place of the usual opener.</summary>
        string stageNext;

        Things Carried { get { return Game == null ? null : Game.Things; } }

        /// <summary>
        /// Something happens between the two mid-conversation that is not speech, such as a coffee
        /// changing hands. The local answers it like any other turn. what is plain words, no brackets.
        /// </summary>
        public Task<Reply> Happens(string what, CancellationToken cancel = default(CancellationToken))
        {
            if (!Active) throw new InvalidOperationException("Not in a conversation");
            sim.NotePlayerWith(LocalId);
            return Exchange(Staged(what), null, cancel);
        }

        /// <summary>The next Begin opens with this having just happened: the player walked up and held something out.</summary>
        public void HappensFirst(string what) { stageNext = Staged(what); }

        string TakeStage()
        {
            string s = stageNext;
            stageNext = null;
            return s;
        }

        static string Staged(string what)
        {
            what = (what ?? "").Trim().Replace("\n", " ");
            return what.StartsWith("[") ? what : "[" + what + "]";
        }

        /// <summary>The stage line for a hand-over, written to the local, from what the game decided.</summary>
        public string HandOverWords(string localId, GiveResult result, string fromPlace = null)
        {
            if (result == null || result.Item == null || result.Problem != null) return null;
            var w = Templates.Wording;
            var v = BaseValues(sim.Defs[localId]);
            if (!result.Taken) return PromptTemplates.Fill(w.HandOverDeclined, v, "thing", result.Item.Name, "why", result.Why);
            string notes = (result.Cold ? w.HandOverCold : "") + (result.Kept != null ? w.HandOverKept : "")
                + (result.Cold ? "" : result.Liked ? w.HandOverLiked : result.Warmth <= 0 ? w.HandOverNotLiked : "");
            string from = string.IsNullOrEmpty(fromPlace) ? "" : " from " + sim.PlaceName(fromPlace);
            return PromptTemplates.Fill(w.HandOver, v, "thing", result.Item.Name, "from", from, "notes", notes);
        }

        /// <summary>What is plainly in each other's hands, for the "right now" part of the prompt.</summary>
        string InHandsLines(string localId, Dictionary<string, string> v)
        {
            var things = Carried;
            if (things == null) return "";
            var sb = new StringBuilder();
            string inHands = things.InHandsWords();
            if (inHands.Length > 0) sb.Append(PromptTemplates.Fill(Templates.Wording.PlayerHolding, v, "things", inHands)).Append("\n");
            var holding = things.HeldBy(localId);
            if (holding != null) sb.Append(PromptTemplates.Fill(Templates.Wording.YouHold, v, "thing", things.Settings.Item(holding.Item).Name)).Append("\n");
            return sb.ToString();
        }

        /// <summary>What the player said they would bring and has not yet, for the "about the player" part of the prompt.</summary>
        string OfferLines(string localId, Dictionary<string, string> v)
        {
            var things = Carried;
            if (things == null) return "";
            var sb = new StringBuilder();
            foreach (var offer in things.OpenOffers(localId))
            {
                var item = things.Settings.Item(offer.Item);
                if (item != null) sb.Append(PromptTemplates.Fill(Templates.Wording.OfferOpen, v, "thing", item.Name, "by", things.ByWords(offer.ByAbs))).Append("\n");
            }
            return sb.ToString();
        }

        /// <summary>The rule for the "offer" tag, with what can be brought. Empty when nothing is sold anywhere.</summary>
        string OfferRule(Dictionary<string, string> v)
        {
            var things = Carried;
            if (things == null || things.Settings.Items.Count == 0) return "";
            var ids = new List<string>();
            foreach (var item in things.Settings.Items) ids.Add(item.Id);
            return "\n" + PromptTemplates.Fill(Templates.Wording.OfferRule, v, "items", string.Join(", ", ids.ToArray()));
        }

        /// <summary>
        /// Reads "offer", or "bring" inside a plan. Shape is checked here; whether it stands is for
        /// Things.TryOffer. Something to bring along to a plan only counts when the plan itself stood.
        /// </summary>
        void ParseOffer(JObject o, JObject plan, string localId, Reply reply)
        {
            var things = Carried;
            if (things == null) return;
            string item = null, when = null;
            Commitment forPlan = null;
            var bring = plan == null ? null : plan["bring"];
            var offer = o["offer"] as JObject;
            if (bring != null && bring.Type == JTokenType.String)
            {
                if (reply.Plan == null) { reply.Notes.Add("bring ignored: the plan it went with was not accepted."); return; }
                item = (string)bring;
                forPlan = reply.Plan;
            }
            else if (offer != null)
            {
                item = Str(offer, "item");
                when = Str(offer, "when");
            }
            else
            {
                var token = o["offer"];
                if (token != null && token.Type != JTokenType.Null) reply.Notes.Add("offer was not in the right shape, so it was ignored.");
                return;
            }
            string rejected;
            reply.Offer = things.TryOffer(localId, item, when, forPlan, out rejected);
            if (reply.Offer == null) reply.Notes.Add("offer ignored: " + rejected + ".");
            else reply.Notes.Add("offer recorded: " + things.Settings.Item(reply.Offer.Item).Name + ", " + things.ByWords(reply.Offer.ByAbs) + ".");
        }
    }
}
