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

        /// <summary>Settle the model on the seat. The owner's transform is already at the seat's floor point, facing its way.</summary>
        public void Seat(TownSeats.Seat seat)
        {
            if (model == null || seat == null) return;
            // The hips are measured from the pose, so the pose has to be there even off screen: a culled body keeps
            // its standing pose, and that would put a standing body's hips on the seat and sink the legs into the floor.
            if (!held) animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            held = true;
            Vector3 top = seat.Position + Vector3.up * seat.Height;
            bool lying = seat.Pose == TownSeats.Lie;
            if (rig != null && rig.Hips != null)
            {
                Vector3 rests = rig.Hips.position - Vector3.up * (lying ? HipToBed : HipToSeat);
                model.position += top - rests;
            }
            else
            {
                model.localPosition = restPosition + Vector3.up * (seat.Height - (lying ? 0f : SitClipSeat));
            }
            // The blob shadow stays on the floor under them, and goes when they are on a bed.
            if (shadow != null)
            {
                if (shadow.gameObject.activeSelf == lying) shadow.gameObject.SetActive(!lying);
                shadow.position = new Vector3(top.x, seat.Position.y + 0.02f, top.z);
            }
        }

        /// <summary>Back on their feet: the model returns to where it stands.</summary>
        public void Release()
        {
            if (!held || model == null) return;
            held = false;
            animator.cullingMode = culling;
            model.localPosition = restPosition;
            if (shadow != null) { shadow.gameObject.SetActive(true); shadow.localPosition = shadowRest; }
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

        public void SetVisible(bool visible)
        {
            if (prop != null) foreach (var r in prop.GetComponentsInChildren<Renderer>()) r.enabled = visible;
            if (leftProp != null) foreach (var r in leftProp.GetComponentsInChildren<Renderer>()) r.enabled = visible;
        }
    }
}
