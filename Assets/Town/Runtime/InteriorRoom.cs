using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// A room someone can walk into, as the lighting sees it: its box in the building's own space,
    /// the kind of place it is (which picks its light from the data), and where its light fittings are.
    /// The town generator puts one on every enterable building. It holds no lights itself: the game's
    /// interior lighting reads these and makes the lights, so the town still builds with no clock.
    /// </summary>
    public sealed class InteriorRoom : MonoBehaviour
    {
        /// <summary>The place id, as in the town data and in daylight.json's opening hours.</summary>
        public string Id;
        /// <summary>The interior template ("diner", "laundromat", "home"...), which names its light in the data.</summary>
        public string Mood;
        /// <summary>The room's box, floor to ceiling, in this object's local space.</summary>
        public Vector3 Min, Max;
        public List<LocalLight> Fixtures = new List<LocalLight>();

        public Vector3 Center { get { return transform.TransformPoint((Min + Max) * 0.5f); } }
        public float Ceiling { get { return Max.y - Min.y; } }

        /// <summary>Whether a point in the world is inside the room, give or take a margin.</summary>
        public bool Contains(Vector3 world, float margin = 0f)
        {
            var p = transform.InverseTransformPoint(world);
            return p.x > Min.x - margin && p.x < Max.x + margin
                && p.y > Min.y - margin && p.y < Max.y + margin
                && p.z > Min.z - margin && p.z < Max.z + margin;
        }

        /// <summary>A fitting's place in the world and the way it faces.</summary>
        public Vector3 Point(LocalLight f) { return transform.TransformPoint(f.Position); }
        public Vector3 Facing(LocalLight f) { return transform.rotation * (Quaternion.Euler(0, f.Yaw, 0) * Vector3.forward); }
    }

    /// <summary>
    /// One light fitting in a building's own space. Kinds: "ceiling" (flush panel or tube, shines down),
    /// "pendant" (hanging shade, a narrower cone down), "lamp" (table or floor lamp, soft and warm all round),
    /// "strip" (under a cabinet, a short cone down), "tv" (a cool flicker out of the screen, along Yaw),
    /// "window" (daylight in by day, spill onto the pavement at night; Yaw points into the room).
    /// Position is the bulb.
    /// </summary>
    [System.Serializable]
    public struct LocalLight
    {
        public string Kind; public Vector3 Position; public float Yaw;
        public LocalLight(string kind, Vector3 position, float yaw) { Kind = kind; Position = position; Yaw = yaw; }
    }
}
