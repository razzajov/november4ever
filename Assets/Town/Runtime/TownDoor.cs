using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>A door a building asks for, in the building's own space. See BuildingBuilder.DoorLeaf.</summary>
    public struct LocalDoor
    {
        /// <summary>The middle of the doorway, at floor level, in the middle of the wall's thickness.</summary>
        public Vector3 Centre;
        /// <summary>0: the wall faces +Z (the street side of a front wall). 90: the wall faces +X.</summary>
        public float Yaw;
        public float Width, Height;
        /// <summary>The picture on the leaf: door_shop, door_civic, door_flat, door_house_1, ...</summary>
        public string Mat;
        /// <summary>The way into a named place, the one that is locked when the place is shut. False for doors inside.</summary>
        public bool Entrance;
        /// <summary>A back door, out to the yard: the town plan's back_doors.</summary>
        public bool Back;
        /// <summary>For a back door: "staff", "residents" or "anyone".</summary>
        public string Who;
        /// <summary>For a back door: held open while the place is open.</summary>
        public bool Propped;
        /// <summary>For a back door: how far out from the doorway the ground of the yard starts, past the step and its stairs.</summary>
        public float Reach;
        /// <summary>For a back door: how far below the doorway's floor that ground lies.</summary>
        public float ReachDown;
    }

    /// <summary>
    /// A door that swings open ahead of whoever walks up to it and shuts again behind them.
    /// The object sits at the middle of the doorway on the floor, its +Z out of the room. Openings wider
    /// than 1.42 m get a pair of leaves, like the Carnegie library's half-glazed pair; narrower get one.
    /// The leaves are left out of the NavMesh bake, so paths run straight through the doorway and nobody's
    /// route changes: the door opens for any DoorUser coming at it, which is how locals use it with no
    /// change to how they walk. A shut leaf is solid to the player and the camera, and blocks sight.
    /// Built in code, not from a scene: TownDoor.Make is what every builder calls.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TownDoor : MonoBehaviour
    {
        public static readonly List<TownDoor> All = new List<TownDoor>();

        /// <summary>The place this door lets into, for locking it when the place is shut. Null for doors inside.</summary>
        public string Place;
        public bool Entrance;
        /// <summary>A back door (the plan's back_doors), out to the yard and the alley. Place is set for it too.</summary>
        public bool Back;
        /// <summary>For a back door: "staff" or "residents" (only those with keys come in by it), or "anyone".</summary>
        public string Who;
        /// <summary>Held open (the Wash-O-Mat's back door on its brick) unless it is locked.</summary>
        public bool Propped;

        /// <summary>
        /// The NavMesh area each keyed back door's doorway is marked with, by place: only locals with keys to that place
        /// (they work or live there) plan routes through it. Filled as the town is built. See AreaMaskFor.
        /// </summary>
        public static readonly Dictionary<string, int> KeyAreas = new Dictionary<string, int>();
        /// <summary>Goes up whenever KeyAreas changes, so a walker knows to work its mask out again.</summary>
        public static int KeyAreasVersion;

        /// <summary>A NavMesh area mask that leaves out every keyed back door except those of the places hasKeys says yes to.</summary>
        public static int AreaMaskFor(System.Func<string, bool> hasKeys)
        {
            int mask = UnityEngine.AI.NavMesh.AllAreas;
            foreach (var kv in KeyAreas)
                if (hasKeys == null || !hasKeys(kv.Key)) mask &= ~(1 << kv.Value);
            return mask;
        }
        public float Width = 0.95f, Height = 2.1f;
        /// <summary>How far a leaf swings, in degrees.</summary>
        public float OpenAngle = 100f;
        /// <summary>How near someone must be, in metres from the middle of the doorway, before it opens for them.</summary>
        public float Reach = 2.4f;
        /// <summary>Degrees a second.</summary>
        public float Speed = 240f;
        /// <summary>Seconds it stays open once nobody is coming through.</summary>
        public float Linger = 0.9f;
        /// <summary>Swings away from whoever opens it, in or out. False: always swings into the room.</summary>
        public bool BothWays = true;
        /// <summary>Shut to anyone without keys coming from outside. Always opens from inside, so nobody is ever shut in.</summary>
        public bool Locked;

        /// <summary>The swing now, in degrees. Positive is into the room.</summary>
        public float Angle { get { return angle; } }
        public bool IsShut { get { return angle == 0f && target == 0f; } }
        public int Leaves { get { return leaves.Count; } }

        readonly List<Transform> leaves = new List<Transform>();
        readonly List<Collider> blocks = new List<Collider>();
        readonly List<float> turns = new List<float>();   // +1 when a positive yaw swings the leaf into the room
        float angle, target, lastNear = -100f;

        /// <summary>
        /// Makes a door under parent. centre and rotation are in parent's space; mat is a palette key.
        /// A "door" piece in the TownKit replaces the generated leaf: model it 1 m wide and 1 m tall, its hinge
        /// edge on the origin, running along +X, its face toward +Z. It is stretched to each leaf.
        /// </summary>
        public static TownDoor Make(Transform parent, LocalDoor spec, TownPalette palette, TownKit kit, string place)
        {
            var go = new GameObject("Door" + (string.IsNullOrEmpty(place) ? "" : "_" + place));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = spec.Centre;
            go.transform.localRotation = Quaternion.Euler(0, spec.Yaw, 0);
            // Never part of the bake: the doorway is open ground to the NavMesh, shut or not.
            var mod = go.AddComponent<NavMeshModifier>();
            mod.ignoreFromBuild = true;
            mod.applyToChildren = true;

            var door = go.AddComponent<TownDoor>();
            door.Place = place;
            door.Entrance = spec.Entrance;
            door.Back = spec.Back;
            door.Who = spec.Who;
            door.Propped = spec.Propped;
            door.Width = spec.Width;
            door.Height = spec.Height;
            bool pair = spec.Width > 1.42f || spec.Mat == "door_civic";   // the civic picture is a pair of doors
            var prefab = kit != null ? kit.Piece("door") : null;
            if (pair)
            {
                float half = spec.Width * 0.5f;
                door.AddLeaf(go.transform, -half, half, false, spec, palette, prefab);
                door.AddLeaf(go.transform, half, half, true, spec, palette, prefab);
            }
            else door.AddLeaf(go.transform, spec.Width * 0.5f, spec.Width, true, spec, palette, prefab);   // hinged on the left as seen from outside, so the picture's handle is at the free edge
            return door;
        }

        /// <summary>
        /// One leaf hung at hingeX, running along +X from it, or back along -X when mirrored (hinged on the +X jamb).
        /// A positive yaw swings a +X leaf into the room (-Z) and a mirrored one out, hence turns.
        /// </summary>
        void AddLeaf(Transform root, float hingeX, float width, bool mirrored, LocalDoor spec, TownPalette palette, GameObject prefab)
        {
            var hinge = new GameObject(mirrored ? "Leaf_R" : "Leaf_L").transform;
            hinge.SetParent(root, false);
            hinge.localPosition = new Vector3(hingeX, 0, 0);
            float s = mirrored ? -1f : 1f, gap = 0.012f, t = 0.05f, h = spec.Height - 0.015f;
            float x0 = mirrored ? -width + gap : gap, x1 = mirrored ? -gap : width - gap;

            if (spec.Mat == "gate")
            {
                // A waist-high counter gate: a top rail, a bottom rail and turned spindles between, open to see through.
                var mb = new MeshBuilder();
                float lo = Mathf.Min(x0, x1), hi = Mathf.Max(x0, x1);
                mb.Box("wood", new Vector3(lo, h - 0.07f, -0.035f), new Vector3(hi, h, 0.035f));
                mb.Box("wood", new Vector3(lo, 0.1f, -0.025f), new Vector3(hi, 0.18f, 0.025f));
                mb.Box("wood", new Vector3(lo, 0.1f, -0.03f), new Vector3(lo + 0.06f, h, 0.03f));
                mb.Box("wood", new Vector3(hi - 0.06f, 0.1f, -0.03f), new Vector3(hi, h, 0.03f));
                for (float x = lo + 0.16f; x < hi - 0.1f; x += 0.11f)
                    mb.Box("wood", new Vector3(x - 0.014f, 0.18f, -0.014f), new Vector3(x + 0.014f, h - 0.07f, 0.014f));
                var leaf = mb.ToObject("Gate", hinge, palette, false);
                leaf.transform.localPosition = Vector3.zero;
            }
            else if (prefab != null)
            {
                var made = Instantiate(prefab, hinge);
                made.transform.localPosition = new Vector3(mirrored ? x1 : x0, 0, 0);
                made.transform.localRotation = Quaternion.identity;
                made.transform.localScale = new Vector3((x1 - x0) * s, h, 1f);
                foreach (var c in made.GetComponentsInChildren<Collider>()) { if (Application.isPlaying) Destroy(c); else DestroyImmediate(c); }
            }
            else
            {
                var mb = new MeshBuilder();
                // The slab, its edges dark like a painted or anodised frame, the picture on both faces.
                mb.Box("trim_dark", new Vector3(x0, 0.01f, -t * 0.5f), new Vector3(x1, h, t * 0.5f));
                mb.PanelFront(spec.Mat, x0, x1, 0.01f, h, t * 0.5f + 0.002f);
                mb.PanelBack(spec.Mat, x0, x1, 0.01f, h, -t * 0.5f - 0.002f);
                // A pull on each face at the free edge.
                float lx = mirrored ? x0 + 0.09f : x1 - 0.09f;
                foreach (float side in new[] { 1f, -1f })
                {
                    float z = side * (t * 0.5f + 0.004f), z2 = side * (t * 0.5f + 0.055f);
                    mb.Box("metal_dark", new Vector3(lx - 0.018f, 0.92f, Mathf.Min(z, z2)), new Vector3(lx + 0.018f, 1.12f, Mathf.Max(z, z2)));
                }
                var leaf = mb.ToObject("Slab", hinge, palette, false);
                leaf.transform.localPosition = Vector3.zero;
            }

            var box = hinge.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3((x0 + x1) * 0.5f, h * 0.5f, 0);
            box.size = new Vector3(x1 - x0, h, t);
            leaves.Add(hinge);
            turns.Add(s);
            blocks.Add(box);
        }

        void OnEnable() { All.Add(this); }
        void OnDisable() { All.Remove(this); }

        void Update()
        {
            // Who is coming through: someone in the doorway, or heading at it from either side.
            DoorUser who = null;
            float best = float.MaxValue, reach2 = Reach * Reach;
            var users = DoorUser.All;
            for (int i = 0; i < users.Count; i++)
            {
                var u = users[i];
                Vector3 p = transform.InverseTransformPoint(u.transform.position);
                if (p.y < -1.3f || p.y > 2.0f) continue;                             // another floor, or the steps far below
                if (Mathf.Abs(p.x) > Width * 0.5f + 0.7f) continue;                  // walking past along the wall
                float d2 = p.x * p.x + p.z * p.z;
                if (d2 > reach2 || d2 >= best) continue;
                Vector3 v = transform.InverseTransformDirection(u.Velocity);
                bool inDoorway = Mathf.Abs(p.z) < 0.85f;
                bool coming = -Mathf.Sign(p.z) * v.z > 0.25f;                        // moving toward the wall's plane
                if (!inDoorway && !coming) continue;                                 // standing nearby does not hold it open
                if (Locked && IsShut && p.z > 0f && !u.HasKeys) continue;            // locked, and on the outside without keys
                best = d2; who = u;
            }

            if (who == null && Propped && !Locked)
            {
                // On its brick: stands open out into the yard, and nobody needs to come through to keep it so.
                lastNear = Time.time;
                if (target == 0f) target = BothWays ? -OpenAngle * 0.9f : OpenAngle * 0.9f;
            }
            if (who != null)
            {
                lastNear = Time.time;
                if (target == 0f)
                {
                    float side = transform.InverseTransformPoint(who.transform.position).z;
                    target = !BothWays || side > 0f ? OpenAngle : -OpenAngle;          // away from them
                }
            }
            else if (target != 0f && Time.time - lastNear > Linger) target = 0f;

            if (angle != target)
            {
                angle = Mathf.MoveTowards(angle, target, Speed * Time.deltaTime);
                for (int i = 0; i < leaves.Count; i++)
                    leaves[i].localRotation = Quaternion.Euler(0, angle * turns[i], 0);
            }
            // Solid only while shut: a swinging leaf never shoves the player, and an open one never snags anybody.
            bool solid = IsShut;
            for (int i = 0; i < blocks.Count; i++) if (blocks[i].enabled != solid) blocks[i].enabled = solid;
        }

        /// <summary>Hold the leaves at a swing, for pictures. Positive is into the room.</summary>
        public void Pose(float degrees)
        {
            angle = target = degrees;
            for (int i = 0; i < leaves.Count; i++) leaves[i].localRotation = Quaternion.Euler(0, angle * turns[i], 0);
            for (int i = 0; i < blocks.Count; i++) blocks[i].enabled = IsShut;
        }

        /// <summary>Swing straight to shut, for loading a save or after sleeping.</summary>
        public void Shut()
        {
            angle = target = 0f;
            for (int i = 0; i < leaves.Count; i++) leaves[i].localRotation = Quaternion.identity;
            for (int i = 0; i < blocks.Count; i++) blocks[i].enabled = true;
        }
    }
}
