using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// The handful of bones game code needs on a character, whatever its rig calls them. Every local has
    /// its own learned skeleton (bone_0, bone_1, ...), so the character builder fills these in on each
    /// prefab from the model's _bones.json. Any of them may be missing on an old prefab: check for null.
    /// </summary>
    public sealed class BodyRig : MonoBehaviour
    {
        public Transform Hips, Head;
        public Transform LeftHand, RightHand, LeftForeArm, RightForeArm;
        public Transform LeftFoot, RightFoot;
        /// <summary>For the counter contacts (BodyHold): the two lowest spine joints, lowest first, the neck, the collarbones, the upper arms and the legs.</summary>
        public Transform SpineLow, SpineMid, Neck;
        public Transform LeftShoulder, RightShoulder, LeftArm, RightArm;
        public Transform LeftUpLeg, RightUpLeg, LeftLeg, RightLeg, LeftToe, RightToe;

        /// <summary>The way the face points with the body at rest (the model's bind pose), in the head bone's own space. Zero on an old prefab.</summary>
        public Vector3 HeadForward;

        public bool HasContacts
        {
            get
            {
                return Hips != null && Head != null && SpineLow != null && LeftArm != null && RightArm != null && LeftForeArm != null && RightForeArm != null
                    && LeftHand != null && RightHand != null && LeftUpLeg != null && RightUpLeg != null && LeftLeg != null && RightLeg != null && LeftFoot != null && RightFoot != null;
            }
        }
    }
}
