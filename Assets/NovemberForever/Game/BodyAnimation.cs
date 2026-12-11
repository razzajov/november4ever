using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Feeds a character's Animator (player and locals share the same parameters: Speed, Talking, Sitting).
    /// The walk clip is one gait cycle recorded at about 1.6 m/s, so when a body moves faster than that the
    /// whole Animator plays faster by the same ratio and the feet stay planted instead of sliding.
    /// </summary>
    public static class BodyAnimation
    {
        /// <summary>Ground speed of the shared walk clip (Kimodo walk, frames 26-57: 1.64 m per 31 frames at 30 fps).</summary>
        public const float WalkClipSpeed = 1.6f;

        /// <summary>Below this a talking body counts as standing and may gesture; above it the walk plays.</summary>
        public const float StandingSpeed = 0.25f;

        public static void Drive(Animator animator, float speed, bool talking)
        {
            if (animator == null || animator.runtimeAnimatorController == null) return;
            animator.SetFloat("Speed", speed);
            // The Talk state is only left when Talking goes false, so a local who starts walking mid-conversation
            // has to drop it or they glide along in the standing talk pose.
            animator.SetBool("Talking", talking && speed < StandingSpeed);
            animator.speed = speed > WalkClipSpeed ? speed / WalkClipSpeed : 1f;
        }
    }
}
