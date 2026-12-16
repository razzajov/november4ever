using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Feeds a character's Animator. The player and the locals share the same parameters:
    ///   Speed (m/s), Talking, Running, Action (the whole body: 0 none, then BodyActions.Bodies: sit, lie, lean)
    ///   and Hands (the arms, over whatever the body does: 0 none, then BodyActions.HandsList).
    /// A controller only has the states its model has clips for, so everything here asks first and does
    /// nothing for what is missing: a local with no run clip walks fast, one with no lean clip stands.
    /// The walk clip is one gait cycle recorded at about 1.6 m/s, so when a body moves faster than that the
    /// whole Animator plays faster by the same ratio and the feet stay planted instead of sliding.
    /// </summary>
    public static class BodyAnimation
    {
        /// <summary>Ground speed of the shared walk clip (Kimodo walk, frames 26-57: 1.64 m per 31 frames at 30 fps).</summary>
        public const float WalkClipSpeed = 1.6f;

        /// <summary>
        /// Ground speed of the shared run clip: CMU motion capture take 09_03, frames 6-29 (the cycle in CharacterBuilder),
        /// 2.56 m in 23 frames at 30 fps = 3.34 m/s for the actor, whose hips stand 0.85 m; the locals' hips stand about
        /// 8% higher, so their stride covers about 3.6 m/s.
        /// </summary>
        public const float RunClipSpeed = 3.6f;

        /// <summary>A body starts to run above the first speed and drops back to a walk below the second.</summary>
        public const float RunAbove = 3.5f, RunBelow = 3.3f;

        /// <summary>Below this a talking body counts as standing and may gesture; above it the walk plays.</summary>
        public const float StandingSpeed = 0.25f;

        /// <summary>Speed at which the Move blend tree is all walk (the walk clip's threshold in CharacterBuilder).</summary>
        const float FullWalkSpeed = 1.4f;

        /// <summary>
        /// The shared walk clip strides about 5.5 degrees to the body's right of straight ahead (measured from the
        /// stance foot's slide on every *_anim.fbx: 4.3 to 6.8, most 5.2 to 5.6). The game moves bodies straight,
        /// so uncorrected everyone looks like they are walking a little sideways. The model is turned back by this
        /// much as the walk blends in, and returns to square when standing, sitting or talking.
        /// </summary>
        public const float WalkYawCorrection = -5.5f;

        /// <summary>The same for the run clip: it strides 1.1 degrees to the right (GaitProbe, all 43 locals: -0.2 to 2.7).</summary>
        public const float RunYawCorrection = -1.1f;

        /// <summary>The states that get a body onto a counter stool and off it, around Perch (CharacterBuilder.AddPerch).</summary>
        public const string SitDownState = "SitDown", StandUpState = "StandUp";

        /// <summary>
        /// The body action for sitting on this seat: "perch" on a stool at a counter when the body has those clips, otherwise
        /// the seat's own pose ("sit" or "lie").
        /// </summary>
        public static string BodyOn(Animator animator, Town.TownSeats.Seat seat)
        {
            if (seat == null) return BodyActions.Stand;
            if (seat.AtCounter && seat.Pose == BodyActions.Sit && Can(animator, BodyActions.Perch)) return BodyActions.Perch;
            return seat.Pose;
        }

        /// <summary>The Animator layers that carry arm actions over the body: one arm, and both.</summary>
        public const string HandLayer = "Hand", ArmsLayer = "Arms";

        /// <summary>The Animator state for a body or hands action: its name with a capital, "Sit" for "sit".</summary>
        public static string StateName(string action)
        {
            return string.IsNullOrEmpty(action) ? "" : char.ToUpperInvariant(action[0]) + action.Substring(1);
        }

        /// <summary>What one controller can do, looked up once.</summary>
        sealed class Abilities
        {
            public bool Running, Action, Hands, Sitting;
            public bool[] Body = new bool[BodyActions.Bodies.Length];
            /// <summary>For each hands action, the layer that plays it, or -1.</summary>
            public int[] HandsLayer = new int[BodyActions.HandsList.Length];
            public int Hand = -1, Arms = -1;
        }

        static readonly Dictionary<RuntimeAnimatorController, Abilities> known = new Dictionary<RuntimeAnimatorController, Abilities>();

        static Abilities Of(Animator animator)
        {
            var key = animator.runtimeAnimatorController;
            Abilities a;
            if (known.TryGetValue(key, out a)) return a;
            a = new Abilities();
            foreach (var p in animator.parameters)
            {
                if (p.name == "Running") a.Running = true;
                else if (p.name == "Action") a.Action = true;
                else if (p.name == "Hands") a.Hands = true;
                else if (p.name == "Sitting") a.Sitting = true;
            }
            for (int i = 1; i < BodyActions.Bodies.Length; i++)
                a.Body[i] = (a.Action || (a.Sitting && BodyActions.Bodies[i] == BodyActions.Sit)) && animator.HasState(0, Animator.StringToHash(StateName(BodyActions.Bodies[i])));
            a.Hand = animator.GetLayerIndex(HandLayer);
            a.Arms = animator.GetLayerIndex(ArmsLayer);
            for (int i = 0; i < BodyActions.HandsList.Length; i++)
            {
                a.HandsLayer[i] = -1;
                if (i == 0 || !a.Hands) continue;
                int state = Animator.StringToHash(StateName(BodyActions.HandsList[i]));
                if (a.Hand >= 0 && animator.HasState(a.Hand, state)) a.HandsLayer[i] = a.Hand;
                else if (a.Arms >= 0 && animator.HasState(a.Arms, state)) a.HandsLayer[i] = a.Arms;
            }
            known[key] = a;
            return a;
        }

        static bool Usable(Animator animator) { return animator != null && animator.runtimeAnimatorController != null && animator.isActiveAndEnabled; }

        /// <summary>Has this character a pose for the body action ("sit", "lie", "lean")? Standing is always there.</summary>
        public static bool Can(Animator animator, string body)
        {
            if (body == BodyActions.Stand) return true;
            if (!Usable(animator)) return false;
            int i = System.Array.IndexOf(BodyActions.Bodies, body);
            return i > 0 && Of(animator).Body[i];
        }

        /// <summary>Has this character a clip for the hands action ("smoke", "drink", ...)?</summary>
        public static bool CanHands(Animator animator, string hands)
        {
            if (!Usable(animator)) return false;
            int i = System.Array.IndexOf(BodyActions.HandsList, hands);
            return i > 0 && Of(animator).HandsLayer[i] >= 0;
        }

        public static void Drive(Animator animator, float speed, bool talking) { Drive(animator, speed, talking, BodyActions.Stand, BodyActions.NoHands); }

        /// <summary>body and hands are action names from BodyActions; anything the character cannot do is left out.</summary>
        public static void Drive(Animator animator, float speed, bool talking, string body, string hands)
        {
            if (!Usable(animator)) return;
            var can = Of(animator);
            int action = System.Array.IndexOf(BodyActions.Bodies, body);
            if (action < 0 || !can.Body[action]) action = 0;
            bool posed = action > 0;
            if (posed) speed = 0f;

            animator.SetFloat("Speed", speed);
            // The Talk state is only left when Talking goes false, so a local who starts walking mid-conversation
            // has to drop it or they glide along in the standing talk pose.
            animator.SetBool("Talking", talking && !posed && speed < StandingSpeed);
            if (can.Action) animator.SetInteger("Action", action);
            else if (can.Sitting) animator.SetBool("Sitting", posed);

            bool running = false;
            if (can.Running)
            {
                running = animator.GetBool("Running") ? speed > RunBelow : speed > RunAbove;
                animator.SetBool("Running", running);
            }
            if (running) animator.speed = Mathf.Clamp(speed / RunClipSpeed, 0.8f, 1.6f);
            else animator.speed = speed > WalkClipSpeed ? speed / WalkClipSpeed : 1f;

            float walkWeight = Mathf.Clamp01(speed / FullWalkSpeed);
            float yaw = running ? RunYawCorrection : WalkYawCorrection * walkWeight;
            animator.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            if (can.Hands)
            {
                int h = System.Array.IndexOf(BodyActions.HandsList, hands);
                int layer = h > 0 ? can.HandsLayer[h] : -1;
                animator.SetInteger("Hands", layer >= 0 ? h : 0);
                float step = Time.deltaTime * 4f;
                if (can.Hand >= 0) animator.SetLayerWeight(can.Hand, Mathf.MoveTowards(animator.GetLayerWeight(can.Hand), layer == can.Hand ? 1f : 0f, step));
                if (can.Arms >= 0) animator.SetLayerWeight(can.Arms, Mathf.MoveTowards(animator.GetLayerWeight(can.Arms), layer == can.Arms ? 1f : 0f, step));
            }
        }
    }
}
