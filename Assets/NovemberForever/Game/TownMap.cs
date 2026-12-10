using System.Collections.Generic;
using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// A flat picture of the town, drawn from the same layout data the town is built from:
    /// streets, sidewalks, open areas and the named buildings. Filler buildings are seeded by
    /// the generator and are not on the map; the blocks they stand on are shaded by district.
    /// Nothing here touches the 3D town, so the map follows any edit to the layout file.
    /// </summary>
    public sealed class TownMap
    {
        /// <summary>Map pixels per metre.</summary>
        public const float PixelsPerMetre = 2f;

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

        static readonly Color32 Ground = C(0.17f, 0.18f, 0.17f);
        static readonly Color32 Block = C(0.24f, 0.24f, 0.23f);
        static readonly Color32 Sidewalk = C(0.40f, 0.40f, 0.39f);
        static readonly Color32 Road = C(0.60f, 0.60f, 0.58f);
        static readonly Color32 Building = C(0.31f, 0.30f, 0.29f);
        static readonly Color32 PublicBuilding = C(0.47f, 0.42f, 0.33f);

        static Color32 C(float r, float g, float b) { return new Color(r, g, b, 1f); }

        static Color32 AreaColor(string kind)
        {
            switch (kind)
            {
                case "park": case "yard": return C(0.27f, 0.33f, 0.26f);
                case "cemetery": return C(0.25f, 0.30f, 0.26f);
                case "water": return C(0.20f, 0.27f, 0.33f);
                case "tracks": case "rail_yard": return C(0.29f, 0.25f, 0.22f);
                case "industrial": return C(0.26f, 0.24f, 0.22f);
                case "overpass": return C(0.46f, 0.46f, 0.45f);
                case "landmark": return C(0.36f, 0.33f, 0.30f);
                default: return C(0.32f, 0.32f, 0.31f);   // lots, car parks, aprons
            }
        }

        public TownMap(TownLayout layout)
        {
            Layout = layout;
            float x0 = Mathf.Min(layout.BoundsX[0], layout.BoundsX[1]), x1 = Mathf.Max(layout.BoundsX[0], layout.BoundsX[1]);
            float z0 = Mathf.Min(layout.BoundsZ[0], layout.BoundsZ[1]), z1 = Mathf.Max(layout.BoundsZ[0], layout.BoundsZ[1]);
            World = Rect.MinMaxRect(x0, z0, x1, z1);
            width = Mathf.Clamp(Mathf.CeilToInt(World.width * PixelsPerMetre), 16, 4096);
            height = Mathf.Clamp(Mathf.CeilToInt(World.height * PixelsPerMetre), 16, 4096);
            pixels = new Color32[width * height];
            Draw();
            Texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "TownMap" };
            Texture.SetPixels32(pixels);
            Texture.Apply(false, false);
        }

        /// <summary>Colour of the map at a world point; clear outside the town.</summary>
        public Color32 Sample(float x, float z)
        {
            int px = (int)((x - World.xMin) * PixelsPerMetre), pz = (int)((z - World.yMin) * PixelsPerMetre);
            if (px < 0 || pz < 0 || px >= width || pz >= height) return Ground;
            return pixels[pz * width + px];
        }

        /// <summary>Where a world point falls on the texture, 0..1 each way, north up.</summary>
        public Vector2 Uv(Vector3 world)
        {
            return new Vector2((world.x - World.xMin) / World.width, (world.z - World.yMin) / World.height);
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

        // ---- Drawing ----

        void Draw()
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Ground;

            foreach (var d in Layout.Districts) Polygon(d.Outline, Block);
            foreach (var a in Layout.Areas) if (a.Kind != "overpass") Polygon(a.Outline, AreaColor(a.Kind));

            // Sidewalks under roads, each run on past its ends so corners join up.
            foreach (var s in Layout.Streets) Street(s, s.RoadWidth * 0.5f + s.SidewalkWidth, 6f, false);
            foreach (var s in Layout.Streets) Street(s, s.RoadWidth * 0.5f, 3.5f, true);

            foreach (var p in Layout.Places)
            {
                if (p.Kind == "spot") continue;
                Rect r;
                if (!Footprint(p, out r)) continue;
                FillRect(r, p.Public ? PublicBuilding : Building);
                // A dark edge, so a row of buildings reads as separate buildings.
                Outline(r, C(0.14f, 0.14f, 0.14f));
                if (p.Public && !string.IsNullOrEmpty(p.Name)) Labels.Add(new Label { Text = p.Name, At = r.center, Kind = 2 });
            }

            foreach (var a in Layout.Areas) if (a.Kind == "overpass") Polygon(a.Outline, AreaColor(a.Kind));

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

        static float Length(StreetSpec s) { return new Vector2(s.End[0] - s.Start[0], s.End[1] - s.Start[1]).magnitude; }

        void Street(StreetSpec s, float half, float runOn, bool road)
        {
            Vector2 a = new Vector2(s.Start[0], s.Start[1]), b = new Vector2(s.End[0], s.End[1]);
            if ((b - a).magnitude < 1f) return;
            bool ew = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.y - a.y);
            float runA = runOn, runB = runOn;
            if (road)
                foreach (var e in Layout.Edges)
                {
                    if (e.Street != s.Id || e.Kind != "exit" || e.At == null || e.At.Length < 2) continue;
                    var at = new Vector2(e.At[0], e.At[1]);
                    if ((at - a).magnitude < 1f) runA = Layout.Overrun;
                    if ((at - b).magnitude < 1f) runB = Layout.Overrun;
                }
            Vector2 lo = Vector2.Min(a, b), hi = Vector2.Max(a, b);
            bool aLow = ew ? a.x <= b.x : a.y <= b.y;
            float runLo = aLow ? runA : runB, runHi = aLow ? runB : runA;
            Rect r = ew
                ? Rect.MinMaxRect(lo.x - runLo, a.y - half, hi.x + runHi, a.y + half)
                : Rect.MinMaxRect(a.x - half, lo.y - runLo, a.x + half, hi.y + runHi);
            FillRect(r, road ? Road : Sidewalk);
        }

        /// <summary>A named building's footprint, worked out the same way the town generator places it.</summary>
        bool Footprint(PlaceSpec p, out Rect r)
        {
            r = default(Rect);
            StreetSpec s = null;
            foreach (var t in Layout.Streets) if (t.Id == p.Street) { s = t; break; }
            if (s == null) return false;
            bool ew = Mathf.Abs(s.End[0] - s.Start[0]) > Mathf.Abs(s.End[1] - s.Start[1]);
            float front = s.RoadWidth * 0.5f + Mathf.Max(0, s.SidewalkWidth);
            float half = p.Frontage * 0.5f;
            if (ew)
            {
                float z = s.Start[1];
                bool south = p.Side == "south";
                r = south ? Rect.MinMaxRect(p.At - half, z - front - p.Depth, p.At + half, z - front)
                          : Rect.MinMaxRect(p.At - half, z + front, p.At + half, z + front + p.Depth);
            }
            else
            {
                float x = s.Start[0];
                bool west = p.Side == "west";
                r = west ? Rect.MinMaxRect(x - front - p.Depth, p.At - half, x - front, p.At + half)
                         : Rect.MinMaxRect(x + front, p.At - half, x + front + p.Depth, p.At + half);
            }
            return true;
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

        void FillRect(Rect r, Color32 c)
        {
            int px0 = Mathf.Max(0, Mathf.FloorToInt((r.xMin - World.xMin) * PixelsPerMetre));
            int px1 = Mathf.Min(width - 1, Mathf.CeilToInt((r.xMax - World.xMin) * PixelsPerMetre) - 1);
            int pz0 = Mathf.Max(0, Mathf.FloorToInt((r.yMin - World.yMin) * PixelsPerMetre));
            int pz1 = Mathf.Min(height - 1, Mathf.CeilToInt((r.yMax - World.yMin) * PixelsPerMetre) - 1);
            for (int z = pz0; z <= pz1; z++)
                for (int x = px0; x <= px1; x++)
                    pixels[z * width + x] = c;
        }

        void Outline(Rect r, Color32 c)
        {
            float t = 1f / PixelsPerMetre;
            FillRect(new Rect(r.xMin, r.yMin, r.width, t), c);
            FillRect(new Rect(r.xMin, r.yMax - t, r.width, t), c);
            FillRect(new Rect(r.xMin, r.yMin, t, r.height), c);
            FillRect(new Rect(r.xMax - t, r.yMin, t, r.height), c);
        }

        /// <summary>Fills any simple outline, one pixel row at a time.</summary>
        void Polygon(List<float[]> outline, Color32 c)
        {
            if (outline == null || outline.Count < 3) return;
            var b = Extent(outline);
            int pz0 = Mathf.Max(0, Mathf.FloorToInt((b.yMin - World.yMin) * PixelsPerMetre));
            int pz1 = Mathf.Min(height - 1, Mathf.CeilToInt((b.yMax - World.yMin) * PixelsPerMetre));
            var xs = new List<float>();
            for (int pz = pz0; pz <= pz1; pz++)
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
                    int px0 = Mathf.Max(0, Mathf.RoundToInt((xs[i] - World.xMin) * PixelsPerMetre));
                    int px1 = Mathf.Min(width - 1, Mathf.RoundToInt((xs[i + 1] - World.xMin) * PixelsPerMetre) - 1);
                    for (int px = px0; px <= px1; px++) pixels[pz * width + px] = c;
                }
            }
        }
    }
}
