using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Lived-in frame houses, after photographs of Braddock, McKeesport and Johnstown (Docs/LookPass/refs):
    /// gable-front and side-gable two-storeys on a block foundation, a porch across the front on posts that lean,
    /// a ridge and porch roof that sag, walls a little out of plumb, windows of slightly different sizes set
    /// unevenly, siding redone in another colour or asbestos shingle, gutters that droop, a lean-to at the back,
    /// grime at the foot of the walls and moss on the roof. Everything stays inside the plan's footprint and
    /// the doors and anchors stay where the plan puts them, so the porch steps meet the front walk and the gap in the fence.
    /// </summary>
    public static partial class BuildingBuilder
    {
        static bool _plainPass;

        /// <summary>The doors as the plan gave them, kept from before the plain pass moves them.</summary>
        static List<float> _doorsAsPlanned;

        /// <summary>True when this plan is drawn by House instead of the plain bays.</summary>
        static bool LivedIn(BuildingPlan p)
        {
            bool lived = p.Style == "house" && (!p.Enterable || IsHome(p)) && string.IsNullOrEmpty(p.Sign) && !_plainPass;
            // The plain pass that runs first slides each door into the middle of a window bay. The lot data laid the front
            // walk and the gap in the front fence to the doors as planned, so House puts them back there: otherwise the
            // porch steps come down beside the walk, into the fence.
            if (lived) _doorsAsPlanned = new List<float>(p.Doors);
            return lived;
        }

        sealed class Look
        {
            public System.Random R;
            public float F(float a, float b) { return a + (float)R.NextDouble() * (b - a); }
            public bool Chance(float p) { return R.NextDouble() < p; }
            public int Int(int n) { return R.Next(n); }
        }

        static void House(MeshBuilder mb, BuildingPlan p, List<LocalAnchor> anchors, List<LocalProp> props)
        {
            // The look is seeded from the door the plain pass settled on, so putting the doors back changes no house's looks.
            int seed = Mathf.RoundToInt(p.Width * 131f) * 7919 + Mathf.RoundToInt(p.Depth * 97f) * 104729 + Mathf.RoundToInt(p.Height * 53f) * 31 + Mathf.RoundToInt(p.Doors[0] * 17f);
            if (_doorsAsPlanned != null && _doorsAsPlanned.Count == p.Doors.Count)
                for (int i = 0; i < p.Doors.Count; i++) p.Doors[i] = _doorsAsPlanned[i];
            _doorsAsPlanned = null;
            var k = new Look { R = new System.Random(seed) };
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height;
            int storeys = Mathf.Max(1, Mathf.RoundToInt(h / 2.9f));
            bool brick = p.Wall.StartsWith("brick") || p.Wall == "stucco" || p.Wall == "stone";
            float fl = k.F(0.42f, 0.6f);                                   // first floor, up a few steps from the walk
            var spec = HouseSpec.Parse(p.Feature);                          // what the lot data says about this one house
            if (spec.Floor > 0f) fl = spec.Floor;
            float door = p.Doors[0];
            // A house someone lives in and you can walk into: hollow walls, a real door, windows with an inside, the
            // porch and windows where its home file puts them (HomePlan.House) so the rooms can be laid out to them.
            var home = IsHome(p) ? HomePlan.For(p.Id) : null;
            if (home != null) { fl = HouseShell.Floor; _holes.Clear(); }

            // ---- What kind of house ----
            bool sideGable = storeys == 1 ? k.Chance(0.75f) : k.Chance(p.Width > 10.5f ? 0.45f : 0.25f);
            // The lot data can name the roof: the 1920s foursquares east of Court are hipped, the company doubles side-gabled,
            // the older frame houses of the core gable-front. A hipped roof runs its sag along the width like a side gable.
            bool hip = spec.Roof == "hip";
            if (hip || spec.Roof == "side") sideGable = true;
            else if (spec.Roof == "front") sideGable = false;
            int porchKind = k.Chance(0.55f) ? 0 : k.Chance(0.55f) ? 1 : k.Chance(0.55f) ? 2 : 3;   // full, part, closed in, stoop
            if (spec.Porch >= 0) porchKind = spec.Porch;
            if (d < 8.5f && porchKind != 3) porchKind = 1;
            float pd = porchKind == 3 ? 0f : k.F(2.3f, 2.7f);              // porch depth, inside the footprint
            if (home != null)
            {
                porchKind = HouseShell.PorchKind(home.House.Porch);
                pd = porchKind == 3 ? 0f : home.House.PorchDepth;
            }
            float zf = -pd;
            bool leanTo = d - pd > 8f && k.Chance(0.55f);
            if (home != null) leanTo = false;
            float lt = leanTo ? k.F(2.2f, 3.0f) : 0f;
            float zb = -d + lt, bd = zf - zb;                             // the main body's back wall and depth

            // ---- How it has aged ----
            float leanX = (k.Chance(0.5f) ? 1 : -1) * k.F(0.014f, 0.03f), leanZ = k.F(-0.006f, 0.016f);   // half a degree to a degree
            float skew = k.F(-0.012f, 0.012f);                              // and not quite square to the street
            float rise = sideGable ? bd * 0.5f * k.F(0.55f, 0.85f) : hw * k.F(0.78f, 1.02f);
            if (hip) rise = Mathf.Min(hw, bd * 0.5f) * k.F(0.55f, 0.72f);           // low and broad
            float sag = k.F(0.06f, 0.16f), wobble = k.F(0.008f, 0.022f), phase = k.F(0, 6.28f);   // enough to see the age, not enough to read as a broken roof
            float runA = sideGable ? -hw : zf, runB = sideGable ? hw : zb;
            mb.Warp = q =>
            {
                float up = Mathf.Max(0f, q.y - fl);
                q.x += up * leanX; q.z += up * leanZ + q.x * skew * (q.z < -0.3f ? 1f : 0.4f);
                if (q.y > h - 0.6f)
                {
                    // The roof sags along its run, most at the ridge, and its boards are never quite flat.
                    float t = Mathf.Clamp01(((sideGable ? q.x : q.z) - runA) / (runB - runA));
                    float high = Mathf.Clamp01((q.y - h + 0.6f) / (rise + 0.6f));
                    q.y -= sag * Mathf.Sin(Mathf.PI * t) * (0.35f + 0.65f * high);
                    q.y += wobble * Mathf.Sin((sideGable ? q.x : q.z) * 1.9f + phase) * high;
                }
                return q;
            };

            string wall = p.Wall;
            string trim = brick ? "trim" : (k.Chance(0.7f) ? "trim" : "trim_dark");
            if (spec.Upkeep >= 0f && spec.Upkeep < 0.35f) trim = "wood_grey";                // paint gone, the wood showing
            string roofMat = new[] { "roof", "roof_grey", "roof_brown", "roof_green", "roof_red", "roof_light" }[k.Int(6)];
            if (!string.IsNullOrEmpty(spec.RoofMat)) roofMat = spec.RoofMat;                    // the district's roofing, from the lot data

            // ---- Foundation, body and walls ----
            string found = k.Chance(0.6f) ? "block" : "stone";
            mb.Box(found, new Vector3(-hw, -p.Curb - Footing, -d), new Vector3(hw, fl, zf));
            if (pd > 0) mb.Box(found, new Vector3(-hw, -p.Curb - Footing, zf), new Vector3(hw, fl - 0.12f, -0.9f));
            if (home == null)
            {
                mb.Box(wall, new Vector3(-hw, fl, zb), new Vector3(hw, h, zf));
                mb.Box("trim_dark", new Vector3(-hw - 0.01f, fl - 0.02f, zb - 0.01f), new Vector3(hw + 0.01f, fl + 0.04f, zf + 0.01f));
            }
            else HouseShell.SillBand(mb, hw, zf, zb, fl);
            // Corner boards on frame houses.
            if (!brick)
                foreach (float x in new[] { -hw, hw - 0.1f })
                {
                    mb.Box(trim, new Vector3(x - 0.012f, fl, zf - 0.1f), new Vector3(x + 0.112f, h, zf + 0.012f));
                    mb.Box(trim, new Vector3(x - 0.012f, fl, zb - 0.012f), new Vector3(x + 0.112f, h, zb + 0.1f));
                }

            // Siding redone in patches: the ground floor in another colour, the top in asbestos shingle, odd boards.
            if (!brick)
            {
                float split = storeys > 1 ? fl + (h - fl) / storeys : -1f;
                int redo = k.Int(4);
                string other = OtherSiding(wall, k);
                if (home != null) { }                                     // the walls are hollow; the band would close the doorway
                else if (redo == 1 && split > 0) WrapBand(mb, other, hw, zf, zb, fl, split);
                else if (redo == 2 && split > 0) WrapBand(mb, "siding_asbestos", hw, zf, zb, split, h);
                else if (redo == 3 && string.IsNullOrEmpty(p.Id)) WrapBand(mb, "siding_asbestos", hw, zf, zb, fl, h);     // a named house keeps the colour the plan gives it
                int spots = k.Int(3);
                for (int i = 0; i < spots; i++)
                {
                    float side = k.Chance(0.5f) ? -1 : 1, z0 = k.F(zb + 0.4f, zf - 2.2f), y0 = k.F(fl + 0.2f, h - 1.6f);
                    float x = side * (hw + 0.003f);       // proud of the wall, under the bands and windows
                    var pa = new Vector3(x, y0, z0); var pb = new Vector3(x, y0 + k.F(0.6f, 1.3f), z0 + k.F(0.9f, 2.0f));
                    mb.Box(OtherSiding(wall, k), Vector3.Min(pa, pb) - new Vector3(0.006f, 0, 0), Vector3.Max(pa, pb) + new Vector3(0.006f, 0, 0));
                }
            }

            // ---- Roof ----
            float o = k.F(0.22f, 0.4f);
            float ye = h - o * (rise / (hip ? Mathf.Min(hw, bd * 0.5f) : sideGable ? bd * 0.5f : hw));
            if (hip) HipRoof(mb, k, hw, zf, zb, h, rise, o, ye, storeys, brick, roofMat, trim);
            else if (sideGable) SideGableRoof(mb, k, hw, zf, zb, h, rise, o, ye, wall, roofMat, trim);
            else GableFrontRoof(mb, k, hw, zf, zb, h, rise, o, ye, wall, roofMat, trim);

            // ---- Windows: each a little different, never quite in line ----
            float sh = (h - fl) / storeys;
            var used = new List<Vector2>();
            if (home != null) HouseShell.Windows(mb, k, home, p, hw, zf, zb, fl, sh, storeys, brick, trim);
            for (int s = 0; s < storeys && home == null; s++)
            {
                float y0 = fl + s * sh;
                int n = Mathf.Clamp(Mathf.RoundToInt(p.Width / 3.1f), 2, 4);
                for (int i = 0; i < n; i++)
                {
                    float cx = -hw + (i + 0.5f) * p.Width / n + k.F(-0.38f, 0.38f);
                    if (s == 0 && Mathf.Abs(cx - door) < 1.25f) continue;
                    bool small = k.Chance(0.18f);
                    float w = small ? k.F(0.5f, 0.65f) : k.F(0.78f, 1.02f), sill = y0 + (small ? 1.25f : k.F(0.78f, 0.95f)), top = Mathf.Min(y0 + sh - 0.35f, sill + (small ? 0.7f : k.F(1.25f, 1.5f)));
                    Window(mb, k, cx, sill, top, w, zf, brick, trim, true);
                }
                // The sides, along the body.
                int m = Mathf.Clamp(Mathf.RoundToInt(bd / 3.4f), 1, 4);
                foreach (float side in new[] { -1f, 1f })
                    for (int i = 0; i < m; i++)
                    {
                        if (k.Chance(0.2f)) continue;
                        float cz = zf - (i + 0.5f) * bd / m + k.F(-0.3f, 0.3f), w = k.F(0.75f, 1.0f), sill = y0 + k.F(0.8f, 1.0f), top = Mathf.Min(y0 + sh - 0.35f, sill + k.F(1.2f, 1.45f));
                        SideWindow(mb, k, side * hw, side > 0, cz, sill, top, w, brick, trim);
                    }
            }
            // The attic window in the front gable.
            if (!sideGable && rise > 2.2f) Window(mb, k, k.F(-0.15f, 0.15f), h + 0.25f, h + Mathf.Min(1.2f, rise * 0.4f), k.F(0.55f, 0.8f), zf, brick, trim, false);
            // The front door, its frame and a light.
            float dw = home != null ? DoorWidth : 0.92f;
            if (home != null) HouseShell.FrontDoor(mb, p, door, dw, fl, zf);
            else mb.PanelFront("door_house_" + (1 + Pick(door, p.Width, p.Depth, 2)), door - dw * 0.5f, door + dw * 0.5f, fl, fl + 2.08f, zf + 0.025f);
            mb.Box(trim, new Vector3(door - dw * 0.5f - 0.1f, fl, zf), new Vector3(door - dw * 0.5f, fl + 2.18f, zf + 0.04f));
            mb.Box(trim, new Vector3(door + dw * 0.5f, fl, zf), new Vector3(door + dw * 0.5f + 0.1f, fl + 2.18f, zf + 0.04f));
            mb.Box(trim, new Vector3(door - dw * 0.5f - 0.12f, fl + 2.08f, zf), new Vector3(door + dw * 0.5f + 0.12f, fl + 2.2f, zf + 0.05f));
            mb.Box("metal_dark", new Vector3(door + dw * 0.5f + 0.22f, fl + 1.75f, zf), new Vector3(door + dw * 0.5f + 0.34f, fl + 1.95f, zf + 0.1f));
            if (spec.Light) mb.Box("lamp_lit", new Vector3(door + dw * 0.5f + 0.16f, fl + 1.5f, zf + 0.02f), new Vector3(door + dw * 0.5f + 0.42f, fl + 1.8f, zf + 0.2f));   // left on all night, and all day
            int boxKind = Pick(door, p.Depth, p.Width, 5);                    // every house its own box, or none and a slot in the door
            if (boxKind < 4)
                mb.Box(new[] { "mailbox", "metal_dark", "rust", trim }[boxKind], new Vector3(door - dw * 0.5f - 0.45f, fl + 1.1f + boxKind * 0.06f, zf), new Vector3(door - dw * 0.5f - 0.2f + (boxKind == 3 ? 0.1f : 0f), fl + 1.4f + boxKind * 0.06f, zf + 0.08f + boxKind * 0.02f));

            // ---- Porch, steps and the strip of yard ----
            if (porchKind == 3) Stoop(mb, k, door, fl, p.Curb, trim);
            else FrontPorch(mb, k, p, hw, zf, fl, door, porchKind, wall, roofMat, trim, brick);

            // The other half of a double: its own door, its own steps, its own mailbox.
            for (int j = 1; j < p.Doors.Count; j++) SecondDoor(mb, k, p, p.Doors[j], zf, fl, porchKind, trim);
            // What the household keeps on the porch or by the door.
            PorchThings(mb, k, spec, hw, zf, fl, door, porchKind);

            // ---- Gutters and downspouts ----
            Gutters(mb, k, sideGable, hw, zf, zb, ye, o, fl);

            // ---- Lean-to at the back, chimney, aerial ----
            if (leanTo)
            {
                float lw = p.Width * k.F(0.45f, 0.7f), xa = k.Chance(0.5f) ? -hw : hw - lw, top = fl + k.F(2.2f, 2.6f);
                string lm = brick ? "siding_white" : (k.Chance(0.5f) ? OtherSiding(wall, k) : "tarpaper");
                mb.Box(found, new Vector3(xa, -p.Curb - Footing, -d), new Vector3(xa + lw, fl, zb));
                mb.Box(lm, new Vector3(xa, fl, -d), new Vector3(xa + lw, top, zb + 0.02f));
                mb.QuadFacing(k.Chance(0.5f) ? "corrugated_rust" : "roof_flat", new Vector3(xa - 0.12f, top + 0.45f, zb + 0.05f), new Vector3(xa + lw + 0.12f, top + 0.45f, zb + 0.05f),
                    new Vector3(xa + lw + 0.12f, top - 0.12f, -d - 0.2f), new Vector3(xa - 0.12f, top - 0.12f, -d - 0.2f), new Vector3(0, 1, -0.3f));
                SideWindow(mb, k, xa < 0 ? -hw : hw, xa >= 0, (zb - d) * 0.5f, fl + 1.0f, fl + 1.8f, 0.6f, brick, trim);
            }
            Chimney2(mb, k, sideGable && !hip, hw, zf, zb, h, rise, fl);
            if (k.Chance(0.4f) && !hip)
            {
                float ax = k.F(-hw * 0.4f, hw * 0.4f), az = sideGable ? (zf + zb) * 0.5f : k.F(zb + 1f, zf - 1f), ay = sideGable ? h + rise : h + rise * (1f - Mathf.Abs(ax) / hw);
                mb.Beam("metal_dark", new Vector3(ax, ay - 0.3f, az), new Vector3(ax + 0.05f, ay + 1.6f, az), 0.04f);
                for (int i = 0; i < 4; i++) mb.Beam("metal_dark", new Vector3(ax - 0.5f + i * 0.08f, ay + 1.0f + i * 0.17f, az - 0.03f), new Vector3(ax + 0.5f - i * 0.08f, ay + 1.0f + i * 0.17f, az + 0.03f), 0.02f);
            }

            // ---- Dirt: grime splashed up the foot of the walls, streaks under the sills ----
            float gy = fl - 0.25f, gt = fl + k.F(0.7f, 1.1f);
            if (home != null)
            {
                // The walls, hollow, with their openings; then the rooms, built inside the same lean as the walls.
                HouseShell.Walls(mb, wall, hw, zf, zb, fl, h);
                BuildHome(mb, p, anchors, props, new HomeFrame
                {
                    Xi0 = -hw + HouseShell.Thick, Xi1 = hw - HouseShell.Thick, Zf = zf - HouseShell.Thick, Zb = zb + HouseShell.Thick,
                    Base = fl, Level1 = fl + sh, UpperH = sh, Storeys = storeys, TopCeil = h - 0.15f, Height = h,
                });
            }
            if (home == null) mb.PanelFront("wear_base", -hw, hw, gy, gt, zf + 0.016f, p.Width / 3f);
            else
            {
                // Either side of the doorway, which has to stay clear.
                float da = door - dw * 0.5f - 0.1f, db = door + dw * 0.5f + 0.1f;
                if (da > -hw + 0.2f) mb.PanelFront("wear_base", -hw, da, gy, gt, zf + 0.016f, (da + hw) / 3f);
                if (db < hw - 0.2f) mb.PanelFront("wear_base", db, hw, gy, gt, zf + 0.016f, (hw - db) / 3f);
            }
            mb.PanelSide("wear_base", hw + 0.016f, zb, zf, gy, gt, true, bd / 3f);
            mb.PanelSide("wear_base", -hw - 0.016f, zb, zf, gy, gt, false, bd / 3f);
            // Run-off down from the eaves at the front corners, where the gutters spill.
            foreach (float x in new[] { -hw + 0.15f, hw - 1.05f })
                if (k.Chance(0.6f)) mb.PanelFront("wear_streak", x, x + 0.9f, h - k.F(2.2f, 3.4f), h - 0.1f, zf + 0.018f);
            mb.Warp = null;

            // ---- Anchors, exactly as the plain builder places them for a closed building ----
            for (int i = 0; i < p.Doors.Count; i++)
            {
                string name = i < p.DoorAnchors.Count ? p.DoorAnchors[i] : null;
                if (!string.IsNullOrEmpty(name)) anchors.Add(new LocalAnchor(name, new Vector3(p.Doors[i], 0, 1.0f), 0));
            }
            if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id, new Vector3(p.Doors[0], 0, 1.0f), 0));
            foreach (var extra in p.ExtraAnchors) anchors.Add(new LocalAnchor(extra, new Vector3(p.Doors[0], 0, 1.0f), 0));
        }

        static string OtherSiding(string wall, Look k)
        {
            string pick;
            do pick = TownPalette.SidingWalls[k.Int(TownPalette.SidingWalls.Length)]; while (pick == wall);
            return pick;
        }

        /// <summary>New siding over the old between two heights, front and both sides, standing just proud of it.</summary>
        static void WrapBand(MeshBuilder mb, string mat, float hw, float zf, float zb, float y0, float y1)
        {
            mb.Box(mat, new Vector3(-hw - 0.006f, y0, zb - 0.006f), new Vector3(hw + 0.006f, y1, zf + 0.006f));   // under the doors and windows, which sit at 12 mm
        }

        static void Window(MeshBuilder mb, Look k, float cx, float sill, float top, float w, float z, bool brick, string trim, bool wear)
        {
            float x0 = cx - w * 0.5f, x1 = cx + w * 0.5f;
            string glass = k.Chance(0.06f) ? "win_board" : k.Chance(0.3f) ? "win_blind_" + (1 + k.Int(2)) : "win_" + (1 + k.Int(5));
            mb.PanelFront(glass, x0, x1, sill, top, z + 0.012f);
            float c = brick ? 0.0f : 0.085f;
            if (!brick)
            {
                mb.Box(trim, new Vector3(x0 - c, sill, z), new Vector3(x0, top, z + 0.035f));
                mb.Box(trim, new Vector3(x1, sill, z), new Vector3(x1 + c, top, z + 0.035f));
                mb.Box(trim, new Vector3(x0 - c - 0.03f, top, z), new Vector3(x1 + c + 0.03f, top + 0.12f, z + 0.045f));
            }
            else mb.Box("stone", new Vector3(x0 - 0.08f, top, z), new Vector3(x1 + 0.08f, top + 0.16f, z + 0.03f));
            mb.Box(brick ? "stone" : trim, new Vector3(x0 - c - 0.05f, sill - 0.07f, z), new Vector3(x1 + c + 0.05f, sill, z + 0.07f));
            mb.Box("trim_dark", new Vector3(x0, (sill + top) * 0.5f - 0.02f, z + 0.012f), new Vector3(x1, (sill + top) * 0.5f + 0.02f, z + 0.03f));
            // Shutters, one of the pair sometimes gone.
            if (!brick && k.Chance(0.22f))
            {
                string sm = k.Chance(0.5f) ? "trim_dark" : "door_green";
                if (!k.Chance(0.2f)) mb.Box(sm, new Vector3(x0 - c - w * 0.45f, sill, z), new Vector3(x0 - c - 0.02f, top, z + 0.03f));
                if (!k.Chance(0.2f)) mb.Box(sm, new Vector3(x1 + c + 0.02f, sill, z), new Vector3(x1 + c + w * 0.45f, top, z + 0.03f));
            }
            if (k.Chance(0.12f)) mb.Box("metal", new Vector3(cx - 0.3f, sill + 0.02f, z), new Vector3(cx + 0.3f, sill + 0.4f, z + 0.45f));   // a window air conditioner
            if (wear && k.Chance(0.45f)) mb.PanelFront("wear_streak", x0 - 0.05f, x1 + 0.05f, sill - k.F(0.8f, 1.4f), sill - 0.06f, z + 0.017f);
        }

        static void SideWindow(MeshBuilder mb, Look k, float x, bool plusX, float cz, float sill, float top, float w, bool brick, string trim)
        {
            float s = plusX ? 1f : -1f, z0 = cz - w * 0.5f, z1 = cz + w * 0.5f;
            string glass = k.Chance(0.3f) ? "win_blind_" + (1 + k.Int(2)) : "win_" + (1 + k.Int(5));
            mb.PanelSide(glass, x + s * 0.012f, z0, z1, sill, top, plusX);
            if (!brick)
            {
                mb.Box(trim, new Vector3(Mathf.Min(x, x + s * 0.035f), sill, z0 - 0.085f), new Vector3(Mathf.Max(x, x + s * 0.035f), top, z0));
                mb.Box(trim, new Vector3(Mathf.Min(x, x + s * 0.035f), sill, z1), new Vector3(Mathf.Max(x, x + s * 0.035f), top, z1 + 0.085f));
            }
            mb.Box(brick ? "stone" : trim, new Vector3(Mathf.Min(x, x + s * 0.045f), top, z0 - 0.11f), new Vector3(Mathf.Max(x, x + s * 0.045f), top + 0.12f, z1 + 0.11f));
            mb.Box(brick ? "stone" : trim, new Vector3(Mathf.Min(x, x + s * 0.07f), sill - 0.07f, z0 - 0.12f), new Vector3(Mathf.Max(x, x + s * 0.07f), sill, z1 + 0.12f));
            if (k.Chance(0.4f)) mb.PanelSide("wear_streak", x + s * 0.017f, z0 - 0.05f, z1 + 0.05f, sill - k.F(0.8f, 1.3f), sill - 0.06f, plusX);
        }

        static void GableFrontRoof(MeshBuilder mb, Look k, float hw, float zf, float zb, float h, float rise, float o, float ye, string wall, string roofMat, string trim)
        {
            float yr = h + rise;
            mb.TriFacing(wall, new Vector3(-hw, h, zf), new Vector3(hw, h, zf), new Vector3(0, yr, zf), Vector3.forward);
            mb.TriFacing(wall, new Vector3(-hw, h, zb), new Vector3(hw, h, zb), new Vector3(0, yr, zb), Vector3.back);
            int n = 8;
            float za = zf + o, zz = zb - o;
            for (int i = 0; i < n; i++)
            {
                float z0 = Mathf.Lerp(za, zz, i / (float)n), z1 = Mathf.Lerp(za, zz, (i + 1) / (float)n);
                foreach (float s in new[] { -1f, 1f })
                {
                    var e0 = new Vector3(s * (hw + o), ye, z0); var e1 = new Vector3(s * (hw + o), ye, z1);
                    var r0 = new Vector3(0, yr + 0.02f, z0); var r1 = new Vector3(0, yr + 0.02f, z1);
                    mb.QuadFacing(roofMat, e0, r0, r1, e1, new Vector3(s, 1, 0));
                    mb.QuadFacing("trim_dark", e0 - Vector3.up * 0.02f, r0 - Vector3.up * 0.02f, r1 - Vector3.up * 0.02f, e1 - Vector3.up * 0.02f, new Vector3(-s, -1, 0));
                }
            }
            // Rake boards up the gable, a ridge cap, and here and there a patch of newer shingles or moss.
            foreach (float zz2 in new[] { za, zz })
                foreach (float s in new[] { -1f, 1f })
                    mb.Beam(trim, new Vector3(s * (hw + o), ye - 0.06f, zz2), new Vector3(0, yr - 0.04f, zz2), 0.16f);
            for (int i = 0; i < n; i++) mb.Beam("roof_patch", new Vector3(0, yr + 0.05f, Mathf.Lerp(za, zz, i / (float)n)), new Vector3(0, yr + 0.05f, Mathf.Lerp(za, zz, (i + 1) / (float)n)), 0.14f);
            RoofSpots(mb, k, (t, u, s) => new Vector3(s * Mathf.Lerp(hw + o, 0.15f, u), Mathf.Lerp(ye, yr, u) + 0.03f, Mathf.Lerp(za, zz, t)), new Vector3(0, 0, 0), true);
        }

        static void SideGableRoof(MeshBuilder mb, Look k, float hw, float zf, float zb, float h, float rise, float o, float ye, string wall, string roofMat, string trim)
        {
            float yr = h + rise, zm = (zf + zb) * 0.5f;
            mb.TriFacing(wall, new Vector3(-hw, h, zf), new Vector3(-hw, h, zb), new Vector3(-hw, yr, zm), Vector3.left);
            mb.TriFacing(wall, new Vector3(hw, h, zf), new Vector3(hw, h, zb), new Vector3(hw, yr, zm), Vector3.right);
            int n = 8;
            float xa = -hw - o, xz = hw + o;
            for (int i = 0; i < n; i++)
            {
                float x0 = Mathf.Lerp(xa, xz, i / (float)n), x1 = Mathf.Lerp(xa, xz, (i + 1) / (float)n);
                foreach (float s in new[] { 1f, -1f })
                {
                    float ze = s > 0 ? zf + o : zb - o;
                    var e0 = new Vector3(x0, ye, ze); var e1 = new Vector3(x1, ye, ze);
                    var r0 = new Vector3(x0, yr + 0.02f, zm); var r1 = new Vector3(x1, yr + 0.02f, zm);
                    mb.QuadFacing(roofMat, e0, r0, r1, e1, new Vector3(0, 1, s));
                    mb.QuadFacing("trim_dark", e0 - Vector3.up * 0.02f, r0 - Vector3.up * 0.02f, r1 - Vector3.up * 0.02f, e1 - Vector3.up * 0.02f, new Vector3(0, -1, -s));
                }
                mb.Beam("roof_patch", new Vector3(x0, yr + 0.05f, zm), new Vector3(x1, yr + 0.05f, zm), 0.14f);
            }
            foreach (float x in new[] { xa, xz })
            {
                mb.Beam(trim, new Vector3(x, ye - 0.06f, zf + o), new Vector3(x, yr - 0.04f, zm), 0.16f);
                mb.Beam(trim, new Vector3(x, ye - 0.06f, zb - o), new Vector3(x, yr - 0.04f, zm), 0.16f);
            }
            RoofSpots(mb, k, (t, u, s) => new Vector3(Mathf.Lerp(xa, xz, t), Mathf.Lerp(ye, yr, u) + 0.03f, s > 0 ? Mathf.Lerp(zf + o, zm + 0.15f, u) : Mathf.Lerp(zb - o, zm - 0.15f, u)), Vector3.zero, false);
        }

        /// <summary>A hipped roof, low and broad, the way the 1920s foursquares east of Court were built, with a dormer
        /// on the front slope of most two-storey ones. The ridge runs along the longer side; a square house comes to a point.</summary>
        static void HipRoof(MeshBuilder mb, Look k, float hw, float zf, float zb, float h, float rise, float o, float ye, int storeys, bool brick, string roofMat, string trim)
        {
            float yr = h + rise, zm = (zf + zb) * 0.5f;
            float a = hw + o, b = (zf - zb) * 0.5f + o;                     // half the eaves across and front to back
            var fl = new Vector3(-a, ye, zm + b); var fr = new Vector3(a, ye, zm + b);
            var bl = new Vector3(-a, ye, zm - b); var br = new Vector3(a, ye, zm - b);
            Vector3 r0, r1;                                                 // r0 the ridge end toward the front or the left
            if (b >= a) { r0 = new Vector3(0, yr, zm + (b - a)); r1 = new Vector3(0, yr, zm - (b - a)); }
            else { r0 = new Vector3(-(a - b), yr, zm); r1 = new Vector3(a - b, yr, zm); }
            if (b >= a)
            {
                mb.TriFacing(roofMat, fl, fr, r0, new Vector3(0, 1, 1));
                mb.TriFacing(roofMat, bl, br, r1, new Vector3(0, 1, -1));
                mb.QuadFacing(roofMat, fl, r0, r1, bl, new Vector3(-1, 1, 0));
                mb.QuadFacing(roofMat, fr, r0, r1, br, new Vector3(1, 1, 0));
            }
            else
            {
                mb.QuadFacing(roofMat, fl, r0, r1, fr, new Vector3(0, 1, 1));
                mb.QuadFacing(roofMat, bl, r0, r1, br, new Vector3(0, 1, -1));
                mb.TriFacing(roofMat, fl, bl, r0, new Vector3(-1, 1, 0));
                mb.TriFacing(roofMat, fr, br, r1, new Vector3(1, 1, 0));
            }
            mb.QuadFacing("trim_dark", fl - Vector3.up * 0.03f, fr - Vector3.up * 0.03f, br - Vector3.up * 0.03f, bl - Vector3.up * 0.03f, Vector3.down);   // soffit
            // Hip boards up the four corners and a cap along the ridge.
            mb.Beam("roof_patch", fl + Vector3.up * 0.03f, r0 + Vector3.up * 0.05f, 0.14f);
            mb.Beam("roof_patch", bl + Vector3.up * 0.03f, (b >= a ? r1 : r0) + Vector3.up * 0.05f, 0.14f);
            mb.Beam("roof_patch", fr + Vector3.up * 0.03f, (b >= a ? r0 : r1) + Vector3.up * 0.05f, 0.14f);
            mb.Beam("roof_patch", br + Vector3.up * 0.03f, r1 + Vector3.up * 0.05f, 0.14f);
            if ((r1 - r0).sqrMagnitude > 0.01f) mb.Beam("roof_patch", r0 + Vector3.up * 0.05f, r1 + Vector3.up * 0.05f, 0.14f);
            // The fascia board round the eaves.
            mb.Beam(trim, fl - Vector3.up * 0.06f, fr - Vector3.up * 0.06f, 0.16f);
            mb.Beam(trim, fr - Vector3.up * 0.06f, br - Vector3.up * 0.06f, 0.16f);
            mb.Beam(trim, br - Vector3.up * 0.06f, bl - Vector3.up * 0.06f, 0.16f);
            mb.Beam(trim, bl - Vector3.up * 0.06f, fl - Vector3.up * 0.06f, 0.16f);
            // The dormer: a little box out of the front slope with one window and a shed roof.
            float run = Mathf.Min(a, b), slope = (yr - ye) / run;
            if (storeys >= 2 && a > 2.8f && slope > 0.45f && k.Chance(0.75f))
            {
                float u = 0.3f, zd = zm + b - u * run, yd = ye + u * (yr - ye), dw = Mathf.Min(1.0f, a * 0.3f), dd = 2.4f;
                float top = yd + 1.15f;
                mb.Box(trim == "trim" ? "siding_asbestos" : roofMat, new Vector3(-dw, yd - 0.15f, zd - dd), new Vector3(dw, top, zd));
                Window(mb, k, 0f, yd + 0.2f, top - 0.25f, dw * 1.1f, zd, brick, trim, false);
                mb.QuadFacing(roofMat, new Vector3(-dw - 0.15f, top + 0.05f, zd + 0.25f), new Vector3(dw + 0.15f, top + 0.05f, zd + 0.25f),
                    new Vector3(dw + 0.15f, top + 0.18f, zd - dd), new Vector3(-dw - 0.15f, top + 0.18f, zd - dd), new Vector3(0, 1, 0.15f));
                mb.QuadFacing("trim_dark", new Vector3(-dw - 0.15f, top + 0.02f, zd + 0.25f), new Vector3(dw + 0.15f, top + 0.02f, zd + 0.25f),
                    new Vector3(dw + 0.15f, top + 0.15f, zd - dd), new Vector3(-dw - 0.15f, top + 0.15f, zd - dd), Vector3.down);
            }
            RoofSpots(mb, k, (t, uu, s) => s > 0 ? Vector3.Lerp(Vector3.Lerp(fl, fr, 0.15f + 0.7f * t), b >= a ? r0 : Vector3.Lerp(r0, r1, t), uu * 0.8f) + Vector3.up * 0.03f
                                                 : Vector3.Lerp(Vector3.Lerp(bl, br, 0.15f + 0.7f * t), b >= a ? r1 : Vector3.Lerp(r0, r1, t), uu * 0.8f) + Vector3.up * 0.03f, Vector3.zero, false);
        }

        /// <summary>Moss low on the roof, a few patches of newer shingles.</summary>
        static void RoofSpots(MeshBuilder mb, Look k, System.Func<float, float, float, Vector3> at, Vector3 unused, bool gableFront)
        {
            int n = 2 + k.Int(4);
            for (int i = 0; i < n; i++)
            {
                bool moss = i > 0 || k.Chance(0.6f);                         // a patch of newer shingles on some roofs, not all
                float s = k.Chance(0.5f) ? 1f : -1f, t0 = k.F(0.05f, 0.8f), t1 = t0 + k.F(0.08f, 0.2f), u0 = moss ? 0f : k.F(0.1f, 0.6f), u1 = u0 + k.F(0.15f, 0.35f);
                Vector3 a = at(t0, u0, s), b = at(t1, u0, s), c = at(t1, u1, s), d = at(t0, u1, s);
                var nrm = Vector3.Cross(b - a, d - a); if (nrm.y < 0) nrm = -nrm;
                if (moss) mb.Panel("moss_" + (1 + k.Int(2)), a + nrm.normalized * 0.01f, b + nrm.normalized * 0.01f, c + nrm.normalized * 0.01f, d + nrm.normalized * 0.01f);
                else mb.QuadFacing("roof_patch", a + nrm.normalized * 0.015f, b + nrm.normalized * 0.015f, c + nrm.normalized * 0.015f, d + nrm.normalized * 0.015f, nrm);
            }
        }

        static void Stoop(MeshBuilder mb, Look k, float door, float fl, float curb, string trim)
        {
            // Concrete steps out onto the walk, an iron rail, a little roof over the door.
            int steps = Mathf.Max(2, Mathf.RoundToInt(fl / 0.18f));
            for (int i = 0; i < steps; i++)
            {
                float y = fl * (i + 1) / steps, z = 0.45f * (1f - i / (float)steps);
                mb.Box("concrete", new Vector3(door - 0.7f, -curb, -0.01f), new Vector3(door + 0.7f, y, z + 0.02f));
            }
            mb.Beam("metal_dark", new Vector3(door + 0.68f, 0.9f, 0.45f), new Vector3(door + 0.68f, fl + 0.9f, 0.02f), 0.04f);
            mb.Beam("metal_dark", new Vector3(door + 0.68f, 0, 0.45f), new Vector3(door + 0.68f, 0.9f, 0.45f), 0.04f);
            float tilt = k.F(-0.08f, 0.08f);
            mb.QuadFacing("roof", new Vector3(door - 0.85f, fl + 2.7f, 0.0f), new Vector3(door + 0.85f, fl + 2.7f + tilt, 0.0f), new Vector3(door + 0.85f, fl + 2.45f + tilt, 0.8f), new Vector3(door - 0.85f, fl + 2.45f, 0.8f), new Vector3(0, 1, 0.3f));
            mb.Beam(trim, new Vector3(door - 0.75f, fl + 2.48f, 0.0f), new Vector3(door - 0.75f, fl + 2.3f, 0.72f), 0.06f);
            mb.Beam(trim, new Vector3(door + 0.75f, fl + 2.48f + tilt, 0.0f), new Vector3(door + 0.75f, fl + 2.3f + tilt, 0.72f), 0.06f);
        }

        static void FrontPorch(MeshBuilder mb, Look k, BuildingPlan p, float hw, float zf, float fl, float door, int kind, string wall, string roofMat, string trim, bool brick)
        {
            // Floor and steps; in front of the floor, a strip of worn grass.
            float px0 = -hw + 0.05f, px1 = hw - 0.05f;
            if (kind == 1)
            {
                float w = Mathf.Min(p.Width - 0.4f, k.F(3.6f, 5.2f));
                px0 = Mathf.Clamp(door - w * 0.5f, -hw + 0.05f, hw - 0.05f - w); px1 = px0 + w;
            }
            float zfront = -0.9f, sagP = k.F(0.04f, 0.13f), ph = fl + k.F(2.35f, 2.6f);
            mb.Box("wood_grey", new Vector3(px0, fl - 0.1f, zf), new Vector3(px1, fl, zfront));
            mb.Box("lattice", new Vector3(px0, -p.Curb, zfront - 0.04f), new Vector3(px1, fl - 0.1f, zfront));
            mb.Box("ground", new Vector3(-hw, -p.Curb, zfront), new Vector3(hw, 0.02f, 0f));
            if (kind == 1)
            {
                mb.Box("ground", new Vector3(-hw, -p.Curb, zf), new Vector3(px0, 0.02f, zfront));
                mb.Box("ground", new Vector3(px1, -p.Curb, zf), new Vector3(hw, 0.02f, zfront));
            }
            int steps = Mathf.Max(2, Mathf.RoundToInt(fl / 0.18f));
            for (int i = 0; i < steps; i++)
            {
                float y = fl * (i + 1) / steps - 0.1f / steps, z = zfront + 0.85f * (1f - (i + 1f) / steps);
                float sw = IsHome(p) ? 0.85f : 0.62f;            // wide enough for locals to walk up into a home
                mb.Box("wood_grey", new Vector3(door - sw, 0, zfront - 0.02f), new Vector3(door + sw, y, z + 0.28f));
            }
            if (kind == 2)
            {
                // Closed in: the porch walled up with a row of windows, under its own roof.
                mb.Box(brick ? "siding_white" : OtherSiding(wall, k), new Vector3(px0, fl, zfront - 0.18f), new Vector3(px1, fl + 0.95f, zfront));
                mb.Box(brick ? "siding_white" : OtherSiding(wall, k), new Vector3(px0, fl, zf), new Vector3(px0 + 0.12f, ph, zfront));
                mb.Box(brick ? "siding_white" : OtherSiding(wall, k), new Vector3(px1 - 0.12f, fl, zf), new Vector3(px1, ph, zfront));
                int n = Mathf.Max(2, Mathf.RoundToInt((px1 - px0) / 1.1f));
                for (int i = 0; i < n; i++)
                {
                    float a = Mathf.Lerp(px0, px1, i / (float)n), b = Mathf.Lerp(px0, px1, (i + 1) / (float)n);
                    if (door > a - 0.2f && door < b + 0.2f && Mathf.Abs(door - (a + b) * 0.5f) < 0.6f)
                    {
                        mb.PanelFront("door_house_" + (1 + k.Int(2)), a + 0.06f, b - 0.06f, fl, fl + 2.05f, zfront - 0.17f);
                        continue;
                    }
                    mb.PanelFront("win_" + (1 + k.Int(5)), a + 0.06f, b - 0.06f, fl + 0.95f, ph - 0.25f, zfront - 0.17f);
                    mb.Box(trim, new Vector3(a - 0.03f, fl + 0.95f, zfront - 0.2f), new Vector3(a + 0.05f, ph, zfront - 0.13f));
                }
                mb.Box(trim, new Vector3(px0, ph - 0.25f, zfront - 0.2f), new Vector3(px1, ph, zfront - 0.12f));
            }
            else
            {
                // Posts, each a little off plumb, a railing with a few balusters gone, the step opening left clear.
                int n = Mathf.Max(2, Mathf.RoundToInt((px1 - px0) / 2.3f) + 1);
                var tops = new List<Vector3>();
                for (int i = 0; i < n; i++)
                {
                    float x = Mathf.Lerp(px0 + 0.1f, px1 - 0.1f, i / (float)(n - 1)), t = (x - px0) / (px1 - px0);
                    var foot = new Vector3(x, fl, zfront + 0.12f);
                    var head = new Vector3(x + k.F(-0.05f, 0.05f), ph - sagP * Mathf.Sin(Mathf.PI * t), zfront + 0.12f + k.F(-0.04f, 0.03f));
                    mb.Beam(trim, foot, head, 0.12f);
                    tops.Add(head);
                }
                foreach (float rail in new[] { fl + 0.08f, fl + 0.86f })
                    for (int i = 0; i + 1 < n; i++)
                    {
                        var a = tops[i]; var b = tops[i + 1];
                        float xa = a.x + 0.07f, xb = b.x - 0.07f;
                        if (door > xa - 0.7f && door < xb + 0.7f)
                        {
                            Rail(mb, k, xa, door - 0.65f, rail, zfront + 0.12f, trim, rail > fl + 0.5f);
                            Rail(mb, k, door + 0.65f, xb, rail, zfront + 0.12f, trim, rail > fl + 0.5f);
                        }
                        else Rail(mb, k, xa, xb, rail, zfront + 0.12f, trim, rail > fl + 0.5f);
                    }
                // A chair or a sofa left out on the porch.
                if (k.Chance(0.35f)) mb.Box("upholstery", new Vector3(door + 1.0f, fl, zf + 0.2f), new Vector3(door + 1.6f, fl + 0.85f, zf + 0.75f));
            }
            // Roof over the porch: down from the wall, sagging between the posts.
            int seg = 8;
            float yw = ph + k.F(0.45f, 0.65f), ox = 0.15f;
            for (int i = 0; i < seg; i++)
            {
                float t0 = i / (float)seg, t1 = (i + 1) / (float)seg, x0 = Mathf.Lerp(px0 - ox, px1 + ox, t0), x1 = Mathf.Lerp(px0 - ox, px1 + ox, t1);
                float s0 = sagP * Mathf.Sin(Mathf.PI * t0), s1 = sagP * Mathf.Sin(Mathf.PI * t1);
                var a = new Vector3(x0, yw, zf); var b = new Vector3(x1, yw, zf);
                var c = new Vector3(x1, ph + 0.12f - s1, zfront + 0.35f); var d = new Vector3(x0, ph + 0.12f - s0, zfront + 0.35f);
                mb.QuadFacing(roofMat, a, b, c, d, new Vector3(0, 1, 0.4f));
                mb.QuadFacing("trim_dark", a - Vector3.up * 0.03f, b - Vector3.up * 0.03f, c - Vector3.up * 0.03f, d - Vector3.up * 0.03f, new Vector3(0, -1, -0.2f));
                mb.Beam(trim, new Vector3(x0, ph - s0 + 0.02f, zfront + 0.12f), new Vector3(x1, ph - s1 + 0.02f, zfront + 0.12f), 0.2f);
                mb.Beam("metal", new Vector3(x0, ph + 0.08f - s0, zfront + 0.42f), new Vector3(x1, ph + 0.08f - s1, zfront + 0.42f), 0.09f);
            }
        }

        static void Rail(MeshBuilder mb, Look k, float x0, float x1, float y, float z, string trim, bool top)
        {
            if (x1 - x0 < 0.2f) return;
            mb.Box(trim, new Vector3(x0, y - 0.04f, z - 0.04f), new Vector3(x1, y + 0.03f, z + 0.04f));
            if (!top) return;
            for (float x = x0 + 0.1f; x < x1 - 0.05f; x += 0.16f)
                if (!k.Chance(0.08f)) mb.Box(trim, new Vector3(x - 0.02f, y - 0.78f, z - 0.02f), new Vector3(x + 0.02f, y - 0.04f, z + 0.02f));
        }

        static void Gutters(MeshBuilder mb, Look k, bool sideGable, float hw, float zf, float zb, float ye, float o, float fl)
        {
            float droop = k.F(0.04f, 0.18f);
            if (sideGable)
            {
                float z = zf + o + 0.06f;
                Sagging(mb, new Vector3(-hw - o, ye - 0.08f, z), new Vector3(hw + o, ye - 0.08f, z), droop, 0.1f);
                Downspout(mb, k, new Vector3(-hw - o + 0.15f, ye - 0.1f, z), new Vector3(-hw + 0.08f, 0, zf + 0.08f), fl);
                if (!k.Chance(0.3f)) Downspout(mb, k, new Vector3(hw + o - 0.15f, ye - 0.1f, z), new Vector3(hw - 0.08f, 0, zf + 0.08f), fl);
            }
            else
                foreach (float s in new[] { -1f, 1f })
                {
                    float x = s * (hw + o + 0.06f);
                    Sagging(mb, new Vector3(x, ye - 0.08f, zf + o), new Vector3(x, ye - 0.08f - k.F(0f, 0.12f), zb - o), droop, 0.1f);
                    if (!k.Chance(0.25f)) Downspout(mb, k, new Vector3(x, ye - 0.1f, zf + o - 0.15f), new Vector3(s * (hw + 0.08f), 0, zf - 0.1f), fl);
                }
        }

        static void Sagging(MeshBuilder mb, Vector3 a, Vector3 b, float droop, float thick)
        {
            const int n = 6;
            var prev = a;
            for (int i = 1; i <= n; i++)
            {
                float t = i / (float)n;
                var q = Vector3.Lerp(a, b, t); q.y -= droop * 4f * t * (1f - t);
                mb.Beam("metal", prev, q, thick);
                prev = q;
            }
        }

        static void Downspout(MeshBuilder mb, Look k, Vector3 top, Vector3 foot, float fl)
        {
            var bend = new Vector3(foot.x, top.y - 0.35f, foot.z);
            mb.Beam("metal", top, bend, 0.07f);
            if (k.Chance(0.15f))
            {
                // Come away from its brackets: hangs off at a slant, stops short of the ground.
                mb.Beam("metal", bend, foot + new Vector3(k.F(-0.25f, 0.25f), 1.1f, 0.12f), 0.07f);
                return;
            }
            mb.Beam("metal", bend, foot + Vector3.up * 0.25f, 0.07f);
            var dir = foot - new Vector3(0, foot.y, 0); dir.y = 0;
            mb.Beam("metal", foot + Vector3.up * 0.25f, foot + Vector3.up * 0.05f + new Vector3(0, 0, 0.3f), 0.07f);
        }

        static void Chimney2(MeshBuilder mb, Look k, bool sideGable, float hw, float zf, float zb, float h, float rise, float fl)
        {
            bool outside = k.Chance(0.3f);
            if (outside)
            {
                // A brick stack up the outside of a side wall.
                float s = k.Chance(0.5f) ? -1 : 1, z = zb + 0.45f, x0 = s > 0 ? hw : -hw - 0.55f;
                mb.Box("brick_red", new Vector3(x0, 0, z - 0.4f), new Vector3(x0 + 0.55f, h + rise * 0.6f + 0.8f, z + 0.4f));
                mb.Box("trim_dark", new Vector3(x0 - 0.04f, h + rise * 0.6f + 0.8f, z - 0.44f), new Vector3(x0 + 0.59f, h + rise * 0.6f + 0.9f, z + 0.44f));
                return;
            }
            float cx = sideGable ? k.F(-hw * 0.6f, hw * 0.6f) : k.F(-0.6f, 0.6f), cz = sideGable ? (zf + zb) * 0.5f - 0.6f : k.F(zb + 1.2f, zf - 1.5f);
            float baseY = h + rise * 0.4f, topY = h + rise + k.F(0.5f, 1.0f), lean = k.F(-0.06f, 0.06f);
            mb.Box("brick_red", new Vector3(cx - 0.3f, baseY, cz - 0.3f), new Vector3(cx + 0.3f, topY, cz + 0.3f));
            mb.Box("trim_dark", new Vector3(cx - 0.35f + lean, topY, cz - 0.35f), new Vector3(cx + 0.35f + lean, topY + 0.09f, cz + 0.35f));
            if (k.Chance(0.5f)) mb.Prism("metal_dark", new Vector3(cx + lean, topY + 0.09f, cz), 0.09f, 0.35f, 6);
        }
    }
}
