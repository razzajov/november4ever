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
    }
}
