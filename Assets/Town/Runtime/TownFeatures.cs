using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The plan's named places outside the blocks, built from their features as the plan writes them (shortfall evaluations
    /// W and X: 39 of 103 features were never built). Each feature of each area in Docs/Town/harlan_mills.json comes
    /// through the lots file's area_features, with its kind, its outline, points or spot, and its "what"; it is built
    /// from that: a building on its outline, a pad as ground, a pile, a wall, a bench, a gate. Features another builder
    /// already makes (the schoolyard, the closed mill's gate square and car park, Tyler's back lot) are counted, not built
    /// twice. Every feature built is recorded, and Verify fails for any that is not.
    /// </summary>
    public sealed partial class TownGenerator
    {
        /// <summary>The plan features built in the last run, by id.</summary>
        public static readonly HashSet<string> LastFeaturesBuilt = new HashSet<string>();

        /// <summary>Features another builder makes, and which builder: counted as built when that builder ran.</summary>
        static readonly Dictionary<string, string> FeaturesElsewhere = new Dictionary<string, string>
        {
            { "school_court", "schoolyard" }, { "school_hoop", "schoolyard" }, { "four_square", "schoolyard" }, { "us_map", "schoolyard" },
            { "school_dumpster", "schoolyard" }, { "school_fence", "schoolyard" }, { "tetherball", "schoolyard" }, { "bus_bay", "schoolyard" },
            { "school_bench", "schoolyard" }, { "portable", "schoolyard" },
            { "gate_square", "mill_dress" }, { "mill_lot", "mill_dress" }, { "chip_pad", "mill_dress" }, { "mill_siding", "mill_dress" }, { "mill_fence", "mill_dress" },
            { "dead_corolla", "back_lot" }, { "back_lot_bins", "back_lot" },
        };

        readonly HashSet<string> _builtBy = new HashSet<string>();

        bool PlanHasFeatures(string area)
        {
            if (_l.Lots == null || _l.Lots.AreaFeatures == null) return false;
            foreach (var f in _l.Lots.AreaFeatures) if (f.Area == area) return true;
            return false;
        }

        void FeaturesBuild()
        {
            LastFeaturesBuilt.Clear();
            if (_l.Lots == null || _l.Lots.AreaFeatures == null || _measure) return;
            FeaturePalette();
            foreach (var f in _l.Lots.AreaFeatures)
            {
                string by;
                if (FeaturesElsewhere.TryGetValue(f.Id ?? "", out by))
                {
                    if (_builtBy.Contains(by)) LastFeaturesBuilt.Add(f.Id);
                    continue;
                }
                bool ok;
                try { ok = Feature(f); }
                catch (System.Exception e) { Debug.LogWarning("Town: feature " + f.Id + " not built: " + e.Message); ok = false; }
                if (ok) LastFeaturesBuilt.Add(f.Id);
            }
        }

        static void FeaturePalette()
        {
            TownPalette.Define("brick_yellow", "brick", 2.4f, 0.70f, 0.62f, 0.42f);
            TownPalette.Define("boards_grey", "wood", 1.4f, 0.50f, 0.48f, 0.44f);
            TownPalette.Define("boards_barn", "wood", 1.4f, 0.46f, 0.30f, 0.25f);
            TownPalette.Define("slate", "shingle", 1.2f, 0.30f, 0.31f, 0.33f);
            TownPalette.Define("slate_light", "shingle", 1.2f, 0.50f, 0.51f, 0.52f);
            TownPalette.Define("tin_roof", "corrugated", 1.5f, 0.45f, 0.40f, 0.36f);
            TownPalette.Define("granite", "slab", 1.5f, 0.52f, 0.52f, 0.51f);
            TownPalette.Define("bronze", "metal", 2f, 0.34f, 0.36f, 0.28f);
            TownPalette.Define("dirt_dry", "dirt", 3f, 0.40f, 0.36f, 0.31f);
            TownPalette.Define("plantain", "grass", 3f, 0.42f, 0.44f, 0.33f);
            TownPalette.Define("steel_plate", "metal", 2f, 0.33f, 0.28f, 0.24f);
            TownPalette.Define("corduroy", "plain", 2f, 0.36f, 0.27f, 0.19f);
            TownPalette.Define("spray_red", "plain", 2f, 0.62f, 0.18f, 0.16f);
            TownPalette.Define("spray_blue", "plain", 2f, 0.20f, 0.28f, 0.52f);
            TownPalette.Define("spray_black", "plain", 2f, 0.12f, 0.12f, 0.13f);
            TownPalette.Define("spray_white", "plain", 2f, 0.78f, 0.78f, 0.76f);
            TownPalette.Define("log_grey", "bark", 1.5f, 0.50f, 0.48f, 0.44f);
            TownPalette.Define("bark_heap", "dirt", 2f, 0.33f, 0.26f, 0.20f);
            TownPalette.Define("char", "plain", 2f, 0.11f, 0.10f, 0.10f);
            TownPalette.Define("coal", "gravel", 1.2f, 0.14f, 0.14f, 0.15f);
            TownPalette.Define("sign_black", "plain", 2f, 0.12f, 0.12f, 0.12f);
            TownPalette.Define("fireweed", "grass", 2f, 0.45f, 0.32f, 0.27f);
            TownPalette.Define("hay_wagon", "wood", 1.4f, 0.42f, 0.33f, 0.24f);
        }

        // ---- Geometry helpers ----

        List<Vector2> FPoly(List<float[]> pts)
        {
            var l = new List<Vector2>();
            if (pts != null) foreach (var p in pts) l.Add(new Vector2(p[0], p[1]));
            return l;
        }

        float FGround(float x, float z) { return _curb - 0.03f + TownTerrain.Height(x, z); }

        float FLow(List<Vector2> poly)
        {
            float lo = float.MaxValue;
            foreach (var p in poly) lo = Mathf.Min(lo, FGround(p.x, p.y));
            return lo;
        }

        static Vector2 FCentre(List<Vector2> poly)
        {
            var c = Vector2.zero;
            foreach (var p in poly) c += p;
            return poly.Count > 0 ? c / poly.Count : c;
        }

        /// <summary>Walls round an outline from y0 to y1, both faces; windows (dark, or boarded) along the long ones.</summary>
        void FWalls(MeshBuilder mb, List<Vector2> poly, float y0, float y1, string mat, string windows, float storey, System.Random r, float jagged = 0f)
        {
            var c = FCentre(poly);
            for (int i = 0; i < poly.Count; i++)
            {
                Vector2 a = poly[i], b = poly[(i + 1) % poly.Count];
                float len = (b - a).magnitude;
                if (len < 0.1f) continue;
                var n2 = new Vector2(b.y - a.y, a.x - b.x).normalized;
                if (Vector2.Dot(n2, (a + b) * 0.5f - c) < 0) n2 = -n2;
                var n = new Vector3(n2.x, 0, n2.y);
                if (jagged > 0f)
                {
                    // A broken wall: in pieces of its own height.
                    int k = Mathf.Max(1, Mathf.RoundToInt(len / 2.5f));
                    for (int j = 0; j < k; j++)
                    {
                        Vector2 p = Vector2.Lerp(a, b, j / (float)k), q = Vector2.Lerp(a, b, (j + 1) / (float)k);
                        float top = y1 - (float)r.NextDouble() * jagged;
                        mb.QuadFacing(mat, new Vector3(p.x, y0, p.y), new Vector3(q.x, y0, q.y), new Vector3(q.x, top, q.y), new Vector3(p.x, top, p.y), n);
                        mb.QuadFacing(mat, new Vector3(q.x, y0, q.y), new Vector3(p.x, y0, p.y), new Vector3(p.x, top, p.y), new Vector3(q.x, top, q.y), -n);
                    }
                }
                else
                {
                    mb.QuadFacing(mat, new Vector3(a.x, y0, a.y), new Vector3(b.x, y0, b.y), new Vector3(b.x, y1, b.y), new Vector3(a.x, y1, a.y), n);
                    mb.QuadFacing(mat, new Vector3(b.x, y0, b.y), new Vector3(a.x, y0, a.y), new Vector3(a.x, y1, a.y), new Vector3(b.x, y1, b.y), -n);
                }
                if (windows == null || len < 3f) continue;
                // Window rows, one a storey, every 3.5 m, a hand proud of the wall.
                var d2 = (b - a) / len;
                float ground = Mathf.Max(y0, Mathf.Min(FGround(a.x, a.y), FGround(b.x, b.y)));
                for (float s = ground + 1.0f; s + 1.6f < y1 - 0.3f; s += storey)
                    for (float u = 1.6f; u < len - 1.2f; u += 3.5f)
                    {
                        var p = a + d2 * u; var q = a + d2 * (u + 1.3f);
                        var off = n2 * 0.03f;
                        string m = windows == "boarded" ? (r.NextDouble() < 0.7 ? "plywood_old" : "glass_dark") : windows == "broken" ? (r.NextDouble() < 0.5 ? "glass_dark" : "char") : "glass_dark";
                        mb.QuadFacing(m, new Vector3(p.x + off.x, s, p.y + off.y), new Vector3(q.x + off.x, s, q.y + off.y), new Vector3(q.x + off.x, s + 1.6f, q.y + off.y), new Vector3(p.x + off.x, s + 1.6f, p.y + off.y), n);
                    }
            }
        }

        /// <summary>A roof over an outline: a gable along the long side for four corners, a flat lid otherwise; sag pulls
        /// the ridge down in the middle, half drops one side of it.</summary>
        void FRoof(MeshBuilder mb, List<Vector2> poly, float eave, float rise, string mat, float sag = 0f, bool half = false)
        {
            if (poly.Count != 4 || rise <= 0.01f)
            {
                var c = FCentre(poly);
                for (int i = 0; i < poly.Count; i++)
                {
                    Vector2 a = poly[i], b = poly[(i + 1) % poly.Count];
                    mb.TriFacing(mat, new Vector3(c.x, eave, c.y), new Vector3(a.x, eave, a.y), new Vector3(b.x, eave, b.y), Vector3.up);
                    mb.TriFacing(mat, new Vector3(c.x, eave - 0.05f, c.y), new Vector3(b.x, eave - 0.05f, b.y), new Vector3(a.x, eave - 0.05f, a.y), Vector3.down);
                }
                return;
            }
            Vector2 A = poly[0], B = poly[1], C = poly[2], D = poly[3];
            if ((B - A).magnitude < (C - B).magnitude) { var t = A; A = B; B = C; C = D; D = t; }
            // Ridge from the middle of AD to the middle of BC; the long sides AB and DC carry the slopes.
            Vector2 r1 = (A + D) * 0.5f, r2 = (B + C) * 0.5f;
            int seg = 6;
            for (int k = 0; k < seg; k++)
            {
                float t0 = k / (float)seg, t1 = (k + 1) / (float)seg;
                float h0 = eave + rise - sag * Mathf.Sin(t0 * Mathf.PI), h1 = eave + rise - sag * Mathf.Sin(t1 * Mathf.PI);
                Vector2 ra = Vector2.Lerp(r1, r2, t0), rb = Vector2.Lerp(r1, r2, t1);
                Vector2 ea = Vector2.Lerp(A, B, t0), eb = Vector2.Lerp(A, B, t1);
                Vector2 fa = Vector2.Lerp(D, C, t0), fb = Vector2.Lerp(D, C, t1);
                var up1 = Vector3.Cross(new Vector3(eb.x - ea.x, 0, eb.y - ea.y), new Vector3(ra.x - ea.x, h0 - eave, ra.y - ea.y));
                if (up1.y < 0) up1 = -up1;
                mb.QuadFacing(mat, new Vector3(ea.x, eave, ea.y), new Vector3(eb.x, eave, eb.y), new Vector3(rb.x, h1, rb.y), new Vector3(ra.x, h0, ra.y), up1);
                mb.QuadFacing(mat, new Vector3(ea.x, eave - 0.05f, ea.y), new Vector3(eb.x, eave - 0.05f, eb.y), new Vector3(rb.x, h1 - 0.05f, rb.y), new Vector3(ra.x, h0 - 0.05f, ra.y), -up1);
                if (half && k >= seg / 2) continue;                 // that side's roof half down: the rafters show
                var up2 = Vector3.Cross(new Vector3(ra.x - fa.x, h0 - eave, ra.y - fa.y), new Vector3(fb.x - fa.x, 0, fb.y - fa.y));
                if (up2.y < 0) up2 = -up2;
                mb.QuadFacing(mat, new Vector3(fa.x, eave, fa.y), new Vector3(fb.x, eave, fb.y), new Vector3(rb.x, h1, rb.y), new Vector3(ra.x, h0, ra.y), up2);
                mb.QuadFacing(mat, new Vector3(fa.x, eave - 0.05f, fa.y), new Vector3(fb.x, eave - 0.05f, fb.y), new Vector3(rb.x, h1 - 0.05f, rb.y), new Vector3(ra.x, h0 - 0.05f, ra.y), -up2);
            }
            if (half)
                for (int k = seg / 2; k < seg; k++)
                {
                    // Rafters standing bare where the boards fell in.
                    float t0 = (k + 0.5f) / seg;
                    var ra = Vector2.Lerp(r1, r2, t0); var fa = Vector2.Lerp(D, C, t0);
                    mb.Beam("wood_dark", new Vector3(fa.x, eave, fa.y), new Vector3(ra.x, eave + rise - sag * Mathf.Sin(t0 * Mathf.PI), ra.y), 0.12f);
                }
            // Gable ends.
            foreach (var (e0, e1, rr) in new[] { (A, D, r1), (B, C, r2) })
            {
                var nn = new Vector3(rr.x - FCentre(poly).x, 0, rr.y - FCentre(poly).y).normalized;
                mb.TriFacing(mat == "tin_roof" ? "boards_grey" : mat == "slate" ? "boards_barn" : "brick_red", new Vector3(e0.x, eave, e0.y), new Vector3(e1.x, eave, e1.y), new Vector3(rr.x, eave + rise, rr.y), nn);
                mb.TriFacing(mat == "tin_roof" ? "boards_grey" : mat == "slate" ? "boards_barn" : "brick_red", new Vector3(e1.x, eave, e1.y), new Vector3(e0.x, eave, e0.y), new Vector3(rr.x, eave + rise, rr.y), -nn);
            }
        }

        void FSolid(List<Vector2> poly, float y0, float h)
        {
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            foreach (var p in poly) { x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.y); z1 = Mathf.Max(z1, p.y); }
            var go = new GameObject("feature_solid");
            go.transform.SetParent(_props, false);
            go.transform.localPosition = new Vector3((x0 + x1) * 0.5f, y0, (z0 + z1) * 0.5f);
            var box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0, h * 0.5f, 0);
            box.size = new Vector3(Mathf.Max(0.3f, x1 - x0 - 0.4f), h, Mathf.Max(0.3f, z1 - z0 - 0.4f));
        }

        void FSign(Vector3 at, float yaw, string text, float height, float width, Color ink)
        {
            var go = new GameObject("feature_sign");
            go.transform.SetParent(_props, false);
            go.transform.localPosition = at;
            go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            Sign(go.transform, new SignLabel { Text = text, Position = Vector3.zero, Height = height, MaxWidth = width, Color = ink, Yaw = 0f });
        }

        void FCover(List<Vector2> poly, string mat, float lift = 0.035f)
        {
            if (poly.Count < 3) return;
            var c = FCentre(poly);
            for (int i = 0; i < poly.Count; i++)
                GroundTriLift(mat, c, poly[i], poly[(i + 1) % poly.Count], lift, 0);
        }

        void GroundTriLift(string mat, Vector2 a, Vector2 b, Vector2 c, float lift, int depth)
        {
            float l = Mathf.Max((a - b).sqrMagnitude, Mathf.Max((b - c).sqrMagnitude, (c - a).sqrMagnitude));
            if (l > 9f && depth < 9)
            {
                Vector2 ab = (a + b) * 0.5f, bc = (b + c) * 0.5f, ca = (c + a) * 0.5f;
                GroundTriLift(mat, a, ab, ca, lift, depth + 1); GroundTriLift(mat, ab, b, bc, lift, depth + 1); GroundTriLift(mat, ca, bc, c, lift, depth + 1); GroundTriLift(mat, ab, bc, ca, lift, depth + 1);
                return;
            }
            System.Func<Vector2, Vector3> P = q => new Vector3(q.x, FGround(q.x, q.y) + lift, q.y);
            _cover.TriFacing(mat, P(a), P(b), P(c), Vector3.up);
        }

        bool FYard(string kind, Vector2 at, float yaw, float w, float d, System.Random r, float h = 0f, string state = null)
        {
            var spec = new LotItemSpec { Kind = kind, X = at.x, Z = at.y, W = w, D = d, Yaw = yaw, H = h, State = state };
            var g = new Vector3(at.x, FGround(at.x, at.y), at.y);
            var mb = Chunk(_propChunks, g);
            mb.Matrix = Matrix4x4.TRS(g, Quaternion.Euler(0, yaw, 0), Vector3.one);
            Vector3 size;
            bool ok = YardThings.Build(mb, spec, _alleyLot, r, out size);
            mb.Matrix = Matrix4x4.identity;
            return ok;
        }

        // ---- The features ----

        bool Feature(AreaFeatureSpec f)
        {
            var r = LotDice(f.Id != null ? f.Id.GetHashCode() * 0.001f : 0f, 17f, 211);
            var poly = FPoly(f.Outline);
            var pts = FPoly(f.Points);
            Vector2 at = f.At != null && f.At.Length >= 2 ? new Vector2(f.At[0], f.At[1]) : poly.Count > 0 ? FCentre(poly) : pts.Count > 0 ? pts[0] : Vector2.zero;
            string what = (f.What ?? "").ToLowerInvariant();
            switch (f.Kind)
            {
                case "building": return FBuilding(f, poly, what, r);
                case "pad": case "yard": case "car_park":
                {
                    string mat = what.Contains("dirt") || what.Contains("kickball") ? "dirt_dry" : what.Contains("plantain") ? "plantain" : what.Contains("blacktop") ? "blacktop_worn"
                        : what.Contains("asphalt") ? "asphalt_old" : what.Contains("steel") ? "steel_plate" : what.Contains("mud") ? "puddle_mud" : "concrete_old";
                    FCover(poly, mat, 0.03f);
                    if (f.Id == "park_court")
                    {
                        var c = FCentre(poly);
                        Prop("hoop", new Vector3(c.x - 12f, _curb, c.y), 90f, null, true);
                        Prop("hoop", new Vector3(c.x + 12f, _curb, c.y), 270f, null, true);
                    }
                    if (f.Id == "infield")
                    {
                        // The base paths still show as lines of paler grass.
                        for (int i = 0; i < poly.Count; i++) { var a = poly[i]; var b = poly[(i + 1) % poly.Count]; _cover.QuadFacing("dead_grass_pale", new Vector3(a.x, FGround(a.x, a.y) + 0.045f, a.y), new Vector3(b.x, FGround(b.x, b.y) + 0.045f, b.y), new Vector3(b.x, FGround(b.x, b.y) + 0.045f, b.y + 0.6f), new Vector3(a.x, FGround(a.x, a.y) + 0.045f, a.y + 0.6f), Vector3.up); }
                    }
                    if (f.Id == "weighbridge") foreach (var p in poly) FYard("rubble", (p + FCentre(poly)) * 0.5f, 0, 0.5f, 0.5f, r);
                    if (f.Id == "kraus_yard")
                    {
                        // The farmyard: mud, a diesel tank on its stand, the hay wagon.
                        var c = FCentre(poly);
                        FYard("oil_tank", c + new Vector2(-8f, 3f), 20f, 0.75f, 1.6f, r);
                        var mb = Chunk(_propChunks, new Vector3(c.x, 0, c.y));
                        var g = new Vector3(c.x + 6f, FGround(c.x + 6f, c.y - 2f), c.y - 2f);
                        mb.Box("hay_wagon", g + new Vector3(-1.2f, 0.8f, -2.6f), g + new Vector3(1.2f, 1.0f, 2.6f));
                        mb.Box("straw", g + new Vector3(-1.1f, 1.0f, -2.4f), g + new Vector3(1.1f, 1.9f, 1.2f));
                        foreach (float sx in new[] { -1.1f, 1.1f }) foreach (float sz in new[] { -1.8f, 1.8f }) mb.Prism("tyre", g + new Vector3(sx, 0, sz), 0.42f, 0.2f, 8);
                    }
                    return poly.Count >= 3;
                }
                case "bench":
                {
                    var g = new Vector3(at.x, FGround(at.x, at.y), at.y);
                    var mb = Chunk(_propChunks, g);
                    float yaw = (float)r.NextDouble() * 360f;
                    mb.Matrix = Matrix4x4.TRS(g, Quaternion.Euler(what.Contains("fallen") ? 85f : 0f, yaw, 0), Vector3.one);
                    foreach (float s in new[] { -0.75f, 0.75f }) mb.Box("wood_grey", new Vector3(s - 0.05f, 0, -0.2f), new Vector3(s + 0.05f, 0.45f, 0.2f));
                    if (!what.Contains("no seat"))
                        for (int k = 0; k < 3; k++) { if (what.Contains("slat missing") && k == 1) continue; mb.Box("wood_grey", new Vector3(-0.95f, 0.42f, -0.2f + k * 0.14f), new Vector3(0.95f, 0.46f, -0.1f + k * 0.14f)); }
                    if (what.Contains("rotary") || what.Contains("by the") || what.Contains("facing")) mb.Box("wood_grey", new Vector3(-0.95f, 0.5f, 0.18f), new Vector3(0.95f, 0.85f, 0.22f));
                    mb.Matrix = Matrix4x4.identity;
                    return true;
                }
                case "post":
                {
                    if (f.Id != null && f.Id.Contains("fountain")) { Prop("fountain", new Vector3(at.x, _curb, at.y), 0f, null, true); return true; }
                    if (f.Id != null && f.Id.Contains("flagpole")) return FYard("sign_pole", at, 0f, 0.3f, 0.3f, r) || true;
                    if (f.Id != null && f.Id.Contains("hoop")) return FYard("basketball_hoop", at, 0f, 1.2f, 1.2f, r);
                    if (f.Id != null && f.Id.Contains("dog")) return FYard("dog_chain", at, 0f, 1f, 1f, r);
                    return FYard("sign_pole", at, 0f, 0.3f, 0.3f, r);
                }
                case "pile": return FPile(f, poly, at, what, r);
                case "wall": return FWallLine(f, pts, what, r);
                case "gate": return FGate(f, at, what, r);
                case "bins":
                {
                    if (f.Id == "coal_bins")
                    {
                        // Six bins walled with railway sleepers, two still half full of slack.
                        var c = FCentre(poly);
                        var mb = Chunk(_propChunks, new Vector3(c.x, 0, c.y));
                        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
                        foreach (var p in poly) { x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.y); z1 = Mathf.Max(z1, p.y); }
                        float g = FGround(c.x, c.y);
                        for (int k = 0; k <= 6; k++)
                        {
                            float x = Mathf.Lerp(x0, x1, k / 6f);
                            mb.Box("wood_dark", new Vector3(x - 0.12f, g, z0), new Vector3(x + 0.12f, g + 1.4f - (k % 3) * 0.3f, z1));
                        }
                        mb.Box("wood_dark", new Vector3(x0, g, z1 - 0.25f), new Vector3(x1, g + 1.4f, z1));
                        for (int k = 0; k < 2; k++) { float x = Mathf.Lerp(x0, x1, (k * 3 + 0.5f) / 6f); mb.Prism("coal", new Vector3(x, g, (z0 + z1) * 0.5f), 2.2f, 0.9f, 7, 0.6f); }
                        return true;
                    }
                    for (int k = 0; k < 4; k++) Prop("bin", new Vector3(at.x - 1.5f + k * 1.0f, _curb, at.y), 0f, null, true);
                    return true;
                }
                case "car":
                {
                    var c = FCentre(poly);
                    if (f.Id == "voss_truck")
                    {
                        // A 1958 coal truck on its rims: cab, hood and the coal body, all rust; VOSS on the door.
                        var g = new Vector3(c.x, FGround(c.x, c.y) - 0.25f, c.y);
                        var mb = Chunk(_propChunks, g);
                        mb.Matrix = Matrix4x4.TRS(g, Quaternion.Euler(0, 0, 2f), Vector3.one);
                        mb.Box("rust", new Vector3(-1.1f, 0.6f, 1.3f), new Vector3(1.1f, 2.3f, 2.9f));
                        mb.Box("rust", new Vector3(-0.8f, 0.6f, 2.9f), new Vector3(0.8f, 1.6f, 4.0f));
                        mb.Box("rust", new Vector3(-1.2f, 0.7f, -3.4f), new Vector3(1.2f, 1.9f, 1.2f));
                        mb.Box("glass_dark", new Vector3(-1.0f, 1.7f, 2.9f), new Vector3(1.0f, 2.2f, 2.92f));
                        foreach (float s in new[] { -1.05f, 1.05f }) foreach (float z in new[] { -2.2f, 3.0f }) mb.Prism("metal_dark", new Vector3(s, 0.3f, z), 0.32f, 0.25f, 8);
                        mb.Matrix = Matrix4x4.identity;
                        FSign(g + new Vector3(1.13f, 1.6f, 2.1f), 90f, "VOSS", 0.3f, 1.2f, new Color(0.75f, 0.72f, 0.62f));
                        return true;
                    }
                    Prop("car", new Vector3(c.x, _curb, c.y), 90f, null, true);
                    return true;
                }
                case "rails":
                {
                    if (pts.Count < 2) return false;
                    var mb = Chunk(_propChunks, new Vector3(pts[0].x, 0, pts[0].y));
                    for (int i = 0; i + 1 < pts.Count; i++)
                    {
                        Vector2 a = pts[i], b = pts[i + 1];
                        mb.Beam("rust", new Vector3(a.x, FGround(a.x, a.y) + 0.15f, a.y), new Vector3(b.x, FGround(b.x, b.y) + 0.15f, b.y), 0.09f);
                        for (float u = 0; u < (b - a).magnitude; u += 2f) { var p = Vector2.Lerp(a, b, u / (b - a).magnitude); mb.BoxAt("concrete_old", p.x, FGround(p.x, p.y) - 0.05f, p.y, 0.5f, 0.18f, 0.5f); }
                    }
                    return true;
                }
                case "ruin":
                {
                    // The Voss house's cellar hole with its stone front steps.
                    var c = FCentre(poly);
                    float w = 0, d = 0;
                    foreach (var p in poly) { w = Mathf.Max(w, Mathf.Abs(p.x - c.x) * 2f); d = Mathf.Max(d, Mathf.Abs(p.y - c.y) * 2f); }
                    FYard("cellar_hole", c, 0f, w, d, r, 0f, "brick");
                    FYard("front_steps", c + new Vector2(0, -d * 0.5f - 0.9f), 180f, 1.8f, 1.4f, r, 0.9f, "stone");
                    return true;
                }
                case "tank":
                {
                    // Three rusted liquor tanks.
                    var c = FCentre(poly);
                    var mb = Chunk(_propChunks, new Vector3(c.x, 0, c.y));
                    for (int k = 0; k < 3; k++)
                    {
                        var p = new Vector3(c.x - 4f + k * 4f, FGround(c.x - 4f + k * 4f, c.y), c.y);
                        mb.Prism("rust", p, 1.7f, 6.5f, 10);
                        mb.Prism("metal_dark", p + Vector3.up * 6.5f, 1.75f, 0.5f, 10, 0.3f);
                    }
                    FSolid(poly, FLow(poly), 7f);
                    return true;
                }
                case "siding": case "fence": return false;
            }
            return false;
        }

        bool FBuilding(AreaFeatureSpec f, List<Vector2> poly, string what, System.Random r)
        {
            if (poly.Count < 3) return false;
            string id = f.Id ?? "";
            int storeys = Mathf.Max(1, f.Storeys);
            bool works = id.Contains("hall") || id.Contains("boiler") || id.Contains("finishing") || id.Contains("beater") || id.Contains("machine_shop");
            float storey = works ? 4.5f : 3.0f;
            float y0 = FLow(poly) - 0.6f, g = FLow(poly);
            float h = g + storeys * storey;
            var c = FCentre(poly);
            var mb = Chunk(_facadeChunks, new Vector3(c.x, 0, c.y));
            string wall = what.Contains("yellow brick") ? "brick_yellow" : what.Contains("brick") || works || id.Contains("kraus_house") ? "brick_red"
                : what.Contains("metal") ? "corrugated_grey" : what.Contains("grey boards") || id.Contains("barn") || id.Contains("shed") || id.Contains("scale") ? "boards_grey"
                : what.Contains("single-wide") ? "siding_white" : what.Contains("stone") || id.Contains("headgate") || id.Contains("pump") ? "retaining_stone" : "block_grey";
            string windows = id.StartsWith("kraus_house") ? "dark" : works || id.Contains("office") || id.Contains("gatehouse") || id.Contains("planing") ? "boarded" : null;
            switch (id)
            {
                case "bandstand":
                {
                    // Eight posts and a tin roof; the floor boards soft.
                    var mb2 = Chunk(_propChunks, new Vector3(c.x, 0, c.y));
                    float fl = g + 0.6f;
                    FCover(poly, "wood_grey", 0.6f);
                    for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; var p = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 5.2f; mb2.Beam("trim", new Vector3(p.x, g, p.y), new Vector3(p.x, fl + 2.6f, p.y), 0.09f); }
                    mb2.Prism("concrete_old", new Vector3(c.x, g - 0.2f, c.y), 5.6f, 0.8f, 8);
                    mb2.Prism("tin_roof", new Vector3(c.x, fl + 2.6f, c.y), 6.0f, 1.6f, 8, 0.3f);
                    FSolid(new List<Vector2> { c + new Vector2(-0.3f, -0.3f), c + new Vector2(0.3f, 0.3f) }, g, 3f);
                    return true;
                }
                case "war_memorial":
                {
                    // A granite block on a step, four bronze plates, one newer than the others.
                    var mb2 = Chunk(_propChunks, new Vector3(c.x, 0, c.y));
                    mb2.Box("granite", new Vector3(c.x - 1.8f, g, c.y - 1.4f), new Vector3(c.x + 1.8f, g + 0.3f, c.y + 1.4f));
                    mb2.Box("granite", new Vector3(c.x - 1.0f, g + 0.3f, c.y - 0.8f), new Vector3(c.x + 1.0f, g + 2.4f, c.y + 0.8f));
                    mb2.Box("granite", new Vector3(c.x - 1.15f, g + 2.4f, c.y - 0.95f), new Vector3(c.x + 1.15f, g + 2.6f, c.y + 0.95f));
                    foreach (var (dx, dz) in new[] { (0f, -0.81f), (0f, 0.81f), (-1.01f, 0f), (1.01f, 0f) })
                        mb2.Box(dz == -0.81f ? "brass" : "bronze", new Vector3(c.x + dx - (dx == 0 ? 0.6f : 0.01f), g + 0.9f, c.y + dz - (dz == 0 ? 0.5f : 0.01f)), new Vector3(c.x + dx + (dx == 0 ? 0.6f : 0.01f), g + 1.9f, c.y + dz + (dz == 0 ? 0.5f : 0.01f)));
                    FSolid(poly, g, 2.6f);
                    return true;
                }
                case "bypass_pier_1": case "bypass_pier_2":
                {
                    // The deck's piers: concrete to the underside; pier 1 sprayed to head height.
                    FWalls(mb, poly, y0, g + 7.5f, "retaining_concrete", null, 3f, r);
                    if (id == "bypass_pier_1")
                    {
                        string[] cols = { "spray_red", "spray_blue", "spray_black", "spray_white" };
                        for (int i = 0; i < poly.Count; i++)
                        {
                            Vector2 a = poly[i], b = poly[(i + 1) % poly.Count];
                            var n2 = new Vector2(b.y - a.y, a.x - b.x).normalized; if (Vector2.Dot(n2, (a + b) * 0.5f - c) < 0) n2 = -n2;
                            for (int k = 0; k < 6; k++)
                            {
                                float u0 = (float)r.NextDouble() * 0.7f, u1 = u0 + 0.15f + (float)r.NextDouble() * 0.25f, v0 = g + 0.3f + (float)r.NextDouble() * 1.2f, v1 = v0 + 0.2f + (float)r.NextDouble() * 0.5f;
                                Vector2 p = Vector2.Lerp(a, b, u0) + n2 * 0.02f, q = Vector2.Lerp(a, b, Mathf.Min(1f, u1)) + n2 * 0.02f;
                                mb.QuadFacing(cols[k % 4], new Vector3(p.x, v0, p.y), new Vector3(q.x, v0, q.y), new Vector3(q.x, v1, q.y), new Vector3(p.x, v1, p.y), new Vector3(n2.x, 0, n2.y));
                            }
                        }
                        FSign(new Vector3(c.x + 1.3f, g + 1.6f, c.y), 90f, "RIP DANNY", 0.35f, 2.2f, new Color(0.85f, 0.85f, 0.82f));
                    }
                    FSolid(poly, g, 7.5f);
                    return true;
                }
                case "lumber_shed":
                {
                    // The open lumber shed: posts down both sides, a roof sagging in the middle, its blank back wall on
                    // Garrow Street (the east side) with VOSS painted on it. The wall hides the cut across the yard.
                    float x1 = float.MinValue; foreach (var p in poly) x1 = Mathf.Max(x1, p.x);
                    var back = new List<Vector2>();
                    foreach (var p in poly) if (Mathf.Abs(p.x - x1) < 0.5f) back.Add(p);
                    // The back wall stands a full storey over Garrow Street, which runs higher than the yard.
                    float eave = Mathf.Max(g + 5.5f, FGround(x1 + 3f, c.y) + 4.8f);
                    if (back.Count == 2)
                    {
                        // The wall stands whole but for the hole at Spring Street, where the plan's path comes through.
                        float zlo = Mathf.Min(back[0].y, back[1].y), zhi = Mathf.Max(back[0].y, back[1].y), hole = float.NaN;
                        foreach (var o in _l.Lots.AreaFeatures) if (o.Id == "voss_hole" && o.At != null && o.At[1] > zlo && o.At[1] < zhi) hole = o.At[1];
                        var spans = float.IsNaN(hole) ? new[] { (zlo, zhi) } : new[] { (zlo, hole - 1.3f), (hole + 1.3f, zhi) };
                        foreach (var (s0, s1) in spans)
                        {
                            mb.QuadFacing("boards_grey", new Vector3(x1, y0, s0), new Vector3(x1, y0, s1), new Vector3(x1, eave, s1), new Vector3(x1, eave, s0), Vector3.right);
                            mb.QuadFacing("boards_grey", new Vector3(x1, y0, s1), new Vector3(x1, y0, s0), new Vector3(x1, eave, s0), new Vector3(x1, eave, s1), Vector3.left);
                            var go = new GameObject("lumber_shed_wall"); go.transform.SetParent(_props, false);
                            go.transform.localPosition = new Vector3(x1 - 0.15f, g, (s0 + s1) * 0.5f);
                            var bx = go.AddComponent<BoxCollider>(); bx.center = new Vector3(0, (eave - g) * 0.5f, 0); bx.size = new Vector3(0.3f, eave - g, s1 - s0);
                        }
                        FSign(new Vector3(x1 + 0.05f, eave - 1.8f, (zlo + (float.IsNaN(hole) ? zhi : hole - 1.3f)) * 0.5f), 90f, "VOSS COAL & LUMBER", 1.5f, 24f, new Color(0.80f, 0.78f, 0.70f));
                    }
                    float x0 = float.MaxValue; foreach (var p in poly) x0 = Mathf.Min(x0, p.x);
                    float z0 = float.MaxValue, z1 = float.MinValue; foreach (var p in poly) { z0 = Mathf.Min(z0, p.y); z1 = Mathf.Max(z1, p.y); }
                    for (float z = z0; z <= z1 + 0.01f; z += 4f) mb.Beam("wood_grey", new Vector3(x0 + 0.2f, g, z), new Vector3(x0 + 0.2f, eave - 0.3f * Mathf.Sin((z - z0) / (z1 - z0) * Mathf.PI), z), 0.12f);
                    FRoof(mb, poly, eave, 1.6f, "tin_roof", 1.1f);
                    return true;
                }
                case "trestle":
                {
                    // The coal trestle off the yard spur: timber bents, a deck, the timbers charred.
                    Vector2 a = (poly[0] + poly[3]) * 0.5f, b = (poly[1] + poly[2]) * 0.5f;
                    float len = (b - a).magnitude;
                    var n2 = new Vector2(-(b - a).y, (b - a).x).normalized;
                    for (float u = 0; u <= len; u += 4f)
                    {
                        var p = Vector2.Lerp(a, b, u / len);
                        float top = g + 4.5f;
                        foreach (float s in new[] { -1.4f, 1.4f }) mb.Beam(r.NextDouble() < 0.5 ? "char" : "wood_dark", new Vector3(p.x + n2.x * s, FGround(p.x, p.y), p.y + n2.y * s), new Vector3(p.x + n2.x * s * 0.7f, top, p.y + n2.y * s * 0.7f), 0.18f);
                        mb.Beam("char", new Vector3(p.x - n2.x * 1.4f, top - 1.5f, p.y - n2.y * 1.4f), new Vector3(p.x + n2.x * 1.4f, top - 0.3f, p.y + n2.y * 1.4f), 0.1f);
                    }
                    foreach (float s in new[] { -0.9f, 0.9f }) mb.Beam("char", new Vector3(a.x + n2.x * s, g + 4.6f, a.y + n2.y * s), new Vector3(b.x + n2.x * s, g + 4.6f, b.y + n2.y * s), 0.2f);
                    return true;
                }
                case "gantry":
                {
                    // The gantry crane, frozen mid-yard: four legs, two girders across, the trolley, all rust.
                    float top = g + 11f;
                    foreach (var p in poly) mb.Beam("rust", new Vector3(p.x, g, p.y), new Vector3(p.x, top, p.y), 0.35f);
                    for (int i = 0; i < 4; i += 2) mb.Box("rust", new Vector3(Mathf.Min(poly[i].x, poly[i + 1].x) - 0.4f, top, Mathf.Min(poly[i].y, poly[i + 1].y) - 0.4f), new Vector3(Mathf.Max(poly[i].x, poly[i + 1].x) + 0.4f, top + 1.2f, Mathf.Max(poly[i].y, poly[i + 1].y) + 0.4f));
                    mb.Beam("rust", new Vector3(poly[0].x, top + 1.2f, poly[0].y), new Vector3(poly[3].x, top + 1.2f, poly[3].y), 0.5f);
                    mb.Beam("rust", new Vector3(poly[1].x, top + 1.2f, poly[1].y), new Vector3(poly[2].x, top + 1.2f, poly[2].y), 0.5f);
                    mb.Box("metal_dark", new Vector3(c.x - 1.5f, top + 0.2f, c.y - 1.5f), new Vector3(c.x + 1.5f, top + 1.6f, c.y + 1.5f));
                    mb.Beam("wire", new Vector3(c.x, top + 0.2f, c.y), new Vector3(c.x, g + 3f, c.y), 0.03f);
                    return true;
                }
            }
            // Every other building: walls on its outline, its windows, a roof by what the plan says of it.
            bool fallen = what.Contains("roof fallen") || what.Contains("fallen shed");
            bool tilted = what.Contains("fallen shed");
            if (tilted)
            {
                // A fallen shed: its walls folded down, the roof lying on them.
                FCover(poly, "boards_grey", 0.4f);
                foreach (var p in poly) mb.Beam("wood_grey", new Vector3(p.x, g, p.y), new Vector3(p.x + 0.8f, g + 0.6f, p.y + 0.3f), 0.07f);
                return true;
            }
            FWalls(mb, poly, y0, h, wall, windows, storey, r, fallen ? storeys * storey * 0.45f : 0f);
            if (!fallen)
            {
                bool flat = works && (id.Contains("machine_hall_1") || id.Contains("machine_shop"));
                string roofMat = id.Contains("big_barn") ? "slate" : what.Contains("metal") || id.Contains("barn") || id.Contains("shed") ? "tin_roof" : "roof";
                float rise = flat ? 0f : works ? 3.5f : Mathf.Min(3.5f, storeys * 1.6f + 0.8f);
                FRoof(mb, poly, h, rise, roofMat, id.Contains("hay_barn") ? 0.5f : 0f, id.Contains("hay_barn") || what.Contains("half the glass"));
                if (id == "machine_hall_2")
                {
                    // The saw-tooth: glazed north lights along the roof, half the glass gone.
                    for (int k = 1; k < 6; k++)
                    {
                        var p = Vector2.Lerp((poly[0] + poly[3]) * 0.5f, (poly[1] + poly[2]) * 0.5f, k / 6f);
                        mb.Box(k % 2 == 0 ? "glass_dark" : "char", new Vector3(p.x - 19f, h + 0.1f, p.y - 0.3f), new Vector3(p.x + 19f, h + 2.4f, p.y + 0.3f));
                    }
                }
            }
            // What the plan says each one carries.
            if (id == "kraus_hay_barn")
            {
                float xw = float.MaxValue; foreach (var p in poly) xw = Mathf.Min(xw, p.x);
                mb.Box("sign_black", new Vector3(xw - 0.05f, g + 1.0f, c.y - 5f), new Vector3(xw - 0.02f, g + 4.6f, c.y + 5f));
                FSign(new Vector3(xw - 0.08f, g + 3.4f, c.y), 270f, "CHEW", 0.8f, 8f, new Color(0.78f, 0.70f, 0.40f));
                FSign(new Vector3(xw - 0.08f, g + 2.2f, c.y), 270f, "MAIL POUCH", 1.0f, 9.4f, new Color(0.80f, 0.76f, 0.58f));
            }
            if (id == "kraus_big_barn") FSign(new Vector3(c.x, h + 1.6f, c.y), 0f, "KRAUS 1868", 1.2f, 12f, new Color(0.55f, 0.56f, 0.57f));
            if (id == "mill_office")
            {
                // The clock stopped over the door, its face cracked.
                var mb2 = Chunk(_propChunks, new Vector3(c.x, 0, c.y));
                float xe = float.MinValue; foreach (var p in poly) xe = Mathf.Max(xe, p.x);
                mb2.Prism("granite", new Vector3(xe + 0.1f, h - 1.6f, c.y), 0.7f, 0.12f, 12);
                mb2.Beam("sign_black", new Vector3(xe + 0.24f, h - 1.55f, c.y), new Vector3(xe + 0.24f, h - 1.25f, c.y + 0.15f), 0.03f);
                mb2.Beam("sign_black", new Vector3(xe + 0.24f, h - 1.55f, c.y), new Vector3(xe + 0.24f, h - 1.6f, c.y - 0.45f), 0.03f);
                FSign(new Vector3(xe + 0.08f, g + 3.6f, c.y), 270f, "HARLAN PAPER CO.", 0.45f, 9f, new Color(0.25f, 0.22f, 0.18f));
            }
            if (id == "salvage_office") for (int k = 0; k < 6; k++) mb.Prism("steel_dull", new Vector3(poly[0].x + 1.5f + k * 1.6f, g + 1.6f, poly[0].y - 0.05f), 0.25f, 0.04f, 8);
            if (id == "debarker") mb.Prism("rust", new Vector3(c.x, g + 2.5f, c.y), 1.6f, 12f, 10);
            if (id == "crusher") mb.Box("rust", new Vector3(c.x - 2.5f, g + storeys * storey, c.y - 3.5f), new Vector3(c.x + 2.5f, g + storeys * storey + 1.2f, c.y + 3.5f));
            if (id.StartsWith("shed_") && what.Contains("stovepipe")) mb.Beam("rust", new Vector3(c.x + 0.6f, h, c.y), new Vector3(c.x + 0.6f, h + 1.4f, c.y), 0.08f);
            if (id.StartsWith("shed_") && what.Contains("four doors")) foreach (var p in poly) mb.Box("door", new Vector3(p.x - 0.4f, g, p.y - 0.4f), new Vector3(p.x + 0.4f, g + 2f, p.y + 0.4f));
            if (id == "weigh_office") mb.Box("door", new Vector3(c.x - 0.5f, g + 0.02f, c.y - 5.5f), new Vector3(c.x + 0.5f, g + 0.1f, c.y - 3.5f));   // the door, kicked in, on the ground
            if (!fallen && storeys * storey > 1.5f) FSolid(poly, g, storeys * storey);
            return true;
        }

        bool FPile(AreaFeatureSpec f, List<Vector2> poly, Vector2 at, string what, System.Random r)
        {
            string id = f.Id ?? "";
            var c = poly.Count > 0 ? FCentre(poly) : at;
            float w = 2f, d = 2f;
            foreach (var p in poly) { w = Mathf.Max(w, Mathf.Abs(p.x - c.x) * 2f); d = Mathf.Max(d, Mathf.Abs(p.y - c.y) * 2f); }
            float g = FGround(c.x, c.y);
            var mb = Chunk(_propChunks, new Vector3(c.x, 0, c.y));
            if (id.Contains("couch"))
            {
                // A brown corduroy couch facing the tracks (west).
                mb.Matrix = Matrix4x4.TRS(new Vector3(c.x, g, c.y), Quaternion.Euler(0, 270f, 0), Vector3.one);
                mb.Box("corduroy", new Vector3(-1.0f, 0, -0.45f), new Vector3(1.0f, 0.45f, 0.45f));
                mb.Box("corduroy", new Vector3(-1.0f, 0.45f, 0.25f), new Vector3(1.0f, 0.95f, 0.45f));
                mb.Box("corduroy", new Vector3(-1.1f, 0, -0.45f), new Vector3(-0.9f, 0.65f, 0.45f)); mb.Box("corduroy", new Vector3(0.9f, 0, -0.45f), new Vector3(1.1f, 0.65f, 0.45f));
                mb.Matrix = Matrix4x4.identity;
                FCover(new List<Vector2> { c + new Vector2(-5, -5), c + new Vector2(5, -5), c + new Vector2(5, 5), c + new Vector2(-5, 5) }, "dirt_dry", 0.02f);
                return true;
            }
            if (id.Contains("fire")) { FYard("fire_ring", c, 0f, 1.2f, 1.2f, r); for (int k = 0; k < 5; k++) mb.Prism("metal", new Vector3(c.x + (float)r.NextDouble() - 0.5f, g + 0.03f, c.y + (float)r.NextDouble() - 0.5f), 0.04f, 0.12f, 6); return true; }
            if (id.Contains("mattress")) { FYard("mattress", c, 20f, 1.0f, 2.0f, r); FYard("shopping_cart", c + new Vector2(1.6f, 0.6f), 70f, 0.6f, 1.0f, r); return true; }
            if (id.Contains("wreck_row"))
            {
                // A row of wrecks along the outline's long side, two high where the plan says.
                float yaw = w > d ? 90f : 0f; float len = Mathf.Max(w, d);
                for (float u = -len * 0.5f + 2.3f; u < len * 0.5f - 2f; u += 2.2f)
                {
                    var p = c + (w > d ? new Vector2(u, 0) : new Vector2(0, u));
                    FYard(what.Contains("two high") ? "wreck_stack" : "junk", p, yaw + (float)r.NextDouble() * 10f, 1.8f, 4.4f, r);
                }
                return true;
            }
            if (id.Contains("tyre")) { for (int k = 0; k < 40; k++) { float a = (float)r.NextDouble() * 6.28f, rr = (float)r.NextDouble() * w * 0.45f; mb.Prism("tyre", new Vector3(c.x + Mathf.Cos(a) * rr, g + (1f - rr / (w * 0.45f)) * 1.6f * (float)r.NextDouble(), c.y + Mathf.Sin(a) * rr), 0.38f, 0.22f, 8); } return true; }
            if (id.Contains("engine")) { for (int k = 0; k < 4; k++) mb.BoxAt("metal_dark", c.x - 2f + k * 1.3f, g + 0.15f, c.y, 0.8f, 0.6f, 0.6f); mb.Box("tarp_blue", new Vector3(c.x - 2.8f, g + 0.75f, c.y - 1f), new Vector3(c.x + 2.8f, g + 0.8f, c.y + 1f)); return true; }
            if (id.Contains("scoreboard")) { mb.Box("wood_dark", new Vector3(c.x - 3f, g, c.y - 1.2f), new Vector3(c.x + 3f, g + 0.25f, c.y + 1.2f)); return true; }
            if (id.Contains("log_rows"))
            {
                for (int row = 0; row < 3; row++)
                    for (float u = -w * 0.45f; u < w * 0.45f; u += 0.45f)
                        for (int lay = 0; lay < 3; lay++)
                        {
                            var p = new Vector3(c.x + u + lay * 0.2f, g + 0.22f + lay * 0.38f, c.y - 4f + row * 4f);
                            mb.Beam("log_grey", p + new Vector3(0, 0, -1.2f), p + new Vector3(0, 0, 1.2f), 0.2f);
                        }
                return true;
            }
            if (id.Contains("bark")) { mb.Prism("bark_heap", new Vector3(c.x, g - 0.2f, c.y), Mathf.Min(w, d) * 0.5f, 2.8f, 9, Mathf.Min(w, d) * 0.15f); for (int k = 0; k < 14; k++) Tuft(mb, new Vector3(c.x + ((float)r.NextDouble() - 0.5f) * w * 0.7f, g + 0.4f, c.y + ((float)r.NextDouble() - 0.5f) * d * 0.7f), 0.9f, 0.35f, r); return true; }
            if (id.Contains("slab_pile")) { for (int k = 0; k < 24; k++) mb.Beam("bark", new Vector3(c.x + ((float)r.NextDouble() - 0.5f) * w * 0.6f, g + (float)r.NextDouble() * 1.1f, c.y - d * 0.3f), new Vector3(c.x + ((float)r.NextDouble() - 0.5f) * w * 0.6f, g + (float)r.NextDouble() * 1.1f, c.y + d * 0.3f), 0.12f); FYard("scrub", c, 0f, w * 0.6f, d * 0.6f, r); return true; }
            if (id.Contains("nettle")) { for (int k = 0; k < 160; k++) Tuft(mb, new Vector3(c.x + ((float)r.NextDouble() - 0.5f) * w * 0.9f, g, c.y + ((float)r.NextDouble() - 0.5f) * d * 0.9f), 1.2f, 0.35f, r); return true; }
            if (id.Contains("sleeper")) { for (int lay = 0; lay < 5; lay++) for (int k = 0; k < 6; k++) mb.Beam("wood_dark", new Vector3(c.x - 3f + k * 1.1f, g + 0.12f + lay * 0.22f, c.y - 1.3f), new Vector3(c.x - 3f + k * 1.1f, g + 0.12f + lay * 0.22f, c.y + 1.3f), 0.11f); return true; }
            if (id.Contains("slack")) { FCover(poly, "coal", 0.04f); return true; }
            if (id.Contains("pallet")) { for (int k = 0; k < 7; k++) FYard("pallets", c + new Vector2(((float)r.NextDouble() - 0.5f) * w * 0.7f, ((float)r.NextDouble() - 0.5f) * d * 0.7f), (float)r.NextDouble() * 90f, 1.0f, 1.2f, r); return true; }
            if (id.Contains("tetherball")) return FYard("sign_pole", c, 0f, 0.3f, 0.3f, r);
            if (id.Contains("portable")) return true;
            // Anything else: a heap of what it is.
            return FYard("junk", c, 0f, w, d, r);
        }

        bool FWallLine(AreaFeatureSpec f, List<Vector2> pts, string what, System.Random r)
        {
            if (pts.Count < 2) return false;
            string id = f.Id ?? "";
            var mb = Chunk(_propChunks, new Vector3(pts[0].x, 0, pts[0].y));
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                Vector2 a = pts[i], b = pts[i + 1];
                float len = (b - a).magnitude;
                var d = (b - a) / len;
                var n2 = new Vector2(-d.y, d.x);
                if (id.Contains("terrace"))
                {
                    // A dry stone terrace wall, broken here and there, sumac over it.
                    for (float u = 0; u < len; u += 1.5f)
                    {
                        if (r.NextDouble() < 0.12) continue;
                        var p = a + d * u; var q = a + d * Mathf.Min(len, u + 1.5f);
                        float ga = FGround(p.x, p.y), gb = FGround(q.x, q.y), top = Mathf.Max(ga, gb) + 0.9f + (float)r.NextDouble() * 0.3f;
                        mb.QuadFacing("retaining_stone", new Vector3(p.x, Mathf.Min(ga, gb) - 0.3f, p.y), new Vector3(q.x, Mathf.Min(ga, gb) - 0.3f, q.y), new Vector3(q.x, top, q.y), new Vector3(p.x, top, p.y), new Vector3(n2.x, 0, n2.y));
                        mb.QuadFacing("retaining_stone", new Vector3(q.x, Mathf.Min(ga, gb) - 0.3f, q.y), new Vector3(p.x, Mathf.Min(ga, gb) - 0.3f, p.y), new Vector3(p.x, top, p.y), new Vector3(q.x, top, q.y), new Vector3(-n2.x, 0, -n2.y));
                        mb.QuadFacing("retaining_stone", new Vector3(p.x, top, p.y), new Vector3(q.x, top, q.y), new Vector3(q.x + n2.x * 0.4f, top, q.y + n2.y * 0.4f), new Vector3(p.x + n2.x * 0.4f, top, p.y + n2.y * 0.4f), Vector3.up);
                        if (r.NextDouble() < 0.35) FYard("scrub", p + n2 * 1.2f, 0f, 1.6f, 1.6f, r);
                    }
                    continue;
                }
                if (id.Contains("washline"))
                {
                    float ga = FGround(a.x, a.y), gb = FGround(b.x, b.y);
                    mb.Beam("wood_grey", new Vector3(b.x, gb, b.y), new Vector3(b.x, gb + 2.2f, b.y), 0.06f);
                    mb.Beam("wire", new Vector3(a.x, ga + 2.1f, a.y), new Vector3(b.x, gb + 2.05f, b.y), 0.008f);
                    string[] cl = { "sheet_white", "sheet_blue", "flag_red", "sheet_white" };
                    for (int k = 0; k < 4; k++) { var p = Vector2.Lerp(a, b, 0.2f + k * 0.18f); float y = Mathf.Lerp(ga, gb, 0.2f + k * 0.18f) + 2.05f; mb.Panel(cl[k], new Vector3(p.x - d.x * 0.3f, y - 0.7f, p.y - d.y * 0.3f), new Vector3(p.x + d.x * 0.3f, y - 0.7f, p.y + d.y * 0.3f), new Vector3(p.x + d.x * 0.3f, y, p.y + d.y * 0.3f), new Vector3(p.x - d.x * 0.3f, y, p.y - d.y * 0.3f)); }
                    continue;
                }
                if (id.Contains("backstop"))
                {
                    // Pipe frame and rusted chain-link, bent in at one corner.
                    float ga = FGround(a.x, a.y), gb = FGround(b.x, b.y);
                    mb.Beam("rust", new Vector3(a.x, ga, a.y), new Vector3(a.x, ga + 4f, a.y), 0.06f);
                    mb.Beam("rust", new Vector3(b.x, gb, b.y), new Vector3(b.x, gb + (i == 0 ? 3.2f : 4f), b.y), 0.06f);
                    mb.Beam("rust", new Vector3(a.x, ga + 4f, a.y), new Vector3(b.x, gb + (i == 0 ? 3.2f : 4f), b.y), 0.05f);
                    mb.Panel("chainlink", new Vector3(a.x, ga, a.y), new Vector3(b.x, gb, b.y), new Vector3(b.x, gb + (i == 0 ? 3.2f : 4f), b.y), new Vector3(a.x, ga + 4f, a.y), len / 1.2f, 3f);
                    mb.Panel("chainlink", new Vector3(b.x, gb, b.y), new Vector3(a.x, ga, a.y), new Vector3(a.x, ga + 4f, a.y), new Vector3(b.x, gb + (i == 0 ? 3.2f : 4f), b.y), len / 1.2f, 3f);
                    continue;
                }
                if (id.Contains("plot") || what.Contains("string") || what.Contains("path"))
                {
                    if (what.Contains("path")) { var nn = n2 * 0.6f; _cover.QuadFacing("worn", new Vector3(a.x - nn.x, FGround(a.x, a.y) + 0.04f, a.y - nn.y), new Vector3(b.x - nn.x, FGround(b.x, b.y) + 0.04f, b.y - nn.y), new Vector3(b.x + nn.x, FGround(b.x, b.y) + 0.04f, b.y + nn.y), new Vector3(a.x + nn.x, FGround(a.x, a.y) + 0.04f, a.y + nn.y), Vector3.up); continue; }
                    for (float u = 0; u <= len; u += 3f)
                    {
                        var p = a + d * u;
                        mb.Beam("wood_grey", new Vector3(p.x, FGround(p.x, p.y), p.y), new Vector3(p.x, FGround(p.x, p.y) + 0.5f, p.y), 0.025f);
                    }
                    mb.Beam("wire", new Vector3(a.x, FGround(a.x, a.y) + 0.45f, a.y), new Vector3(b.x, FGround(b.x, b.y) + 0.45f, b.y), 0.006f);
                    continue;
                }
                // Any other wall: a low block wall.
                mb.Box("block_grey", new Vector3(Mathf.Min(a.x, b.x) - 0.15f, FGround(a.x, a.y), Mathf.Min(a.y, b.y) - 0.15f), new Vector3(Mathf.Max(a.x, b.x) + 0.15f, FGround(a.x, a.y) + 1f, Mathf.Max(a.y, b.y) + 0.15f));
            }
            return true;
        }

        bool FGate(AreaFeatureSpec f, Vector2 at, string what, System.Random r)
        {
            string id = f.Id ?? "";
            float g = FGround(at.x, at.y);
            var mb = Chunk(_propChunks, new Vector3(at.x, 0, at.y));
            if (id == "standpipe")
            {
                mb.Beam("rust", new Vector3(at.x, g, at.y), new Vector3(at.x, g + 0.9f, at.y), 0.05f);
                mb.Prism("sheet_white", new Vector3(at.x, g + 0.25f, at.y), 0.1f, 0.5f, 6);
                mb.Beam("metal_dark", new Vector3(at.x, g + 0.85f, at.y), new Vector3(at.x + 0.25f, g + 0.8f, at.y), 0.03f);
                return true;
            }
            if (id == "voss_hole")
            {
                // The hole in the Garrow fence: a board or two off, a worn path from it across the yard.
                _cover.QuadFacing("worn", new Vector3(at.x - 14f, FGround(at.x - 14f, at.y) + 0.04f, at.y - 0.6f), new Vector3(at.x + 0.5f, g + 0.04f, at.y - 0.6f), new Vector3(at.x + 0.5f, g + 0.04f, at.y + 0.6f), new Vector3(at.x - 14f, FGround(at.x - 14f, at.y) + 0.04f, at.y + 0.6f), Vector3.up);
                mb.Box("fence", new Vector3(at.x - 0.6f, g, at.y + 0.7f), new Vector3(at.x - 0.5f, g + 0.06f, at.y + 2.5f));
                return true;
            }
            // A yard gate: two posts and a leaf; chained; lifted off a hinge if the plan says so; a sign if it carries one.
            float yaw = id == "salvage_gate" ? 90f : 0f;
            mb.Matrix = Matrix4x4.TRS(new Vector3(at.x, g, at.y), Quaternion.Euler(0, yaw, 0), Vector3.one);
            foreach (float s in new[] { -2.4f, 2.4f }) mb.Beam("steel_dull", new Vector3(0, 0, s), new Vector3(0, 2.2f, s), 0.08f);
            bool lifted = what.Contains("off one hinge");
            mb.Matrix = mb.Matrix * Matrix4x4.TRS(lifted ? new Vector3(0.3f, 0, 0) : Vector3.zero, Quaternion.Euler(lifted ? 0f : 0f, 0, lifted ? 12f : 0f), Vector3.one);
            mb.Beam("steel_dull", new Vector3(0, 0.2f, -2.3f), new Vector3(0, 0.2f, 2.3f), 0.04f);
            mb.Beam("steel_dull", new Vector3(0, 1.8f, -2.3f), new Vector3(0, 1.8f, 2.3f), 0.04f);
            mb.Panel("chainlink", new Vector3(0, 0.2f, -2.3f), new Vector3(0, 0.2f, 2.3f), new Vector3(0, 1.8f, 2.3f), new Vector3(0, 1.8f, -2.3f), 4f, 1.4f);
            mb.Panel("chainlink", new Vector3(0, 0.2f, 2.3f), new Vector3(0, 0.2f, -2.3f), new Vector3(0, 1.8f, -2.3f), new Vector3(0, 1.8f, 2.3f), 4f, 1.4f);
            for (int k = 0; k < 4; k++) mb.Box("metal_dark", new Vector3(-0.07f, 1.0f + k * 0.07f, 2.2f), new Vector3(0.07f, 1.05f + k * 0.07f, 2.45f));
            mb.Matrix = Matrix4x4.identity;
            if (id == "salvage_gate")
            {
                // PRUITT painted on a car hood wired to the gate.
                var hood = new Vector3(at.x + 0.15f, g + 1.0f, at.y);
                mb.Box("car_red", hood + new Vector3(-0.03f, -0.5f, -0.8f), hood + new Vector3(0.03f, 0.5f, 0.8f));
                FSign(hood + new Vector3(0.07f, 0, 0), 90f, "PRUITT", 0.35f, 1.4f, new Color(0.85f, 0.85f, 0.80f));
            }
            return true;
        }
    }
}
