using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The Millrace, outside and in, after two photographs (Docs/LookPass/refs).
    /// Outside is Jack's Bar on Pittsburgh's South Side: a brick walk-up whose ground floor was closed in years ago
    /// behind painted board, with two long round-ended windows full of beer signs, a glass-block entry set back under
    /// a shingled awning, a steel door at one end for the rooms upstairs, a glass-block panel at the other, dead neon
    /// tubing along the band, conduit and meter boxes strung across the brick, and a fire escape.
    /// Inside is the Broadalbin Hotel bar: one long worn wooden bar with the bottles behind it, a dark pressed-tin
    /// ceiling with a boxed beam, small globe lights, panelling to the waist and smoke-yellow plaster above it hung
    /// with framed pictures, tables along the far wall.
    /// The room is kept low and short of the back of the building so it stays a close, crowded place.
    /// Nothing here is quite level or evenly spaced on purpose. The strip behind the steel door (StairX0 to the end
    /// wall, StairZ0 to the front) is walled off and left empty for the stair up to Hank's rooms.
    /// </summary>
    public static partial class BuildingBuilder
    {
        const float BarRecess = 0.85f;      // how far the street door stands back from the sidewalk
        const float BarStairDepth = 6.25f;  // how far back the stair strip runs from the front wall

        struct BarHole
        {
            public float X0, X1, Y0, Y1;
            public BarHole(float x0, float x1, float y0, float y1) { X0 = x0; X1 = x1; Y0 = y0; Y1 = y1; }
        }

        /// <summary>The openings in the Millrace's ground-floor front, in order from -x to +x: glass block, window, entry, window, steel door.</summary>
        static BarHole[] BarOpenings(float hw, float dx)
        {
            return new[]
            {
                new BarHole(-hw + 0.5f, -hw + 1.9f, 0.9f, 2.5f),
                new BarHole(dx - 5.15f, dx - 2.35f, 1.18f, 2.46f),
                new BarHole(dx - 0.95f, dx + 0.95f, 0f, 2.5f),
                new BarHole(dx + 2.25f, dx + 5.1f, 1.22f, 2.5f),
                new BarHole(hw - 1.45f, hw - 0.5f, 0f, 2.1f),
            };
        }

        /// <summary>A slab of wall between two z planes with rectangular openings cut through it. Openings must not overlap in x.</summary>
        static void WallWithHoles(MeshBuilder mb, string mat, float x0, float x1, float y0, float y1, float z0, float z1, BarHole[] holes)
        {
            float x = x0;
            foreach (var hole in holes)
            {
                float a = Mathf.Max(hole.X0, x0), b = Mathf.Min(hole.X1, x1), lo = Mathf.Max(hole.Y0, y0), hi = Mathf.Min(hole.Y1, y1);
                if (b <= a || hi <= lo) continue;
                mb.Box(mat, new Vector3(x, y0, z0), new Vector3(a, y1, z1));
                mb.Box(mat, new Vector3(a, y0, z0), new Vector3(b, lo, z1));
                mb.Box(mat, new Vector3(a, hi, z0), new Vector3(b, y1, z1));
                x = b;
            }
            mb.Box(mat, new Vector3(x, y0, z0), new Vector3(x1, y1, z1));
        }

        /// <summary>A picture hung on a wall a few degrees off level. The wall is a plane of constant x (side) or constant z.</summary>
        static void Hung(MeshBuilder mb, string picture, bool sideWall, float plane, float along, float y, float w, float h, float tiltDeg, bool facingPositive)
        {
            float c = Mathf.Cos(tiltDeg * Mathf.Deg2Rad), s = Mathf.Sin(tiltDeg * Mathf.Deg2Rad);
            var corner = new Vector3[4];
            // bottom left, bottom right, top right, top left, as the viewer sees them
            float[] us = { -w * 0.5f, w * 0.5f, w * 0.5f, -w * 0.5f }, vs = { -h * 0.5f, -h * 0.5f, h * 0.5f, h * 0.5f };
            for (int i = 0; i < 4; i++)
            {
                float u = us[i] * c - vs[i] * s, v = us[i] * s + vs[i] * c;
                // The viewer's right is +z on a wall facing +x, -z facing -x, -x facing +z, +x facing -z.
                if (sideWall) corner[i] = new Vector3(plane, y + v, along + (facingPositive ? u : -u));
                else corner[i] = new Vector3(along + (facingPositive ? -u : u), y + v, plane);
            }
            mb.Panel(picture, corner[0], corner[1], corner[2], corner[3]);
        }

        static void MillraceFront(MeshBuilder mb, BuildingPlan p, float groundH, float upperH)
        {
            float hw = p.Width * 0.5f, h = p.Height;
            p.Doors[0] = Mathf.Clamp(p.Doors[0], -2f, 2f);
            float dx = p.Doors[0];
            string brick = p.Wall;
            var holes = BarOpenings(hw, dx);
            BarHole block = holes[0], winB = holes[1], entry = holes[2], winA = holes[3], steel = holes[4];

            // ---- The brick front, ground floor, and the board it was closed in with ----
            WallWithHoles(mb, brick, -hw, hw, 0, groundH, -Wall, 0, holes);
            const float skin = 0.05f, baseTop = 0.78f, panelTop = 2.82f;
            float bandTop = Mathf.Min(groundH - 0.08f, 3.46f), c0 = -hw + 0.32f, c1 = hw - 0.3f;
            WallWithHoles(mb, "bar_base", c0, c1, 0, baseTop, 0, skin + 0.02f, holes);
            WallWithHoles(mb, "bar_panel", c0, c1, baseTop, panelTop, 0, skin, holes);
            mb.Box("bar_base", new Vector3(c0, panelTop, 0), new Vector3(c1, bandTop, skin + 0.015f));
            mb.Box("trim_dark", new Vector3(c0 - 0.03f, bandTop, 0), new Vector3(c1 + 0.03f, bandTop + 0.07f, skin + 0.06f));
            // One sheet was replaced and never painted; another has started to come away at the bottom.
            mb.Box("plywood", new Vector3(dx - 2.2f, baseTop, skin), new Vector3(dx - 1.02f, 2.05f, skin + 0.012f));
            mb.QuadFacing("bar_panel", new Vector3(c1 - 2.6f, baseTop + 0.02f, skin + 0.045f), new Vector3(c1 - 1.5f, baseTop, skin + 0.012f),
                new Vector3(c1 - 1.5f, 1.9f, skin + 0.004f), new Vector3(c1 - 2.6f, 1.9f, skin + 0.004f), Vector3.forward);

            // Slogans painted on the board by hand, a long time ago.
            mb.PanelFront("ghost_bar_2", winA.X0 + 0.1f, winA.X1 - 0.1f, baseTop + 0.03f, winA.Y0 - 0.1f, skin + 0.008f);
            mb.PanelFront("ghost_bar_1", winB.X0 + 0.2f, winB.X1 - 0.3f, baseTop + 0.03f, winB.Y0 - 0.1f, skin + 0.008f);

            // ---- The two long windows, black inside and crowded with beer signs ----
            mb.Box("trim_dark", new Vector3(winA.X0, winA.Y0, -Wall + 0.01f), new Vector3(winA.X1, winA.Y1, -0.07f));
            mb.PanelFront("win_bar_1", winA.X0, winA.X1, winA.Y0, winA.Y1, -0.065f);
            mb.Box("trim_dark", new Vector3(winB.X0, winB.Y0, -Wall + 0.01f), new Vector3(winB.X1, winB.Y1, -0.07f));
            mb.PanelFront("win_bar_2", winB.X0, winB.X1, winB.Y0, winB.Y1, -0.065f);
            mb.Box("bar_base", new Vector3(winA.X0 - 0.06f, winA.Y0 - 0.07f, 0), new Vector3(winA.X1 + 0.06f, winA.Y0, skin + 0.07f));
            mb.Box("bar_base", new Vector3(winB.X0 - 0.06f, winB.Y0 - 0.07f, 0), new Vector3(winB.X1 + 0.06f, winB.Y0, skin + 0.07f));

            // ---- Glass block at the far end ----
            mb.Box("glass_block", new Vector3(block.X0, block.Y0, -0.2f), new Vector3(block.X1, block.Y1, -0.03f));
            mb.Box("trim_dark", new Vector3(block.X0 - 0.04f, block.Y0 - 0.06f, 0), new Vector3(block.X1 + 0.04f, block.Y0, skin + 0.05f));

            // ---- The steel door to the rooms upstairs, with a notice taped to it ----
            mb.Box("trim_dark", new Vector3(steel.X0, 0, -0.2f), new Vector3(steel.X1, steel.Y1, -0.12f));
            mb.PanelFront("door_steel", steel.X0, steel.X1, 0, steel.Y1, -0.115f);
            mb.PanelBack("door_steel", steel.X0, steel.X1, 0, steel.Y1, -0.205f);
            Hung(mb, "poster_bar_notice", false, -0.11f, (steel.X0 + steel.X1) * 0.5f + 0.05f, 1.48f, 0.3f, 0.3f, -5f, true);
            mb.Box("concrete", new Vector3(steel.X0 - 0.1f, -p.Curb, 0), new Vector3(steel.X1 + 0.1f, 0.05f, 0.22f));
            mb.Box("metal_dark", new Vector3(steel.X0 + 0.3f, steel.Y1 + 0.28f, skin), new Vector3(steel.X0 + 0.62f, steel.Y1 + 0.42f, skin + 0.2f));   // a lamp over it
            mb.Box("light", new Vector3(steel.X0 + 0.34f, steel.Y1 + 0.25f, skin + 0.04f), new Vector3(steel.X0 + 0.58f, steel.Y1 + 0.28f, skin + 0.18f));

            // ---- The entry: set back between glass-block cheeks, a step, a shingled awning over it ----
            float ex0 = entry.X0, ex1 = entry.X1, cheek = 0.12f, zr = -BarRecess;
            mb.Box("glass_block", new Vector3(ex0, 0, zr - Wall), new Vector3(ex0 + cheek, entry.Y1, skin));
            mb.Box("glass_block", new Vector3(ex1 - cheek, 0, zr - Wall), new Vector3(ex1, entry.Y1, skin));
            mb.Box("trim_dark", new Vector3(ex0, entry.Y1, zr - Wall), new Vector3(ex1, entry.Y1 + 0.12f, skin));
            var keep = mb.Matrix;
            mb.Matrix = keep * Matrix4x4.Translate(new Vector3(0, 0, zr));
            Bay(mb, "bar_base", ex0 + cheek, ex1 - cheek, 0, entry.Y1, dx - DoorWidth * 0.5f, dx + DoorWidth * 0.5f, 0, DoorHeight, Fill.OpenDoor, "door_bar");
            mb.Matrix = keep;
            mb.Box("concrete", new Vector3(dx - 1.0f, -p.Curb, 0), new Vector3(dx + 1.0f, 0.03f, 0.25f));
            mb.Box("plain_dark", new Vector3(ex0 + cheek, 0, zr), new Vector3(ex1 - cheek, 0.012f, 0));           // a rubber mat, kicked crooked long ago
            // The awning sags at one corner.
            float ax0 = dx - 1.42f, ax1 = dx + 1.38f, ayTop = bandTop + 0.02f, ayLow = entry.Y1 + 0.1f, sag = 0.07f, az = 0.92f;
            var a = new Vector3(ax0, ayTop, 0.1f); var b = new Vector3(ax1, ayTop, 0.1f);
            var c = new Vector3(ax1, ayLow - sag, az); var d = new Vector3(ax0, ayLow, az);
            mb.QuadFacing("roof_brown", a, b, c, d, new Vector3(0, 1, 1));
            mb.QuadFacing("trim_dark", a - Vector3.up * 0.02f, b - Vector3.up * 0.02f, c - Vector3.up * 0.02f, d - Vector3.up * 0.02f, new Vector3(0, -1, -1));
            mb.TriFacing("roof_brown", new Vector3(ax0, ayTop, 0.1f), d, new Vector3(ax0, ayLow, 0.1f), Vector3.left);
            mb.TriFacing("roof_brown", new Vector3(ax1, ayTop, 0.1f), c, new Vector3(ax1, ayLow - sag, 0.1f), Vector3.right);
            mb.Beam("trim_dark", d + new Vector3(0, -0.05f, 0), c + new Vector3(0, -0.05f, 0), 0.1f);
            mb.QuadFacing("trim_dark", new Vector3(ax0, ayLow, 0.1f), new Vector3(ax1, ayLow - sag, 0.1f), c - Vector3.up * 0.04f, d - Vector3.up * 0.04f, Vector3.down);

            // ---- The sign on the band, the blade over the sidewalk, and the neon tubing that has not lit in years ----
            string picture = SignPicture(p.Sign), blade = SignPicture(p.Sign, "signblade_");
            float sx0 = dx + 2.0f, sx1 = dx + 5.0f, sy0 = panelTop - 0.04f;
            if (picture != null)
            {
                mb.Box("trim_dark", new Vector3(sx0 - 0.06f, sy0 - 0.05f, 0), new Vector3(sx1 + 0.06f, sy0 + 0.8f, skin + 0.14f));
                mb.Panel(picture, new Vector3(sx1, sy0 + 0.02f, skin + 0.145f), new Vector3(sx0, sy0 - 0.02f, skin + 0.145f),
                    new Vector3(sx0, sy0 + 0.73f, skin + 0.145f), new Vector3(sx1, sy0 + 0.77f, skin + 0.145f));
            }
            if (blade != null)
            {
                float bh = Mathf.Min(2.4f, h - groundH - 0.3f), bwid = bh * 0.375f, b0 = groundH + 0.25f, bx = hw - 0.45f;
                mb.Box("trim_dark", new Vector3(bx - 0.025f, b0 + bh * 0.8f, 0), new Vector3(bx + 0.025f, b0 + bh * 0.8f + 0.05f, 0.3f));
                mb.Box("trim_dark", new Vector3(bx - 0.025f, b0 + bh * 0.2f, 0), new Vector3(bx + 0.025f, b0 + bh * 0.2f + 0.05f, 0.3f));
                mb.PanelSide(blade, bx + 0.03f, 0.25f, 0.25f + bwid, b0, b0 + bh, true);
                mb.PanelSide(blade, bx - 0.03f, 0.25f, 0.25f + bwid, b0, b0 + bh, false);
            }
            float tz = skin + 0.05f, ty = panelTop + 0.2f;
            mb.Beam("neon_dead", new Vector3(c0 + 0.1f, ty, tz), new Vector3(ax0 - 0.1f, ty, tz), 0.035f);
            mb.Beam("neon_dead", new Vector3(c0 + 0.1f, ty + 0.2f, tz), new Vector3(ax0 - 1.3f, ty + 0.2f, tz), 0.035f);
            mb.Beam("neon_dead", new Vector3(ax0 - 1.3f, ty + 0.2f, tz), new Vector3(ax0 - 0.15f, ty + 0.06f, tz + 0.03f), 0.035f);     // a length come off its clips
            mb.Beam("neon_dead", new Vector3(sx1 + 0.2f, ty + 0.2f, tz), new Vector3(c1 - 0.1f, ty + 0.2f, tz), 0.035f);
            mb.Beam("neon_dead", new Vector3(sx1 + 0.2f, ty, tz), new Vector3(c1 - 0.9f, ty, tz), 0.035f);

            // ---- The upper floor: brick, five windows that never lined up with anything below ----
            float[] centres = { -hw + 1.75f, -hw + 4.7f, dx - 0.35f, hw - 5.0f, hw - 2.05f };
            float[] widths = { 1.05f, 1.05f, 1.0f, 1.05f, 1.1f };
            string[] glass = { "win_blind_1", "win_3", "win_board", "win_1", "win_blind_2" };
            float wy0 = groundH + 0.88f, wy1 = groundH + Mathf.Min(2.6f, upperH - 0.5f);
            var upper = new BarHole[centres.Length];
            for (int i = 0; i < centres.Length; i++) upper[i] = new BarHole(centres[i] - widths[i] * 0.5f, centres[i] + widths[i] * 0.5f, wy0, wy1);
            WallWithHoles(mb, brick, -hw, hw, groundH, h, -Wall, 0, upper);
            for (int i = 0; i < upper.Length; i++)
            {
                var w = upper[i];
                float cx = centres[i];
                mb.Box("trim_dark", new Vector3(w.X0, w.Y0, -0.16f), new Vector3(w.X1, w.Y1, -0.10f));
                mb.PanelFront(glass[i], w.X0, w.X1, w.Y0, w.Y1, -0.095f);
                mb.Box("stone", new Vector3(w.X0 - 0.12f, w.Y0 - 0.12f, -0.02f), new Vector3(w.X1 + 0.12f, w.Y0, 0.1f));
                // A segmental brick arch over each one.
                const int seg = 4;
                for (int k = 0; k < seg; k++)
                {
                    float t0 = k / (float)seg, t1 = (k + 1) / (float)seg, half = widths[i] * 0.5f + 0.14f;
                    var p0 = new Vector3(cx - half + t0 * half * 2f, w.Y1 + 0.07f + Mathf.Sin(t0 * Mathf.PI) * 0.17f, 0);
                    var p1 = new Vector3(cx - half + t1 * half * 2f, w.Y1 + 0.07f + Mathf.Sin(t1 * Mathf.PI) * 0.17f, 0);
                    mb.Beam("brick_red", p0, p1, 0.17f);
                }
                mb.PanelFront("wear_streak", w.X0 - 0.1f, w.X1 + 0.1f, w.Y0 - 1.3f, w.Y0 - 0.12f, 0.012f);
            }
            // An air conditioner propped in one window, and what has run down the wall from it.
            float acx = centres[3];
            mb.Box("metal", new Vector3(acx - 0.36f, wy0, -0.08f), new Vector3(acx + 0.36f, wy0 + 0.44f, 0.42f));
            mb.Box("metal_dark", new Vector3(acx - 0.3f, wy0 + 0.05f, 0.42f), new Vector3(acx + 0.3f, wy0 + 0.39f, 0.43f));
            mb.Beam("wood_grey", new Vector3(acx - 0.25f, wy0 - 0.3f, 0.02f), new Vector3(acx - 0.2f, wy0, 0.36f), 0.05f);
            mb.PanelFront("wear_streak", acx - 0.5f, acx + 0.5f, groundH + 0.05f, wy0 - 0.12f, 0.016f);

            // ---- Conduit, meter boxes and a junction box strung across the brick above the band ----
            float cy = bandTop + 0.34f;
            var run = new[]
            {
                new Vector3(-hw + 0.5f, cy + 0.05f, 0.05f), new Vector3(dx - 2.6f, cy - 0.04f, 0.05f), new Vector3(dx - 0.4f, cy + 0.1f, 0.05f),
                new Vector3(dx + 1.7f, cy + 0.02f, 0.05f), new Vector3(hw - 2.1f, cy + 0.12f, 0.05f),
            };
            for (int i = 0; i + 1 < run.Length; i++) mb.Beam("metal_dark", run[i], run[i + 1], 0.045f);
            mb.Beam("wire", run[1] + new Vector3(0, 0.12f, 0.02f), run[3] + new Vector3(0, 0.2f, 0.02f), 0.02f);
            mb.Box("metal", new Vector3(dx - 2.75f, cy - 0.2f, 0), new Vector3(dx - 2.45f, cy + 0.2f, 0.13f));
            mb.Box("metal", new Vector3(dx - 2.4f, cy - 0.12f, 0), new Vector3(dx - 2.16f, cy + 0.16f, 0.11f));
            mb.Box("metal_dark", new Vector3(dx + 1.55f, cy - 0.1f, 0), new Vector3(dx + 1.85f, cy + 0.1f, 0.2f));
            mb.Box("metal", new Vector3(hw - 2.25f, cy - 0.12f, 0), new Vector3(hw - 1.95f, cy + 0.3f, 0.14f));
            mb.Beam("metal_dark", new Vector3(hw - 2.1f, cy - 0.12f, 0.06f), new Vector3(hw - 2.02f, steel.Y1 + 0.45f, 0.1f), 0.04f);
            mb.Beam("metal_dark", new Vector3(-hw + 0.5f, cy + 0.05f, 0.05f), new Vector3(-hw + 0.46f, h - 0.5f, 0.05f), 0.045f);

            // ---- The fire escape over the far end: a balcony at the first two windows, a ladder to the roof, one that drops ----
            float fx0 = upper[0].X0 - 0.35f, fx1 = upper[1].X1 + 0.5f, fy = wy0 - 0.2f, fz = 1.0f;
            mb.Box("metal_dark", new Vector3(fx0, fy, 0), new Vector3(fx1, fy + 0.05f, fz));
            foreach (float rail in new[] { 0.5f, 0.98f })
            {
                mb.Box("metal_dark", new Vector3(fx0, fy + rail - 0.04f, fz - 0.04f), new Vector3(fx1, fy + rail, fz));
                mb.Box("metal_dark", new Vector3(fx0, fy + rail - 0.04f, 0), new Vector3(fx0 + 0.04f, fy + rail, fz));
                mb.Box("metal_dark", new Vector3(fx1 - 0.04f, fy + rail - 0.04f, 0), new Vector3(fx1, fy + rail, fz));
            }
            for (float x = fx0; x < fx1 + 0.01f; x += (fx1 - fx0) / 9f)
                mb.Box("metal_dark", new Vector3(Mathf.Min(x, fx1 - 0.03f), fy, fz - 0.03f), new Vector3(Mathf.Min(x, fx1 - 0.03f) + 0.03f, fy + 0.98f, fz));
            foreach (float x in new[] { fx0 + 0.3f, (fx0 + fx1) * 0.5f, fx1 - 0.3f })
                mb.Beam("metal_dark", new Vector3(x, fy - 0.75f, 0.03f), new Vector3(x, fy, fz - 0.1f), 0.05f);
            foreach (float x in new[] { fx0 + 0.35f, fx0 + 0.75f })        // up to the roof
                mb.Box("metal_dark", new Vector3(x, fy + 0.05f, 0.12f), new Vector3(x + 0.04f, h + 0.75f, 0.16f));
            for (float y = fy + 0.35f; y < h + 0.6f; y += 0.3f)
                mb.Box("metal_dark", new Vector3(fx0 + 0.35f, y, 0.125f), new Vector3(fx0 + 0.79f, y + 0.03f, 0.155f));
            float lx = fx1 - 0.75f, ly0 = bandTop - 0.55f;                   // the drop ladder, hung a little out of true
            mb.Beam("metal_dark", new Vector3(lx, fy, fz - 0.14f), new Vector3(lx + 0.03f, ly0, fz - 0.1f), 0.04f);
            mb.Beam("metal_dark", new Vector3(lx + 0.4f, fy, fz - 0.14f), new Vector3(lx + 0.43f, ly0, fz - 0.1f), 0.04f);
            for (float y = ly0 + 0.15f; y < fy; y += 0.3f)
                mb.Box("metal_dark", new Vector3(lx, y, fz - 0.14f), new Vector3(lx + 0.43f, y + 0.03f, fz - 0.11f));

            // ---- Up top: a chimney, an aerial nobody took down ----
            mb.Box("brick_brown", new Vector3(hw - 3.4f, h - 0.4f, -4.7f), new Vector3(hw - 2.7f, h + 1.25f, -4.0f));
            mb.Box("stone", new Vector3(hw - 3.46f, h + 1.25f, -4.76f), new Vector3(hw - 2.64f, h + 1.36f, -3.94f));
            var mast = new Vector3(-hw + 3.2f, h - 0.4f, -2.2f);
            mb.Beam("metal", mast, mast + new Vector3(0.12f, 3.1f, 0), 0.05f);
            mb.Beam("metal", mast + new Vector3(-0.75f, 2.7f, 0), mast + new Vector3(0.95f, 2.82f, 0), 0.03f);
            mb.Beam("metal", mast + new Vector3(-0.45f, 2.3f, 0), mast + new Vector3(0.65f, 2.38f, 0), 0.03f);

            // ---- Thirty winters of grime up the base ----
            mb.PanelFront("wear_base", c0, ex0, 0, 1.15f, skin + 0.026f, (ex0 - c0) / 3f);
            mb.PanelFront("wear_base", ex1, c1, 0, 1.0f, skin + 0.026f, (c1 - ex1) / 3f);
        }

        // ---- The room ----

        static void Bar(Room r)
        {
            var mb = r.Mb;
            float hw = r.P.Width * 0.5f, dx = r.Door;
            // Kept close: the tin ceiling hangs lower than the storey, the room stops short of the back of the building
            // (toilets and stock room are behind that wall, and nobody is shown them), and a wall down the middle
            // makes it two narrow rooms, the bar and the pool room, joined by a wide opening at the street end.
            float ceil = Mathf.Min(r.Ceil, 2.95f), z0 = r.Z0 + 2.3f, midZ = (z0 + r.Z1) * 0.5f;
            var holes = BarOpenings(hw, dx);
            BarHole block = holes[0], winB = holes[1], entry = holes[2], winA = holes[3];
            const float dado = 1.15f;
            float sx = r.X1 - 1.4f, sz = r.Z1 - BarStairDepth;      // the stair strip for Hank's rooms: walled off, left empty
            float wx = dx + 1.3f, wz = r.Z1 - 3.4f;                // the middle wall, and where its opening ends

            r.Box("wall_smoke", r.X0, 0, z0 - 0.1f, r.X1, r.Ceil, z0);
            r.Box("wall_smoke", sx - 0.1f, 0, sz, sx, r.Ceil, r.Z1);
            r.Box("wall_smoke", sx - 0.1f, 0, sz - 0.1f, r.X1, r.Ceil, sz);
            r.Box("wall_smoke", wx, 0, z0, wx + 0.1f, ceil, wz);
            r.Box("booth_wood", wx - 0.03f, 0, wz, wx + 0.13f, ceil, wz + 0.14f);                     // the post the opening is hung on
            r.Box("booth_wood", wx - 0.03f, ceil - 0.26f, wz, wx + 0.13f, ceil, r.Z1);

            // Inside of the front wall: panelling to the waist, smoke-yellow plaster above, the windows seen from behind.
            var inner = new[] { block, winB, entry, winA };
            WallWithHoles(mb, "panelling", r.X0, sx - 0.1f, 0, dado, r.Z1 - 0.04f, r.Z1, inner);
            WallWithHoles(mb, "wall_smoke", r.X0, sx - 0.1f, dado, ceil, r.Z1 - 0.03f, r.Z1, inner);
            mb.PanelBack("win_bar_in", winA.X0, winA.X1, winA.Y0, winA.Y1, r.Z1 - 0.005f);
            mb.PanelBack("win_bar_in", winB.X0, winB.X1, winB.Y0, winB.Y1, r.Z1 - 0.005f);

            // Panelling round every wall, with a rail along the top of it.
            BarDado(r, r.X0, z0, r.X0, r.Z1, 1f, dado);
            BarDado(r, r.X0, z0, r.X1, z0, 1f, dado);
            BarDado(r, r.X1, z0, r.X1, sz - 0.1f, -1f, dado);
            BarDado(r, sx - 0.1f, sz - 0.1f, sx - 0.1f, r.Z1, -1f, dado);
            BarDado(r, sx - 0.1f, sz - 0.1f, r.X1, sz - 0.1f, -1f, dado);
            BarDado(r, wx, z0, wx, wz, -1f, dado);
            BarDado(r, wx + 0.1f, z0, wx + 0.1f, wz, 1f, dado);

            // Pressed tin overhead, dark with smoke, and a boxed beam across the bar room.
            mb.QuadFacing("ceiling_tin", new Vector3(r.X0, ceil - 0.004f, z0), new Vector3(r.X1, ceil - 0.004f, z0),
                new Vector3(r.X1, ceil - 0.004f, r.Z1), new Vector3(r.X0, ceil - 0.004f, r.Z1), Vector3.down);
            r.Box("ceiling_tin", r.X0, ceil - 0.3f, midZ - 0.14f, wx, ceil, midZ + 0.14f);

            // ---- The bar: long, down the far side, a short elbow at the street end; you get behind it round either end ----
            // It stands further off the back bar than a real one (1.7 m, not 1 m) because the town's walking agent is 1 m across.
            float bx = r.X0 + 2.5f, bz0 = z0 + 1.0f, bz1 = r.Z1 - 2.6f, top = 1.06f, elbow = bx - 0.45f;
            r.Box("panelling", bx - 0.28f, 0, bz0, bx + 0.28f, top, bz1);
            r.Box("panelling", elbow, 0, bz1, bx + 0.28f, top, bz1 + 0.56f);
            // The top overhangs the front by 0.18 m, so a sitter's knees go under it and their forearms reach it (TownSeats "bar_stool").
            r.Box("bar_top", bx - 0.32f, top - 0.04f, bz0 - 0.05f, bx + 0.44f, top + 0.06f, bz1 + 0.02f);
            r.Box("bar_top", elbow - 0.05f, top - 0.04f, bz1 - 0.04f, bx + 0.44f, top + 0.06f, bz1 + 0.64f);
            r.Box("trim_dark", bx + 0.42f, top - 0.04f, bz0 - 0.05f, bx + 0.48f, top + 0.07f, bz1 + 0.64f);      // the arm rail, worn through its varnish
            r.Box("booth_wood", bx + 0.28f, 0.1f, bz0 + 0.3f, bx + 0.3f, 0.9f, bz1 + 0.3f);                       // the front, kicked dark
            r.Box("steel", bx + 0.3f, 0.2f, bz0 + 0.1f, bx + 0.36f, 0.25f, bz1 + 0.5f);                           // foot rail
            for (float z = bz0 + 0.4f; z < bz1 + 0.5f; z += 1.7f) r.Box("steel", bx + 0.28f, 0, z, bx + 0.34f, 0.2f, z + 0.04f);
            r.Box("plain_dark", r.X0 + 0.6f, 0.004f, bz0 + 0.1f, bx - 0.3f, 0.02f, bz1 - 0.05f);                  // duckboard mat behind
            // Under the counter on the working side: the speed rail, the sink, the ice.
            r.Box("steel", bx - 0.42f, 0.62f, bz0 + 0.5f, bx - 0.3f, 0.66f, bz1 - 0.4f);
            r.Box("steel", bx - 0.46f, 0, midZ - 2.3f, bx - 0.3f, 0.86f, midZ - 1.5f);
            for (int i = 0; i < 9; i++)
                mb.Prism(i % 2 == 0 ? "bottle_brown" : "glass_screen", new Vector3(bx - 0.36f, 0.66f, bz0 + 0.7f + i * 0.34f + (i % 3) * 0.05f), 0.03f, 0.2f, 6, 0.013f);

            // The back bar: a cabinet the length of the wall, bottles on shelves against a mirror, a cornice over it.
            // It stops short of the street end, which is the way in behind the bar.
            float kz0 = bz0 + 0.15f, kz1 = bz1 - 0.2f, kx = r.X0 + 0.035f;
            r.Box("panelling", kx, 0, kz0, kx + 0.5f, 0.94f, kz1);
            r.Box("bar_top", kx, 0.94f, kz0 - 0.03f, kx + 0.54f, 0.98f, kz1 + 0.03f);
            r.Box("booth_wood", kx, 0.98f, kz0, kx + 0.1f, 2.36f, kz1);
            mb.PanelSide("shelf_backbar", kx + 0.105f, kz0, kz1, 0.98f, 2.36f, true, Mathf.Max(1f, Mathf.Round((kz1 - kz0) / 2.6f)));
            r.Box("booth_wood", kx, 2.36f, kz0 - 0.06f, kx + 0.34f, 2.56f, kz1 + 0.06f);
            foreach (float z in new[] { kz0 - 0.06f, kz1 - 0.04f }) r.Box("booth_wood", kx, 0.98f, z, kx + 0.26f, 2.36f, z + 0.1f);
            for (int i = 0; i < 16; i++)
            {
                float z = Mathf.Lerp(kz0 + 0.3f, kz1 - 0.3f, (i + Pick(i, 3, 7, 10) * 0.07f) / 16f);
                mb.Prism(i % 3 == 0 ? "bottle_green" : i % 3 == 1 ? "bottle_brown" : "glass_screen",
                    new Vector3(kx + 0.2f + (i % 4) * 0.07f, 0.98f, z), 0.036f, 0.2f + (i % 5) * 0.025f, 6, 0.014f);
            }
            // The television, on a bracket up in the corner where the whole bar can see it.
            // It hangs at the back end, over the dead end of the working side, so nobody has to walk under it.
            r.Box("plain_dark", kx, 2.0f, z0 + 0.08f, kx + 0.55f, 2.52f, z0 + 0.73f);
            mb.PanelSide("glass_screen", kx + 0.555f, z0 + 0.14f, z0 + 0.67f, 2.06f, 2.46f, true);
            r.Box("metal_dark", kx, 1.9f, z0 + 0.33f, kx + 0.4f, 2.0f, z0 + 0.48f);
            // The door to the stock room and the cellar stair, in the back wall at the end of the working side.
            r.Box("trim_dark", r.X0 + 0.68f, 0, z0 + 0.035f, r.X0 + 1.72f, 2.12f, z0 + 0.06f);
            mb.PanelFront("door_flat", r.X0 + 0.75f, r.X0 + 1.65f, 0, 2.05f, z0 + 0.065f);
            r.Box("sign_white", r.X0 + 0.98f, 1.5f, z0 + 0.065f, r.X0 + 1.42f, 1.62f, z0 + 0.075f);             // PRIVATE

            // Stools, none of them where the last person left it; one is right out in the aisle. A stool is round, so its own turn
            // does not show; it is kept within about 15 degrees of facing the bar because a sitter faces the way their stool does.
            float[] nudge = { 0.05f, -0.16f, 0.24f, 0f, 0.62f, -0.1f, 0.14f, -0.2f, 0.08f };
            int n = 0, seat = 0;
            for (float z = bz0 + 0.5f; z < bz1 - 0.1f; z += 0.84f, n++)
            {
                float pulled = Mathf.Max(-0.06f, nudge[n % nudge.Length]);
                if (pulled > 0.2f) pulled = 0f;                      // at the bar, not left standing off it: a sitter has to reach the top
                float stoolX = bx + 0.82f + pulled, stoolZ = z + nudge[(n + 3) % nudge.Length] * 0.15f;
                if (n == 4) continue;                                // that one is out in the aisle, not at the bar
                r.LooseProp("bar_stool", stoolX, stoolZ, 270 + nudge[(n + 5) % nudge.Length] * 25f);
                // A seat somebody can be sat on: on the stool, facing the bar. Numbered over the stools at the bar, so the numbers run on with no gap.
                r.Anchor(r.P.Id + "_stool_" + (++seat), stoolX, stoolZ, 270);
            }
            // Taps, the register, and what collects on a bar top.
            float tapZ = midZ - 0.85f, az = bz0 + 3.86f;      // the taps to one side of where the bartender and a customer face each other
            foreach (float tz0 in new[] { tapZ, tapZ - 2.1f })
            {
                r.Box("metal_dark", bx - 0.16f, top + 0.06f, tz0 - 0.22f, bx - 0.04f, top + 0.36f, tz0 + 0.22f);
                foreach (float o in new[] { -0.15f, 0f, 0.15f })
                {
                    r.Box("steel", bx - 0.04f, top + 0.26f, tz0 + o - 0.015f, bx + 0.06f, top + 0.29f, tz0 + o + 0.015f);
                    r.Box(o == 0f ? "neon_dead" : o < 0 ? "bar_base" : "sign_orange", bx - 0.12f, top + 0.36f, tz0 + o - 0.025f, bx - 0.07f, top + 0.52f, tz0 + o + 0.025f);
                }
                r.Box("steel", bx - 0.02f, top + 0.06f, tz0 - 0.2f, bx + 0.2f, top + 0.075f, tz0 + 0.2f);          // drip tray
            }
            r.Prop("register", bx - 0.02f, bz1 - 0.6f, 90, top + 0.06f);
            for (int i = 0; i < 7; i++)
            {
                float z = Mathf.Lerp(bz0 + 0.3f, bz1 - 1.0f, (i + 0.3f + Pick(i, 5, 2, 10) * 0.05f) / 7f);
                mb.Prism(i % 2 == 0 ? "bottle_brown" : "bottle_green", new Vector3(bx + 0.2f - (i % 3) * 0.1f, top + 0.06f, z), 0.033f, 0.2f, 6, 0.014f);
                mb.Prism("glass_screen", new Vector3(bx + 0.12f - (i % 2) * 0.12f, top + 0.06f, z + 0.3f), 0.035f, 0.13f, 6, 0.04f);     // a glass
                if (i % 2 == 1) mb.Prism("counter_top", new Vector3(bx + 0.18f, top + 0.06f, z - 0.25f), 0.07f, 0.025f, 8);                 // an ashtray
            }
            r.Box("steel", bx - 0.05f, top + 0.06f, tapZ + 0.45f, bx + 0.07f, top + 0.2f, tapZ + 0.61f);           // napkins
            mb.Prism("glass_block", new Vector3(elbow + 0.3f, top + 0.06f, bz1 + 0.3f), 0.09f, 0.24f, 8);         // the jar of eggs
            mb.Prism("glass_screen", new Vector3(bx + 0.1f, top + 0.06f, bz1 + 0.3f), 0.08f, 0.16f, 8);           // the tip jar
            r.Anchor(r.P.Id, bx - 0.8f, az, 90);
            r.Anchor(r.P.Id + "_counter", bx + 1.0f, bz0 + 3.86f, 270);       // in the gap in the stools, where one was pulled away
            // In at the door, turned to the bar.
            r.Anchors.RemoveAll(a => a.Name == r.P.Id + "_inside");
            r.Anchor(r.P.Id + "_inside", dx - 0.6f, r.Z1 - 3.1f, 250);
            r.Anchor(r.P.Id + "_stool", bx + 0.76f, bz0 + 1.43f, 270);                // Dot's stool, the second from the back
            r.Anchor(r.P.Id + "_stool_next", bx + 0.82f, bz0 + 2.17f, 270);           // the one beside her
            r.Anchor(r.P.Id + "_till", bx + 0.76f, bz0 + 4.71f, 270);                 // Hank's, the last stool, by the till
            // The back end is shut by a lift-up flap and a gate under it; staff come round the street end.
            r.Box("bar_top", bx - 0.32f, top - 0.04f, z0 + 0.04f, bx + 0.38f, top + 0.02f, bz0 - 0.05f);
            r.Box("panelling", bx - 0.02f, 0.12f, z0 + 0.04f, bx + 0.02f, top - 0.04f, bz0);
            r.Box("metal", bx - 0.34f, top - 0.01f, bz0 - 0.12f, bx + 0.4f, top + 0.03f, bz0 - 0.08f);         // its hinge
            // The gas heater on the back wall, ticking, its flue up through the tin.
            r.Box("paint_brown", r.X0 + 3.0f, 0.12f, z0 + 0.035f, r.X0 + 3.9f, 0.9f, z0 + 0.3f);
            r.Box("metal_dark", r.X0 + 3.06f, 0.2f, z0 + 0.3f, r.X0 + 3.84f, 0.72f, z0 + 0.31f);
            mb.Pipe("metal_dark", new Vector3(r.X0 + 3.45f, 0.9f, z0 + 0.15f), new Vector3(r.X0 + 3.45f, ceil, z0 + 0.15f), 0.06f, 8);
            // Frames with some depth round the two doors in the back wall.
            foreach (var dr in new[] { new Vector2(r.X0 + 0.75f, r.X0 + 1.65f), new Vector2(r.X0 + 7.85f, r.X0 + 8.75f) })
            {
                r.Box("booth_wood", dr.x - 0.1f, 0, z0 + 0.035f, dr.x, 2.15f, z0 + 0.16f);
                r.Box("booth_wood", dr.y, 0, z0 + 0.035f, dr.y + 0.1f, 2.15f, z0 + 0.16f);
                r.Box("booth_wood", dr.x - 0.1f, 2.05f, z0 + 0.035f, dr.y + 0.1f, 2.15f, z0 + 0.16f);
            }
            r.Light("window", r.X0 + 0.95f, 1.7f, r.Z1 - 0.15f, 180);                 // what comes through the glass block
            // The corner by the far window: the cigarette machine.
            r.Prop("vending", r.X0 + 0.5f, r.Z1 - 0.65f, 90);

            // ---- Booths: one under the street window, two down the middle wall, and two loose tables on the floor between them and the bar ----
            BarBooth(mb, dx - 3.6f, r.Z1 - 0.04f);
            BuildingBuilder.BoothSeats(r.Props, dx - 3.6f, r.Z1 - 0.04f, "bar_booth");
            var keep = mb.Matrix;
            float[] lean = { 0f, 1.2f, -0.8f };
            for (int i = 0; i < 3; i++)
            {
                float zb = wz - 0.45f - i * 2.02f;
                if (zb - 1.9f < z0 + 0.1f) break;
                var turn = Matrix4x4.TRS(new Vector3(wx - 0.03f, 0, zb), Quaternion.Euler(0, 90f + lean[i], 0), Vector3.one);
                mb.Matrix = keep * turn;
                if (i == 0) r.Loose(() => BarBooth(r.Mb, 0, 0));     // loose furniture: its two benches are seat anchors (bar_booth, bar_booth_across), and the way in from the door passes it
                else BarBooth(mb, 0, 0);
                BuildingBuilder.BoothSeats(r.Props, 0, 0, turn, "bar_booth");
            }
            mb.Matrix = keep;
            r.Anchor(r.P.Id + "_booth", wx - 0.7f, wz - 0.71f, 180);                  // on the first booth's benches, facing each other; that booth is loose so they can be reached
            r.Anchor(r.P.Id + "_booth_across", wx - 0.7f, wz - 2.09f, 0);
            r.Loose(() => BarTable(r.Mb, bx + 3.1f, z0 + 2.7f, 8f, 0.1f));          // loose, so people walk round them
            r.Loose(() => BarTable(r.Mb, bx + 3.2f, z0 + 5.5f, -12f, 0.16f));

            // ---- Along the back wall of the bar room: the jukebox, a game, the door to the toilets ----
            r.Prop("jukebox", r.X0 + 5.5f, z0 + 0.5f, 4);
            r.Prop("arcade", r.X0 + 6.7f, z0 + 0.48f, -3);
            r.Box("sign_red", r.X0 + 7.15f, 0.5f, z0 + 0.04f, r.X0 + 7.33f, 1.0f, z0 + 0.2f);                      // an extinguisher nobody has checked
            float wcx = r.X0 + 8.3f;
            r.Box("trim_dark", wcx - 0.52f, 0, z0 + 0.035f, wcx + 0.52f, 2.12f, z0 + 0.06f);
            mb.PanelFront("door_flat", wcx - 0.45f, wcx + 0.45f, 0, 2.05f, z0 + 0.065f);
            r.Box("sign_white", wcx - 0.22f, 2.2f, z0 + 0.035f, wcx + 0.2f, 2.34f, z0 + 0.05f);
            mb.PanelFront("neon_beer", r.X0 + 4.95f, r.X0 + 6.05f, 2.1f, 2.65f, z0 + 0.045f);
            Hung(mb, "poster_calendar", false, z0 + 0.04f, r.X0 + 6.2f, 1.9f, 0.42f, 0.56f, -3f, true);

            // ---- The pool room, through the opening: the table under its lamp, cues, darts, the board, a booth at the window ----
            float px0 = wx + 0.1f, tx = (px0 + sx - 0.1f) * 0.5f, tz = midZ - 0.9f;
            r.Prop("pool_table", tx, tz, 93);                                                          // its long side runs front to back
            r.Box("bar_base", tx - 0.2f, ceil - 0.87f, tz - 0.62f, tx + 0.2f, ceil - 0.75f, tz + 0.62f);
            r.Box("lamp_warm", tx - 0.14f, ceil - 0.885f, tz - 0.55f, tx + 0.14f, ceil - 0.87f, tz + 0.55f);
            r.Light("pendant", tx, ceil - 0.95f, tz);
            mb.Beam("metal_dark", new Vector3(tx, ceil - 0.75f, tz - 0.45f), new Vector3(tx, ceil, tz - 0.4f), 0.02f);
            mb.Beam("metal_dark", new Vector3(tx, ceil - 0.75f, tz + 0.45f), new Vector3(tx, ceil, tz + 0.4f), 0.02f);
            r.Anchor(r.P.Id + "_pool", tx - 0.2f, tz + 2.25f, 180);      // at the street end of the table
            BarBooth(mb, dx + 2.95f, r.Z1 - 0.04f);
            BuildingBuilder.BoothSeats(r.Props, dx + 2.95f, r.Z1 - 0.04f, "bar_booth");
            r.Loose(() => BarTable(r.Mb, sx - 0.85f, r.Z1 - 3.3f, -14f, 0.14f));
            // A drinks ledge down the middle wall with a couple of stools, a second game, and the empties by the back wall.
            r.Box("bar_top", px0 + 0.035f, 1.04f, z0 + 2.4f, px0 + 0.3f, 1.09f, wz - 0.5f);
            foreach (float z in new[] { z0 + 2.6f, wz - 0.7f }) r.Box("metal_dark", px0 + 0.035f, 0.8f, z, px0 + 0.28f, 1.04f, z + 0.04f);
            r.LooseProp("bar_stool", px0 + 1.7f, z0 + 0.5f, 80);
            r.LooseProp("bar_stool", px0 + 0.45f, z0 + 2.0f, 130);
            mb.Prism("bottle_green", new Vector3(px0 + 0.16f, 1.09f, z0 + 3.4f), 0.033f, 0.2f, 6, 0.014f);
            mb.Prism("glass_screen", new Vector3(px0 + 0.18f, 1.09f, wz - 1.1f), 0.035f, 0.13f, 6, 0.04f);
            r.Prop("arcade", px0 + 0.5f, z0 + 0.5f, 6);
            foreach (float o in new[] { 0f, 0.47f })                                                  // the empties: two kegs and a case
                mb.Prism("steel", new Vector3(r.X1 - 0.3f, 0, sz - 0.4f - o), 0.2f, 0.58f, 8);          // in the corner, off the darts' throwing line
            r.Box("booth_wood", r.X1 - 0.5f, 0.58f, sz - 1.05f, r.X1 - 0.1f, 0.86f, sz - 0.35f);
            Hung(mb, "poster_beer", true, r.X1 - 0.04f, z0 + 2.3f, 1.8f, 0.5f, 0.7f, -2f, false);
            mb.PanelSide("neon_beer", r.X1 - 0.045f, sz - 1.9f, sz - 0.8f, 2.0f, 2.55f, false);
            mb.PanelSide("neon_haze", r.X1 - 0.043f, sz - 2.4f, sz - 0.3f, 1.4f, 2.9f, false);
            // Cue rack on the far wall, one cue missing, one left leaning in the corner.
            float cz = z0 + 1.2f;
            r.Box("wood", r.X1 - 0.09f, 0.95f, cz - 0.5f, r.X1 - 0.035f, 1.03f, cz + 0.5f);
            r.Box("wood", r.X1 - 0.09f, 1.85f, cz - 0.5f, r.X1 - 0.035f, 1.93f, cz + 0.5f);
            foreach (float o in new[] { -0.35f, -0.12f, 0.33f })
                mb.Beam("bar_top", new Vector3(r.X1 - 0.11f, 0.6f, cz + o), new Vector3(r.X1 - 0.1f, 2.05f, cz + o + 0.01f), 0.03f, 0.014f);
            mb.Beam("bar_top", new Vector3(r.X1 - 0.5f, 0, z0 + 0.35f), new Vector3(r.X1 - 0.08f, 1.44f, z0 + 0.08f), 0.03f, 0.014f);
            float shelf = px0 + 1.1f;                                                                 // league trophies
            r.Box("booth_wood", shelf, 1.52f, z0 + 0.035f, shelf + 0.95f, 1.55f, z0 + 0.24f);
            foreach (float o in new[] { 0.12f, 0.36f, 0.55f, 0.8f })
            {
                mb.Prism("counter_top", new Vector3(shelf + o, 1.55f, z0 + 0.14f), 0.05f, 0.05f, 6);
                mb.Prism(o < 0.4f ? "sign_orange" : "steel", new Vector3(shelf + o, 1.6f, z0 + 0.14f), 0.02f, 0.12f + o * 0.1f, 6, 0.045f);
            }
            Hung(mb, "poster_bar_board", false, z0 + 0.04f, shelf + 1.9f, 1.75f, 0.85f, 0.85f, 2f, true);
            Hung(mb, "poster_prices", false, z0 + 0.04f, r.X1 - 2.6f, 1.8f, 0.5f, 0.6f, 5f, true);
            Hung(mb, "poster_darts", false, z0 + 0.04f, r.X1 - 1.1f, 1.72f, 0.8f, 0.8f, 0f, true);
            // Coats on hooks on the stair wall.
            r.Box("booth_wood", sx - 0.16f, 1.62f, r.Z1 - 2.1f, sx - 0.13f, 1.7f, r.Z1 - 1.55f);
            r.Box("plain_dark", sx - 0.3f, 0.95f, r.Z1 - 2.0f, sx - 0.16f, 1.64f, r.Z1 - 1.72f);
            r.Box("booth_seat", sx - 0.27f, 1.05f, r.Z1 - 1.7f, sx - 0.16f, 1.62f, r.Z1 - 1.58f);

            // ---- On the walls, hung by eye ----
            Hung(mb, "poster_bar_mill", true, wx - 0.04f, wz - 1.25f, 2.05f, 0.8f, 0.8f, -3f, false);
            Hung(mb, "poster_bar_mirror", true, wx - 0.04f, wz - 3.3f, 2.1f, 0.9f, 0.7f, 1.5f, false);
            Hung(mb, "poster_bar_league", true, wx - 0.04f, wz - 5.25f, 2.0f, 0.62f, 0.62f, 3.5f, false);
            Hung(mb, "poster_beer", true, sx - 0.14f, r.Z1 - 4.4f, 1.75f, 0.5f, 0.7f, 4f, false);
            Hung(mb, "poster_notice", false, r.Z1 - 0.045f, dx - 1.55f, 1.7f, 0.5f, 0.42f, -4f, false);
            mb.PanelSide("neon_open", wx + 0.145f, wz - 2.6f, wz - 1.6f, 1.9f, 2.4f, true);

            // ---- Small shaded lamps, put up where there was a joist to take them, and the light they throw ----
            var lamps = new[]
            {
                new Vector2(bx + 0.5f, bz0 + 0.8f), new Vector2(bx + 0.6f, (bz0 + bz1) * 0.5f - 0.2f), new Vector2(bx + 0.45f, bz1 - 0.5f),
                new Vector2(wx - 1.5f, wz - 2.2f), new Vector2(dx - 0.3f, r.Z1 - 2.3f), new Vector2(tx + 0.9f, r.Z1 - 1.9f),
            };
            foreach (var g in lamps)
            {
                mb.Box("metal_dark", new Vector3(g.x - 0.07f, ceil - 0.05f, g.y - 0.07f), new Vector3(g.x + 0.07f, ceil, g.y + 0.07f));
                mb.Box("metal_dark", new Vector3(g.x - 0.015f, ceil - 0.3f, g.y - 0.015f), new Vector3(g.x + 0.015f, ceil - 0.05f, g.y + 0.015f));
                mb.Prism("metal_dark", new Vector3(g.x, ceil - 0.34f, g.y), 0.1f, 0.05f, 8, 0.05f);
                mb.Prism("lamp_warm", new Vector3(g.x, ceil - 0.56f, g.y), 0.11f, 0.22f, 8, 0.17f);
                mb.Box("lamp_warm", new Vector3(g.x - 0.075f, ceil - 0.57f, g.y - 0.075f), new Vector3(g.x + 0.075f, ceil - 0.555f, g.y + 0.075f));
                r.Light("lamp", g.x, ceil - 0.56f, g.y);
                FloorDecal(mb, "neon_pool", g.x, 0.012f, g.y, 3.2f, 3.2f);
                // The lamp's own glow, and the tin lit above it.
                mb.PanelFront("neon_lamp", g.x - 0.38f, g.x + 0.38f, ceil - 0.84f, ceil - 0.08f, g.y + 0.002f);
                mb.PanelBack("neon_lamp", g.x - 0.38f, g.x + 0.38f, ceil - 0.84f, ceil - 0.08f, g.y - 0.002f);
                mb.PanelSide("neon_lamp", g.x + 0.002f, g.y - 0.38f, g.y + 0.38f, ceil - 0.84f, ceil - 0.08f, true);
                mb.PanelSide("neon_lamp", g.x - 0.002f, g.y - 0.38f, g.y + 0.38f, ceil - 0.84f, ceil - 0.08f, false);
                mb.Panel("neon_pool", new Vector3(g.x - 1.1f, ceil - 0.012f, g.y + 1.1f), new Vector3(g.x + 1.1f, ceil - 0.012f, g.y + 1.1f),
                    new Vector3(g.x + 1.1f, ceil - 0.012f, g.y - 1.1f), new Vector3(g.x - 1.1f, ceil - 0.012f, g.y - 1.1f));
            }
            // Painted light: the shine along the bar top, the lamp on the felt, the neon on the plaster behind it.
            FloorDecal(mb, "neon_pool", bx + 0.03f, top + 0.064f, bz0 + 0.8f, 0.7f, 1.5f);
            FloorDecal(mb, "neon_pool", bx + 0.03f, top + 0.064f, (bz0 + bz1) * 0.5f - 0.2f, 0.7f, 2.2f);
            FloorDecal(mb, "neon_pool", bx + 0.03f, top + 0.064f, bz1 - 0.5f, 0.7f, 1.5f);
            FloorDecal(mb, "neon_pool", tx, 0.014f, tz, 3.4f, 4.4f);
            mb.PanelFront("neon_haze", r.X0 + 4.4f, r.X0 + 6.6f, 1.5f, 2.9f, z0 + 0.042f);
            mb.PanelSide("neon_haze", wx + 0.142f, wz - 3.1f, wz - 1.1f, 1.4f, 2.9f, true);

            // ---- What the smoke and the damp have done to the plaster; where thirty years of feet have gone ----
            foreach (float x in new[] { r.X0 + 3.1f, r.X0 + 8.3f, r.X0 + 11.4f, r.X0 + 13.6f })
                mb.PanelFront("wear_streak", x, x + 1.1f, dado + 0.05f, ceil, z0 + 0.012f);
            foreach (float z in new[] { wz - 0.6f, wz - 2.4f, wz - 4.4f })
            {
                mb.PanelSide("wear_streak", wx - 0.012f, z - 0.55f, z + 0.55f, dado + 0.05f, ceil, false);
                mb.PanelSide("wear_streak", wx + 0.112f, z - 0.8f, z + 0.3f, dado + 0.05f, ceil, true);
            }
            mb.PanelSide("wear_streak", sx - 0.112f, r.Z1 - 3.2f, r.Z1 - 2.1f, dado + 0.05f, ceil, false);
            foreach (float x in new[] { dx - 2.2f, dx + 1.2f, dx + 5.3f })
                mb.PanelBack("wear_streak", x, x + 0.9f, dado + 0.05f, ceil, r.Z1 - 0.034f);
            FloorDecal(mb, "wear_floor", bx + 1.0f, 0.008f, (bz0 + bz1) * 0.5f, 1.5f, bz1 - bz0 + 1.2f);          // along the stools
            FloorDecal(mb, "wear_floor", dx - 0.6f, 0.008f, r.Z1 - 2.4f, 2.4f, 3.2f);                             // in from the door
            FloorDecal(mb, "wear_floor", tx, 0.008f, tz, 3.6f, 4.6f);                                             // round the table
        }

        /// <summary>Waist-high panelling with a rail on top, along a wall from one point to another. The side says which way the room is.</summary>
        static void BarDado(Room r, float xa, float za, float xb, float zb, float side, float height)
        {
            if (Mathf.Abs(xa - xb) < 0.001f)
            {
                r.Box("panelling", xa, 0, za, xa + side * 0.035f, height, zb);
                r.Box("trim_dark", xa, height, za, xa + side * 0.06f, height + 0.05f, zb);
            }
            else
            {
                r.Box("panelling", xa, 0, za, xb, height, za + side * 0.035f);
                r.Box("trim_dark", xa, height, za, xb, height + 0.05f, za + side * 0.06f);
            }
        }

        /// <summary>A picture laid flat, face up: worn floor, or the pool of light under a lamp.</summary>
        static void FloorDecal(MeshBuilder mb, string picture, float cx, float y, float cz, float sizeX, float sizeZ)
        {
            mb.Panel(picture, new Vector3(cx - sizeX * 0.5f, y, cz - sizeZ * 0.5f), new Vector3(cx + sizeX * 0.5f, y, cz - sizeZ * 0.5f),
                new Vector3(cx + sizeX * 0.5f, y, cz + sizeZ * 0.5f), new Vector3(cx - sizeX * 0.5f, y, cz + sizeZ * 0.5f));
        }

        /// <summary>A booth under a street window: two high-backed dark wood benches, worn vinyl seats, a table between.</summary>
        static void BarBooth(MeshBuilder mb, float x, float zFront)
        {
            float z0 = zFront - 1.3f, z1 = zFront - 0.05f;
            for (int s = 0; s < 2; s++)
            {
                float bx = s == 0 ? x : x + 1.45f, back = s == 0 ? bx : bx + 0.38f;
                mb.Box("booth_wood", new Vector3(bx, 0, z0), new Vector3(bx + 0.45f, 0.4f, z1));
                mb.Box("booth_seat", new Vector3(s == 0 ? bx + 0.07f : bx, 0.4f, z0 + 0.02f), new Vector3(s == 0 ? bx + 0.45f : bx + 0.38f, 0.47f, z1));
                mb.Box("booth_wood", new Vector3(back, 0.4f, z0), new Vector3(back + 0.07f, 1.42f, z1));
                mb.Box("booth_wood", new Vector3(back - 0.02f, 1.42f, z0 - 0.02f), new Vector3(back + 0.09f, 1.47f, z1));
            }
            mb.Box("metal_dark", new Vector3(x + 0.91f, 0, z0 + 0.5f), new Vector3(x + 0.99f, 0.72f, z0 + 0.58f));
            mb.Box("bar_top", new Vector3(x + 0.58f, 0.72f, z0 + 0.05f), new Vector3(x + 1.32f, 0.77f, z1));
            mb.Prism("glass_screen", new Vector3(x + 0.95f, 0.77f, z0 + 0.35f), 0.06f, 0.025f, 8);
            mb.Prism("bottle_brown", new Vector3(x + 1.1f, 0.77f, z0 + 0.7f), 0.033f, 0.2f, 6, 0.014f);
        }

        /// <summary>A small pedestal table and two chairs, turned a little, one chair pushed back.</summary>
        static void BarTable(MeshBuilder mb, float x, float z, float yaw, float push)
        {
            var keep = mb.Matrix;
            mb.Matrix = keep * Matrix4x4.TRS(new Vector3(x, 0, z), Quaternion.Euler(0, yaw, 0), Vector3.one);
            mb.Prism("metal_dark", Vector3.zero, 0.22f, 0.03f, 8);
            mb.Prism("metal_dark", Vector3.zero, 0.04f, 0.72f, 6);
            mb.Prism("bar_top", new Vector3(0, 0.72f, 0), 0.38f, 0.04f, 8);
            mb.Prism("glass_screen", new Vector3(0.1f, 0.76f, -0.06f), 0.06f, 0.025f, 8);
            for (int side = 0; side < 2; side++)
            {
                float dir = side == 0 ? 1f : -1f, cz = dir * (0.66f + (side == 0 ? push : 0f));
                mb.Matrix = keep * Matrix4x4.TRS(new Vector3(x, 0, z), Quaternion.Euler(0, yaw, 0), Vector3.one)
                    * Matrix4x4.TRS(new Vector3(side == 0 ? push * 0.5f : 0f, 0, cz), Quaternion.Euler(0, side == 0 ? push * 120f : -6f, 0), Vector3.one);
                mb.Box("wood", new Vector3(-0.2f, 0.42f, -0.2f), new Vector3(0.2f, 0.46f, 0.2f));
                foreach (float lx in new[] { -0.18f, 0.14f })
                    foreach (float lz in new[] { -0.18f, 0.14f })
                        mb.Box("wood", new Vector3(lx, 0, lz), new Vector3(lx + 0.04f, 0.42f, lz + 0.04f));
                float back = dir * 0.18f;
                mb.Box("wood", new Vector3(-0.2f, 0.46f, Mathf.Min(back, back + dir * 0.03f)), new Vector3(-0.16f, 0.9f, Mathf.Max(back, back + dir * 0.03f)));
                mb.Box("wood", new Vector3(0.16f, 0.46f, Mathf.Min(back, back + dir * 0.03f)), new Vector3(0.2f, 0.9f, Mathf.Max(back, back + dir * 0.03f)));
                mb.Box("seat", new Vector3(-0.2f, 0.66f, Mathf.Min(back, back + dir * 0.025f)), new Vector3(0.2f, 0.88f, Mathf.Max(back, back + dir * 0.025f)));
            }
            mb.Matrix = keep;
        }
    }
}
