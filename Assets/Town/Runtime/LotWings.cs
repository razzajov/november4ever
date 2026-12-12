using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// What gets built on to a house or a shop over eighty years: a kitchen pushed out the back under a lean-to
    /// roof, a bay on the side wall, a brick chimney up the outside, a cellar door, back steps, a fire stair, the
    /// stair head on a flat roof. These are what stop a street of company houses being a row of boxes.
    /// All in the building's own space: x to its right, z out of its front (the back wall is at -Depth), y up from its floor line.
    /// </summary>
    public static class LotWings
    {
        static float F(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }
        static bool Chance(System.Random r, float p) { return r.NextDouble() < p; }
        static string Pick(System.Random r, params string[] of) { return of[r.Next(of.Length)]; }
        static string Glass(System.Random r) { return Chance(r, 0.08f) ? "win_board" : Chance(r, 0.35f) ? "win_blind_" + (1 + r.Next(2)) : "win_" + (1 + r.Next(5)); }

        /// <summary>Returns true when the piece is big enough to need a collider.</summary>
        public static bool Build(MeshBuilder mb, LotBuildingSpec b, LotWingSpec w, System.Random r)
        {
            switch (w.Kind)
            {
                case "addition": Addition(mb, b, w, r); return true;
                case "bay": Bay(mb, b, w, r); return true;
                case "chimney": Chimney(mb, w, r); return false;
                case "bulkhead": Bulkhead(mb, w, r); return true;
                case "back_steps": BackSteps(mb, w, r); return true;
                case "outside_stair": OutsideStair(mb, w, r); return true;
                case "fire_stair": FireStair(mb, b, w, r); return false;
                case "roof_hut": RoofHut(mb, w, r); return false;
                case "roof_stack": RoofStack(mb, w, r); return false;
            }
            return false;
        }

        static void WindowZ(MeshBuilder mb, System.Random r, float cx, float w, float sill, float top, float z, bool facePlusZ, bool brick)
        {
            float s = facePlusZ ? 1f : -1f, x0 = cx - w * 0.5f, x1 = cx + w * 0.5f;
            string glass = Glass(r);
            if (facePlusZ) mb.PanelFront(glass, x0, x1, sill, top, z + 0.012f); else mb.PanelBack(glass, x0, x1, sill, top, z - 0.012f);
            string trim = brick ? "stone" : "trim";
            float za = Mathf.Min(z, z + s * 0.05f), zb = Mathf.Max(z, z + s * 0.05f);
            mb.Box(trim, new Vector3(x0 - 0.1f, top, za), new Vector3(x1 + 0.1f, top + 0.12f, zb));
            mb.Box(trim, new Vector3(x0 - 0.12f, sill - 0.07f, Mathf.Min(z, z + s * 0.08f)), new Vector3(x1 + 0.12f, sill, Mathf.Max(z, z + s * 0.08f)));
            if (!brick)
            {
                mb.Box(trim, new Vector3(x0 - 0.085f, sill, za), new Vector3(x0, top, zb));
                mb.Box(trim, new Vector3(x1, sill, za), new Vector3(x1 + 0.085f, top, zb));
            }
        }

        static void WindowX(MeshBuilder mb, System.Random r, float x, bool plusX, float cz, float w, float sill, float top, bool brick)
        {
            float s = plusX ? 1f : -1f, z0 = cz - w * 0.5f, z1 = cz + w * 0.5f;
            mb.PanelSide(Glass(r), x + s * 0.012f, z0, z1, sill, top, plusX);
            string trim = brick ? "stone" : "trim";
            float xa = Mathf.Min(x, x + s * 0.05f), xb = Mathf.Max(x, x + s * 0.05f);
            mb.Box(trim, new Vector3(xa, top, z0 - 0.1f), new Vector3(xb, top + 0.12f, z1 + 0.1f));
            mb.Box(trim, new Vector3(Mathf.Min(x, x + s * 0.08f), sill - 0.07f, z0 - 0.12f), new Vector3(Mathf.Max(x, x + s * 0.08f), sill, z1 + 0.12f));
            if (!brick)
            {
                mb.Box(trim, new Vector3(xa, sill, z0 - 0.085f), new Vector3(xb, top, z0));
                mb.Box(trim, new Vector3(xa, sill, z1), new Vector3(xb, top, z1 + 0.085f));
            }
        }

        static void DoorZ(MeshBuilder mb, System.Random r, float cx, float fl, float z, bool facePlusZ)
        {
            string door = Chance(r, 0.3f) ? "door_steel" : "door_house_" + (1 + r.Next(2));
            if (facePlusZ) mb.PanelFront(door, cx - 0.45f, cx + 0.45f, fl, fl + 2.03f, z + 0.015f); else mb.PanelBack(door, cx - 0.45f, cx + 0.45f, fl, fl + 2.03f, z - 0.015f);
            float s = facePlusZ ? 1f : -1f;
            mb.Box("trim", new Vector3(cx - 0.53f, fl + 2.03f, Mathf.Min(z, z + s * 0.05f)), new Vector3(cx + 0.53f, fl + 2.13f, Mathf.Max(z, z + s * 0.05f)));
        }

        /// <summary>A room pushed out of the back (or the side) of the building under its own roof.</summary>
        static void Addition(MeshBuilder mb, LotBuildingSpec b, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1), h = w.Height;
            string wall = string.IsNullOrEmpty(w.Wall) ? "siding_grey" : w.Wall;
            bool brick = wall.StartsWith("brick") || wall == "block" || wall == "stucco";
            float fl = brick ? 0.15f : F(r, 0.3f, 0.5f);
            bool behind = (z0 + z1) * 0.5f < -b.Depth + 0.8f;
            float sx = (x0 + x1) * 0.5f >= 0 ? 1f : -1f;
            float wide = x1 - x0, deep = z1 - z0;
            // It was built by somebody's brother-in-law: not quite plumb, not quite level.
            float lean = F(r, -0.012f, 0.012f), dip = F(r, 0.0f, 0.06f);
            float mx = (x0 + x1) * 0.5f;
            mb.Warp = q =>
            {
                if (q.y > fl) { q.x += (q.y - fl) * lean; if (behind) q.y -= dip * Mathf.Clamp01((z1 - q.z) / Mathf.Max(0.5f, deep)); }
                return q;
            };
            mb.Box("block", new Vector3(x0 - 0.03f, -2.5f, z0 - 0.03f), new Vector3(x1 + 0.03f, fl, z1 + 0.03f));
            mb.Box(wall, new Vector3(x0, fl, z0), new Vector3(x1, h, z1));
            string roofMat = Pick(r, "roof", "tarpaper", "roof_brown", "tarpaper", "corrugated_rust");
            float o = 0.22f;
            string roof = string.IsNullOrEmpty(w.Roof) ? "shed" : w.Roof;
            if (roof == "gable" && !behind) roof = "shed";
            if (roof == "flat")
            {
                mb.Box("roof_flat", new Vector3(x0 - 0.06f, h, z0 - 0.06f), new Vector3(x1 + 0.06f, h + 0.1f, z1 + 0.06f));
                if (brick)
                {
                    float c = 0.28f;
                    mb.Box(wall, new Vector3(x0, h, z0), new Vector3(x1, h + c, z0 + 0.2f));
                    mb.Box(wall, new Vector3(x0, h, z0), new Vector3(x0 + 0.2f, h + c, z1));
                    mb.Box(wall, new Vector3(x1 - 0.2f, h, z0), new Vector3(x1, h + c, z1));
                    mb.Box("stone", new Vector3(x0 - 0.04f, h + c, z0 - 0.04f), new Vector3(x1 + 0.04f, h + c + 0.06f, z0 + 0.24f));
                }
            }
            else if (roof == "gable")
            {
                float rise = wide * 0.5f * F(r, 0.55f, 0.75f);
                var ridgeA = new Vector3(mx, h + rise, z1);
                var ridgeB = new Vector3(mx, h + rise, z0 - o);
                mb.QuadFacing(roofMat, new Vector3(x0 - o, h - 0.06f, z1), ridgeA, ridgeB, new Vector3(x0 - o, h - 0.06f, z0 - o), new Vector3(-1, 1, 0));
                mb.QuadFacing(roofMat, new Vector3(x1 + o, h - 0.06f, z1), ridgeA, ridgeB, new Vector3(x1 + o, h - 0.06f, z0 - o), new Vector3(1, 1, 0));
                mb.TriFacing(wall, new Vector3(x0, h, z0), new Vector3(x1, h, z0), new Vector3(mx, h + rise, z0), Vector3.back);
                mb.Box("trim", new Vector3(x0 - o, h - 0.16f, z0 - o - 0.02f), new Vector3(x0 - o + 0.04f, h - 0.04f, z1));
                mb.Box("trim", new Vector3(x1 + o - 0.04f, h - 0.16f, z0 - o - 0.02f), new Vector3(x1 + o, h - 0.04f, z1));
            }
            else if (behind)
            {
                // Lean-to: high against the house, low at the yard.
                float rise = Mathf.Min(1.2f, deep * F(r, 0.22f, 0.32f));
                mb.QuadFacing(roofMat, new Vector3(x0 - o, h + rise, z1), new Vector3(x1 + o, h + rise, z1), new Vector3(x1 + o, h - 0.06f, z0 - o), new Vector3(x0 - o, h - 0.06f, z0 - o), Vector3.up);
                mb.TriFacing(wall, new Vector3(x0, h, z0), new Vector3(x0, h, z1), new Vector3(x0, h + rise, z1), Vector3.left);
                mb.TriFacing(wall, new Vector3(x1, h, z0), new Vector3(x1, h, z1), new Vector3(x1, h + rise, z1), Vector3.right);
                mb.Box("trim", new Vector3(x0 - o, h - 0.2f, z0 - o - 0.03f), new Vector3(x1 + o, h - 0.05f, z0 - o));
            }
            else
            {
                float xi = sx > 0 ? x0 : x1, xo = sx > 0 ? x1 : x0;
                float rise = Mathf.Min(1.2f, wide * F(r, 0.22f, 0.32f));
                mb.QuadFacing(roofMat, new Vector3(xi, h + rise, z0 - o), new Vector3(xi, h + rise, z1 + o), new Vector3(xo + sx * o, h - 0.06f, z1 + o), new Vector3(xo + sx * o, h - 0.06f, z0 - o), Vector3.up);
                mb.TriFacing(wall, new Vector3(xo, h, z0), new Vector3(xi, h, z0), new Vector3(xi, h + rise, z0), Vector3.back);
                mb.TriFacing(wall, new Vector3(xo, h, z1), new Vector3(xi, h, z1), new Vector3(xi, h + rise, z1), Vector3.forward);
            }

            // Openings: a back door with a window beside it, or the door round the side.
            float sill = fl + 1.0f, top = Mathf.Min(fl + 2.15f, h - 0.25f);
            if (behind)
            {
                if (wide >= 2.7f)
                {
                    float dx = Chance(r, 0.5f) ? x0 + 0.75f : x1 - 0.75f;
                    DoorZ(mb, r, dx, fl, z0, false);
                    WindowZ(mb, r, dx < mx ? x1 - 0.85f : x0 + 0.85f, Mathf.Min(0.9f, wide - 1.9f), sill, top, z0, false, brick);
                    mb.Box(Chance(r, 0.5f) ? "concrete" : "wood_grey", new Vector3(dx - 0.6f, -2.0f, z0 - 0.75f), new Vector3(dx + 0.6f, fl - 0.02f, z0));
                    mb.Box("concrete", new Vector3(dx - 0.6f, -2.0f, z0 - 1.05f), new Vector3(dx + 0.6f, fl * 0.5f, z0 - 0.75f));
                }
                else WindowZ(mb, r, mx, Mathf.Min(0.8f, wide - 0.6f), sill, top, z0, false, brick);
                if (deep >= 2.4f) WindowX(mb, r, Chance(r, 0.5f) ? x0 : x1, false, (z0 + z1) * 0.5f, 0.7f, sill + 0.1f, top, brick);
                if (deep >= 2.4f && Chance(r, 0.5f)) WindowX(mb, r, x1, true, (z0 + z1) * 0.5f, 0.7f, sill + 0.1f, top, brick);
                if (h > 4.4f) WindowZ(mb, r, mx, Mathf.Min(0.85f, wide - 0.8f), fl + 3.6f, Mathf.Min(fl + 4.7f, h - 0.3f), z0, false, brick);
            }
            else
            {
                float xo = sx > 0 ? x1 : x0;
                WindowX(mb, r, xo, sx > 0, (z0 + z1) * 0.5f, Mathf.Min(0.9f, deep - 0.8f), sill, top, brick);
            }
            // A stove pipe through the roof.
            if (roof != "flat" && Chance(r, 0.4f))
            {
                var foot = new Vector3(F(r, x0 + 0.4f, x1 - 0.4f), h, F(r, z0 + 0.4f, z1 - 0.4f));
                mb.Prism("metal_dark", foot, 0.07f, F(r, 1.3f, 1.9f), 5);
                mb.Prism("metal_dark", foot + Vector3.up * 1.3f, 0.12f, 0.08f, 5);
            }
            mb.Warp = null;
        }

        /// <summary>A bay window on a side wall, one storey or two.</summary>
        static void Bay(MeshBuilder mb, LotBuildingSpec b, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1);
            float s = w.Side >= 0 ? 1f : -1f, xi = s > 0 ? x0 : x1, xo = s > 0 ? x1 : x0;
            float h = Mathf.Min(w.Height, b.Height - 0.3f), fl = 0.45f;
            string wall = string.IsNullOrEmpty(w.Wall) ? "siding_grey" : w.Wall;
            bool brick = wall.StartsWith("brick");
            mb.Box("block", new Vector3(x0, -2.5f, z0 + 0.05f), new Vector3(x1, fl, z1 - 0.05f));
            mb.Box(wall, new Vector3(x0, fl, z0), new Vector3(x1, h, z1));
            string roofMat = Pick(r, "roof", "roof_brown", "tarpaper");
            float o = 0.15f, rise = 0.45f;
            mb.QuadFacing(roofMat, new Vector3(xi, h + rise, z0 - o), new Vector3(xi, h + rise, z1 + o), new Vector3(xo + s * o, h - 0.04f, z1 + o), new Vector3(xo + s * o, h - 0.04f, z0 - o), Vector3.up);
            mb.TriFacing(wall, new Vector3(xo, h, z0), new Vector3(xi, h, z0), new Vector3(xi, h + rise, z0), Vector3.back);
            mb.TriFacing(wall, new Vector3(xo, h, z1), new Vector3(xi, h, z1), new Vector3(xi, h + rise, z1), Vector3.forward);
            mb.Box("trim", new Vector3(Mathf.Min(xo, xo + s * o), h - 0.16f, z0 - o), new Vector3(Mathf.Max(xo, xo + s * o), h - 0.04f, z1 + o));
            float cz = (z0 + z1) * 0.5f, depth = x1 - x0;
            for (float sill = fl + 0.75f; sill + 1.3f < h; sill += 2.85f)
            {
                WindowX(mb, r, xo, s > 0, cz, Mathf.Min(1.25f, z1 - z0 - 0.9f), sill, sill + 1.45f, brick);
                if (depth > 0.7f)
                {
                    float cx = (x0 + x1) * 0.5f;
                    WindowZ(mb, r, cx, depth - 0.34f, sill, sill + 1.45f, z1, true, brick);
                    WindowZ(mb, r, cx, depth - 0.34f, sill, sill + 1.45f, z0, false, brick);
                }
            }
        }

        /// <summary>A chimney up the outside of a side wall, standing clear above the eave.</summary>
        static void Chimney(MeshBuilder mb, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1), h = w.Height;
            string wall = string.IsNullOrEmpty(w.Wall) ? "brick_red" : w.Wall;
            float lean = F(r, -0.01f, 0.01f);
            mb.Warp = q => { q.z += Mathf.Max(0, q.y - 3f) * lean; return q; };
            float shoulder = F(r, 1.9f, 2.6f);
            mb.Box(wall, new Vector3(x0, -2.5f, z0 - 0.22f), new Vector3(x1, shoulder, z1 + 0.22f));
            mb.Box(wall, new Vector3(x0, shoulder, z0), new Vector3(x1, h, z1));
            mb.Box("stone", new Vector3(x0 - 0.05f, h, z0 - 0.05f), new Vector3(x1 + 0.05f, h + 0.07f, z1 + 0.05f));
            if (Chance(r, 0.6f)) mb.Prism("brick_brown", new Vector3((x0 + x1) * 0.5f, h + 0.07f, (z0 + z1) * 0.5f), 0.11f, 0.3f, 6, 0.09f);
            mb.Warp = null;
        }

        /// <summary>Sloped cellar doors against the wall.</summary>
        static void Bulkhead(MeshBuilder mb, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1);
            float s = w.Side >= 0 ? 1f : -1f, xi = s > 0 ? x0 : x1, xo = s > 0 ? x1 : x0;
            float hi = w.Height > 0.3f ? w.Height : 0.75f, lo = 0.18f, yb = -2.0f;
            string doors = Pick(r, "wood_grey", "rust", "metal_dark", "door_green");
            mb.QuadFacing("block", new Vector3(xi, yb, z0), new Vector3(xo, yb, z0), new Vector3(xo, lo, z0), new Vector3(xi, hi, z0), Vector3.back);
            mb.QuadFacing("block", new Vector3(xi, yb, z1), new Vector3(xo, yb, z1), new Vector3(xo, lo, z1), new Vector3(xi, hi, z1), Vector3.forward);
            mb.QuadFacing("block", new Vector3(xo, yb, z0), new Vector3(xo, yb, z1), new Vector3(xo, lo, z1), new Vector3(xo, lo, z0), new Vector3(s, 0, 0));
            mb.QuadFacing(doors, new Vector3(xi, hi + 0.02f, z0 + 0.06f), new Vector3(xi, hi + 0.02f, z1 - 0.06f), new Vector3(xo, lo + 0.02f, z1 - 0.06f), new Vector3(xo, lo + 0.02f, z0 + 0.06f), Vector3.up);
            float mz = (z0 + z1) * 0.5f;
            mb.QuadFacing("trim_dark", new Vector3(xi, hi + 0.03f, mz - 0.015f), new Vector3(xi, hi + 0.03f, mz + 0.015f), new Vector3(xo, lo + 0.03f, mz + 0.015f), new Vector3(xo, lo + 0.03f, mz - 0.015f), Vector3.up);
        }

        /// <summary>Three steps down from a back door.</summary>
        static void BackSteps(MeshBuilder mb, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1);
            string mat = Chance(r, 0.5f) ? "concrete" : "wood_grey";
            float top = F(r, 0.42f, 0.55f), d3 = (z1 - z0) / 3f;
            for (int i = 0; i < 3; i++)
                mb.Box(mat, new Vector3(x0, -2.0f, z1 - (i + 1) * d3), new Vector3(x1, top - i * top / 3f, z1 - i * d3));
            if (Chance(r, 0.6f))
            {
                float x = Chance(r, 0.5f) ? x0 + 0.04f : x1 - 0.04f;
                mb.Beam("metal_dark", new Vector3(x, top, z1 - 0.1f), new Vector3(x, top + 0.9f, z1 - 0.1f), 0.04f);
                mb.Beam("metal_dark", new Vector3(x, top / 3f, z0 + 0.1f), new Vector3(x, top / 3f + 0.9f, z0 + 0.1f), 0.04f);
                mb.Beam("metal_dark", new Vector3(x, top + 0.9f, z1 - 0.1f), new Vector3(x, top / 3f + 0.9f, z0 + 0.1f), 0.04f);
            }
        }

        /// <summary>A wooden stair up the outside to a door on the floor above: the house was cut into flats.</summary>
        static void OutsideStair(MeshBuilder mb, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1);
            float top = w.Height > 1f ? w.Height : 3.0f;
            bool alongZ = z1 - z0 >= x1 - x0;
            float run = (alongZ ? z1 - z0 : x1 - x0) - 1.1f;
            int n = Mathf.Max(6, Mathf.RoundToInt(top / 0.2f));
            for (int i = 0; i < n; i++)
            {
                float t0 = i / (float)n, t1 = (i + 1) / (float)n, y = top * t1;
                if (alongZ) mb.Box("wood_grey", new Vector3(x0, y - 0.05f, z0 + run * t0), new Vector3(x1, y, z0 + run * t1 + 0.03f));
                else mb.Box("wood_grey", new Vector3(x0 + run * t0, y - 0.05f, z0), new Vector3(x0 + run * t1 + 0.03f, y, z1));
            }
            Vector3 la = alongZ ? new Vector3(x0, top - 0.08f, z0 + run) : new Vector3(x0 + run, top - 0.08f, z0);
            mb.Box("wood_grey", la, new Vector3(x1, top, z1));
            Vector3[] posts = alongZ
                ? new[] { new Vector3(x0 + 0.05f, 0, z1 - 0.05f), new Vector3(x1 - 0.05f, 0, z1 - 0.05f), new Vector3(x0 + 0.05f, 0, z0 + run), new Vector3(x1 - 0.05f, 0, z0 + run) }
                : new[] { new Vector3(x1 - 0.05f, 0, z0 + 0.05f), new Vector3(x1 - 0.05f, 0, z1 - 0.05f), new Vector3(x0 + run, 0, z0 + 0.05f), new Vector3(x0 + run, 0, z1 - 0.05f) };
            foreach (var p in posts) mb.Beam("wood_grey", p + Vector3.down * 1.5f, p + Vector3.up * (top + 0.95f), 0.1f);
            // Stringers and a hand rail down the open side.
            Vector3 foot = alongZ ? new Vector3(x0 + 0.04f, 0, z0) : new Vector3(x0, 0, z0 + 0.04f);
            Vector3 head = alongZ ? new Vector3(x0 + 0.04f, top, z0 + run) : new Vector3(x0 + run, top, z0 + 0.04f);
            mb.Beam("wood_grey", foot, head, 0.14f);
            mb.Beam("wood_grey", foot + Vector3.up * 0.95f, head + Vector3.up * 0.95f, 0.06f);
            Vector3 over = alongZ ? new Vector3(x1 - x0 - 0.08f, 0, 0) : new Vector3(0, 0, z1 - z0 - 0.08f);
            mb.Beam("wood_grey", foot + over, head + over, 0.14f);
            mb.Beam("wood_grey", posts[0] + Vector3.up * (top + 0.95f), posts[1] + Vector3.up * (top + 0.95f), 0.06f);
        }

        /// <summary>Steel landings and ladders down the back of a Mill Street building.</summary>
        static void FireStair(MeshBuilder mb, LotBuildingSpec b, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1);
            string steel = Chance(r, 0.5f) ? "metal_dark" : "rust";
            int floors = Mathf.Max(1, b.Storeys - 1);
            float prev = 0;
            for (int i = 0; i < floors; i++)
            {
                float y = 3.35f + i * 3.1f;
                mb.Box(steel, new Vector3(x0, y - 0.05f, z0), new Vector3(x1, y, z1));
                foreach (float x in new[] { x0 + 0.03f, x1 - 0.03f })
                {
                    mb.Beam(steel, new Vector3(x, y, z0 + 0.03f), new Vector3(x, y + 1.0f, z0 + 0.03f), 0.04f);
                    mb.Beam(steel, new Vector3(x, y + 1.0f, z0 + 0.03f), new Vector3(x, y + 1.0f, z1), 0.035f);
                    mb.Beam(steel, new Vector3(x, y + 0.5f, z0 + 0.03f), new Vector3(x, y + 0.5f, z1), 0.025f);
                    mb.Beam(steel, new Vector3(x, y - 0.05f, z0 + 0.1f), new Vector3(x, y - 0.9f, z1), 0.04f);       // bracket back to the wall
                }
                mb.Beam(steel, new Vector3(x0, y + 1.0f, z0 + 0.03f), new Vector3(x1, y + 1.0f, z0 + 0.03f), 0.035f);
                mb.Beam(steel, new Vector3(x0, y + 0.5f, z0 + 0.03f), new Vector3(x1, y + 0.5f, z0 + 0.03f), 0.025f);
                // The door or window that gives on to it.
                mb.PanelBack("door_steel", (x0 + x1) * 0.5f - 0.42f, (x0 + x1) * 0.5f + 0.42f, y, y + 2.0f, z1 - 0.015f);
                if (i > 0)
                {
                    // A flight down to the landing below.
                    Vector3 a = new Vector3(x0 + 0.25f, prev, z0 + 0.2f), c = new Vector3(x1 - 0.25f, y, z0 + 0.2f);
                    mb.Beam(steel, a, c, 0.07f);
                    mb.Beam(steel, a + Vector3.forward * 0.6f, c + Vector3.forward * 0.6f, 0.07f);
                    mb.Beam(steel, a + Vector3.up * 0.9f, c + Vector3.up * 0.9f, 0.03f);
                    for (int k = 1; k < 9; k++)
                    {
                        var p = Vector3.Lerp(a, c, k / 9f);
                        mb.Box(steel, p + new Vector3(-0.12f, -0.015f, 0), p + new Vector3(0.12f, 0.015f, 0.6f));
                    }
                }
                prev = y;
            }
            // The drop ladder, pulled up out of reach.
            float lx = x1 - 0.35f, top = 3.35f, foot = F(r, 2.1f, 2.5f);
            mb.Beam(steel, new Vector3(lx - 0.2f, foot, z0 + 0.06f), new Vector3(lx - 0.2f, top + 1.0f, z0 + 0.06f), 0.035f);
            mb.Beam(steel, new Vector3(lx + 0.2f, foot, z0 + 0.06f), new Vector3(lx + 0.2f, top + 1.0f, z0 + 0.06f), 0.035f);
            for (float y = foot + 0.15f; y < top; y += 0.3f) mb.Beam(steel, new Vector3(lx - 0.2f, y, z0 + 0.06f), new Vector3(lx + 0.2f, y, z0 + 0.06f), 0.025f);
        }

        /// <summary>The stair head on a flat roof: a brick or tar-paper hut with a steel door.</summary>
        static void RoofHut(MeshBuilder mb, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1), h = w.Height;
            string wall = string.IsNullOrEmpty(w.Wall) ? "brick_brown" : w.Wall;
            float up = F(r, 2.0f, 2.5f);
            mb.Box(wall, new Vector3(x0, h - 0.4f, z0), new Vector3(x1, h + up, z1));
            // Its roof slopes back from the door.
            mb.QuadFacing("roof_flat", new Vector3(x0 - 0.1f, h + up + 0.25f, z1 + 0.1f), new Vector3(x1 + 0.1f, h + up + 0.25f, z1 + 0.1f), new Vector3(x1 + 0.1f, h + up + 0.02f, z0 - 0.1f), new Vector3(x0 - 0.1f, h + up + 0.02f, z0 - 0.1f), Vector3.up);
            mb.TriFacing(wall, new Vector3(x0, h + up, z0), new Vector3(x0, h + up, z1), new Vector3(x0, h + up + 0.25f, z1), Vector3.left);
            mb.TriFacing(wall, new Vector3(x1, h + up, z0), new Vector3(x1, h + up, z1), new Vector3(x1, h + up + 0.25f, z1), Vector3.right);
            mb.QuadFacing(wall, new Vector3(x0, h + up, z1), new Vector3(x1, h + up, z1), new Vector3(x1, h + up + 0.25f, z1), new Vector3(x0, h + up + 0.25f, z1), Vector3.forward);
            mb.PanelBack("door_steel", (x0 + x1) * 0.5f - 0.42f, (x0 + x1) * 0.5f + 0.42f, h + 0.1f, h + 2.0f, z0 - 0.015f);
            if (Chance(r, 0.5f)) mb.Prism("metal", new Vector3(x1 + 0.6f, h, (z0 + z1) * 0.5f), 0.22f, 0.9f, 6, 0.3f);   // a vent cowl beside it
        }

        static void RoofStack(MeshBuilder mb, LotWingSpec w, System.Random r)
        {
            float x0 = Mathf.Min(w.X0, w.X1), x1 = Mathf.Max(w.X0, w.X1), z0 = Mathf.Min(w.Z0, w.Z1), z1 = Mathf.Max(w.Z0, w.Z1), h = w.Height;
            string wall = string.IsNullOrEmpty(w.Wall) ? "brick_brown" : w.Wall;
            float up = F(r, 1.2f, 2.0f);
            mb.Box(wall, new Vector3(x0, h - 0.5f, z0), new Vector3(x1, h + up, z1));
            mb.Box("stone", new Vector3(x0 - 0.05f, h + up, z0 - 0.05f), new Vector3(x1 + 0.05f, h + up + 0.07f, z1 + 0.05f));
            mb.Prism("brick_brown", new Vector3((x0 + x1) * 0.5f, h + up + 0.07f, (z0 + z1) * 0.5f), 0.1f, 0.28f, 6, 0.08f);
        }
    }
}
