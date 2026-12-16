using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Everywhere in town a person can sit or lie down: one entry per place on a bench, stool, chair,
    /// booth or bed. The generator notes them as it sets props down, from the table of prop kinds
    /// below, so any prop of a known kind is somewhere to sit wherever it is put. Lives on the
    /// TownAnchors object. The game claims a seat for whoever is using it, so two people never share one.
    /// </summary>
    public class TownSeats : MonoBehaviour
    {
        public const string Sit = "sit", Lie = "lie";

        public class Seat
        {
            /// <summary>The prop kind it belongs to, such as "bench" or "bar_stool".</summary>
            public string Kind;
            /// <summary>"sit" or "lie".</summary>
            public string Pose;
            /// <summary>Where the sitter is: on the floor under the seat, facing the way they face. World space.</summary>
            public Vector3 Position;
            public Quaternion Rotation;
            /// <summary>How high the seat is above that floor point, in metres.</summary>
            public float Height;
            /// <summary>Where to stand to get on and off it. World space.</summary>
            public Vector3 Approach;
            /// <summary>Whoever has it, or null.</summary>
            public Object Occupant;
            /// <summary>
            /// For a stool at a counter or a bar: the counter top's height above the floor, and how far in front of the
            /// sitter its front edge is. Zero for a seat with nothing in front. The sitter's forearms go on it (BodyHold).
            /// </summary>
            public float CounterTop, CounterReach;
            /// <summary>The stool's foot ring: height of its top above the floor and its radius. Zero for none.</summary>
            public float RingHeight, RingRadius;

            /// <summary>How whoever has it sits at the counter (Sitter.Pose), so the next person along sits another way.</summary>
            public string HowTheySit;

            public bool AtCounter { get { return CounterTop > 0f; } }

            float measured = -1f;
            /// <summary>
            /// How far ahead the counter's edge really is. Bar stools are left where the last person pushed them, so the table's
            /// CounterReach is only the usual one: this feels for the top from above, once, and is 9 with none in front.
            /// </summary>
            public float ReachNow()
            {
                if (measured >= 0f) return measured;
                measured = 9f;
                Vector3 ahead = Rotation * Vector3.forward;
                for (float d = 0.1f; d < 0.9f; d += 0.01f)
                {
                    RaycastHit hit;
                    if (!Physics.Raycast(Position + ahead * d + Vector3.up * (CounterTop + 0.1f), Vector3.down, out hit, 0.2f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    if (Mathf.Abs(hit.point.y - Position.y - CounterTop) > 0.04f) continue;
                    measured = d;
                    break;
                }
                return measured;
            }

            public bool Free { get { return Occupant == null; } }
        }

        /// <summary>One place on a prop, in the prop's own space: +Z is the way the sitter faces at yaw 0.</summary>
        struct Spot
        {
            public string Pose; public float X, Height, Z, Yaw; public Vector3 Approach;
            public float CounterTop, CounterReach, RingHeight, RingRadius;
            public Spot(string pose, float x, float height, float z, float yaw, float ax, float az) : this() { Pose = pose; X = x; Height = height; Z = z; Yaw = yaw; Approach = new Vector3(ax, 0, az); }
        }

        static Spot S(float x, float height, float z, float yaw = 0f) { var back = Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0, 0.6f); return new Spot(Sit, x, height, z, yaw, x + back.x, z + back.z); }
        /// <summary>A seat with a table in front, such as a picnic table's: got onto from behind, where there is room.</summary>
        static Spot T(float x, float height, float z, float yaw = 0f) { var back = Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0, -0.55f); return new Spot(Sit, x, height, z, yaw, x + back.x, z + back.z); }
        /// <summary>
        /// A stool at a counter: got onto from behind and to the right, where there is room between stools; the sitter slides
        /// on as they lower (the sitdown clip). The counter is in front: its top's height and how far its edge is from the
        /// stool's centre, and the stool's foot ring (height of its top, radius).
        /// </summary>
        static Spot Stool(float height, float counterTop, float reach, float ring, float ringRadius)
        {
            var s = new Spot(Sit, 0, height, 0, 0, 0.42f, -0.25f);
            s.CounterTop = counterTop; s.CounterReach = reach; s.RingHeight = ring; s.RingRadius = ringRadius;
            return s;
        }
        static Spot Bed(float height, float halfWidth) { return new Spot(Lie, 0, height, 0, 0, halfWidth + 0.45f, 0); }

        /// <summary>
        /// Prop kind to the places on it. Heights and spots were measured on the kit models with the Probe Seats tool
        /// (NovemberForever.EditorTools.SeatProbe). Wheelchairs are left out on purpose: nobody who walks in takes one. A kind ending in _1, _2 and so on uses its plain name.
        /// "seat:..." kinds are places with no prop of their own, for seats built into a room's mesh.
        /// </summary>
        static readonly Dictionary<string, Spot[]> Kinds = new Dictionary<string, Spot[]>
        {
            { "bench", new[] { S(-0.42f, 0.44f, 0.04f), S(0.42f, 0.44f, 0.04f) } },
            { "bus_shelter", new[] { S(-0.6f, 0.48f, -0.3f), S(0.6f, 0.48f, -0.3f) } },
            { "picnic_table", new[] { T(-0.45f, 0.43f, 0.55f, 180f), T(0.45f, 0.43f, 0.55f, 180f), T(-0.45f, 0.43f, -0.55f), T(0.45f, 0.43f, -0.55f) } },
            // The Millrace's: seat 0.74, ring 0.27 up (radius 0.2, from the model); the bar top is 1.12 up and its arm rail
            // usually 0.34 in front of a stool (ReachNow measures each one: they stand where somebody left them).
            { "bar_stool", new[] { Stool(0.74f, 1.12f, 0.34f, 0.27f, 0.2f) } },
            { "lunch_table", new[] { T(-0.27f, 0.44f, 0.52f, 180f), T(0.4f, 0.44f, 0.52f, 180f), T(-0.25f, 0.44f, -0.52f), T(0.33f, 0.44f, -0.52f) } },   // four chairs pushed in
            { "waiting_chairs", new[] { S(-0.7f, 0.44f, 0.06f), S(-0.2f, 0.44f, 0.06f), S(0.3f, 0.44f, 0.06f), S(0.8f, 0.44f, 0.06f) } },
            { "armchair", new[] { S(0f, 0.43f, 0.06f) } },
            { "recliner", new[] { S(0f, 0.44f, 0.05f) } },
            { "salon_chair", new[] { S(0f, 0.5f, 0.05f) } },
            { "sheet_chair", new[] { S(0f, 0.44f, 0.05f) } },
            { "kitchen_chair", new[] { S(0f, 0.45f, 0.02f) } },
            { "sofa", new[] { S(-0.5f, 0.44f, 0.1f), S(0.5f, 0.44f, 0.1f) } },
            { "couch", new[] { S(-0.5f, 0.44f, 0.08f), S(0.5f, 0.44f, 0.08f) } },
            { "sheet_sofa", new[] { S(-0.5f, 0.44f, 0.08f), S(0.5f, 0.44f, 0.08f) } },
            { "futon", new[] { S(-0.5f, 0.4f, 0.08f), S(0.5f, 0.4f, 0.08f) } },
            { "bus_seat", new[] { S(-0.24f, 0.48f, 0.04f), S(0.24f, 0.48f, 0.04f) } },
            { "hospital_bed", new[] { Bed(0.62f, 0.5f) } },
            { "bed_single", new[] { Bed(0.5f, 0.5f) } },
            { "bed_double", new[] { Bed(0.5f, 0.72f) } },
            { "bunk_bed", new[] { Bed(0.42f, 0.5f) } },
            { "cot", new[] { Bed(0.4f, 0.37f) } },
            // Built into a room: a counter stool facing the counter, and one bench of a booth, got into from the aisle on the sitter's right or left.
            // The Lamplight's (BuildingBuilder.Diner): seat 0.68 (measured in the built town), steel top 1.05 up and its edge
            // 0.30 in front, the foot ring's top 0.295 up, radius 0.17.
            { "seat:stool", new[] { Stool(0.68f, 1.05f, 0.30f, 0.295f, 0.17f) } },
            { "seat:booth_right", new[] { new Spot(Sit, 0, 0.45f, 0, 0, 0.8f, 0.1f), new Spot(Sit, -0.55f, 0.45f, 0, 0, 0.8f, 0.1f) } },
            { "seat:booth_left", new[] { new Spot(Sit, 0, 0.45f, 0, 0, -0.8f, 0.1f), new Spot(Sit, 0.55f, 0.45f, 0, 0, -0.8f, 0.1f) } },
            // The Millrace's booths: the same shape with a deeper cushion, 0.47 up.
            { "seat:bar_booth_right", new[] { new Spot(Sit, 0, 0.47f, 0, 0, 0.8f, 0.1f), new Spot(Sit, -0.55f, 0.47f, 0, 0, 0.8f, 0.1f) } },
            { "seat:bar_booth_left", new[] { new Spot(Sit, 0, 0.47f, 0, 0, -0.8f, 0.1f), new Spot(Sit, 0.55f, 0.47f, 0, 0, -0.8f, 0.1f) } },
        };

        /// <summary>The places on a prop kind in its own space, for checking them against the model: pose, where the sitter is (y = seat height), their yaw, where they get on.</summary>
        public static List<KeyValuePair<string, Vector4>> Layout(string kind, out List<Vector3> approaches)
        {
            var list = new List<KeyValuePair<string, Vector4>>();
            approaches = new List<Vector3>();
            var spots = SpotsOf(kind);
            if (spots == null) return list;
            foreach (var s in spots) { list.Add(new KeyValuePair<string, Vector4>(s.Pose, new Vector4(s.X, s.Height, s.Z, s.Yaw))); approaches.Add(s.Approach); }
            return list;
        }

        /// <summary>The town that was built last. Null with no town.</summary>
        public static TownSeats Current { get; private set; }

        public readonly List<Seat> Seats = new List<Seat>();
        /// <summary>Every prop kind set down in town and how many, seats or not: for finding kinds that should be seats.</summary>
        public readonly SortedDictionary<string, int> PropKinds = new SortedDictionary<string, int>();

        void OnEnable() { Current = this; }
        /// <summary>For the generator: these are the town's seats from now on, in the editor too, where OnEnable does not run.</summary>
        public void MakeCurrent() { Current = this; }
        void OnDisable() { if (Current == this) Current = null; }

        /// <summary>
        /// A booth is part of its room's mesh, and its bench (0.45 m) and table (0.76 m) are low enough to climb onto,
        /// so the navmesh ran over them and people leaving a booth walked onto the table and stuck there. Each booth
        /// bench, with its half of the table, is marked not walkable before the bake. The get-on point stays outside it.
        /// </summary>
        public static void BlockBuiltIn(string kind, Transform parent, Vector3 position, Quaternion rotation)
        {
            if (kind == null || !kind.Contains("booth")) return;
            bool left = kind.EndsWith("_left");
            var go = new GameObject("booth_block");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = rotation;
            var v = go.AddComponent<NavMeshModifierVolume>();
            v.center = new Vector3(left ? 0.25f : -0.25f, 0.6f, 0.2f);   // in the bench's own space: +Z to the table, the room on its get-on side
            v.size = new Vector3(1.25f, 1.2f, 0.95f);
            v.area = 1;   // built-in "Not Walkable"
        }

        /// <summary>True for a kind that is only a seat, with nothing to build.</summary>
        public static bool OnlyASeat(string kind) { return kind != null && kind.StartsWith("seat:"); }

        static Spot[] SpotsOf(string kind)
        {
            if (string.IsNullOrEmpty(kind)) return null;
            Spot[] spots;
            if (Kinds.TryGetValue(kind, out spots)) return spots;
            // couch_2 sits like couch.
            int cut = kind.LastIndexOf('_');
            int n;
            if (cut > 0 && int.TryParse(kind.Substring(cut + 1), out n) && Kinds.TryGetValue(kind.Substring(0, cut), out spots)) return spots;
            return null;
        }

        /// <summary>
        /// Called by the generator for every prop it sets down, with the prop's floor position and
        /// turn in the town root's space (the space the Props container is in).
        /// </summary>
        public void Note(string kind, Vector3 position, Quaternion rotation)
        {
            if (kind != null) { int n; PropKinds[kind] = PropKinds.TryGetValue(kind, out n) ? n + 1 : 1; }
            var spots = SpotsOf(kind);
            if (spots == null) return;
            var space = transform.parent != null ? transform.parent : transform;
            foreach (var spot in spots)
            {
                var turn = rotation * Quaternion.Euler(0, spot.Yaw, 0);
                Seats.Add(new Seat
                {
                    Kind = kind,
                    Pose = spot.Pose,
                    Position = space.TransformPoint(position + rotation * new Vector3(spot.X, 0, spot.Z)),
                    Rotation = space.rotation * turn,
                    Height = spot.Height,
                    Approach = space.TransformPoint(position + rotation * spot.Approach),
                    CounterTop = spot.CounterTop, CounterReach = spot.CounterReach,
                    RingHeight = spot.RingHeight, RingRadius = spot.RingRadius,
                });
            }
        }

        /// <summary>The nearest free seat of this pose within range of a point, or null. Height counts double, so a seat on another floor is not picked through the ceiling.</summary>
        public Seat Nearest(Vector3 near, float range, string pose, Object forWhom = null, System.Func<Seat, bool> allowed = null)
        {
            Seat best = null;
            float bestGap = range;
            foreach (var seat in Seats)
            {
                if (seat.Pose != pose) continue;
                if (allowed != null && !allowed(seat)) continue;
                if (seat.Occupant != null && seat.Occupant != forWhom) continue;
                Vector3 d = seat.Position - near;
                d.y *= 2f;
                float gap = d.magnitude;
                if (gap < bestGap) { bestGap = gap; best = seat; }
            }
            return best;
        }

        /// <summary>Take the nearest free seat for someone. Null when there is none in range.</summary>
        public Seat Claim(Vector3 near, float range, string pose, Object who, System.Func<Seat, bool> allowed = null)
        {
            var seat = Nearest(near, range, pose, who, allowed);
            if (seat != null) seat.Occupant = who;
            return seat;
        }

        public void Release(Seat seat, Object who)
        {
            if (seat != null && seat.Occupant == who) seat.Occupant = null;
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            foreach (var seat in Seats)
            {
                Gizmos.color = seat.Pose == Lie ? new Color(0.4f, 0.6f, 1f) : new Color(0.3f, 1f, 0.5f);
                Vector3 at = seat.Position + Vector3.up * seat.Height;
                Gizmos.DrawWireCube(at, new Vector3(0.3f, 0.04f, 0.3f));
                Gizmos.DrawLine(at, at + seat.Rotation * Vector3.forward * 0.4f);
                Gizmos.color = Color.grey;
                Gizmos.DrawLine(at, seat.Approach);
            }
        }
#endif
    }
}
