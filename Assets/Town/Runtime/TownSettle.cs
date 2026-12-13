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

        public static int LastSettled, LastSettledLift, LastSettledDropped;
        readonly List<GameObject> _settleDropped = new List<GameObject>();

        void SettleVehicles(Transform ground)
        {
            if (_measure || _props == null) return;
            Physics.SyncTransforms();
            int settled = 0, lifted = 0;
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
                var wheels = new[] { c + along * span.x + across * span.y, c + along * span.x - across * span.y, c - along * span.x + across * span.y, c - along * span.x - across * span.y };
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
                var tilt = Quaternion.FromToRotation(Vector3.up, upV);
                float mid = (h[0] + h[1] + h[2] + h[3]) * 0.25f;
                var centre = new Vector3(c.x, mid, c.z);
                // Up by however far the worst wheel of the tilted body is still under its ground.
                float sink = 0f;
                for (int i = 0; i < 4; i++)
                {
                    var off = wheels[i] - new Vector3(c.x, wheels[i].y, c.z); off.y = 0;
                    var under = centre + tilt * off;
                    sink = Mathf.Max(sink, h[i] - under.y);
                }
                float y = mid + sink + below;
                if (y > c.y + 0.005f) lifted++;
                t.SetPositionAndRotation(new Vector3(c.x, y, c.z), tilt * flat);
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
