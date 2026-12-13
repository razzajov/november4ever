using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Lot-line fences, each run between two points in town space: board, broken board, chain-link, picket, hedge,
    /// iron, stone and brick, and the gates in them. Built into a ground mesh, so every post follows the slope.
    /// A fence says who lives behind it: kept, let go, or patched with whatever was to hand.
    /// </summary>
    public static class LotFences
    {
        static float F(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }
        static bool Chance(System.Random r, float p) { return r.NextDouble() < p; }

        /// <summary>
        /// How far a fence post stands off the surveyed line: sixty years of owners each resetting a post by eye.
        /// A smooth field over the town, so the two fences that meet at a corner still meet. Low street fences move less.
        /// </summary>
        public static Vector2 Nudge(float x, float z, float height)
        {
            float amp = height < 1.25f ? 0.12f : 0.38f;
            return new Vector2(Mathf.PerlinNoise(x * 0.06f + 11.3f, z * 0.06f + 4.1f) - 0.5f, Mathf.PerlinNoise(x * 0.06f + 2.9f, z * 0.06f + 17.6f) - 0.5f) * (2f * amp);
        }

        public static void Build(MeshBuilder mb, LotFenceSpec f, float y0)
        {
            if (f.A == null || f.B == null || f.A.Length < 2 || f.B.Length < 2) return;
            var na = Nudge(f.A[0], f.A[1], f.Height);
            var nb = Nudge(f.B[0], f.B[1], f.Height);
            var a = new Vector3(f.A[0] + na.x, y0, f.A[1] + na.y);
            var b = new Vector3(f.B[0] + nb.x, y0, f.B[1] + nb.y);
            float len = Vector3.Distance(a, b);
            if (len < 0.3f) return;
            var dir = (b - a) / len;
            var side = new Vector3(-dir.z, 0, dir.x);
            unchecked
            {
                var r = new System.Random(Mathf.RoundToInt(a.x * 31.7f) * 73856093 ^ Mathf.RoundToInt(a.z * 17.3f) * 19349663 ^ Mathf.RoundToInt(b.x * 13.1f + b.z * 7.9f) * 83492791);
                float h = Mathf.Max(0.5f, f.Height), keep = Mathf.Clamp01(f.Upkeep);
                switch (f.Kind)
                {
                    case "board": Board(mb, r, a, dir, side, len, h, keep, false); break;
                    case "broken_board": Board(mb, r, a, dir, side, len, h, Mathf.Min(keep, 0.3f), true); break;
                    case "chain_link": ChainLink(mb, r, a, dir, len, h, keep, false); break;
                    case "chain_link_wire": ChainLink(mb, r, a, dir, len, h, keep, true); break;
                    case "picket": Picket(mb, r, a, dir, len, h, keep); break;
                    case "hedge": Hedge(mb, r, a, dir, side, len, h, keep); break;
                    case "iron": Iron(mb, r, a, dir, len, h); break;
                    case "stone_wall": Wall(mb, r, a, dir, side, len, h, "stone", 0.42f, keep); break;
                    case "brick_wall": Wall(mb, r, a, dir, side, len, h, "brick_red", 0.24f, keep); break;
                    case "gate": Gate(mb, r, a, dir, side, len, h, f.Of ?? "board", keep, f.Open); break;
                    case "tin": Tin(mb, r, a, dir, side, len, h); break;
                    case "farm_wire": FarmWire(mb, r, a, dir, len, h, keep); break;
                }
            }
        }

        /// <summary>A field fence: split cedar posts a long stride apart, leaning where the frost has heaved them, four
        /// strands of wire sagging between. Reads as a farm, not a works yard (evaluation P).</summary>
        static void FarmWire(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, float len, float h, float keep)
        {
            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 3.6f));
            float bay = len / bays;
            var post = new Vector3[bays + 1];
            for (int i = 0; i <= bays; i++)
            {
                var lean = new Vector3(F(r, -1f, 1f), 0, F(r, -1f, 1f)) * (0.12f * (1.1f - keep));
                post[i] = a + dir * (i * bay) + lean;
                Post(mb, "wood_grey", a + dir * (i * bay), h + F(r, -0.08f, 0.1f), F(r, 0.09f, 0.13f), lean);
            }
            for (int i = 0; i < bays; i++)
                for (int k = 0; k < 4; k++)
                {
                    float y = 0.3f + k * (h - 0.35f) / 3f, sag = F(r, 0.03f, 0.1f) + (keep < 0.5f ? F(r, 0f, 0.12f) : 0f);
                    if (keep < 0.5f && k < 2 && Chance(r, 0.15f)) continue;            // a strand down in the grass
                    var p = post[i]; var q = post[i + 1];
                    p.y = a.y; q.y = a.y;
                    var m = Vector3.Lerp(p, q, 0.5f) + Vector3.up * (y - sag);
                    mb.Beam("wire", p + Vector3.up * y, m, 0.012f);
                    mb.Beam("wire", m, q + Vector3.up * y, 0.012f);
                }
        }

        /// <summary>Sheets of corrugated tin nailed to posts and rails, rusted, overlapping, not quite level.</summary>
        static void Tin(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h)
        {
            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 2.4f));
            float bay = len / bays;
            for (int i = 0; i <= bays; i++) Post(mb, "wood_grey", a + dir * (i * bay), h + 0.1f, 0.1f);
            for (float u = 0f; u < len - 0.05f; u += 0.85f)
            {
                float e = Mathf.Min(len, u + 0.95f), top = h - F(r, 0f, 0.35f);
                var p = a + dir * u + side * 0.06f; var q = a + dir * e + side * 0.06f;
                string mat = Chance(r, 0.65f) ? "corrugated_rust" : "corrugated_grey";
                mb.Panel(mat, p + Vector3.up * F(r, 0.02f, 0.15f), q + Vector3.up * F(r, 0.02f, 0.15f), q + Vector3.up * top, p + Vector3.up * top, (e - u) / 2.4f, top / 2.4f);
                mb.Panel(mat, q + Vector3.up * 0.05f, p + Vector3.up * 0.05f, p + Vector3.up * top, q + Vector3.up * top, (e - u) / 2.4f, top / 2.4f);
            }
        }

        /// <summary>A thin upright slab between two points on the ground, seen from both sides, with a top.</summary>
        static void Slab(MeshBuilder mb, string mat, Vector3 a, Vector3 b, Vector3 side, float thick, float y0, float y1, float lean = 0f)
        {
            var up0 = Vector3.up * y0;
            var up1 = Vector3.up * y1 + side * lean;
            var s = side * (thick * 0.5f);
            mb.QuadFacing(mat, a + s + up0, b + s + up0, b + s + up1, a + s + up1, side);
            mb.QuadFacing(mat, a - s + up0, b - s + up0, b - s + up1, a - s + up1, -side);
            if (thick > 0.03f)
            {
                mb.QuadFacing(mat, a - s + up1, a + s + up1, b + s + up1, b - s + up1, Vector3.up);
                mb.QuadFacing(mat, a - s + up0, a + s + up0, a + s + up1, a - s + up1, a - b);
                mb.QuadFacing(mat, b - s + up0, b + s + up0, b + s + up1, b - s + up1, b - a);
            }
        }

        static void Post(MeshBuilder mb, string mat, Vector3 at, float height, float thick, Vector3 lean = default(Vector3))
        {
            mb.Beam(mat, at + Vector3.down * 0.3f, at + Vector3.up * height + lean, thick);
        }

        /// <summary>
        /// Six-foot board fence in eight-foot bays. No two bays stand quite in line or quite level. Let go, it loses
        /// boards (real gaps you see the yard through), gets a new board that does not match, then loses whole bays,
        /// and what is left leans.
        /// </summary>
        static void Board(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h, float keep, bool broken)
        {
            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 2.4f));
            float bay = len / bays;
            string wood = keep > 0.75f && !broken ? "fence" : Chance(r, 0.5f) ? "wood_grey" : "fence";
            string other = wood == "fence" ? "wood_grey" : "fence";
            float lean = (broken ? F(r, -0.22f, 0.22f) : F(r, -0.05f, 0.05f)) * (1.2f - keep);
            // Each post a little off the line and a little off plumb; the bays hang between them.
            var posts = new Vector3[bays + 1];
            var tops = new float[bays + 1];
            for (int i = 0; i <= bays; i++)
            {
                posts[i] = a + dir * (i * bay) + side * (i == 0 || i == bays ? 0f : F(r, -0.05f, 0.05f) * (1.4f - keep));
                tops[i] = h + F(r, -0.07f, 0.05f) - (keep < 0.5f ? F(r, 0f, 0.1f) : 0f);
                Post(mb, wood, posts[i], tops[i] + 0.06f, 0.1f, side * lean * (i % 2 == 0 ? 1f : 0.6f));
            }
            for (int i = 0; i < bays; i++)
            {
                var p = posts[i] + dir * 0.02f;
                var q = posts[i + 1] - dir * 0.02f;
                var bdir = (q - p).normalized;
                float blen = Vector3.Distance(p, q);
                double roll = r.NextDouble();
                float gone = broken ? 0.28f : (1f - keep) * 0.12f;
                if (roll < gone)
                {
                    // The bay is down: a rail still hanging, or boards flat in the weeds.
                    if (Chance(r, 0.6f)) mb.Beam(wood, p + Vector3.up * F(r, 0.3f, 1.2f), q + Vector3.up * F(r, 0.05f, 0.5f), 0.07f);
                    if (Chance(r, 0.5f)) mb.QuadFacing(wood, p + side * 0.3f + Vector3.up * 0.05f, q + side * 0.4f + Vector3.up * 0.05f, q + side * 1.6f + Vector3.up * 0.08f, p + side * 1.4f + Vector3.up * 0.08f, Vector3.up);
                    continue;
                }
                float bl = lean * F(r, 0.6f, 1.1f);
                bool patch = roll > 0.9f && keep < 0.7f;
                // On a slope each bay is hung level and the tops step down at the posts, the way a fence is built on a hill.
                float gA = TownTerrain.Height(posts[i]), gB = TownTerrain.Height(posts[i + 1]), level = Mathf.Max(gA, gB);
                float stepA = level - gA, stepB = level - gB;
                float tA = tops[i] + stepA, tB = tops[i + 1] + stepB;
                if (stepA > 0.03f) mb.Beam(wood, posts[i] + Vector3.up * tops[i], posts[i] + Vector3.up * (tA + 0.06f), 0.1f);       // the post grows to meet the higher bay
                if (stepB > 0.03f) mb.Beam(wood, posts[i + 1] + Vector3.up * tops[i + 1], posts[i + 1] + Vector3.up * (tB + 0.06f), 0.1f);
                string face = patch ? (Chance(r, 0.5f) ? "plywood" : "corrugated_rust") : wood;
                // Where boards are missing, and where one was replaced with whatever was in the garage.
                var cuts = new System.Collections.Generic.List<Vector2>();
                if (!patch && keep < 0.65f)
                {
                    int missing = Chance(r, 0.55f) ? 1 + (Chance(r, 0.3f) ? 1 : 0) : 0;
                    for (int k = 0; k < missing; k++) { float at = F(r, 0.25f, blen - 0.45f); cuts.Add(new Vector2(at, at + F(r, 0.11f, 0.26f))); }
                    cuts.Sort((x, y) => x.x.CompareTo(y.x));
                }
                float u = 0f;
                int part = 0;
                foreach (var c in cuts)
                {
                    if (c.x > u + 0.05f) { Run(mb, r, face, other, p + bdir * u, p + bdir * c.x, side, bl, tA, tB, u / blen, c.x / blen, keep, part++); }
                    u = Mathf.Max(u, c.y);
                }
                if (blen > u + 0.05f) Run(mb, r, face, other, p + bdir * u, q, side, bl, tA, tB, u / blen, 1f, keep, part);
                mb.Beam(wood, p + Vector3.up * (0.45f + stepA), q + Vector3.up * (0.45f + stepB), 0.07f);
                float rail = Mathf.Min(tops[i], tops[i + 1]) - 0.35f;
                mb.Beam(wood, p + Vector3.up * (rail + stepA) - side * 0.04f + side * bl * 0.8f, q + Vector3.up * (rail + stepB) - side * 0.04f + side * bl * 0.8f, 0.07f);
                // One of the missing boards is still there, hanging off a nail or lying at the foot.
                if (cuts.Count > 0 && Chance(r, 0.4f))
                {
                    var g = p + bdir * cuts[0].x;
                    mb.Beam(wood, g + side * 0.25f + Vector3.up * 0.02f, g + bdir * 0.4f + side * 0.6f + Vector3.up * 0.06f, 0.11f, 0.11f);
                }
            }
        }

        /// <summary>Boards from t0 to t1 of a bay, their tops following the two posts and stepping where boards were cut to different lengths.</summary>
        static void Run(MeshBuilder mb, System.Random r, string face, string other, Vector3 p, Vector3 q, Vector3 side, float lean, float topA, float topB, float t0, float t1, float keep, int part)
        {
            float len = Vector3.Distance(p, q);
            int pieces = len > 1.2f && keep < 0.85f ? 2 : 1;
            for (int k = 0; k < pieces; k++)
            {
                float s0 = k / (float)pieces, s1 = (k + 1) / (float)pieces;
                var a = Vector3.Lerp(p, q, s0); var b = Vector3.Lerp(p, q, s1);
                float ta = Mathf.Lerp(topA, topB, Mathf.Lerp(t0, t1, s0)), tb = Mathf.Lerp(topA, topB, Mathf.Lerp(t0, t1, s1));
                float step = keep < 0.85f ? F(r, -0.05f, 0.04f) : 0f;
                string mat = face == other ? face : (Chance(r, 0.08f * (1.2f - keep)) ? other : face);
                var up0 = Vector3.up * 0.06f;
                var s = side * 0.015f;
                var la = side * lean;
                mb.QuadFacing(mat, a + s + up0, b + s + up0, b + s + la + Vector3.up * (tb + step), a + s + la + Vector3.up * (ta + step), side);
                mb.QuadFacing(mat, a - s + up0, b - s + up0, b - s + la + Vector3.up * (tb + step), a - s + la + Vector3.up * (ta + step), -side);
            }
        }

        /// <summary>Chain-link on galvanised posts: dull grey once it has weathered, rust-brown once nobody cares; the top rail sags between posts and the mesh bellies where it has been leant on.</summary>
        static void ChainLink(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, float len, float h, float keep, bool wire)
        {
            const float mesh = 0.4f;                                                    // the picture's repeat, in metres
            string net = keep > 0.8f ? "chainlink" : keep > 0.35f ? "chainlink_old" : "chainlink_rust";
            string steel = keep < 0.35f ? "rust" : keep < 0.8f ? "steel_dull" : "steel";
            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 3.0f));
            float bay = len / bays;
            var side = new Vector3(-dir.z, 0, dir.x);
            var post = new Vector3[bays + 1];
            for (int i = 0; i <= bays; i++)
            {
                var lean = (i == 0 || i == bays) ? Vector3.zero : new Vector3(F(r, -1f, 1f), 0, F(r, -1f, 1f)) * (0.09f * (1.1f - keep));
                post[i] = a + dir * (i * bay);
                Post(mb, steel, post[i], h + 0.06f, 0.06f, lean);
                // Barbed wire runs on an extension above each post; it ends at the last one.
                if (wire) mb.Beam(steel, post[i] + Vector3.up * h, post[i] + Vector3.up * (h + 0.42f), 0.04f);
            }
            for (int i = 0; i < bays; i++)
            {
                var p = post[i]; var q = post[i + 1];
                float sag = F(r, 0.01f, 0.05f) + (keep < 0.6f ? F(r, 0.02f, 0.14f) : 0f);
                float belly = keep < 0.5f ? F(r, -0.12f, 0.12f) : 0f;
                var m = Vector3.Lerp(p, q, 0.5f) + side * belly;
                var top = Vector3.up * h;
                var mtop = Vector3.up * (h - sag);
                float half = bay * 0.5f / mesh, vh = h / mesh;
                // Two panels a bay, each side, so the mesh can sag and belly in the middle.
                mb.Panel(net, p + Vector3.up * 0.04f, m + Vector3.up * 0.02f, m + mtop, p + top, half, vh);
                mb.Panel(net, m + Vector3.up * 0.02f, q + Vector3.up * 0.04f, q + top, m + mtop, half, vh);
                mb.Panel(net, m + Vector3.up * 0.02f, p + Vector3.up * 0.04f, p + top, m + mtop, half, vh);
                mb.Panel(net, q + Vector3.up * 0.04f, m + Vector3.up * 0.02f, m + mtop, q + top, half, vh);
                mb.Beam(steel, p + top, m + mtop, 0.035f);
                mb.Beam(steel, m + mtop, q + top, 0.035f);
                if (wire)
                    for (int k = 1; k <= 3; k++) mb.Beam("wire", p + top + Vector3.up * (k * 0.12f), q + top + Vector3.up * (k * 0.12f), 0.015f);
            }
        }

        static void Picket(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, float len, float h, float keep)
        {
            string paint = keep > 0.7f ? "trim" : Chance(r, 0.5f) ? "wood_grey" : "trim";
            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 2.0f));
            float bay = len / bays;
            for (int i = 0; i <= bays; i++) Post(mb, paint, a + dir * (i * bay), h + 0.08f, 0.09f);
            mb.Beam(paint, a + Vector3.up * 0.25f, a + dir * len + Vector3.up * 0.25f, 0.05f);
            mb.Beam(paint, a + Vector3.up * (h - 0.25f), a + dir * len + Vector3.up * (h - 0.25f), 0.05f);
            for (float u = 0.11f; u < len - 0.05f; u += 0.19f)
            {
                if (keep < 0.9f && Chance(r, (1f - keep) * 0.35f)) continue;          // a picket gone
                var p = a + dir * u;
                float top = h - F(r, 0f, 0.03f);
                mb.Beam(paint, p + Vector3.up * 0.06f, p + Vector3.up * top, 0.065f, 0.05f);
            }
        }

        /// <summary>
        /// Privet. Clipped by the widow, grown out leggy and gappy by everyone else. In November it is thin, part green
        /// and part brown, with the stems showing at the foot: a row of rounded clumps, never a green wall.
        /// </summary>
        static void Hedge(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h, float keep)
        {
            bool clipped = keep > 0.7f;
            if (clipped) { ClippedHedge(mb, r, a, dir, side, len, h); return; }
            float u = F(r, 0.15f, 0.35f);
            while (u < len - 0.15f)
            {
                float rad = clipped ? F(r, 0.2f, 0.42f) : F(r, 0.22f, 0.38f);
                if (!clipped && Chance(r, (1f - keep) * 0.2f)) { u += rad * 1.8f; continue; }      // a gap where one died
                if (clipped && Chance(r, 0.035f)) { u += 0.55f; continue; }                         // where the dog gets through
                float top = h * (clipped ? F(r, 0.8f, 1.05f) : F(r, 0.6f, 1.15f));
                string leaf = Chance(r, clipped ? 0.06f : 0.22f) ? "hedge_brown" : "hedge";
                var c = a + dir * u + side * F(r, -0.1f, 0.1f);
                // A clump: bare stems at the foot, a body of leaf, and a domed crown that leans a little off true,
                // so the top line of the row is lumpy even where it has been clipped.
                float body = top - 0.25f;
                var lean = (dir * F(r, -0.08f, 0.08f) + side * F(r, -0.06f, 0.06f));
                mb.Prism(leaf, c + Vector3.up * 0.25f, rad * 0.7f, body * 0.45f, 7, rad);
                mb.Prism(leaf, c + Vector3.up * (0.25f + body * 0.45f) + lean * 0.5f, rad, body * 0.3f, 7, rad * F(r, 0.9f, 1.0f));
                mb.Prism(leaf, c + Vector3.up * (0.25f + body * 0.75f) + lean, rad * 0.95f, body * 0.25f, 7, rad * F(r, 0.3f, 0.5f));
                for (int k = 0; k < 2; k++)
                {
                    var s = c + new Vector3(F(r, -0.18f, 0.18f), 0, F(r, -0.18f, 0.18f));
                    mb.Beam("bark", s, s + Vector3.up * 0.4f + side * F(r, -0.06f, 0.06f), 0.03f, 0.02f);
                }
                // Bare whips out of the top and the sides: November has taken the leaf off the outside.
                int whips = clipped ? (Chance(r, 0.4f) ? 1 : 0) : 1 + r.Next(3);
                for (int k = 0; k < whips; k++)
                {
                    float ang = F(r, 0f, Mathf.PI * 2f);
                    var out1 = new Vector3(Mathf.Cos(ang), 0, Mathf.Sin(ang));
                    var w = c + Vector3.up * (top * F(r, 0.6f, 0.95f)) + out1 * rad * 0.7f;
                    mb.Beam("bark", w, w + Vector3.up * F(r, 0.25f, 0.6f) + out1 * F(r, 0.15f, 0.35f), 0.014f, 0.004f);
                }
                u += rad * F(r, 0.6f, 1.0f);                                   // the clumps grow into each other
            }
        }

        /// <summary>
        /// A hedge somebody shears: one body of leaf, its faces bellied and its top wavy where the shears wandered,
        /// a few shoots standing up since the last cut, and the stems showing at the foot.
        /// </summary>
        static void ClippedHedge(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h)
        {
            side = side.normalized;
            float u = 0f, wPrev = F(r, 0.3f, 0.38f), hPrev = h * F(r, 0.9f, 1.0f), bPrev = F(r, -0.05f, 0.05f);
            Vector3 Pt(float uu, float s, float y) { return a + dir * uu + side * s + Vector3.up * y; }
            mb.QuadFacing("hedge", Pt(0, -wPrev, 0.15f), Pt(0, wPrev, 0.15f), Pt(0, wPrev * 0.8f, hPrev), Pt(0, -wPrev * 0.8f, hPrev), -dir);
            while (u < len - 0.01f)
            {
                float e = Mathf.Min(len, u + F(r, 0.45f, 0.75f));
                float w = F(r, 0.3f, 0.4f), ht = Mathf.Clamp(hPrev + F(r, -0.09f, 0.09f), h * 0.82f, h * 1.06f), b = Mathf.Clamp(bPrev + F(r, -0.04f, 0.04f), -0.08f, 0.08f);
                if (Chance(r, 0.03f)) ht = h * 0.6f;                                   // where the dog gets over
                string leaf = Chance(r, 0.07f) ? "hedge_brown" : "hedge";
                foreach (float sg in new[] { -1f, 1f })
                {
                    // Each face bellies out at the middle and draws in toward the top.
                    Vector3 f0 = Pt(u, sg * wPrev + bPrev, 0.15f), f1 = Pt(e, sg * w + b, 0.15f);
                    Vector3 m0 = Pt(u, sg * (wPrev + 0.05f) + bPrev, hPrev * 0.55f), m1 = Pt(e, sg * (w + 0.05f) + b, ht * 0.55f);
                    Vector3 t0 = Pt(u, sg * wPrev * 0.8f + bPrev, hPrev), t1 = Pt(e, sg * w * 0.8f + b, ht);
                    mb.QuadFacing(leaf, f0, f1, m1, m0, side * sg);
                    mb.QuadFacing(leaf, m0, m1, t1, t0, side * sg + Vector3.up * 0.4f);
                }
                mb.QuadFacing(leaf, Pt(u, -wPrev * 0.8f + bPrev, hPrev), Pt(e, -w * 0.8f + b, ht), Pt(e, w * 0.8f + b, ht + 0.03f), Pt(u, wPrev * 0.8f + bPrev, hPrev + 0.03f), Vector3.up);
                if (Chance(r, 0.35f))
                {
                    var c = Pt(F(r, u, e), F(r, -0.15f, 0.15f) + b, ht - 0.05f);
                    mb.Prism(leaf, c, F(r, 0.12f, 0.2f), F(r, 0.1f, 0.22f), 6, 0.05f);   // a lump the shears missed
                }
                if (Chance(r, 0.4f))
                {
                    var c = Pt(F(r, u, e), F(r, -0.2f, 0.2f), ht - 0.05f);
                    mb.Beam("bark", c, c + Vector3.up * F(r, 0.2f, 0.45f) + side * F(r, -0.1f, 0.1f), 0.012f, 0.004f);
                }
                var s0 = Pt(F(r, u, e), F(r, -0.15f, 0.15f), 0f);
                mb.Beam("bark", s0, s0 + Vector3.up * 0.2f, 0.035f, 0.025f);
                u = e; wPrev = w; hPrev = ht; bPrev = b;
            }
            mb.QuadFacing("hedge", Pt(len, -wPrev + bPrev, 0.15f), Pt(len, wPrev + bPrev, 0.15f), Pt(len, wPrev * 0.8f + bPrev, hPrev), Pt(len, -wPrev * 0.8f + bPrev, hPrev), dir);
        }

        static void Iron(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, float len, float h)
        {
            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 2.2f));
            float bay = len / bays;
            for (int i = 0; i <= bays; i++)
            {
                var p = a + dir * (i * bay);
                Post(mb, "metal_dark", p, h + 0.12f, 0.07f);
                mb.Prism("metal_dark", p + Vector3.up * (h + 0.12f), 0.05f, 0.1f, 4, 0f);
            }
            mb.Beam("metal_dark", a + Vector3.up * 0.16f, a + dir * len + Vector3.up * 0.16f, 0.035f);
            mb.Beam("metal_dark", a + Vector3.up * (h - 0.12f), a + dir * len + Vector3.up * (h - 0.12f), 0.035f);
            for (float u = 0.16f; u < len - 0.05f; u += 0.16f)
            {
                var p = a + dir * u;
                mb.Beam("metal_dark", p + Vector3.up * 0.16f, p + Vector3.up * h, 0.02f);
            }
        }

        static void Wall(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h, string mat, float thick, float keep)
        {
            float u = 0;
            while (u < len - 0.05f)
            {
                float run = Mathf.Min(len - u, F(r, 2.5f, 5f));
                float top = h - (keep < 0.5f && Chance(r, 0.3f) ? F(r, 0.15f, 0.5f) : 0f);     // a stretch with the top course gone
                var p = a + dir * u; var q = a + dir * (u + run);
                Slab(mb, mat, p + Vector3.down * 0.3f, q + Vector3.down * 0.3f, side, thick, 0f, top + 0.3f);
                if (top >= h - 0.01f) Slab(mb, "stone", p, q, side, thick + 0.08f, top, top + 0.07f);
                u += run;
            }
        }

        /// <summary>A yard gate in the back fence: shut, or hanging open on one hinge; held right open on a back door's way out.</summary>
        static void Gate(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h, string of, float keep, bool held = false)
        {
            bool mesh = of.StartsWith("chain");
            string frame = mesh ? (keep < 0.35f ? "rust" : keep < 0.8f ? "steel_dull" : "steel") : of == "picket" ? "trim" : "wood_grey";
            Post(mb, frame, a, h + 0.1f, mesh ? 0.07f : 0.11f);
            Post(mb, frame, a + dir * len, h + 0.1f, mesh ? 0.07f : 0.11f);
            float open = keep < 0.5f ? F(r, 0.3f, 1.1f) : Chance(r, 0.25f) ? F(r, 0.15f, 0.5f) : 0f;
            if (held) open = 2.9f;                       // on a back door's way to the alley: swung right back against the fence
            var swing = (dir * Mathf.Cos(open) + side * Mathf.Sin(open) * (Chance(r, 0.5f) ? 1f : -1f)).normalized;
            var p = a + dir * 0.06f;
            var q = p + swing * (len - 0.12f);
            float drop = keep < 0.4f ? F(r, 0.04f, 0.12f) : 0f;                       // off its top hinge
            var qd = q + Vector3.down * drop;
            var gs = Vector3.Cross(Vector3.up, swing).normalized;
            if (mesh)
            {
                var up = Vector3.up * (h - 0.1f);
                string net = keep > 0.8f ? "chainlink" : keep > 0.35f ? "chainlink_old" : "chainlink_rust";
                mb.Panel(net, p + Vector3.up * 0.1f, qd + Vector3.up * 0.1f, qd + up, p + up, len / 0.6f, h / 0.6f);
                mb.Panel(net, qd + Vector3.up * 0.1f, p + Vector3.up * 0.1f, p + up, qd + up, len / 0.6f, h / 0.6f);
                mb.Beam(frame, p + Vector3.up * 0.1f, qd + Vector3.up * 0.1f, 0.04f);
                mb.Beam(frame, p + up, qd + up, 0.04f);
                mb.Beam(frame, qd + Vector3.up * 0.1f, qd + up, 0.04f);
            }
            else if (of == "farm_wire")
            {
                // A tubular steel field gate: five bars and a diagonal, chained to its post.
                float gh = Mathf.Min(h, 1.15f);
                for (int i = 0; i < 5; i++) mb.Beam("steel_dull", p + Vector3.up * (0.15f + i * (gh - 0.15f) / 4f), qd + Vector3.up * (0.15f + i * (gh - 0.15f) / 4f), 0.045f);
                mb.Beam("steel_dull", p + Vector3.up * 0.15f, p + Vector3.up * gh, 0.05f);
                mb.Beam("steel_dull", qd + Vector3.up * 0.15f, qd + Vector3.up * gh, 0.05f);
                mb.Beam("steel_dull", p + Vector3.up * 0.15f, qd + Vector3.up * gh, 0.04f);
            }
            else if (of == "picket" || of == "hedge" || of == "iron")
            {
                float gh = Mathf.Min(h, 1.0f);
                mb.Beam(frame, p + Vector3.up * 0.25f, qd + Vector3.up * 0.25f, 0.05f);
                mb.Beam(frame, p + Vector3.up * (gh - 0.2f), qd + Vector3.up * (gh - 0.2f), 0.05f);
                for (float t = 0.08f; t < 0.98f; t += 0.17f)
                {
                    var s = Vector3.Lerp(p, qd, t);
                    mb.Beam(frame, s + Vector3.up * 0.08f, s + Vector3.up * gh, 0.06f, 0.05f);
                }
            }
            else
            {
                Slab(mb, frame, p, qd, gs, 0.03f, 0.08f, h - 0.05f);
                mb.Beam(frame, p + Vector3.up * 0.3f + gs * 0.04f, qd + Vector3.up * (h - 0.3f) + gs * 0.04f, 0.07f);    // the brace
                mb.Beam(frame, p + Vector3.up * 0.3f + gs * 0.04f, qd + Vector3.up * 0.3f + gs * 0.04f, 0.07f);
                mb.Beam(frame, p + Vector3.up * (h - 0.3f) + gs * 0.04f, qd + Vector3.up * (h - 0.3f) + gs * 0.04f, 0.07f);
            }
        }
    }
}
