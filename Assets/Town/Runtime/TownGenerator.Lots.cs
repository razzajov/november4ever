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

        static System.Random MixedDice(float x, float z, int salt)
        {
            unchecked
            {
                uint h = (uint)(Mathf.RoundToInt(x * 37.1f) * 73856093 ^ Mathf.RoundToInt(z * 53.7f) * 19349663 ^ (salt + 1) * 83492791);
                h ^= h >> 16; h *= 0x7feb352d; h ^= h >> 15; h *= 0x846ca68b; h ^= h >> 16;
                return new System.Random((int)(h & 0x7fffffff));
            }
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
                if (DataStreets) break;                      // the lots file lays the alleys' ground itself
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
            if (DataStreets) return OnStreet(at);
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
            TownPalette.Define("dead_grass", "grass", 4f, 0.53f, 0.47f, 0.33f);           // a lost lot's grass, unmown since, gone straw
            TownPalette.Define("dead_grass_pale", "grass", 4f, 0.58f, 0.53f, 0.40f);
            TownPalette.Define("dead_grass_thin", "grass", 4f, 0.49f, 0.47f, 0.40f);
            TownPalette.Define("silt_grass", "dirt", 3f, 0.50f, 0.47f, 0.39f);
            TownPalette.Define("burnt_grass", "dirt", 3f, 0.33f, 0.31f, 0.27f);
            TownPalette.Define("hay", "stubble", 4f, 0.62f, 0.55f, 0.38f);
            TownPalette.Define("block_grey", "block", 1.6f, 0.44f, 0.44f, 0.42f);
            TownPalette.Define("block_sooty", "block", 1.6f, 0.30f, 0.29f, 0.28f);
            TownPalette.Define("concrete_sooty", "slab", 2f, 0.33f, 0.32f, 0.31f);
            TownPalette.Define("char", "plain", 2f, 0.11f, 0.10f, 0.10f);
            TownPalette.Define("brick_soot", "plain", 2f, 0.16f, 0.14f, 0.13f);
            TownPalette.Define("water_dark", "water", 3f, 0.17f, 0.19f, 0.19f);
            TownPalette.Define("plaster_old", "plain", 2f, 0.66f, 0.63f, 0.57f);
            TownPalette.Define("gravel_grey", "gravel", 3f, 0.44f, 0.43f, 0.41f);
            TownPalette.Define("chips", "dirt", 2f, 0.40f, 0.34f, 0.27f);
            TownPalette.Define("tarp_grey", "plain", 2f, 0.42f, 0.46f, 0.52f);
            TownPalette.Define("rope", "plain", 2f, 0.55f, 0.50f, 0.40f);
            TownPalette.Define("chips_grey", "dirt", 2f, 0.50f, 0.48f, 0.44f);
            TownPalette.Define("riprap_dark", "ashlar", 1.2f, 0.40f, 0.39f, 0.37f);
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
            TownPalette.Define("pumpkin", "plain", 2f, 0.72f, 0.40f, 0.16f);
            TownPalette.Define("rot_orange", "plain", 2f, 0.42f, 0.30f, 0.18f);
            TownPalette.Define("retaining_stone", "ashlar", 1.6f, 0.55f, 0.53f, 0.50f);
            TownPalette.Define("retaining_block", "block", 1.6f, 0.52f, 0.52f, 0.50f);
            TownPalette.Define("retaining_concrete", "slab", 2f, 0.56f, 0.55f, 0.52f);
            WildPalette();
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
            TownPalette.Define("bone", "plain", 2f, 0.74f, 0.70f, 0.62f);
            TownPalette.Define("lamp_lit", "plain", 2f, 1.0f, 0.86f, 0.55f);
            TownPalette.Define("tall_grass", "grass", 1.2f, 0.47f, 0.44f, 0.31f);
            TownPalette.Define("retaining_brick", "brick", 1.6f, 0.45f, 0.30f, 0.26f);
            TownPalette.Define("retaining_ties", "wood", 1.4f, 0.30f, 0.26f, 0.22f);
            TownPalette.Define("roof_grey", "shingle", 1.6f, 0.38f, 0.38f, 0.37f);
            TownPalette.Define("roof_red", "shingle", 1.6f, 0.36f, 0.25f, 0.23f);
            TownPalette.Define("roof_light", "shingle", 1.6f, 0.45f, 0.43f, 0.40f);
            TownPalette.Define("moss", "grass", 1.2f, 0.27f, 0.31f, 0.22f);
            TownPalette.Define("stain", "dirt", 1.5f, 0.46f, 0.44f, 0.40f);
            TownPalette.Define("walk_stain", "slab", 3f, 0.53f, 0.52f, 0.49f);
            TownPalette.Define("shrub_green", "grass", 1.5f, 0.30f, 0.35f, 0.26f);
            TownPalette.Define("concrete_old", "slab", 3f, 0.50f, 0.49f, 0.46f);
            TownPalette.Define("concrete_patch", "slab", 3f, 0.62f, 0.61f, 0.57f);
            TownPalette.Define("asphalt_mend", "asphalt", 4f, 0.36f, 0.36f, 0.36f);         // a patch a shade darker, not black
            TownPalette.Define("crack", "asphalt", 4f, 0.31f, 0.31f, 0.31f);
            TownPalette.Define("bark_pale", "bark", 1.5f, 0.60f, 0.58f, 0.54f);
            TownPalette.Define("concrete_pale", "slab", 2f, 0.74f, 0.73f, 0.69f);
            TownPalette.Define("block_pale", "block", 1.6f, 0.70f, 0.69f, 0.65f);
        }

        /// <summary>After the streets are furnished: builds every lot, fence, alley and tree in the file.</summary>
        void LotsBuild(Transform lots)
        {
            var d = _l.Lots;
            if (d == null || _measure) return;
            _cover = new MeshBuilder { Ground = true };
            foreach (var a in d.Alleys) AlleyDress(a);
            foreach (var lot in d.Lots) LotBuild(lot);
            int across = 0; var acrossAt = new System.Collections.Generic.SortedSet<string>();
            var scrapLots = new HashSet<string>();
            foreach (var l in d.Lots) if (!string.IsNullOrEmpty(l.Household) && (l.Household.Contains("Salvage") || l.Household.Contains("wreck") || l.Household.Contains("scrap"))) scrapLots.Add(l.Id);
            foreach (var f in d.Fences)
            {
                // A lot's fence never crosses a road: where the data runs one over the carriageway (a field's corner
                // rounded across Corbin Road), that piece is left out.
                if (DataStreets && f.A != null && f.B != null && OnStreet(new Vector2((f.A[0] + f.B[0]) * 0.5f, (f.A[1] + f.B[1]) * 0.5f), -0.6f)) { across++; acrossAt.Add(f.Lot + " near (" + Mathf.Round(f.A[0]) + ", " + Mathf.Round(f.A[1]) + ")"); continue; }
                var built = f;
                if (f.Kind == "board" && f.Lot != null && scrapLots.Contains(f.Lot))
                {
                    // A salvage yard's wall is whatever came in: boards, sheets of tin, a run of chain-link.
                    double roll = LotDice(f.A[0], f.A[1], 91).NextDouble();
                    built = new LotFenceSpec { Kind = roll < 0.4 ? "board" : roll < 0.75 ? "tin" : "chain_link", A = f.A, B = f.B, Height = roll < 0.75 ? Mathf.Max(f.Height, 2.4f) : 2.1f, Upkeep = f.Upkeep, Lot = f.Lot };
                }
                LotFences.Build(_lots, built, _curb - 0.03f); LeafDrift(f); if (f.Kind == "gate") AlleyGateLink(f);
            }
            if (across > 0) Debug.LogWarning("Town: " + across + " fence pieces in the lots file stand on a street; left out: " + string.Join("; ", acrossAt));
            var clk = System.Diagnostics.Stopwatch.StartNew();
            foreach (var t in d.Trees) LotTree(t);
            Debug.Log("Town timing: lot trees " + clk.Elapsed.TotalSeconds.ToString("0.0") + " s");
            HillWoods(d.Trees);
            Debug.Log("Town timing: hill woods " + LastHillTrees + " trees, " + clk.Elapsed.TotalSeconds.ToString("0.0") + " s");
            AreaDress();
            _cover.ToObject("LotCover", lots, _pal, false);
        }

        /// <summary>How wide a back path is laid. The NavMesh keeps an agent's radius (0.5 m) off each edge, so 2.4 m
        /// leaves a way 1.4 m wide.</summary>
        const float BackPathWidth = 2.4f;

        /// <summary>
        /// The yards are kept off the NavMesh: nobody cuts across them. A back door is the exception, so from each one a
        /// path of old concrete runs across the yard along the lot's back route, through its open gate, to the alley.
        /// It starts a metre out from the wall, where the back step is, and is laid a few centimetres over the land itself
        /// (found by casting down onto it), in pieces no longer than a metre, so it neither floats nor sinks.
        /// </summary>
        void BackPaths(Transform ground)
        {
            var d = _l.Lots;
            if (d == null || _measure) return;
            Physics.SyncTransforms();
            var mb = new MeshBuilder();
            float half = BackPathWidth * 0.5f;
            System.Func<Vector2, Vector3> at = q =>
            {
                var world = _root.TransformPoint(new Vector3(q.x, 0f, q.y));
                float best = float.NegativeInfinity;
                foreach (var h in Physics.RaycastAll(world + Vector3.up * 60f, Vector3.down, 140f, ~0, QueryTriggerInteraction.Ignore))
                {
                    var parent = h.collider.transform.parent;
                    if (parent != _land && parent != ground) continue;
                    if (h.collider.name == "BackPaths") continue;
                    best = Mathf.Max(best, h.point.y);
                }
                float y = float.IsNegativeInfinity(best) ? _curb + 0.06f + TownTerrain.Height(q.x, q.y) : _root.InverseTransformPoint(new Vector3(world.x, best, world.z)).y + 0.04f;
                return new Vector3(q.x, y, q.y);
            };
            foreach (var lot in d.Lots)
            {
                var r = lot.BackRoute;
                if (r == null || r.Count < 2) continue;
                var pts = new List<Vector2>();
                foreach (var q in r) if (q != null && q.Length >= 2) pts.Add(new Vector2(q[0], q[1]));
                // Leave the first metre to the step.
                float skip = 1.0f;
                while (pts.Count >= 2 && skip > 0f)
                {
                    float len = Vector2.Distance(pts[0], pts[1]);
                    if (len > skip) { pts[0] = Vector2.MoveTowards(pts[0], pts[1], skip); skip = 0f; }
                    else { skip -= len; pts.RemoveAt(0); }
                }
                for (int i = 0; i + 1 < pts.Count; i++)
                {
                    Vector2 a = pts[i], b = pts[i + 1];
                    float len = Vector2.Distance(a, b);
                    if (len < 0.05f) continue;
                    var dir = (b - a) / len;
                    var side = new Vector2(-dir.y, dir.x) * half;
                    int n = Mathf.Max(1, Mathf.CeilToInt(len / 1.0f));
                    for (int k = 0; k < n; k++)
                    {
                        Vector2 p0 = Vector2.Lerp(a, b, (float)k / n), p1 = Vector2.Lerp(a, b, (float)(k + 1) / n);
                        mb.QuadFacing("concrete_old", at(p0 - side), at(p1 - side), at(p1 + side), at(p0 + side), Vector3.up);
                    }
                    // A square where the path turns, so the corner is not cut.
                    if (i + 2 < pts.Count)
                        mb.QuadFacing("concrete_old", at(b + new Vector2(-half, -half)), at(b + new Vector2(half, -half)), at(b + new Vector2(half, half)), at(b + new Vector2(-half, half)), Vector3.up);
                }
            }
            if (!mb.IsEmpty) mb.ToObject("BackPaths", ground, _pal, true);
        }

        void LotCover(string mat, float[] t, int layer)
        {
            if (t == null) return;
            float y = _curb - 0.03f + 0.035f + 0.03f * layer;
            for (int i = 0; i + 5 < t.Length; i += 6)
                CoverTri(string.IsNullOrEmpty(mat) ? "ground" : mat, new Vector3(t[i], y, t[i + 1]), new Vector3(t[i + 2], y, t[i + 3]), new Vector3(t[i + 4], y, t[i + 5]), 0);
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
        void LotBlob(string mat, Vector2 c, float rx, float rz, float turn, System.Random r, float y, float rag = 0f)
        {
            int n = rag > 0f ? 16 : 11;
            var ring = new Vector3[n];
            float cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, k = rag > 0f ? LotF(r, 1f - rag, 1.1f) : LotF(r, 0.82f, 1.1f);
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
            // Alley ground that is only for this alley's look: ruts, ash and puddles in its own matte colours.
            TownPalette.Define("rut_dirt", "dirt", 2.5f, 0.35f, 0.29f, 0.23f);
            TownPalette.Define("puddle_mud", "dirt", 2f, 0.27f, 0.24f, 0.20f);
            TownPalette.Define("rut_gravel", "gravel", 1.0f, 0.36f, 0.34f, 0.31f);
            TownPalette.Define("ash", "gravel", 1.3f, 0.47f, 0.46f, 0.44f);
            TownPalette.Define("rut_ash", "dirt", 2.5f, 0.36f, 0.34f, 0.31f);
            TownPalette.Define("alley_gravel", "gravel", 1.2f, 0.45f, 0.43f, 0.40f);
            TownPalette.Define("oiled_gravel", "gravel", 1.1f, 0.31f, 0.29f, 0.27f);       // laid with waste oil to keep the dust down
            TownPalette.Define("rut_oil", "asphalt", 2f, 0.22f, 0.21f, 0.20f);
            TownPalette.Define("asphalt_broken", "asphalt", 4f, 0.44f, 0.44f, 0.43f);
            TownPalette.Define("paint_bay", "plain", 2f, 0.78f, 0.70f, 0.36f);
            // How wide the worn way is along the alley: it narrows where the yards have crept in and opens where a
            // garage apron or a turning space joins it, each alley on its own swing (evaluations O and P: one width).
            int idHash = 0;
            foreach (char ch in a.Id ?? "") idHash = (idHash * 31 + ch) % 9973;
            float alleySeed = idHash % 97 * 0.103f;
            float swingL = 0.25f + Mathf.Abs(alleySeed % 0.5f), swingR = 0.25f + Mathf.Abs((alleySeed * 1.7f) % 0.55f);
            // A garage built out over the line narrows it hard for a few metres (the data's pinches, each with its cause).
            System.Func<float, int, float> built = (u, sd) =>
            {
                float m = 0f;
                if (a.Pinches != null)
                    foreach (var pc in a.Pinches)
                        if (pc.Side == sd) { float d0 = Mathf.Abs(u - pc.U) - pc.Len * 0.5f; m = Mathf.Max(m, d0 <= 0f ? pc.By : d0 < 1.2f ? pc.By * (1f - d0 / 1.2f) : 0f); }
                return m;
            };
            System.Func<float, float> pinchL = u => Mathf.Max(Mathf.Max(0f, Wob(u, alleySeed + 20f, swingL, 17f)), built(u, -1) + 0.15f), pinchR = u => Mathf.Max(Mathf.Max(0f, Wob(u, alleySeed + 23f, swingR, 23f)), built(u, 1) + 0.15f);
            float run = 0f;                                   // metres along the whole alley, for the swings
            for (int i = 0; i + 1 < a.Points.Count; i++)
            {
                Vector2 p = LotV(a.Points[i]), q = LotV(a.Points[i + 1]);
                float len = (q - p).magnitude;
                if (len < 1f) continue;
                Vector2 dir = (q - p) / len, side = new Vector2(-dir.y, dir.x);
                float h = a.Width * 0.5f, y = _curb + 0.02f;
                float seed = (p.x * 0.013f + p.y * 0.007f + i) % 10f;
                var r = LotDice(p.x + q.x, p.y + q.y, 11);
                float at0 = run;
                run += len;
                System.Func<float, float> lo = u => -h + pinchL(at0 + u), hi = u => h - pinchR(at0 + u);
                // Keep clear of the streets at each end: the sidewalk crosses the mouth.
                float u0 = 0, u1 = len;
                while (u0 < len && InCorridor(p + dir * u0)) u0 += 0.25f;
                while (u1 > u0 && InCorridor(p + dir * u1)) u1 -= 0.25f;
                if (u1 - u0 < 2f) continue;
                bool paved = a.Surface == "patched_asphalt" || a.Surface == "broken_asphalt";
                bool broken = a.Surface == "broken_asphalt";
                if (paved)
                {
                    // Gravel under everything, the old asphalt on top with its edges crumbled back, then the patches.
                    LotStrip("gravel", p, dir, side, u0, u1, 1.5f, u => new Vector2(-h - 0.25f + Wob(u, seed, 0.3f, 6f), h + 0.25f + Wob(u, seed + 1, 0.3f, 6f)), y);
                    LotStrip(broken ? "asphalt_broken" : "asphalt_old", p, dir, side, u0, u1, 1.2f, u => new Vector2(lo(u) + (broken ? 0.6f : 0.35f) + Mathf.Abs(Wob(u, seed + 2, broken ? 0.8f : 0.45f, 4f)), hi(u) - (broken ? 0.6f : 0.35f) - Mathf.Abs(Wob(u, seed + 3, broken ? 0.8f : 0.45f, 4f))), y + 0.006f);
                    // Patches laid along the wheel tracks, long and ragged, each a slightly different black; cracks between.
                    int patches = Mathf.RoundToInt((u1 - u0) / 5f);
                    for (int k = 0; k < patches; k++)
                    {
                        float at = LotF(r, u0 + 1.5f, u1 - 1.5f), across = (r.NextDouble() < 0.5 ? -1f : 1f) * LotF(r, 0.45f, 0.9f);
                        LotBlob(r.NextDouble() < (broken ? 0.25 : 0.75) ? "asphalt_mend" : "gravel", p + dir * at + side * across, LotF(r, 1.2f, 3.2f), LotF(r, 0.3f, 0.6f), Mathf.Atan2(dir.y, dir.x) + LotF(r, -0.12f, 0.12f), r, y + 0.012f + k * 0.0004f, 0.22f);
                    }
                    int cracks = Mathf.RoundToInt((u1 - u0) / 3f);
                    for (int k = 0; k < cracks; k++)
                    {
                        // A crack wandering across, a few centimetres wide.
                        float at = LotF(r, u0 + 0.5f, u1 - 0.5f), c0 = LotF(r, -h + 0.4f, 0f), c1 = c0 + LotF(r, 0.4f, 1.1f);
                        Vector2 prev = p + dir * at + side * c0;
                        for (int j = 1; j <= 7; j++)
                        {
                            Vector2 next = p + dir * (at + LotF(r, -0.12f, 0.12f) * j) + side * Mathf.Lerp(c0, c1, j / 7f);
                            Vector2 sd2 = (next - prev).normalized; sd2 = new Vector2(-sd2.y, sd2.x) * 0.011f;
                            _cover.QuadFacing("crack", new Vector3(prev.x - sd2.x, y + 0.016f, prev.y - sd2.y), new Vector3(next.x - sd2.x, y + 0.016f, next.y - sd2.y), new Vector3(next.x + sd2.x, y + 0.016f, next.y + sd2.y), new Vector3(prev.x + sd2.x, y + 0.016f, prev.y + sd2.y), Vector3.up);
                            prev = next;
                        }
                    }
                    // Weeds in the crack along each edge.
                    LotStrip("weeds", p, dir, side, u0, u1, 1.0f, u => new Vector2(-h - 0.3f, -h - 0.3f + Mathf.Max(0f, 0.2f + Wob(u, seed + 4, 0.45f, 2.5f))), y + 0.014f);
                    LotStrip("weeds", p, dir, side, u0, u1, 1.0f, u => new Vector2(h + 0.3f - Mathf.Max(0f, 0.2f + Wob(u, seed + 5, 0.45f, 2.5f)), h + 0.3f), y + 0.014f);
                }
                else
                {
                    // Each surface with its own ruts: dirt wears matte brown tracks with mud in them (evaluation O: the dirt
                    // alleys' ruts read as glossy blue-black), gravel darker gravel, ash a brown-grey crust, cinder as it was.
                    string surface = a.Surface == "dirt" ? "dirt" : a.Surface == "gravel" ? "alley_gravel" : a.Surface == "oiled_gravel" ? "oiled_gravel" : a.Surface == "ash" ? "ash" : "cinder";
                    string ruts = a.Surface == "dirt" ? "rut_dirt" : a.Surface == "gravel" ? "rut_gravel" : a.Surface == "oiled_gravel" ? "rut_oil" : a.Surface == "ash" ? "rut_ash" : "ruts";
                    string wet = a.Surface == "dirt" || a.Surface == "ash" ? "puddle_mud" : "puddle";
                    LotStrip(surface, p, dir, side, u0, u1, 1.5f, u => new Vector2(lo(u) - 0.2f + Wob(u, seed, 0.3f, 5f), hi(u) + 0.2f + Wob(u, seed + 1, 0.3f, 5f)), y);
                    // Two tracks worn darker where the wheels run, coming and going; where the way narrows they draw in.
                    float track = Mathf.Min(h * 0.5f, 0.8f);
                    float rw = a.Surface == "dirt" ? 0.07f : 0.09f;
                    LotStrip(ruts, p, dir, side, u0, u1, 1.0f, u => { float mid = (lo(u) + hi(u)) * 0.5f, c = mid - Mathf.Min(track, (hi(u) - lo(u)) * 0.3f) + Wob(u, seed + 6, 0.12f, 6f), w = Mathf.Max(0f, rw + Wob(u, seed + 7, rw, 3f)); return new Vector2(c - w, c + w); }, y + 0.008f);
                    LotStrip(ruts, p, dir, side, u0, u1, 1.0f, u => { float mid = (lo(u) + hi(u)) * 0.5f, c = mid + Mathf.Min(track, (hi(u) - lo(u)) * 0.3f) + Wob(u, seed + 6, 0.12f, 6f), w = Mathf.Max(0f, rw + Wob(u, seed + 8, rw, 3f)); return new Vector2(c - w, c + w); }, y + 0.008f);
                    // Grass up the crown between them, thick in one stretch and gone in the next; on the rail side's ash, more of it.
                    float crown = a.Surface == "ash" ? 0.35f : 0.2f;
                    if (a.Width >= 2.6f && (a.Surface == "dirt" || a.Surface == "gravel"))      // oil, cinder and ash keep a crown down (evaluations S and T)
                        LotStrip("weeds", p, dir, side, u0, u1, 0.8f, u => { float c = (lo(u) + hi(u)) * 0.5f + Wob(u, seed + 9, 0.12f, 7f), w = Mathf.Max(0f, crown + Wob(u, seed + 10, 0.17f, 3f)); return new Vector2(c - w, c + w); }, y + 0.012f);
                    // The yards' grass coming over each edge, as far in as the way has narrowed.
                    LotStrip("weeds", p, dir, side, u0, u1, 0.9f, u => new Vector2(-h - 0.3f, lo(u) - 0.3f + Mathf.Max(0f, 0.25f + Wob(u, seed + 11, 0.55f, 2.8f))), y + 0.012f);
                    LotStrip("weeds", p, dir, side, u0, u1, 0.9f, u => new Vector2(hi(u) + 0.3f - Mathf.Max(0f, 0.25f + Wob(u, seed + 12, 0.55f, 2.8f)), h + 0.3f), y + 0.012f);
                    // Standing water in the tracks.
                    int puddles = Mathf.RoundToInt((u1 - u0) / 14f);
                    for (int k = 0; k < puddles; k++)
                    {
                        float at = LotF(r, u0 + 1f, u1 - 1f);
                        float mid = (lo(at) + hi(at)) * 0.5f;
                        Puddle(p + dir * at + side * (mid + (r.NextDouble() < 0.5 ? -track : track)), LotF(r, 0.7f, 1.6f), LotF(r, 0.35f, 0.6f), Mathf.Atan2(dir.y, dir.x), y + 0.012f);
                    }
                }
                // The pole line, on one edge, with the wires sagging between. An alley with its own line in the data
                // has its poles placed once for the whole alley, below.
                if (a.Poles == null && len > 40f)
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
            if (a.Poles != null)
            {
                // The alley's own pole line from the data: each alley's poles stand where its line runs, crossing over
                // where it does, so no two alleys frame the same.
                Vector3? last = null;
                foreach (var pl in a.Poles)
                {
                    if (pl == null || pl.Length < 2) continue;
                    var pos = new Vector3(pl[0], _curb, pl[1]);
                    float yaw = pl.Length > 2 ? pl[2] : 0f;
                    var pd = LotDice(pl[0], pl[1], 41);
                    OwnProp("pole", pos, yaw + LotF(pd, -6f, 6f), null, true, pd);
                    if (last.HasValue && Vector3.Distance(last.Value, pos) < 60f)
                    {
                        var d = (pos - last.Value); d.y = 0; d.Normalize();
                        var acr = new Vector3(d.z, 0, -d.x) * 0.55f;
                        Wire(last.Value + Vector3.up * 8.05f - acr, pos + Vector3.up * 8.05f - acr, 0.9f);
                        Wire(last.Value + Vector3.up * 8.05f + acr, pos + Vector3.up * 8.05f + acr, 0.9f);
                        Wire(last.Value + Vector3.up * 7.0f, pos + Vector3.up * 7.0f, 1.2f);
                    }
                    last = pos;
                }
            }
            if (a.Things != null)
                foreach (var it in a.Things) AlleyThing(a, it);
        }

        /// <summary>One of the things an alley's district leaves along it (Tools/Town/build_lots.py, dress_alleys).</summary>
        void AlleyThing(AlleySpec a, LotItemSpec it)
        {
            var pos = new Vector3(it.X, _curb - 0.03f, it.Z);
            float yawR = it.Yaw * Mathf.Deg2Rad;
            var along = new Vector3(Mathf.Sin(yawR), 0, Mathf.Cos(yawR));
            var across = new Vector3(along.z, 0, -along.x);
            float y = _curb + 0.02f + 0.03f;
            switch (it.Kind)
            {
                case "loading_bay":
                {
                    // A bay painted on the asphalt behind a shop, yellow hatching worn off in the tracks, and a steel wheel
                    // stop at its back.
                    float hw = it.W * 0.5f, hd = it.D * 0.5f;
                    var c = new Vector3(it.X, y, it.Z);
                    System.Action<Vector3, Vector3, float> stripe = (s, e, wdt) =>
                    {
                        var n = Vector3.Cross(Vector3.up, (e - s).normalized) * (wdt * 0.5f);
                        _cover.QuadFacing("paint_bay", s - n, e - n, e + n, s + n, Vector3.up);
                    };
                    var A = c - along * hd - across * hw; var B = c + along * hd - across * hw; var C = c + along * hd + across * hw; var D = c - along * hd + across * hw;
                    stripe(A, B, 0.12f); stripe(B, C, 0.12f); stripe(C, D, 0.12f); stripe(D, A, 0.12f);
                    var dice = LotDice(it.X, it.Z, 61);
                    for (float u = -hd + 0.8f; u < hd - 0.6f; u += 1.1f)
                    {
                        if (dice.NextDouble() < 0.3) continue;                   // worn off where the wheels run
                        var s0 = c + along * u - across * (hw - 0.1f); var s1 = c + along * (u + 0.9f) + across * (hw - 0.1f);
                        stripe(s0, s1, 0.1f);
                    }
                    var stop = new Vector3(it.X, _curb - 0.03f, it.Z) + across * (hw - 0.35f);
                    var mb = Chunk(_propChunks, stop);
                    mb.Matrix = Matrix4x4.TRS(stop, Quaternion.Euler(0, it.Yaw, 0), Vector3.one);
                    mb.Box("concrete_old", new Vector3(-0.12f, 0, -1.0f), new Vector3(0.12f, 0.14f, 1.0f));
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "ash_cans":
                {
                    // Two or three galvanised cans with their lids off, the company lanes' ash for the borough truck.
                    var mb = Chunk(_propChunks, pos);
                    var dice = LotDice(it.X, it.Z, 63);
                    int n = 2 + dice.Next(2);
                    for (int k = 0; k < n; k++)
                    {
                        var at = pos + along * ((k - (n - 1) * 0.5f) * 0.6f) + across * LotF(dice, -0.08f, 0.08f);
                        at.y += TownTerrain.Height(at);
                        mb.Matrix = Matrix4x4.TRS(at, Quaternion.Euler(LotF(dice, -2f, 2f), 0, LotF(dice, -2f, 2f)), Vector3.one);
                        mb.Prism(dice.NextDouble() < 0.5 ? "steel_dull" : "metal", new Vector3(0, -0.04f, 0), 0.27f, 0.79f, 8);
                        mb.Prism("plain_dark", new Vector3(0, 0.74f, 0), 0.24f, 0.015f, 8);
                    }
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "weed_clump":
                {
                    // Goldenrod and grass gone to straw where the rail side's ash meets a fence or a post: a clump with gaps.
                    var dice = LotDice(it.X, it.Z, 67);
                    var mb = Chunk(_propChunks, pos);
                    int n = 10 + dice.Next(10);
                    for (int k = 0; k < n; k++)
                    {
                        var at = pos + along * LotF(dice, -it.D * 0.5f, it.D * 0.5f) + across * LotF(dice, -it.W * 0.5f, it.W * 0.5f);
                        at.y = _curb - 0.03f + TownTerrain.Height(at);
                        Tuft(mb, at, LotF(dice, 0.4f, 1.0f), LotF(dice, 0.2f, 0.4f), dice);
                    }
                    return;
                }
            }
            // The rest are yard things the street or the yards already have a piece for.
            var spec = new LotItemSpec { Kind = it.Kind, X = it.X, Z = it.Z, W = it.W, D = it.D, Yaw = it.Yaw, State = it.State, What = it.What, H = it.H, Rail = it.Rail, Lean = it.Lean };
            var keep = _rng;
            _rng = LotDice(it.X, it.Z, 69);                   // its own dice: the rest of the town stays as it was
            try { LotItem(_alleyLot, spec); }
            finally { _rng = keep; }
        }

        /// <summary>A stand-in lot for the things along an alley, so they are placed as a yard's are.</summary>
        readonly LotSpec _alleyLot = new LotSpec { Id = "alley", Upkeep = 0.4f };

        /// <summary>
        /// A knee-high tuft of grass gone to straw: two crossed see-through cards of drawn blades and dead stems (shortfall
        /// evaluations Q and R: the old three solid fans read as crumpled cardboard cones).
        /// </summary>
        void Tuft(MeshBuilder mb, Vector3 c, float tall, float rad, System.Random dice)
        {
            float w = rad * 3.4f, h = tall * 1.35f, turn = LotF(dice, 0f, Mathf.PI);
            var lean = new Vector3(LotF(dice, -0.08f, 0.08f), 0, LotF(dice, -0.08f, 0.08f)) * h;
            for (int k = 0; k < 2; k++)
            {
                float a = turn + k * Mathf.PI * 0.5f + LotF(dice, -0.2f, 0.2f);
                var u = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (w * 0.5f);
                Vector3 bl = c - u, br = c + u, tr = c + u + Vector3.up * h + lean, tl = c - u + Vector3.up * h + lean;
                mb.Panel("wear_grass", bl, br, tr, tl);
                mb.Panel("wear_grass", br, bl, tl, tr);
            }
        }

        /// <summary>Standing water: a soft-edged dark decal laid flat on the ground, never a solid shape above it.</summary>
        void Puddle(Vector2 c, float rx, float rz, float turn, float y)
        {
            float cs = Mathf.Cos(turn), sn = Mathf.Sin(turn);
            System.Func<float, float, Vector3> at = (lx, lz) => new Vector3(c.x + lx * cs - lz * sn, y, c.y + lx * sn + lz * cs);
            _cover.Panel("wear_puddle", at(-rx, -rz), at(rx, -rz), at(rx, rz), at(-rx, rz));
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
                if (!string.IsNullOrEmpty(b.Feature) && style == "house") plan.Feature = b.Feature;
                float reach = Mathf.Max(0f, b.Width * 0.5f - 1.2f);
                if (b.Doors != null) foreach (float door in b.Doors) plan.Doors.Add(Mathf.Clamp(door, -reach, reach));
                if (plan.Doors.Count == 0) plan.Doors.Add(0f);
                var pos = new Vector3(b.X, _curb, b.Z);
                var rot = Quaternion.Euler(0, b.Yaw, 0);
                _works = lot.Household;
                Building(plan, pos, rot, false);
                _works = null;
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

            if (lot.Terrace != null && bases.Count > 0) LotTerrace(lot, bases[0]);
            foreach (var it in lot.Items) LotItem(lot, it);
            LotTufts(lot);
        }

        /// <summary>Lots whose front yard is levelled: the height of the yard's top, so what stands in it stands on it.</summary>
        readonly Dictionary<LotSpec, float> _terraceTop = new Dictionary<LotSpec, float>();

        static bool InTris(float[] t, float x, float z)
        {
            if (t == null) return false;
            for (int i = 0; i + 5 < t.Length; i += 6)
            {
                float ax = t[i], az = t[i + 1], bx = t[i + 2], bz = t[i + 3], cx = t[i + 4], cz = t[i + 5];
                float d1 = (x - bx) * (az - bz) - (ax - bx) * (z - bz), d2 = (x - cx) * (bz - cz) - (bx - cx) * (z - cz), d3 = (x - ax) * (cz - az) - (cx - ax) * (z - az);
                bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
                if (!(neg && pos)) return true;
            }
            return false;
        }

        /// <summary>
        /// The front yard as the company graded it: level with the house, held up at the sidewalk by a wall, with steps
        /// cut into the wall where the walk comes through and the side lines showing the step down to the neighbour.
        /// </summary>
        void LotTerrace(LotSpec lot, Vector3 houseBase)
        {
            var t = lot.Terrace;
            if (t.Tris == null || t.Tris.Length < 6) return;
            float top = houseBase.y + t.Lift;
            _terraceTop[lot] = top;
            var mb = Chunk(_facadeChunks, houseBase);
            string wall = string.IsNullOrEmpty(t.Wall) ? "retaining_block" : t.Wall;
            System.Func<float, float, float> ground = (x, z) => _curb + TownTerrain.Height(new Vector3(x, 0, z));
            // The yard.
            for (int i = 0; i + 5 < t.Tris.Length; i += 6)
                mb.TriFacing(string.IsNullOrEmpty(t.Mat) ? "lawn" : t.Mat, new Vector3(t.Tris[i], top, t.Tris[i + 1]), new Vector3(t.Tris[i + 2], top, t.Tris[i + 3]), new Vector3(t.Tris[i + 4], top, t.Tris[i + 5]), Vector3.up);
            float yawR = lot.Buildings[0].Yaw * Mathf.Deg2Rad;
            var inward = new Vector3(-Mathf.Sin(yawR), 0, -Mathf.Cos(yawR));
            var dice = LotDice(houseBase.x, houseBase.z, 13);
            // The wall at the sidewalk, with a coping a little proud of it.
            foreach (var s in t.Front)
            {
                if (s == null || s.Length < 4) continue;
                Vector3 A = new Vector3(s[0], 0, s[1]), B = new Vector3(s[2], 0, s[3]);
                var n = -inward;
                float ga = ground(A.x, A.z) - 0.15f, gb = ground(B.x, B.z) - 0.15f;
                var dir = (B - A).normalized;
                var In = inward * 0.28f;
                mb.QuadFacing(wall, A + Vector3.up * ga, B + Vector3.up * gb, B + Vector3.up * top, A + Vector3.up * top, n);
                // The ends of the wall, so a run never shows its inside.
                foreach (var E in new[] { A, B })
                {
                    float ge = E == A ? ga : gb;
                    mb.QuadFacing(wall, E + Vector3.up * ge, E + In + Vector3.up * ge, E + In + Vector3.up * top, E + Vector3.up * top, dir);
                    mb.QuadFacing(wall, E + Vector3.up * ge, E + In + Vector3.up * ge, E + In + Vector3.up * top, E + Vector3.up * top, -dir);
                }
                mb.QuadFacing(wall, A + In + Vector3.up * top, B + In + Vector3.up * top, B + Vector3.up * top, A + Vector3.up * top, Vector3.up);
                float segLen = Vector3.Distance(A, B), neglect = 1f - lot.Upkeep;
                if (wall != "retaining_concrete" && wall != "retaining_ties")
                {
                    // The coping: slabs along the top, a little proud of the face, each laid by hand and not quite in line.
                    // Where nobody keeps it, one has gone and the rest are mossed.
                    string cap = wall == "retaining_stone" ? "stone" : "concrete";
                    for (float c = 0f; c < segLen - 0.05f; )
                    {
                        float e = Mathf.Min(segLen, c + LotF(dice, 0.7f, 1.2f));
                        if (LotF(dice, 0f, 1f) < neglect * 0.18f) { c = e; continue; }
                        float lift = LotF(dice, -0.01f, 0.015f), out1 = LotF(dice, 0.03f, 0.07f);
                        var c0 = A + dir * c + n * out1; var c1 = A + dir * e + n * out1;
                        float ht = top + 0.07f + lift;
                        mb.QuadFacing(cap, c0 + Vector3.up * ht, c1 + Vector3.up * ht, c1 + In + Vector3.up * ht, c0 + In + Vector3.up * ht, Vector3.up);
                        mb.QuadFacing(cap, c0 + Vector3.up * top, c1 + Vector3.up * top, c1 + Vector3.up * ht, c0 + Vector3.up * ht, n);
                        if (LotF(dice, 0f, 1f) < neglect * 0.7f)
                            mb.QuadFacing("moss", c0 + dir * 0.05f + Vector3.up * (ht + 0.004f), c1 - dir * LotF(dice, 0.05f, 0.5f) + Vector3.up * (ht + 0.004f), c1 + In * LotF(dice, 0.3f, 0.9f) + Vector3.up * (ht + 0.004f), c0 + In * LotF(dice, 0.3f, 0.9f) + Vector3.up * (ht + 0.004f), Vector3.up);
                        c = e + 0.012f;
                    }
                }
                // Streaks down the face where the water comes over the top, more where nobody keeps it.
                int streaks = Mathf.RoundToInt(segLen * (0.15f + neglect * 0.4f));
                for (int k = 0; k < streaks; k++)
                {
                    float at = LotF(dice, 0.1f, Mathf.Max(0.15f, segLen - 0.4f)), wdt = LotF(dice, 0.08f, 0.3f), down = LotF(dice, 0.25f, 0.85f);
                    var s0w = A + dir * at + n * 0.008f; var s1w = s0w + dir * wdt;
                    float gl = Mathf.Lerp(ga, gb, at / Mathf.Max(0.01f, segLen)) + 0.15f;
                    float bot = Mathf.Max(gl, top - (top - gl) * down);
                    mb.QuadFacing("stain", s0w + Vector3.up * bot, s1w + Vector3.up * (bot + LotF(dice, 0.05f, 0.2f)), s1w + Vector3.up * top, s0w + Vector3.up * top, n);
                }
                // Stains and leaf on the sidewalk in front of it.
                for (int k = 0; k < Mathf.RoundToInt(segLen * 0.35f); k++)
                {
                    var c = A + dir * LotF(dice, 0f, segLen) + n * LotF(dice, 0.3f, 1.6f);
                    float rx = LotF(dice, 0.15f, 0.4f), rz = LotF(dice, 0.12f, 0.3f), gy = ground(c.x, c.z) + 0.012f;
                    string sm = "walk_stain";
                    var ks = new float[10];
                    for (int q = 0; q < 10; q++) ks[q] = LotF(dice, 0.75f, 1.1f);
                    for (int q = 0; q < 10; q++)
                    {
                        float a0 = q * Mathf.PI * 2f / 10f, a1 = (q + 1) * Mathf.PI * 2f / 10f, k0 = ks[q], k1 = ks[(q + 1) % 10];
                        mb.TriFacing(sm, new Vector3(c.x, gy, c.z), new Vector3(c.x + Mathf.Cos(a0) * rx * k0, gy, c.z + Mathf.Sin(a0) * rz * k0), new Vector3(c.x + Mathf.Cos(a1) * rx * k1, gy, c.z + Mathf.Sin(a1) * rz * k1), Vector3.up);
                    }
                }
                // Weeds along the foot where the sidewalk meets it.
                if (lot.Upkeep < 0.6f)
                    mb.QuadFacing("weeds", A + n * 0.02f + Vector3.up * (ga + 0.15f), B + n * 0.02f + Vector3.up * (gb + 0.15f), B + n * 0.02f + Vector3.up * (gb + 0.15f + LotF(dice, 0.1f, 0.3f)), A + n * 0.02f + Vector3.up * (ga + 0.15f + LotF(dice, 0.05f, 0.25f)), n);
            }
            // Where it meets the neighbour's yard: a face from the ground up, seen from both sides.
            foreach (var s in t.Sides)
            {
                if (s == null || s.Length < 4) continue;
                Vector3 A = new Vector3(s[0], 0, s[1]), B = new Vector3(s[2], 0, s[3]);
                float ga = ground(A.x, A.z) - 0.1f, gb = ground(B.x, B.z) - 0.1f;
                if (top - Mathf.Min(ga, gb) < 0.12f) continue;
                var side = Vector3.Cross(Vector3.up, (B - A).normalized);
                mb.QuadFacing(wall, A + Vector3.up * ga, B + Vector3.up * gb, B + Vector3.up * top, A + Vector3.up * top, side);
                mb.QuadFacing(wall, A + Vector3.up * ga, B + Vector3.up * gb, B + Vector3.up * top, A + Vector3.up * top, -side);
            }
            // The walks, and the steps where they come down through the wall.
            foreach (var w in t.Walks)
            {
                if (w.A == null || w.B == null) continue;
                Vector3 a = new Vector3(w.A[0], 0, w.A[1]), b = new Vector3(w.B[0], 0, w.B[1]);
                float len = Vector3.Distance(a, b);
                if (w.Kind != null && w.Kind.StartsWith("path:"))
                {
                    // A walk across the yard with no steps: along the front of a double, or from the stem to a door.
                    if (len < 0.3f) continue;
                    Vector3 pu = (b - a) / len, ps = Vector3.Cross(Vector3.up, pu) * (w.Width * 0.5f), pl = Vector3.up * (top + 0.016f);
                    string pk = w.Kind.Substring(5);
                    if (pk == "stones")
                        for (float d = 0.3f; d < len - 0.2f; d += LotF(dice, 0.65f, 0.85f))
                        {
                            var c = a + pu * d + pl;
                            mb.QuadFacing("concrete", c - pu * 0.24f - ps * 1.1f, c + pu * 0.24f - ps * 1.1f, c + pu * 0.24f + ps * 1.1f, c - pu * 0.24f + ps * 1.1f, Vector3.up);
                        }
                    else if (pk == "concrete" || pk == "broken")
                        TerraceSlabs(mb, a, pu, len, ps, top + 0.016f, pk == "broken" ? 0.8f : (1f - lot.Upkeep) * 0.6f, dice);
                    else
                        mb.QuadFacing(pk == "worn" ? "worn" : "gravel", a - ps + pl, b - ps + pl, b + ps + pl, a + ps + pl, Vector3.up);
                    continue;
                }
                if (len < 1f) continue;
                Vector3 u = (a - b) / len, sd = Vector3.Cross(Vector3.up, u) * (w.Width * 0.5f);
                Vector3 s0 = b + u * 0.95f;                          // where the stairs end and the yard begins
                float gb = ground(b.x, b.z);
                float rise = top - gb;
                int n = Mathf.Clamp(Mathf.CeilToInt(rise / 0.19f), 1, 6);
                for (int i = 0; i < n; i++)
                {
                    // Each tread from its own front edge back to the top of the cut, so the flight is solid.
                    float y = gb + rise * (i + 1) / n - 0.01f;
                    Vector3 f0 = b + u * (0.95f * i / n - (i == 0 ? 0.3f : 0f)), f1 = s0;
                    mb.QuadFacing("concrete", f0 - sd + Vector3.up * y, f1 - sd + Vector3.up * y, f1 + sd + Vector3.up * y, f0 + sd + Vector3.up * y, Vector3.up);
                    mb.QuadFacing("concrete", f0 - sd + Vector3.up * (gb - 0.2f), f0 + sd + Vector3.up * (gb - 0.2f), f0 + sd + Vector3.up * y, f0 - sd + Vector3.up * y, -u);
                }
                // The cheeks of the cut.
                foreach (float sg in new[] { -1f, 1f })
                {
                    Vector3 p0 = b + sd * sg * 1.05f - u * 0.3f, p1 = s0 + sd * sg * 1.05f;
                    mb.QuadFacing(wall, p0 + Vector3.up * (gb - 0.15f), p1 + Vector3.up * (gb - 0.15f), p1 + Vector3.up * top, p0 + Vector3.up * top, -sd * sg);
                }
                // The walk across the yard to the porch steps.
                float y0 = top + 0.012f;
                switch (w.Kind)
                {
                    case "stones":
                        for (float d = 0.3f; d < len - 1.2f; d += LotF(dice, 0.65f, 0.85f))
                        {
                            var c = s0 + u * (d + 0.25f) + Vector3.up * y0 + new Vector3(LotF(dice, -0.12f, 0.12f), 0, LotF(dice, -0.12f, 0.12f));
                            mb.QuadFacing("concrete", c - u * 0.24f - sd * 0.55f, c + u * 0.24f - sd * 0.55f, c + u * 0.24f + sd * 0.55f, c - u * 0.24f + sd * 0.55f, Vector3.up);
                        }
                        break;
                    case "broken":
                        TerraceSlabs(mb, s0, u, len - 0.95f, sd, y0, 0.75f + (1f - lot.Upkeep) * 0.25f, dice);
                        break;
                    case "concrete":
                        TerraceSlabs(mb, s0, u, len - 0.95f, sd, y0, (1f - lot.Upkeep) * 0.6f, dice);
                        break;
                    default:
                    {
                        string m = w.Kind == "worn" ? "worn" : w.Kind == "gravel" ? "gravel" : "concrete";
                        float pinch = w.Kind == "worn" ? 0.3f : 0f;
                        var lift = Vector3.up * y0;
                        mb.QuadFacing(m, s0 - sd + lift, a - sd * (1f - pinch) + lift, a + sd * (1f - pinch) + lift, s0 + sd + lift, Vector3.up);
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// A concrete walk laid in slabs and left to the frost: joints with grass in them, slabs heaved at one edge,
        /// a corner broken off, one patched, one gone to dirt. Severity 0 is a walk somebody keeps; 1 is one nobody has.
        /// </summary>
        void TerraceSlabs(MeshBuilder mb, Vector3 from, Vector3 u, float run, Vector3 sd, float y, float sev, System.Random dice)
        {
            float d = 0f;
            while (d < run - 0.05f)
            {
                float e = Mathf.Min(run, d + LotF(dice, 0.8f, 1.0f));
                float roll = LotF(dice, 0f, 1f);
                string m = roll < sev * 0.22f ? (LotF(dice, 0f, 1f) < 0.5f ? "dirt" : "weeds") : roll < sev * 0.22f + 0.12f ? "concrete_patch" : roll < 0.55f ? "concrete_old" : "concrete";
                float heave = LotF(dice, 0f, 0.04f) * sev, shift = LotF(dice, -0.05f, 0.05f) * sev;
                bool front = LotF(dice, 0f, 1f) < 0.5f;
                var off = sd.normalized * shift;
                Vector3 p0 = from + u * d - sd + off, p1 = from + u * e - sd + off, p2 = from + u * e + sd + off, p3 = from + u * d + sd + off;
                float h0 = y + (front ? 0f : heave), h1 = y + (front ? heave : 0f);
                if (m != "dirt" && m != "weeds" && sev > 0.35f && LotF(dice, 0f, 1f) < sev * 0.5f)
                {
                    // Cracked across the diagonal, the two halves at different heights.
                    mb.TriFacing(m, new Vector3(p0.x, h0, p0.z), new Vector3(p1.x, h1, p1.z), new Vector3(p2.x, h1, p2.z), Vector3.up);
                    mb.TriFacing(m, new Vector3(p0.x, h0 + 0.025f, p0.z), new Vector3(p2.x, h1 + 0.025f, p2.z), new Vector3(p3.x, h0 + 0.025f, p3.z), Vector3.up);
                }
                else mb.QuadFacing(m, new Vector3(p0.x, h0, p0.z), new Vector3(p1.x, h1, p1.z), new Vector3(p2.x, h1, p2.z), new Vector3(p3.x, h0, p3.z), Vector3.up);
                if (heave > 0.008f && m != "dirt" && m != "weeds")
                {
                    // The raised edge shows its thickness.
                    Vector3 ea = front ? p1 : p0, eb = front ? p2 : p3;
                    mb.QuadFacing("concrete_old", new Vector3(ea.x, y - 0.05f, ea.z), new Vector3(eb.x, y - 0.05f, eb.z), new Vector3(eb.x, y + heave, eb.z), new Vector3(ea.x, y + heave, ea.z), front ? u : -u);
                }
                d = e + 0.03f + sev * 0.035f;
            }
        }

        /// <summary>
        /// Where nobody mows: knee-high tufts of grass gone straw-coloured, thick along the fences and around
        /// whatever stands in the yard. Lots kept above a third of their upkeep get none.
        /// </summary>
        void LotTufts(LotSpec lot)
        {
            bool wild = lot.Vacant || lot.Upkeep < 0.3f || lot.Use == "rubble_lot";
            if (!wild || lot.Outline == null || lot.Outline.Count < 3) return;
            foreach (var gnd in lot.Ground) if (LossCover(gnd.Mat) > 0f) { DeadGrassField(lot, gnd.Mat); return; }
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            foreach (var q in lot.Outline) { x0 = Mathf.Min(x0, q[0]); x1 = Mathf.Max(x1, q[0]); z0 = Mathf.Min(z0, q[1]); z1 = Mathf.Max(z1, q[1]); }
            var dice = LotDice(x0, z0, 31);
            int n = Mathf.Clamp(Mathf.RoundToInt((x1 - x0) * (z1 - z0) / (lot.Vacant ? 1.2f : 3.5f)), 10, 320);
            var mb = Chunk(_propChunks, new Vector3((x0 + x1) * 0.5f, _curb, (z0 + z1) * 0.5f));
            // Wild growth comes in clumps, only where the mower never reached: against the fences, at the foundations,
            // round a post or whatever stands in the yard, and in the lot's corners; with gaps between, and the open
            // middle left as rough grass (evaluations O and P: one tuft scattered evenly, in rows). Each clump has its
            // own height.
            n = Mathf.RoundToInt(n * 0.6f);
            var clumps = new List<Vector3>();                // x, z, radius
            int nc = Mathf.Max(2, n / 10);
            var lotMid = new Vector2((x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
            for (int k = 0; k < nc; k++)
            {
                float roll = LotF(dice, 0f, 1f);
                Vector2 c;
                if (roll < 0.45f)
                {
                    // Against a fence: a point on a lot line, a step in.
                    int e = (int)LotF(dice, 0f, lot.Outline.Count - 0.001f);
                    var pa = lot.Outline[e]; var pb = lot.Outline[(e + 1) % lot.Outline.Count];
                    c = Vector2.Lerp(new Vector2(pa[0], pa[1]), new Vector2(pb[0], pb[1]), LotF(dice, 0.05f, 0.95f));
                    c += (lotMid - c).normalized * LotF(dice, 0.25f, 0.7f);
                }
                else if (roll < 0.6f)
                {
                    // In a corner of the lot.
                    var pc = lot.Outline[(int)LotF(dice, 0f, lot.Outline.Count - 0.001f)];
                    c = new Vector2(pc[0], pc[1]);
                    c += (lotMid - c).normalized * LotF(dice, 0.6f, 1.2f);
                }
                else if (roll < 0.8f && lot.Buildings.Count > 0)
                {
                    // At the foundation: along a wall of a building, at its foot.
                    var b = lot.Buildings[(int)LotF(dice, 0f, lot.Buildings.Count - 0.001f)];
                    var rot = Quaternion.Euler(0, b.Yaw, 0);
                    int wall = (int)LotF(dice, 0f, 3.999f);
                    float hw = b.Width * 0.5f + 0.35f, dd = b.Depth + 0.35f;
                    var l = wall == 0 ? new Vector3(LotF(dice, -hw, hw), 0, -dd) : wall == 1 ? new Vector3(-hw, 0, LotF(dice, -dd, -1f)) : wall == 2 ? new Vector3(hw, 0, LotF(dice, -dd, -1f)) : new Vector3(LotF(dice, -hw, hw), 0, -dd);
                    var w = rot * l;
                    c = new Vector2(b.X + w.x, b.Z + w.z);
                }
                else if (lot.Items.Count > 0)
                {
                    // Round the base of a post, a shed, a dead car.
                    var it = lot.Items[(int)LotF(dice, 0f, lot.Items.Count - 0.001f)];
                    float reach = Mathf.Max(it.W, it.D) * 0.5f + 0.3f;
                    float ang = LotF(dice, 0f, 6.283f);
                    c = new Vector2(it.X, it.Z) + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * reach;
                }
                else continue;
                clumps.Add(new Vector3(c.x, c.y, LotF(dice, 0.5f, 1.4f)));
            }
            if (clumps.Count == 0) return;
            for (int i = 0; i < n; i++)
            {
                var cl = clumps[i % clumps.Count];
                float ang = LotF(dice, 0f, 6.283f), dist = cl.z * Mathf.Sqrt(LotF(dice, 0f, 1f));
                float x = cl.x + Mathf.Cos(ang) * dist, z = cl.y + Mathf.Sin(ang) * dist;
                float clumpScale = 0.7f + ((i % clumps.Count) * 0.37f % 0.6f);
                if (!InOutline(lot.Outline, x, z) || !InOutline(lot.Outline, x + 0.6f, z) || !InOutline(lot.Outline, x - 0.6f, z) || !InOutline(lot.Outline, x, z + 0.6f) || !InOutline(lot.Outline, x, z - 0.6f)) continue;
                bool clear = true;
                foreach (var b in lot.Buildings)
                {
                    var l = Quaternion.Euler(0, -b.Yaw, 0) * new Vector3(x - b.X, 0, z - b.Z);
                    // Never in the building or on its front steps; right up against its foundation is where they grow.
                    if (Mathf.Abs(l.x) < b.Width * 0.5f + 0.12f && l.z < (Mathf.Abs(l.x) < 1.6f ? 1.6f : 0.12f) && l.z > -b.Depth - 0.12f) { clear = false; break; }
                }
                if (!clear || OnBackRoute(new Vector2(x, z), 1.4f)) continue;
                foreach (var it in lot.Items)
                    if (Mathf.Abs(x - it.X) < Mathf.Max(it.W, it.D) * 0.5f + 0.1f && Mathf.Abs(z - it.Z) < Mathf.Max(it.W, it.D) * 0.5f + 0.1f) { clear = false; break; }
                if (!clear) continue;
                float top;
                float y = _terraceTop.TryGetValue(lot, out top) && InTris(lot.Terrace.Tris, x, z) ? top : _curb - 0.03f + TownTerrain.Height(new Vector3(x, 0, z));
                var c = new Vector3(x, y - 0.03f, z);
                float tall = LotF(dice, 0.35f, 0.85f) * clumpScale, rad = LotF(dice, 0.18f, 0.4f) * Mathf.Sqrt(clumpScale);
                Tuft(mb, c, tall, rad, dice);
            }
        }

        /// <summary>
        /// A lost house's lot gone back to field (shortfall evaluations S and T: the emptied lots read as a mown park): knee-high
        /// dead grass over all of it but the neighbour's mown strip and the walk, thicker at the lot lines and the old
        /// foundation, thin in a few trodden places.
        /// </summary>
        /// <summary>How thick the grass stands on a lost lot's ground, by its loss's cover; 0 for any other ground.</summary>
        static float LossCover(string mat)
        {
            switch (mat)
            {
                case "dead_grass": return 1f;
                case "dead_grass_pale": return 0.9f;
                case "silt_grass": return 0.75f;
                case "hay": return 1.1f;
                case "dead_grass_thin": return 0.4f;
                case "burnt_grass": return 0.5f;
                default: return 0f;
            }
        }

        /// <summary>
        /// A lost house's lot gone back to field (shortfall evaluations S to V): knee-high dead grass in clumps with bare
        /// patches between (never a grid of tufts), thicker at the lot lines and the old foundation, its own thickness for
        /// what took the house (thin on the graded teardowns, sparse and short on the burnt ground, even hay on the lots
        /// never sold), kept short near the steps so the evidence stands over it, and clear of the neighbour's mown strip.
        /// </summary>
        void DeadGrassField(LotSpec lot, string cover)
        {
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            foreach (var q in lot.Outline) { x0 = Mathf.Min(x0, q[0]); x1 = Mathf.Max(x1, q[0]); z0 = Mathf.Min(z0, q[1]); z1 = Mathf.Max(z1, q[1]); }
            var dice = LotDice(x0, z0, 37);
            var mb = Chunk(_propChunks, new Vector3((x0 + x1) * 0.5f, _curb, (z0 + z1) * 0.5f));
            float thick = LossCover(cover), seedX = LotF(dice, 0f, 100f), seedZ = LotF(dice, 0f, 100f);
            bool hay = cover == "hay";
            var steps = new List<Vector2>();
            foreach (var it in lot.Items) if (it.Kind == "front_steps" || it.Kind == "mailbox_post" || it.Kind == "sign_stake" || it.Kind == "chimney_stack") steps.Add(new Vector2(it.X, it.Z));
            int n = Mathf.RoundToInt((x1 - x0) * (z1 - z0) * 1.1f * thick);
            for (int k = 0; k < n; k++)
            {
                float px = LotF(dice, x0, x1), pz = LotF(dice, z0, z1);
                // Clumps and bare patches from a slow noise over the lot; the hay on the never-sold lots stands even.
                float clump = Mathf.PerlinNoise(seedX + px * 0.16f, seedZ + pz * 0.16f);
                if (!hay && LotF(dice, 0f, 1f) > Mathf.Clamp01((clump - 0.28f) * 2.2f)) continue;
                if (!InOutline(lot.Outline, px, pz)) continue;
                bool skip = false;
                foreach (var gnd in lot.Ground)
                    if ((gnd.Mat == "lawn" || gnd.Mat == "concrete_old" || gnd.Mat == "concrete" || gnd.Mat == "gravel_grey") && gnd.Tris != null && InTris(gnd.Tris, px, pz)) { skip = true; break; }
                if (skip || OnBackRoute(new Vector2(px, pz), 1.2f)) continue;
                foreach (var it in lot.Items)
                {
                    if (it.Kind == "goldenrod" || it.Kind == "survey_stake") continue;
                    float reach = it.Kind == "cellar_hole" || it.Kind == "charred_timbers" ? -0.3f : 0.15f;
                    if (Mathf.Abs(px - it.X) < Mathf.Max(it.W, it.D) * 0.5f + reach && Mathf.Abs(pz - it.Z) < Mathf.Max(it.W, it.D) * 0.5f + reach) { skip = true; break; }
                }
                if (skip) continue;
                float near = 99f;
                foreach (var s in steps) near = Mathf.Min(near, (s - new Vector2(px, pz)).magnitude);
                float tall = hay ? LotF(dice, 0.35f, 0.5f) : LotF(dice, 0.3f, 0.75f) * (0.6f + clump * 0.6f);
                if (cover == "burnt_grass") tall *= 0.6f;
                if (near < 3.5f) tall *= Mathf.Lerp(0.35f, 1f, near / 3.5f);          // short by the evidence, so it stands over the grass
                float y = _curb - 0.03f + TownTerrain.Height(new Vector3(px, 0, pz));
                Tuft(mb, new Vector3(px, y - 0.03f, pz), tall, LotF(dice, 0.22f, 0.4f), dice);
            }
        }

        static bool InOutline(List<float[]> poly, float x, float z)
        {
            bool inside = false;
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            {
                float xi = poly[i][0], zi = poly[i][1], xj = poly[j][0], zj = poly[j][1];
                if ((zi > z) != (zj > z) && x < (xj - xi) * (z - zi) / (zj - zi) + xi) inside = !inside;
            }
            return inside;
        }

        /// <summary>Yard things the street already has a piece for.</summary>
        static readonly Dictionary<string, string> LotProps = new Dictionary<string, string>
        {
            { "parked_car", "car" }, { "pickup", "car" }, { "towed_car", "car" }, { "cruiser", "car" }, { "dumpster", "dumpster" }, { "bench", "bench" },
            { "garden_bench", "bench" }, { "picnic_table", "picnic_table" }, { "tyres", "tyre_stack" }, { "tyre_stack", "tyre_stack" }, { "oil_drums", "oil_drum" },
            { "crates", "crates" }, { "hydrant", "hydrant" }, { "mailbox", "mailbox" },
        };

        static readonly HashSet<string> Movable = new HashSet<string> { "bins", "dumpster", "trash_bags", "oil_drums", "tyres", "tyre_stack", "pallets", "crates", "burn_barrel", "plastic_chairs" };

        void LotItem(LotSpec lot, LotItemSpec it)
        {
            // Bins and the like are never left standing in front of a back door or on its path to the alley.
            if (Movable.Contains(it.Kind) && OnBackRoute(new Vector2(it.X, it.Z), 1.7f)) return;
            if (_lotsOffRoad && OnRoad(new Vector2(it.X, it.Z))) { _leftOffRoad++; return; }       // nothing of a yard's in the road
            var pos = new Vector3(it.X, _curb - 0.03f, it.Z);
            string prop;
            // Vehicles with a model of their own in the kit (Tools/Town/props: the asset pipeline's backhoe, tow truck, box
            // truck, cruiser, camper, utility trailer and boat on its trailer; the pickup is car_3; the school bus is the
            // bus): placed as the street's cars are, and set on their wheels after (SettleVehicles). The code-built ones in
            // YardThings stay only for when no model is listed.
            if (it.Kind == "car_on_blocks" && _kit != null && _kit.Piece("car_blocks") != null)
            {
                // The rusted car model with its wheels gone, up on cinder blocks: a stack under each corner from the ground
                // there to the sills, so on a slope the stacks differ and the car stays level (evaluations Q and R: two boxes
                // on a 20-degree ramp).
                var rb = LotDice(it.X, it.Z, 3);
                float yawB = it.Yaw - 90f + (rb.NextDouble() < 0.5 ? 180f : 0f);
                var rotB = Quaternion.Euler(0, yawB, 0);
                var corners = new[] { new Vector3(1.35f, 0, 0.62f), new Vector3(1.35f, 0, -0.62f), new Vector3(-1.35f, 0, 0.62f), new Vector3(-1.35f, 0, -0.62f) };
                float topB = float.MinValue;
                var g = new float[4];
                for (int i = 0; i < 4; i++) { var w = pos + rotB * corners[i]; g[i] = GroundUnder(w, null, _l.Lots); topB = Mathf.Max(topB, g[i]); }
                float sill = topB + 0.42f;
                var keepRng = _rng; _rng = rb;
                try
                {
                    var car = Prop("car_blocks", new Vector3(it.X, 0f, it.Z), yawB, null, true);
                    if (car != null) car.transform.localPosition = new Vector3(it.X, sill - 0.03f, it.Z);      // its sills on the blocks
                }
                finally { _rng = keepRng; }
                var mbB = Chunk(_propChunks, pos);
                for (int i = 0; i < 4; i++)
                {
                    var w = pos + rotB * corners[i];
                    for (float y = g[i]; y < sill - 0.02f; y += 0.2f)
                    {
                        float yt = Mathf.Min(y + 0.2f, sill);
                        mbB.Box(((int)(y * 5f) + i) % 3 == 0 ? "block_sooty" : "block_grey", new Vector3(w.x - 0.2f, y, w.z - 0.1f), new Vector3(w.x + 0.2f, yt, w.z + 0.1f));      // old grey block, one stained
                    }
                }
                mbB.Prism("tyre", new Vector3(pos.x, g[0], pos.z) + rotB * new Vector3(0.4f, 0, 1.4f), 0.33f, 0.2f, 8);
                return;
            }
            string model = KitVehicle(it);
            if (model != null)
            {
                var rv = LotDice(it.X, it.Z, 3);
                float yawV = it.Yaw - 90f + (model == "camper" || model == "utility_trailer" || model == "boat_trailer" || model == "motorcycle" ? 0f : rv.NextDouble() < 0.5 ? 180f : 0f);
                var keepRng = _rng; _rng = rv;
                try
                {
                    _forcePrefab = model == "pickup" ? (_kit.Piece(new[] { "car_3", "car_13", "car_23" }[Mathf.Abs(Mathf.RoundToInt(it.X * 3.1f + it.Z * 1.7f)) % 3]) ?? KitPrefabNamed("car_3")) : model == "school_bus" ? (_kit.Piece("school_bus") ?? _kit.Piece("bus")) : null;
                    Prop(model == "school_bus" ? "school_bus" : model, pos, yawV, null, true);
                }
                finally { _forcePrefab = null; _rng = keepRng; }
                return;
            }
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
            float top;
            if (_terraceTop.TryGetValue(lot, out top) && InTris(lot.Terrace.Tris, it.X, it.Z)) pos.y = top;
            else pos.y += TownTerrain.Height(pos);
            // Things on wheels built here stand on the lot's pad or drive, not in it.
            if (it.Kind == "camper" || it.Kind == "trailer" || it.Kind == "boat_on_trailer" || it.Kind == "box_truck" || it.Kind == "tow_truck" || it.Kind == "backhoe" || it.Kind == "car_on_blocks" || it.Kind == "bus")
                pos.y = Mathf.Max(pos.y, GroundUnder(pos, null, _l.Lots));
            float skew = it.Kind == "garage" || it.Kind == "shed" || it.Kind == "carriage_house" ? (float)(LotDice(it.X, it.Z, 9).NextDouble() - 0.5) * 5f : 0f;   // nobody squared them to the lot
            if (it.Kind == "trailer")
            {
                // Dead trailers were dropped where there was room, one at a time, years apart: never a row. Where the data
                // has more than four on a lot, some have since been hauled off; the rest stand turned and staggered.
                var td = LotDice(it.X, it.Z, 13);
                int n = 0;
                foreach (var o in lot.Items) if (o.Kind == "trailer") n++;
                if (n > 4 && td.NextDouble() < (n - 4f) / n + 0.1f) return;
                skew = (float)(td.NextDouble() - 0.5) * 36f;
                pos += Quaternion.Euler(0, it.Yaw, 0) * new Vector3(0, 0, (float)(td.NextDouble() - 0.5) * 4f);
            }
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
            if (it.Kind == "ghost_stair_wall" && size.y > 5f)
            {
                // A faded painted sign high on the party wall, both faces: the drugstore's name the fire uncovered.
                var ink = new Color(0.78f, 0.74f, 0.62f);
                Sign(go.transform, new SignLabel { Text = "REXALL DRUGS", Position = new Vector3(0.2f, size.y - 1.6f, 0), Height = 0.9f, MaxWidth = it.D * 0.8f, Color = ink, Yaw = 90f });
                Sign(go.transform, new SignLabel { Text = "REXALL DRUGS", Position = new Vector3(-0.2f, size.y - 1.6f, 0), Height = 0.9f, MaxWidth = it.D * 0.8f, Color = ink, Yaw = -90f });
            }
            if (it.Kind == "sign_stake" && !string.IsNullOrEmpty(it.What))
            {
                // Lettered by hand on both faces, in house paint.
                var ink = LotDice(it.X, it.Z, 17).NextDouble() < 0.5 ? new Color(0.45f, 0.08f, 0.06f) : new Color(0.08f, 0.08f, 0.09f);
                var lines = it.What.Split('|');
                for (int i = 0; i < lines.Length; i++)
                {
                    float y = 1.075f + (lines.Length - 1) * 0.12f - i * 0.24f, hgt = i == 0 ? 0.2f : 0.15f;
                    Sign(go.transform, new SignLabel { Text = lines[i], Position = new Vector3(0, y, 0.016f), Height = hgt, MaxWidth = 0.8f, Color = ink, Yaw = 0f });
                    Sign(go.transform, new SignLabel { Text = lines[i], Position = new Vector3(0, y, -0.016f), Height = hgt, MaxWidth = 0.8f, Color = ink, Yaw = 180f });
                }
            }
        }

        /// <summary>The kit model a yard vehicle is drawn with, or null to build it in code.</summary>
        string KitVehicle(LotItemSpec it)
        {
            if (_kit == null) return null;
            switch (it.Kind)
            {
                case "pickup": return KitPrefabNamed("car_3") != null ? "pickup" : null;
                case "bus": return _kit.Piece("bus") != null ? "school_bus" : null;
                case "cruiser": case "tow_truck": case "box_truck": case "backhoe": case "camper":
                    return _kit.Piece(it.Kind) != null ? it.Kind : null;
                case "boat_on_trailer": return _kit.Piece("boat_trailer") != null ? "boat_trailer" : null;
                case "motorcycle": return _kit.Piece("motorcycle") != null ? "motorcycle" : null;
                case "trailer":
                    // The dead house trailers stay as built (they are boxes); the freight boxes and flatbeds become the utility trailer.
                    return _kit.Piece("utility_trailer") != null && LotDice(it.X, it.Z, 5).NextDouble() >= 0.62 ? "utility_trailer" : null;
            }
            return null;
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
            // Seeds from nearby places start System.Random off alike, so the yard trees of a block grew one shape (evaluation
            // S: one tree repeated through the east Flats): the seed is stirred first.
            var r = t.Woods ? LotDice(t.X, t.Z, 9) : MixedDice(t.X, t.Z, 9);
            if (t.Woods) { WoodsTree(t, pos, r); return; }
            var mb = Chunk(_propChunks, pos);
            // Nothing grows quite plumb: a degree or few off, more where the data says it leans over an alley.
            float lean = t.Lean > 0f ? t.Lean : LotF(LotDice(t.X, t.Z, 21), 0f, 5f), toward = t.Lean > 0f ? t.LeanTo : LotF(LotDice(t.X, t.Z, 22), 0f, 360f);
            var tilt = Quaternion.AngleAxis(lean, Quaternion.Euler(0, toward, 0) * Vector3.right);
            mb.Matrix = Matrix4x4.TRS(pos, tilt * Quaternion.Euler(0, LotF(r, 0, 360f), 0), Vector3.one);
            float trunk = LotTrees.Build(mb, t.Kind, t.Size, r, t.Age);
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
