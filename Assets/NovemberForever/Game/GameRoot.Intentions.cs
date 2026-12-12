using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Locals acting on what they think of the player, in the world. The simulation decides what
    /// each of them means to do (ResidentSim.Stance, WantsToApproach, StepAwayFromPlayer); this only
    /// tells their bodies: who walks over to talk, who looks up, who keeps their distance, who
    /// leaves when the player turns up, and how close they stand once talking.
    /// </summary>
    public sealed partial class GameRoot
    {
        const float SeekSightRange = 26f, SeekGiveUpRange = 40f, SeekReachRange = 2.1f, SeekGiveUpSeconds = 45f;
        const float AvoidNoticeRange = 9f, AvoidLeaveSeconds = 6f;

        /// <summary>The local walking over to the player on purpose, or null.</summary>
        public LocalActor Approacher { get; private set; }
        float approachStarted, intentsTick;
        readonly Dictionary<string, float> nearAvoider = new Dictionary<string, float>();

        bool PlayerBusy
        {
            get { return Observing || Partner != null || Waiting || Greeter != null || WaitPlace != null || ListOpen || PhoneOpen || MapOpen || Typing || payDue != null || menuOpen || sleeping; }
        }

        void UpdateIntentions()
        {
            var sim = Session.Residents;
            float dt = Time.unscaledDeltaTime;

            intentsTick -= dt;
            if (intentsTick <= 0f)
            {
                intentsTick = 0.5f;
                foreach (var actor in Locals)
                {
                    var state = sim.States[actor.Id];
                    actor.Stance = sim.Stance(actor.Id);
                    actor.MoodPace = state.Mood == "hurt" || state.Mood == "sigh" ? 0.8f : state.Mood == "irritated" ? 1.15f : 1f;
                    actor.TalkGap = state.Mood == "warm" || state.Warmth >= Intents.WarmFrom ? 1.15f
                        : state.Mood == "hurt" || state.Mood == "irritated" || state.Mood == "guarded" || actor.Stance == "cold" || actor.Stance == "avoid" ? 1.9f
                        : 1.45f;
                }
                if (Approacher == null && !PlayerBusy) PickApproacher();
            }

            if (Approacher != null)
            {
                var a = Approacher;
                float gap = Vector3.Distance(Player.transform.position, a.transform.position);
                bool giveUp = !a.Visible || a.InConversation || gap > SeekGiveUpRange || Time.unscaledTime - approachStarted > SeekGiveUpSeconds
                    || (Partner != null && Partner != a) || sleeping;
                if (giveUp) { a.Approaching = false; Approacher = null; }
                else if (gap < SeekReachRange && !PlayerBusy)
                {
                    a.Approaching = false;
                    Approacher = null;
                    BeginConversation(a, true);
                }
            }

            // Someone keeping away who cannot get far enough while the player hangs around leaves for home.
            foreach (var actor in Locals)
            {
                bool near = actor.Stance == "avoid" && actor.Visible && !actor.InConversation
                    && Vector3.Distance(Player.transform.position, actor.transform.position) < AvoidNoticeRange;
                if (!near) { nearAvoider.Remove(actor.Id); continue; }
                float held;
                nearAvoider.TryGetValue(actor.Id, out held);
                held += dt;
                nearAvoider[actor.Id] = held;
                if (held >= AvoidLeaveSeconds && !PlayerBusy)
                {
                    nearAvoider.Remove(actor.Id);
                    sim.StepAwayFromPlayer(actor.Id);   // Their schedule now says home; LocalActor walks them there.
                }
            }
        }

        /// <summary>The nearest local in sight who has something on their mind and the time to come over.</summary>
        void PickApproacher()
        {
            var sim = Session.Residents;
            LocalActor best = null;
            float bestGap = SeekSightRange;
            foreach (var actor in Locals)
            {
                if (!actor.Visible || actor.InConversation || actor.Stance != "seek") continue;
                float gap = Vector3.Distance(Player.transform.position, actor.transform.position);
                if (gap >= bestGap || !sim.WantsToApproach(actor.Id)) continue;
                best = actor;
                bestGap = gap;
            }
            if (best == null) return;
            Approacher = best;
            best.Approaching = true;
            approachStarted = Time.unscaledTime;
            sim.Approached(best.Id);
        }

        static string IntentWords(string kind)
        {
            return kind == Intents.Avoid ? "keep out of your way" : kind == Intents.Seek ? "come and find you" : kind == Intents.Text ? "text you" : kind;
        }

        static string StanceWords(string stance)
        {
            switch (stance)
            {
                case "seek": return "wants to talk to you, and will come over";
                case "avoid": return "keeping away from you: no hello, back turned, may leave";
                case "cold": return "cold: no glance your way, stands well back";
                case "warm": return "warm: looks up when you pass, stands close";
                default: return "neutral";
            }
        }
    }
}
