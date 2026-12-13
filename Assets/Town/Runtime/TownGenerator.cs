using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Town
{
    /// <summary>
    /// Turns a TownLayout into a walkable town under one root: a grid of streets, the named places along
    /// them, seeded filler buildings per district, open areas, street furniture, named anchors and a NavMesh.
    /// Everything is positioned in the root's local space. Same layout and seed always give the same town.
    /// </summary>
    public sealed partial class TownGenerator
    {
        static readonly string[] FillerSigns =
        {
            "FOR LEASE", "PAWN", "TV REPAIR", "FOR LEASE", "BARBER", "TAX SERVICE", "DISCOUNT", "CHECKS CASHED", "FOR LEASE", "SHOE REPAIR", "CLOSED",
            "LIQUOR", "VACUUM REPAIR", "THRIFT", "FOR SALE",
        };
        static readonly string[] SignMats = { "sign_white", "sign_white", "sign_red", "sign_green" };

        // Ground classes. A higher class wins where two overlap.
        const int Lot = 0, Gravel = 1, Blacktop = 2, Water = 3, Grass = 4, Yard = 5, GravelWalk = 6, Path = 7, Sidewalk = 8, Curb = 9, Road = 10, Hole = 11;
        // What stands in the way of a new building.
        const int BCorridor = 1, BWalk = 2, BArea = 4, BBuilding = 8, BTracks = 16;

        /// <summary>One street, with the frame everything along it is placed in: u metres from its start, v metres out from the centre line.</summary>
        sealed class Way
        {
            public StreetSpec S;
            public Vector2 A, D;
            public float L, Rh, Sw;
            public bool EW;
            public float RoadA, RoadB, SideA, SideB;       // how far road and sidewalk run past each end
            public bool OpenA, OpenB, ExitA, ExitB;
            /// <summary>Runs off the grid: drawn from the lots file, never as a rectangle.</summary>
            public bool Slanted;
            /// <summary>The first and last piece of a street drawn as a bending line; the pieces between join end to end.</summary>
            public bool FirstPiece = true, LastPiece = true;
            public readonly List<Crossing> Cross = new List<Crossing>();
            public Vector2[] Normals;
            public float Front { get { return Rh + Sw; } }
            public bool Walk { get { return Sw >= 1f; } }
            public Vector2 P(float u, Vector2 n, float v) { return A + D * u + n * v; }
            public Vector3 P3(float u, Vector2 n, float v, float y) { var p = P(u, n, v); return new Vector3(p.x, y, p.y); }
            public float U(float at) { return EW ? (at - A.x) * D.x : (at - A.y) * D.y; }
            public Rect Corridor { get { return Span(P(-SideA, Normals[0], Front), P(L + SideB, Normals[1], Front)); } }
            public bool InCross(float u, float margin)
            {
                foreach (var c in Cross) if (u > c.U0 - margin && u < c.U1 + margin) return true;
                return false;
            }
        }

        struct Crossing { public float U0, U1; public Way Other; }
        struct Zone { public Rect R; public int Cls; }
        struct Block { public Rect R; public int Kind; }
        struct Shelter { public Way W; public Vector2 N; public float U; }

        readonly TownLayout _l;
        readonly Transform _root;
        readonly TownKit _kit;
        readonly TownPalette _pal;
        System.Random _rng;
        readonly float _curb;
        readonly List<Way> _ways = new List<Way>();
        readonly List<Zone> _zones = new List<Zone>();
        readonly List<Block> _blocks = new List<Block>();
        readonly List<Shelter> _shelters = new List<Shelter>();
        readonly List<Vector3> _curbUsed = new List<Vector3>();
        readonly MeshBuilder _lots = new MeshBuilder { Ground = true };
        /// <summary>A first, throwaway pass that only finds where the rooms are, so the ground can be levelled under them.</summary>
        bool _measure;
        readonly Dictionary<long, MeshBuilder> _facadeChunks = new Dictionary<long, MeshBuilder>();
        readonly Dictionary<long, MeshBuilder> _propChunks = new Dictionary<long, MeshBuilder>();
        readonly Dictionary<long, MeshBuilder> _paintChunks = new Dictionary<long, MeshBuilder>();
        readonly Dictionary<long, MeshBuilder> _woodsChunks = new Dictionary<long, MeshBuilder>();
        readonly Dictionary<string, Bounds> _propBounds = new Dictionary<string, Bounds>();
        readonly Dictionary<Color, Material> _signMats = new Dictionary<Color, Material>();
        /// <summary>How long the last NavMesh bake took, for the verify report.</summary>
        public static long LastNavMeshMs;
        Transform _hubs, _facades, _props, _anchors, _blockers, _scenery, _lamps, _land;
        Font _font;

        TownGenerator(TownLayout layout, Transform root, TownKit kit)
        {
            _l = layout; _root = root; _kit = kit;
            _pal = new TownPalette(kit);
            _rng = new System.Random(layout.Seed);
            _curb = layout.CurbHeight;
        }

        /// <summary>Builds the town under root, replacing whatever was generated before. Returns the anchors root.</summary>
        public static TownAnchors Build(TownLayout layout, Transform root, TownKit kit, bool navMesh)
        {
            TownTerrain.Configure(layout);
            if (layout.Lots == null) layout.Lots = TownLotsData.Load(layout.Id);
            if (!TownTerrain.Flat) new TownGenerator(layout, root, kit) { _measure = true }.Run(false);
            return new TownGenerator(layout, root, kit).Run(navMesh);
        }

        public static void Clear(Transform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                var child = root.GetChild(i).gameObject;
                if (child.GetComponent<Light>() != null) continue;      // the atmosphere's sun
                child.transform.SetParent(null, false);
                if (Application.isPlaying) Object.Destroy(child); else Object.DestroyImmediate(child);
            }
        }

        TownAnchors Run(bool navMesh)
        {
            Clear(_root);
            if (!_measure) { TownDoor.KeyAreas.Clear(); TownDoor.KeyAreasVersion++; }
            var ground = Container("Ground", false);
            var lots = Container("Lots", true);
            _hubs = Container("Hubs", false);
            _facades = Container("Facades", true);
            _blockers = Container("Blockers", true);
            _props = Container("Props", true);
            _scenery = Container("Scenery", true);
            _anchors = Container("TownAnchors", false);
            _lamps = Container("Streetlights", false);   // one empty marker per street light, for the night lighting
            var anchors = _anchors.gameObject.AddComponent<TownAnchors>();

            var buildClock = System.Diagnostics.Stopwatch.StartNew();
            System.Action<string> lap = what => { if (!_measure) Debug.Log("Town timing: " + what + " " + buildClock.Elapsed.TotalSeconds.ToString("0.0") + " s"); };
            Ways();
            AreaZones();
            LotsBegin();
            foreach (var p in _l.Places) if (p.Kind != "spot") Place(p);
            if (_measure) { Pockets(); return null; }
            foreach (var p in _l.Places) if (p.Kind == "spot") Spot(p);
            Areas();
            foreach (var w in _ways)
            {
                if (!DataStreets)
                {
                    foreach (var n in w.Normals) Frontage(w, n);
                    Furniture(w);
                    Paint(w);
                }
                Ends(w);
            }
            Pockets();
            DataAnchors();
            lap("places and areas");
            LotsBuild(lots);
            lap("lots");
            if (DataStreets) StreetsBuild(ground);
            lap("streets");
            if (lots != null) BackPaths(ground);
            Ground(ground, lots);
            Bus();
            SettleVehicles(ground);
            lap("vehicles settled");

            _lots.ToObject("Fences", lots, _pal, true);
            Flush(_facadeChunks, "Facades", _facades);
            Flush(_propChunks, "Props", _props);
            Flush(_woodsChunks, "Woods", _props);
            foreach (var mb in _paintChunks.Values) mb.Ground = true;
            Flush(_paintChunks, "Paint", ground);
            lap("meshes");

            if (navMesh)
            {
                var surface = _root.GetComponent<NavMeshSurface>();
                if (surface == null) surface = _root.gameObject.AddComponent<NavMeshSurface>();
                surface.collectObjects = CollectObjects.Children;
                surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                surface.layerMask = ~0;
                Physics.SyncTransforms();
                var navClock = System.Diagnostics.Stopwatch.StartNew();
                surface.BuildNavMesh();
                LastNavMeshMs = navClock.ElapsedMilliseconds;
            }
            return anchors;
        }

        Transform Container(string name, bool notWalkable)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root, false);
            if (notWalkable)
            {
                var mod = go.AddComponent<NavMeshModifier>();
                mod.overrideArea = true;
                mod.area = 1;                       // built-in "Not Walkable"
                mod.applyToChildren = true;
            }
            return go.transform;
        }

        void Flush(Dictionary<long, MeshBuilder> chunks, string name, Transform parent)
        {
            int i = 0;
            foreach (var mb in chunks.Values) mb.ToObject(name + "_" + (i++), parent, _pal, false);
        }

        static MeshBuilder Chunk(Dictionary<long, MeshBuilder> chunks, Vector3 p)
        {
            long key = ((long)Mathf.FloorToInt(p.x / 128f) << 32) ^ (uint)Mathf.FloorToInt(p.z / 128f);
            MeshBuilder mb;
            if (!chunks.TryGetValue(key, out mb)) { mb = new MeshBuilder(); chunks[key] = mb; }
            return mb;
        }

        // ---- Small geometry helpers ----

        static Rect Span(Vector2 a, Vector2 b)
        {
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        static float SegDist(Vector2 p, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            float t = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return (p - (a + ab * t)).magnitude;
        }

        static Rect Grow(Rect r, float by) { return Rect.MinMaxRect(r.xMin - by, r.yMin - by, r.xMax + by, r.yMax + by); }

        static Rect Outline(List<float[]> pts)
        {
            float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
            foreach (var p in pts)
            {
                if (p == null || p.Length < 2) continue;
                x0 = Mathf.Min(x0, p[0]); x1 = Mathf.Max(x1, p[0]); z0 = Mathf.Min(z0, p[1]); z1 = Mathf.Max(z1, p[1]);
            }
            return x0 > x1 ? new Rect(0, 0, 0, 0) : Rect.MinMaxRect(x0, z0, x1, z1);
        }

        static Vector3 V3(Vector2 p, float y) { return new Vector3(p.x, y, p.y); }
        static Quaternion Face(Vector2 n) { return Quaternion.LookRotation(new Vector3(-n.x, 0, -n.y)); }
        static float Yaw(Vector2 n) { return Face(n).eulerAngles.y; }
        float Rnd() { return (float)_rng.NextDouble(); }

        static Vector2 Normal(string side)
        {
            switch (side)
            {
                case "south": return new Vector2(0, -1);
                case "east": return new Vector2(1, 0);
                case "west": return new Vector2(-1, 0);
                default: return new Vector2(0, 1);
            }
        }

        Way WayOf(string id)
        {
            foreach (var w in _ways) if (w.S.Id == id) return w;
            return null;
        }

        void AddZone(Rect r, int cls) { if (r.width > 0.01f && r.height > 0.01f) _zones.Add(new Zone { R = r, Cls = cls }); }
        void AddBlock(Rect r, int kind) { _blocks.Add(new Block { R = r, Kind = kind }); }

        int Hits(Rect r)
        {
            int hit = 0;
            foreach (var b in _blocks) if (b.R.Overlaps(r)) hit |= b.Kind;
            return hit;
        }

        // ---- Streets ----

        void Ways()
        {
            foreach (var s in _l.Streets)
            {
                // A street the plan bends is one way per straight piece, in any direction. Without the lots file to draw
                // it, a piece is squared to the grid as before.
                var line = DataStreets ? s.Line() : new List<Vector2> { new Vector2(s.Start[0], s.Start[1]), new Vector2(s.End[0], s.End[1]) };
                for (int i = 0; i + 1 < line.Count; i++)
                {
                    var a = line[i];
                    var b = line[i + 1];
                    var w = new Way { S = s, A = a, L = (b - a).magnitude, Rh = s.RoadWidth * 0.5f, Sw = Mathf.Max(0, s.SidewalkWidth), FirstPiece = i == 0, LastPiece = i + 2 == line.Count };
                    if (w.L < 1f) continue;
                    w.D = (b - a) / w.L;
                    w.EW = Mathf.Abs(w.D.x) > Mathf.Abs(w.D.y);
                    w.Slanted = DataStreets && Mathf.Min(Mathf.Abs(w.D.x), Mathf.Abs(w.D.y)) > 0.002f;
                    if (!w.Slanted)
                    {
                        w.D = w.EW ? new Vector2(Mathf.Sign(w.D.x), 0) : new Vector2(0, Mathf.Sign(w.D.y));
                        w.Normals = w.EW ? new[] { new Vector2(0, 1), new Vector2(0, -1) } : new[] { new Vector2(1, 0), new Vector2(-1, 0) };
                    }
                    else
                    {
                        // The side to the north (or the east, on a street running nearer north-south) comes first, as on the grid.
                        var left = new Vector2(-w.D.y, w.D.x);
                        bool first = w.EW ? left.y > 0 : left.x > 0;
                        w.Normals = first ? new[] { left, -left } : new[] { -left, left };
                    }
                    if (!w.FirstPiece) { w.OpenA = true; }
                    if (!w.LastPiece) { w.OpenB = true; }
                    _ways.Add(w);
                }
            }
            // On the plan's streets, an end that stops on another street (at any angle) is a junction, not a dead end.
            if (DataStreets)
                foreach (var w in _ways)
                    foreach (var t in _ways)
                    {
                        if (t.S == w.S) continue;
                        for (int end = 0; end < 2; end++)
                        {
                            var p = end == 0 ? w.A : w.A + w.D * w.L;
                            if (SegDist(p, t.A, t.A + t.D * t.L) > t.Rh + 0.5f) continue;
                            if (end == 0) { w.OpenA = true; w.RoadA = Mathf.Max(w.RoadA, t.Rh); w.SideA = Mathf.Max(w.SideA, t.Front); }
                            else { w.OpenB = true; w.RoadB = Mathf.Max(w.RoadB, t.Rh); w.SideB = Mathf.Max(w.SideB, t.Front); }
                        }
                    }
            // Where a street ends on another, its road and sidewalks run on to fill the corner.
            foreach (var w in _ways)
            {
                foreach (var t in _ways)
                {
                    if (t == w || t.EW == w.EW || t.Slanted || w.Slanted) continue;
                    for (int end = 0; end < 2; end++)
                    {
                        var p = end == 0 ? w.A : w.A + w.D * w.L;
                        float ut = Vector2.Dot(p - t.A, t.D);
                        float off = Mathf.Abs(Vector2.Dot(p - t.A, new Vector2(-t.D.y, t.D.x)));
                        if (ut < -0.1f || ut > t.L + 0.1f || off > 0.1f) continue;
                        if (end == 0) { w.OpenA = true; w.RoadA = Mathf.Max(w.RoadA, t.Rh); w.SideA = Mathf.Max(w.SideA, t.Front); }
                        else { w.OpenB = true; w.RoadB = Mathf.Max(w.RoadB, t.Rh); w.SideB = Mathf.Max(w.SideB, t.Front); }
                    }
                }
                foreach (var e in _l.Edges)
                {
                    if (e.Street != w.S.Id || e.Kind != "exit" || e.At == null || e.At.Length < 2) continue;
                    var at = new Vector2(e.At[0], e.At[1]);
                    if (!w.OpenA && (at - w.A).magnitude < 1f) { w.ExitA = true; w.RoadA = _l.Overrun; }
                    if (!w.OpenB && (at - (w.A + w.D * w.L)).magnitude < 1f) { w.ExitB = true; w.RoadB = _l.Overrun; }
                }
            }
            foreach (var w in _ways)
            {
                if (DataStreets) continue;                  // the ground and the kerbs come from the lots file
                var n = w.Normals[0];
                AddZone(Span(w.P(-w.RoadA, n, w.Rh), w.P(w.L + w.RoadB, n, -w.Rh)), Road);
                if (w.Walk)
                {
                    AddZone(Span(w.P(-(w.ExitA ? 0 : w.RoadA), n, w.Rh + 0.2f), w.P(w.L + (w.ExitB ? 0 : w.RoadB), n, -w.Rh - 0.2f)), Curb);
                    AddZone(w.Corridor, Sidewalk);
                }
                AddBlock(w.Corridor, BCorridor);
                if (w.ExitA || w.ExitB) AddBlock(Span(w.P(-w.RoadA, n, w.Rh + 1f), w.P(w.L + w.RoadB, n, -w.Rh - 1f)), BCorridor);
            }
            // Where each street is crossed, so nothing is parked or planted in a junction.
            foreach (var w in _ways)
            {
                foreach (var t in _ways)
                {
                    if (t == w || t.EW == w.EW || t.Slanted || w.Slanted) continue;
                    var c = t.Corridor;
                    float lat = w.EW ? w.A.y : w.A.x;
                    if (lat < (w.EW ? c.yMin : c.xMin) - w.Rh || lat > (w.EW ? c.yMax : c.xMax) + w.Rh) continue;
                    float u0 = w.U(w.EW ? c.xMin : c.yMin), u1 = w.U(w.EW ? c.xMax : c.yMax);
                    if (u0 > u1) { float s = u0; u0 = u1; u1 = s; }
                    if (u1 < -0.01f || u0 > w.L + 0.01f) continue;
                    w.Cross.Add(new Crossing { U0 = u0, U1 = u1, Other = t });
                }
            }
        }

        // ---- Ground ----

        static bool WalkableClass(int c) { return c >= Grass && c <= Road; }

        void Ground(Transform ground, Transform lots)
        {
            var bounds = Rect.MinMaxRect(_l.BoundsX[0], _l.BoundsZ[0], _l.BoundsX[1], _l.BoundsZ[1]);
            var xs = new List<float> { bounds.xMin, bounds.xMax };
            var zs = new List<float> { bounds.yMin, bounds.yMax };
            foreach (var z in _zones) { xs.Add(z.R.xMin); xs.Add(z.R.xMax); zs.Add(z.R.yMin); zs.Add(z.R.yMax); }
            xs = Unique(xs); zs = Unique(zs);
            int nx = xs.Count - 1, nz = zs.Count - 1;
            var cls = new int[nz, nx];
            for (int j = 0; j < nz; j++)
            {
                float cz = (zs[j] + zs[j + 1]) * 0.5f;
                var row = new List<Zone>();
                foreach (var z in _zones) if (cz > z.R.yMin && cz < z.R.yMax) row.Add(z);
                for (int i = 0; i < nx; i++)
                {
                    float cx = (xs[i] + xs[i + 1]) * 0.5f;
                    int best = !DataStreets && bounds.Contains(new Vector2(cx, cz)) ? Lot : -1;   // the lots file lays the land
                    foreach (var z in row) if (cx > z.R.xMin && cx < z.R.xMax && z.Cls > best) best = z.Cls;
                    cls[j, i] = best;
                }
            }
            var walk = new MeshBuilder { Ground = true };
            var rest = new MeshBuilder { Ground = true };
            var done = new bool[nz, nx];
            for (int j = 0; j < nz; j++)
            {
                for (int i = 0; i < nx; i++)
                {
                    if (done[j, i]) continue;
                    int c = cls[j, i];
                    int i1 = i;
                    while (i1 + 1 < nx && !done[j, i1 + 1] && cls[j, i1 + 1] == c) i1++;
                    int j1 = j;
                    while (j1 + 1 < nz)
                    {
                        bool same = true;
                        for (int k = i; k <= i1 && same; k++) same = !done[j1 + 1, k] && cls[j1 + 1, k] == c;
                        if (!same) break;
                        j1++;
                    }
                    for (int jj = j; jj <= j1; jj++) for (int k = i; k <= i1; k++) done[jj, k] = true;
                    if (c < 0 || c == Hole) continue;
                    string mat; float top;
                    switch (c)
                    {
                        case Road: mat = "asphalt"; top = 0; break;
                        case Curb: mat = "curb"; top = _curb; break;
                        case Sidewalk: case Path: mat = "concrete"; top = _curb; break;
                        case Yard: mat = "asphalt_patch"; top = _curb; break;
                        case GravelWalk: mat = "gravel"; top = _curb; break;
                        case Grass: mat = "ground"; top = _curb; break;
                        case Water: mat = "water"; top = -1.0f; break;
                        case Blacktop: mat = "blacktop_worn"; top = _curb - 0.03f; break;
                        case Gravel: mat = "gravel"; top = 0.05f; break;
                        default: mat = "ground"; top = _curb - 0.03f; break;
                    }
                    (WalkableClass(c) ? walk : rest).Box(mat, new Vector3(xs[i], -1.6f, zs[j]), new Vector3(xs[i1 + 1], top, zs[j1 + 1]));
                }
            }
            walk.ToObject("Street", ground, _pal, true);
            rest.ToObject("LotGround", lots, _pal, true);
        }

        static List<float> Unique(List<float> values)
        {
            values.Sort();
            var result = new List<float>();
            foreach (float v in values) if (result.Count == 0 || v - result[result.Count - 1] > 0.005f) result.Add(v);
            return result;
        }

        void Flat(Vector2 a, Vector2 b, string mat = "road_line", float y = 0.012f)
        {
            float x0 = Mathf.Min(a.x, b.x), x1 = Mathf.Max(a.x, b.x), z0 = Mathf.Min(a.y, b.y), z1 = Mathf.Max(a.y, b.y);
            Chunk(_paintChunks, new Vector3(x0, 0, z0)).Quad(mat, new Vector3(x0, y, z0), new Vector3(x0, y, z1), new Vector3(x1, y, z1), new Vector3(x1, y, z0));
        }

        /// <summary>Lines, repairs, manholes, drains and fallen leaves along one street.</summary>
        void Paint(Way w)
        {
            var n = w.Normals[0];
            var rng = new System.Random(_l.Seed * 7 + 3 + _ways.IndexOf(w) * 101);
            if (w.S.RoadWidth >= 6f)
            {
                for (float u = -(w.ExitA ? w.RoadA : 0); u < w.L + (w.ExitB ? w.RoadB : 0); u += 9f)
                    if (!w.InCross(u + 1.5f, 2.5f)) Flat(w.P(u, n, -0.06f), w.P(u + 3f, n, 0.06f));
                foreach (var c in w.Cross)
                {
                    bool main = w.S.Id.StartsWith("mill") || c.Other.S.Id.StartsWith("mill");
                    if (!main || c.Other.Sw < 2f) continue;
                    foreach (float u0 in new[] { c.U0 + 0.3f, c.U1 - c.Other.Sw + 0.3f })
                    {
                        if (u0 < 0.5f || u0 + c.Other.Sw > w.L - 0.5f) continue;
                        for (float v = -w.Rh + 0.35f; v + 0.45f < w.Rh; v += 0.9f) Flat(w.P(u0, n, v), w.P(u0 + c.Other.Sw - 0.6f, n, v + 0.45f));
                    }
                }
            }
            for (float u = 6f; u < w.L - 8f; u += 11f + (float)rng.NextDouble() * 16f)
            {
                float len = 1.5f + (float)rng.NextDouble() * 4f, d = 0.8f + (float)rng.NextDouble() * 1.8f;
                float v = ((float)rng.NextDouble() - 0.5f) * (w.Rh * 2f - d - 0.6f);
                Flat(w.P(u, n, v - d * 0.5f), w.P(u + len, n, v + d * 0.5f), "asphalt_patch", 0.006f);
            }
            for (float u = 19f; u < w.L; u += 47f)
                Chunk(_paintChunks, w.P3(u, n, 0, 0)).Prism("manhole", w.P3(u, n, (rng.Next(2) == 0 ? -1 : 1) * 1.6f, 0.002f), 0.34f, 0.004f, 16);   // iron grey, round, flush (evaluation Q: a black octagon)
            if (!w.Walk) return;
            for (float u = 12f; u < w.L; u += 38f)
                foreach (float s in new[] { 1f, -1f })
                    if (!w.InCross(u, 0.5f)) Flat(w.P(u, n, s * (w.Rh - 0.42f) - 0.2f), w.P(u + 0.7f, n, s * (w.Rh - 0.42f) + 0.2f), "metal_dark", 0.008f);

            // Leaves gather in the gutters and along the foot of the buildings.
            int leaves = Mathf.RoundToInt(w.L * 2.2f);
            for (int i = 0; i < leaves; i++)
            {
                float u = (float)rng.NextDouble() * w.L;
                float side = rng.Next(2) == 0 ? -1f : 1f;
                double where = rng.NextDouble();
                float y, v;
                if (where < 0.45) { v = side * (w.Rh - 0.05f - Mathf.Pow((float)rng.NextDouble(), 2f) * 0.9f); y = 0.014f; }
                else if (where < 0.85) { v = side * (w.Front - 0.05f - Mathf.Pow((float)rng.NextDouble(), 2f) * 1.0f); y = _curb + 0.006f; }
                else { v = side * (w.Rh + 0.25f + (float)rng.NextDouble() * (w.Sw - 0.3f)); y = _curb + 0.006f; }
                float size = 0.05f + (float)rng.NextDouble() * 0.06f, a = (float)rng.NextDouble() * Mathf.PI;
                if (w.InCross(u, 0f) && y > 0.1f) continue;
                var e = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * size;
                var f = new Vector3(-e.z, 0, e.x) * 0.7f;
                var c = w.P3(u, n, v, y);
                Chunk(_paintChunks, c).QuadFacing(rng.Next(3) == 0 ? "leaf_dark" : "leaf", c - e - f, c - e + f, c + e + f, c + e - f, Vector3.up);
            }
        }

        // ---- Named places ----

        void Place(PlaceSpec p)
        {
            Way w; Vector2 n; float u;
            if (!PlanFrame(p, out w, out n, out u))
            {
                w = WayOf(p.Street);
                if (w == null) { Debug.LogWarning("Town: place '" + p.Id + "' names an unknown street '" + p.Street + "'."); return; }
                n = Normal(p.Side);
                u = w.U(p.At);
            }
            float height = p.BuiltHeight;
            var rot = Face(n);
            // Door offsets are east or north positive in the file. Turn them into the building's own left and right.
            var right = rot * Vector3.right;
            float flip = (w.EW ? right.x : right.z) >= 0 ? 1f : -1f;
            float axis = w.EW ? w.D.x : w.D.y;          // +1 when u grows east or north
            float doorLocal = Mathf.Clamp(p.DoorOffset, -p.Frontage * 0.5f + 1.2f, p.Frontage * 0.5f - 1.2f) * flip;
            bool partRoom = p.Enterable && p.RoomWidth > 0 && p.RoomWidth < p.Frontage - 2f;

            var plan = new BuildingPlan
            {
                Id = p.Id, Width = p.Frontage, Depth = p.Depth, Height = height, Style = p.Style ?? "shop",
                Enterable = p.Enterable, Interior = p.Interior ?? "empty", Awning = p.Awning, Curb = _curb, Vacant = p.Vacant,
                Wall = !string.IsNullOrEmpty(p.Wall) ? p.Wall : PickWall(p.Style == "house"),
                SignMat = SignMats[Mathf.Abs(StableHash(p.Id)) % SignMats.Length], Sign = p.Sign, Feature = p.Feature,
            };
            plan.Doors.Add(doorLocal);
            plan.DoorAnchors.Add(p.Id + "_door");
            foreach (var d in p.Doors)
            {
                plan.Doors.Add(d.Offset * flip);
                plan.DoorAnchors.Add(d.Anchor);
            }
            foreach (var a in p.ExtraAnchors) plan.ExtraAnchors.Add(a);
            AddBlock(Span(w.P(u - p.Frontage * 0.5f, n, w.Front), w.P(u + p.Frontage * 0.5f, n, w.Front + p.Depth)), BBuilding);

            if (partRoom)
            {
                // Only a small room behind the door can be entered. The rest of the footprint is a solid shell.
                float rw = p.RoomWidth, rd = Mathf.Min(p.RoomDepth > 0 ? p.RoomDepth : 7f, p.Depth - 1f), rh = 3.8f, hw = p.Frontage * 0.5f;
                float rc = Mathf.Clamp(doorLocal, -hw + rw * 0.5f, hw - rw * 0.5f);
                var shell = new MeshBuilder();
                string wall = plan.Wall;
                if (BuildingBuilder.PlainWorks)
                {
                    shell.Box(wall, new Vector3(-hw, -_curb - 8f, -p.Depth), new Vector3(rc - rw * 0.5f, height, 0));
                    shell.Box(wall, new Vector3(rc + rw * 0.5f, -_curb - 8f, -p.Depth), new Vector3(hw, height, 0));
                    shell.Box(wall, new Vector3(rc - rw * 0.5f, -_curb - 8f, -p.Depth), new Vector3(rc + rw * 0.5f, height, -rd));
                    shell.Box(wall, new Vector3(rc - rw * 0.5f, rh, -rd), new Vector3(rc + rw * 0.5f, height, 0));
                    shell.Box("metal_dark", new Vector3(-hw - 0.05f, height, -p.Depth - 0.05f), new Vector3(hw + 0.05f, height + 0.12f, 0.05f));
                    for (float x = -hw + 5f; x + 3.6f < hw; x += 9f)
                    {
                        if (x < rc + rw * 0.5f + 0.5f && x + 3.6f > rc - rw * 0.5f - 0.5f) continue;
                        shell.Box("metal_dark", new Vector3(x, 0, 0), new Vector3(x + 3.6f, 3.6f, 0.06f));
                    }
                }
                else
                {
                    // The works round the room, as any other works is built (WorksBuilder), less the room's notch.
                    var shellPlan = new BuildingPlan { Id = p.Id, Width = p.Frontage, Depth = p.Depth, Height = height, Wall = wall, Curb = _curb, Style = "warehouse", Sign = p.Sign, Vacant = p.Vacant };
                    BuildingBuilder.WorksShell(shell, shellPlan, rc - rw * 0.5f, rc + rw * 0.5f, rd, rh);
                }
                var pos = w.P3(u, n, w.Front, _curb);
                pos.y += TownTerrain.Height(pos + rot * new Vector3(doorLocal, 0, 0.5f));
                var shellGo = shell.ToObject("Place_" + p.Id + "_Shell", _facades, _pal, true);
                shellGo.transform.localPosition = pos;
                shellGo.transform.localRotation = rot;
                if (!string.IsNullOrEmpty(p.Sign))
                {
                    float sw = Mathf.Min(p.Frontage - 2f, p.Sign.Length * 0.6f + 2f);
                    Sign(shellGo.transform, new SignLabel { Text = p.Sign, Position = new Vector3(0, height - 1.6f, 0.02f), Height = 0.7f, MaxWidth = sw, Color = new Color(0.88f, 0.86f, 0.78f) });
                }
                plan.Width = rw; plan.Depth = rd; plan.Height = rh; plan.Style = "shop"; plan.Sign = null; plan.Feature = null; plan.Plain = true;
                plan.Doors[0] = doorLocal - rc;
                for (int k = plan.Doors.Count - 1; k >= 1; k--) { plan.Doors.RemoveAt(k); plan.DoorAnchors.RemoveAt(k); }
                u += rc * flip * axis;
            }

            if (p.BackDoor != null && p.BackDoor.At != null && p.BackDoor.At.Length >= 2 && !partRoom && plan.Style != "warehouse")
            {
                // The plan puts the back door at a point on the back wall: where that is along the building's own x.
                var origin = w.P3(u, n, w.Front, _curb);
                var local = Quaternion.Inverse(rot) * new Vector3(p.BackDoor.At[0] - origin.x, 0, p.BackDoor.At[1] - origin.z);
                plan.HasBackDoor = true;
                plan.BackDoor = local.x;
                plan.BackDoorAnchor = string.IsNullOrEmpty(p.BackDoor.Id) ? p.Id + "_back_door" : p.BackDoor.Id;
                plan.BackDoorWho = string.IsNullOrEmpty(p.BackDoor.Who) ? "anyone" : p.BackDoor.Who;
                plan.BackDoorPropped = p.BackDoor.Propped;
                // How far down the yard is from the floor: the building is set at the height of the ground at its front door.
                var frontAt = origin + rot * new Vector3(plan.Doors[0], 0, 0.5f);
                var yardAt = origin + rot * new Vector3(local.x, 0, -plan.Depth - 1.8f);
                plan.BackDrop = TownTerrain.Height(frontAt) - TownTerrain.Height(yardAt) + 0.03f;
                if (Mathf.Abs(local.z + plan.Depth) > 1.5f)
                    Debug.LogWarning("Town: " + p.Id + "'s back door in the plan is " + Mathf.Abs(local.z + plan.Depth).ToString("0.0") + " m off its back wall.");
            }
            if (p.Enterable) AddZone(Span(w.P(u - plan.Width * 0.5f, n, w.Front), w.P(u + plan.Width * 0.5f, n, w.Front + plan.Depth)), Hole);
            Building(plan, w.P3(u, n, w.Front, _curb), rot, true);

            var door = _anchors.Find(p.Id + "_door");
            if (door != null && !string.IsNullOrEmpty(p.Anchor)) Anchor(p.Anchor, door.localPosition, door.localRotation, false, true);
            if (p.Feature == "bus") Prop("bus", w.P3(u + 9f * axis, n, w.Rh - 1.45f, 0), Yaw(n), null, true);
            string[] outside;
            if (_l.Fill.Clutter && w.Walk && Outside.TryGetValue(p.Id, out outside))
            {
                // Things that stand against the front wall, to one side of the door.
                float du0 = u + plan.Doors[0] * flip * axis, dir = plan.Doors[0] * flip * axis > 0 ? -1f : 1f, at = 1.9f;
                foreach (string kind in outside)
                {
                    Prop(kind, w.P3(du0 + dir * at, n, w.Front - 0.5f, _curb), Yaw(n), null, true);
                    at += kind == "ice_machine" || kind == "pallets" || kind == "crates" ? 1.9f : 1.15f;
                }
            }
            if (_l.Fill.Clutter && w.Walk)
            {
                float du = u + plan.Doors[0] * flip * axis;
                if (p.Enterable) CurbProp(w, "bin", du + 1.8f, n);
                if (p.Style == "civic") CurbProp(w, "mailbox", du - 2.6f, n);
            }
        }

        static readonly Dictionary<string, string[]> Outside = new Dictionary<string, string[]>
        {
            { "bodega", new[] { "ice_machine", "vending" } },
            { "dales_garage", new[] { "tyre_stack", "oil_drum", "tyre_stack", "gas_pump" } },
            { "diner", new[] { "newspaper_box" } },
            { "laundromat", new[] { "newspaper_box", "trash_bags" } },
            { "bar", new[] { "trash_bags" } },
            { "warehouse", new[] { "pallets", "crates", "oil_drum" } },
            { "bus_depot", new[] { "oil_drum", "tyre_stack" } },
            { "rialto", new[] { "trash_bags" } },
        };

        /// <summary>A steady 0 to 1 from a position, for choices that must not use up the town's dice.</summary>
        static float Hash01(float a, float b)
        {
            unchecked
            {
                int h = Mathf.RoundToInt(a * 12.9f) * 73856093 ^ Mathf.RoundToInt(b * 7.3f) * 19349663;
                h ^= h >> 13; h *= 1274126177; h ^= h >> 16;
                return (h & 0xffff) / 65535f;
            }
        }

        string PickWall(bool house)
        {
            var set = house ? TownPalette.SidingWalls : TownPalette.BrickWalls;
            return set[_rng.Next(set.Length)];
        }

        void Building(BuildingPlan plan, Vector3 pos, Quaternion rot, bool named)
        {
            var anchors = new List<LocalAnchor>();
            var signs = new List<SignLabel>();
            var props = new List<LocalProp>();
            string name = named ? "Place_" + plan.Id : "Lot";

            // Set down level on the slope, at the height of the ground outside its door.
            var ground = pos;
            var doorAt = pos + rot * new Vector3(plan.Doors.Count > 0 ? plan.Doors[0] : 0, 0, 0.5f);
            if (plan.Enterable && _measure)
            {
                Vector3 a = pos + rot * new Vector3(-plan.Width * 0.5f, 0, 0.3f), b = pos + rot * new Vector3(plan.Width * 0.5f, 0, -plan.Depth);
                TownTerrain.AddPad(Rect.MinMaxRect(Mathf.Min(a.x, b.x) - 0.5f, Mathf.Min(a.z, b.z) - 0.5f, Mathf.Max(a.x, b.x) + 0.5f, Mathf.Max(a.z, b.z) + 0.5f), TownTerrain.Base(doorAt.x, doorAt.z));
            }
            if (_measure) return;
            pos.y += TownTerrain.Height(doorAt);

            var prefab = named && _kit != null ? _kit.Piece("place:" + plan.Id) : null;
            if (prefab != null)
            {
                var made = Object.Instantiate(prefab, _hubs);
                made.name = name;
                made.transform.localPosition = pos;
                made.transform.localRotation = rot;
                foreach (var t in made.GetComponentsInChildren<Transform>())
                {
                    if (t.name == "anchor") Anchor(plan.Id, _root.InverseTransformPoint(t.position), Quaternion.Inverse(_root.rotation) * t.rotation, false, true);
                    else if (t.name.StartsWith("anchor_")) Anchor(plan.Id + "_" + t.name.Substring(7), _root.InverseTransformPoint(t.position), Quaternion.Inverse(_root.rotation) * t.rotation, false, true);
                }
                return;
            }

            GameObject go;
            var backDoors = new List<LocalDoor>();
            if (plan.Enterable)
            {
                RoomFootprint(pos, rot, plan.Width, plan.Depth);
                var mb = new MeshBuilder();
                var doors = new List<LocalDoor>();
                BuildingBuilder.Build(mb, plan, _rng, anchors, signs, props, doors);
                go = mb.ToObject(name, _hubs, _pal, true);
                foreach (var d in doors)
                {
                    TownDoor.Make(go.transform, d, _pal, _kit, d.Entrance || d.Back ? plan.Id : null);
                    if (d.Back) backDoors.Add(d);
                }
                // A solid cap over the room, so the roof never bakes as a walkable island.
                float groundH = plan.Height / (1.13f + (Mathf.Max(1, Mathf.RoundToInt(plan.Height / 3.1f)) - 1)) * 1.13f;
                var cap = new GameObject(name + "_Cap");
                cap.transform.SetParent(_blockers, false);
                cap.transform.localPosition = pos;
                cap.transform.localRotation = rot;
                var box = cap.AddComponent<BoxCollider>();
                float top = plan.Height + 1.5f;
                float capBase = Mathf.Max(groundH, plan.RoomTop);     // a home's upper floors are inside it
                box.center = new Vector3(0, (capBase + top) * 0.5f, -plan.Depth * 0.5f);
                box.size = new Vector3(plan.Width + 0.8f, top - capBase, plan.Depth + 0.8f);
            }
            else
            {
                // Facades share a mesh per patch of town. Each keeps its own collider, which also carries its sign.
                var mb = Chunk(_facadeChunks, pos);
                mb.Matrix = Matrix4x4.TRS(pos, rot, Vector3.one);
                BuildingBuilder.Build(mb, plan, _rng, anchors, signs, props);
                mb.Matrix = Matrix4x4.identity;
                go = new GameObject(name);
                go.transform.SetParent(_facades, false);
                var box = go.AddComponent<BoxCollider>();
                box.center = new Vector3(0, plan.Height * 0.5f, -plan.Depth * 0.5f);
                box.size = new Vector3(plan.Width, plan.Height, plan.Depth);
            }
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            // A NavMeshLink takes its ends in the world when it is added, so the back doors' go in once the building stands.
            foreach (var d in backDoors) BackDoorWay(go.transform, plan, d);
            if (plan.Enterable)
                foreach (var st in BuildingBuilder.LastStairs)
                {
                    // Up each flight of stairs in a home (HomeInteriors.Stair).
                    var up = go.AddComponent<NavMeshLink>();
                    up.startPoint = st[0];
                    up.endPoint = st[1];
                    up.width = 0.6f;
                    up.bidirectional = true;
                }
            var inside = plan.Enterable ? BuildingBuilder.LastInterior : null;
            if (inside != null) Interior(go.transform, inside);
            if (named && !plan.Enterable && plan.Feature == "steeple" && plan.Style == "civic") ChurchDress(go.transform, plan);
            else if (plan.Style != "house") RearDress(plan, pos, rot);
            if (plan.Interior == "garage" && plan.Style != "house" && plan.Style != "warehouse") GarageDress(go.transform, plan);
            if (plan.Style == "warehouse") WorksFront(plan, pos, rot, named ? plan.Id + " " + plan.Sign : _works);
            if (plan.Enterable)
            {
                // A link through each door, from the sidewalk to the floor inside. A 1.4 m door less the agent's 0.5 m
                // either side leaves a 0.4 m way through, and in a building turned off the grid (Dale's garage, 4.6
                // degrees) the navmesh's voxels can lose it. Finer voxels kept it, but made a navmesh so dense that
                // the path search ran out before the far end of town.
                foreach (float d in plan.Doors)
                {
                    var link = go.AddComponent<NavMeshLink>();
                    link.startPoint = new Vector3(d, 0, 1.0f);
                    link.endPoint = new Vector3(d, 0, -1.6f);
                    link.width = 0.6f;
                    link.bidirectional = true;
                }
            }
            foreach (var s in signs) Sign(go.transform, s);
            // Anchors and props find the ground themselves. Indoors that is the levelled pad, which is the floor.
            foreach (var a in anchors) Anchor(a.Name, ground + rot * a.Position, rot * Quaternion.Euler(0, a.Yaw, 0));
            _indoorProps = true;
            foreach (var f in props)
            {
                var made = Prop(f.Kind, ground + rot * f.Position, rot.eulerAngles.y + f.Yaw, null, true);
                if (f.Home && made != null) HomeFurniture(made);
            }
            _indoorProps = false;
        }

        /// <summary>
        /// The way through a back door for the NavMesh. A link from the yard to the floor inside, as the front doors have.
        /// A back door only staff or residents use also marks its doorway with a NavMesh area of its own (TownDoor.KeyAreas),
        /// so that only locals with keys to the place plan routes through it: nobody cuts through the Lamplight's kitchen
        /// on the way to the alley. The player is kept out by the door's lock (GameRoot.UpdateDoors).
        /// </summary>
        static void BackDoorWay(Transform building, BuildingPlan plan, LocalDoor d)
        {
            int area = 0;                                          // Walkable
            if (d.Who == "staff" || d.Who == "residents")
            {
                if (!TownDoor.KeyAreas.TryGetValue(plan.Id, out area))
                {
                    area = 3 + TownDoor.KeyAreas.Count;            // 0 to 2 are Unity's own: Walkable, Not Walkable, Jump
                    if (area > 31) { Debug.LogWarning("Town: no NavMesh area left for " + plan.Id + "'s back door; anyone may use it."); area = 0; }
                    else { TownDoor.KeyAreas[plan.Id] = area; TownDoor.KeyAreasVersion++; }
                }
            }
            var turn = Quaternion.Euler(0, d.Yaw, 0);            // +z out of the room
            if (area != 0)
            {
                var mark = new GameObject("BackDoorArea_" + plan.Id);
                mark.transform.SetParent(building, false);
                mark.transform.localPosition = d.Centre;
                mark.transform.localRotation = turn;
                var vol = mark.AddComponent<NavMeshModifierVolume>();
                vol.center = new Vector3(0, 1.2f, 0);
                vol.size = new Vector3(d.Width + 0.8f, 3.0f, 1.7f);
                vol.area = area;
            }
            var link = building.gameObject.AddComponent<NavMeshLink>();
            link.startPoint = d.Centre + turn * new Vector3(0, -d.ReachDown, d.Reach > 0f ? d.Reach : 1.2f);     // out in the yard, past the step
            link.endPoint = d.Centre + turn * new Vector3(0, 0, -1.4f);
            link.width = 0.6f;
            link.bidirectional = true;
            link.area = area;
        }

        /// <summary>The room's box and light fittings, for the game's interior lighting to light.</summary>
        static void Interior(Transform building, BuildingBuilder.InteriorPlan plan)
        {
            var go = new GameObject("Interior_" + plan.Id);
            go.transform.SetParent(building, false);
            var room = go.AddComponent<InteriorRoom>();
            room.Id = plan.Id;
            room.Mood = plan.Mood;
            room.Min = plan.Min;
            room.Max = plan.Max;
            room.Fixtures = new List<LocalLight>(plan.Fixtures);
        }

        void Sign(Transform parent, SignLabel label)
        {
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) return;
            Material mat;
            if (!_signMats.TryGetValue(label.Color, out mat))
            {
                if (_kit != null && _kit.SignTextMaterial != null) mat = new Material(_kit.SignTextMaterial);
                else
                {
                    var shader = Shader.Find("Town/SignText");
                    mat = shader != null ? new Material(shader) : new Material(_font.material);
                }
                mat.hideFlags = HideFlags.DontSave;
                mat.mainTexture = _font.material.mainTexture;
                mat.color = label.Color;
                _signMats[label.Color] = mat;
            }
            var go = new GameObject("Sign");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = label.Position;
            go.transform.localRotation = Quaternion.Euler(0, 180f + label.Yaw, 0);
            var text = go.AddComponent<TextMesh>();
            text.font = _font;
            text.fontSize = 64;
            text.fontStyle = FontStyle.Bold;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.text = label.Text;
            float size = label.Height / 6.4f * 1.25f;
            float estimate = label.Text.Length * label.Height * 0.72f;
            if (estimate > label.MaxWidth) size *= label.MaxWidth / estimate;
            text.characterSize = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // ---- Sidewalk places ----

        void Spot(PlaceSpec p)
        {
            Way w; Vector2 n; float u;
            if (!PlanFrame(p, out w, out n, out u))
            {
                w = WayOf(p.Street);
                if (w == null) { Debug.LogWarning("Town: spot '" + p.Id + "' names an unknown street '" + p.Street + "'."); return; }
                n = Normal(p.Side);
                u = w.U(p.At);
            }
            float y = w.Walk ? _curb : 0;
            var face = Face(n);
            var stand = w.Walk ? w.P3(u, n, w.Rh + w.Sw * 0.6f, y) : w.P3(u, n, w.Rh - 0.8f, 0);
            if (p.Prop == "bench" && w.Walk)
            {
                Prop("bench", w.P3(u, n, w.Front - 0.32f, y), Yaw(n), null, true);
                stand = w.P3(u, n, w.Front - 1.1f, y);
            }
            else if (p.Prop == "bus_shelter" && w.Walk)
            {
                // Set back a little from the kerb, open side and bench facing the road the bus comes along.
                float v = w.Rh + (w.Sw >= 3.4f ? 0.45f : 0.2f) + 0.85f;
                Prop("bus_shelter", w.P3(u, n, v, y), Yaw(n), null, true);
                // Whoever waits stands just beside it at the kerb, watching for the bus.
                stand = w.P3(u + 2.6f, n, w.Rh + 0.7f, y);
                _shelters.Add(new Shelter { W = w, N = n, U = u });
                foreach (float du in new[] { -1.5f, 0f, 1.5f }) _curbUsed.Add(w.P3(u + du, n, w.Rh + 0.5f, 0));
            }
            else if (p.Prop == "streetlight")
            {
                Prop("streetlight", w.P3(u, n, w.Rh + 0.7f, w.Walk ? _curb : _curb - 0.03f), Yaw(n), null, false);
            }
            else if (p.Prop == "crossing")
            {
                Prop("crossing_gate", w.P3(u + 11.5f, n, w.Rh + 0.6f, y), Yaw(n) + 90f, null, false);
                Prop("crossing_gate", w.P3(u - 11.5f, -n, w.Rh + 0.6f, y), Yaw(-n) + 90f, null, false);
            }
            else if (p.Prop == "footbridge") Footbridge(w, n, u);
            Anchor(p.Id, stand, face);
            if (!string.IsNullOrEmpty(p.Anchor)) Anchor(p.Anchor, stand, face);
        }

        // ---- Frontage: fences and seeded filler buildings ----

        void Frontage(Way w, Vector2 n)
        {
            float u = 0, runStart = 0;
            int mode = 0;                                   // 0 open, 1 fence, 2 unseen wall
            while (u < w.L - 0.01f)
            {
                float step = Mathf.Min(0.5f, w.L - u);
                int hit = Hits(Span(w.P(u, n, w.Front + 0.05f), w.P(u + step, n, w.Front + 1.0f)));
                int want;
                if ((hit & (BCorridor | BWalk | BBuilding | BLots)) != 0) want = 0;
                else if ((hit & BTracks) != 0) want = 2;
                else if (hit != 0 || !_l.Fill.Enabled || !w.Walk) want = 1;
                else
                {
                    float used = TryLot(w, n, u);
                    if (used > 0)
                    {
                        EndRun(w, n, mode, runStart, u);
                        mode = 0;
                        u += used;
                        continue;
                    }
                    want = 1;
                }
                if (want != mode)
                {
                    EndRun(w, n, mode, runStart, u);
                    mode = want;
                    runStart = u;
                }
                u += step;
            }
            EndRun(w, n, mode, runStart, w.L);
        }

        void EndRun(Way w, Vector2 n, int mode, float u0, float u1)
        {
            if (mode == 1) Fence(w, n, u0, u1);
            else if (mode == 2 && u1 - u0 > 0.05f)
            {
                var wall = new GameObject("TrackWall");
                wall.transform.SetParent(_blockers, false);
                var wallAt = w.P3((u0 + u1) * 0.5f, n, w.Front + 0.6f, 1.5f);
                wall.transform.localPosition = wallAt + Vector3.up * TownTerrain.Height(wallAt);
                wall.AddComponent<BoxCollider>().size = w.EW ? new Vector3(u1 - u0, 4f, 0.3f) : new Vector3(0.3f, 4f, u1 - u0);
            }
        }

        /// <summary>Closes a stretch of frontage so nobody wanders behind the buildings.</summary>
        void Fence(Way w, Vector2 n, float u0, float u1)
        {
            if (u1 - u0 < 0.05f) return;
            // Left open where a back door's way to the alley comes through (the plan's back_route).
            foreach (var seg in BackSegments())
            {
                var p = w.P(u0, n, w.Front + 0.6f);
                var q = w.P(u1, n, w.Front + 0.6f);
                float t, s;
                if (!Cross(p, q, seg[0], seg[1], out t, out s)) continue;
                float uc = Mathf.Lerp(u0, u1, t), gap = BackPathWidth * 0.5f + 0.6f;
                Fence(w, n, u0, uc - gap);
                Fence(w, n, uc + gap, u1);
                return;
            }
            var a = w.P(u0, n, w.Front + 0.56f);
            var b = w.P(u1, n, w.Front + 0.64f);
            _lots.Box("fence", new Vector3(a.x, _curb - 0.03f, a.y), new Vector3(b.x, _curb + 1.8f, b.y));
        }

        List<Vector2[]> _backSegs;
        bool _indoorProps;      // a building's own furniture and fittings are being placed: no back-route check

        /// <summary>The ways from the back doors to the alleys (the lots file's back_route), as straight pieces.</summary>
        List<Vector2[]> BackSegments()
        {
            if (_backSegs != null) return _backSegs;
            _backSegs = new List<Vector2[]>();
            if (_l.Lots == null) return _backSegs;
            foreach (var lot in _l.Lots.Lots)
            {
                var r = lot.BackRoute;
                if (r == null) continue;
                for (int i = 0; i + 1 < r.Count; i++)
                    if (r[i] != null && r[i + 1] != null && r[i].Length >= 2 && r[i + 1].Length >= 2)
                        _backSegs.Add(new[] { new Vector2(r[i][0], r[i][1]), new Vector2(r[i + 1][0], r[i + 1][1]) });
            }
            return _backSegs;
        }

        /// <summary>True when a point is within reach of a back door's way to the alley.</summary>
        bool OnBackRoute(Vector2 p, float reach)
        {
            foreach (var seg in BackSegments())
            {
                Vector2 d = seg[1] - seg[0];
                float t = d.sqrMagnitude < 1e-4f ? 0f : Mathf.Clamp01(Vector2.Dot(p - seg[0], d) / d.sqrMagnitude);
                if (Vector2.Distance(p, seg[0] + d * t) < reach) return true;
            }
            return false;
        }

        static bool Cross(Vector2 p, Vector2 q, Vector2 a, Vector2 b, out float t, out float s)
        {
            Vector2 r = q - p, e = b - a;
            float den = r.x * e.y - r.y * e.x;
            t = s = 0;
            if (Mathf.Abs(den) < 1e-5f) return false;
            Vector2 ap = a - p;
            t = (ap.x * e.y - ap.y * e.x) / den;
            s = (ap.x * r.y - ap.y * r.x) / den;
            return t >= 0f && t <= 1f && s >= -0.5f / Mathf.Max(0.5f, e.magnitude) && s <= 1f + 1f / Mathf.Max(0.5f, e.magnitude);
        }

        bool Free(Way w, Vector2 n, float u, float width, float depth)
        {
            return u + width <= w.L + 0.01f && Hits(Span(w.P(u + 0.02f, n, w.Front + 0.05f), w.P(u + width - 0.02f, n, w.Front + depth))) == 0;
        }

        DistrictSpec DistrictAt(Vector2 p)
        {
            foreach (var d in _l.Districts)
            {
                bool inside = false;
                var o = d.Outline;
                for (int i = 0, j = o.Count - 1; i < o.Count; j = i++)
                    if ((o[i][1] > p.y) != (o[j][1] > p.y) && p.x < (o[j][0] - o[i][0]) * (p.y - o[i][1]) / (o[j][1] - o[i][1]) + o[i][0]) inside = !inside;
                if (inside) return d;
            }
            return null;
        }

        /// <summary>Tries to put one filler lot at u. Returns the frontage it used, or 0 when nothing fits here.</summary>
        float TryLot(Way w, Vector2 n, float u)
        {
            var district = DistrictAt(w.P(u + 5f, n, w.Front + 5f));
            if (district == null || district.Filler.Count == 0) return 0;
            if (_rng.NextDouble() < 0.08)
            {
                float alley = 2.4f + Rnd() * 1.6f;
                if (!Free(w, n, u, alley, 1.2f)) return 0;
                Fence(w, n, u, u + alley);
                var mouth = w.P3(u + alley * 0.5f, n, w.Front - 0.45f, _curb);
                float roll2 = Hash01(mouth.x, mouth.z);
                if (roll2 < 0.45f) Prop("trash_bags", mouth, Hash01(mouth.z, mouth.x) * 360f, null, true);
                else if (roll2 < 0.7f && alley > 2.6f) Prop("dumpster", w.P3(u + alley * 0.5f, n, w.Front - 0.65f, _curb), Yaw(n), null, true);
                return alley;
            }
            float total = 0;
            foreach (var kv in district.Filler) total += kv.Value;
            float roll = Rnd() * total;
            string kind = null;
            foreach (var kv in district.Filler) { kind = kv.Key; roll -= kv.Value; if (roll <= 0) break; }

            if (kind == "vacant_lots")
            {
                float open = 9f + Rnd() * 6f;
                if (!Free(w, n, u, open, 6f)) return 0;
                Fence(w, n, u, u + open);
                Prop("tree", w.P3(u + open * 0.5f, n, w.Front + 3f + Rnd() * 2.5f, _curb - 0.03f), Rnd() * 360f, null, false);
                AddBlock(Span(w.P(u, n, w.Front), w.P(u + open, n, w.Front + 6f)), BBuilding);
                return open;
            }

            var plan = new BuildingPlan { Curb = _curb };
            float lot, min = 7f, yard = 0;
            switch (kind)
            {
                case "houses":
                    lot = 8f + Rnd() * 4f;
                    plan.Style = "house"; plan.Wall = PickWall(true);
                    plan.Depth = 9f + Rnd() * 3f; plan.Height = 5.4f + Rnd();
                    break;
                case "tenements":
                    lot = 12f + Rnd() * 6f; min = 10f;
                    plan.Style = "civic"; plan.Wall = TownPalette.BrickWalls[_rng.Next(4)];
                    plan.Depth = 11f + Rnd() * 2f; plan.Height = (_rng.NextDouble() < 0.7 ? 3 : 4) * 3.1f + 0.4f + Rnd() * 0.4f;
                    break;
                case "warehouses":
                    lot = 18f + Rnd() * 14f; min = 12f;
                    plan.Style = "warehouse"; plan.Wall = _rng.Next(3) == 0 ? "brick_brown" : (_rng.Next(2) == 0 ? "corrugated_grey" : "corrugated_rust");
                    plan.Depth = 14f + Rnd() * 8f; plan.Height = 6f + Rnd() * 3f;
                    if (_rng.NextDouble() < 0.3) { plan.Sign = _rng.Next(2) == 0 ? "FOR LEASE" : "NO TRESPASSING"; plan.SignMat = "sign_white"; }
                    break;
                default:
                    lot = 7f + Rnd() * 6f;
                    int storeys = _rng.NextDouble() < 0.18 ? 1 : (_rng.NextDouble() < 0.6 ? 2 : 3);
                    plan.Style = "shop"; plan.Wall = PickWall(false);
                    plan.Depth = 9f + Rnd() * 4f; plan.Height = storeys * 3.1f + 0.4f + Rnd() * 0.6f;
                    plan.Vacant = kind == "vacant_shops";
                    if (!plan.Vacant && _rng.NextDouble() < 0.35) plan.Awning = TownPalette.Awnings[_rng.Next(TownPalette.Awnings.Length)];
                    if (plan.Vacant) { if (_rng.NextDouble() < 0.6) { plan.Sign = _rng.Next(3) == 0 ? "CLOSED" : "FOR LEASE"; plan.SignMat = "sign_white"; } }
                    else if (_rng.NextDouble() < 0.7) { plan.Sign = FillerSigns[_rng.Next(FillerSigns.Length)]; plan.SignMat = SignMats[_rng.Next(SignMats.Length)]; plan.Vacant = plan.Sign == "FOR LEASE" || plan.Sign == "CLOSED"; }
                    break;
            }
            float door = Rnd() - 0.5f;
            foreach (float ws in new[] { 1f, 0.75f, 0.6f })
            {
                foreach (float ds in new[] { 1f, 0.7f })
                {
                    float lw = Mathf.Max(min, lot * ws), ld = Mathf.Max(6f, plan.Depth * ds);
                    if (!Free(w, n, u, lw, ld)) continue;
                    if (plan.Style == "house" && lw > 9f) yard = 1.1f;
                    plan.Width = lw - yard * 2f;
                    plan.Depth = ld;
                    plan.Doors.Add(door * plan.Width * (plan.Style == "house" ? 0.44f : 0.6f));
                    if (yard > 0) { Fence(w, n, u, u + yard); Fence(w, n, u + lw - yard, u + lw); }
                    var mid = w.P(u + lw * 0.5f, n, w.Front);
                    if (plan.Style != "house" && plan.Style != "warehouse" && lw >= 8f && Hash01(mid.x * 1.7f, mid.y * 2.3f) < 0.14f)
                    {
                        // The building that stood here came down. It still takes its turns at the dice, so the rest of the town stays put.
                        BuildingBuilder.Build(new MeshBuilder(), plan, _rng, new List<LocalAnchor>(), new List<SignLabel>(), new List<LocalProp>());
                        EmptyLot(w, n, u, lw, ld);
                    }
                    else Building(plan, w.P3(u + lw * 0.5f, n, w.Front, _curb), Face(n), false);
                    AddBlock(Span(w.P(u, n, w.Front), w.P(u + lw, n, w.Front + ld)), BBuilding);
                    return lw;
                }
            }
            return 0;
        }

        /// <summary>A gap in the row: rubble and weeds behind chain-link, the neighbours' bare side walls showing.</summary>
        void EmptyLot(Way w, Vector2 n, float u, float width, float depth)
        {
            float y = _curb - 0.03f, f = w.Front + 0.5f;
            Vector3 a = w.P3(u, n, f, y), b = w.P3(u + width, n, f, y), up = Vector3.up * 2.1f;
            _lots.Box("dirt", Vector3.Min(w.P3(u, n, f, y - 0.2f), w.P3(u + width, n, w.Front + depth, y - 0.2f)), Vector3.Max(w.P3(u, n, f, y + 0.02f), w.P3(u + width, n, w.Front + depth, y + 0.02f)));
            _lots.Panel("chainlink", a, b, b + up, a + up, width / 1.1f, 2.1f / 1.1f);
            _lots.Panel("chainlink", b, a, a + up, b + up, width / 1.1f, 2.1f / 1.1f);
            int posts = Mathf.Max(2, Mathf.RoundToInt(width / 2.6f) + 1);
            for (int i = 0; i < posts; i++)
            {
                var p = Vector3.Lerp(a, b, i / (float)(posts - 1));
                _lots.Box("steel", p + new Vector3(-0.03f, 0, -0.03f), p + new Vector3(0.03f, 2.15f, 0.03f));
            }
            _lots.Box("steel", Vector3.Min(a, b) + new Vector3(-0.02f, 2.08f, -0.02f), Vector3.Max(a, b) + new Vector3(0.02f, 2.12f, 0.02f));
            var mid = w.P(u + width * 0.5f, n, w.Front);
            string[] junk = { "trash_bags", "tyre_stack", "shrub", "pallets", "shrub", "oil_drum", "trash_bags", "crates" };
            for (int i = 0; i < 6; i++)
            {
                float fu = Hash01(mid.x + i * 3.3f, mid.y), fd = Hash01(mid.y + i * 5.1f, mid.x);
                Prop(junk[(i + Mathf.RoundToInt(fu * 97f)) % junk.Length], w.P3(u + 0.8f + fu * (width - 1.6f), n, w.Front + 1.4f + fd * (depth - 2.4f), y + 0.02f), fd * 360f, null, false);
            }
            if (width > 9f && Hash01(mid.y, mid.x) < 0.5f) Prop("car", w.P3(u + width * 0.5f, n, w.Front + depth * 0.55f, y + 0.02f), Hash01(mid.x, mid.x) * 360f, null, false);
            Prop("tree", w.P3(u + width * 0.8f, n, w.Front + depth - 1.2f, y), Hash01(mid.x, 5f) * 360f, null, false);
        }

        // ---- Street furniture ----

        void Furniture(Way w)
        {
            var f = _l.Fill;
            Vector2 nA = w.Normals[0], nB = w.Normals[1];
            float curbV = w.Rh + (w.Walk ? 0.5f : 0.9f), y = w.Walk ? _curb : _curb - 0.03f;

            if (f.Poles && w.S.RoadWidth >= 6f)
            {
                Vector3? last = null;
                var across = new Vector3(nB.x, 0, nB.y);
                for (float u = 12f; u < w.L; u += 34f)
                {
                    if (w.InCross(u, 1.5f)) continue;
                    var at = w.P3(u, nB, curbV, y);
                    Prop("pole", at, Yaw(nB), null, w.Walk);
                    _curbUsed.Add(at);
                    if (last.HasValue)
                    {
                        Wire(last.Value + Vector3.up * 8.05f - across, at + Vector3.up * 8.05f - across, 0.8f);
                        Wire(last.Value + Vector3.up * 8.05f + across, at + Vector3.up * 8.05f + across, 0.8f);
                        Wire(last.Value + Vector3.up * 7.0f, at + Vector3.up * 7.0f, 1.0f);
                    }
                    last = at;
                }
            }
            if (f.Streetlights && w.S.RoadWidth >= 6f)
            {
                for (float u = 27f; u < w.L; u += 44f)
                {
                    if (w.InCross(u, 1.5f)) continue;
                    var at = w.P3(u, nA, curbV, y);
                    Prop("streetlight", at, Yaw(nA), null, w.Walk);
                    _curbUsed.Add(at);
                }
            }

            // Parked cars. Kept out of junctions and away from bus stops.
            if (f.Cars > 0 && w.S.RoadWidth >= 6f && w.Walk)
            {
                float mean = 100f / f.Cars;
                foreach (var n in w.Normals)
                {
                    if (w.S.RoadWidth < 7f && n != nA) continue;
                    float u = Rnd() * mean;
                    while (u < w.L - 3f)
                    {
                        bool blocked = u < 3f || w.InCross(u, 6f);
                        foreach (var s in _shelters) if (s.W == w && s.N == n && Mathf.Abs(s.U - u) < 9f) blocked = true;
                        if (!blocked) Prop("car", w.P3(u, n, w.Rh - 1.02f, 0), Yaw(n) + (Rnd() - 0.5f) * 3f, null, true);
                        u += 6.2f + Rnd() * Mathf.Max(1f, mean * 2f - 12.4f);
                    }
                }
            }

            if (f.Clutter && w.Sw >= 2f)
            {
                for (float u = 9f; u < w.L; u += 27f)
                {
                    CurbProp(w, "sign_post", u, nA);
                    CurbProp(w, "sign_post", u + 13f, nB);
                }
                for (float u = 31f; u < w.L; u += 73f) CurbProp(w, "hydrant", u, ((int)(u / 73f) & 1) == 0 ? nA : nB);
                for (float u = 47f; u < w.L; u += 89f) CurbProp(w, "newspaper_box", u, ((int)(u / 89f) & 1) == 0 ? nB : nA);
                for (float u = 66f; u < w.L; u += 131f) CurbProp(w, "payphone", u, ((int)(u / 131f) & 1) == 0 ? nA : nB);
                for (float u = 21f; u < w.L; u += 57f) CurbProp(w, "bin", u, ((int)(u / 57f) & 1) == 0 ? nA : nB);
            }
        }

        void CurbProp(Way w, string kind, float u, Vector2 n)
        {
            if (u < 1f || u > w.L - 1f || w.InCross(u, 0.6f)) return;
            var at = w.P3(u, n, w.Rh + 0.5f, _curb);
            foreach (var used in _curbUsed)
                if (Mathf.Abs(used.x - at.x) < 1.3f && Mathf.Abs(used.z - at.z) < 1.3f) return;
            _curbUsed.Add(at);
            Prop(kind, at, Yaw(n), null, true);
        }

        /// <summary>
        /// A home's furniture still stops the player, but stays out of the NavMesh bake: a Garrow flats bedroom is three
        /// metres across, and with the agent's half metre kept clear of every bed and dresser nothing was left to walk
        /// on, so the boys' room, the living room and Deb's room had no NavMesh at all. A local steers round the
        /// furniture instead, by its NavMeshObstacle.
        /// </summary>
        static void HomeFurniture(GameObject made)
        {
            made.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            var col = made.GetComponentInChildren<Collider>();
            if (col == null) return;
            var obstacle = made.AddComponent<NavMeshObstacle>();
            obstacle.carving = false;
            var box = col as BoxCollider;
            if (box != null && box.transform == made.transform) { obstacle.center = box.center; obstacle.size = box.size; return; }
            var b = col.bounds;
            var local = made.transform.InverseTransformVector(b.size);
            obstacle.center = made.transform.InverseTransformPoint(b.center);
            obstacle.size = new Vector3(Mathf.Abs(local.x), Mathf.Abs(local.y), Mathf.Abs(local.z));
        }

        int _leftOffRoad;
        const bool _lotsOffRoad = true;
        public static int LastLeftOffRoad;

        readonly List<(GameObject model, Vector2 at)> _carsPlaced = new List<(GameObject, Vector2)>();

        bool NearSameCar(GameObject model, Vector3 pos, float reach)
        {
            var p = new Vector2(pos.x, pos.z);
            foreach (var c in _carsPlaced) if (c.model == model && (c.at - p).sqrMagnitude < reach * reach) return true;
            return false;
        }

        /// <summary>When set, Prop uses this model instead of picking one of its kind's (a pickup is the pickup car).</summary>
        GameObject _forcePrefab;

        /// <summary>A kit model by its own name (car_3 is the pickup), or null.</summary>
        GameObject KitPrefabNamed(string name)
        {
            if (_kit == null) return null;
            foreach (var p in _kit.Pieces) if (p.Prefab != null && p.Prefab.name == name) return p.Prefab;
            return null;
        }

        /// <summary>A prop that throws its own dice, not the town's, so adding it never reshuffles the rest of the town.</summary>
        GameObject OwnProp(string kind, Vector3 pos, float yaw, string color, bool collide, System.Random dice)
        {
            var keep = _rng;
            _rng = dice;
            try { return Prop(kind, pos, yaw, color, collide); }
            finally { _rng = keep; }
        }

        GameObject Prop(string kind, Vector3 pos, float yaw, string color, bool collide)
        {
            if (_measure) return null;
            // Nothing but a vehicle stands in a carriageway (it still takes its turn at the dice).
            if (kind != "car" && kind != "bus" && kind != "boxcar" && !OnWheels.Contains(kind) && !_indoorProps && OnRoad(new Vector2(pos.x, pos.z)))
            {
                PropBuilder.Build(new MeshBuilder(), kind, _rng, color);
                _leftOffRoad++;
                return null;
            }
            // Nothing solid stands on a back door's way to the alley: a parked car or a dumpster there is left out
            // (it still takes its turn at the dice, so the rest of the town stays put).
            if (collide && !_indoorProps && kind != "pole" && kind != "streetlight" && kind != "hydrant" && OnBackRoute(new Vector2(pos.x, pos.z), kind == "car" ? 3.2f : 2.0f))
            {
                PropBuilder.Build(new MeshBuilder(), kind, _rng, color);
                return null;
            }
            pos.y += TownTerrain.Height(pos);
            var rot = Quaternion.Euler(0, yaw, 0);
            // Things on wheels and things that sit flat lie on the slope. Everything else stands plumb.
            if (kind == "car" || kind == "dumpster" || kind == "bench" || kind == "picnic_table")
            {
                float gx = TownTerrain.Height(pos.x + 1f, pos.z) - TownTerrain.Height(pos.x - 1f, pos.z);
                float gz = TownTerrain.Height(pos.x, pos.z + 1f) - TownTerrain.Height(pos.x, pos.z - 1f);
                rot = Quaternion.FromToRotation(Vector3.up, new Vector3(-gx * 0.5f, 1f, -gz * 0.5f).normalized) * rot;
            }
            if (kind == "streetlight")
            {
                var marker = new GameObject("streetlight").transform;
                marker.SetParent(_lamps, false);
                marker.localPosition = pos;
                marker.localRotation = rot;
            }
            int pickAt = Mathf.RoundToInt(pos.x * 7.3f) * 31 + Mathf.RoundToInt(pos.z * 3.7f);
            var prefab = _forcePrefab != null ? _forcePrefab : _kit != null ? _kit.Piece(kind, pickAt) : null;
            if (_forcePrefab == null && prefab != null && kind == "car")
            {
                // No two of the same car within 60 m (evaluation Q: two identical green sedans in one frame): try the
                // other models in turn until one is not parked near.
                for (int tries = 1; tries < 7 && NearSameCar(prefab, pos, 60f); tries++) prefab = _kit.Piece(kind, pickAt + tries);
                _carsPlaced.Add((prefab, new Vector2(pos.x, pos.z)));
            }
            if (prefab != null)
            {
                // The hand-built piece still takes its turns at the dice, so swapping in a model never reshuffles the town.
                PropBuilder.Build(new MeshBuilder(), kind, _rng, color);
                var made = Object.Instantiate(prefab, _props);
                made.name = kind;
                made.transform.localPosition = pos;
                made.transform.localRotation = rot;
                if (!collide) foreach (var c in made.GetComponentsInChildren<Collider>()) c.enabled = false;
                return made;
            }
            var mb = Chunk(_propChunks, pos);
            mb.Matrix = Matrix4x4.TRS(pos, rot, Vector3.one);
            bool known = PropBuilder.Build(mb, kind, _rng, color);
            mb.Matrix = Matrix4x4.identity;
            if (!known) { Debug.LogWarning("Town: unknown prop kind '" + kind + "'."); return null; }
            if (!collide) return null;

            Bounds bounds;
            if (!_propBounds.TryGetValue(kind, out bounds))
            {
                var probe = new MeshBuilder();
                PropBuilder.Build(probe, kind, new System.Random(1), null);
                string[] unused;
                var mesh = probe.Build("probe", out unused);
                bounds = mesh.bounds;
                if (Application.isPlaying) Object.Destroy(mesh); else Object.DestroyImmediate(mesh);
                _propBounds[kind] = bounds;
            }
            var go = new GameObject(kind);
            go.transform.SetParent(_props, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            if (PropBuilder.IsThin(kind))
            {
                var capsule = go.AddComponent<CapsuleCollider>();
                capsule.radius = 0.17f;
                capsule.height = Mathf.Min(bounds.size.y, 4f);
                capsule.center = new Vector3(0, capsule.height * 0.5f, 0);
            }
            else
            {
                var box = go.AddComponent<BoxCollider>();
                box.center = bounds.center;
                box.size = bounds.size;
            }
            return go;
        }

        void Wire(Vector3 a, Vector3 b, float sag)
        {
            const int steps = 6;
            // Each end hangs from a pole that stands on the ground there.
            a.y += TownTerrain.Height(a); b.y += TownTerrain.Height(b);
            var prev = a;
            var mb = Chunk(_propChunks, a);
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                var p = Vector3.Lerp(a, b, t);
                p.y -= sag * 4f * t * (1f - t);
                mb.Beam("wire", prev, p, 0.035f);
                prev = p;
            }
        }

        // ---- Ends and anchors ----

        /// <summary>Closes any end of a street that does not meet another street.</summary>
        void Ends(Way w)
        {
            for (int end = 0; end < 2; end++)
            {
                if (end == 0 ? w.OpenA : w.OpenB) continue;
                bool exit = end == 0 ? w.ExitA : w.ExitB;
                float u = end == 0 ? -0.25f : w.L + 0.25f;
                var n = w.Normals[0];
                float half = w.Front + 1.5f;
                var wall = new GameObject("EndWall");
                wall.transform.SetParent(_blockers, false);
                var endAt = w.P3(u, n, 0, 2.5f);
                wall.transform.localPosition = endAt + Vector3.up * TownTerrain.Height(endAt);
                wall.transform.localRotation = Quaternion.LookRotation(V3(w.D, 0));
                wall.AddComponent<BoxCollider>().size = new Vector3(half * 2f, 6f, 0.5f);
                var facing = Quaternion.LookRotation(V3(end == 0 ? w.D : -w.D, 0));
                Anchor((exit ? "exit_" : "end_") + w.S.Id, w.P3(end == 0 ? 2f : w.L - 2f, n, 0, 0), facing);
                if (exit) continue;
                // A chained gate across the road.
                float gu = end == 0 ? -0.9f : w.L + 0.9f;
                OBox(_lots, "metal", w.A, w.D, n, gu - 0.04f, gu + 0.04f, -w.Front - 0.6f, w.Front + 0.6f, 0, 2.4f);
                for (float v = -w.Front; v <= w.Front + 0.01f; v += w.Front)
                {
                    var post = w.P3(gu, n, v, 0);
                    post.y += TownTerrain.Height(post);
                    Chunk(_propChunks, post).Prism("metal_dark", post, 0.09f, 2.7f, 6);
                }
            }
        }

        void DataAnchors()
        {
            foreach (var a in _l.Anchors)
            {
                if (string.IsNullOrEmpty(a.Id)) continue;
                Anchor(a.Id, new Vector3(a.X, a.Y >= 0 ? a.Y : _curb, a.Z), Quaternion.Euler(0, a.Facing, 0), true);
            }
        }

        void Anchor(string name, Vector3 localPos, Quaternion localRot, bool replace = false, bool lifted = false)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (!lifted) localPos.y += TownTerrain.Height(localPos);        // lifted: taken from something already on the ground
            var existing = _anchors.Find(name);
            if (existing != null)
            {
                if (!replace) return;
                existing.localPosition = localPos;
                existing.localRotation = localRot;
                return;
            }
            var go = new GameObject(name);
            go.transform.SetParent(_anchors, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
        }

        static int StableHash(string s)
        {
            unchecked
            {
                int h = 23;
                if (s != null) foreach (char c in s) h = h * 31 + c;
                return h;
            }
        }
    }
}
