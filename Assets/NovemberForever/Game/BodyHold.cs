using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Keeps a character's model on a seat and puts what they are holding in their hand. One per body,
    /// for the player and each local. The owner moves its own transform to the seat's floor point; this
    /// then shifts the model so the hips rest on the seat whatever the character's build, measured
    /// from the hip bone each frame after the pose is applied. Call Late from LateUpdate.
    /// </summary>
    public sealed class BodyHold
    {
        /// <summary>From the hip joint down to what the body sits on, for an adult.</summary>
        const float HipToSeat = 0.11f;
        /// <summary>Where the model's origin sits against a seat when the hip bone is not known: the sit clip's seat height.</summary>
        const float SitClipSeat = 0.32f;
        /// <summary>Lying down, from the hip joint down to the mattress.</summary>
        const float HipToBed = 0.12f;

        readonly Transform model;
        readonly Animator animator;
        readonly AnimatorCullingMode culling;
        readonly BodyRig rig;
        readonly Transform shadow;
        readonly Vector3 restPosition;
        readonly Vector3 shadowRest;
        bool held;

        GameObject prop, leftProp;
        string propName = "", leftName = "";

        public BodyHold(Animator animator)
        {
            model = animator != null ? animator.transform : null;
            if (model == null) return;
            this.animator = animator;
            culling = animator.cullingMode;
            rig = model.GetComponentInChildren<BodyRig>();
            shadow = model.Find("BlobShadow");
            restPosition = model.localPosition;
            if (shadow != null) shadowRest = shadow.localPosition;
        }

        public bool HasHands { get { return rig != null && rig.RightHand != null && rig.RightForeArm != null; } }

        /// <summary>
        /// Sitting on this seat (call every frame while seated, before Late). On a counter stool with the clips for it the body
        /// gets on in its own time: Late lowers it onto the seat as the SitDown clip plays, then rests the forearms on the
        /// counter and the feet on the ring. On any other seat the hips are put on the seat at once.
        /// </summary>
        public void Seat(TownSeats.Seat seat)
        {
            if (model == null || seat == null) return;
            if (!held)
            {
                // The hips are measured from the pose, so the pose has to be there even off screen: a culled body keeps
                // its standing pose, and that would put a standing body's hips on the seat and sink the legs into the floor.
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                held = true;
                rising = false;
                lowered = contact = 0f;
                lapTried = lapTooFar = false;
                if (!measured) MeasureStanding();
            }
            this.seat = seat;
            perching = seat.AtCounter && BodyAnimation.Can(animator, BodyActions.Perch) && animator.HasState(0, Animator.StringToHash(BodyAnimation.SitDownState)) && rig != null && rig.HasContacts;
        }

        /// <summary>Put straight onto the seat, already sitting (after a warp or a load): no getting on.</summary>
        public void SettleOn(TownSeats.Seat seat)
        {
            Seat(seat);
            if (!perching) return;
            animator.SetInteger("Action", BodyActions.BodyIndex(BodyActions.Perch));
            animator.Play(BodyAnimation.StateName(BodyActions.Perch), 0, Random.value);
            contact = lowered = 1f;
        }

        /// <summary>
        /// Back on their feet. Off a counter stool the StandUp clip plays first, from the seat, while the owner already stands
        /// at the get-on point: the owner keeps still while Rising. Anything else returns to where it stands at once.
        /// </summary>
        public void Release()
        {
            if (!held || model == null) return;
            held = false;
            if (perching && seat != null && lowered > 0.05f) { rising = true; riseStart = Time.time; return; }
            EndSeat();
        }

        /// <summary>On their feet at once, with no getting up: for a warp, a load or a teleport.</summary>
        public void Drop()
        {
            if (model == null || (!held && !rising)) return;
            held = false;
            if (perching) animator.Play("Move", 0);
            EndSeat();
        }

        /// <summary>Getting up off a counter stool, and so not ready to walk yet.</summary>
        public bool Rising { get { return rising; } }
        /// <summary>How far through the getting up, 0 to 1: the owner slides from the seat to the get-on point by this.</summary>
        public float RiseProgress { get { return rising ? 1f - lowered : 1f; } }

        void EndSeat()
        {
            rising = false;
            seat = null;
            Report = null;
            contact = 0f;
            animator.cullingMode = culling;
            model.localPosition = restPosition;
            model.localRotation = Quaternion.identity;
            if (shadow != null) { shadow.gameObject.SetActive(true); shadow.localPosition = shadowRest; }
        }

        /// <summary>How this body sits at a counter (from the data: BodyActionSettings.SitterFor). Set once by the owner.</summary>
        public Sitter Style;

        /// <summary>The last counter contacts, for checks: gaps in metres, the lean and the head's pitch in degrees.</summary>
        public ContactReport Report { get; private set; }

        public sealed class ContactReport
        {
            public float Lean, HeadPitch, Weight, Reach, LapTry;
            public float RightElbowGap = float.NaN, RightWristGap = float.NaN, LeftElbowGap = float.NaN, LeftWristGap = float.NaN, LapGap = float.NaN;
            public float RightFootGap = float.NaN, LeftFootGap = float.NaN;
            public string RightFoot = "", LeftFoot = "";
            public override string ToString()
            {
                System.Func<float, string> f = v => float.IsNaN(v) ? "-" : v.ToString("0.000");
                return "reach " + Reach.ToString("0.00") + ", lean " + Lean.ToString("0") + ", head " + HeadPitch.ToString("0.0") + ", elbows R " + f(RightElbowGap) + " L " + f(LeftElbowGap)
                     + ", wrists R " + f(RightWristGap) + " L " + f(LeftWristGap) + ", lap " + f(LapGap) + " (tried " + f(LapTry) + ")"
                     + ", feet R " + RightFoot + " " + f(RightFootGap) + " L " + LeftFoot + " " + f(LeftFootGap) + ", weight " + Weight.ToString("0.00");
            }
        }

        TownSeats.Seat seat;
        bool perching, rising;
        float riseStart, contact, lowered;
        float footRest = 0.085f;
        Vector3 headForward = Vector3.forward;     // the head's own axis that points ahead when standing, in the head's space

        bool measured;
        Vector3 standHips;      // where the hips are over the standing place, in the owner's space

        /// <summary>While standing about: where the hips are, how high the ankles stand, and which way the head looks.</summary>
        void MeasureStanding()
        {
            if (rig == null || rig.Hips == null) return;
            standHips = model.parent != null ? Quaternion.Inverse(model.parent.rotation) * (rig.Hips.position - model.parent.position) : rig.Hips.position;
            float floor = model.parent != null ? model.parent.position.y : model.position.y;
            if (rig.LeftFoot != null && rig.RightFoot != null)
            {
                float f = Mathf.Min(rig.LeftFoot.position.y, rig.RightFoot.position.y) - floor;
                if (f > 0.02f && f < 0.2f) footRest = f;
            }
            if (rig.HeadForward.sqrMagnitude > 0.5f) headForward = rig.HeadForward;
            else if (rig.Head != null) headForward = Quaternion.Inverse(rig.Head.rotation) * Flat(model.forward).normalized;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
        static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }

        /// <summary>0 standing, 1 down on the seat: from where the Animator is in SitDown or StandUp.</summary>
        float Lowered()
        {
            if (!perching) return held ? 1f : 0f;
            var cur = animator.GetCurrentAnimatorStateInfo(0);
            bool moving = animator.IsInTransition(0);
            var next = moving ? animator.GetNextAnimatorStateInfo(0) : cur;
            int perch = Animator.StringToHash(BodyAnimation.StateName(BodyActions.Perch));
            int down = Animator.StringToHash(BodyAnimation.SitDownState), up = Animator.StringToHash(BodyAnimation.StandUpState);
            // Blending into one of the two, its clip is already running: go by that, or there is a jump when the blend ends.
            var at = moving && (next.shortNameHash == up || next.shortNameHash == down) ? next : cur;
            if (at.shortNameHash == down) return Smooth(at.normalizedTime);
            if (at.shortNameHash == up) return 1f - Smooth(at.normalizedTime);
            return at.shortNameHash == perch ? 1f : 0f;
        }

        /// <summary>Where the model goes: its standing place, the seat, or in between while getting on and off.</summary>
        void Place()
        {
            if (seat == null) return;
            // Never faster than a third of a second from one to the other, so a change of mind half way down does not jump.
            lowered = perching ? Mathf.MoveTowards(lowered, Lowered(), Time.deltaTime * 3f) : Lowered();
            float k = lowered;
            if (rising)
            {
                var cur = animator.GetCurrentAnimatorStateInfo(0);
                bool done = !animator.IsInTransition(0) && cur.shortNameHash != Animator.StringToHash(BodyAnimation.StandUpState)
                            && cur.shortNameHash != Animator.StringToHash(BodyAnimation.StateName(BodyActions.Perch));
                if (done || Time.time - riseStart > 3f) { EndSeat(); return; }
            }
            bool lying = seat.Pose == TownSeats.Lie;
            float wanted = perching && Style != null && Style.Turn.HasValue ? Style.Turn.Value : 0f;
            // With both forearms down after all, less of a turn, or the far arm is left stretching for the counter.
            if (lapTooFar) wanted = bothTurn;
            turnNow = contact > 0f ? Mathf.MoveTowards(turnNow, wanted, Time.deltaTime * 40f) : wanted;
            float turn = turnNow;
            model.localRotation = Quaternion.Euler(0f, -turn * k, 0f);
            Vector3 rest = model.parent != null ? model.parent.TransformPoint(restPosition) : restPosition;
            Vector3 top = seat.Position + Vector3.up * seat.Height;
            if (rig != null && rig.Hips != null)
            {
                Vector3 seated = top + Vector3.up * (lying ? HipToBed : HipToSeat);
                // The hips go in one line from where they are standing to the seat. The clips were made for a chair, lower
                // than a stool, and wander a step: left to them the body sinks through the stool and slides back at the end.
                Vector3 standing = perching && model.parent != null ? model.parent.position + model.parent.rotation * standHips : rest + (rig.Hips.position - model.position);
                model.position += Vector3.Lerp(standing, seated, k) - rig.Hips.position;
            }
            else
            {
                model.localPosition = restPosition + Vector3.up * (seat.Height - (lying ? 0f : SitClipSeat)) * k;
            }
            // The blob shadow stays on the floor under them, and goes when they are on a bed.
            if (shadow != null)
            {
                if (shadow.gameObject.activeSelf == lying) shadow.gameObject.SetActive(!lying);
                shadow.position = new Vector3(Mathf.Lerp(rest.x, top.x, k), seat.Position.y + 0.02f, Mathf.Lerp(rest.z, top.z, k));
            }
            if (!perching) return;
            // Getting on and off, the sit-down clip was made for a chair: under a stool it lifts the feet off the floor.
            if (k > 0.01f && (rising || k < 0.999f || contact < 1f)) PlantFeet(seat.Position.y, 1f);
            float want = held && !rising && k > 0.999f ? 1f : 0f;
            contact = Mathf.MoveTowards(contact, want, Time.deltaTime / (want > contact ? 0.4f : 0.27f));
            if (contact > 0.001f) Contacts(Smooth(contact));
        }

        /// <summary>
        /// Show this in the right hand, or nothing for null or empty. Things are small plain shapes in the
        /// 2008 way: a cigarette, a mug, a to-go cup, a bottle, a glass, a phone, a folded paper, a bag, a sandwich.
        /// </summary>
        public void Hold(string name, bool visible)
        {
            name = HasHands && visible ? name ?? "" : "";
            if (name == propName) return;
            if (prop != null) Object.Destroy(prop);
            propName = name;
            prop = Make(name);
            if (prop == null) propName = "";
        }

        public bool HasLeftHand { get { return rig != null && rig.LeftHand != null && rig.LeftForeArm != null; } }

        /// <summary>
        /// The same for the left hand, so a carried cup and a cigarette or a phone can be held at once. The left hand
        /// has no clips of its own: whatever is in it rides on the arm as the idle and the walk swing it.
        /// </summary>
        public void HoldLeft(string name, bool visible)
        {
            name = HasLeftHand && visible ? name ?? "" : "";
            if (name == leftName) return;
            if (leftProp != null) Object.Destroy(leftProp);
            leftName = name;
            leftProp = Make(name);
            if (leftProp == null) leftName = "";
        }

        GameObject Make(string name)
        {
            switch (name)
            {
                case "cigarette": return Shape(PrimitiveType.Cylinder, new Vector3(0.012f, 0.04f, 0.012f), new Color(0.92f, 0.9f, 0.85f));
                case "mug": return Shape(PrimitiveType.Cylinder, new Vector3(0.08f, 0.045f, 0.08f), new Color(0.85f, 0.83f, 0.78f));
                case "cup": return ToGoCup();
                case "bottle": return Shape(PrimitiveType.Cylinder, new Vector3(0.06f, 0.1f, 0.06f), new Color(0.3f, 0.18f, 0.08f));
                case "glass": return Shape(PrimitiveType.Cylinder, new Vector3(0.065f, 0.045f, 0.065f), new Color(0.72f, 0.55f, 0.3f));
                case "phone": return Shape(PrimitiveType.Cube, new Vector3(0.05f, 0.1f, 0.016f), new Color(0.12f, 0.12f, 0.13f));
                case "paper": return Shape(PrimitiveType.Cube, new Vector3(0.36f, 0.28f, 0.006f), new Color(0.78f, 0.77f, 0.72f));
                case "bag": return Shape(PrimitiveType.Cube, new Vector3(0.3f, 0.26f, 0.12f), new Color(0.42f, 0.38f, 0.3f));
                case "sandwich": return Shape(PrimitiveType.Cube, new Vector3(0.12f, 0.04f, 0.1f), new Color(0.86f, 0.8f, 0.66f));
                default: return null;
            }
        }

        /// <summary>A paper coffee cup to take away: off-white, taller than a mug, a brown plastic lid.</summary>
        GameObject ToGoCup()
        {
            var cup = Shape(PrimitiveType.Cylinder, new Vector3(0.075f, 0.06f, 0.075f), new Color(0.9f, 0.88f, 0.82f));
            var lid = Shape(PrimitiveType.Cylinder, new Vector3(1.08f, 0.08f, 1.08f), new Color(0.32f, 0.24f, 0.18f));
            lid.transform.SetParent(cup.transform, false);
            lid.transform.localPosition = new Vector3(0f, 1.02f, 0f);
            return cup;
        }

        GameObject Shape(PrimitiveType type, Vector3 scale, Color color)
        {
            var o = GameRoot.Box(type, model.parent, Vector3.zero, scale, color);
            o.name = "Held";
            Object.Destroy(o.GetComponent<Collider>());
            var r = o.GetComponent<Renderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return o;
        }

        /// <summary>After the pose is applied: the things in the hands follow the hands. Rigs do not agree on bone axes, so things are placed from where the bones are, not how they are turned.</summary>
        public void Late()
        {
            if (model != null && (held || rising)) Place();
            else if (model != null && rig != null && animator.isActiveAndEnabled && !animator.IsInTransition(0)
                     && animator.GetFloat("Speed") < 0.05f && animator.GetCurrentAnimatorStateInfo(0).IsName("Move")) { MeasureStanding(); measured = true; }
            if (prop != null && HasHands) Place(prop, propName, rig.RightHand, rig.RightForeArm, true);
            if (leftProp != null && HasLeftHand) Place(leftProp, leftName, rig.LeftHand, rig.LeftForeArm, false);
        }

        void Place(GameObject thing, string name, Transform hand, Transform forearm, bool right)
        {
            Vector3 along = (hand.position - forearm.position).normalized;
            Vector3 palm = hand.position + along * 0.08f;
            Vector3 facing = model.forward;
            switch (name)
            {
                case "cigarette":
                    thing.transform.position = palm + along * 0.05f;
                    thing.transform.rotation = Quaternion.FromToRotation(Vector3.up, along);
                    break;
                case "phone":
                    thing.transform.position = palm + Vector3.up * 0.03f;
                    thing.transform.rotation = Quaternion.LookRotation(facing, Vector3.up);
                    break;
                case "paper":
                    Vector3 other = palm;
                    Transform otherHand = right ? rig.LeftHand : rig.RightHand, otherArm = right ? rig.LeftForeArm : rig.RightForeArm;
                    if (otherHand != null && otherArm != null) other = otherHand.position + (otherHand.position - otherArm.position).normalized * 0.08f;
                    thing.transform.position = (palm + other) * 0.5f + Vector3.up * 0.06f;
                    thing.transform.rotation = Quaternion.LookRotation(facing, Vector3.up) * Quaternion.Euler(35f, 0f, 0f);
                    break;
                case "bag":
                    thing.transform.position = hand.position + Vector3.down * 0.2f;
                    thing.transform.rotation = Quaternion.LookRotation(facing, Vector3.up) * Quaternion.Euler(0f, 90f, 0f);
                    break;
                case "sandwich":
                    thing.transform.position = palm + Vector3.up * 0.01f;
                    thing.transform.rotation = Quaternion.LookRotation(facing, Vector3.up);
                    break;
                default:   // a cup, a bottle, a glass: upright in the fist
                    thing.transform.position = palm + Vector3.up * 0.02f;
                    thing.transform.rotation = Quaternion.identity;
                    break;
            }
        }

        // ---------------------------------------------------------------- the counter contacts
        // Ported from the actions lab (Docs/Actions/lab/pilot/contacts_reference.py). After the clip's pose, on a stool at a
        // counter: the back rounds just enough for the elbows to reach the counter, the head is kept level, a shoulder too
        // high drops at the collarbone, the forearms lie on the top (or one does and the other hand rests on the thigh), one
        // foot goes on the ring and the other toward the floor, or onto the ring too when the floor is out of reach. The whole
        // solve is done, then mixed with the clip's pose bone by bone by the weight: a part-weighted solve wobbles.

        const float ArmRadius = 0.045f, LeanCap = 25f, LeanStep = 2f;
        /// <summary>The counter's edge further ahead of the hips than this is out of reach without folding the body in half.</summary>
        const float MaxReach = 0.45f;
        /// <summary>The wrist further than this off the thigh reads as a hand in the air; nearer, the palm turned down covers it.</summary>
        const float LapOff = 0.045f;
        bool lapTried, lapTooFar;
        float lapTry, bothTurn, turnNow;

        /// <summary>Both forearms down with the body turned a little, the other way from a neighbour who sits like that.</summary>
        void BothTurned()
        {
            bool left = Style == null || (Style.Turn ?? 0f) >= 0f;
            string mine = left ? "both, turned left" : "both, turned right";
            if (TownSeats.Current != null)
                foreach (var other in TownSeats.Current.Seats)
                    if (other != seat && other.AtCounter && !other.Free && other.HowTheySit == mine && (other.Position - seat.Position).magnitude < 1.4f)
                    { left = !left; mine = left ? "both, turned left" : "both, turned right"; break; }
            bothTurn = left ? 10f : -10f;
            seat.HowTheySit = mine;
        }
        Transform[] solved;
        Quaternion[] free;

        void Contacts(float w)
        {
            var r = rig;
            if (solved == null)
                solved = new[] { r.SpineLow, r.SpineMid, r.Neck, r.Head, r.LeftShoulder, r.RightShoulder, r.LeftArm, r.RightArm, r.LeftForeArm, r.RightForeArm,
                                 r.LeftHand, r.RightHand, r.LeftUpLeg, r.RightUpLeg, r.LeftLeg, r.RightLeg, r.LeftFoot, r.RightFoot };
            if (free == null) free = new Quaternion[solved.Length];
            for (int i = 0; i < solved.Length; i++) if (solved[i] != null) free[i] = solved[i].localRotation;

            var style = Style ?? new Sitter { Arms = Sitter.BothArms, Arm = "right", Ring = "right", Turn = 0f };
            bool both = style.Arms != Sitter.OneArm;
            bool rightOnCounter = both || style.Arm != "left";
            bool leftOnCounter = both || style.Arm == "left";
            var report = new ContactReport { Weight = w };

            Vector3 o = seat.Position, fwd = seat.Rotation * Vector3.forward, right = seat.Rotation * Vector3.right;
            float plane = o.y + seat.CounterTop + ArmRadius;
            float reach = seat.ReachNow();
            report.Reach = reach;
            if (reach > MaxReach)
            {
                // The stool was left too far out, or has nothing in front of it: both hands stay in the lap.
                rightOnCounter = leftOnCounter = false;
            }
            if (!both && reach <= MaxReach && !lapTried)
            {
                // A child's arm does not get down to the leg from an adult's stool. Found out once, as they settle: then
                // the free forearm goes on the counter too, the body still turned.
                lapTried = true;
                Feet(o, fwd, right, style.Ring != "left", report);
                Lean(o, fwd, plane, reach, rightOnCounter, leftOnCounter);
                InLap(!rightOnCounter, fwd, report);
                lapTry = report.LapGap;
                lapTooFar = lapTry > LapOff;
                report.LapGap = float.NaN;
                if (lapTooFar) BothTurned();
                for (int i = 0; i < solved.Length; i++) if (solved[i] != null) solved[i].localRotation = free[i];
            }
            if (lapTooFar) rightOnCounter = leftOnCounter = true;
            // The legs first: the free hand rests on the thigh where the foot on the ring has put it.
            Feet(o, fwd, right, style.Ring != "left", report);
            report.Lean = Lean(o, fwd, plane, reach, rightOnCounter, leftOnCounter);
            if (rightOnCounter) OnCounter(true, o, fwd, right, plane, reach, report); else InLap(true, fwd, report);
            if (leftOnCounter) OnCounter(false, o, fwd, right, plane, reach, report); else InLap(false, fwd, report);

            if (w < 0.999f)
                for (int i = 0; i < solved.Length; i++)
                    if (solved[i] != null) solved[i].localRotation = Quaternion.Slerp(free[i], solved[i].localRotation, w);
            report.LapTry = lapTried ? lapTry : float.NaN;
            if (r.Head != null) report.HeadPitch = HeadPitch();
            Report = report;
        }

        /// <summary>Degrees the head looks down from level (negative: up), against the way it looked standing.</summary>
        public float HeadPitch()
        {
            if (rig == null || rig.Head == null) return 0f;
            Vector3 d = rig.Head.rotation * headForward;
            return -Mathf.Asin(Mathf.Clamp(d.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
        }

        /// <summary>Round the back at its two lowest joints, 2 degrees at a time, until the elbows can reach; turn the head back by as much.</summary>
        float Lean(Vector3 o, Vector3 fwd, float plane, float reach, bool rightArm, bool leftArm)
        {
            var r = rig;
            Vector3 axis = model.right;
            float used = 0f;
            while (used < LeanCap && !((!rightArm || Reaches(r.RightArm, r.RightForeArm, o, fwd, plane, reach)) && (!leftArm || Reaches(r.LeftArm, r.LeftForeArm, o, fwd, plane, reach))
                && (rightArm || LapReaches(true)) && (leftArm || LapReaches(false))))
            {
                if (r.SpineMid != null) { Turn(r.SpineLow, axis, LeanStep * 0.5f); Turn(r.SpineMid, axis, LeanStep * 0.5f); }
                else Turn(r.SpineLow, axis, LeanStep);
                used += LeanStep;
            }
            if (used > 0f && r.Head != null) Turn(r.Head, axis, -used);
            return used;
        }

        static float Thigh(Transform hip, Transform knee) { return 0.07f * (knee.position - hip.position).magnitude / 0.45f; }   // half its thickness, scaled with the leg

        /// <summary>Can the free hand touch the thigh from here?</summary>
        bool LapReaches(bool rightSide)
        {
            var r = rig;
            Transform up = rightSide ? r.RightArm : r.LeftArm, fore = rightSide ? r.RightForeArm : r.LeftForeArm, hand = rightSide ? r.RightHand : r.LeftHand;
            Transform hip = rightSide ? r.RightUpLeg : r.LeftUpLeg, knee = rightSide ? r.RightLeg : r.LeftLeg;
            float arm = ((fore.position - up.position).magnitude + (hand.position - fore.position).magnitude) * 0.97f;
            for (float t = 0.2f; t <= 1.01f; t += 0.1f)
                if ((Vector3.Lerp(hip.position, knee.position, t) + Vector3.up * Thigh(hip, knee) - up.position).magnitude <= arm) return true;
            return false;
        }

        static bool Reaches(Transform upper, Transform fore, Vector3 o, Vector3 fwd, float plane, float reach)
        {
            Vector3 s = upper.position;
            float l1 = (fore.position - s).magnitude, drop = s.y - plane;
            if (drop >= l1) return false;
            return Vector3.Dot(s - o, fwd) + Mathf.Sqrt(l1 * l1 - drop * drop) >= reach - 0.10f;   // the elbow on the counter or just off its edge
        }

        void OnCounter(bool rightSide, Vector3 o, Vector3 fwd, Vector3 right, float plane, float reach, ContactReport report)
        {
            var r = rig;
            Transform up = rightSide ? r.RightArm : r.LeftArm, fore = rightSide ? r.RightForeArm : r.LeftForeArm, hand = rightSide ? r.RightHand : r.LeftHand;
            Transform collar = rightSide ? r.RightShoulder : r.LeftShoulder;
            Vector3 s = up.position;
            float l1 = (fore.position - s).magnitude, l2 = (hand.position - fore.position).magnitude;
            // A shoulder too high for the upper arm to reach the counter drops at the collarbone, up to 20 degrees, whichever way lowers it.
            if (collar != null && s.y - plane > l1 * 0.97f)
            {
                Quaternion start = collar.rotation, best = start;
                float bestY = s.y;
                foreach (float sign in new[] { 1f, -1f })
                {
                    collar.rotation = start;
                    for (int k = 0; k < 10; k++)
                    {
                        Turn(collar, model.forward, 2f * sign);
                        if (up.position.y - plane <= l1 * 0.97f) break;
                    }
                    if (up.position.y < bestY) { bestY = up.position.y; best = collar.rotation; }
                }
                collar.rotation = best;
                s = up.position;
            }
            Vector3 outward = rightSide ? right : -right;
            float drop = s.y - plane;
            Vector3 elbow;
            if (drop < l1)
            {
                Vector3 d = (fwd + outward * 0.12f).normalized;
                elbow = new Vector3(s.x, plane, s.z) + d * Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - drop * drop));
            }
            else elbow = s + (fwd * 0.3f - Vector3.up).normalized * l1;      // cannot reach the counter: hangs toward it
            float ahead = Vector3.Dot(elbow - o, fwd);
            if (ahead < reach - 0.06f) elbow += fwd * (reach - 0.06f - ahead);   // on the counter, or just off its edge
            Vector3 wrist = elbow + (fwd - outward * 0.45f).normalized * l2;
            wrist.y = plane;
            Aim(up, fore.position, elbow);
            Aim(fore, hand.position, wrist);
            // The hand lies on along the forearm, a little down.
            Vector3 along = (hand.position - fore.position).normalized;
            hand.rotation = Quaternion.FromToRotation(along, (along + Vector3.down * 0.25f).normalized) * hand.rotation;
            if (rightSide) { report.RightElbowGap = fore.position.y - plane; report.RightWristGap = hand.position.y - plane; }
            else { report.LeftElbowGap = fore.position.y - plane; report.LeftWristGap = hand.position.y - plane; }
        }

        /// <summary>The free hand on the top of the thigh, as far toward the knee as the arm reaches: a hip-relative target, so a short arm never floats.</summary>
        void InLap(bool rightSide, Vector3 fwd, ContactReport report)
        {
            var r = rig;
            Transform up = rightSide ? r.RightArm : r.LeftArm, fore = rightSide ? r.RightForeArm : r.LeftForeArm, hand = rightSide ? r.RightHand : r.LeftHand;
            Transform hip = rightSide ? r.RightUpLeg : r.LeftUpLeg, knee = rightSide ? r.RightLeg : r.LeftLeg;
            float l1 = (fore.position - up.position).magnitude, l2 = (hand.position - fore.position).magnitude;
            float thigh = Thigh(hip, knee), at = 0.6f, arm = (l1 + l2) * 0.97f;
            // As far toward the knee as the arm reaches; out of reach all along, the nearest point, with the shoulder let down to it.
            Transform collar = rightSide ? r.RightShoulder : r.LeftShoulder;
            float side = 0f;
            for (int k = 0; ; k++)
            {
                float nearest = 99f;
                for (int i = 0; i <= 16; i++)
                {
                    float t = i <= 8 ? 0.6f - i * 0.05f : 0.6f + (i - 8) * 0.05f;      // down from the middle of the thigh, then out to the knee
                    float d = (Vector3.Lerp(hip.position, knee.position, t) + Vector3.up * thigh - up.position).magnitude;
                    if (d < nearest - 0.0005f) { nearest = d; at = t; }
                    if (d <= arm) break;
                }
                if (nearest <= arm || collar == null || k >= 10) break;
                if (side == 0f)
                {
                    float y = up.position.y;
                    Turn(collar, model.forward, 2f);
                    side = up.position.y < y ? 1f : -1f;
                    if (side < 0f) Turn(collar, model.forward, -4f);
                }
                else Turn(collar, model.forward, 2f * side);
            }
            Vector3 target = Vector3.Lerp(hip.position, knee.position, at) + Vector3.up * thigh;
            TwoBone(up, fore, hand, target, fore.position - fwd * 0.25f - Vector3.up);
            // The palm on the thigh, whatever the wrist managed.
            Vector3 palm = Vector3.Lerp(hip.position, knee.position, at + 0.25f) + Vector3.up * thigh * 0.8f;
            Aim(hand, hand.position + (hand.position - fore.position).normalized * 0.1f, palm);
            report.LapGap = (hand.position - target).magnitude;
        }

        /// <summary>One foot on the ring, the other toward the floor; on the ring too when the floor is more than 5 cm out of reach.</summary>
        void Feet(Vector3 o, Vector3 fwd, Vector3 right, bool ringRight, ContactReport report)
        {
            var r = rig;
            foreach (bool rightSide in new[] { true, false })
            {
                Transform hip = rightSide ? r.RightUpLeg : r.LeftUpLeg, knee = rightSide ? r.RightLeg : r.LeftLeg, foot = rightSide ? r.RightFoot : r.LeftFoot;
                Transform toe = rightSide ? r.RightToe : r.LeftToe;
                Vector3 outward = rightSide ? right : -right;
                float legLength = (knee.position - hip.position).magnitude + (foot.position - knee.position).magnitude;
                Vector3 ring = o + outward * 0.104f + fwd * Mathf.Max(0.05f, seat.RingRadius - 0.03f) + Vector3.up * (seat.RingHeight + 0.075f);
                Vector3 floor = o + outward * 0.1625f + fwd * 0.34f + Vector3.up * footRest;
                bool onRing = seat.RingHeight > 0f && (rightSide == ringRight || (floor - hip.position).magnitude > legLength + 0.05f);
                Vector3 target = onRing ? ring : floor;
                TwoBone(hip, knee, foot, target, knee.position + fwd + Vector3.up * 0.2f + outward * 0.04f);
                if (toe != null) Aim(foot, toe.position, foot.position + (fwd + Vector3.down * (onRing ? 0.35f : 0.6f)).normalized * 0.15f);
                float gap = (foot.position - target).magnitude;
                if (rightSide) { report.RightFoot = onRing ? "ring" : "floor"; report.RightFootGap = gap; }
                else { report.LeftFoot = onRing ? "ring" : "floor"; report.LeftFootGap = gap; }
            }
        }

        /// <summary>Getting on and off: the feet stay down on the floor where the clip has them, not lifted with the hips.</summary>
        void PlantFeet(float floorY, float w)
        {
            if (w <= 0.001f) return;
            var r = rig;
            foreach (bool rightSide in new[] { true, false })
            {
                Transform hip = rightSide ? r.RightUpLeg : r.LeftUpLeg, knee = rightSide ? r.RightLeg : r.LeftLeg, foot = rightSide ? r.RightFoot : r.LeftFoot;
                float lift = foot.position.y - (floorY + footRest);
                if (lift <= 0.005f) continue;
                Vector3 target = foot.position - Vector3.up * lift * w;
                TwoBone(hip, knee, foot, target, knee.position + model.forward + Vector3.up * 0.1f);
            }
        }

        /// <summary>Turn a bone about an axis through its own joint, in world space; its children follow.</summary>
        static void Turn(Transform bone, Vector3 axis, float degrees)
        {
            if (bone == null) return;
            bone.rotation = Quaternion.AngleAxis(degrees, axis) * bone.rotation;
        }

        /// <summary>Turn a bone so the point at now (its child's joint) moves onto the line toward target.</summary>
        static void Aim(Transform bone, Vector3 now, Vector3 target)
        {
            Vector3 a = now - bone.position, b = target - bone.position;
            if (a.sqrMagnitude < 1e-8f || b.sqrMagnitude < 1e-8f) return;
            bone.rotation = Quaternion.FromToRotation(a, b) * bone.rotation;
        }

        /// <summary>Two-bone reach (hip, knee, ankle or shoulder, elbow, wrist): the end onto target, bending toward pole.</summary>
        static void TwoBone(Transform upper, Transform lower, Transform end, Vector3 target, Vector3 pole)
        {
            Vector3 a = upper.position, b = lower.position, c = end.position;
            float la = (b - a).magnitude, lb = (c - b).magnitude;
            if (la < 1e-4f || lb < 1e-4f) return;
            Vector3 toTarget = target - a;
            float d = Mathf.Clamp(toTarget.magnitude, Mathf.Abs(la - lb) + 1e-3f, la + lb - 1e-3f);
            Vector3 dir = toTarget.sqrMagnitude > 1e-8f ? toTarget.normalized : (c - a).normalized;
            Vector3 bend = Vector3.ProjectOnPlane(pole - a, dir);
            if (bend.sqrMagnitude < 1e-8f) bend = Vector3.ProjectOnPlane(b - a, dir);
            bend.Normalize();
            float cos = Mathf.Clamp((la * la + d * d - lb * lb) / (2f * la * d), -1f, 1f);
            Vector3 knee = a + dir * (la * cos) + bend * (la * Mathf.Sqrt(1f - cos * cos));
            upper.rotation = Quaternion.FromToRotation(b - a, knee - a) * upper.rotation;
            b = lower.position; c = end.position;
            lower.rotation = Quaternion.FromToRotation(c - b, a + dir * d - b) * lower.rotation;
        }

        public void SetVisible(bool visible)
        {
            if (prop != null) foreach (var r in prop.GetComponentsInChildren<Renderer>()) r.enabled = visible;
            if (leftProp != null) foreach (var r in leftProp.GetComponentsInChildren<Renderer>()) r.enabled = visible;
        }
    }
}
