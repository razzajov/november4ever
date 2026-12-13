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

        public static void Build(MeshBuilder mb, LotFenceSpec f, float y0)
        {
            if (f.A == null || f.B == null || f.A.Length < 2 || f.B.Length < 2) return;
            var a = new Vector3(f.A[0], y0, f.A[1]);
            var b = new Vector3(f.B[0], y0, f.B[1]);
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
                    case "gate": Gate(mb, r, a, dir, side, len, h, f.Of ?? "board", keep); break;
                }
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

        /// <summary>Six-foot board fence in eight-foot bays. Let go, it loses boards, then bays, and what is left leans.</summary>
        static void Board(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h, float keep, bool broken)
        {
            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 2.4f));
            float bay = len / bays;
            string wood = keep > 0.75f && !broken ? "fence" : Chance(r, 0.5f) ? "wood_grey" : "fence";
            float lean = (broken ? F(r, -0.22f, 0.22f) : F(r, -0.05f, 0.05f)) * (1.2f - keep);
            for (int i = 0; i <= bays; i++) Post(mb, wood, a + dir * (i * bay), h + 0.05f, 0.1f, side * lean * (i % 2 == 0 ? 1f : 0.6f));
            for (int i = 0; i < bays; i++)
            {
                var p = a + dir * (i * bay + 0.02f);
                var q = a + dir * ((i + 1) * bay - 0.02f);
                double roll = r.NextDouble();
                float gone = broken ? 0.28f : (1f - keep) * 0.12f;
                if (roll < gone)
                {
                    // The bay is down: a rail still hanging, or boards flat in the weeds.
                    if (Chance(r, 0.6f)) mb.Beam(wood, p + Vector3.up * F(r, 0.3f, 1.2f), q + Vector3.up * F(r, 0.05f, 0.5f), 0.07f);
                    if (Chance(r, 0.5f)) mb.QuadFacing(wood, p + side * 0.3f + Vector3.up * 0.05f, q + side * 0.4f + Vector3.up * 0.05f, q + side * 1.6f + Vector3.up * 0.08f, p + side * 1.4f + Vector3.up * 0.08f, Vector3.up);
                    continue;
                }
                float top = h - F(r, 0f, 0.06f), bl = lean * F(r, 0.6f, 1.1f);
                bool patch = roll > 0.9f && keep < 0.7f;
                Slab(mb, patch ? (Chance(r, 0.5f) ? "plywood" : "corrugated_rust") : wood, p, q, side, 0.03f, 0.06f, top, bl);
                mb.Beam(wood, p + Vector3.up * 0.45f - side * 0.04f, q + Vector3.up * 0.45f - side * 0.04f, 0.07f);
                mb.Beam(wood, p + Vector3.up * (top - 0.35f) - side * 0.04f + side * bl * 0.8f, q + Vector3.up * (top - 0.35f) - side * 0.04f + side * bl * 0.8f, 0.07f);
                // A board or two missing: a dark gap is drawn as a thin strip standing just proud.
                if (keep < 0.6f && Chance(r, 0.5f))
                {
                    float at = F(r, 0.2f, bay - 0.4f), wide = F(r, 0.12f, 0.3f);
                    var g0 = p + dir * at; var g1 = p + dir * (at + wide);
                    mb.QuadFacing("trim_dark", g0 + side * 0.02f + Vector3.up * 0.1f, g1 + side * 0.02f + Vector3.up * 0.1f, g1 + side * (0.02f + bl) + Vector3.up * (top - 0.05f), g0 + side * (0.02f + bl) + Vector3.up * (top - 0.05f), side);
                    mb.QuadFacing("trim_dark", g0 - side * 0.02f + Vector3.up * 0.1f, g1 - side * 0.02f + Vector3.up * 0.1f, g1 - side * (0.02f - bl) + Vector3.up * (top - 0.05f), g0 - side * (0.02f - bl) + Vector3.up * (top - 0.05f), -side);
                }
            }
        }

        static void ChainLink(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, float len, float h, float keep, bool wire)
        {
            var b = a + dir * len;
            var up = Vector3.up * h;
            float sagTop = keep < 0.4f ? F(r, 0.05f, 0.2f) : 0f;
            mb.Panel("chainlink", a, b, b + up, a + up, len / 1.1f, h / 1.1f);
            mb.Panel("chainlink", b, a, a + up, b + up, len / 1.1f, h / 1.1f);
            int posts = Mathf.Max(2, Mathf.RoundToInt(len / 2.8f) + 1);
            string steel = keep < 0.35f ? "rust" : "steel";
            for (int i = 0; i < posts; i++)
            {
                var p = Vector3.Lerp(a, b, i / (float)(posts - 1));
                Post(mb, steel, p, h + 0.06f, 0.06f, new Vector3(F(r, -1f, 1f), 0, F(r, -1f, 1f)) * (0.06f * (1f - keep)));
            }
            mb.Beam(steel, a + up, Vector3.Lerp(a, b, 0.5f) + up + Vector3.down * sagTop, 0.04f);
            mb.Beam(steel, Vector3.Lerp(a, b, 0.5f) + up + Vector3.down * sagTop, b + up, 0.04f);
            if (wire)
                for (int k = 1; k <= 3; k++) mb.Beam("wire", a + up + Vector3.up * (k * 0.12f), b + up + Vector3.up * (k * 0.12f), 0.015f);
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

        /// <summary>Privet, clipped square by the widow and grown out leggy by everyone else. It keeps some leaf in November.</summary>
        static void Hedge(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h, float keep)
        {
            float u = 0;
            while (u < len - 0.2f)
            {
                float run = Mathf.Min(len - u, F(r, 1.1f, 2.2f));
                if (keep < 0.5f && Chance(r, 0.18f)) { u += run; continue; }          // a gap where one died
                float top = h * (keep > 0.7f ? F(r, 0.96f, 1.04f) : F(r, 0.8f, 1.35f));
                float thick = keep > 0.7f ? F(r, 0.62f, 0.7f) : F(r, 0.5f, 0.95f);
                var p = a + dir * u + side * F(r, -0.04f, 0.04f);
                var q = a + dir * (u + run) + side * F(r, -0.04f, 0.04f);
                // Wide at the hip and narrower at the top, so it is not a green wall. Some lengths have gone brown.
                string leaf = keep < 0.6f && Chance(r, 0.2f) ? "hedge_brown" : "hedge";
                Slab(mb, leaf, p, q, side, thick, 0.12f, top * 0.72f);
                Slab(mb, leaf, p + dir * 0.06f, q - dir * 0.06f, side, thick * F(r, 0.55f, 0.75f), top * 0.72f, top);
                // Bare stems show at the foot.
                for (int k = 0; k < 3; k++)
                {
                    var s = Vector3.Lerp(p, q, F(r, 0.1f, 0.9f)) + side * F(r, -0.15f, 0.15f);
                    mb.Beam("bark", s, s + Vector3.up * 0.2f, 0.04f);
                }
                u += run;
            }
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

        /// <summary>A yard gate in the back fence: shut, or hanging open on one hinge.</summary>
        static void Gate(MeshBuilder mb, System.Random r, Vector3 a, Vector3 dir, Vector3 side, float len, float h, string of, float keep)
        {
            bool mesh = of.StartsWith("chain");
            string frame = mesh ? (keep < 0.35f ? "rust" : "steel") : of == "picket" ? "trim" : "wood_grey";
            Post(mb, frame, a, h + 0.1f, mesh ? 0.07f : 0.11f);
            Post(mb, frame, a + dir * len, h + 0.1f, mesh ? 0.07f : 0.11f);
            float open = keep < 0.5f ? F(r, 0.3f, 1.1f) : Chance(r, 0.25f) ? F(r, 0.15f, 0.5f) : 0f;
            var swing = (dir * Mathf.Cos(open) + side * Mathf.Sin(open) * (Chance(r, 0.5f) ? 1f : -1f)).normalized;
            var p = a + dir * 0.06f;
            var q = p + swing * (len - 0.12f);
            float drop = keep < 0.4f ? F(r, 0.04f, 0.12f) : 0f;                       // off its top hinge
            var qd = q + Vector3.down * drop;
            var gs = Vector3.Cross(Vector3.up, swing).normalized;
            if (mesh)
            {
                var up = Vector3.up * (h - 0.1f);
                mb.Panel("chainlink", p + Vector3.up * 0.1f, qd + Vector3.up * 0.1f, qd + up, p + up, len / 1.1f, h / 1.1f);
                mb.Panel("chainlink", qd + Vector3.up * 0.1f, p + Vector3.up * 0.1f, p + up, qd + up, len / 1.1f, h / 1.1f);
                mb.Beam(frame, p + Vector3.up * 0.1f, qd + Vector3.up * 0.1f, 0.04f);
                mb.Beam(frame, p + up, qd + up, 0.04f);
                mb.Beam(frame, qd + Vector3.up * 0.1f, qd + up, 0.04f);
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
