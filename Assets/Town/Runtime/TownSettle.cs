using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Vehicles stand on what is under their wheels (Jov: "cars also sink into the ground"). Once the ground is built,
    /// every car, pickup and other model on wheels is set down again: the ground is found under each of its four wheels
    /// (the street and lot surfaces as built, which on a curve of the land lie above the land between their corners; a
    /// lot's own cover, pads and drives, which lie a few centimetres over it; a terraced yard's top), the body is tilted
    /// to the plane of the four, and lifted until no wheel is below what it stands on. The model's own lowest point,
    /// not its pivot, is what touches.
    /// </summary>
    public sealed partial class TownGenerator
    {
        static readonly HashSet<string> OnWheels = new HashSet<string> { "car", "pickup", "cruiser", "van", "box_truck", "tow_truck", "camper", "utility_trailer", "boat_trailer", "backhoe", "school_bus", "forklift", "motorcycle" };

        /// <summary>Half the wheelbase and half the track of a model, by kind: where its tyres touch.</summary>
        static Vector2 WheelSpan(string kind)
        {
            switch (kind)
            {
                case "box_truck": case "school_bus": return new Vector2(2.6f, 0.9f);
                case "tow_truck": case "camper": return new Vector2(2.0f, 0.85f);
                case "backhoe": return new Vector2(1.2f, 0.9f);
                case "forklift": return new Vector2(0.75f, 0.5f);
                case "motorcycle": return new Vector2(0.7f, 0.12f);
                default: return new Vector2(1.35f, 0.75f);
            }
        }

        public static int LastSettled, LastSettledLift, LastSettledDropped, LastWheelsOff, LastWheelsMeasured;
        /// <summary>The widest gap left under any tyre after settling, in metres, and whose.</summary>
        public static float LastWheelGap;
        public static string LastWheelGapAt = "", LastWheelsOffList = "";
        readonly List<GameObject> _settleDropped = new List<GameObject>();

        void SettleVehicles(Transform ground)
        {
            if (_measure || _props == null) return;
            Physics.SyncTransforms();
            int settled = 0, lifted = 0;
            LastWheelGap = 0f; LastWheelGapAt = ""; LastWheelsOffList = ""; LastWheelsOff = 0; LastWheelsMeasured = 0;
            var lots = _l.Lots;
            foreach (Transform t in _props)
            {
                if (!OnWheels.Contains(t.name)) continue;
                var rs = t.GetComponentsInChildren<Renderer>();
                if (rs.Length == 0) continue;
                // Square to its heading, to measure how far the model's lowest point is below its pivot, and its length axis.
                float yaw = t.eulerAngles.y;
                var flat = Quaternion.Euler(0, yaw, 0);
                t.rotation = flat;
                var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
                float below = t.position.y - b.min.y;              // > 0 when the tyres hang under the pivot
                bool longX = b.size.x * Mathf.Abs(Mathf.Cos(yaw * Mathf.Deg2Rad)) + b.size.z * Mathf.Abs(Mathf.Sin(yaw * Mathf.Deg2Rad)) >= b.size.x * Mathf.Abs(Mathf.Sin(yaw * Mathf.Deg2Rad)) + b.size.z * Mathf.Abs(Mathf.Cos(yaw * Mathf.Deg2Rad));
                var along = flat * (longX ? Vector3.right : Vector3.forward);
                var across = flat * (longX ? Vector3.forward : Vector3.right);
                var span = WheelSpan(t.name);
                var c = t.position;
                var tw = t.GetComponent<TownWheels>();
                bool measured = tw != null && tw.Contacts != null && tw.Contacts.Length == 4;
                // Where each tyre touches: measured from the model when it was imported, or the kind's usual span.
                var inv = Quaternion.Inverse(flat);
                var local = measured ? tw.Contacts : new[] { inv * (along * span.x + across * span.y), inv * (along * span.x - across * span.y), inv * (-along * span.x + across * span.y), inv * (-along * span.x - across * span.y) };
                var wheels = new Vector3[4];
                for (int i = 0; i < 4; i++) wheels[i] = c + flat * new Vector3(local[i].x, 0f, local[i].z);
                var h = new float[4];
                for (int i = 0; i < 4; i++) h[i] = GroundUnder(wheels[i], ground, lots);
                // The plane of the four contacts: its slope along and across the body, as a tilt from upright.
                Vector3 W(int i) { return new Vector3(wheels[i].x, h[i], wheels[i].z); }
                var alongV = (W(0) + W(1)) * 0.5f - (W(2) + W(3)) * 0.5f;
                var acrossV = (W(0) + W(2)) * 0.5f - (W(1) + W(3)) * 0.5f;
                var upV = Vector3.Cross(acrossV, alongV).normalized;
                if (upV.y < 0f) upV = -upV;
                // Nobody parks across a bank steeper than about 20 degrees: a car the data left on one is taken away.
                if (upV.y < 0.94f) { t.gameObject.SetActive(false); _settleDropped.Add(t.gameObject); continue; }
                var lcs = new Vector3[4];
                for (int i = 0; i < 4; i++) lcs[i] = measured ? local[i] : new Vector3(local[i].x, -below, local[i].z);
                // The body comes to rest on the ground under its tyres: try the plane through the four, and each plane
                // through three of them (a trailer stands on its jack and two wheels); keep the one that leaves the
                // smallest gap under any tyre, set down until the lowest-sitting tyre just touches.
                float lowest = Mathf.Min(Mathf.Min(lcs[0].y, lcs[1].y), Mathf.Min(lcs[2].y, lcs[3].y));
                var tyre = new bool[4];
                for (int i = 0; i < 4; i++) tyre[i] = !measured || lcs[i].y <= lowest + 0.03f;
                Quaternion rot = flat; float y = 0f, worst = float.MaxValue;
                var ups = new List<Vector3> { upV };
                int[][] tri = { new[] { 0, 1, 2 }, new[] { 0, 1, 3 }, new[] { 0, 2, 3 }, new[] { 1, 2, 3 } };
                foreach (var k in tri)
                {
                    var cw = new Vector3[3];
                    for (int j = 0; j < 3; j++) cw[j] = new Vector3(c.x, 0, c.z) + flat * new Vector3(lcs[k[j]].x, 0, lcs[k[j]].z) + Vector3.up * h[k[j]];
                    var nrm = Vector3.Cross(cw[1] - cw[0], cw[2] - cw[0]);
                    if (nrm.sqrMagnitude < 1e-6f) continue;
                    nrm.Normalize(); if (nrm.y < 0) nrm = -nrm;
                    if (nrm.y > 0.94f) ups.Add(nrm);
                }
                foreach (var u in ups)
                {
                    var r_ = Quaternion.FromToRotation(Vector3.up, u) * flat;
                    float yy = float.MinValue;
                    for (int i = 0; i < 4; i++) yy = Mathf.Max(yy, h[i] - (r_ * lcs[i]).y);
                    // The gap that counts is under the tyres: a trailer's hitch or a camper's jack stands a little
                    // over the ground by its own build, and is not a tyre.
                    float w_ = 0f;
                    for (int i = 0; i < 4; i++) if (tyre[i]) w_ = Mathf.Max(w_, yy + (r_ * lcs[i]).y - h[i]);
                    if (w_ < worst - 1e-4f) { worst = w_; rot = r_; y = yy; }
                }
                if (worst > LastWheelGap) { LastWheelGap = worst; LastWheelGapAt = t.name + " at (" + c.x.ToString("0") + ", " + c.z.ToString("0") + ")"; }
                if (worst > 0.05f) { LastWheelsOff++; if (LastWheelsOffList.Length < 1500) LastWheelsOffList += t.name + " (" + c.x.ToString("0") + "," + c.z.ToString("0") + ") " + worst.ToString("0.00") + " h=" + string.Join("/", System.Array.ConvertAll(h, v => v.ToString("0.00"))) + "; "; }
                if (measured) LastWheelsMeasured++;
                if (y > c.y + 0.005f) lifted++;
                t.SetPositionAndRotation(new Vector3(c.x, y, c.z), rot);
                settled++;
            }
            LastLeftOffRoad = _leftOffRoad;
            LastSettled = settled; LastSettledLift = lifted; LastSettledDropped = _settleDropped.Count;
            foreach (var go in _settleDropped) { if (Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go); }
            _settleDropped.Clear();
            Physics.SyncTransforms();
        }

        /// <summary>The top of whatever ground is at (x, z): the built street and land surfaces, a lot's cover or terrace, or the land.</summary>
        float GroundUnder(Vector3 p, Transform ground, TownLotsData lots)
        {
            var world = _root.TransformPoint(new Vector3(p.x, 0f, p.z));
            float best = _curb - 0.03f + TownTerrain.Height(p.x, p.z);
            foreach (var hit in Physics.RaycastAll(world + Vector3.up * 60f, Vector3.down, 140f, ~0, QueryTriggerInteraction.Ignore))
            {
                var parent = hit.collider.transform.parent;
                if (parent != _land && parent != ground) continue;
                best = Mathf.Max(best, _root.InverseTransformPoint(hit.point).y);
            }
            if (lots == null) return best;
            foreach (var lot in lots.Lots)
            {
                if (lot.Outline == null || lot.Outline.Count < 3 || !InOutline(lot.Outline, p.x, p.z)) continue;
                float top;
                if (_terraceTop.TryGetValue(lot, out top) && lot.Terrace != null && InTris(lot.Terrace.Tris, p.x, p.z)) best = Mathf.Max(best, top);
                foreach (var g in lot.Ground)
                    if (InTris(g.Tris, p.x, p.z)) best = Mathf.Max(best, _curb - 0.03f + 0.035f + 0.03f * g.Layer + TownTerrain.Height(p.x, p.z));
                break;
            }
            return best;
        }
    }
}
