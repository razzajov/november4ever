using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NovemberForever.Town;
using UnityEditor;
using UnityEngine;

namespace NovemberForever.EditorTools
{
    /// <summary>
    /// Checks the seat table in TownSeats against the real prop models: for every seat kind with a model in the
    /// town kit, a top-down map of where the model has a sitting surface (0.25 to 0.95 m up) and, for each place
    /// on it, the surface height under the sitter's hips and whether the floor is clear where they get on.
    /// Unity -batchmode -projectPath . -executeMethod NovemberForever.EditorTools.SeatProbe.Run -quit  (writes Logs/seat_probe.txt)
    /// </summary>
    public static class SeatProbe
    {
        static readonly string[] Kinds = { "bench", "bus_shelter", "picnic_table", "bar_stool", "waiting_chairs", "armchair", "recliner", "salon_chair",
            "sheet_chair", "wheelchair", "kitchen_chair", "sofa", "couch", "sheet_sofa", "futon", "bus_seat", "lunch_table", "hospital_bed", "bed_single", "bed_double", "bunk_bed", "cot" };

        [MenuItem("November Forever/Town/Probe Seats")]
        public static void Run()
        {
            var kit = Resources.Load<TownKit>("TownKit");
            var sb = new StringBuilder();
            foreach (var kind in Kinds)
            {
                List<Vector3> approaches;
                var layout = TownSeats.Layout(kind, out approaches);
                var prefab = kit != null ? kit.Piece(kind) : null;
                sb.AppendLine("== " + kind + (prefab == null ? " (no model: built by PropBuilder)" : " (" + prefab.name + ")"));
                GameObject go = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab) : BuildGenerated(kind);
                if (go == null) { sb.AppendLine("   nothing to probe"); continue; }
                if (prefab != null) PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                go.transform.position = new Vector3(0, -500, 0);   // out of the way of anything else in the scene
                Vector3 o = go.transform.position;
                foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
                foreach (var mf in go.GetComponentsInChildren<MeshFilter>()) { var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; }
                Physics.SyncTransforms();
                var b = new Bounds(o, Vector3.zero);
                foreach (var r in go.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
                sb.AppendLine($"   bounds x {b.min.x - o.x:0.00}..{b.max.x - o.x:0.00}  y {b.min.y - o.y:0.00}..{b.max.y - o.y:0.00}  z {b.min.z - o.z:0.00}..{b.max.z - o.z:0.00}");
                // Map: rows from +z (top) to -z, columns -x to +x, 5 cm cells. A digit is the surface height in tenths of a metre
                // (2 = 0.2x m ... 9 = 0.9x m), '#' higher (backs, arms), '.' nothing.
                float step = 0.05f;
                for (float z = Mathf.Ceil((b.max.z - o.z) / step) * step; z >= b.min.z - o.z - 0.001f; z -= step)
                {
                    var line = new StringBuilder(string.Format("   {0,5:0.00} ", z));
                    for (float x = Mathf.Floor((b.min.x - o.x) / step) * step; x <= b.max.x - o.x + 0.001f; x += step)
                    {
                        float h = Top(o + new Vector3(x, 0, z), 3f);
                        line.Append(h < 0 ? '.' : h > 1.0f ? '#' : h < 0.2f ? '_' : (char)('0' + Mathf.Clamp(Mathf.FloorToInt(h * 10f), 0, 9)));
                    }
                    sb.AppendLine(line.ToString());
                }
                for (int i = 0; i < layout.Count; i++)
                {
                    var s = layout[i].Value;
                    float seat = Band(o + new Vector3(s.x, 0, s.z));
                    float floor = Top(o + new Vector3(approaches[i].x, 0, approaches[i].z), 3f);
                    sb.AppendLine($"   {layout[i].Key} at x {s.x:0.00} z {s.z:0.00} yaw {s.w:0}: table height {s.y:0.00}, model surface {(seat < 0 ? "none" : seat.ToString("0.00"))}; get on at x {approaches[i].x:0.00} z {approaches[i].z:0.00}: {(floor < 0 ? "clear" : "blocked at " + floor.ToString("0.00"))}");
                }
                Object.DestroyImmediate(go);
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/seat_probe.txt", sb.ToString());
            Debug.Log("[seats] probe written to Logs/seat_probe.txt");
        }

        static GameObject BuildGenerated(string kind)
        {
            var mb = new MeshBuilder();
            if (!PropBuilder.Build(mb, kind, new System.Random(1), null)) return null;
            var go = new GameObject(kind);
            string[] mats; go.AddComponent<MeshFilter>().sharedMesh = mb.Build(kind, out mats);
            go.AddComponent<MeshRenderer>();
            return go;
        }

        /// <summary>Height of the highest surface under a point (from 2.5 m down), relative to the prop's floor, or -1.</summary>
        static float Top(Vector3 floor, float from)
        {
            var hits = Physics.RaycastAll(floor + Vector3.up * from, Vector3.down, from + 0.1f);
            if (hits.Length == 0) return -1f;
            return hits.Max(h => h.point.y) - floor.y;
        }

        /// <summary>The highest surface in the sitting band (0.25 to 0.95 m) within 6 cm of a point, or -1.</summary>
        static float Band(Vector3 floor)
        {
            float best = -1f;
            for (int dx = -1; dx <= 1; dx++)
                for (int dz = -1; dz <= 1; dz++)
                    foreach (var h in Physics.RaycastAll(floor + new Vector3(dx * 0.06f, 3f, dz * 0.06f), Vector3.down, 3.1f))
                    {
                        float y = h.point.y - floor.y;
                        if (y >= 0.25f && y <= 0.95f && y > best) best = y;
                    }
            return best;
        }
    }
}
