using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    public static partial class BuildingBuilder
    {
        /// <summary>
        /// The parts of a lived-in house that change when you can walk into it: hollow walls with real openings, a
        /// front door that swings, windows where the home file puts them, each with an inside. House() calls these in
        /// place of the solid body, so the outside keeps all its age: the lean, the sag, the siding, the porch.
        /// </summary>
        static class HouseShell
        {
            /// <summary>The ground floor's height above the walk: fixed, so a home's file can count on it.</summary>
            public const float Floor = 0.5f;
            /// <summary>How thick a frame house's walls are.</summary>
            public const float Thick = 0.2f;

            public static int PorchKind(string porch)
            {
                switch (porch) { case "part": return 1; case "stoop": return 3; default: return 0; }
            }

            /// <summary>The dark band at floor level round the body, outside only, and broken at the doorway.</summary>
            public static void SillBand(MeshBuilder mb, float hw, float zf, float zb, float fl)
            {
                float y0 = fl - 0.02f, y1 = fl + 0.04f;
                mb.Box("trim_dark", new Vector3(-hw - 0.01f, y0, zb - 0.01f), new Vector3(hw + 0.01f, y1, zb + 0.02f));
                mb.Box("trim_dark", new Vector3(-hw - 0.01f, y0, zb), new Vector3(-hw + 0.02f, y1, zf + 0.01f));
                mb.Box("trim_dark", new Vector3(hw - 0.02f, y0, zb), new Vector3(hw + 0.01f, y1, zf + 0.01f));
                // The front band goes in after the door is known: see FrontDoor.
            }

            /// <summary>The front door: a real one, 1.4 m clear so locals can walk through, and the band either side of it.</summary>
            public static void FrontDoor(MeshBuilder mb, BuildingPlan p, float door, float dw, float fl, float zf)
            {
                float a = door - dw * 0.5f, b = door + dw * 0.5f, hw = p.Width * 0.5f;
                if (_doorsOut != null) DoorLeaf(mb, new Vector3(door, fl, zf - Thick * 0.5f), 0f, dw - 0.02f, 2.2f, "door_house_" + (1 + Pick(door, p.Width, p.Depth, 2)));
                _holes.Add(new HomeHole { A0 = a, A1 = b, Y0 = fl, Y1 = fl + 2.25f, Face = 'f', Inner = zf - Thick, Pic = zf - 0.02f, Window = false });
                mb.Box("trim_dark", new Vector3(-hw - 0.01f, fl - 0.02f, zf - 0.02f), new Vector3(a, fl + 0.04f, zf + 0.01f));
                mb.Box("trim_dark", new Vector3(b, fl - 0.02f, zf - 0.02f), new Vector3(hw + 0.01f, fl + 0.04f, zf + 0.01f));
                mb.Box("trim_dark", new Vector3(a, fl + 2.2f - 0.035f, zf - Thick + 0.02f), new Vector3(b, fl + 2.25f, zf - Thick + 0.06f));   // the stop it shuts against
            }

            /// <summary>Windows from the home file, or an even set; drawn as the town draws them, and cut through.</summary>
            public static void Windows(MeshBuilder mb, Look k, HomePlan home, BuildingPlan p, float hw, float zf, float zb, float fl, float sh, int storeys, bool brick, string trim)
            {
                var list = home.House.Windows;
                float xi1 = hw - Thick, zif = zf - Thick, door = p.Doors[0];
                if (list == null)
                {
                    list = new List<HomeWindow>();
                    float iw = p.Width - 2 * Thick, bd = zf - zb, id = bd - 2 * Thick;
                    for (int s = 0; s < storeys; s++)
                    {
                        int n = Mathf.Clamp(Mathf.RoundToInt(p.Width / 3.1f), 2, 4);
                        for (int i = 0; i < n; i++)
                        {
                            float x = (i + 0.5f) * iw / n;
                            if (s == 0 && Mathf.Abs((xi1 - x) - door) < 1.3f) continue;
                            list.Add(new HomeWindow { Side = "front", Along = x, Level = s });
                        }
                        int m = Mathf.Clamp(Mathf.RoundToInt(bd / 3.4f), 1, 4);
                        for (int i = 0; i < m; i++)
                        {
                            list.Add(new HomeWindow { Side = "left", Along = (i + 0.5f) * id / m, Level = s });
                            list.Add(new HomeWindow { Side = "right", Along = (i + 0.5f) * id / m, Level = s });
                        }
                    }
                }
                foreach (var w in list)
                {
                    float y0 = fl + Mathf.Clamp(w.Level, 0, storeys - 1) * sh;
                    float sill = y0 + w.Sill, top = Mathf.Min(y0 + sh - 0.3f, sill + w.H);
                    if (top - sill < 0.3f) continue;
                    if (w.Side == "front")
                    {
                        float cx = xi1 - w.Along;
                        Window(mb, k, cx, sill, top, w.W, zf, brick, trim, true);
                        _holes.Add(new HomeHole { A0 = cx - w.W * 0.5f, A1 = cx + w.W * 0.5f, Y0 = sill, Y1 = top, Face = 'f', Inner = zf - Thick, Pic = zf - 0.02f, Window = true });
                    }
                    else
                    {
                        bool plusX = w.Side == "left";                // the left as you face it from the street is the house's +x
                        float x = plusX ? hw : -hw, cz = zif - w.Along;
                        SideWindow(mb, k, x, plusX, cz, sill, top, w.W, brick, trim);
                        _holes.Add(new HomeHole { A0 = cz - w.W * 0.5f, A1 = cz + w.W * 0.5f, Y0 = sill, Y1 = top, Face = plusX ? 'p' : 'm', Inner = plusX ? hw - Thick : -hw + Thick, Pic = plusX ? hw - 0.02f : -hw + 0.02f, Window = true });
                    }
                }
            }

            /// <summary>The four walls of the body, hollow, with every opening recorded so far cut through them.</summary>
            public static void Walls(MeshBuilder mb, string wall, float hw, float zf, float zb, float fl, float h)
            {
                var front = new List<Vector4>(); var plus = new List<Vector4>(); var minus = new List<Vector4>();
                foreach (var o in _holes)
                {
                    var v = new Vector4(o.A0, o.A1, o.Y0, o.Y1);
                    if (o.Face == 'f') front.Add(v); else if (o.Face == 'p') plus.Add(v); else if (o.Face == 'm') minus.Add(v);
                }
                foreach (var q in Pieces(-hw, hw, fl, h, front)) mb.Box(wall, new Vector3(q.x, q.z, zf - Thick), new Vector3(q.y, q.w, zf));
                mb.Box(wall, new Vector3(-hw, fl, zb), new Vector3(hw, h, zb + Thick));
                foreach (var q in Pieces(zb + Thick, zf - Thick, fl, h, plus)) mb.Box(wall, new Vector3(hw - Thick, q.z, q.x), new Vector3(hw, q.w, q.y));
                foreach (var q in Pieces(zb + Thick, zf - Thick, fl, h, minus)) mb.Box(wall, new Vector3(-hw, q.z, q.x), new Vector3(-hw + Thick, q.w, q.y));
            }
        }
    }
}
