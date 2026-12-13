using System.Collections.Generic;
using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// What stark events leave behind, drawn where the simulation says it is: boards on a burned
    /// door, flowers on a step, a wreath on the church door, tape and glass where it happened, and a
    /// dark town while the power is out. The event itself is never staged. Only the aftermath is.
    /// The simulation owns what is where and until when (StarkEvents.Marks). This only draws it,
    /// from grey boxes, until there are real models to swap in under the same prop names.
    /// </summary>
    public sealed partial class GameRoot
    {
        readonly Dictionary<string, GameObject> aftermath = new Dictionary<string, GameObject>();
        readonly HashSet<string> aftermathSkipped = new HashSet<string>();
        Transform aftermathHolder;
        float aftermathCheckedAt = -10f;

        static readonly Color Plywood = new Color(0.62f, 0.50f, 0.34f);
        static readonly Color Soot = new Color(0.05f, 0.05f, 0.05f);
        static readonly Color TapeYellow = new Color(0.85f, 0.72f, 0.10f);
        static readonly Color WreathGreen = new Color(0.12f, 0.24f, 0.14f);
        static readonly Color Cellophane = new Color(0.78f, 0.80f, 0.80f);
        static readonly Color[] Petals =
        {
            new Color(0.80f, 0.78f, 0.72f), new Color(0.72f, 0.46f, 0.50f), new Color(0.78f, 0.70f, 0.42f), new Color(0.55f, 0.50f, 0.68f)
        };

        void UpdateAftermath()
        {
            if (Time.unscaledTime - aftermathCheckedAt < 1f) return;
            aftermathCheckedAt = Time.unscaledTime;
            if (Session == null || Session.Stark == null) return;

            bool power = true;
            var live = new HashSet<string>();
            foreach (var mark in Session.Stark.Marks())
            {
                if (mark.Prop == "power_out") { power = false; continue; }
                live.Add(mark.Key);
                if (aftermath.ContainsKey(mark.Key) || aftermathSkipped.Contains(mark.Key)) continue;
                var made = BuildMark(mark);
                if (made != null) aftermath[mark.Key] = made;
                else aftermathSkipped.Add(mark.Key);
            }
            if (dayNight != null) dayNight.PowerOn = power;

            List<string> gone = null;
            foreach (var kv in aftermath)
            {
                if (live.Contains(kv.Key)) continue;
                if (gone == null) gone = new List<string>();
                gone.Add(kv.Key);
            }
            if (gone == null) return;
            foreach (var key in gone)
            {
                if (aftermath[key] != null) Destroy(aftermath[key]);
                aftermath.Remove(key);
            }
        }

        /// <summary>The front door of a place: its own, or the nearest way in to where its anchor stands.</summary>
        TownDoor DoorFor(string placeId, Vector3 spot)
        {
            string bare = placeId.EndsWith("_door") ? placeId.Substring(0, placeId.Length - "_door".Length) : placeId;
            TownDoor nearest = null;
            float best = 6f * 6f;
            foreach (var door in TownDoor.All)
            {
                if (door == null || !door.Entrance) continue;
                if (door.Place == placeId || door.Place == bare) return door;
                float gap = (door.transform.position - spot).sqrMagnitude;
                if (gap < best) { best = gap; nearest = door; }
            }
            return nearest;
        }

        GameObject BuildMark(StarkMark mark)
        {
            // Only at a place the town really has. Somewhere that borrows another place's anchor (a ramp
            // that is not built yet) would put the glass outside the wrong building.
            string anchor = string.IsNullOrEmpty(mark.Place) ? null : HasAnchor(mark.Place) ? mark.Place : HasAnchor(mark.Place + "_door") ? mark.Place + "_door" : null;
            if (anchor == null)
            {
                Debug.Log("[aftermath] Nowhere in the town yet to show '" + mark.Prop + "' at '" + mark.Place + "'.");
                return null;
            }
            Vector3 spot = AnchorPosition(anchor);
            var door = DoorFor(mark.Place, spot);
            bool onDoor = mark.Prop == "boarded_door" || mark.Prop == "wreath" || mark.Prop == "red_tag";
            if (onDoor && door == null)
            {
                Debug.Log("[aftermath] No door at '" + mark.Place + "' to put '" + mark.Prop + "' on.");
                return null;
            }

            if (aftermathHolder == null) aftermathHolder = new GameObject("Aftermath").transform;
            var root = new GameObject("Aftermath_" + mark.Prop + "_" + mark.Place);
            root.transform.SetParent(aftermathHolder, false);
            var rng = new System.Random(StableSeed(mark.Key));

            if (onDoor)
            {
                // The door's own space: on the floor in the middle of the doorway, +Z out into the street.
                root.transform.SetPositionAndRotation(door.transform.position, door.transform.rotation);
            }
            else if (door != null && mark.Prop == "flowers")
            {
                // On the step, to one side, where they would not be trodden on.
                Vector3 at = door.transform.position + door.transform.right * (door.Width * 0.5f + 0.35f) + door.transform.forward * 0.45f;
                Vector3 ground;
                if (GroundAt(at.x, at.z, out ground)) at = ground;
                root.transform.SetPositionAndRotation(at, door.transform.rotation);
            }
            else
            {
                root.transform.SetPositionAndRotation(spot, Quaternion.Euler(0f, rng.Next(0, 360), 0f));
            }

            switch (mark.Prop)
            {
                case "boarded_door": BoardedDoor(root.transform, door); break;
                case "wreath": Wreath(root.transform, door); break;
                case "red_tag": RedTag(root.transform, door); break;
                case "flowers": Flowers(root.transform, rng); break;
                case "tape": Tape(root.transform); break;
                case "glass": Glass(root.transform, rng); break;
                default:
                    Debug.LogWarning("[aftermath] Nothing to draw for prop '" + mark.Prop + "'.");
                    Destroy(root);
                    return null;
            }
            return root;
        }

        /// <summary>The same number for the same mark on every run, so its flowers lie the same way after a load.</summary>
        static int StableSeed(string key)
        {
            int h = 17;
            foreach (char c in key) h = unchecked(h * 31 + c);
            return h & 0x7fffffff;
        }

        /// <summary>A piece that is only looked at: nobody bumps into it and the camera passes through.</summary>
        static GameObject Piece(PrimitiveType type, Transform parent, Vector3 at, Vector3 scale, Color color)
        {
            var o = Box(type, parent, at, scale, color);
            var collider = o.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return o;
        }

        const float WallFace = 0.15f;   // how far out from the middle of the wall something fixed to it sits

        void BoardedDoor(Transform root, TownDoor door)
        {
            float w = door.Width, h = door.Height;
            // The sheet keeps its collider: a boarded door is shut to the player too.
            Box(PrimitiveType.Cube, root, new Vector3(0f, h * 0.5f, WallFace), new Vector3(w + 0.16f, h + 0.06f, 0.03f), Plywood);
            var a = Piece(PrimitiveType.Cube, root, new Vector3(0f, h * 0.32f, WallFace + 0.03f), new Vector3(w + 0.4f, 0.11f, 0.035f), Plywood * 0.82f);
            a.transform.localRotation = Quaternion.Euler(0f, 0f, 4f);
            var b = Piece(PrimitiveType.Cube, root, new Vector3(0f, h * 0.72f, WallFace + 0.03f), new Vector3(w + 0.4f, 0.11f, 0.035f), Plywood * 0.82f);
            b.transform.localRotation = Quaternion.Euler(0f, 0f, -3f);
            // Smoke up the wall above the lintel, wider at the top.
            Piece(PrimitiveType.Cube, root, new Vector3(0f, h + 0.45f, WallFace - 0.012f), new Vector3(w + 0.5f, 0.9f, 0.02f), Soot);
            Piece(PrimitiveType.Cube, root, new Vector3(0.1f, h + 1.25f, WallFace - 0.012f), new Vector3(w + 1.0f, 0.8f, 0.02f), Soot * 1.6f);
        }

        void Wreath(Transform root, TownDoor door)
        {
            // On a pair of doors it hangs on one leaf, not across the gap.
            float x = door.Leaves > 1 ? -door.Width * 0.25f : 0f;
            var ring = Piece(PrimitiveType.Cylinder, root, new Vector3(x, 1.55f, WallFace), new Vector3(0.44f, 0.025f, 0.44f), WreathGreen);
            ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var middle = Piece(PrimitiveType.Cylinder, root, new Vector3(x, 1.55f, WallFace + 0.004f), new Vector3(0.22f, 0.025f, 0.22f), new Color(0.16f, 0.13f, 0.11f));
            middle.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Piece(PrimitiveType.Cube, root, new Vector3(x, 1.36f, WallFace + 0.03f), new Vector3(0.09f, 0.16f, 0.012f), new Color(0.86f, 0.85f, 0.82f));
        }

        void RedTag(Transform root, TownDoor door)
        {
            float x = door.Width * 0.5f + 0.45f;
            Piece(PrimitiveType.Cube, root, new Vector3(x, 1.0f, WallFace - 0.02f), new Vector3(0.32f, 0.42f, 0.14f), new Color(0.42f, 0.43f, 0.44f));
            Piece(PrimitiveType.Cube, root, new Vector3(x + 0.05f, 0.92f, WallFace + 0.06f), new Vector3(0.08f, 0.13f, 0.008f), new Color(0.78f, 0.10f, 0.08f));
        }

        void Flowers(Transform root, System.Random rng)
        {
            int bunches = 2 + rng.Next(0, 3);
            for (int i = 0; i < bunches; i++)
            {
                var bunch = new GameObject("Bunch").transform;
                bunch.SetParent(root, false);
                bunch.localPosition = new Vector3((i - (bunches - 1) * 0.5f) * 0.3f + (float)(rng.NextDouble() - 0.5) * 0.1f, 0.05f, (float)(rng.NextDouble() - 0.5) * 0.2f);
                bunch.localRotation = Quaternion.Euler(0f, rng.Next(-50, 50), 0f);
                Piece(PrimitiveType.Sphere, bunch, Vector3.zero, new Vector3(0.2f, 0.09f, 0.44f), Cellophane);
                Color petal = Petals[rng.Next(0, Petals.Length)];
                for (int k = 0; k < 3; k++)
                    Piece(PrimitiveType.Sphere, bunch, new Vector3((k - 1) * 0.06f, 0.04f, 0.17f), Vector3.one * 0.075f, petal);
            }
            // A jar candle, gone out.
            Piece(PrimitiveType.Cylinder, root, new Vector3(bunches * 0.17f + 0.1f, 0.06f, 0.05f), new Vector3(0.075f, 0.06f, 0.075f), new Color(0.80f, 0.78f, 0.74f));
        }

        void Tape(Transform root)
        {
            Color post = new Color(0.30f, 0.30f, 0.31f);
            Piece(PrimitiveType.Cylinder, root, new Vector3(-1.6f, 0.5f, 0f), new Vector3(0.05f, 0.5f, 0.05f), post);
            Piece(PrimitiveType.Cylinder, root, new Vector3(1.6f, 0.5f, 0f), new Vector3(0.05f, 0.5f, 0.05f), post);
            Piece(PrimitiveType.Cube, root, new Vector3(0f, 0.9f, 0f), new Vector3(3.2f, 0.07f, 0.008f), TapeYellow);
            // A loose end, gone slack.
            var slack = Piece(PrimitiveType.Cube, root, new Vector3(2.0f, 0.55f, 0.02f), new Vector3(1.0f, 0.07f, 0.008f), TapeYellow);
            slack.transform.localRotation = Quaternion.Euler(0f, 0f, -48f);
        }

        void Glass(Transform root, System.Random rng)
        {
            // Swept into a line along the kerb, with a long scrape beside it.
            Piece(PrimitiveType.Cube, root, new Vector3(0f, 0.012f, 0.35f), new Vector3(2.2f, 0.004f, 0.1f), new Color(0.06f, 0.06f, 0.06f));
            for (int i = 0; i < 16; i++)
            {
                float x = (float)(rng.NextDouble() - 0.5) * 2.0f, z = (float)(rng.NextDouble() - 0.5) * 0.25f;
                float size = 0.03f + (float)rng.NextDouble() * 0.04f;
                var bit = Piece(PrimitiveType.Cube, root, new Vector3(x, 0.015f, z), new Vector3(size, 0.008f, size), new Color(0.72f, 0.80f, 0.82f));
                bit.transform.localRotation = Quaternion.Euler(0f, rng.Next(0, 90), 0f);
            }
        }
    }
}
