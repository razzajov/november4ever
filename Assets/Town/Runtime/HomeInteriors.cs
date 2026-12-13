using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The insides of the locals' homes, built from their HomePlan files: rooms on any floor, real stairs up and
    /// down, doorways with doors, the front windows seen from inside, the furniture, the pictures on the walls and
    /// the lights. You walk in through the street door and up the stairs: no loading, no fade.
    /// </summary>
    public static partial class BuildingBuilder
    {
        /// <summary>
        /// An opening cut in an outside wall during this Build (a window or a door), for the rooms inside to leave clear.
        /// Face: 'f' the front wall, 'b' the back wall, 'p' the +x side wall, 'm' the -x side. A0..A1 run along the wall in building space
        /// (x on the front, z on the sides); Inner is the wall's inside face and Pic where the window's inside goes.
        /// </summary>
        struct HomeHole { public float A0, A1, Y0, Y1, Inner, Pic; public bool Window; public char Face; }
        static readonly List<HomeHole> _holes = new List<HomeHole>();
        static bool _recordHoles;

        /// <summary>From Bay: an opening in a shop or walk-up front, whose wall runs from z 0 back to -Wall.</summary>
        static void RecordHole(float x0, float x1, float y0, float y1, bool window)
        {
            if (_recordHoles) _holes.Add(new HomeHole { A0 = x0, A1 = x1, Y0 = y0, Y1 = y1, Window = window, Face = 'f', Inner = -Wall, Pic = -0.168f });
        }

        /// <summary>The back door's opening, in the back wall whose inside face is at z = inner.</summary>
        static void RecordBackHole(float x0, float x1, float y0, float y1, float inner)
        {
            if (_recordHoles) _holes.Add(new HomeHole { A0 = x0, A1 = x1, Y0 = y0, Y1 = y1, Window = false, Face = 'b', Inner = inner, Pic = inner });
        }

        /// <summary>Where the rooms of a home go in a building: its inside faces, floor heights and storeys.</summary>
        sealed class HomeFrame
        {
            public float Xi0, Xi1, Zf, Zb;
            /// <summary>Ground floor height; the first floor's; a storey's height above that; the top storey's ceiling.</summary>
            public float Base, Level1, UpperH, TopCeil, Height;
            public int Storeys;
        }

        /// <summary>True for a building whose inside is someone's home laid out in a file.</summary>
        static bool IsHome(BuildingPlan p) { return p.Enterable && p.Interior == "home" && HomePlan.For(p.Id) != null; }

        /// <summary>A home over a shop you can walk into (the diner, the bodega): its file, or null.</summary>
        static HomePlan Upstairs(BuildingPlan p)
        {
            if (!p.Enterable || p.Interior == "home" || p.Style == "house") return null;
            var plan = HomePlan.For(p.Id);
            return plan != null && !string.IsNullOrEmpty(plan.Entry) ? plan : null;
        }

        /// <summary>Narrows the shop to leave out the home's ground floor rooms (its stair) at either end.</summary>
        static void UpstairsStrip(HomePlan plan, float fullX0, float fullX1, ref float xi0, ref float xi1)
        {
            foreach (var r in plan.Rooms)
            {
                if (r.Level != 0) continue;
                float a = fullX1 - r.X[1], b = fullX1 - r.X[0];          // the room in building x
                if (a < fullX0 + 0.1f) xi0 = Mathf.Max(xi0, b);
                else if (b > fullX1 - 0.1f) xi1 = Mathf.Min(xi1, a);
                else Debug.LogWarning("Homes: " + plan.Place + ": the ground floor room " + r.Id + " must run to one end of the shop.");
            }
        }

        const float Half = 0.05f;            // half a partition: each room builds its own side
        const float Rise = 0.18f, Run = 0.28f;

        sealed class HomeBuild
        {
            public MeshBuilder Mb; public BuildingPlan P; public HomePlan Plan; public HomeFrame F;
            public List<LocalAnchor> Anchors; public List<LocalProp> Props;
            public float Xi0 { get { return F.Xi0; } }
            public float Xi1 { get { return F.Xi1; } }
            public float Zf { get { return F.Zf; } }
            public float Zb { get { return F.Zb; } }
            public float Base { get { return F.Base; } }
            // Building space from the file's. The file's x runs from the left wall as you face the building from the
            // street, which is the building's +x side (its front faces +z), so x counts down in building space.
            public float BX(float x) { return Xi1 - x; }
            public float BZ(float z) { return Zf - z; }
            public float LevelY(int level)
            {
                if (level < 0) return F.Base + level * 2.7f;
                if (level == 0) return F.Base;
                return F.Level1 + (level - 1) * F.UpperH;
            }
            /// <summary>Ceiling height of a level, in building space.</summary>
            public float CeilY(int level)
            {
                if (level + 1 < F.Storeys) return LevelY(level + 1) - 0.2f;
                return Mathf.Max(LevelY(level) + 2.3f, F.TopCeil);
            }
        }

        /// <summary>Builds the home laid out for p. Call in place of Shell and Furnish.</summary>
        static void BuildHome(MeshBuilder mb, BuildingPlan p, List<LocalAnchor> anchors, List<LocalProp> props, HomeFrame frame)
        {
            if (_plainPass) return;
            var hb = new HomeBuild { Mb = mb, P = p, Plan = HomePlan.For(p.Id), F = frame, Anchors = anchors, Props = props ?? new List<LocalProp>() };
            var plan = hb.Plan;

            // How high anything inside reaches, for the lighting's box and the solid cap over the rooms.
            float top = 0f;
            foreach (var r in plan.Rooms) top = Mathf.Max(top, RoomTopY(hb, r));
            p.RoomTop = top + 0.25f;
            BeginInterior(mb, p.Id, "home", hb.Xi0, hb.Xi1, hb.Zb, hb.Zf, top);
            if (LastInterior != null && hb.Base != 0) LastInterior.Min.y = mb.Matrix.MultiplyPoint3x4(new Vector3(0, hb.Base, 0)).y;

            // Doorways first, so the walls know where to leave gaps.
            var gaps = new Dictionary<string, List<Vector4>>();     // room|side -> (from, to, bottom, top) along that side
            foreach (var o in plan.Openings) Doorway(hb, o, gaps);

            for (int i = 0; i < plan.Rooms.Count; i++) RoomShell(hb, plan.Rooms[i], i, gaps);
            for (int i = 0; i < plan.Things.Count; i++) Thing(hb, plan.Things[i], i);
            foreach (var panel in plan.Panels) Picture(hb, panel);
            foreach (var spot in plan.Spots)
            {
                var r = plan.Room(spot.Value.Room);
                if (r == null || spot.Value.At == null || spot.Value.At.Length < 2) { Debug.LogWarning("Homes: " + p.Id + ": spot for " + spot.Key + " names no room or no at."); continue; }
                var at = RoomPoint(hb, r, spot.Value.At[0], spot.Value.At[1]);
                anchors.Add(new LocalAnchor("home_" + spot.Key, at, -spot.Value.Yaw));
            }
            // The middle of each room, facing the street: for the preview shots, and for anything that wants a room by name.
            // A stair room's is in the clear floor at the foot of the flight, not under it.
            foreach (var r in plan.Rooms)
            {
                float mx = (r.X[1] - r.X[0]) * 0.5f, mz = (r.Z[1] - r.Z[0]) * 0.5f;
                if (r.Stair != null)
                {
                    float clear = StairClear(hb, r) * 0.5f;
                    switch (r.Stair.Toward)
                    {
                        case "back": mz = clear; break;
                        case "front": mz = r.Z[1] - r.Z[0] - clear; break;
                        case "right": mx = clear; break;
                        default: mx = r.X[1] - r.X[0] - clear; break;
                    }
                }
                anchors.Add(new LocalAnchor(p.Id + "_room_" + r.Id, RoomPoint(hb, r, mx, mz), 0));
            }
            // Just inside the street door.
            float dx = p.Doors.Count > 0 ? p.Doors[0] : 0f;
            anchors.Add(new LocalAnchor(p.Id + "_inside", new Vector3(dx, hb.Base, hb.Zf - 1.3f), 180));
            bool doorInside = false;
            foreach (var r in plan.Rooms)
                if (r.Level == 0 && hb.BX(r.X[1]) < dx && hb.BX(r.X[0]) > dx && r.Z[0] < 0.1f) doorInside = true;
            if (!doorInside) Debug.LogWarning("Homes: " + p.Id + ": no ground floor room reaches the street door at x " + (hb.Xi1 - dx).ToString("0.0") + " from the left wall.");
        }

        static float RoomTopY(HomeBuild hb, HomeRoom r)
        {
            int topLevel = r.Stair != null ? Mathf.Max(r.Level, r.Stair.To) : r.Level;
            float c = r.Ceiling > 0 && r.Stair == null ? hb.LevelY(r.Level) + r.Ceiling : hb.CeilY(topLevel);
            return c;
        }

        static Vector3 RoomPoint(HomeBuild hb, HomeRoom r, float x, float z)
        {
            return new Vector3(hb.BX(r.X[0] + x), hb.LevelY(r.Level), hb.BZ(r.Z[0] + z));
        }

        // ---- doorways ----

        static void Doorway(HomeBuild hb, HomeOpening o, Dictionary<string, List<Vector4>> gaps)
        {
            if (o.Between == null || o.Between.Count < 2) return;
            HomeRoom a = hb.Plan.Room(o.Between[0]), b = hb.Plan.Room(o.Between[1]);
            if (a == null || b == null) { Debug.LogWarning("Homes: " + hb.P.Id + ": doorway between unknown rooms " + string.Join(", ", o.Between.ToArray())); return; }
            string sideA, sideB; float from, to, line; bool alongX;
            if (!Shared(a, b, out sideA, out sideB, out from, out to, out line, out alongX))
            {
                Debug.LogWarning("Homes: " + hb.P.Id + ": rooms " + a.Id + " and " + b.Id + " do not touch, so no doorway between them.");
                return;
            }
            float w = Mathf.Min(o.Width, to - from - 0.1f), c = o.Along >= 0 ? from + o.Along : (from + to) * 0.5f;
            c = Mathf.Clamp(c, from + w * 0.5f + 0.05f, to - w * 0.5f - 0.05f);
            float y0 = hb.LevelY(a.Level);
            AddGap(gaps, a.Id + "|" + sideA, c - w * 0.5f, c + w * 0.5f, 0, o.Height);
            AddGap(gaps, b.Id + "|" + sideB, c - w * 0.5f, c + w * 0.5f, 0, o.Height);
            // The head of the doorway: a bit of wall over it, and a frame.
            Vector3 centre = alongX ? new Vector3(hb.BX(c), y0, hb.BZ(line)) : new Vector3(hb.BX(line), y0, hb.BZ(c));
            float ext = w * 0.5f + 0.07f;
            if (alongX)
            {
                hb.Mb.Box("trim", new Vector3(centre.x - ext, y0 + o.Height, centre.z - Half - 0.02f), new Vector3(centre.x + ext, y0 + o.Height + 0.08f, centre.z + Half + 0.02f));
                foreach (float s in new[] { -1f, 1f })
                    hb.Mb.Box("trim", new Vector3(centre.x + s * (w * 0.5f) - (s < 0 ? 0.07f : 0f), y0, centre.z - Half - 0.02f), new Vector3(centre.x + s * (w * 0.5f) + (s > 0 ? 0.07f : 0f), y0 + o.Height, centre.z + Half + 0.02f));
            }
            else
            {
                hb.Mb.Box("trim", new Vector3(centre.x - Half - 0.02f, y0 + o.Height, centre.z - ext), new Vector3(centre.x + Half + 0.02f, y0 + o.Height + 0.08f, centre.z + ext));
                foreach (float s in new[] { -1f, 1f })
                    hb.Mb.Box("trim", new Vector3(centre.x - Half - 0.02f, y0, centre.z + s * (w * 0.5f) - (s < 0 ? 0.07f : 0f)), new Vector3(centre.x + Half + 0.02f, y0 + o.Height, centre.z + s * (w * 0.5f) + (s > 0 ? 0.07f : 0f)));
            }
            if (!string.IsNullOrEmpty(o.Door) && o.Door != "none")
                DoorLeaf(hb.Mb, centre, alongX ? 0f : 90f, w - 0.02f, o.Height - 0.03f, o.Door);
        }

        /// <summary>Where two rooms on one level touch: the side of each, the stretch they share, and the line it is on (file space).</summary>
        static bool Shared(HomeRoom a, HomeRoom b, out string sideA, out string sideB, out float from, out float to, out float line, out bool alongX)
        {
            const float tol = 0.12f;
            sideA = sideB = null; from = to = line = 0; alongX = false;
            if (a.Level != b.Level) return false;
            // A side running along x (constant z): front or back.
            if (Mathf.Abs(a.Z[1] - b.Z[0]) < tol || Mathf.Abs(a.Z[0] - b.Z[1]) < tol)
            {
                bool aFront = Mathf.Abs(a.Z[0] - b.Z[1]) < tol;
                from = Mathf.Max(a.X[0], b.X[0]); to = Mathf.Min(a.X[1], b.X[1]);
                if (to - from > 0.5f)
                {
                    sideA = aFront ? "front" : "back"; sideB = aFront ? "back" : "front";
                    line = aFront ? a.Z[0] : a.Z[1]; alongX = true;
                    return true;
                }
            }
            if (Mathf.Abs(a.X[1] - b.X[0]) < tol || Mathf.Abs(a.X[0] - b.X[1]) < tol)
            {
                bool aLeft = Mathf.Abs(a.X[0] - b.X[1]) < tol;
                from = Mathf.Max(a.Z[0], b.Z[0]); to = Mathf.Min(a.Z[1], b.Z[1]);
                if (to - from > 0.5f)
                {
                    sideA = aLeft ? "left" : "right"; sideB = aLeft ? "right" : "left";
                    line = aLeft ? a.X[0] : a.X[1]; alongX = false;
                    return true;
                }
            }
            return false;
        }

        static void AddGap(Dictionary<string, List<Vector4>> gaps, string key, float from, float to, float y0, float y1)
        {
            List<Vector4> list;
            if (!gaps.TryGetValue(key, out list)) gaps[key] = list = new List<Vector4>();
            list.Add(new Vector4(from, to, y0, y1));
        }

        // ---- rooms ----

        static void RoomShell(HomeBuild hb, HomeRoom r, int index, Dictionary<string, List<Vector4>> gaps)
        {
            var mb = hb.Mb;
            float y0 = hb.LevelY(r.Level), yTop = RoomTopY(hb, r);
            float x0 = hb.BX(r.X[1]), x1 = hb.BX(r.X[0]), zf = hb.BZ(r.Z[0]), zb = hb.BZ(r.Z[1]);    // x0 < x1, zf > zb

            // Floor: on the ground it lies on the pad; upstairs it is a slab, which is also the ceiling below.
            if (r.Level == 0) { float fy = hb.Base + 0.004f; mb.Quad(r.Floor, new Vector3(x0, fy, zb), new Vector3(x0, fy, zf), new Vector3(x1, fy, zf), new Vector3(x1, fy, zb)); }
            else mb.Box(r.Floor, new Vector3(x0, y0 - 0.25f, zb), new Vector3(x1, y0, zf));
            if (r.Level < 0)
            {
                // A basement digs into the ground: the outside walls are bare block below the street.
                float gy = hb.Base;
                mb.Box("block_inside", new Vector3(x0 - 0.3f, y0 - 0.25f, zb - 0.3f), new Vector3(x0, gy, zf + 0.3f));
                mb.Box("block_inside", new Vector3(x1, y0 - 0.25f, zb - 0.3f), new Vector3(x1 + 0.3f, gy, zf + 0.3f));
                mb.Box("block_inside", new Vector3(x0, y0 - 0.25f, zb - 0.3f), new Vector3(x1, gy, zb));
                mb.Box("block_inside", new Vector3(x0, y0 - 0.25f, zf), new Vector3(x1, gy, zf + 0.3f));
            }
            // Ceiling, kept inside the slab above so the two never fight.
            mb.Box("ceiling", new Vector3(x0, yTop, zb), new Vector3(x1, yTop + 0.1f, zf));

            if (r.Stair != null) Stair(hb, r);

            foreach (var side in new[] { "front", "back", "left", "right" })
            {
                if (r.Open.Contains(side)) continue;
                float wallTop = yTop;
                // A stair's top end only walls up to the floor it arrives on: above that is the landing.
                if (r.Stair != null && r.Stair.Toward == side) wallTop = hb.LevelY(r.Stair.To);
                List<Vector4> g;
                gaps.TryGetValue(r.Id + "|" + side, out g);
                Side(hb, r, side, y0, wallTop, g);
            }

            // Lights.
            var lights = r.Lights;
            if (lights == null) lights = new List<HomeLight> { new HomeLight { Kind = r.Stair != null ? "bare" : "ceiling" } };
            foreach (var l in lights)
            {
                float lx = l.At != null && l.At.Length >= 2 ? hb.BX(r.X[0] + l.At[0]) : (x0 + x1) * 0.5f;
                float lz = l.At != null && l.At.Length >= 2 ? hb.BZ(r.Z[0] + l.At[1]) : (zf + zb) * 0.5f;
                Fitting(hb, l.Kind, lx, lz, yTop, l.Y > 0 ? y0 + l.Y : 0);
            }
        }

        /// <summary>One side of a room: wallpaper over the building's own wall, or half a partition, with doorways and windows left open.</summary>
        static void Side(HomeBuild hb, HomeRoom r, string side, float y0, float y1, List<Vector4> gaps)
        {
            var mb = hb.Mb;
            float x0 = hb.BX(r.X[1]), x1 = hb.BX(r.X[0]), zf = hb.BZ(r.Z[0]), zb = hb.BZ(r.Z[1]);     // x0 < x1: left is x1
            bool alongX = side == "front" || side == "back";
            // The stretch of the side in file space, and where it lies.
            float from = alongX ? r.X[0] : r.Z[0], to = alongX ? r.X[1] : r.Z[1];
            const float tol = 0.08f;
            bool outside;
            switch (side)
            {
                case "front": outside = hb.BZ(r.Z[0]) > hb.Zf - tol; break;
                case "back": outside = hb.BZ(r.Z[1]) < hb.Zb + tol; break;
                case "left": outside = x1 > hb.Xi1 - tol; break;
                default: outside = x0 < hb.Xi0 + tol; break;
            }
            var holes = new List<Vector4>();
            if (gaps != null) foreach (var g in gaps) holes.Add(new Vector4(g.x, g.y, y0 + g.z, y0 + g.w));
            char face = side == "front" ? 'f' : side == "left" ? 'p' : side == "right" ? 'm' : 'b';
            if (outside)
            {
                // Windows and doors the outside wall already has: leave them clear, and give each window its inside.
                foreach (var h in _holes)
                {
                    if (h.Face != face) continue;
                    bool across = face == 'f' || face == 'b';
                    float hx0 = across ? hb.Xi1 - h.A1 : hb.Zf - h.A1, hx1 = across ? hb.Xi1 - h.A0 : hb.Zf - h.A0;     // to the file's
                    if (hx1 <= from || hx0 >= to || h.Y1 <= y0 || h.Y0 >= y1) continue;
                    holes.Add(new Vector4(hx0, hx1, h.Y0, h.Y1));
                    if (h.Window && hx0 >= from - 0.05f && hx1 <= to + 0.05f && h.Y1 <= y1 + 0.3f) InsideWindow(hb, r, h);
                }
            }
            // The face: x or z, and which way it looks.
            string mat = r.Wall;
            if (outside)
            {
                // Paint or paper over the inside of the building's wall.
                float at = side == "front" ? hb.Zf - 0.01f : side == "back" ? hb.Zb + 0.01f : side == "left" ? hb.Xi1 - 0.01f : hb.Xi0 + 0.01f;
                foreach (var q in Pieces(from, to, y0, y1, holes))
                    Face(hb, side, at, q, mat);
            }
            else
            {
                float at = side == "front" ? zf : side == "back" ? zb : side == "left" ? x1 : x0;
                float inward = side == "front" ? -Half : side == "back" ? Half : side == "left" ? -Half : Half;
                foreach (var q in Pieces(from, to, y0, y1, holes))
                {
                    if (alongX) mb.Box(mat, new Vector3(hb.BX(q.x), q.z, Mathf.Min(at, at + inward)), new Vector3(hb.BX(q.y), q.w, Mathf.Max(at, at + inward)));
                    else mb.Box(mat, new Vector3(Mathf.Min(at, at + inward), q.z, hb.BZ(q.y)), new Vector3(Mathf.Max(at, at + inward), q.w, hb.BZ(q.x)));
                }
            }
            // Skirting along the bottom, broken at doorways.
            if (!string.IsNullOrEmpty(r.Skirting))
            {
                float at = outside ? (side == "front" ? hb.Zf : side == "back" ? hb.Zb : side == "left" ? hb.Xi1 : hb.Xi0)
                                   : (side == "front" ? zf - Half : side == "back" ? zb + Half : side == "left" ? x1 - Half : x0 + Half);
                float inward = side == "front" ? -0.025f : side == "back" ? 0.025f : side == "left" ? -0.025f : 0.025f;
                foreach (var q in Pieces(from, to, y0, y0 + 0.11f, holes))
                {
                    if (q.z > y0 + 0.01f) continue;
                    if (alongX) mb.Box(r.Skirting, new Vector3(hb.BX(q.x), y0, Mathf.Min(at, at + inward)), new Vector3(hb.BX(q.y), y0 + 0.11f, Mathf.Max(at, at + inward)));
                    else mb.Box(r.Skirting, new Vector3(Mathf.Min(at, at + inward), y0, hb.BZ(q.y)), new Vector3(Mathf.Max(at, at + inward), y0 + 0.11f, hb.BZ(q.x)));
                }
            }
        }

        static void Face(HomeBuild hb, string side, float at, Vector4 q, string mat)
        {
            var mb = hb.Mb;
            switch (side)
            {
                case "front":
                    mb.QuadFacing(mat, new Vector3(hb.BX(q.x), q.z, at), new Vector3(hb.BX(q.x), q.w, at), new Vector3(hb.BX(q.y), q.w, at), new Vector3(hb.BX(q.y), q.z, at), Vector3.back); break;
                case "back":
                    mb.QuadFacing(mat, new Vector3(hb.BX(q.x), q.z, at), new Vector3(hb.BX(q.x), q.w, at), new Vector3(hb.BX(q.y), q.w, at), new Vector3(hb.BX(q.y), q.z, at), Vector3.forward); break;
                case "left":
                    mb.QuadFacing(mat, new Vector3(at, q.z, hb.BZ(q.x)), new Vector3(at, q.w, hb.BZ(q.x)), new Vector3(at, q.w, hb.BZ(q.y)), new Vector3(at, q.z, hb.BZ(q.y)), Vector3.left); break;
                default:
                    mb.QuadFacing(mat, new Vector3(at, q.z, hb.BZ(q.x)), new Vector3(at, q.w, hb.BZ(q.x)), new Vector3(at, q.w, hb.BZ(q.y)), new Vector3(at, q.z, hb.BZ(q.y)), Vector3.right); break;
            }
        }

        /// <summary>A stretch of wall from..to, y0..y1, cut into rectangles around the holes (each from, to, bottom, top).</summary>
        static List<Vector4> Pieces(float from, float to, float y0, float y1, List<Vector4> holes)
        {
            var cuts = new List<float> { from, to };
            foreach (var h in holes)
            {
                if (h.x > from && h.x < to) cuts.Add(h.x);
                if (h.y > from && h.y < to) cuts.Add(h.y);
            }
            cuts.Sort();
            var outList = new List<Vector4>();
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float a = cuts[i], b = cuts[i + 1];
                if (b - a < 0.005f) continue;
                float mid = (a + b) * 0.5f;
                var spans = new List<Vector2>();
                foreach (var h in holes)
                    if (h.x <= mid && h.y >= mid && h.w > y0 && h.z < y1) spans.Add(new Vector2(Mathf.Max(h.z, y0), Mathf.Min(h.w, y1)));
                spans.Sort((p, q) => p.x.CompareTo(q.x));
                float y = y0;
                foreach (var s in spans)
                {
                    if (s.x > y + 0.005f) outList.Add(new Vector4(a, b, y, s.x));
                    y = Mathf.Max(y, s.y);
                }
                if (y1 > y + 0.005f) outList.Add(new Vector4(a, b, y, y1));
            }
            return outList;
        }

        /// <summary>A window from inside: what you see through the glass, a sill, the reveal painted like the room.</summary>
        static void InsideWindow(HomeBuild hb, HomeRoom r, HomeHole h)
        {
            var mb = hb.Mb;
            string pic = !string.IsNullOrEmpty(r.Window) ? r.Window : "home_pane_" + (1 + Pick(h.A0 + 0.3f, h.Y0, hb.Xi1, 5));
            // Points by along the wall, height, and depth through it (z on the front, x on the sides).
            System.Func<float, float, float, Vector3> at = (a, y, c) => h.Face == 'f' ? new Vector3(a, y, c) : new Vector3(c, y, a);
            float inward = h.Face == 'p' ? -1f : 1f;                       // which way into the room, along the depth axis
            if (h.Face == 'f') inward = -1f;
            Vector3 alongV = h.Face == 'f' ? Vector3.right : Vector3.forward;
            if (h.Face == 'f') mb.PanelBack(pic, h.A0, h.A1, h.Y0, h.Y1, h.Pic);
            else mb.PanelSide(pic, h.Pic, h.A0, h.A1, h.Y0, h.Y1, h.Face == 'm');
            // Reveal, so the cut through the wall reads as plaster and not brick or siding.
            float ci = h.Inner + inward * 0.01f, co = h.Pic;
            mb.QuadFacing(r.Wall, at(h.A0, h.Y0, ci), at(h.A0, h.Y1, ci), at(h.A0, h.Y1, co), at(h.A0, h.Y0, co), alongV);
            mb.QuadFacing(r.Wall, at(h.A1, h.Y0, ci), at(h.A1, h.Y1, ci), at(h.A1, h.Y1, co), at(h.A1, h.Y0, co), -alongV);
            mb.QuadFacing(r.Wall, at(h.A0, h.Y1, ci), at(h.A1, h.Y1, ci), at(h.A1, h.Y1, co), at(h.A0, h.Y1, co), Vector3.down);
            // A sill with a lip.
            mb.Box("trim", at(h.A0 - 0.06f, h.Y0 - 0.04f, ci + inward * 0.1f), at(h.A1 + 0.06f, h.Y0, co));
            float ceil = RoomTopY(hb, r);
            float yaw = h.Face == 'f' ? 180f : h.Face == 'p' ? -90f : 90f;
            Fixture(mb, "window", at((h.A0 + h.A1) * 0.5f, Mathf.Min(h.Y1, ceil) - 0.25f, ci + inward * 0.15f), yaw);
        }

        // ---- stairs ----

        static void Stair(HomeBuild hb, HomeRoom r)
        {
            var mb = hb.Mb;
            var s = r.Stair;
            float yA = hb.LevelY(r.Level), yB = hb.LevelY(s.To);
            if (yB <= yA) { Debug.LogWarning("Homes: " + hb.P.Id + ": the stair in " + r.Id + " must climb: put a stair down in the room below, climbing up."); return; }
            float dy = yB - yA;
            int n = Mathf.Max(1, Mathf.CeilToInt(dy / Rise));
            float rise = dy / n;
            bool alongZ = s.Toward == "back" || s.Toward == "front";
            float len = alongZ ? r.Z[1] - r.Z[0] : r.X[1] - r.X[0];
            float run = Mathf.Min(Run, (len - 0.3f) / n);
            if (run < 0.24f) Debug.LogWarning("Homes: " + hb.P.Id + ": room " + r.Id + " is too short for its stair (" + n + " steps need " + (n * Run).ToString("0.0") + " m).");
            float w0 = (alongZ ? r.X[0] : r.Z[0]) + Half, w1 = (alongZ ? r.X[1] : r.Z[1]) - Half;
            // Steps fill the far end of the room, the top step at the far wall, each solid down to the floor.
            for (int i = 0; i < n; i++)
            {
                float t0 = len - (n - i) * run, t1 = t0 + run;          // along the climb, from the room's near side
                float yTop = yA + (i + 1) * rise, yBot = yA;
                Vector3 a = StairPoint(hb, r, s.Toward, t0, w0, yBot), b = StairPoint(hb, r, s.Toward, t1, w1, yTop);
                mb.Box(s.Treads, Vector3.Min(a, b), Vector3.Max(a, b));
                if (!string.IsNullOrEmpty(s.Runner))
                {
                    float m = (w1 - w0) * 0.22f;
                    Vector3 ra = StairPoint(hb, r, s.Toward, t0, w0 + m, yTop + 0.004f), rb = StairPoint(hb, r, s.Toward, t1, w1 - m, yTop + 0.004f);
                    Vector3 lo = Vector3.Min(ra, rb), hi = Vector3.Max(ra, rb);
                    mb.Quad(s.Runner, new Vector3(lo.x, lo.y, lo.z), new Vector3(lo.x, lo.y, hi.z), new Vector3(hi.x, lo.y, hi.z), new Vector3(hi.x, lo.y, lo.z));
                }
            }
            // A link up the flight for the NavMesh. A stair in a 1.5 m hall leaves the agent (0.5 m either side) a strip
            // half a metre wide, and on the steps its voxels break up into pieces a tread long that do not join.
            {
                float wm = (w0 + w1) * 0.5f, tFoot = Mathf.Max(0.1f, len - n * run - 0.5f), tHead = len + 0.6f;
                if (LandingAt(hb, r, s.Toward, tHead, wm, s.To))
                {
                    Vector3 foot = StairPoint(hb, r, s.Toward, tFoot, wm, yA), head = StairPoint(hb, r, s.Toward, tHead, wm, yB);
                    LastStairs.Add(new[] { mb.Matrix.MultiplyPoint3x4(foot), mb.Matrix.MultiplyPoint3x4(head) });
                }
            }
            // Handrail: a sloped bar on brackets along one wall, from the bottom step to the top.
            if (s.Rail == "left" || s.Rail == "right")
            {
                bool right = s.Rail == "right";
                // Climbing toward the back or the left, your right hand is on the side with the larger across value.
                bool hiSide = (s.Toward == "back" || s.Toward == "left") ? right : !right;
                float wr = hiSide ? w1 - 0.06f : w0 + 0.06f;
                float tStart = len - n * run;
                Vector3 p0 = StairPoint(hb, r, s.Toward, tStart, wr, yA + rise + 0.88f);
                Vector3 p1 = StairPoint(hb, r, s.Toward, len, wr, yB + 0.88f);
                Bar(mb, "wood", p0, p1, 0.05f);
                for (int k = 0; k <= 2; k++)
                {
                    var pk = Vector3.Lerp(p0, p1, 0.1f + k * 0.4f);
                    Vector3 wallward = StairPoint(hb, r, s.Toward, 0, hiSide ? w1 : w0, 0) - StairPoint(hb, r, s.Toward, 0, wr, 0);
                    Bar(mb, "metal_dark", pk, pk + new Vector3(wallward.x, -0.04f, wallward.z), 0.015f);
                }
            }
        }

        /// <summary>
        /// The foot and head of each flight built in the last Build, in the building's space: TownGenerator joins each
        /// pair with a NavMeshLink once the building stands.
        /// </summary>
        public static readonly List<Vector3[]> LastStairs = new List<Vector3[]>();

        /// <summary>True when the point past a stair's top (t along the climb, w across, file space) is in a room on level.</summary>
        static bool LandingAt(HomeBuild hb, HomeRoom r, string toward, float t, float w, int level)
        {
            float fx, fz;
            switch (toward)
            {
                case "back": fx = w; fz = r.Z[0] + t; break;
                case "front": fx = w; fz = r.Z[1] - t; break;
                case "right": fx = r.X[0] + t; fz = w; break;
                default: fx = r.X[1] - t; fz = w; break;
            }
            foreach (var o in hb.Plan.Rooms)
                if (o.Level == level && fx > o.X[0] && fx < o.X[1] && fz > o.Z[0] && fz < o.Z[1]) return true;
            Debug.LogWarning("Homes: " + hb.P.Id + ": the stair in " + r.Id + " comes up into no room on level " + level + ".");
            return false;
        }

        /// <summary>How much of a stair room's length lies clear before its first step.</summary>
        static float StairClear(HomeBuild hb, HomeRoom r)
        {
            var s = r.Stair;
            float dy = hb.LevelY(s.To) - hb.LevelY(r.Level);
            if (dy <= 0) return 0f;
            int n = Mathf.Max(1, Mathf.CeilToInt(dy / Rise));
            bool alongZ = s.Toward == "back" || s.Toward == "front";
            float len = alongZ ? r.Z[1] - r.Z[0] : r.X[1] - r.X[0];
            return Mathf.Max(0f, len - n * Mathf.Min(Run, (len - 0.3f) / n));
        }

        /// <summary>A point in a stair room: t along the climb from the room's near side, w across in file space.</summary>
        static Vector3 StairPoint(HomeBuild hb, HomeRoom r, string toward, float t, float w, float y)
        {
            switch (toward)
            {
                case "back": return new Vector3(hb.BX(w), y, hb.BZ(r.Z[0] + t));
                case "front": return new Vector3(hb.BX(w), y, hb.BZ(r.Z[1] - t));
                case "right": return new Vector3(hb.BX(r.X[0] + t), y, hb.BZ(w));
                default: return new Vector3(hb.BX(r.X[1] - t), y, hb.BZ(w));
            }
        }

        /// <summary>A square bar from a to b, at any slope: a handrail, a flex, a bracket.</summary>
        static void Bar(MeshBuilder mb, string mat, Vector3 a, Vector3 b, float size)
        {
            Vector3 dir = (b - a).normalized;
            Vector3 side = Vector3.Cross(dir, Mathf.Abs(dir.y) > 0.95f ? Vector3.forward : Vector3.up).normalized * size * 0.5f;
            Vector3 upv = Vector3.Cross(side, dir).normalized * size * 0.5f;
            Vector3[] c = { -side - upv, side - upv, side + upv, -side + upv };
            for (int i = 0; i < 4; i++)
            {
                Vector3 c0 = c[i], c1 = c[(i + 1) % 4];
                mb.QuadFacing(mat, a + c0, b + c0, b + c1, a + c1, (c0 + c1).normalized);
            }
        }

        // ---- lights ----

        static void Fitting(HomeBuild hb, string kind, float x, float z, float ceil, float y)
        {
            var mb = hb.Mb;
            switch (kind)
            {
                case "pendant":
                {
                    float by = y > 0 ? y : ceil - 0.75f;
                    Bar(mb, "wire", new Vector3(x, ceil, z), new Vector3(x, by + 0.16f, z), 0.012f);
                    mb.Box("glass_blind", new Vector3(x - 0.18f, by, z - 0.18f), new Vector3(x + 0.18f, by + 0.16f, z + 0.18f));
                    mb.Box("light", new Vector3(x - 0.05f, by - 0.02f, z - 0.05f), new Vector3(x + 0.05f, by, z + 0.05f));
                    Fixture(mb, "pendant", new Vector3(x, by - 0.05f, z));
                    break;
                }
                case "bare":
                {
                    float by = y > 0 ? y : ceil - 0.45f;
                    Bar(mb, "wire", new Vector3(x, ceil, z), new Vector3(x, by + 0.08f, z), 0.012f);
                    mb.Box("light", new Vector3(x - 0.04f, by, z - 0.04f), new Vector3(x + 0.04f, by + 0.1f, z + 0.04f));
                    Fixture(mb, "pendant", new Vector3(x, by, z));
                    break;
                }
                case "strip":
                {
                    float by = y > 0 ? y : 1.42f;
                    mb.Box("light", new Vector3(x - 0.3f, by - 0.03f, z - 0.03f), new Vector3(x + 0.3f, by, z + 0.03f));
                    Fixture(mb, "strip", new Vector3(x, by - 0.05f, z));
                    break;
                }
                default:
                {
                    // A frosted glass dome with the dead flies in it.
                    mb.Box("trim", new Vector3(x - 0.2f, ceil - 0.02f, z - 0.2f), new Vector3(x + 0.2f, ceil, z + 0.2f));
                    mb.Box("light", new Vector3(x - 0.16f, ceil - 0.11f, z - 0.16f), new Vector3(x + 0.16f, ceil - 0.02f, z + 0.16f));
                    Fixture(mb, "ceiling", new Vector3(x, ceil - 0.15f, z));
                    break;
                }
            }
        }

        // ---- things and pictures ----

        static void Thing(HomeBuild hb, HomeThing t, int index)
        {
            var r = hb.Plan.Room(t.Room);
            if (r == null || string.IsNullOrEmpty(t.Kind)) { Debug.LogWarning("Homes: " + hb.P.Id + ": thing " + t.Kind + " names no room " + t.Room + "."); return; }
            float rw = r.X[1] - r.X[0], rd = r.Z[1] - r.Z[0];
            float x, z, yaw;
            if (!string.IsNullOrEmpty(t.Wall))
            {
                float w, d;
                HomePlan.Footprint(t.Kind, out w, out d);
                // Turned a quarter, a piece's width lies along the depth of the room.
                bool quarter = Mathf.Abs(Mathf.DeltaAngle(t.Turn, 90)) < 1f || Mathf.Abs(Mathf.DeltaAngle(t.Turn, -90)) < 1f;
                float back = quarter ? w : d;
                switch (t.Wall)
                {
                    case "back": x = Along(t.Along, rw); z = rd - t.Off - back * 0.5f - Half; yaw = 0; break;
                    case "front": x = Along(t.Along, rw); z = t.Off + back * 0.5f + Half; yaw = 180; break;
                    case "left": z = Along(t.Along, rd); x = t.Off + back * 0.5f + Half; yaw = 90; break;      // faces right
                    default: z = Along(t.Along, rd); x = rw - t.Off - back * 0.5f - Half; yaw = -90; break;
                }
                yaw += t.Turn;
            }
            else if (t.At != null && t.At.Length >= 2) { x = t.At[0]; z = t.At[1]; yaw = t.Yaw; }
            else { x = rw * 0.5f; z = rd * 0.5f; yaw = t.Yaw; }
            if (!t.Exact)
            {
                // Nothing in a lived-in room is square to the wall.
                float j = Pick(index + 0.37f, x, z, 1000) / 1000f - 0.5f, k = Pick(z, index + 0.71f, x, 1000) / 1000f - 0.5f;
                yaw += j * (string.IsNullOrEmpty(t.Wall) ? 9f : 4f);
                if (string.IsNullOrEmpty(t.Wall)) { x += k * 0.06f; z += j * 0.06f; }
            }
            yaw = -yaw;         // the file's turns are as seen from the street; building space is the mirror
            var at = RoomPoint(hb, r, x, z);
            at.y += t.Y;
            hb.Props.Add(new LocalProp(t.Kind, at, yaw) { Home = true });
            // Things that give light.
            string kind = HomePlan.BaseKind(t.Kind);
            if (kind == "lamp_table") Fixture(hb.Mb, "lamp", at + new Vector3(0, 0.5f, 0));
            else if (kind == "lamp_floor") Fixture(hb.Mb, "lamp", at + new Vector3(0, 1.45f, 0));
            else if (kind == "tv_cabinet") Fixture(hb.Mb, "tv", at + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0.8f, 0.3f), yaw);
        }

        static float Along(float along, float length) { return along < 0 ? length + along : along; }

        static void Picture(HomeBuild hb, HomePanel pn)
        {
            var r = hb.Plan.Room(pn.Room);
            if (r == null || string.IsNullOrEmpty(pn.Pic)) { Debug.LogWarning("Homes: " + hb.P.Id + ": picture " + pn.Pic + " names no room " + pn.Room + "."); return; }
            var mb = hb.Mb;
            float y0 = hb.LevelY(r.Level);
            float rw = r.X[1] - r.X[0], rd = r.Z[1] - r.Z[0];
            float w = pn.W * 0.5f;
            if (pn.Wall == "floor")
            {
                float cx = pn.At != null && pn.At.Length >= 2 ? pn.At[0] : rw * 0.5f, cz = pn.At != null && pn.At.Length >= 2 ? pn.At[1] : rd * 0.5f;
                var c = RoomPoint(hb, r, cx, cz);
                c.y = y0 + 0.008f;
                var q = Quaternion.Euler(0, pn.Turn + (Pick(cx, cz, rw, 100) - 50) * 0.08f, 0);
                Vector3 ax = q * new Vector3(w, 0, 0), az = q * new Vector3(0, 0, pn.H * 0.5f);
                mb.Panel(pn.Pic, c - ax - az, c + ax - az, c + ax + az, c - ax + az);
                return;
            }
            // On a wall, standing a hair off it; outside walls are already a little in from the building's.
            float a, yb = y0 + pn.Y, yt = yb + pn.H;
            const float off = 0.015f;
            switch (pn.Wall)
            {
                case "back":
                {
                    a = Along(pn.Along, rw);
                    float zz = hb.BZ(r.Z[1]) + Half + off;
                    mb.PanelFront(pn.Pic, hb.BX(r.X[0] + a + w), hb.BX(r.X[0] + a - w), yb, yt, zz);
                    break;
                }
                case "front":
                {
                    a = Along(pn.Along, rw);
                    float zz = hb.BZ(r.Z[0]) - Half - off;
                    mb.PanelBack(pn.Pic, hb.BX(r.X[0] + a + w), hb.BX(r.X[0] + a - w), yb, yt, zz);
                    break;
                }
                case "left":
                {
                    a = Along(pn.Along, rd);
                    float xx = hb.BX(r.X[0]) - Half - off;
                    mb.PanelSide(pn.Pic, xx, hb.BZ(r.Z[0] + a + w), hb.BZ(r.Z[0] + a - w), yb, yt, false);
                    break;
                }
                default:
                {
                    a = Along(pn.Along, rd);
                    float xx = hb.BX(r.X[1]) + Half + off;
                    mb.PanelSide(pn.Pic, xx, hb.BZ(r.Z[0] + a + w), hb.BZ(r.Z[0] + a - w), yb, yt, true);
                    break;
                }
            }
        }
    }
}
