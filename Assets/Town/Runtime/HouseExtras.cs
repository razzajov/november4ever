using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// What makes one house somebody's: the second door of a double, and the things a household leaves on its porch.
    /// The lot data names them (a house's Feature, "porch=0;floor=0.6;things=rocker,flag"), so a house is written, not rolled.
    /// </summary>
    public static partial class BuildingBuilder
    {
        sealed class HouseSpec
        {
            public int Porch = -1;
            public float Floor = -1f, Upkeep = -1f;
            public bool Light;
            public string Roof = "";                                    // hip, side or front: the district's way of building, from the lot data
            public string RoofMat = "";                                 // the roofing the district used (company red tin, court green asphalt)
            public List<string> Things = new List<string>();

            public static HouseSpec Parse(string feature)
            {
                var s = new HouseSpec();
                if (string.IsNullOrEmpty(feature)) return s;
                foreach (var part in feature.Split(';'))
                {
                    int eq = part.IndexOf('=');
                    if (eq < 0) continue;
                    string key = part.Substring(0, eq).Trim(), val = part.Substring(eq + 1).Trim();
                    if (key == "porch") int.TryParse(val, out s.Porch);
                    else if (key == "floor") float.TryParse(val, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out s.Floor);
                    else if (key == "light") s.Light = val == "on";
                    else if (key == "roof") s.Roof = val;
                    else if (key == "roofmat") s.RoofMat = val;
                    else if (key == "upkeep") float.TryParse(val, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out s.Upkeep);
                    else if (key == "things") foreach (var t in val.Split(',')) if (t.Trim().Length > 0) s.Things.Add(t.Trim());
                }
                if (s.Porch > 3) s.Porch = 3;
                return s;
            }
        }

        static void SecondDoor(MeshBuilder mb, Look k, BuildingPlan p, float door, float zf, float fl, int porchKind, string trim)
        {
            float dw = 0.92f, hw = p.Width * 0.5f;
            door = Mathf.Clamp(door, -hw + 0.7f, hw - 0.7f);
            mb.PanelFront("door_house_" + (1 + Pick(door, p.Depth, p.Width, 2)), door - dw * 0.5f, door + dw * 0.5f, fl, fl + 2.08f, zf + 0.025f);
            mb.Box(trim, new Vector3(door - dw * 0.5f - 0.1f, fl, zf), new Vector3(door - dw * 0.5f, fl + 2.18f, zf + 0.04f));
            mb.Box(trim, new Vector3(door + dw * 0.5f, fl, zf), new Vector3(door + dw * 0.5f + 0.1f, fl + 2.18f, zf + 0.04f));
            mb.Box(trim, new Vector3(door - dw * 0.5f - 0.12f, fl + 2.08f, zf), new Vector3(door + dw * 0.5f + 0.12f, fl + 2.2f, zf + 0.05f));
            if (Pick(door, p.Width, p.Depth, 3) > 0) mb.Box(Pick(door, p.Depth, p.Width, 2) == 0 ? "metal_dark" : "rust", new Vector3(door + dw * 0.5f + 0.2f, fl + 1.15f, zf), new Vector3(door + dw * 0.5f + 0.45f, fl + 1.45f, zf + 0.08f));
            // Steps down from the porch's front edge, or from the door itself where the porch does not reach.
            float z0 = porchKind == 0 || porchKind == 2 ? -0.9f : zf;
            if (porchKind == 2) return;                                   // closed in: one door into the porch serves both
            int steps = Mathf.Max(2, Mathf.RoundToInt(fl / 0.18f));
            for (int i = 0; i < steps; i++)
            {
                float y = fl * (i + 1) / steps, z = z0 + 0.8f * (1f - (i + 1f) / steps);
                mb.Box(porchKind == 0 ? "wood_grey" : "concrete", new Vector3(door - 0.55f, -p.Curb, z0 - 0.02f), new Vector3(door + 0.55f, y, z + 0.28f));
            }
        }

        /// <summary>
        /// The porch as the household keeps it. Things stand on the porch floor, either side of the door; with only a
        /// stoop they stand on the ground beside it.
        /// </summary>
        static void PorchThings(MeshBuilder mb, Look k, HouseSpec spec, float hw, float zf, float fl, float door, int porchKind)
        {
            if (spec.Things.Count == 0) return;
            bool porch = porchKind == 0 || porchKind == 1;
            float reach = porchKind == 1 ? 1.7f : hw - 0.45f;
            float y = porch ? fl : 0f;
            float zBack = porch ? zf + 0.25f : 0.25f, zFront = porch ? -1.15f : 0.9f;
            int slot = 0;
            foreach (var t in spec.Things)
            {
                // Alternate sides of the door, working outward.
                float side = slot % 2 == 0 ? -1f : 1f, off = 1.05f + (slot / 2) * 0.95f;
                float x = Mathf.Clamp(door + side * off, door - reach, door + reach);
                x = Mathf.Clamp(x, -hw + 0.4f, hw - 0.4f);
                if (!porch && Mathf.Abs(x - door) < 0.9f) x = door + side * 0.95f;
                slot++;
                var at = new Vector3(x, y, zBack);
                switch (t)
                {
                    case "chairs":
                        for (int i = 0; i < 2; i++) Chair(mb, k, at + new Vector3(i * 0.6f - 0.3f, 0, 0.15f), k.F(-25f, 25f), "wood_grey");
                        break;
                    case "plastic_chairs":
                        for (int i = 0; i < 2; i++) Chair(mb, k, at + new Vector3(i * 0.65f - 0.3f, 0, 0.2f), k.F(-35f, 35f), "plastic_white");
                        break;
                    case "rocker":
                        Chair(mb, k, at + new Vector3(0, 0.06f, 0.2f), k.F(-15f, 15f), "wood");
                        mb.Beam("wood", at + new Vector3(-0.24f, 0.03f, -0.1f), at + new Vector3(-0.24f, 0.03f, 0.55f), 0.05f);
                        mb.Beam("wood", at + new Vector3(0.24f, 0.03f, -0.1f), at + new Vector3(0.24f, 0.03f, 0.55f), 0.05f);
                        break;
                    case "glider":
                        mb.Box("metal_dark", at + new Vector3(-0.75f, 0.38f, 0f), at + new Vector3(0.75f, 0.46f, 0.55f));
                        mb.Box("metal_dark", at + new Vector3(-0.75f, 0.46f, -0.02f), at + new Vector3(0.75f, 0.95f, 0.05f));
                        mb.Box("upholstery", at + new Vector3(-0.7f, 0.46f, 0.05f), at + new Vector3(0.7f, 0.54f, 0.5f));
                        foreach (float sx in new[] { -0.8f, 0.8f }) mb.Box("metal_dark", at + new Vector3(sx - 0.03f, 0, 0), at + new Vector3(sx + 0.03f, 0.6f, 0.55f));
                        break;
                    case "couch":
                        mb.Box("upholstery", at + new Vector3(-0.9f, 0, 0f), at + new Vector3(0.9f, 0.45f, 0.8f));
                        mb.Box("upholstery", at + new Vector3(-0.9f, 0.45f, -0.02f), at + new Vector3(0.9f, 0.85f, 0.22f));
                        break;
                    case "recliner":
                        mb.Box("upholstery", at + new Vector3(-0.45f, 0, 0f), at + new Vector3(0.45f, 0.5f, 0.85f));
                        mb.Box("upholstery", at + new Vector3(-0.45f, 0.5f, -0.1f), at + new Vector3(0.45f, 1.05f, 0.2f));
                        break;
                    case "firewood":
                        for (int i = 0; i < 5; i++)
                            mb.Box(i % 2 == 0 ? "wood" : "wood_grey", at + new Vector3(-0.9f, i * 0.22f, -0.05f), at + new Vector3(0.9f, i * 0.22f + 0.2f, 0.4f));
                        mb.Box("tarp_blue", at + new Vector3(-0.95f, 1.1f, -0.08f), at + new Vector3(0.95f, 1.13f, 0.45f));
                        break;
                    case "flag":
                    case "flag_steelers":
                    {
                        var foot = new Vector3(x, fl + 1.55f, zFront + 0.2f);
                        var tip = foot + new Vector3(0, 0.45f, 0.75f);
                        mb.Beam("trim", foot, tip, 0.03f);
                        bool gold = t == "flag_steelers";
                        mb.QuadFacing(gold ? "plain_dark" : "sign_red", tip, tip + new Vector3(0.85f, -0.05f, 0), tip + new Vector3(0.85f, -0.6f, -0.05f), tip + new Vector3(0, -0.55f, 0), Vector3.forward);
                        mb.QuadFacing(gold ? "plain_dark" : "sign_red", tip + new Vector3(0, -0.55f, 0), tip + new Vector3(0.85f, -0.6f, -0.05f), tip + new Vector3(0.85f, -0.05f, 0), tip, Vector3.back);
                        mb.QuadFacing(gold ? "plastic_yellow" : "plastic_white", tip + new Vector3(0, -0.2f, 0.01f), tip + new Vector3(0.85f, -0.25f, 0.01f), tip + new Vector3(0.85f, -0.38f, 0.01f), tip + new Vector3(0, -0.33f, 0.01f), Vector3.forward);
                        break;
                    }
                    case "radio":
                    {
                        // The boom box on the porch rail, an orange cord run in under the door.
                        var rb = new Vector3(x, fl + 0.9f, zFront + 0.12f);
                        mb.Box("metal", rb + new Vector3(-0.38f, 0, -0.1f), rb + new Vector3(0.38f, 0.36f, 0.1f));
                        foreach (float sx in new[] { -0.17f, 0.17f })
                        {
                            var sp = rb + new Vector3(sx, 0.14f, 0.082f);
                            for (int i = 0; i < 6; i++)
                            {
                                float a0 = i * Mathf.PI / 3f, a1 = (i + 1) * Mathf.PI / 3f;
                                mb.TriFacing("plain_dark", sp, sp + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0) * 0.1f, sp + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0) * 0.1f, Vector3.forward);
                            }
                        }
                        mb.Beam("plain_dark", rb + new Vector3(-0.22f, 0.3f, 0), rb + new Vector3(-0.22f, 0.4f, 0), 0.025f);
                        mb.Beam("plain_dark", rb + new Vector3(0.22f, 0.3f, 0), rb + new Vector3(0.22f, 0.4f, 0), 0.025f);
                        mb.Beam("plain_dark", rb + new Vector3(-0.22f, 0.4f, 0), rb + new Vector3(0.22f, 0.4f, 0), 0.025f);
                        mb.Beam("metal", rb + new Vector3(0.25f, 0.3f, 0), rb + new Vector3(0.45f, 0.95f, -0.05f), 0.008f);
                        mb.Beam("sign_orange", rb + new Vector3(0.3f, 0.05f, -0.05f), new Vector3(door + 0.4f, fl + 0.02f, zf + 0.1f), 0.012f);
                        break;
                    }
                    case "dish":
                    {
                        // The satellite dish bolted to the front wall over the porch roof, a metre across.
                        var dc = new Vector3(door + 1.4f, fl + 3.3f, zf + 0.55f);
                        Vector3 du = Vector3.right, dv = new Vector3(0, Mathf.Cos(0.5f), Mathf.Sin(0.5f));
                        var nrm = Vector3.Cross(du, dv);
                        for (int i = 0; i < 10; i++)
                        {
                            float a0 = i * Mathf.PI / 5f, a1 = (i + 1) * Mathf.PI / 5f;
                            Vector3 p0 = dc + (du * Mathf.Cos(a0) + dv * Mathf.Sin(a0)) * 0.5f, p1 = dc + (du * Mathf.Cos(a1) + dv * Mathf.Sin(a1)) * 0.5f;
                            mb.TriFacing("plastic_white", dc - nrm * 0.12f, p0, p1, nrm);
                            mb.TriFacing("metal_dark", dc - nrm * 0.12f, p1, p0, -nrm);
                        }
                        mb.Beam("metal", dc - nrm * 0.1f, new Vector3(dc.x, dc.y - 0.3f, zf + 0.02f), 0.035f);
                        mb.Beam("metal", dc, dc - nrm * -0.45f, 0.012f);
                        mb.Box("plain_dark", dc - nrm * -0.45f - new Vector3(0.05f, 0.05f, 0.05f), dc - nrm * -0.45f + new Vector3(0.05f, 0.05f, 0.05f));
                        break;
                    }
                    case "ladder":
                    {
                        var foot = new Vector3(x, 0f, zFront + 0.9f);
                        var top = new Vector3(x + 0.1f, fl + 2.7f, zFront + 0.1f);
                        for (int i = 0; i < 2; i++)
                            mb.Beam("metal", foot + Vector3.right * (i * 0.42f), top + Vector3.right * (i * 0.42f), 0.04f);
                        for (int i = 1; i < 10; i++) { var r = Vector3.Lerp(foot, top, i / 10f); mb.Beam("metal", r, r + Vector3.right * 0.42f, 0.025f); }
                        break;
                    }
                    case "buckets":
                        for (int i = 0; i < 3; i++) mb.Prism(i == 1 ? "plastic_white" : "plastic_yellow", at + new Vector3(i * 0.32f - 0.3f, 0, 0.3f + (i % 2) * 0.2f), 0.15f, 0.36f, 8, 0.17f);
                        break;
                    case "bikes":
                        for (int i = 0; i < 2; i++)
                        {
                            var c = at + new Vector3(i * 0.35f - 0.2f, 0, 0.3f);
                            mb.Prism("tyre", c + new Vector3(0, 0.32f, -0.5f), 0.3f, 0.04f, 8);
                            mb.Prism("tyre", c + new Vector3(0, 0.32f, 0.5f), 0.3f, 0.04f, 8);
                            mb.Beam(i == 0 ? "sign_red" : "car_blue", c + new Vector3(0, 0.35f, -0.5f), c + new Vector3(0, 0.75f, 0.35f), 0.03f);
                            mb.Beam(i == 0 ? "sign_red" : "car_blue", c + new Vector3(0, 0.35f, 0.5f), c + new Vector3(0, 0.78f, -0.25f), 0.03f);
                        }
                        break;
                    case "stroller":
                        mb.Box("plain_dark", at + new Vector3(-0.3f, 0.3f, 0.1f), at + new Vector3(0.3f, 0.75f, 0.85f));
                        mb.Box("tarp_blue", at + new Vector3(-0.33f, 0.75f, 0.05f), at + new Vector3(0.33f, 0.79f, 0.9f));
                        break;
                    case "goose":
                        // The concrete goose, dressed for the season in a little yellow slicker.
                        mb.Box("plastic_white", at + new Vector3(-0.15f, 0, 0.3f), at + new Vector3(0.15f, 0.3f, 0.75f));
                        mb.Box("plastic_yellow", at + new Vector3(-0.17f, 0.12f, 0.32f), at + new Vector3(0.17f, 0.32f, 0.7f));
                        mb.Beam("plastic_white", at + new Vector3(0, 0.25f, 0.7f), at + new Vector3(0, 0.6f, 0.82f), 0.08f);
                        break;
                    case "antlers":
                    {
                        // A ten-point rack on a dark plaque over the door, bleached by the weather: big enough to read from the street.
                        // On the porch beam where the street sees it, or over the door where there is no porch.
                        var pl = porch ? new Vector3(door, fl + 1.95f, -0.72f) : new Vector3(door, fl + 2.5f, zf + 0.04f);
                        mb.Box("plain_dark", pl + new Vector3(-0.22f, -0.26f, -0.02f), pl + new Vector3(0.22f, 0.26f, 0.04f));
                        foreach (float sx in new[] { -1f, 1f })
                        {
                            Vector3 b0 = pl + new Vector3(sx * 0.08f, 0.1f, 0.1f), b1 = b0 + new Vector3(sx * 0.45f, 0.18f, 0.18f), b2 = b1 + new Vector3(sx * 0.2f, 0.4f, 0.06f), b3 = b2 + new Vector3(-sx * 0.2f, 0.3f, 0f);
                            mb.Beam("bone", b0, b1, 0.075f, 0.06f); mb.Beam("bone", b1, b2, 0.06f, 0.045f); mb.Beam("bone", b2, b3, 0.045f, 0.02f);
                            for (int i = 0; i < 4; i++)
                            {
                                var tb = Vector3.Lerp(b1, b3, i / 3.5f);
                                mb.Beam("bone", tb, tb + new Vector3(-sx * 0.05f, 0.34f - i * 0.04f, 0.03f), 0.045f, 0.015f);
                            }
                        }
                        break;
                    }
                    case "boots":
                        mb.Box("plain_dark", new Vector3(door + 0.55f, fl, zf + 0.15f), new Vector3(door + 0.68f, fl + 0.3f, zf + 0.42f));
                        mb.Box("plain_dark", new Vector3(door + 0.72f, fl, zf + 0.15f), new Vector3(door + 0.85f, fl + 0.3f, zf + 0.42f));
                        break;
                    case "barber_pole":
                    {
                        // A real one, off a shop in the county seat that closed: chrome caps, the stripe in red, white and blue.
                        float bx = door - 0.85f, bz = zf + 0.22f, y0 = fl + 1.15f;
                        mb.Box("metal", new Vector3(bx - 0.04f, y0 + 0.35f, zf + 0.02f), new Vector3(bx + 0.04f, y0 + 0.45f, bz));
                        mb.Prism("metal", new Vector3(bx, y0 - 0.08f, bz), 0.13f, 0.08f, 8, 0.1f);
                        for (int i = 0; i < 9; i++) mb.Prism(i % 3 == 0 ? "sign_red" : i % 3 == 1 ? "plastic_white" : "car_blue", new Vector3(bx, y0 + i * 0.09f, bz), 0.1f, 0.09f, 8);
                        mb.Prism("metal", new Vector3(bx, y0 + 0.81f, bz), 0.12f, 0.06f, 8, 0.1f);
                        mb.Prism("plastic_white", new Vector3(bx, y0 + 0.87f, bz), 0.1f, 0.12f, 8, 0.03f);
                        break;
                    }
                    case "for_rent":
                        mb.PanelFront("sign_white", door + 1.2f, door + 1.75f, fl + 1.2f, fl + 1.55f, zf + 0.02f);
                        mb.PanelFront("sign_red", door + 1.22f, door + 1.73f, fl + 1.45f, fl + 1.53f, zf + 0.025f);
                        break;
                    case "card_in_window":
                        mb.PanelFront("sign_white", door - 1.6f, door - 1.2f, fl + 1.1f, fl + 1.35f, zf + 0.02f);
                        break;
                    case "pumpkins":
                        for (int i = 0; i < 3; i++)
                            mb.Prism(i == 2 ? "rot_orange" : "pumpkin", new Vector3(door + 0.4f + i * 0.08f, (porch ? fl : 0f) + (i == 2 ? -0.18f : 0f), (porch ? -1.0f : 0.5f) + i * 0.15f), 0.17f - i * 0.02f, 0.22f - i * 0.04f, 7, 0.12f);
                        break;
                    case "lights":
                        for (int i = 0; i < 16; i++)
                        {
                            float lx = Mathf.Lerp(-reach + door, reach + door, i / 15f);
                            string bulb = (i % 4) == 0 ? "sign_red" : (i % 4) == 1 ? "plastic_yellow" : (i % 4) == 2 ? "car_blue" : "car_green";
                            mb.Box(bulb, new Vector3(lx - 0.03f, fl + 2.25f - Mathf.Sin(i * 0.9f) * 0.06f, zFront + 0.1f), new Vector3(lx + 0.03f, fl + 2.31f - Mathf.Sin(i * 0.9f) * 0.06f, zFront + 0.16f));
                        }
                        break;
                    case "storm_door":
                    {
                        // The aluminium storm door standing open on its closer: a frame, a glass top and a kick panel,
                        // drawn from both sides so it reads from any angle.
                        var hinge = new Vector3(door + 0.47f, fl + 0.02f, zf + 0.05f);
                        var u = new Vector3(Mathf.Cos(0.95f), 0, Mathf.Sin(0.95f)) * 0.86f;
                        var nrm = new Vector3(-u.z, 0, u.x).normalized;
                        void Sheet(string m, float a0, float a1, float y0, float y1)
                        {
                            Vector3 p0 = hinge + u * a0 + Vector3.up * y0, p1 = hinge + u * a1 + Vector3.up * y0, p2 = hinge + u * a1 + Vector3.up * y1, p3 = hinge + u * a0 + Vector3.up * y1;
                            mb.QuadFacing(m, p0, p1, p2, p3, nrm);
                            mb.QuadFacing(m, p3 + nrm * 0.02f, p2 + nrm * 0.02f, p1 + nrm * 0.02f, p0 + nrm * 0.02f, -nrm);
                        }
                        Sheet("metal", 0f, 0.07f, 0f, 2.04f);
                        Sheet("metal", 0.93f, 1f, 0f, 2.04f);
                        Sheet("metal", 0f, 1f, 1.97f, 2.04f);
                        Sheet("metal", 0f, 1f, 0f, 0.75f);
                        Sheet("metal", 0f, 1f, 0.95f, 1.03f);
                        Sheet("glass", 0.07f, 0.93f, 1.03f, 1.97f);
                        break;
                    }
                    case "cooler":
                        mb.Box("plastic_red", at + new Vector3(-0.35f, 0, 0.3f), at + new Vector3(0.35f, 0.4f, 0.75f));
                        mb.Box("plastic_white", at + new Vector3(-0.36f, 0.4f, 0.29f), at + new Vector3(0.36f, 0.45f, 0.76f));
                        break;
                    case "coffee_can":
                        mb.Prism("metal", at + new Vector3(0.1f, 0, 0.5f), 0.08f, 0.17f, 8);
                        break;
                }
            }
        }

        static void Chair(MeshBuilder mb, Look k, Vector3 at, float turn, string mat)
        {
            var rot = Quaternion.Euler(0, turn, 0);
            System.Func<float, float, float, Vector3> v = (x, y, z) => at + rot * new Vector3(x, y, z);
            mb.Box(mat, at + new Vector3(-0.22f, 0.42f, -0.2f), at + new Vector3(0.22f, 0.47f, 0.22f));
            mb.Beam(mat, v(-0.2f, 0.45f, -0.2f), v(-0.2f, 0.95f, -0.24f), 0.04f);
            mb.Beam(mat, v(0.2f, 0.45f, -0.2f), v(0.2f, 0.95f, -0.24f), 0.04f);
            mb.Beam(mat, v(-0.2f, 0.85f, -0.22f), v(0.2f, 0.85f, -0.22f), 0.06f);
            foreach (var c in new[] { new Vector2(-0.19f, -0.18f), new Vector2(0.19f, -0.18f), new Vector2(-0.19f, 0.19f), new Vector2(0.19f, 0.19f) })
                mb.Beam(mat, v(c.x, 0f, c.y), v(c.x, 0.43f, c.y), 0.035f);
        }
    }
}
