using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Blocks the town plan has laid out lot by lot (TownLotsData). Inside them nothing is invented: every house,
    /// addition, garage, fence, wash line and tree is where the plan put it, and the alleys can be walked.
    /// </summary>
    public sealed partial class TownGenerator
    {
        /// <summary>Ground the lots file owns. Frontage along it is left open: the lots bring their own fronts and fences.</summary>
        const int BLots = 32;

        MeshBuilder _cover;

        static Vector2 LotV(float[] p) { return new Vector2(p[0], p[1]); }

        /// <summary>Dice of its own for each thing, from where it stands, so adding a lot never reshuffles another.</summary>
        static System.Random LotDice(float x, float z, int salt = 0)
        {
            unchecked { return new System.Random(Mathf.RoundToInt(x * 37.1f) * 73856093 ^ Mathf.RoundToInt(z * 53.7f) * 19349663 ^ (salt + 1) * 83492791); }
        }

        static float LotF(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

        /// <summary>Before anything is placed: claims the blocks, and lays the alleys as ground that can be walked.</summary>
        void LotsBegin()
        {
            var d = _l.Lots;
            if (d == null) return;
            LotPalette();
            foreach (var b in d.Blocks)
                if (b.Rect != null && b.Rect.Length >= 4) AddBlock(Rect.MinMaxRect(b.Rect[0], b.Rect[1], b.Rect[2], b.Rect[3]), BLots);
            foreach (var a in d.Alleys)
            {
                for (int i = 0; i + 1 < a.Points.Count; i++)
                {
                    var r = AlleyRect(LotV(a.Points[i]), LotV(a.Points[i + 1]), a.Width);
                    AddZone(r, a.Surface == "patched_asphalt" ? Yard : GravelWalk);
                    AddBlock(r, BWalk);
                }
            }
        }

        static Rect AlleyRect(Vector2 p, Vector2 q, float width)
        {
            float h = width * 0.5f;
            bool ew = Mathf.Abs(q.x - p.x) > Mathf.Abs(q.y - p.y);
            return ew ? Rect.MinMaxRect(Mathf.Min(p.x, q.x), p.y - h, Mathf.Max(p.x, q.x), p.y + h)
                      : Rect.MinMaxRect(p.x - h, Mathf.Min(p.y, q.y), p.x + h, Mathf.Max(p.y, q.y));
        }

        bool InCorridor(Vector2 at)
        {
            foreach (var w in _ways) if (w.Corridor.Contains(at)) return true;
            return false;
        }

        static bool _lotPalette;

        /// <summary>Ground and yard surfaces the street never needed.</summary>
        static void LotPalette()
        {
            if (_lotPalette) return;
            _lotPalette = true;
            TownPalette.Define("lawn", "grass", 4f, 0.41f, 0.41f, 0.31f);
            TownPalette.Define("rough_grass", "grass", 5f, 0.47f, 0.45f, 0.33f);
            TownPalette.Define("weeds", "grass", 3f, 0.38f, 0.38f, 0.30f);
            TownPalette.Define("cinder", "gravel", 1.2f, 0.33f, 0.32f, 0.31f);
            TownPalette.Define("asphalt_old", "asphalt", 4f, 0.40f, 0.40f, 0.40f);
            TownPalette.Define("worn", "dirt", 3f, 0.38f, 0.34f, 0.28f);
            TownPalette.Define("leaves", "dirt", 2f, 0.45f, 0.34f, 0.23f);
            TownPalette.Define("ruts", "gravel", 1.0f, 0.29f, 0.28f, 0.27f);
            TownPalette.Define("soil", "dirt", 3f, 0.30f, 0.26f, 0.22f);
            TownPalette.Define("hedge", "grass", 0.5f, 0.33f, 0.36f, 0.26f);
            TownPalette.Define("hedge_brown", "grass", 0.5f, 0.42f, 0.36f, 0.27f);
            TownPalette.Define("puddle", "water", 3f, 0.30f, 0.32f, 0.33f);
            TownPalette.Define("siding_yellow", "siding", 1.8f, 0.74f, 0.69f, 0.48f);
            TownPalette.Define("siding_tan", "siding", 1.8f, 0.64f, 0.57f, 0.46f);
            TownPalette.Define("siding_red", "siding", 1.8f, 0.56f, 0.38f, 0.34f);
            TownPalette.Define("rust", "metal", 2f, 0.45f, 0.30f, 0.22f);
            TownPalette.Define("steel_dull", "metal", 2f, 0.46f, 0.46f, 0.44f);
            TownPalette.Define("tarp_blue", "plain", 2f, 0.27f, 0.37f, 0.52f);
            TownPalette.Define("tarp_brown", "plain", 2f, 0.38f, 0.33f, 0.26f);
            TownPalette.Define("evergreen", "grass", 2f, 0.19f, 0.25f, 0.21f);
            TownPalette.Define("sumac_red", "plain", 2f, 0.27f, 0.13f, 0.12f);
            TownPalette.Define("plastic_red", "plain", 2f, 0.62f, 0.26f, 0.22f);
            TownPalette.Define("plastic_yellow", "plain", 2f, 0.72f, 0.64f, 0.30f);
            TownPalette.Define("plastic_white", "plain", 2f, 0.84f, 0.84f, 0.80f);
            TownPalette.Define("sheet_white", "plain", 2f, 0.86f, 0.86f, 0.84f);
            TownPalette.Define("sheet_blue", "plain", 2f, 0.52f, 0.60f, 0.70f);
            TownPalette.Define("sheet_pink", "plain", 2f, 0.74f, 0.58f, 0.58f);
            TownPalette.Define("straw", "grass", 2f, 0.62f, 0.56f, 0.38f);
        }

        /// <summary>After the streets are furnished: builds every lot, fence, alley and tree in the file.</summary>
        void LotsBuild(Transform lots)
        {
            var d = _l.Lots;
            if (d == null || _measure) return;
            _cover = new MeshBuilder { Ground = true };
            foreach (var a in d.Alleys) AlleyDress(a);
            foreach (var lot in d.Lots) LotBuild(lot);
            foreach (var f in d.Fences) { LotFences.Build(_lots, f, _curb - 0.03f); LeafDrift(f); }
            foreach (var t in d.Trees) LotTree(t);
            _cover.ToObject("LotCover", lots, _pal, false);
        }

        void LotCover(string mat, float[] t, int layer)
        {
            if (t == null) return;
            float y = _curb - 0.03f + 0.035f + 0.03f * layer;
            for (int i = 0; i + 5 < t.Length; i += 6)
                _cover.TriFacing(string.IsNullOrEmpty(mat) ? "ground" : mat, new Vector3(t[i], y, t[i + 1]), new Vector3(t[i + 2], y, t[i + 3]), new Vector3(t[i + 4], y, t[i + 5]), Vector3.up);
        }

        void LotQuad(string mat, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float y)
        {
            _cover.QuadFacing(mat, new Vector3(a.x, y, a.y), new Vector3(b.x, y, b.y), new Vector3(c.x, y, c.y), new Vector3(d.x, y, d.y), Vector3.up);
        }

        /// <summary>Smooth wander, -amp..amp, along a line: edges, strips and ruts never run true.</summary>
        static float Wob(float u, float seed, float amp, float per)
        {
            return (Mathf.PerlinNoise(u / per + seed * 7.31f, seed * 3.17f) - 0.5f) * 2.4f * amp;
        }

        /// <summary>A strip along a line with both edges wandering: lo and hi give the edge offsets at each step.</summary>
        void LotStrip(string mat, Vector2 p, Vector2 dir, Vector2 side, float u0, float u1, float step, System.Func<float, Vector2> edges, float y)
        {
            Vector2? lastLo = null, lastHi = null;
            for (float u = u0; ; u += step)
            {
                float uu = Mathf.Min(u, u1);
                var e = edges(uu);
                bool on = e.y - e.x > 0.04f;
                Vector2 lo = p + dir * uu + side * e.x, hi = p + dir * uu + side * e.y;
                if (on && lastLo.HasValue) LotQuad(mat, lastLo.Value, lo, hi, lastHi.Value, y);
                if (on) { lastLo = lo; lastHi = hi; } else { lastLo = null; lastHi = null; }
                if (uu >= u1) break;
            }
        }

        /// <summary>An irregular round patch: a puddle, a dug-up square gone soft at the edges, a bare spot.</summary>
        void LotBlob(string mat, Vector2 c, float rx, float rz, float turn, System.Random r, float y)
        {
            int n = 7;
            var ring = new Vector3[n];
            float cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, k = LotF(r, 0.7f, 1.15f);
                float lx = Mathf.Cos(a) * rx * k, lz = Mathf.Sin(a) * rz * k;
                ring[i] = new Vector3(c.x + lx * cs - lz * sn, y, c.y + lx * sn + lz * cs);
            }
            var mid = new Vector3(c.x, y, c.y);
            for (int i = 0; i < n; i++) _cover.TriFacing(mat, mid, ring[i], ring[(i + 1) % n], Vector3.up);
        }

        /// <summary>
        /// What makes an alley an alley: its own surface with edges the yards have eaten into, grass down the crown
        /// where no wheel runs, two worn tracks, patches and puddles, a pole line. Nothing on it runs true.
        /// </summary>
        void AlleyDress(AlleySpec a)
        {
            for (int i = 0; i + 1 < a.Points.Count; i++)
            {
                Vector2 p = LotV(a.Points[i]), q = LotV(a.Points[i + 1]);
                float len = (q - p).magnitude;
                if (len < 1f) continue;
                Vector2 dir = (q - p) / len, side = new Vector2(-dir.y, dir.x);
                float h = a.Width * 0.5f, y = _curb + 0.02f;
                float seed = (p.x * 0.013f + p.y * 0.007f + i) % 10f;
                var r = LotDice(p.x + q.x, p.y + q.y, 11);
                // Keep clear of the streets at each end: the sidewalk crosses the mouth.
                float u0 = 0, u1 = len;
                while (u0 < len && InCorridor(p + dir * u0)) u0 += 0.25f;
                while (u1 > u0 && InCorridor(p + dir * u1)) u1 -= 0.25f;
                if (u1 - u0 < 2f) continue;
                bool paved = a.Surface == "patched_asphalt";
                if (paved)
                {
                    // Gravel under everything, the old asphalt on top with its edges crumbled back, then the patches.
                    LotStrip("gravel", p, dir, side, u0, u1, 1.5f, u => new Vector2(-h - 0.25f + Wob(u, seed, 0.3f, 6f), h + 0.25f + Wob(u, seed + 1, 0.3f, 6f)), y);
                    LotStrip("asphalt_old", p, dir, side, u0, u1, 1.2f, u => new Vector2(-h + 0.35f + Mathf.Abs(Wob(u, seed + 2, 0.45f, 4f)), h - 0.35f - Mathf.Abs(Wob(u, seed + 3, 0.45f, 4f))), y + 0.006f);
                    int patches = Mathf.RoundToInt((u1 - u0) / 6f);
                    for (int k = 0; k < patches; k++)
                    {
                        float at = LotF(r, u0 + 1f, u1 - 1f), across = LotF(r, -h * 0.5f, h * 0.5f);
                        LotBlob(r.NextDouble() < 0.7 ? "asphalt_patch" : "gravel", p + dir * at + side * across, LotF(r, 0.5f, 1.6f), LotF(r, 0.35f, 0.9f), Mathf.Atan2(dir.y, dir.x) + LotF(r, -0.4f, 0.4f), r, y + 0.012f + k * 0.0004f);
                    }
                    // Weeds in the crack along each edge.
                    LotStrip("weeds", p, dir, side, u0, u1, 1.0f, u => new Vector2(-h - 0.3f, -h - 0.3f + Mathf.Max(0f, 0.2f + Wob(u, seed + 4, 0.45f, 2.5f))), y + 0.014f);
                    LotStrip("weeds", p, dir, side, u0, u1, 1.0f, u => new Vector2(h + 0.3f - Mathf.Max(0f, 0.2f + Wob(u, seed + 5, 0.45f, 2.5f)), h + 0.3f), y + 0.014f);
                }
                else
                {
                    string surface = a.Surface == "dirt" ? "dirt" : "cinder";
                    LotStrip(surface, p, dir, side, u0, u1, 1.5f, u => new Vector2(-h - 0.2f + Wob(u, seed, 0.3f, 5f), h + 0.2f + Wob(u, seed + 1, 0.3f, 5f)), y);
                    // Two tracks worn darker where the wheels run, coming and going.
                    float track = Mathf.Min(h * 0.5f, 0.8f);
                    LotStrip("ruts", p, dir, side, u0, u1, 1.0f, u => { float c = -track + Wob(u, seed + 6, 0.12f, 6f), w = Mathf.Max(0f, 0.09f + Wob(u, seed + 7, 0.09f, 3f)); return new Vector2(c - w, c + w); }, y + 0.008f);
                    LotStrip("ruts", p, dir, side, u0, u1, 1.0f, u => { float c = track + Wob(u, seed + 6, 0.12f, 6f), w = Mathf.Max(0f, 0.09f + Wob(u, seed + 8, 0.09f, 3f)); return new Vector2(c - w, c + w); }, y + 0.008f);
                    // Grass up the crown between them, thick in one stretch and gone in the next.
                    if (a.Width >= 2.6f)
                        LotStrip("weeds", p, dir, side, u0, u1, 0.8f, u => { float c = Wob(u, seed + 9, 0.12f, 7f), w = Mathf.Max(0f, 0.16f + Wob(u, seed + 10, 0.3f, 2.2f)); return new Vector2(c - w, c + w); }, y + 0.012f);
                    // The yards' grass coming over each edge.
                    LotStrip("weeds", p, dir, side, u0, u1, 0.9f, u => new Vector2(-h - 0.3f, -h - 0.3f + Mathf.Max(0f, 0.25f + Wob(u, seed + 11, 0.55f, 2.8f))), y + 0.012f);
                    LotStrip("weeds", p, dir, side, u0, u1, 0.9f, u => new Vector2(h + 0.3f - Mathf.Max(0f, 0.25f + Wob(u, seed + 12, 0.55f, 2.8f)), h + 0.3f), y + 0.012f);
                    // Standing water in the tracks.
                    int puddles = Mathf.RoundToInt((u1 - u0) / 14f);
                    for (int k = 0; k < puddles; k++)
                    {
                        float at = LotF(r, u0 + 1f, u1 - 1f);
                        LotBlob("puddle", p + dir * at + side * (r.NextDouble() < 0.5 ? -track : track), LotF(r, 0.5f, 1.3f), LotF(r, 0.22f, 0.4f), Mathf.Atan2(dir.y, dir.x), r, y + 0.016f);
                    }
                }
                // The pole line, on one edge, with the wires sagging between.
                if (len > 40f)
                {
                    float sgn = r.NextDouble() < 0.5 ? 1f : -1f;
                    Vector3? last = null;
                    for (float at = u0 + LotF(r, 6f, 12f); at < u1 - 4f; at += LotF(r, 30f, 38f))
                    {
                        var g = p + dir * at + side * sgn * (h - 0.35f);
                        var pos = new Vector3(g.x, _curb, g.y);
                        Prop("pole", pos, Mathf.Atan2(side.x, side.y) * Mathf.Rad2Deg + LotF(r, -6f, 6f), null, true);
                        if (last.HasValue)
                        {
                            var acr = new Vector3(dir.y, 0, -dir.x) * 0.55f;
                            Wire(last.Value + Vector3.up * 8.05f - acr, pos + Vector3.up * 8.05f - acr, 0.9f);
                            Wire(last.Value + Vector3.up * 8.05f + acr, pos + Vector3.up * 8.05f + acr, 0.9f);
                            Wire(last.Value + Vector3.up * 7.0f, pos + Vector3.up * 7.0f, 1.2f);
                        }
                        last = pos;
                    }
                }
            }
        }

        /// <summary>November: leaves banked against the foot of a fence, more on one side than the other, gone where someone raked.</summary>
        void LeafDrift(LotFenceSpec f)
        {
            if (f.A == null || f.B == null || f.Kind == "gate") return;
            Vector2 a = new Vector2(f.A[0], f.A[1]) + LotFences.Nudge(f.A[0], f.A[1], f.Height), b = new Vector2(f.B[0], f.B[1]) + LotFences.Nudge(f.B[0], f.B[1], f.Height);
            float len = (b - a).magnitude;
            if (len < 1f) return;
            Vector2 dir = (b - a) / len, side = new Vector2(-dir.y, dir.x);
            float seed = (a.x * 0.021f + a.y * 0.011f) % 10f;
            float raked = Mathf.Clamp01(f.Upkeep);
            float y = _curb - 0.03f + 0.035f + 0.03f * 5 + 0.004f;
            float more = f.Kind == "hedge" ? 0.25f : 0f;
            LotStrip("leaves", a, dir, side, 0f, len, 0.7f, u => new Vector2(0.03f, 0.03f + Mathf.Max(0f, 0.12f + more - raked * 0.25f + Wob(u, seed, 0.4f, 1.6f))), y);
            LotStrip("leaves", a, dir, side, 0f, len, 0.7f, u => new Vector2(-0.03f - Mathf.Max(0f, 0.05f + more - raked * 0.3f + Wob(u, seed + 3, 0.35f, 1.6f)), -0.03f), y);
        }

        void LotBuild(LotSpec lot)
        {
            foreach (var g in lot.Ground) LotCover(g.Mat, g.Tris, g.Layer);

            var bases = new List<Vector3>();
            var rots = new List<Quaternion>();
            foreach (var b in lot.Buildings)
            {
                string style = string.IsNullOrEmpty(b.Style) ? "house" : b.Style;
                var plan = new BuildingPlan
                {
                    Width = b.Width, Depth = b.Depth, Height = b.Height, Style = style, Curb = _curb, Vacant = b.Vacant,
                    Wall = !string.IsNullOrEmpty(b.Wall) ? b.Wall : PickWall(style == "house"),
                };
                if (!string.IsNullOrEmpty(b.Sign)) { plan.Sign = b.Sign; plan.SignMat = "sign_white"; }
                float reach = Mathf.Max(0f, b.Width * 0.5f - 1.2f);
                if (b.Doors != null) foreach (float door in b.Doors) plan.Doors.Add(Mathf.Clamp(door, -reach, reach));
                if (plan.Doors.Count == 0) plan.Doors.Add(0f);
                var pos = new Vector3(b.X, _curb, b.Z);
                var rot = Quaternion.Euler(0, b.Yaw, 0);
                Building(plan, pos, rot, false);
                pos.y += TownTerrain.Height(pos + rot * new Vector3(plan.Doors[0], 0, 0.5f));
                bases.Add(pos);
                rots.Add(rot);
            }

            foreach (var w in lot.Wings)
            {
                if (w.Of < 0 || w.Of >= bases.Count) continue;
                var b = lot.Buildings[w.Of];
                var mb = Chunk(_facadeChunks, bases[w.Of]);
                mb.Matrix = Matrix4x4.TRS(bases[w.Of], rots[w.Of], Vector3.one);
                bool solid = LotWings.Build(mb, b, w, LotDice(b.X + w.X0 * 3.1f, b.Z + w.Z0 * 1.7f, 7));
                mb.Matrix = Matrix4x4.identity;
                mb.Warp = null;
                if (!solid) continue;
                var go = new GameObject("Wing");
                go.transform.SetParent(_facades, false);
                go.transform.localPosition = bases[w.Of];
                go.transform.localRotation = rots[w.Of];
                var box = go.AddComponent<BoxCollider>();
                box.center = new Vector3((w.X0 + w.X1) * 0.5f, w.Height * 0.5f, (w.Z0 + w.Z1) * 0.5f);
                box.size = new Vector3(Mathf.Abs(w.X1 - w.X0), Mathf.Max(0.3f, w.Height), Mathf.Abs(w.Z1 - w.Z0));
            }

            foreach (var it in lot.Items) LotItem(lot, it);
        }

        /// <summary>Yard things the street already has a piece for.</summary>
        static readonly Dictionary<string, string> LotProps = new Dictionary<string, string>
        {
            { "parked_car", "car" }, { "pickup", "car" }, { "towed_car", "car" }, { "cruiser", "car" }, { "dumpster", "dumpster" }, { "bench", "bench" },
            { "garden_bench", "bench" }, { "picnic_table", "picnic_table" }, { "tyres", "tyre_stack" }, { "tyre_stack", "tyre_stack" }, { "oil_drums", "oil_drum" },
            { "crates", "crates" }, { "hydrant", "hydrant" }, { "mailbox", "mailbox" },
        };

        void LotItem(LotSpec lot, LotItemSpec it)
        {
            var pos = new Vector3(it.X, _curb - 0.03f, it.Z);
            string prop;
            if (LotProps.TryGetValue(it.Kind, out prop))
            {
                var r0 = LotDice(it.X, it.Z, 3);
                // The street's pieces are long in x; a yard thing's heading is that of its long side.
                float yaw = it.Yaw - 90f + (prop == "car" && r0.NextDouble() < 0.5 ? 180f : 0f);
                Prop(prop, pos, yaw, null, true);
                if (it.Kind == "tyres" || it.Kind == "oil_drums")
                    Prop(prop, pos + Quaternion.Euler(0, it.Yaw, 0) * new Vector3(0.75f, 0, 0.2f), yaw + 40f, null, false);
                return;
            }
            pos.y += TownTerrain.Height(pos);
            float skew = it.Kind == "garage" || it.Kind == "shed" || it.Kind == "carriage_house" ? (float)(LotDice(it.X, it.Z, 9).NextDouble() - 0.5) * 5f : 0f;   // nobody squared them to the lot
            var rot = Quaternion.Euler(0, it.Yaw + skew, 0);
            var mb = Chunk(_propChunks, pos);
            mb.Matrix = Matrix4x4.TRS(pos, rot, Vector3.one);
            Vector3 size;
            bool known = YardThings.Build(mb, it, lot, LotDice(it.X, it.Z, 5), out size);
            mb.Matrix = Matrix4x4.identity;
            mb.Warp = null;
            if (!known) { LotUnknown(it.Kind); return; }
            if (size.y < 0.5f) return;                       // low things are stepped over
            var go = new GameObject(it.Kind);
            go.transform.SetParent(_props, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            var box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0, size.y * 0.5f, 0);
            box.size = size;
        }

        readonly HashSet<string> _lotUnknown = new HashSet<string>();

        void LotUnknown(string kind)
        {
            if (_lotUnknown.Add(kind)) Debug.LogWarning("Town: no yard thing for '" + kind + "'. It is left out.");
        }

        void LotTree(LotTreeSpec t)
        {
            var pos = new Vector3(t.X, _curb - 0.03f, t.Z);
            pos.y += TownTerrain.Height(pos);
            var r = LotDice(t.X, t.Z, 9);
            var mb = Chunk(_propChunks, pos);
            mb.Matrix = Matrix4x4.TRS(pos, Quaternion.Euler(0, LotF(r, 0, 360f), 0), Vector3.one);
            float trunk = LotTrees.Build(mb, t.Kind, t.Size, r);
            mb.Matrix = Matrix4x4.identity;
            if (trunk < 0.1f) return;
            var go = new GameObject("tree");
            go.transform.SetParent(_props, false);
            go.transform.localPosition = pos;
            var capsule = go.AddComponent<CapsuleCollider>();
            capsule.radius = trunk * 0.5f + 0.05f;
            capsule.height = 3f;
            capsule.center = new Vector3(0, 1.5f, 0);
        }
    }
}
