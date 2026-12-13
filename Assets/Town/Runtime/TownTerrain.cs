using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The lie of the land: how high the ground is at any point of the map, in metres above the river flats.
    /// The town is still planned flat, on a grid; this lifts it. Roads, sidewalks, lots, fences and the park follow
    /// the slope. Buildings, props and named spots stay level and are set down on it. Under each building that
    /// can be entered the ground is levelled to its door (a pad), so floors meet the sidewalk and nothing pokes
    /// up through a room.
    /// </summary>
    public static class TownTerrain
    {
        struct Pad { public Rect R; public float Level; }

        static TerrainSpec _spec;
        static float _x0, _x1, _z0, _z1;
        static readonly List<Pad> Pads = new List<Pad>();
        const float PadBlend = 4f, EdgeFade = 180f;

        public static bool Flat { get { return _spec == null; } }

        /// <summary>Takes the layout's terrain. Forgets the pads unless told to keep them.</summary>
        public static void Configure(TownLayout layout, bool keepPads = false)
        {
            _spec = layout != null ? layout.Terrain : null;
            if (layout != null) { _x0 = layout.BoundsX[0]; _x1 = layout.BoundsX[1]; _z0 = layout.BoundsZ[0]; _z1 = layout.BoundsZ[1]; }
            if (!keepPads) Pads.Clear();
        }

        public static void AddPad(Rect r, float level) { Pads.Add(new Pad { R = r, Level = level }); }

        static float Smooth(float a, float b, float v)
        {
            if (Mathf.Approximately(a, b)) return v < a ? 0 : 1;
            float t = Mathf.Clamp01((v - a) / (b - a));
            return t * t * (3 - 2 * t);
        }

        /// <summary>The south to north profile: a smooth curve through the given (z, height) points.</summary>
        static float Profile(float z)
        {
            var p = _spec.ProfileZ;
            int n = p.Count;
            if (n == 0) return 0;
            if (z <= p[0][0]) return p[0][1];
            if (z >= p[n - 1][0]) return p[n - 1][1];
            int i = 0;
            while (i < n - 2 && z > p[i + 1][0]) i++;
            float z0 = p[i][0], z1 = p[i + 1][0], h0 = p[i][1], h1 = p[i + 1][1], t = (z - z0) / (z1 - z0);
            // Slopes at the two ends from the neighbours, so the curve does not kink or terrace at a point.
            float m0 = i > 0 ? (h1 - p[i - 1][1]) / (z1 - p[i - 1][0]) : (h1 - h0) / (z1 - z0);
            float m1 = i < n - 2 ? (p[i + 2][1] - h0) / (p[i + 2][0] - z0) : (h1 - h0) / (z1 - z0);
            float t2 = t * t, t3 = t2 * t, d = z1 - z0;
            return (2 * t3 - 3 * t2 + 1) * h0 + (t3 - 2 * t2 + t) * d * m0 + (-2 * t3 + 3 * t2) * h1 + (t3 - t2) * d * m1;
        }

        /// <summary>The ground before any levelling for buildings.</summary>
        public static float Base(float x, float z)
        {
            if (_spec == null) return 0;
            float rise = _spec.RiseX != null && _spec.RiseX.Length == 2 ? Smooth(_spec.RiseX[0], _spec.RiseX[1], x) : 1f;
            float h = Profile(z) * rise;
            if (_spec.TiltEast != null) h -= _spec.TiltEast.Drop * Smooth(_spec.TiltEast.From, _spec.TiltEast.To, x);
            foreach (var hill in _spec.Hills)
            {
                float dx = x - hill.X, dz = z - hill.Z, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d < hill.Radius) { float c = Mathf.Cos(d / hill.Radius * Mathf.PI * 0.5f); h += hill.Height * c * c; }
            }
            if (_spec.Ripple != 0) h += _spec.Ripple * rise * Mathf.Sin(x * 0.021f + 1.3f) * Mathf.Sin(z * 0.017f + 0.4f);
            float beyond = Mathf.Max(Mathf.Max(_x0 - x, x - _x1), Mathf.Max(_z0 - z, z - _z1));
            if (beyond > 0) h *= 1f - Smooth(0, EdgeFade, beyond);
            // The hills round the town and the old branch embankment stand beyond the fade, where the eye ends.
            if (_spec.Rises != null)
                foreach (var r in _spec.Rises)
                {
                    float side;
                    float d = LineDistance(r.Line, x, z, out side);
                    if (side * r.Side <= 0) continue;
                    d -= r.Offset;
                    if (d <= 0 || r.Max <= 0) continue;
                    // Climbs at RisePerM where it starts and eases off towards Max: a hill's shoulder, not a ramp.
                    float u = r.RisePerM * d / r.Max;
                    float fall = r.Reach > 0 ? 1f - Smooth(r.Reach, r.Reach + 80f, d) : 1f;
                    h += r.Max * (1f - Mathf.Exp(-u)) * Smooth(0, 6f, d) * fall;
                }
            if (_spec.Banks != null)
                foreach (var b in _spec.Banks)
                {
                    float side;
                    float e = LineDistance(b.Line, x, z, out side);
                    if (e >= b.Top + b.Slope) continue;
                    float lift = e <= b.Top ? 1f : 1f - Smooth(0, b.Slope, e - b.Top);
                    h = Mathf.Max(h, h * (1f - lift) + (h + b.Height) * lift);
                }
            return h;
        }

        /// <summary>Distance from a point to a polyline, and which side it lies on (+1 left of the way the line runs).</summary>
        static float LineDistance(List<float[]> line, float x, float z, out float side)
        {
            side = 0;
            if (line == null || line.Count < 2) return float.MaxValue;
            float best = float.MaxValue;
            for (int i = 0; i + 1 < line.Count; i++)
            {
                float ax = line[i][0], az = line[i][1], bx = line[i + 1][0], bz = line[i + 1][1];
                float dx = bx - ax, dz = bz - az, l2 = dx * dx + dz * dz;
                float t = l2 > 0 ? Mathf.Clamp01(((x - ax) * dx + (z - az) * dz) / l2) : 0;
                float px = ax + dx * t, pz = az + dz * t;
                float d = Mathf.Sqrt((x - px) * (x - px) + (z - pz) * (z - pz));
                if (d < best)
                {
                    best = d;
                    float cross = dx * (z - az) - dz * (x - ax);       // > 0: left of the way the segment runs
                    side = cross >= 0 ? 1f : -1f;
                }
            }
            return best;
        }

        /// <summary>The finished ground: the base, levelled under and close around each pad.</summary>
        public static float Height(float x, float z)
        {
            if (_spec == null) return 0;
            float h = Base(x, z);
            float best = 0, sum = 0, level = 0;
            for (int i = 0; i < Pads.Count; i++)
            {
                var r = Pads[i].R;
                float dx = Mathf.Max(Mathf.Max(r.xMin - x, x - r.xMax), 0), dz = Mathf.Max(Mathf.Max(r.yMin - z, z - r.yMax), 0);
                if (dx >= PadBlend || dz >= PadBlend) continue;
                float d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d >= PadBlend) continue;
                float w = 1f - Smooth(0, PadBlend, d);
                w = w * w + 1e-4f;
                sum += w; level += w * Pads[i].Level;
                if (w > best) best = w;
            }
            return sum > 0 ? Mathf.Lerp(h, level / sum, Mathf.Min(1f, best)) : h;
        }

        public static float Height(Vector3 p) { return Height(p.x, p.z); }
    }
}
