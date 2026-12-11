using System.Collections.Generic;
using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// A top-down picture of the town, painted once from the same layout data the town is built from.
    /// Lit like a late November afternoon: the low sun sits in the north-west, so every roof has a
    /// bright and a dark edge and throws a shadow as long as the building is tall. Named buildings
    /// are drawn where the generator puts them. The seeded filler buildings are not in the data, so
    /// the map stands in its own row of them along every sidewalk, in the district's mix; close
    /// enough to read as a street of buildings, not a promise of which door is where.
    /// Nothing here touches the 3D town, so the map follows any edit to the layout file.
    /// </summary>
    public sealed class TownMap
    {
        /// <summary>Map pixels per metre.</summary>
        public const int PixelsPerMetre = 2;

        public readonly TownLayout Layout;
        public readonly Texture2D Texture;
        /// <summary>World rectangle the texture covers, x east and y north.</summary>
        public readonly Rect World;

        readonly Color32[] pixels;
        readonly int width, height;

        public sealed class Label
        {
            public string Text;
            public Vector2 At;
            /// <summary>0 street, 1 area, 2 named public building.</summary>
            public int Kind;
        }

        public readonly List<Label> Labels = new List<Label>();

        struct Building
        {
            public Rect R;
            public float Height;
            public Color Roof;
        }

        readonly List<Building> buildings = new List<Building>();

        static readonly Color Ground = Hex(0x1a1c1e);
        static readonly Color Block = Hex(0x2e3234);
        static readonly Color Sidewalk = Hex(0x8a8c8a);
        static readonly Color Road = Hex(0x55585b);
        static readonly Color RoadLine = Hex(0xa3a08f);
        static readonly Color Shadow = Hex(0x101214);
        static readonly Color PublicRoof = Hex(0x8a7457);
        static readonly Color NamedRoof = Hex(0x3e4549);
        static readonly Color Leaf = Hex(0x3d4a36);
        static readonly Color[] Roofs = { Hex(0x4a4f53), Hex(0x54504c), Hex(0x4f4744), Hex(0x454b50), Hex(0x5a5853) };

        static Color Hex(int rgb) { return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f); }

        public TownMap(TownLayout layout)
        {
            Layout = layout;
            float x0 = Mathf.Min(layout.BoundsX[0], layout.BoundsX[1]), x1 = Mathf.Max(layout.BoundsX[0], layout.BoundsX[1]);
            float z0 = Mathf.Min(layout.BoundsZ[0], layout.BoundsZ[1]), z1 = Mathf.Max(layout.BoundsZ[0], layout.BoundsZ[1]);
            World = Rect.MinMaxRect(x0, z0, x1, z1);
            width = Mathf.Clamp(Mathf.CeilToInt(World.width * PixelsPerMetre), 16, 4096);
            height = Mathf.Clamp(Mathf.CeilToInt(World.height * PixelsPerMetre), 16, 4096);
            pixels = new Color32[width * height];
            Paint();
            Texture = new Texture2D(width, height, TextureFormat.RGBA32, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, anisoLevel = 4, name = "TownMap" };
            Texture.SetPixels32(pixels);
            Texture.Apply(true, false);
        }

        /// <summary>Colour of the map at a world point, smoothed between pixels.</summary>
        public Color32 Sample(float x, float z)
        {
            float fx = (x - World.xMin) * PixelsPerMetre - 0.5f, fz = (z - World.yMin) * PixelsPerMetre - 0.5f;
            int ix = Mathf.FloorToInt(fx), iz = Mathf.FloorToInt(fz);
            if (ix < 0 || iz < 0 || ix >= width - 1 || iz >= height - 1) return Ground;
            float tx = fx - ix, tz = fz - iz;
            int k = iz * width + ix;
            var a = Color32.Lerp(pixels[k], pixels[k + 1], tx);
            var b = Color32.Lerp(pixels[k + width], pixels[k + width + 1], tx);
            return Color32.Lerp(a, b, tz);
        }

        /// <summary>The name of the street the point is on or beside, or null.</summary>
        public string StreetAt(Vector3 p)
        {
            string best = null;
            float bestGap = 3f;
            foreach (var s in Layout.Streets)
            {
                Vector2 a = new Vector2(s.Start[0], s.Start[1]), b = new Vector2(s.End[0], s.End[1]);
                Vector2 q = new Vector2(p.x, p.z), ab = b - a;
                float t = ab.sqrMagnitude < 0.01f ? 0 : Mathf.Clamp01(Vector2.Dot(q - a, ab) / ab.sqrMagnitude);
                float gap = (q - (a + ab * t)).magnitude - (s.RoadWidth * 0.5f + s.SidewalkWidth);
                if (gap < bestGap) { bestGap = gap; best = s.Name; }
            }
            return best;
        }

        // ---- Painting, bottom layer first ----

        void Paint()
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Ground;
            foreach (var d in Layout.Districts) Polygon(d.Outline, Block);
            foreach (var a in Layout.Areas) Area(a);

            foreach (var s in Layout.Streets) StreetBand(s, Front(s), 6f, false);
            foreach (var s in Layout.Streets) StreetBand(s, s.RoadWidth * 0.5f, 3.5f, true);
            foreach (var s in Layout.Streets) CentreLine(s);

            NamedBuildings();
            FillerBuildings();
            var trees = Trees();

            AmbientOcclusion();
            foreach (var b in buildings) CastShadow(b);
            foreach (var t in trees) Disc(t.x + t.z * 0.8f, t.y - t.z * 0.8f, t.z, Shadow, 0.4f);
            foreach (var b in buildings) Roof(b);
            foreach (var t in trees) Canopy(t);
            foreach (var a in Layout.Areas) if (a.Kind == "overpass" && a.Outline.Count >= 3) Overpass(Extent(a.Outline));
            Grain();
            Names();
        }

        static float Front(StreetSpec s) { return s.RoadWidth * 0.5f + Mathf.Max(0, s.SidewalkWidth); }
        static bool EastWest(StreetSpec s) { return Mathf.Abs(s.End[0] - s.Start[0]) > Mathf.Abs(s.End[1] - s.Start[1]); }
        static float Length(StreetSpec s) { return new Vector2(s.End[0] - s.Start[0], s.End[1] - s.Start[1]).magnitude; }

        void Area(AreaSpec a)
        {
            if (a.Outline.Count < 3 || a.Kind == "overpass") return;
            var r = Extent(a.Outline);
            var rng = new System.Random(StableHash(a.Id));
            switch (a.Kind)
            {
                case "water":
                    Polygon(a.Outline, Hex(0x1e3340));
                    // Light catching the current.
                    for (int i = 0; i < (int)(r.width * r.height / 15f); i++)
                    {
                        float x = r.xMin + (float)rng.NextDouble() * r.width, z = r.yMin + (float)rng.NextDouble() * r.height;
                        if (Inside(a.Outline, x, z)) FillRect(new Rect(x, z, 2.5f, 0.5f), Hex(0x2a4553), 0.8f);
                    }
                    break;
                case "park": Polygon(a.Outline, Hex(0x29372b)); break;
                case "cemetery":
                    Polygon(a.Outline, Hex(0x2a3430));
                    for (float z = r.yMin + 4; z < r.yMax - 3; z += 4)
                        for (float x = r.xMin + 4; x < r.xMax - 3; x += 4)
                            FillRect(new Rect(x, z, 1.2f, 0.6f), Hex(0x59605a));
                    break;
                case "yard": Polygon(a.Outline, Hex(0x2d3330)); break;
                case "tracks": case "rail_yard":
                    Polygon(a.Outline, Hex(0x2e2a27));
                    Rails(r, a.Kind == "tracks" ? 2 : 4);
                    break;
                case "industrial": Polygon(a.Outline, Hex(0x2f2d2b)); break;
                case "landmark":
                    Polygon(a.Outline, Hex(0x2f3133));
                    buildings.Add(new Building { R = Shrink(r, 3f), Height = 14f, Roof = Hex(0x5f5c57) });
                    break;
                default: Polygon(a.Outline, Hex(0x33363a)); break;   // lots, car parks, aprons
            }
        }

        void Rails(Rect r, int tracks)
        {
            bool northSouth = r.height > r.width;
            for (int k = 0; k < tracks; k++)
            {
                float c = northSouth ? r.xMin + r.width * (k + 0.5f) / tracks : r.yMin + r.height * (k + 0.5f) / tracks;
                float from = northSouth ? r.yMin : r.xMin, to = northSouth ? r.yMax : r.xMax;
                for (float t = from; t < to; t += 1.2f)
                    FillRect(northSouth ? new Rect(c - 1.4f, t, 2.8f, 0.5f) : new Rect(t, c - 1.4f, 0.5f, 2.8f), Hex(0x3c3631));
                foreach (float side in new[] { -0.75f, 0.75f })
                    FillRect(northSouth ? new Rect(c + side - 0.25f, from, 0.5f, to - from) : new Rect(from, c + side - 0.25f, to - from, 0.5f), Hex(0x85817a));
            }
        }

        void StreetBand(StreetSpec s, float half, float runOn, bool road)
        {
            Vector2 a = new Vector2(s.Start[0], s.Start[1]), b = new Vector2(s.End[0], s.End[1]);
            if ((b - a).magnitude < 1f) return;
            bool ew = EastWest(s);
            float runA = runOn, runB = runOn;
            if (road)
                foreach (var e in Layout.Edges)
                {
                    // A way out of town runs on into the fog.
                    if (e.Street != s.Id || e.Kind != "exit" || e.At == null || e.At.Length < 2) continue;
                    var at = new Vector2(e.At[0], e.At[1]);
                    if ((at - a).magnitude < 1f) runA = Layout.Overrun;
                    if ((at - b).magnitude < 1f) runB = Layout.Overrun;
                }
            Vector2 lo = Vector2.Min(a, b), hi = Vector2.Max(a, b);
            bool aLow = ew ? a.x <= b.x : a.y <= b.y;
            float runLo = aLow ? runA : runB, runHi = aLow ? runB : runA;
            FillRect(ew ? Rect.MinMaxRect(lo.x - runLo, a.y - half, hi.x + runHi, a.y + half)
                        : Rect.MinMaxRect(a.x - half, lo.y - runLo, a.x + half, hi.y + runHi), road ? Road : Sidewalk);
        }

        void CentreLine(StreetSpec s)
        {
            if (s.RoadWidth < 6f) return;
            bool ew = EastWest(s);
            float lo = ew ? Mathf.Min(s.Start[0], s.End[0]) : Mathf.Min(s.Start[1], s.End[1]);
            float hi = ew ? Mathf.Max(s.Start[0], s.End[0]) : Mathf.Max(s.Start[1], s.End[1]);
            for (float t = lo + 6f; t < hi - 6f; t += 7f)
                FillRect(ew ? new Rect(t, s.Start[1] - 0.25f, 3f, 0.5f) : new Rect(s.Start[0] - 0.25f, t, 0.5f, 3f), RoadLine, 0.55f);
        }

        // ---- Buildings ----

        void NamedBuildings()
        {
            foreach (var p in Layout.Places)
            {
                if (p.Kind == "spot") continue;
                Rect r;
                if (!Footprint(p, out r)) continue;
                buildings.Add(new Building { R = r, Height = p.BuiltHeight, Roof = p.Public ? PublicRoof : NamedRoof });
                if (p.Public && !string.IsNullOrEmpty(p.Name)) Labels.Add(new Label { Text = p.Name, At = r.center, Kind = 2 });
            }
        }

        /// <summary>A named building's footprint, worked out the same way the town generator places it.</summary>
        bool Footprint(PlaceSpec p, out Rect r)
        {
            r = default(Rect);
            StreetSpec s = null;
            foreach (var t in Layout.Streets) if (t.Id == p.Street) { s = t; break; }
            if (s == null) return false;
            float front = Front(s), half = p.Frontage * 0.5f;
            if (EastWest(s))
            {
                float z = s.Start[1];
                r = p.Side == "south" ? Rect.MinMaxRect(p.At - half, z - front - p.Depth, p.At + half, z - front)
                                      : Rect.MinMaxRect(p.At - half, z + front, p.At + half, z + front + p.Depth);
            }
            else
            {
                float x = s.Start[0];
                r = p.Side == "west" ? Rect.MinMaxRect(x - front - p.Depth, p.At - half, x - front, p.At + half)
                                     : Rect.MinMaxRect(x + front, p.At - half, x + front + p.Depth, p.At + half);
            }
            return true;
        }

        void FillerBuildings()
        {
            var named = new List<Rect>();
            foreach (var b in buildings) named.Add(b.R);
            var areas = new List<Rect>();
            foreach (var a in Layout.Areas) if (a.Outline.Count >= 3) areas.Add(Extent(a.Outline));

            for (int si = 0; si < Layout.Streets.Count; si++)
            {
                var s = Layout.Streets[si];
                if (s.SidewalkWidth < 1f || Length(s) < 1f) continue;
                bool ew = EastWest(s);
                float lo = ew ? Mathf.Min(s.Start[0], s.End[0]) : Mathf.Min(s.Start[1], s.End[1]);
                float len = Length(s), front = Front(s), line = ew ? s.Start[1] : s.Start[0];
                for (int side = 0; side < 2; side++)
                {
                    float dir = side == 0 ? 1f : -1f;
                    var rng = new System.Random(Layout.Seed * 31 + si * 2 + side);
                    for (float u = 0; u < len;)
                    {
                        float w = Rand(rng, 8f, 16f), depth = Rand(rng, 10f, 16f);
                        float a0 = lo + u + 0.3f, a1 = lo + u + w - 0.3f;
                        float b0 = dir > 0 ? line + front : line - front - depth, b1 = dir > 0 ? line + front + depth : line - front;
                        u += w;
                        var r = ew ? Rect.MinMaxRect(a0, b0, a1, b1) : Rect.MinMaxRect(b0, a0, b1, a1);
                        double roll = rng.NextDouble();
                        int storeys = rng.Next(4);
                        var district = DistrictOf(r);
                        if (district == null) continue;
                        float vacant, houses;
                        district.Filler.TryGetValue("vacant_lots", out vacant);
                        district.Filler.TryGetValue("houses", out houses);
                        if (roll < vacant) continue;
                        if (Hits(r, named, 1f) || Hits(r, areas, 0.5f) || HitsStreet(r, s)) continue;
                        bool clash = false;
                        foreach (var b in buildings) if (Overlap(r, b.R, 0.2f)) { clash = true; break; }
                        if (clash) continue;
                        // Houses keep low; the core has its walk-ups.
                        float h = houses > 0.3f ? (storeys < 3 ? 1 : 2) : 1 + Mathf.Min(storeys, 2);
                        buildings.Add(new Building { R = r, Height = h * 3.1f + 0.5f, Roof = Roofs[(StableHash(si + ":" + side + ":" + u) & 0x7fffffff) % Roofs.Length] });
                    }
                }
            }
        }

        DistrictSpec DistrictOf(Rect r)
        {
            foreach (var d in Layout.Districts)
                if (Inside(d.Outline, r.xMin, r.yMin) && Inside(d.Outline, r.xMax, r.yMin) && Inside(d.Outline, r.xMin, r.yMax) && Inside(d.Outline, r.xMax, r.yMax))
                    return d;
            return null;
        }

        bool HitsStreet(Rect r, StreetSpec own)
        {
            foreach (var t in Layout.Streets)
            {
                float f = Front(t);
                var c = EastWest(t)
                    ? Rect.MinMaxRect(Mathf.Min(t.Start[0], t.End[0]), t.Start[1] - f, Mathf.Max(t.Start[0], t.End[0]), t.Start[1] + f)
                    : Rect.MinMaxRect(t.Start[0] - f, Mathf.Min(t.Start[1], t.End[1]), t.Start[0] + f, Mathf.Max(t.Start[1], t.End[1]));
                if (Overlap(r, c, t == own ? -0.2f : 0.5f)) return true;
            }
            return false;
        }

        void CastShadow(Building b)
        {
            // Sun low in the north-west: shadows fall south-east, as long as half the height again.
            float length = b.Height * 0.55f;
            int steps = Mathf.Max(1, Mathf.CeilToInt(length * PixelsPerMetre));
            for (int k = 1; k <= steps; k++)
            {
                float t = k / (float)steps * length * 0.7f;
                FillRect(new Rect(b.R.x + t, b.R.y - t, b.R.width, b.R.height), Shadow, 0.22f);
            }
        }

        void Roof(Building b)
        {
            var r = b.R;
            float lift = Mathf.Min(1f, 0.75f + b.Height / 40f) * 1.15f;
            var roof = Scale(b.Roof, lift);
            const float e = 0.7f;
            FillRect(r, roof);
            FillRect(Rect.MinMaxRect(r.xMin, r.yMax - e, r.xMax, r.yMax), Scale(roof, 1.35f));   // lit north edge
            FillRect(Rect.MinMaxRect(r.xMin, r.yMin, r.xMin + e, r.yMax), Scale(roof, 1.2f));    // lit west edge
            FillRect(Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, r.yMin + e), Scale(roof, 0.55f));   // south edge in shade
            FillRect(Rect.MinMaxRect(r.xMax - e, r.yMin, r.xMax, r.yMax), Scale(roof, 0.65f));   // east edge in shade
            if (r.width > 6f && r.height > 6f && b.Height > 6f)
            {
                // A vent or stair box on a big flat roof.
                var c = r.center;
                FillRect(new Rect(c.x - 1f, c.y - 1f, 2f, 2f), Scale(roof, 0.8f));
                FillRect(new Rect(c.x - 1f, c.y + 0.5f, 2f, 0.5f), Scale(roof, 1.3f));
            }
        }

        void Overpass(Rect r)
        {
            FillRect(new Rect(r.x + 2f, r.y - 2f, r.width, r.height), Shadow, 0.6f);
            FillRect(r, Hex(0x6c6f72));
            FillRect(Rect.MinMaxRect(r.xMin, r.yMax - 0.6f, r.xMax, r.yMax), Hex(0x8c8f92));
            FillRect(Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, r.yMin + 0.6f), Hex(0x4a4d50));
        }

        // ---- Trees: x, y is the trunk in world metres, z the canopy radius ----

        List<Vector3> Trees()
        {
            var trees = new List<Vector3>();
            var keepOut = new List<Rect>();
            foreach (var b in buildings) keepOut.Add(Grow(b.R, 3f));
            foreach (var s in Layout.Streets)
            {
                float f = Front(s) + 2f;
                keepOut.Add(EastWest(s)
                    ? Rect.MinMaxRect(Mathf.Min(s.Start[0], s.End[0]) - 6f, s.Start[1] - f, Mathf.Max(s.Start[0], s.End[0]) + 6f, s.Start[1] + f)
                    : Rect.MinMaxRect(s.Start[0] - f, Mathf.Min(s.Start[1], s.End[1]) - 6f, s.Start[0] + f, Mathf.Max(s.Start[1], s.End[1]) + 6f));
            }
            var rng = new System.Random(Layout.Seed + 7);
            foreach (var a in Layout.Areas)
            {
                if (a.Outline.Count < 3) continue;
                if (a.Kind == "park") Scatter(a.Outline, 0.0057f, 3f, 5.5f, null, trees, rng);
                else keepOut.Add(Grow(Extent(a.Outline), 2f));
            }
            foreach (var d in Layout.Districts)
            {
                float houses;
                d.Filler.TryGetValue("houses", out houses);
                Scatter(d.Outline, houses > 0.3f ? 0.0036f : 0.001f, 2.5f, 4.5f, keepOut, trees, rng);
            }
            return trees;
        }

        void Scatter(List<float[]> outline, float perSquareMetre, float rMin, float rMax, List<Rect> keepOut, List<Vector3> into, System.Random rng)
        {
            if (outline == null || outline.Count < 3) return;
            var r = Extent(outline);
            int want = (int)(r.width * r.height * perSquareMetre);
            for (int i = 0; i < want; i++)
            {
                float x = r.xMin + (float)rng.NextDouble() * r.width, z = r.yMin + (float)rng.NextDouble() * r.height;
                float radius = Rand(rng, rMin, rMax);
                if (!Inside(outline, x, z)) continue;
                if (keepOut != null && Hits(new Rect(x, z, 0.01f, 0.01f), keepOut, 0f)) continue;
                into.Add(new Vector3(x, z, radius));
            }
        }

        void Canopy(Vector3 t)
        {
            int cx = Px(t.x), cz = Pz(t.y), R = Mathf.CeilToInt(t.z * PixelsPerMetre);
            for (int dz = -R; dz <= R; dz++)
                for (int dx = -R; dx <= R; dx++)
                {
                    if (dx * dx + dz * dz > R * R) continue;
                    int x = cx + dx, z = cz + dz;
                    if (x < 0 || z < 0 || x >= width || z >= height) continue;
                    // Brighter on the side the sun is on.
                    float lit = 0.5f + 0.5f * Mathf.Max(0f, (-dx + dz) / (1.4f * R));
                    pixels[z * width + x] = Scale(Leaf, 0.75f + 0.5f * lit);
                }
        }

        void Disc(float wx, float wz, float rad, Color c, float alpha)
        {
            int cx = Px(wx), cz = Pz(wz), R = Mathf.CeilToInt(rad * PixelsPerMetre);
            for (int dz = -R; dz <= R; dz++)
                for (int dx = -R; dx <= R; dx++)
                {
                    int x = cx + dx, z = cz + dz;
                    if (dx * dx + dz * dz > R * R || x < 0 || z < 0 || x >= width || z >= height) continue;
                    Blend(z * width + x, c, alpha);
                }
        }

        // ---- Finishing ----

        /// <summary>The ground darkens close to buildings, so they sit on it instead of floating.</summary>
        void AmbientOcclusion()
        {
            var mask = new float[width * height];
            foreach (var b in buildings)
            {
                int x0 = Mathf.Max(0, Px(b.R.xMin)), x1 = Mathf.Min(width - 1, Px(b.R.xMax));
                int z0 = Mathf.Max(0, Pz(b.R.yMin)), z1 = Mathf.Min(height - 1, Pz(b.R.yMax));
                for (int z = z0; z <= z1; z++)
                    for (int x = x0; x <= x1; x++) mask[z * width + x] = 1f;
            }
            var tmp = new float[mask.Length];
            for (int pass = 0; pass < 2; pass++)
            {
                BoxBlur(mask, tmp, width, height, 5, true);
                BoxBlur(tmp, mask, width, height, 5, false);
            }
            for (int i = 0; i < pixels.Length; i++)
                if (mask[i] > 0.001f) pixels[i] = Scale(pixels[i], 1f - 0.45f * mask[i]);
        }

        static void BoxBlur(float[] src, float[] dst, int w, int h, int radius, bool horizontal)
        {
            int lines = horizontal ? h : w, len = horizontal ? w : h;
            float inv = 1f / (radius * 2 + 1);
            for (int l = 0; l < lines; l++)
            {
                float sum = 0;
                for (int i = -radius; i <= radius; i++) sum += src[Index(l, Mathf.Clamp(i, 0, len - 1), w, horizontal)];
                for (int i = 0; i < len; i++)
                {
                    dst[Index(l, i, w, horizontal)] = sum * inv;
                    sum += src[Index(l, Mathf.Min(i + radius + 1, len - 1), w, horizontal)] - src[Index(l, Mathf.Max(i - radius, 0), w, horizontal)];
                }
            }
        }

        static int Index(int line, int i, int w, bool horizontal) { return horizontal ? line * w + i : i * w + line; }

        /// <summary>A little film grain, the same every time.</summary>
        void Grain()
        {
            uint state = 2463534242u;
            for (int i = 0; i < pixels.Length; i++)
            {
                state ^= state << 13; state ^= state >> 17; state ^= state << 5;
                int n = (int)(state % 7u) - 3;
                var c = pixels[i];
                c.r = (byte)Mathf.Clamp(c.r + n, 0, 255);
                c.g = (byte)Mathf.Clamp(c.g + n, 0, 255);
                c.b = (byte)Mathf.Clamp(c.b + n, 0, 255);
                pixels[i] = c;
            }
        }

        void Names()
        {
            foreach (var a in Layout.Areas)
            {
                if (string.IsNullOrEmpty(a.Name) || a.Outline.Count < 3) continue;
                var r = Extent(a.Outline);
                if (r.width * r.height < 1500f) continue;   // back lots and aprons are too small to name
                Labels.Add(new Label { Text = a.Name, At = r.center, Kind = 1 });
            }
            // Each street name once, on the longest run that carries it.
            var longest = new Dictionary<string, StreetSpec>();
            foreach (var s in Layout.Streets)
            {
                if (string.IsNullOrEmpty(s.Name)) continue;
                StreetSpec have;
                if (!longest.TryGetValue(s.Name, out have) || Length(s) > Length(have)) longest[s.Name] = s;
            }
            foreach (var s in longest.Values)
                Labels.Add(new Label { Text = s.Name, At = new Vector2((s.Start[0] + s.End[0]) * 0.5f, (s.Start[1] + s.End[1]) * 0.5f), Kind = 0 });
        }

        // ---- Pixels ----

        int Px(float x) { return Mathf.RoundToInt((x - World.xMin) * PixelsPerMetre); }
        int Pz(float z) { return Mathf.RoundToInt((z - World.yMin) * PixelsPerMetre); }

        static Color32 Scale(Color32 c, float f)
        {
            return new Color32((byte)Mathf.Clamp(c.r * f, 0, 255), (byte)Mathf.Clamp(c.g * f, 0, 255), (byte)Mathf.Clamp(c.b * f, 0, 255), 255);
        }

        static Color Scale(Color c, float f) { return new Color(Mathf.Clamp01(c.r * f), Mathf.Clamp01(c.g * f), Mathf.Clamp01(c.b * f), 1f); }

        void Blend(int k, Color c, float alpha)
        {
            Color old = pixels[k];
            pixels[k] = Color.Lerp(old, c, alpha);
        }

        void FillRect(Rect r, Color c, float alpha = 1f)
        {
            int x0 = Mathf.Max(0, Px(r.xMin)), x1 = Mathf.Min(width, Px(r.xMax));
            int z0 = Mathf.Max(0, Pz(r.yMin)), z1 = Mathf.Min(height, Pz(r.yMax));
            if (x1 <= x0 && r.width > 0.01f && x0 < width) x1 = x0 + 1;   // never thinner than a pixel
            if (z1 <= z0 && r.height > 0.01f && z0 < height) z1 = z0 + 1;
            Color32 solid = c;
            for (int z = z0; z < z1; z++)
                for (int x = x0; x < x1; x++)
                {
                    int k = z * width + x;
                    if (alpha >= 1f) pixels[k] = solid;
                    else Blend(k, c, alpha);
                }
        }

        /// <summary>Fills any simple outline, one pixel row at a time.</summary>
        void Polygon(List<float[]> outline, Color c)
        {
            if (outline == null || outline.Count < 3) return;
            var b = Extent(outline);
            int z0 = Mathf.Max(0, Pz(b.yMin)), z1 = Mathf.Min(height - 1, Pz(b.yMax));
            var xs = new List<float>();
            Color32 solid = c;
            for (int pz = z0; pz <= z1; pz++)
            {
                float z = World.yMin + (pz + 0.5f) / PixelsPerMetre;
                xs.Clear();
                for (int i = 0; i < outline.Count; i++)
                {
                    var p = outline[i];
                    var q = outline[(i + 1) % outline.Count];
                    if (p == null || q == null || p.Length < 2 || q.Length < 2) continue;
                    if ((p[1] <= z) == (q[1] <= z)) continue;
                    xs.Add(p[0] + (z - p[1]) / (q[1] - p[1]) * (q[0] - p[0]));
                }
                xs.Sort();
                for (int i = 0; i + 1 < xs.Count; i += 2)
                {
                    int x0 = Mathf.Max(0, Px(xs[i])), x1 = Mathf.Min(width, Px(xs[i + 1]));
                    for (int px = x0; px < x1; px++) pixels[pz * width + px] = solid;
                }
            }
        }

        // ---- Geometry ----

        static bool Inside(List<float[]> outline, float x, float z)
        {
            bool inside = false;
            for (int i = 0, j = outline.Count - 1; i < outline.Count; j = i++)
            {
                var a = outline[i];
                var b = outline[j];
                if (a == null || b == null || a.Length < 2 || b.Length < 2) continue;
                if ((a[1] > z) != (b[1] > z) && x < (b[0] - a[0]) * (z - a[1]) / (b[1] - a[1]) + a[0]) inside = !inside;
            }
            return inside;
        }

        static Rect Extent(List<float[]> pts)
        {
            float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
            foreach (var p in pts)
            {
                if (p == null || p.Length < 2) continue;
                x0 = Mathf.Min(x0, p[0]); x1 = Mathf.Max(x1, p[0]);
                z0 = Mathf.Min(z0, p[1]); z1 = Mathf.Max(z1, p[1]);
            }
            return x0 > x1 ? default(Rect) : Rect.MinMaxRect(x0, z0, x1, z1);
        }

        static bool Overlap(Rect a, Rect b, float margin)
        {
            return a.xMin < b.xMax + margin && b.xMin < a.xMax + margin && a.yMin < b.yMax + margin && b.yMin < a.yMax + margin;
        }

        static bool Hits(Rect r, List<Rect> others, float margin)
        {
            foreach (var o in others) if (Overlap(r, o, margin)) return true;
            return false;
        }

        static Rect Grow(Rect r, float by) { return Rect.MinMaxRect(r.xMin - by, r.yMin - by, r.xMax + by, r.yMax + by); }
        static Rect Shrink(Rect r, float by) { return Grow(r, -by); }
        static float Rand(System.Random rng, float a, float b) { return a + (float)rng.NextDouble() * (b - a); }

        static int StableHash(string s)
        {
            unchecked
            {
                int h = 23;
                foreach (char ch in s ?? "") h = h * 31 + ch;
                return h;
            }
        }
    }
}
