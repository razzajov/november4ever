using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Locals hearing what is said near them. When the player's conversation ends, the nearest
    /// locals who were in earshot make something of it. Locals standing together now and then
    /// say one of their written lines to each other, out loud, and whoever else is near hears that too.
    /// Only the player's own conversations cost a model call for a bystander; locals overhearing locals is noted by rule.
    /// The simulation decides what anybody thinks; this only decides who was close enough.
    /// </summary>
    public sealed partial class GameRoot
    {
        /// <summary>How far away, in metres, someone can still catch a conversation.</summary>
        public const float EarshotRange = 9f;
        /// <summary>Locals talk to each other only this close to the player, so somebody is there to hear it. In observer mode, to whoever the camera is on.</summary>
        const float ChatterRange = 14f;
        const float ChatterCheckSeconds = 3f, ChatterAnswerSeconds = 3.5f;
        float nextChatterCheck;
        LocalExchange pendingAnswer;
        float pendingAnswerAt;

        /// <summary>Visible locals within earshot of a spot, nearest first, leaving out the ones talking.</summary>
        List<LocalActor> InEarshotOf(Vector3 spot, ICollection<string> leaveOut)
        {
            var near = new List<LocalActor>();
            foreach (var actor in Locals)
            {
                if (!actor.Visible || actor.InConversation || leaveOut.Contains(actor.Id)) continue;
                if (Session.Residents.IsAsleep(actor.Id, Session.Clock.AbsMinute)) continue;
                if (Vector3.Distance(spot, actor.transform.position) <= EarshotRange) near.Add(actor);
            }
            near.Sort((a, b) => Vector3.Distance(spot, a.transform.position).CompareTo(Vector3.Distance(spot, b.transform.position)));
            if (near.Count > ConversationEngine.MaxOverhearListeners) near.RemoveRange(ConversationEngine.MaxOverhearListeners, near.Count - ConversationEngine.MaxOverhearListeners);
            return near;
        }

        /// <summary>The player's conversation with actor has just ended. Whoever was near enough reacts to it.</summary>
        void OverhearConversation(LocalActor actor, List<Turn> turns)
        {
            var heard = Session.Conversation.HeardFrom(actor.Id, turns);
            int playerLines = 0;
            foreach (var t in turns) if (t.FromPlayer && !(t.Text ?? "").StartsWith("[")) playerLines++;
            if (playerLines == 0 || heard.Count == 0) return;   // a walk-up with nothing said is not worth a thought
            Vector3 middle = (Player.transform.position + actor.transform.position) * 0.5f;
            string place = Session.Residents.WhereIs(actor.Id).Place;
            foreach (var listener in InEarshotOf(middle, new[] { actor.Id }))
                React(listener, place, heard, true, new[] { actor.Id });
        }

        async void React(LocalActor listener, string place, List<HeardLine> heard, bool playerSpoke, string[] speakers)
        {
            OverhearReaction r;
            try { r = await Session.Conversation.Overhear(listener.Id, place, heard, playerSpoke, speakers); }
            catch (Exception e) { Debug.LogException(e); return; }
            if (r.Failed || r.Aside == null) return;
            // A mutter only shows when the player could hear it and nothing else is being said.
            bool close = listener.Visible && Vector3.Distance(ListenPoint, listener.transform.position) <= EarshotRange;
            if (close && Partner == null && Greeter == null && !Waiting && pendingAnswer == null)
                ShowSubtitle(listener.Def.Name + " (under their breath)", r.Aside, false);
        }

        /// <summary>Now and then, two locals near the player say something to each other.</summary>
        void UpdateLocalChatter()
        {
            if (pendingAnswer != null)
            {
                if (Time.unscaledTime < pendingAnswerAt) return;
                var ex = pendingAnswer;
                pendingAnswer = null;
                if (Partner == null && Greeter == null) ShowSubtitle(Session.Residents.Defs[ex.To].Name + " to " + Session.Residents.Defs[ex.From].Name, ex.Answer, false);
                Session.Watch.Said(ex.To, ex.From, ex.PlaceId, ex.Answer);
                return;
            }
            if (Time.unscaledTime < nextChatterCheck) return;
            nextChatterCheck = Time.unscaledTime + ChatterCheckSeconds;
            // Never over the player's own conversation, a hello or a menu.
            if (Partner != null || Greeter != null || Waiting || Typing || WaitPlace != null || ListOpen || PhoneOpen || MapOpen) return;

            var byPlace = new Dictionary<string, List<string>>();
            foreach (var actor in Locals)
            {
                if (!actor.Visible || actor.InConversation) continue;
                if (Vector3.Distance(ListenPoint, actor.transform.position) > ChatterRange) continue;
                string place = Session.Residents.WhereIs(actor.Id).Place;
                List<string> here;
                if (!byPlace.TryGetValue(place, out here)) byPlace[place] = here = new List<string>();
                here.Add(actor.Id);
            }
            foreach (var kv in byPlace)
            {
                // What they have written to say to each other first; failing that, a word about the weather.
                var ex = Session.Conversation.TryLocalExchange(kv.Key, kv.Value) ?? Session.Idle.SmallTalk(kv.Key, kv.Value);
                if (ex == null) continue;
                var from = Find(ex.From);
                var to = Find(ex.To);
                if (from == null || to == null) return;
                ShowSubtitle(from.Def.Name + " to " + to.Def.Name, ex.Line, false);
                Session.Watch.Said(ex.From, ex.To, ex.PlaceId, ex.Line);
                if (!string.IsNullOrEmpty(ex.Answer)) { pendingAnswer = ex; pendingAnswerAt = Time.unscaledTime + ChatterAnswerSeconds; }
                // Seen talking is talking: it counts between the two of them like any other meeting.
                Session.Town.SawTogether(ex.From, ex.To, ex.PlaceId);
                from.LookAtFor(to.transform.position, 4f);
                to.LookAtFor(from.transform.position, 6f);
                // Idle small talk is only dressing: nobody makes anything of it, so it costs no model call.
                if (ex.Generic) return;
                Vector3 middle = (from.transform.position + to.transform.position) * 0.5f;
                var heard = ex.Heard(Session.Residents);
                foreach (var listener in InEarshotOf(middle, new[] { ex.From, ex.To }))
                    React(listener, ex.PlaceId, heard, false, new[] { ex.From, ex.To });
                return;   // one exchange at a time
            }
        }

        LocalActor Find(string id)
        {
            foreach (var actor in Locals) if (actor.Id == id) return actor;
            return null;
        }
    }
}
