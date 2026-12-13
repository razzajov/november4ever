using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Someone doors open for: the player and every local. Disable it while the body is out of sight.
    /// Velocity is measured here, so a door can tell someone heading at it from someone standing beside it.
    /// </summary>
    public sealed class DoorUser : MonoBehaviour
    {
        public static readonly List<DoorUser> All = new List<DoorUser>();

        /// <summary>Opens a locked door from outside: staff, and whoever lives there.</summary>
        public bool HasKeys;
        public Vector3 Velocity { get; private set; }
        Vector3 last;

        void OnEnable() { All.Add(this); last = transform.position; Velocity = Vector3.zero; }
        void OnDisable() { All.Remove(this); }

        void Update()
        {
            float dt = Time.deltaTime;
            Vector3 now = transform.position;
            if (dt > 0f)
            {
                Vector3 v = (now - last) / dt;
                // A warp is not walking.
                Velocity = v.sqrMagnitude > 100f ? Vector3.zero : Vector3.Lerp(Velocity, v, 1f - Mathf.Exp(-10f * dt));
            }
            last = now;
        }
    }
}
