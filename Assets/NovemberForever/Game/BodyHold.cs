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

        GameObject prop;
        string propName = "";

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
        /// Show this in the hand, or nothing for null or empty. Things are small plain shapes in the
        /// 2008 way: a cigarette, a mug, a bottle, a glass, a phone, a folded paper, a bag.
        /// </summary>
        public void Hold(string name, bool visible)
        {
            name = HasHands && visible ? name ?? "" : "";
            if (name == propName) return;
            if (prop != null) Object.Destroy(prop);
            prop = null;
            propName = name;
            if (name.Length == 0) return;
            switch (name)
            {
                case "cigarette": prop = Shape(PrimitiveType.Cylinder, new Vector3(0.012f, 0.04f, 0.012f), new Color(0.92f, 0.9f, 0.85f)); break;
                case "mug": prop = Shape(PrimitiveType.Cylinder, new Vector3(0.08f, 0.045f, 0.08f), new Color(0.85f, 0.83f, 0.78f)); break;
                case "bottle": prop = Shape(PrimitiveType.Cylinder, new Vector3(0.06f, 0.1f, 0.06f), new Color(0.3f, 0.18f, 0.08f)); break;
                case "glass": prop = Shape(PrimitiveType.Cylinder, new Vector3(0.065f, 0.045f, 0.065f), new Color(0.72f, 0.55f, 0.3f)); break;
                case "phone": prop = Shape(PrimitiveType.Cube, new Vector3(0.05f, 0.1f, 0.016f), new Color(0.12f, 0.12f, 0.13f)); break;
                case "paper": prop = Shape(PrimitiveType.Cube, new Vector3(0.36f, 0.28f, 0.006f), new Color(0.78f, 0.77f, 0.72f)); break;
                case "sandwich": prop = Shape(PrimitiveType.Cube, new Vector3(0.12f, 0.05f, 0.1f), new Color(0.8f, 0.72f, 0.55f)); break;
                case "bag": prop = Shape(PrimitiveType.Cube, new Vector3(0.3f, 0.26f, 0.12f), new Color(0.42f, 0.38f, 0.3f)); break;
                default: propName = ""; break;
            }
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

        /// <summary>After the pose is applied: the thing in the hand follows the hand. Rigs do not agree on bone axes, so it is placed from where the bones are, not how they are turned.</summary>
        public void Late()
        {
            if (prop == null || !HasHands) return;
            Vector3 hand = rig.RightHand.position;
            Vector3 along = (hand - rig.RightForeArm.position).normalized;
            Vector3 palm = hand + along * 0.08f;
            Vector3 facing = model.forward;
            switch (propName)
            {
                case "cigarette":
                    prop.transform.position = palm + along * 0.05f;
                    prop.transform.rotation = Quaternion.FromToRotation(Vector3.up, along);
                    break;
                case "phone":
                    prop.transform.position = palm + Vector3.up * 0.03f;
                    prop.transform.rotation = Quaternion.LookRotation(facing, Vector3.up);
                    break;
                case "paper":
                    Vector3 left = rig.LeftHand != null && rig.LeftForeArm != null ? rig.LeftHand.position + (rig.LeftHand.position - rig.LeftForeArm.position).normalized * 0.08f : palm;
                    prop.transform.position = (palm + left) * 0.5f + Vector3.up * 0.06f;
                    prop.transform.rotation = Quaternion.LookRotation(facing, Vector3.up) * Quaternion.Euler(35f, 0f, 0f);
                    break;
                case "bag":
                    prop.transform.position = hand + Vector3.down * 0.2f;
                    prop.transform.rotation = Quaternion.LookRotation(facing, Vector3.up) * Quaternion.Euler(0f, 90f, 0f);
                    break;
                default:   // a cup, a bottle, a glass: upright in the fist
                    prop.transform.position = palm + Vector3.up * 0.02f;
                    prop.transform.rotation = Quaternion.identity;
                    break;
            }
        }

        public void SetVisible(bool visible)
        {
            if (prop != null) prop.GetComponent<Renderer>().enabled = visible;
        }
    }
}
