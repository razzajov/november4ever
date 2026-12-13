using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The rooms people can walk into, and the hand-built trimmings on the outside of buildings.
    /// A room is hand-built from boxes; anything with real shape to it (machines, shelves full of stock,
    /// chairs) is a prop by name, which the town kit swaps for a generated model.
    /// Keep hand-built tops under 0.9 m wide so they never bake as somewhere to walk.
    /// </summary>
    public static partial class BuildingBuilder
    {
        /// <summary>One room: x across the frontage, Z0 the back wall, Z1 the inside of the front wall.</summary>
        sealed class Room
        {
            public MeshBuilder Mb; public BuildingPlan P; public List<LocalAnchor> Anchors; public List<LocalProp> Props;
            public float X0, X1, Z0, Z1, Ceil, Door;
            /// <summary>Set by a template that hangs its own lights; the plain grid of tubes is then left out.</summary>
            public bool OwnLights;
            public float MidX { get { return (X0 + X1) * 0.5f; } }
            public float MidZ { get { return (Z0 + Z1) * 0.5f; } }
            /// <summary>
            /// Set by a template laid out for one hand of building and built in its mirror image (the stair on the other
            /// side, say). Everything the template draws through the room is then mirrored across the room's middle, and
            /// the template reads the plan's x through X(), so it works in its own design space throughout.
            /// </summary>
            public bool Flip;
            /// <summary>Between building x and the template's design x (either way: mirroring twice is no change).</summary>
            public float X(float x) { return Flip ? X0 + X1 - x : x; }
            float Yaw(float yaw) { return Flip ? (360f - yaw) % 360f : yaw; }
            Vector3 V(Vector3 v) { return Flip ? new Vector3(X0 + X1 - v.x, v.y, v.z) : v; }
            Vector3 D(Vector3 d) { return Flip ? new Vector3(-d.x, d.y, d.z) : d; }
            public void Prop(string kind, float x, float z, float yaw, float y = 0) { Props.Add(new LocalProp(kind, new Vector3(X(x), y, z), Yaw(yaw))); }
            public void Anchor(string name, float x, float z, float yaw) { Anchors.Add(new LocalAnchor(name, new Vector3(X(x), 0, z), Yaw(yaw))); }
            /// <summary>A prop that is loose furniture: out of the NavMesh bake, an obstacle the locals steer round.</summary>
            public void LooseProp(string kind, float x, float z, float yaw) { Props.Add(new LocalProp(kind, new Vector3(X(x), 0, z), Yaw(yaw)) { Home = true }); }
            /// <summary>Draws a piece of loose furniture with the room's own calls, as a piece of its own left out of the bake.</summary>
            public void Loose(System.Action build)
            {
                var keep = Mb;
                Mb = new MeshBuilder { Matrix = keep.Matrix, Warp = keep.Warp };
                try { build(); } finally { if (!Mb.IsEmpty && !_plainPass) LastLoose.Add(Mb); Mb = keep; }
            }
            public void Box(string mat, float x0, float y0, float z0, float x1, float y1, float z1)
            {
                float a = X(x0), b = X(x1);
                Mb.Box(mat, new Vector3(Mathf.Min(a, b), y0, z0), new Vector3(Mathf.Max(a, b), y1, z1));
            }
            /// <summary>A door hung in an opening in an inside wall: yaw 0 for a wall running along x, 90 for one along z.</summary>
            public void HangDoor(float x, float z, float yaw, float width, float height, string mat = "door_flat", bool propped = false) { DoorLeaf(Mb, new Vector3(X(x), 0, z), Yaw(yaw), width, height, mat, null, propped); }
            /// <summary>A light fitting for the lighting to light from: see LocalLight for the kinds. y is the bulb's height.</summary>
            public void Light(string kind, float x, float y, float z, float yaw = 0) { Fixture(Mb, kind, new Vector3(X(x), y, z), Yaw(yaw)); }
            public void PanelFront(string mat, float x0, float x1, float y0, float y1, float z, float u = 1f, float v = 1f)
            {
                float a = X(x0), b = X(x1);
                Mb.PanelFront(mat, Mathf.Min(a, b), Mathf.Max(a, b), y0, y1, z, u, v);
            }
            public void PanelBack(string mat, float x0, float x1, float y0, float y1, float z, float u = 1f, float v = 1f)
            {
                float a = X(x0), b = X(x1);
                Mb.PanelBack(mat, Mathf.Min(a, b), Mathf.Max(a, b), y0, y1, z, u, v);
            }
            public void PanelSide(string mat, float x, float z0, float z1, float y0, float y1, bool facingPlusX, float u = 1f) { Mb.PanelSide(mat, X(x), z0, z1, y0, y1, Flip ? !facingPlusX : facingPlusX, u); }
            public void QuadFacing(string mat, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward) { Mb.QuadFacing(mat, V(a), V(b), V(c), V(d), D(outward)); }
            public void Prism(string mat, Vector3 baseCentre, float radius, float height, int sides = 6, float topRadius = -1) { Mb.Prism(mat, V(baseCentre), radius, height, sides, topRadius); }
            public void Pipe(string mat, Vector3 from, Vector3 to, float radius, int sides = 8) { Mb.Pipe(mat, V(from), V(to), radius, sides); }
            public void Beam(string mat, Vector3 from, Vector3 to, float thickness) { Mb.Beam(mat, V(from), V(to), thickness); }
        }

        static string FloorOf(string interior)
        {
            switch (interior)
            {
                case "library": case "annex": return "carpet";
                case "hardware": return "floorboards";
                case "bar": return "bar_floor";
                case "garage": return "garage_floor";
                default: return "lino";
            }
        }

        static string WallOf(string interior)
        {
            switch (interior)
            {
                case "bar": return "wall_smoke";
                case "garage": case "breakroom": return "block_inside";
                case "laundromat": case "annex": return "wall_green";
                default: return "wall_inside";
            }
        }

        /// <summary>The building's own ceiling. Most shops already have tiles; an old shop that was dropped later keeps its plaster above.</summary>
        static string CeilingOf(string interior)
        {
            switch (interior)
            {
                case "laundromat": case "hardware": return "partition";
                case "bodega": return "ceiling_tin_cream";
                default: return "ceiling";
            }
        }

        static void Shell(Room r, string floor, string wall)
        {
            var mb = r.Mb;
            mb.Quad(floor, new Vector3(r.X0, 0.004f, r.Z0), new Vector3(r.X0, 0.004f, r.Z1), new Vector3(r.X1, 0.004f, r.Z1), new Vector3(r.X1, 0.004f, r.Z0));
            mb.Box(CeilingOf(r.P.Interior), new Vector3(r.X0, r.Ceil, r.Z0), new Vector3(r.X1, r.Ceil + 0.2f, r.Z1));
            mb.QuadFacing(wall, new Vector3(r.X0 + 0.01f, 0, r.Z0), new Vector3(r.X0 + 0.01f, r.Ceil, r.Z0), new Vector3(r.X0 + 0.01f, r.Ceil, r.Z1), new Vector3(r.X0 + 0.01f, 0, r.Z1), Vector3.right);
            mb.QuadFacing(wall, new Vector3(r.X1 - 0.01f, 0, r.Z0), new Vector3(r.X1 - 0.01f, r.Ceil, r.Z0), new Vector3(r.X1 - 0.01f, r.Ceil, r.Z1), new Vector3(r.X1 - 0.01f, 0, r.Z1), Vector3.left);
            // The back wall, cut round the back door's opening and any planned back windows, so they show the yard.
            float zb = r.Z0 + 0.01f;
            AroundHoles(r.X0, r.X1, 0, r.Ceil, BackHoles(r.P), (a0, a1, b0, b1) =>
                mb.QuadFacing(wall, new Vector3(a0, b0, zb), new Vector3(a0, b1, zb), new Vector3(a1, b1, zb), new Vector3(a1, b0, zb), Vector3.forward));
            // Skirting, so walls do not just stop at the floor.
            mb.Box("trim_dark", new Vector3(r.X0, 0, r.Z0), new Vector3(r.X0 + 0.03f, 0.1f, r.Z1));
            mb.Box("trim_dark", new Vector3(r.X1 - 0.03f, 0, r.Z0), new Vector3(r.X1, 0.1f, r.Z1));
            mb.Box("trim_dark", new Vector3(r.X0, 0, r.Z0), new Vector3(r.X1, 0.1f, r.Z0 + 0.03f));
        }

        /// <summary>Fits out a room by its template name. False when there is no such template.</summary>
        static bool Furnish(Room r)
        {
            switch (r.P.Interior)
            {
                case "laundromat": Laundromat(r); break;
                case "hardware": Hardware(r); break;
                case "annex": Annex(r); break;
                case "bodega": Bodega(r); break;
                case "bar": Bar(r); return true;        // MillraceFront.cs; it hangs its own lights
                case "garage": GarageRoom(r); break;
                case "breakroom": Breakroom(r); break;
                case "care_home": CareHome(r); break;
                default: return false;
            }
            if (!r.OwnLights) CeilingLights(r.Mb, r.X0, r.X1, r.Z0, r.Z1, r.Ceil);
            return true;
        }

        static void CeilingLights(MeshBuilder mb, float x0, float x1, float z0, float z1, float ceil)
        {
            int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 3.6f)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 3.6f));
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                {
                    float x = x0 + (i + 0.5f) * (x1 - x0) / nx, z = z0 + (j + 0.5f) * (z1 - z0) / nz;
                    mb.Box("light", new Vector3(x - 0.6f, ceil - 0.06f, z - 0.13f), new Vector3(x + 0.6f, ceil, z + 0.13f));
                    Fixture(mb, "ceiling", new Vector3(x, ceil - 0.1f, z));
                }
        }

        /// <summary>A shop counter running along x or along z, with a worn top.</summary>
        static void Counter(Room r, float x0, float z0, float x1, float z1, string body = "counter")
        {
            r.Box(body, x0, 0, z0, x1, 1.0f, z1);
            r.Box("counter_top", x0 - 0.04f, 1.0f, z0 - 0.04f, x1 + 0.04f, 1.05f, z1 + 0.04f);
        }

        /// <summary>Shelving against a side wall, stocked: a thin box with a picture of full shelves on its face.</summary>
        static void WallShelfSide(Room r, string picture, bool leftWall, float z0, float z1, float height = 2.1f)
        {
            float x = leftWall ? r.X0 : r.X1, depth = leftWall ? 0.35f : -0.35f;
            r.Box("trim_dark", Mathf.Min(x, x + depth), 0, z0, Mathf.Max(x, x + depth), height, z1);
            float tiles = Mathf.Max(1f, Mathf.Round((z1 - z0) / 2.0f));
            r.PanelSide(picture, x + depth + (leftWall ? 0.005f : -0.005f), z0, z1, 0.08f, height, leftWall, tiles);
        }

        static void WallShelfBack(Room r, string picture, float x0, float x1, float height = 2.1f)
        {
            r.Box("trim_dark", x0, 0, r.Z0, x1, height, r.Z0 + 0.35f);
            float tiles = Mathf.Max(1f, Mathf.Round((x1 - x0) / 2.0f));
            r.PanelFront(picture, x0, x1, 0.08f, height, r.Z0 + 0.355f, tiles);
        }

        /// <summary>True where x is in front of the back door, which nothing may stand against.</summary>
        static bool NearBackDoor(Room r, float x, float clear = 1.15f) { return r.P.HasBackDoor && Mathf.Abs(x - r.X(r.P.BackDoor)) < clear; }

        // ---- Shared fittings: the front windows' sills, cast-iron radiators, windows in the back wall ----

        /// <summary>The shop windows in the front wall, inside: the same bays and glass as BuildingBuilder's front (x0, x1, top).</summary>
        static List<Vector3> FrontGlass(Room r)
        {
            var list = new List<Vector3>();
            int bays = Mathf.Max(2, Mathf.RoundToInt(r.P.Width / 3.4f));
            float bw = r.P.Width / bays;
            float half = bw * 0.5f - (r.P.Style == "civic" ? Mathf.Max(0.5f, bw * 0.5f - 0.75f) : _front.On ? 0.22f : 0.35f);     // as BuildingBuilder's bays
            foreach (var w in _windowBays)
            {
                float a = r.X(w.x - half), b = r.X(w.x + half);
                list.Add(new Vector3(Mathf.Min(a, b), Mathf.Max(a, b), w.y));
            }
            return list;
        }

        /// <summary>A deep painted sill under each front window, at the outside's sill height (0.7 m, 0.9 m civic), and the reveal either side.</summary>
        static void WindowSills(Room r)
        {
            float sill = FrontSill(r);
            foreach (var w in FrontGlass(r))
            {
                r.Box("trim", w.x - 0.06f, sill - 0.06f, r.Z1 - 0.16f, w.y + 0.06f, sill, r.Z1 + 0.01f);
                r.Box("trim_dark", w.x - 0.06f, sill - 0.14f, r.Z1 - 0.03f, w.y + 0.06f, sill - 0.06f, r.Z1 + 0.01f);
                r.Box("trim", w.x - 0.08f, sill, r.Z1 - 0.05f, w.x, w.z, r.Z1 + 0.01f);
                r.Box("trim", w.y, sill, r.Z1 - 0.05f, w.y + 0.08f, w.z, r.Z1 + 0.01f);
                r.Box("trim", w.x - 0.08f, w.z, r.Z1 - 0.05f, w.y + 0.08f, w.z + 0.08f, r.Z1 + 0.01f);
            }
        }

        static float FrontSill(Room r) { return r.P.Style == "civic" ? 0.9f : 0.7f; }

        /// <summary>A cast-iron column radiator standing on its feet against a wall that runs along x, with its pipe down into the floor.</summary>
        static void Radiator(Room r, float x0, float x1, float zWall, float dir, string mat = "metal")
        {
            float z0 = zWall + dir * 0.05f, z1 = zWall + dir * 0.2f;
            for (float x = x0; x < x1 - 0.04f; x += 0.075f)
                r.Box(mat, x, 0.12f, Mathf.Min(z0, z1), x + 0.05f, 0.58f, Mathf.Max(z0, z1));
            r.Box(mat, x0, 0.16f, Mathf.Min(z0, z1) + 0.04f, x1, 0.22f, Mathf.Max(z0, z1) - 0.04f);
            r.Box(mat, x0, 0.5f, Mathf.Min(z0, z1) + 0.04f, x1, 0.56f, Mathf.Max(z0, z1) - 0.04f);
            r.Box("metal_dark", x0 - 0.08f, 0, (z0 + z1) * 0.5f - 0.02f, x0 - 0.04f, 0.3f, (z0 + z1) * 0.5f + 0.02f);
            r.Box("metal_dark", x0 - 0.08f, 0.26f, (z0 + z1) * 0.5f - 0.02f, x0, 0.3f, (z0 + z1) * 0.5f + 0.02f);
        }

        /// <summary>
        /// The ground floor windows in the back wall of a place whose inside has been planned, as x0, x1 (building x),
        /// sill and head. The outside (TownWild's back dressing) draws these instead of rolling its own, so the two agree.
        /// Null for places that leave their backs to the dice.
        /// </summary>
        public static List<Vector4> BackGlass(BuildingPlan p)
        {
            if (p == null || !p.Enterable) return null;
            switch (p.Interior)
            {
                case "laundromat":
                {
                    // One window in the service corridor, on the far side of the door from the dryer vents.
                    float side = p.BackDoor > 0f ? -1f : 1f, x = p.BackDoor - side * 3.1f;
                    return new List<Vector4> { new Vector4(x - 0.5f, x + 0.5f, 1.0f, 2.2f) };
                }
                case "hardware":
                {
                    // One in the stockroom, past the end of the lumber rack outside, over Arnie's desk.
                    float side = p.BackDoor > 0f ? -1f : 1f, hw = p.Width * 0.5f;
                    float x = Mathf.Clamp(p.BackDoor + side * 9.3f, -hw + 1.2f, hw - 1.2f);
                    return new List<Vector4> { new Vector4(x - 0.55f, x + 0.55f, 1.4f, 2.4f) };
                }
                case "annex":
                {
                    // One over the deputy's desk and one in the clinic, either side of the hall (AnnexPlan).
                    var a = AnnexPlan(p);
                    float xd = (a.x + a.y) * 0.5f + 0.3f, xc = (a.z + a.w) * 0.5f - 0.6f;     // the clinic's beside May's chair, not behind it
                    return new List<Vector4> { new Vector4(xd - 0.7f, xd + 0.7f, 1.0f, 2.4f), new Vector4(xc - 0.7f, xc + 0.7f, 1.2f, 2.4f) };
                }
            }
            return null;
        }

        /// <summary>Where the Wash-O-Mat's dryer vents come out through the back wall (building x), used inside and out.</summary>
        public static float[] DryerVents(BuildingPlan p)
        {
            var list = new List<float>();
            float side = p.BackDoor > 0f ? -1f : 1f;
            for (int i = 0; i < 4; i++)
            {
                float x = p.BackDoor + side * (1.6f + i * 0.9f);
                if (Mathf.Abs(x) > p.Width * 0.5f - 0.5f) break;
                list.Add(x);
            }
            return list.ToArray();
        }

        /// <summary>A lining over the inside of the back wall (bare brick, block), cut round the back door's opening.</summary>
        static void BackLining(Room r, string mat, float tile, float z, float top)
        {
            var holes = new List<Vector4>();
            foreach (var h in BackHoles(r.P))
            {
                float a = r.X(h.x), b = r.X(h.y);
                holes.Add(new Vector4(Mathf.Min(a, b), Mathf.Max(a, b), h.z, h.w));
            }
            AroundHoles(r.X0, r.X1, 0, top, holes, (a0, a1, b0, b1) => r.PanelFront(mat, a0, a1, b0, b1, z, (a1 - a0) / tile, (b1 - b0) / tile));
        }

        /// <summary>The openings in the back wall, in building x: the back door, and the windows the inside has planned.</summary>
        static List<Vector4> BackHoles(BuildingPlan p)
        {
            var holes = new List<Vector4>();
            if (p.HasBackDoor) holes.Add(new Vector4(p.BackDoor - DoorWidth * 0.5f, p.BackDoor + DoorWidth * 0.5f, 0f, 2.2f));
            var glass = BackGlass(p);
            if (glass != null) holes.AddRange(glass);
            return holes;
        }

        /// <summary>
        /// Covers the rectangle x0..x1, y0..y1 of a wall with pieces that leave the given openings (x0, x1, y0, y1 each)
        /// clear: full-height strips between openings, and a piece under and over each one. Openings must not overlap in x.
        /// </summary>
        public static void AroundHoles(float x0, float x1, float y0, float y1, List<Vector4> holes, System.Action<float, float, float, float> emit)
        {
            var sorted = new List<Vector4>(holes);
            sorted.Sort((u, v) => u.x.CompareTo(v.x));
            float at = x0;
            foreach (var h in sorted)
            {
                float a = Mathf.Max(h.x, x0), b = Mathf.Min(h.y, x1);
                if (b <= a) continue;
                if (a > at + 0.001f) emit(at, a, y0, y1);
                if (h.z > y0 + 0.001f) emit(a, b, y0, h.z);
                if (h.w < y1 - 0.001f) emit(a, b, h.w, y1);
                at = Mathf.Max(at, b);
            }
            if (x1 > at + 0.001f) emit(at, x1, y0, y1);
        }

        /// <summary>The back windows from inside: glass, frame, a sill, and a window fitting for the daylight.</summary>
        static void BackWindows(Room r)
        {
            var glass = BackGlass(r.P);
            if (glass == null) return;
            float z = r.Z0 + 0.012f;
            foreach (var g in glass)
            {
                float a = r.X(g.x), b = r.X(g.y);
                var w = new Vector4(Mathf.Min(a, b), Mathf.Max(a, b), g.z, g.w);
                r.Box("trim_dark", w.x - 0.06f, w.z, r.Z0, w.x, w.w, r.Z0 + 0.06f);
                r.Box("trim_dark", w.y, w.z, r.Z0, w.y + 0.06f, w.w, r.Z0 + 0.06f);
                r.Box("trim_dark", w.x - 0.06f, w.w, r.Z0, w.y + 0.06f, w.w + 0.07f, r.Z0 + 0.06f);
                r.Box("trim", w.x - 0.1f, w.z - 0.05f, r.Z0, w.y + 0.1f, w.z, r.Z0 + 0.14f);
                r.Box("metal_dark", w.x, (w.z + w.w) * 0.5f - 0.02f, r.Z0 + 0.01f, w.y, (w.z + w.w) * 0.5f + 0.02f, r.Z0 + 0.04f);
                r.Light("window", (w.x + w.y) * 0.5f, w.w - 0.25f, r.Z0 + 0.15f, 0f);
            }
        }

        /// <summary>A troffer: a recessed fluorescent panel in a tile ceiling, lit or dead.</summary>
        static void Troffer(Room r, float x, float z, float y, bool lit, bool alongX = false, bool pool = false)
        {
            float hx = alongX ? 0.6f : 0.3f, hz = alongX ? 0.3f : 0.6f;
            r.Box("metal", x - hx - 0.03f, y - 0.03f, z - hz - 0.03f, x + hx + 0.03f, y + 0.005f, z + hz + 0.03f);
            r.Box(lit ? "light" : "metal", x - hx, y - 0.035f, z - hz, x + hx, y - 0.025f, z + hz);     // a dead tube's diffuser is grey, not a hole
            if (lit) r.Light(pool ? "pendant" : "ceiling", x, y - 0.1f, z);
        }

        /// <summary>
        /// The stair to the rooms upstairs, which has its own street door (the shop's second door): a full-height stud
        /// wall beside that door from the front back to zBack, the flight rising toward the back along the outside wall,
        /// and a cupboard under its high end, opened from behind (its door and a fuse board on the hall's back wall).
        /// Nobody walks it yet. Returns the x of the hall's wall, the shop's new edge.
        /// </summary>
        static float StairHall(Room r, float doorX, float zBack)
        {
            bool east = doorX > r.MidX;
            float s = east ? 1f : -1f, edge = doorX - s * (DoorWidth * 0.5f + 0.25f), outer = east ? r.X1 : r.X0;
            float lo = Mathf.Min(edge, outer), hi = Mathf.Max(edge, outer);
            r.Box("partition", edge - 0.05f, 0, zBack, edge + 0.05f, r.Ceil, r.Z1);
            r.Box("trim_dark", edge - s * 0.08f - 0.015f, 0, zBack, edge - s * 0.065f + 0.015f, 0.1f, r.Z1);
            r.Box("partition", lo - 0.05f, 0, zBack - 0.1f, hi + 0.05f, r.Ceil, zBack);
            r.Box("trim_dark", lo, 0, zBack - 0.13f, hi, 0.1f, zBack - 0.1f);
            float sx0 = east ? Mathf.Max(edge + 0.2f, r.X1 - 1.0f) : r.X0, sx1 = east ? r.X1 : Mathf.Min(edge - 0.2f, r.X0 + 1.0f);
            for (int i = 0; i < Mathf.CeilToInt(r.Ceil / Rise); i++)
            {
                float z = r.Z1 - 1.5f - i * Run;
                if (z - Run < zBack || (i + 2) * Rise > r.Ceil) break;     // stops a riser short of the floor above, where its stairwell will be
                r.Box("wood", sx0, 0, z - Run, sx1, (i + 1) * Rise, z);
            }
            float cupX = (edge + outer) * 0.5f, zf = zBack - 0.105f;
            r.PanelBack("door_flat", cupX - 0.36f, cupX + 0.36f, 0, 1.95f, zf);
            r.Box("trim_dark", cupX - 0.42f, 0, zBack - 0.13f, cupX - 0.36f, 2.0f, zBack - 0.1f);
            r.Box("trim_dark", cupX + 0.36f, 0, zBack - 0.13f, cupX + 0.42f, 2.0f, zBack - 0.1f);
            r.Box("trim_dark", cupX - 0.42f, 1.95f, zBack - 0.13f, cupX + 0.42f, 2.0f, zBack - 0.1f);
            float fx = outer - s * 0.5f;
            r.Box("metal_dark", fx - 0.25f, 1.3f, zBack - 0.22f, fx + 0.25f, 2.0f, zBack - 0.1f);
            return edge;
        }

        // ---- Wash-O-Mat ----
        // A 1920s brick shop with rooms over it, turned into a laundromat in the seventies. The conversion built the
        // dryers into a stud bulkhead across the back with a service corridor behind it, ran the ducts out through the
        // back wall, hung a tile ceiling under the old plaster and laid lino over the boards of the public floor only.
        // The stair to the room upstairs (Riley's) has its own street door and is boxed in along the east side.
        // See Docs/Architecture/laundromat/reading.md.

        static void Laundromat(Room r)
        {
            var p = r.P;
            r.OwnLights = true;
            // ---- The plan: the boxed stair, the dryer bulkhead and the corridor behind it ----
            float hallX = r.X1 + 0.05f;
            float zCor = r.Z0 + 1.7f, zBulk = zCor + 0.8f;        // corridor's front wall (dryer backs), bulkhead face (dryer fronts)
            float drop = Mathf.Min(2.85f, r.Ceil - 0.35f);          // the seventies tile ceiling, under the old plaster
            // Laid out with the stair at the high-x end; built in the mirror image when the stair's door is at the other.
            r.Flip = p.Doors.Count > 1 && p.Doors[1] < r.MidX;
            float bx = p.HasBackDoor ? r.X(p.BackDoor) : r.MidX;     // the doorway through the bulkhead lines up with the back door
            float laundX1 = hallX - 0.05f;

            if (p.Doors.Count > 1) hallX = StairHall(r, r.X(p.Doors[1]), zCor);
            laundX1 = hallX - 0.05f;

            // The bulkhead: dryers set into it in a row, the doorway to the corridor in front of the back door, a
            // plywood blank where one dryer was taken out and never replaced, and the stud wall above up to the plaster.
            var dryers = new List<float>();
            float dw = 0.92f;
            for (float x = r.X0 + 0.9f + dw * 0.5f; x + dw * 0.5f < laundX1 - 0.05f; x += dw)
                if (Mathf.Abs(x - bx) > 0.7f + dw * 0.5f) dryers.Add(x);
            // The blank is the one just left of the doorway, so dryers stand on both sides of it.
            int blank = dryers.Count - 1;
            for (int i = 0; i < dryers.Count; i++) if (dryers[i] < bx && i > 0) blank = i;
            for (int i = 0; i < dryers.Count; i++)
            {
                float x = dryers[i];
                if (i == blank)
                {
                    r.Box("plywood_grey", x - dw * 0.5f, 0, zCor, x + dw * 0.5f, 1.95f, zBulk - 0.02f);
                    r.Box("trim_dark", x - dw * 0.5f, 1.95f, zBulk - 0.04f, x + dw * 0.5f, 2.0f, zBulk);
                }
                else
                {
                    r.Prop("dryer", x, zCor + 0.4f, 0);
                    // Its sheet-metal back, seen from the corridor: a service panel with screws and the exhaust collar.
                    r.Box("metal", x - dw * 0.5f + 0.01f, 0.02f, zCor - 0.025f, x + dw * 0.5f - 0.01f, 1.94f, zCor);
                    r.Box("metal_dark", x - 0.3f, 0.3f, zCor - 0.03f, x + 0.3f, 0.9f, zCor - 0.025f);
                }
            }
            // Solid stud wall wherever there is no dryer and no doorway; over the dryers and the doorway, up to the plaster.
            float dl = bx - 0.7f, dr = bx + 0.7f, head = 2.2f;          // as wide as the back door, so the NavMesh bakes through
            var taken = new List<Vector2> { new Vector2(dl, dr) };
            foreach (float x in dryers) taken.Add(new Vector2(x - dw * 0.5f, x + dw * 0.5f));
            taken.Sort((u, v) => u.x.CompareTo(v.x));
            float at = r.X0;
            foreach (var t in taken)
            {
                if (t.x > at + 0.005f) r.Box("partition", at, 0, zCor, t.x, r.Ceil, zBulk);
                at = Mathf.Max(at, t.y);
            }
            if (laundX1 > at + 0.005f) r.Box("partition", at, 0, zCor, laundX1, r.Ceil, zBulk);
            foreach (float x in dryers) r.Box("partition", x - dw * 0.5f, 1.95f, zCor, x + dw * 0.5f, r.Ceil, zBulk);
            r.Box("partition", dl, head, zCor, dr, r.Ceil, zBulk);
            r.Box("trim_dark", r.X0, 1.95f, zBulk, dl - 0.06f, 2.02f, zBulk + 0.03f);
            r.Box("trim_dark", dr + 0.06f, 1.95f, zBulk, laundX1, 2.02f, zBulk + 0.03f);
            r.Box("trim_dark", dl - 0.06f, 0, zBulk, dl, head, zBulk + 0.04f);
            r.Box("trim_dark", dr, 0, zBulk, dr + 0.06f, head, zBulk + 0.04f);
            r.Box("trim_dark", dl - 0.06f, head, zBulk, dr + 0.06f, head + 0.06f, zBulk + 0.04f);
            // Hinges left on the doorway's jamb: its door came off years ago.
            r.Box("metal_dark", dr - 0.01f, 0.4f, zBulk - 0.06f, dr + 0.02f, 0.52f, zBulk - 0.02f);
            r.Box("metal_dark", dr - 0.01f, 1.7f, zBulk - 0.06f, dr + 0.02f, 1.82f, zBulk - 0.02f);

            // ---- The corridor behind: bare boards, bare brick, the ducts, the water heater and the mop sink ----
            r.QuadFacing("floorboards", new Vector3(r.X0, 0.007f, r.Z0), new Vector3(r.X0, 0.007f, zCor), new Vector3(r.X1, 0.007f, zCor), new Vector3(r.X1, 0.007f, r.Z0), Vector3.up);
            BackLining(r, "brick_red", 1.5f, r.Z0 + 0.011f, r.Ceil);
            BackLining(r, "wear_base", 4f, r.Z0 + 0.013f, 1.1f);
            BackWindows(r);
            float[] vents = DryerVents(p);
            for (int i = 0; i < vents.Length; i++) vents[i] = r.X(vents[i]);
            float hz = r.Z0 + 0.22f, hy = 2.42f;
            if (vents.Length > 0)
            {
                float hx0 = vents[0], hx1 = vents[0];
                foreach (float x in dryers) { hx0 = Mathf.Min(hx0, x); hx1 = Mathf.Max(hx1, x); }
                foreach (float x in vents) { hx0 = Mathf.Min(hx0, x); hx1 = Mathf.Max(hx1, x); }
                // The header: one round run under the ceiling, out through the back wall at each vent.
                float hc = hy + 0.13f;
                r.Pipe("metal", new Vector3(hx0 - 0.13f, hc, hz), new Vector3(hx1 + 0.13f, hc, hz), 0.13f, 10);
                foreach (float x in new[] { hx0 - 0.13f, hx1 + 0.13f })
                {
                    r.Box("metal", x - 0.012f, hc - 0.135f, hz - 0.135f, x + 0.012f, hc + 0.135f, hz + 0.135f);
                    r.Box("metal_dark", x - 0.02f, hc + 0.12f, hz - 0.015f, x + 0.02f, r.Ceil, hz + 0.015f);
                }
                foreach (float x in vents) r.Pipe("metal", new Vector3(x, hc, r.Z0), new Vector3(x, hc, hz), 0.11f, 14);
                for (int i = 0; i < dryers.Count; i++)
                    if (i != blank)
                    {
                        // Each dryer's round duct straight up off its back, then an elbow back into the header.
                        r.Prism("metal", new Vector3(dryers[i], 1.6f, zCor - 0.12f), 0.08f, hy + 0.13f - 1.6f, 14);
                        r.Pipe("metal", new Vector3(dryers[i], hc, zCor - 0.12f), new Vector3(dryers[i], hc, hz), 0.08f, 14);
                        r.Pipe("metal_dark", new Vector3(dryers[i], hc, zCor - 0.2f), new Vector3(dryers[i], hc, zCor - 0.16f), 0.095f, 14);
                    }
                // Lint caught in the joints, and the duct taped where it split.
                r.Pipe("metal_dark", new Vector3(hx0 + 1.1f, hc, hz), new Vector3(hx0 + 1.25f, hc, hz), 0.145f, 10);
            }
            // East end, behind the stair: the water heater on its stand, its flue up into the ceiling, the mop sink.
            float eh = r.X1 - 0.45f;
            r.Box("concrete", eh - 0.4f, 0, r.Z0 + 0.05f, eh + 0.4f, 0.12f, r.Z0 + 0.85f);
            r.Prism("metal", new Vector3(eh, 0.12f, r.Z0 + 0.45f), 0.32f, 1.5f, 8);
            r.Prism("metal_dark", new Vector3(eh, 1.62f, r.Z0 + 0.45f), 0.1f, r.Ceil - 1.62f, 6);
            r.Box("metal_dark", eh - 0.5f, 1.2f, r.Z0 + 0.05f, eh - 0.46f, r.Ceil, r.Z0 + 0.09f);
            r.Box("metal_dark", eh - 0.6f, 1.0f, r.Z0 + 0.05f, eh - 0.56f, r.Ceil, r.Z0 + 0.09f);
            float ms = eh - 1.25f;
            r.Box("concrete", ms - 0.4f, 0, r.Z0 + 0.02f, ms + 0.4f, 0.3f, r.Z0 + 0.62f);
            r.Box("concrete_floor", ms - 0.32f, 0.3f, r.Z0 + 0.08f, ms + 0.32f, 0.31f, r.Z0 + 0.56f);
            r.Box("metal", ms - 0.15f, 0.9f, r.Z0 + 0.02f, ms + 0.15f, 0.96f, r.Z0 + 0.14f);
            r.Box("metal_dark", ms - 0.02f, 0.96f, r.Z0 + 0.02f, ms + 0.02f, r.Ceil, r.Z0 + 0.06f);
            // West end: a shelf of soap and bleach for the machines, and the lint bins.
            r.Box("wood", r.X0 + 0.05f, 1.5f, r.Z0 + 0.02f, r.X0 + 1.6f, 1.53f, r.Z0 + 0.32f);
            r.Box("wood", r.X0 + 0.05f, 0.9f, r.Z0 + 0.02f, r.X0 + 1.6f, 0.93f, r.Z0 + 0.32f);
            r.Prism("metal_green", new Vector3(r.X0 + 2.0f, 0, r.Z0 + 0.35f), 0.25f, 0.65f, 8);
            r.Light("pendant", bx - 1.6f, 2.6f, (r.Z0 + zCor) * 0.5f);
            r.Box("metal_dark", bx - 1.62f, 2.65f, (r.Z0 + zCor) * 0.5f - 0.02f, bx - 1.58f, r.Ceil, (r.Z0 + zCor) * 0.5f + 0.02f);
            r.Box("light", bx - 1.66f, 2.6f, (r.Z0 + zCor) * 0.5f - 0.04f, bx - 1.54f, 2.65f, (r.Z0 + zCor) * 0.5f + 0.04f);

            // ---- The public floor ----
            // The dropped ceiling, with one tile gone (the plaster and joists dark above it) and two stained where the
            // bathroom upstairs leaks. Troffers in the tiles, one of them dead.
            float hole0 = laundX1 - 0.9f, hole1 = hole0 + 0.6f, holeZ0 = r.Z1 - 2.6f, holeZ1 = holeZ0 + 1.2f;
            r.Box("ceiling", r.X0, drop, zBulk, laundX1, drop + 0.04f, holeZ0);
            r.Box("ceiling", r.X0, drop, holeZ1, laundX1, drop + 0.04f, r.Z1);
            r.Box("ceiling", r.X0, drop, holeZ0, hole0, drop + 0.04f, holeZ1);
            r.Box("ceiling", hole1, drop, holeZ0, laundX1, drop + 0.04f, holeZ1);
            r.Box("plain_dark", hole0, r.Ceil - 0.02f, holeZ0, hole1, r.Ceil, holeZ1);
            r.Box("wood", hole0 + 0.1f, r.Ceil - 0.2f, holeZ0 - 0.5f, hole0 + 0.16f, r.Ceil, holeZ1 + 0.5f);
            for (float x = r.X0 + 0.6f; x < laundX1; x += 0.6f) r.Box("metal", x - 0.012f, drop - 0.012f, zBulk, x + 0.012f, drop, r.Z1);
            for (float z = r.Z1 - 1.2f; z > zBulk; z -= 1.2f) r.Box("metal", r.X0, drop - 0.012f, z - 0.012f, laundX1, drop, z + 0.012f);
            r.QuadFacing("wear_base", new Vector3(laundX1 - 1.4f, drop - 0.015f, r.MidZ - 1.6f), new Vector3(laundX1 - 0.2f, drop - 0.015f, r.MidZ - 1.6f), new Vector3(laundX1 - 0.2f, drop - 0.015f, r.MidZ), new Vector3(laundX1 - 1.4f, drop - 0.015f, r.MidZ), Vector3.down);
            r.QuadFacing("wear_streak", new Vector3(hole0 - 0.6f, drop - 0.015f, holeZ0 - 0.6f), new Vector3(hole1 + 0.3f, drop - 0.015f, holeZ0 - 0.6f), new Vector3(hole1 + 0.3f, drop - 0.015f, holeZ1 + 0.2f), new Vector3(hole0 - 0.6f, drop - 0.015f, holeZ1 + 0.2f), Vector3.down);
            float span = laundX1 - r.X0;
            float[] tx = { r.X0 + span * 0.2f, r.X0 + span * 0.5f, r.X0 + span * 0.8f };
            float[] tz = { zBulk + 1.5f, r.Z1 - 2.2f };
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 2; j++)
                    // The two back corners are dead, so the light pools down the middle and the far corners by
                    // the dryers go grey; each lit panel throws its own pool rather than one even wash.
                    Troffer(r, Mathf.Round(tx[i] / 0.6f) * 0.6f + 0.3f, tz[j], drop, !(j == 0 && i != 1), false, true);
            // A conduit run across the tiles to the sign, added later than the ceiling.
            r.Box("metal_dark", r.MidX - 0.02f, drop - 0.04f, r.Z1 - 0.6f, laundX1, drop - 0.01f, r.Z1 - 0.57f);

            // The lino stops at the bulkhead; at the door it is worn through to the boards it was laid over.
            float dx = r.X(r.Door);
            r.QuadFacing("floorboards", new Vector3(dx - 0.55f, 0.006f, r.Z1 - 1.3f), new Vector3(dx - 0.35f, 0.006f, r.Z1 - 0.05f), new Vector3(dx + 0.5f, 0.006f, r.Z1 - 0.05f), new Vector3(dx + 0.3f, 0.006f, r.Z1 - 1.1f), Vector3.up);
            r.Box("metal", r.X0, 0, zBulk + 0.0f, laundX1, 0.012f, zBulk + 0.05f);
            WindowSills(r);
            // The old steam radiator under the east window, cold since the dryers started heating the place.
            foreach (var w in FrontGlass(r))
                if (w.x > dx) { Radiator(r, w.x + 0.3f, Mathf.Min(w.y - 0.3f, w.x + 1.5f), r.Z1, -1f); break; }

            // Washers down the west wall, stopping short of the front window.
            float wz0 = zBulk + 0.42f;
            for (float z = wz0; z < r.Z1 - 2.5f; z += 0.82f) r.Prop("washer", r.X0 + 0.4f, z, 90);
            // The island: two rows back to back on a curb, the supply and drain chase between them.
            float ix1 = Mathf.Min(dx - 0.25f, r.X0 + 4.1f), ix0 = ix1 - 1.85f, iz0 = zBulk + 1.35f, iz1 = r.Z1 - 2.85f;
            r.Box("concrete", ix0, 0, iz0, ix1, 0.1f, iz1);
            float cm = (ix0 + ix1) * 0.5f;
            // The chase stops at the washers' lids, so the room reads over it; the supply comes up from under the floor.
            r.Box("metal", cm - 0.15f, 0.1f, iz0 + 0.3f, cm + 0.15f, 0.98f, iz1 - 0.3f);
            r.Box("metal_dark", cm - 0.17f, 0.98f, iz0 + 0.28f, cm + 0.17f, 1.0f, iz1 - 0.28f);
            for (float z = iz0 + 0.42f; z < iz1 - 0.3f; z += 0.82f)
            {
                r.Prop("washer", ix0 + 0.4f, z, 270, 0.1f);
                r.Prop("washer", ix1 - 0.4f, z, 90, 0.1f);
            }
            // The folding table opposite the island: a laminate top on steel legs, a shelf underneath for baskets.
            float fx0 = bx + 0.2f, fx1 = fx0 + 0.7f, fz0 = iz0, fz1 = iz1 - 0.2f;
            if (fx1 > laundX1 - 2.3f) { fx1 = laundX1 - 2.3f; fx0 = fx1 - 0.7f; }
            r.Box("counter_top", fx0, 0.86f, fz0, fx1, 0.9f, fz1);
            r.Box("trim_dark", fx0, 0.82f, fz0, fx1, 0.86f, fz1);
            foreach (float lx in new[] { fx0 + 0.05f, fx1 - 0.09f })
                foreach (float lz in new[] { fz0 + 0.05f, fz1 - 0.09f, (fz0 + fz1) * 0.5f - 0.02f })
                    r.Box("metal", lx, 0, lz, lx + 0.04f, 0.82f, lz + 0.04f);
            r.Box("metal", fx0 + 0.05f, 0.22f, fz0 + 0.05f, fx1 - 0.05f, 0.25f, fz1 - 0.05f);
            r.Box("plain", fx0 + 0.12f, 0.25f, fz0 + 0.3f, fx1 - 0.12f, 0.5f, fz0 + 0.85f);       // a plastic basket left on the shelf
            // Deb's end of it: her word-search book open face down with a pen in it, and her work tunics folded in a pile.
            float dz = fz1 - 0.5f, debX = (fx0 + fx1) * 0.5f;
            // The book tented open on its spine, the pen on it, her coffee from the diner beside it.
            float bh = 0.12f, bd = 0.13f;
            r.Beam("paint_red_faded", new Vector3(debX - 0.15f, 0.9f + 0.01f, dz - bd), new Vector3(debX - 0.15f, 0.9f + bh, dz), 0.012f);
            for (int side = -1; side <= 1; side += 2)
            {
                var c0 = new Vector3(debX - 0.15f, 0.9f + bh, dz);
                var c1 = new Vector3(debX + 0.15f, 0.9f + bh, dz);
                var e0 = new Vector3(debX - 0.15f, 0.905f, dz + side * bd);
                var e1 = new Vector3(debX + 0.15f, 0.905f, dz + side * bd);
                r.QuadFacing("paint_red_faded", e0, c0, c1, e1, Vector3.up + Vector3.forward * side);
                r.QuadFacing("paint_white", e0 + Vector3.down * 0.004f, e1 + Vector3.down * 0.004f, c1 + Vector3.down * 0.004f, c0 + Vector3.down * 0.004f, Vector3.down - Vector3.forward * side);
            }
            r.Box("metal_dark", debX - 0.1f, 0.9f + bh + 0.002f, dz - 0.01f, debX + 0.06f, 0.9f + bh + 0.012f, dz + 0.01f);
            r.Prism("paint_white", new Vector3(debX + 0.22f, 0.9f, dz + 0.05f), 0.045f, 0.12f, 10, 0.055f);
            r.Prism("plain_dark", new Vector3(debX + 0.22f, 1.02f, dz + 0.05f), 0.056f, 0.012f, 10);
            // Her tunics, the diner's blue, in a laundry basket, the top one shaken out and half folded over the rim.
            float bz0 = dz - 0.85f, bz1 = dz - 0.35f;
            r.Box("plain", debX - 0.25f, 0.9f, bz0, debX + 0.25f, 0.91f, bz1);
            r.Box("plain", debX - 0.25f, 0.91f, bz0, debX - 0.23f, 1.15f, bz1);
            r.Box("plain", debX + 0.23f, 0.91f, bz0, debX + 0.25f, 1.15f, bz1);
            r.Box("plain", debX - 0.23f, 0.91f, bz0, debX + 0.23f, 1.15f, bz0 + 0.02f);
            r.Box("plain", debX - 0.23f, 0.91f, bz1 - 0.02f, debX + 0.23f, 1.15f, bz1);
            r.Box("paint_blue_faded", debX - 0.23f, 0.91f, bz0 + 0.02f, debX + 0.23f, 1.1f, bz1 - 0.02f);
            r.QuadFacing("paint_blue_faded", new Vector3(debX + 0.25f, 1.15f, bz0 + 0.08f), new Vector3(debX + 0.25f, 1.15f, bz1 - 0.08f), new Vector3(debX + 0.34f, 0.92f, bz1 - 0.06f), new Vector3(debX + 0.34f, 0.92f, bz0 + 0.06f), Vector3.right);
            // The machine nobody fixed: a paper sign taped across the door of one washer.
            r.Box("paint_white", r.X0 + 0.79f, 0.55f, wz0 + 0.82f * 2 - 0.13f, r.X0 + 0.8f, 0.8f, wz0 + 0.82f * 2 + 0.13f);
            r.Box("plain", r.X0 + 0.8f, 0.78f, wz0 + 0.82f * 2 - 0.16f, r.X0 + 0.805f, 0.8f, wz0 + 0.82f * 2 + 0.16f);
            // Chairs and vending along the stair's wall; the change machine set into it by the front.
            float cz = (fz0 + fz1) * 0.5f;
            r.Prop("waiting_chairs", laundX1 - 0.31f, cz, 270);
            // The soap machine on the wall by the chairs: coin slot, six pull knobs, a window of little boxes.
            float sv = cz - 1.3f;
            r.Box("metal_green", laundX1 - 0.25f, 1.0f, sv - 0.3f, laundX1, 1.85f, sv + 0.3f);
            r.PanelSide("plain_dark", laundX1 - 0.255f, sv - 0.24f, sv + 0.24f, 1.45f, 1.78f, false);
            for (int k = 0; k < 6; k++) r.Box("metal", laundX1 - 0.3f, 1.25f, sv - 0.22f + k * 0.08f, laundX1 - 0.25f, 1.3f, sv - 0.18f + k * 0.08f);
            r.Box("metal_dark", laundX1 - 0.28f, 1.05f, sv - 0.25f, laundX1 - 0.25f, 1.15f, sv + 0.25f);
            r.Box("metal", laundX1 - 0.3f, 0.9f, r.Z1 - 2.2f, laundX1, 1.6f, r.Z1 - 1.75f);
            r.Box("metal_dark", laundX1 - 0.31f, 1.2f, r.Z1 - 2.1f, laundX1 - 0.3f, 1.45f, r.Z1 - 1.85f);
            r.PanelSide("poster_notice", laundX1 - 0.01f, cz - 0.7f, cz + 0.7f, 1.25f, 2.2f, false);
            r.PanelSide("poster_prices", r.X0 + 0.01f, r.Z1 - 2.3f, r.Z1 - 1.3f, 1.3f, 2.1f, true);
            r.Box("wood", laundX1 - 0.04f, 2.35f, r.Z1 - 1.4f, laundX1, 2.6f, r.Z1 - 1.15f);         // the clock
            // People wait with their backs to the street, on a bench under the west window.
            foreach (var w in FrontGlass(r))
                if (w.y < dx) { r.Prop("waiting_chairs", (w.x + w.y) * 0.5f, r.Z1 - 0.55f, 180); break; }
            r.Prop("payphone", r.X0 + 0.15f, r.Z1 - 2.0f, 90);
            r.Prop("laundry_cart", (ix0 + ix1) * 0.5f, iz0 - 0.35f, 4);
            r.Prop("laundry_cart", r.X0 + 1.5f, wz0 + 0.2f, 80);

            r.Anchor(p.Id, ix1 + 0.6f, (iz0 + iz1) * 0.5f, 270);
            r.Anchor(p.Id + "_machines", r.X0 + 1.55f, (wz0 + r.Z1 - 2.5f) * 0.5f, 0);       // in the washer aisle, looking down it to the street
            r.Anchor(p.Id + "_table", fx0 - 0.7f, cz + 0.5f, 90);
            r.Anchor(p.Id + "_chairs", (fx1 + laundX1 - 0.6f) * 0.5f, cz, 270);     // at the chairs, looking out across the table to the machines
        }

        // ---- Kessler's Hardware ----
        // A 1920s hardware store that three Kesslers have kept much as they found it. You come in facing the long counter
        // across the back of the shop, with the wall of drawers and shelves behind it to the ceiling and a rolling ladder
        // on a rail; gondolas either side of the walk from the door, the stove on the open floor by the shelving, display
        // platforms in the windows. The seventies put up a panelled stud partition for a stockroom at the back and hung
        // fluorescent strips on chains among the old pendants. The stair to Chloe's flat, with its own street door, is
        // boxed in along one side. See Docs/Architecture/hardware/reading.md.

        static void Hardware(Room r)
        {
            var p = r.P;
            r.OwnLights = true;
            // Laid out with the stair at the low-x end; mirrored when the stair's door is at the high.
            r.Flip = p.Doors.Count > 1 && p.Doors[1] > r.MidX;
            float zk = r.Z0 + 3.0f, dx = r.X(r.Door);
            float shopX0 = r.X0;
            if (p.Doors.Count > 1) shopX0 = StairHall(r, r.X(p.Doors[1]), zk + 0.07f) + 0.05f;

            // ---- The stockroom partition: panelled studwork, its double doors past the near end of the counter, on the
            // back door's side, so stock comes in and goes straight through ----
            float sd0 = shopX0 + 0.9f, sd1 = sd0 + 1.7f, head = 2.2f;      // double doors, wide enough for the NavMesh in a thin wall
            r.Box("panelling", shopX0, 0, zk - 0.07f, sd0, r.Ceil, zk + 0.07f);
            r.Box("panelling", sd1, 0, zk - 0.07f, r.X1, r.Ceil, zk + 0.07f);
            r.Box("panelling", sd0, head, zk - 0.07f, sd1, r.Ceil, zk + 0.07f);
            r.Box("trim_dark", sd0 - 0.07f, 0, zk + 0.07f, sd0, head + 0.07f, zk + 0.1f);
            r.Box("trim_dark", sd1, 0, zk + 0.07f, sd1 + 0.07f, head + 0.07f, zk + 0.1f);
            r.Box("trim_dark", sd0 - 0.07f, head, zk + 0.07f, sd1 + 0.07f, head + 0.07f, zk + 0.1f);
            r.Box("trim_dark", sd1 + 0.07f, 0, zk + 0.07f, r.X1, 0.1f, zk + 0.1f);
            r.Box("trim_dark", shopX0, 0, zk + 0.07f, sd0 - 0.07f, 0.1f, zk + 0.1f);
            r.HangDoor((sd0 + sd1) * 0.5f, zk, 0, sd1 - sd0, head);
            // The partition stops under the cornice, which runs on straight across above it: the original back of the shop.
            r.Box("trim", shopX0, r.Ceil - 0.12f, zk + 0.07f, r.X1, r.Ceil, zk + 0.16f);

            // ---- The wall of drawers and shelves on the partition, behind the counter ----
            float wx0 = Mathf.Max(shopX0 + 3.4f, sd1 + 0.6f), wx1 = r.X1 - 1.2f, zd = zk + 0.42f;
            r.Box("trim_dark", wx0, 0, zk + 0.07f, wx1, 3.0f, zd);
            r.Box("wood", wx0 - 0.05f, 2.96f, zk + 0.07f, wx1 + 0.05f, 3.04f, zd + 0.05f);
            // Drawers in rows up to counter height, each with its pull; shelves of stock above.
            int cols = Mathf.Max(1, Mathf.FloorToInt((wx1 - wx0) / 0.36f));
            float cw = (wx1 - wx0) / cols;
            for (int c = 0; c < cols; c++)
                for (int k = 0; k < 4; k++)
                {
                    float x0 = wx0 + c * cw + 0.02f, x1 = x0 + cw - 0.04f, y0 = 0.14f + k * 0.3f, y1 = y0 + 0.26f;
                    r.Box("wood", x0, y0, zd, x1, y1, zd + 0.02f);
                    r.Box("metal", (x0 + x1) * 0.5f - 0.04f, (y0 + y1) * 0.5f - 0.012f, zd + 0.02f, (x0 + x1) * 0.5f + 0.04f, (y0 + y1) * 0.5f + 0.012f, zd + 0.04f);
                }
            r.Box("wood", wx0, 1.36f, zd - 0.02f, wx1, 1.4f, zd + 0.06f);
            r.PanelFront("shelf_hardware", wx0, wx1, 1.4f, 2.95f, zd + 0.005f, Mathf.Round((wx1 - wx0) / 2f), 1f);
            // The rolling ladder's rail along the top, the ladder parked at the near end.
            r.Box("metal_dark", wx0, 2.88f, zd + 0.02f, wx1, 2.93f, zd + 0.07f);
            float lxa = wx0 + 0.35f, lxb = wx0 + 0.8f, lzf = zd + 0.6f;
            foreach (float x in new[] { lxa, lxb }) r.Beam("wood", new Vector3(x, 0, lzf), new Vector3(x, 2.9f, zd + 0.05f), 0.06f);
            for (int i = 1; i < 10; i++)
            {
                float t = i / 10f, y = 2.9f * t, z = Mathf.Lerp(lzf, zd + 0.05f, t);
                r.Box("wood", lxa, y - 0.02f, z - 0.02f, lxb, y + 0.02f, z + 0.02f);
            }

            // ---- The counter across the shop, facing the door ----
            float zc0 = zd + 1.85f, zc1 = zc0 + 0.65f, cx0 = wx0 + 0.4f, cx1 = wx1 - 0.4f;
            r.Box("wood", cx0, 0, zc0, cx1, 1.0f, zc1);
            r.Box("trim_dark", cx0, 0, zc1, cx1, 0.12f, zc1 + 0.03f);
            for (float x = cx0 + 0.9f; x < cx1 - 0.3f; x += 0.9f) r.Box("trim_dark", x - 0.02f, 0.15f, zc1, x + 0.02f, 0.95f, zc1 + 0.02f);
            r.Box("counter_top", cx0 - 0.04f, 1.0f, zc0 - 0.04f, cx1 + 0.04f, 1.05f, zc1 + 0.06f);
            // A brass rule let into the top for cutting chain and rope; the till; the key machine at the near end.
            r.Box("metal", cx0 + 1.0f, 1.05f, zc1 - 0.04f, cx0 + 2.0f, 1.052f, zc1 + 0.02f);
            float tillX = (cx0 + cx1) * 0.5f + 0.6f;
            r.Prop("register", tillX, (zc0 + zc1) * 0.5f, 180, 1.05f);      // keys toward Jonah
            // Brandon's four tins of white, put by for him; Jonah's mug and the day book by the till.
            for (int k = 0; k < 4; k++)
                r.Prism("paint_white", new Vector3(tillX - 1.1f + (k % 2) * 0.2f, 1.05f, zc1 - 0.2f - (k / 2) * 0.2f), 0.09f, 0.19f, 10);
            r.Box("paint_white", tillX - 1.06f, 1.24f, zc1 - 0.25f, tillX - 0.92f, 1.243f, zc1 - 0.15f);     // the slip with his name, on the near tin
            r.Prism("paint_white", new Vector3(tillX + 0.45f, 1.05f, zc0 + 0.18f), 0.045f, 0.1f, 8);
            r.Box("paint_green_faded", tillX + 0.6f, 1.05f, zc0 + 0.1f, tillX + 0.95f, 1.08f, zc0 + 0.42f);
            r.Box("paint_white", tillX + 0.62f, 1.08f, zc0 + 0.12f, tillX + 0.93f, 1.085f, zc0 + 0.4f);
            float kx = cx0 + 0.35f, kz = (zc0 + zc1) * 0.5f;
            r.Box("metal", kx - 0.2f, 1.05f, kz - 0.15f, kx + 0.2f, 1.12f, kz + 0.15f);
            r.Box("metal_dark", kx - 0.12f, 1.12f, kz - 0.08f, kx + 0.12f, 1.26f, kz + 0.08f);
            r.Prism("metal", new Vector3(kx + 0.12f, 1.14f, kz), 0.07f, 0.05f, 10);
            r.Box("metal_dark", kx - 0.2f, 1.2f, kz - 0.02f, kx - 0.12f, 1.23f, kz + 0.02f);
            // The used tools Jonah buys, in a chest at the far end of the counter, customer side.
            r.Prop("tool_chest", cx1 - 0.45f, zc1 + 0.3f, 0);

            // ---- The sales floor ----
            WindowSills(r);
            foreach (var w in FrontGlass(r))
            {
                r.Box("wood", w.x, 0, r.Z1 - 0.85f, w.y, 0.5f, r.Z1);
                r.Box("trim_dark", w.x, 0, r.Z1 - 0.87f, w.y, 0.12f, r.Z1 - 0.85f);
                // On each: a pyramid of paint tins, and snow shovels stood against the glass for the season.
                float wm = (w.x + w.y) * 0.5f, wz = r.Z1 - 0.45f;
                for (int row = 0; row < 3; row++)
                    for (int k = 0; k < 3 - row; k++)
                        r.Prism(row == 1 ? "paint_red_faded" : "paint_white", new Vector3(wm - 0.5f + row * 0.1f + k * 0.2f, 0.5f + row * 0.19f, wz), 0.09f, 0.19f, 10);
                for (int k = 0; k < 2; k++)
                {
                    float sx2 = wm + 0.45f + k * 0.35f;
                    r.Beam("wood", new Vector3(sx2, 0.85f, r.Z1 - 0.55f), new Vector3(sx2 + 0.05f, 1.75f, r.Z1 - 0.25f), 0.035f);
                    r.Box(k == 0 ? "metal" : "paint_red_faded", sx2 - 0.2f, 0.5f, r.Z1 - 0.62f, sx2 + 0.2f, 0.95f, r.Z1 - 0.58f);
                }
            }
            // A gondola either side of the walk from the door to the counter.
            float gz = (zc1 + r.Z1 - 0.85f) * 0.5f;
            foreach (float gx in new[] { dx - 1.5f, dx + 1.55f })
            {
                if (gx - 0.35f < shopX0 + 1.3f) continue;
                // Built here rather than from the stand-in prop, whose ends read as crumpled card: a kick plinth,
                // a pegboard spine, the stock photo on both faces, painted steel ends with a price-card strip.
                float g0 = gz - 0.95f, g1 = gz + 0.95f;
                r.Box("metal_dark", gx - 0.33f, 0, g0, gx + 0.33f, 0.12f, g1);
                r.Box("metal_green", gx - 0.04f, 0.12f, g0, gx + 0.04f, 1.95f, g1);
                r.PanelSide("shelf_hardware", gx + 0.3f, g0 + 0.03f, g1 - 0.03f, 0.12f, 1.95f, true, 1f);
                r.PanelSide("shelf_hardware", gx - 0.3f, g0 + 0.03f, g1 - 0.03f, 0.12f, 1.95f, false, 1f);
                foreach (float sy in new[] { 0.5f, 0.95f, 1.4f })
                    for (int k = -1; k <= 1; k += 2)
                        r.Box("metal", gx + k * 0.04f - (k < 0 ? 0.28f : 0), sy - 0.02f, g0 + 0.03f, gx + k * 0.04f + (k > 0 ? 0.28f : 0), sy, g1 - 0.03f);
                r.Box("plain_dark", gx - 0.35f, 1.95f, g0, gx + 0.35f, 2.0f, g1);
                // Galvanised pails hung from a rod over it, the way the store has always used the air.
                r.Box("metal_dark", gx - 0.015f, 2.6f, g0 + 0.15f, gx + 0.015f, 2.63f, g1 - 0.15f);
                foreach (float rz in new[] { g0 + 0.15f, g1 - 0.15f }) r.Box("metal_dark", gx - 0.015f, 2.63f, rz - 0.015f, gx + 0.015f, r.Ceil, rz + 0.015f);
                for (int k = 0; k < 4; k++)
                {
                    float bz = g0 + 0.4f + k * 0.37f;
                    r.Prism("metal", new Vector3(gx, 2.18f, bz), 0.12f, 0.26f, 8, 0.15f);
                    r.Box("metal_dark", gx - 0.013f, 2.44f, bz - 0.013f, gx + 0.013f, 2.6f, bz + 0.013f);
                    r.Box("metal", gx - 0.13f, 2.43f, bz - 0.008f, gx + 0.13f, 2.45f, bz + 0.008f);     // the bail
                }
                foreach (float ez in new[] { g0 - 0.025f, g1 })
                {
                    r.Box("metal_green", gx - 0.35f, 0.12f, ez, gx + 0.35f, 2.0f, ez + 0.025f);
                    r.Box("metal_dark", gx - 0.35f, 0, ez, gx + 0.35f, 0.12f, ez + 0.025f);
                    r.Box("metal", gx - 0.2f, 1.25f, ez - 0.004f, gx + 0.2f, 1.3f, ez + 0.029f);
                }
            }
            // The paint wall on the stair's partition, the tinting machine at its back end; shelving down the far side wall.
            r.PanelSide("shelf_paint", shopX0 + 0.305f, zk + 0.6f, r.Z1 - 1.3f, 0.1f, 2.2f, true, Mathf.Round((r.Z1 - 1.9f - zk) / 2.4f));
            r.Box("trim_dark", shopX0, 0, zk + 0.6f, shopX0 + 0.3f, 2.2f, r.Z1 - 1.3f);
            r.Box("metal", shopX0 + 0.05f, 0, zk + 0.2f, shopX0 + 0.6f, 1.2f, zk + 0.55f);
            WallShelfSide(r, "shelf_hardware", false, zc1 + 0.4f, r.Z1 - 1.2f, 2.4f);
            // The stove on the open floor by the shelving, its flue up through the old ceiling, a tin mat, the armchair.
            float sx = (dx + 1.55f + 0.35f + r.X1 - 0.35f) * 0.5f - 0.5f, sz = gz;
            r.QuadFacing("metal", new Vector3(sx - 0.6f, 0.008f, sz - 0.6f), new Vector3(sx - 0.6f, 0.008f, sz + 0.6f), new Vector3(sx + 0.6f, 0.008f, sz + 0.6f), new Vector3(sx + 0.6f, 0.008f, sz - 0.6f), Vector3.up);
            // A pot-belly: narrow at the ash pan, swelling round the firebox, a collar and a cooking lid, the kettle on it.
            r.Prism("metal_dark", new Vector3(sx, 0.18f, sz), 0.22f, 0.12f, 12, 0.3f);
            r.Prism("metal_dark", new Vector3(sx, 0.3f, sz), 0.3f, 0.3f, 12, 0.34f);
            r.Prism("metal_dark", new Vector3(sx, 0.6f, sz), 0.34f, 0.25f, 12, 0.24f);
            r.Prism("metal", new Vector3(sx, 0.85f, sz), 0.26f, 0.05f, 12);
            r.Prism("metal_dark", new Vector3(sx, 0.9f, sz), 0.2f, 0.11f, 12, 0.16f);
            r.Box("metal", sx - 0.36f, 0.16f, sz - 0.36f, sx + 0.36f, 0.19f, sz + 0.36f);
            r.Box("metal", sx - 0.12f, 0.35f, sz + 0.34f, sx + 0.12f, 0.53f, sz + 0.35f);
            r.Prism("metal", new Vector3(sx + 0.05f, 1.01f, sz - 0.08f), 0.1f, 0.12f, 10, 0.07f);   // the kettle
            for (int i = 0; i < 3; i++) r.Box("metal_dark", sx - 0.2f + i * 0.18f, 0, sz - 0.03f, sx - 0.16f + i * 0.18f, 0.2f, sz + 0.03f);
            r.Prism("metal_dark", new Vector3(sx, 1.01f, sz), 0.07f, r.Ceil - 1.01f, 6);
            r.Prop("armchair", sx + 1.25f, sz + 0.35f, 250);
            // November: a pallet of rock salt by the door, sacks stacked crosswise, one slit and leaking.
            float px = dx + 3.1f, pzc = r.Z1 - 1.75f;
            if (px + 0.6f < sx - 0.6f || pzc - 0.5f > sz + 0.9f)
            {
                r.Box("wood", px - 0.6f, 0, pzc - 0.5f, px + 0.6f, 0.14f, pzc + 0.5f);
                for (int k = 0; k < 4; k++)
                {
                    bool across = k % 2 == 0;
                    float y0 = 0.14f + k * 0.14f;
                    for (int j = 0; j < 2; j++)
                    {
                        float o = (j - 0.5f) * 0.5f;
                        // White sacks with the brand's blue band round the middle.
                        if (across)
                        {
                            r.Box("paint_white", px - 0.58f, y0, pzc + o - 0.24f, px + 0.58f, y0 + 0.13f, pzc + o + 0.24f);
                            r.Box("paint_blue_faded", px - 0.15f, y0 - 0.003f, pzc + o - 0.245f, px + 0.15f, y0 + 0.133f, pzc + o + 0.245f);
                        }
                        else
                        {
                            r.Box("paint_white", px + o * 2f - 0.27f, y0, pzc - 0.48f, px + o * 2f + 0.27f, y0 + 0.13f, pzc + 0.48f);
                            r.Box("paint_blue_faded", px + o * 2f - 0.275f, y0 - 0.003f, pzc - 0.12f, px + o * 2f + 0.275f, y0 + 0.133f, pzc + 0.12f);
                        }
                    }
                }
                r.QuadFacing("wear_base", new Vector3(px + 0.6f, 0.009f, pzc - 0.3f), new Vector3(px + 0.6f, 0.009f, pzc + 0.3f), new Vector3(px + 1.0f, 0.009f, pzc + 0.2f), new Vector3(px + 1.0f, 0.009f, pzc - 0.2f), Vector3.up);
            }

            // ---- The ceiling: the original plaster with its cornice, schoolhouse pendants, strips on chains among them ----
            r.Box("trim", r.X0, r.Ceil - 0.14f, r.Z1 - 0.1f, r.X1, r.Ceil, r.Z1);
            r.Box("trim", r.X1 - 0.1f, r.Ceil - 0.14f, zk, r.X1, r.Ceil, r.Z1);
            r.Box("trim", shopX0, r.Ceil - 0.14f, zk, shopX0 + 0.1f, r.Ceil, r.Z1);
            float pz = zc1 + 0.9f;
            float[] pxs = { cx0 + 0.6f, (cx0 + cx1) * 0.5f, cx1 - 0.6f };
            for (int i = 0; i < 3; i++)
            {
                float x = pxs[i];
                r.Box("metal_dark", x - 0.01f, r.Ceil - 0.6f, pz - 0.01f, x + 0.01f, r.Ceil, pz + 0.01f);
                r.Prism(i == 1 ? "plain_dark" : "light", new Vector3(x, r.Ceil - 0.85f, pz), 0.16f, 0.25f, 8, 0.07f);
                if (i != 1) r.Light("pendant", x, r.Ceil - 0.8f, pz);
            }
            float sz0 = gz - 1.2f, sz1 = gz + 1.2f;
            foreach (float x in new[] { dx - 1.5f, dx + 1.55f, sx + 0.8f })
            {
                bool lit = x < sx;
                float y = 2.75f;
                r.Box("metal", x - 0.1f, y, sz0, x + 0.1f, y + 0.07f, sz1);
                r.Box(lit ? "light" : "plain_dark", x - 0.05f, y - 0.03f, sz0 + 0.05f, x + 0.05f, y, sz1 - 0.05f);
                foreach (float z in new[] { sz0 + 0.3f, sz1 - 0.3f }) r.Box("metal_dark", x - 0.005f, y + 0.07f, z - 0.005f, x + 0.005f, r.Ceil, z + 0.005f);
                if (lit) r.Light("ceiling", x, y - 0.05f, gz);
            }

            // ---- The stockroom: racking, the back door, Arnie's desk under the window ----
            BackWindows(r);
            BackLining(r, "block_inside", 1.2f, r.Z0 + 0.011f, r.Ceil);
            float bdx = p.HasBackDoor ? r.X(p.BackDoor) : r.X0 + 1.5f;
            var glass = BackGlass(p);
            float wx = glass != null && glass.Count > 0 ? r.X((glass[0].x + glass[0].y) * 0.5f) : r.X1 - 2f;
            float rk0 = Mathf.Min(bdx, wx) + 1.4f, rk1 = Mathf.Max(bdx, wx) - 1.4f;
            if (rk1 > rk0 + 1f)
            {
                r.Box("metal_dark", rk0, 0, r.Z0, rk1, 2.4f, r.Z0 + 0.6f);
                r.PanelFront("shelf_parts", rk0, rk1, 0.05f, 2.35f, r.Z0 + 0.605f, Mathf.Round((rk1 - rk0) / 2f), 0.85f);
            }
            r.Prop("office_desk", wx, r.Z0 + 0.6f, 0);
            r.Prop("filing_cabinet", wx + 1.2f, r.Z0 + 0.4f, 0);
            // On Arnie's desk: the ledger, and a long envelope from a lawyer's office squared up under it.
            // The ledger lies open; the envelope sits on top of the other papers, squared to the desk's edge, not opened again.
            r.Box("paint_green_faded", wx - 0.45f, 0.76f, r.Z0 + 0.45f, wx - 0.05f, 0.78f, r.Z0 + 0.75f);
            r.Box("paint_white", wx - 0.44f, 0.78f, r.Z0 + 0.46f, wx - 0.26f, 0.785f, r.Z0 + 0.74f);
            r.Box("paint_white", wx - 0.24f, 0.78f, r.Z0 + 0.46f, wx - 0.06f, 0.785f, r.Z0 + 0.74f);
            // The envelope, long and white, on its own at the desk's front edge where he sits; a lawyer's red frank on it.
            r.Box("paint_white", wx + 0.02f, 0.76f, r.Z0 + 0.78f, wx + 0.36f, 0.768f, r.Z0 + 0.92f);
            r.Box("paint_red_faded", wx + 0.27f, 0.768f, r.Z0 + 0.86f, wx + 0.33f, 0.77f, r.Z0 + 0.9f);
            // The far end past the back door: cartons of stock, a hand truck, the brooms that are for sale.
            bool farLow = bdx < wx;
            float far = farLow ? r.X0 : r.X1, s2 = farLow ? 1f : -1f, room = Mathf.Abs(bdx - far) - 0.7f - 0.6f;
            if (room > 0.8f)
            {
                float cw2 = Mathf.Min(1.4f, room);
                r.Prop("crates", far + s2 * (0.15f + cw2 * 0.5f), r.Z0 + 0.6f, 0);
                r.Box("plywood_grey", far + s2 * 0.15f - (farLow ? 0 : cw2), 1.1f, r.Z0 + 0.15f, far + s2 * 0.15f + (farLow ? cw2 : 0), 1.5f, r.Z0 + 0.6f);
                float hx = far + s2 * (0.25f + cw2);
                if (Mathf.Abs(hx - far) + 0.4f < Mathf.Abs(bdx - far) - 0.75f)
                {
                    r.Beam("metal_dark", new Vector3(hx - 0.15f, 0.05f, r.Z0 + 0.35f), new Vector3(hx - 0.15f, 1.3f, r.Z0 + 0.12f), 0.035f);
                    r.Beam("metal_dark", new Vector3(hx + 0.15f, 0.05f, r.Z0 + 0.35f), new Vector3(hx + 0.15f, 1.3f, r.Z0 + 0.12f), 0.035f);
                    r.Box("metal_dark", hx - 0.18f, 0, r.Z0 + 0.3f, hx + 0.18f, 0.03f, r.Z0 + 0.55f);
                }
                for (int k = 0; k < 4; k++)
                    r.Beam("wood", new Vector3(far + s2 * 0.35f, 0.05f, r.Z0 + 1.45f + k * 0.12f), new Vector3(far + s2 * 0.07f, 1.45f, r.Z0 + 1.4f + k * 0.12f), 0.03f);
            }
            float sm = (r.Z0 + zk) * 0.5f;
            r.Light("ceiling", r.MidX, 2.9f, sm);
            r.Box("metal_dark", r.MidX - 0.6f, 2.92f, sm - 0.1f, r.MidX + 0.6f, 3.0f, sm + 0.1f);
            r.Box("light", r.MidX - 0.55f, 2.89f, sm - 0.04f, r.MidX + 0.55f, 2.92f, sm + 0.04f);
            foreach (float x in new[] { r.MidX - 0.4f, r.MidX + 0.4f }) r.Box("metal_dark", x - 0.005f, 3.0f, sm - 0.005f, x + 0.005f, r.Ceil, sm + 0.005f);

            float ax = (cx0 + cx1) * 0.5f - 0.4f;
            r.Anchor(p.Id, ax, zc0 - 0.45f, 0);                       // Jonah, behind the counter, facing the door
            r.Anchor(p.Id + "_counter", ax, zc1 + 0.8f, 180);
            r.Anchor(p.Id + "_back", wx, r.Z0 + 1.45f, 180);
        }

        // ---- Corbin County Annex ----
        // The county's satellite office, built in 1962 in stone with a second floor of county offices that has been shut
        // since the cuts. A small civic building on the standard double-loaded plan: a vestibule, then a hall straight
        // through from the street door to the car-park door at the back. On one side of the hall, the clerk's office
        // behind its counter, with the deputy's room and the records vault at the back; on the other, the board room at
        // the front, and a cross corridor at the back to the clinic and the stair. Later decades put security glass on the
        // counter, a sink and a locked fridge into an old office for the nurse, and carpet tiles over the office's
        // asphalt tile. See Docs/Architecture/annex/reading.md.

        /// <summary>The Annex's plan along x, in building x: the deputy's room (x..y) and the clinic (z..w).</summary>
        public static Vector4 AnnexPlan(BuildingPlan p)
        {
            float hw = p.Width * 0.5f, hc = p.Doors.Count > 0 ? p.Doors[0] : 0f;
            float x0 = -hw + Wall, hx0 = hc - 2.1f, hx1 = hc + 2.1f;
            return new Vector4(x0 + 3.1f, hx0, hx1, hx1 + 3.7f);
        }

        static void Annex(Room r)
        {
            var p = r.P;
            r.OwnLights = true;
            var plan = AnnexPlan(p);
            float hc = r.X(r.Door), hx0 = hc - 2.1f, hx1 = hc + 2.1f;     // the hall, on the street door's line
            float zV = r.Z1 - 1.2f;                                        // the vestibule's inner screen
            float zB = r.Z0 + 3.6f, zG1 = zB + 1.5f, zC1 = zV - 0.4f;      // west: back rooms, the counter's gate, the counter
            float zCl = r.Z0 + 3.8f, zBr = zCl + 2.1f, xCl1 = plan.w;      // east: clinic and stair, the corridor, the board room
            float xVault = r.X0 + 2.8f, xDep0 = plan.x;
            const float T = 0.06f;                                         // half a stud partition

            // ---- The hall: asphalt tile, the vestibule screen, the drinking fountain, the waiting bench ----
            r.QuadFacing("lino", new Vector3(hx0, 0.006f, r.Z0), new Vector3(hx0, 0.006f, r.Z1), new Vector3(hx1, 0.006f, r.Z1), new Vector3(hx1, 0.006f, r.Z0), Vector3.up);
            r.QuadFacing("lino", new Vector3(hx1, 0.006f, zCl), new Vector3(hx1, 0.006f, zBr), new Vector3(r.X1, 0.006f, zBr), new Vector3(r.X1, 0.006f, zCl), Vector3.up);
            r.QuadFacing("carpet_brown", new Vector3(hc - 1.3f, 0.009f, zV + 0.2f), new Vector3(hc - 1.3f, 0.009f, r.Z1 - 0.1f), new Vector3(hc + 1.3f, 0.009f, r.Z1 - 0.1f), new Vector3(hc + 1.3f, 0.009f, zV + 0.2f), Vector3.up);
            // The vestibule's inner screen: aluminium and glass across the hall, a pair of doors in the middle.
            float vd0 = hc - 0.85f, vd1 = hc + 0.85f;
            foreach (var seg in new[] { new Vector2(hx0, vd0), new Vector2(vd1, hx1) })
            {
                r.Box("metal", seg.x, 0, zV - 0.04f, seg.y, 0.3f, zV + 0.04f);
                r.Box("glass_pane", seg.x, 0.3f, zV - 0.01f, seg.y, 2.2f, zV + 0.01f);
                for (float x = seg.x; x <= seg.y + 0.01f; x += (seg.y - seg.x) * 0.5f) r.Box("metal", x - 0.03f, 0.3f, zV - 0.04f, x + 0.03f, 2.2f, zV + 0.04f);
            }
            r.Box("metal", hx0, 2.2f, zV - 0.04f, hx1, 2.28f, zV + 0.04f);
            r.Box("glass_pane", hx0, 2.28f, zV - 0.01f, hx1, 2.6f, zV + 0.01f);
            r.Box("partition", hx0, 2.6f, zV - T, hx1, r.Ceil, zV + T);
            // Its inner doors came off when the ramp went in out front; the hinges are still on the frame.
            foreach (float hx in new[] { vd0, vd1 })
                foreach (float hy in new[] { 0.4f, 1.8f })
                    r.Box("metal_dark", hx - 0.02f, hy, zV - 0.05f, hx + 0.02f, hy + 0.1f, zV + 0.05f);
            // The drinking fountain let into the office wall near the back, stainless, at the height of 1962.
            float fz = r.Z0 + 1.6f;
            r.Box("partition", hx0 + T, 0, fz - 0.45f, hx0 + 0.16f, r.Ceil, fz - 0.4f);
            r.Box("partition", hx0 + T, 0, fz + 0.4f, hx0 + 0.16f, r.Ceil, fz + 0.45f);
            r.Box("metal", hx0 + T, 0.75f, fz - 0.3f, hx0 + 0.42f, 0.95f, fz + 0.3f);
            r.Box("metal_dark", hx0 + 0.1f, 0.95f, fz - 0.2f, hx0 + 0.36f, 0.96f, fz + 0.2f);
            r.Box("metal", hx0 + T, 0.1f, fz - 0.04f, hx0 + 0.12f, 0.75f, fz + 0.04f);
            // The waiting bench down the clinic's wall, for the clinic and the probation check-ins; the notice board.
            r.Prop("waiting_chairs", hx1 - 0.31f, r.Z0 + 1.9f, 270);
            r.PanelSide("poster_notice", hx1 - T - 0.01f, r.Z0 + 1.2f, r.Z0 + 2.6f, 1.25f, 2.1f, false);
            r.PanelSide("poster_calendar", hx0 + T + 0.01f, zC1 + 0.2f, zV - 0.25f, 1.3f, 2.0f, true);
            r.Anchor(p.Id + "_waiting", hx1 - 1.0f, r.Z0 + 1.9f, 0);       // by the bench, looking up the hall to the counter

            // ---- West: the clerk's office behind the counter ----
            // The hall's west wall: the deputy's room, then the counter's gate, the counter, a short wall to the front.
            r.Box("partition", hx0 - T, 0, r.Z0, hx0 + T, r.Ceil, zB);
            r.Box("partition", hx0 - T, 2.2f, zB, hx0 + T, r.Ceil, zC1);
            r.Box("partition", hx0 - T, 0, zC1, hx0 + T, r.Ceil, r.Z1);
            r.Box("trim_dark", hx0 + T, 0, r.Z0, hx0 + T + 0.02f, 0.1f, zB);
            r.Box("trim_dark", hx0 + T, 0, zC1, hx0 + T + 0.02f, 0.1f, zV);
            r.Box("trim_dark", hx0 - T - 0.04f, 2.16f, zB, hx0 + T + 0.04f, 2.22f, zC1);
            // A pair of waist-high gates for staff, the way through to the office: rails and spindles, swinging both ways.
            r.HangDoor(hx0, (zB + zG1) * 0.5f, 90, zG1 - zB, 1.0f, "gate");
            r.Box("wood", hx0 - 0.05f, 0, zB - 0.02f, hx0 + 0.05f, 1.05f, zB + 0.06f);          // the gate posts
            r.Box("wood", hx0 - 0.05f, 0, zG1 - 0.06f, hx0 + 0.05f, 1.05f, zG1 + 0.02f);
            // The counter: walnut, 1962, with a kick plinth and a brass edge, at 0.92 m so a clerk on a stool is level
            // with whoever is at it; security glass on it since 2002, with a slot along the bottom for papers.
            float cx0 = hx0 - 0.65f;
            // The public face is solid walnut; the clerk's side is open, for her knees and a stool, with a paper shelf
            // under the top and an end panel at each window.
            r.Box("wood", hx0 - 0.05f, 0.1f, zG1, hx0, 0.88f, zC1);
            r.Box("wood", hx0 - 0.3f, 0.62f, zG1, hx0 - 0.05f, 0.64f, zC1);
            r.Box("wood", cx0 + 0.02f, 0.82f, zG1, hx0 - 0.05f, 0.88f, zC1);
            r.Box("trim_dark", hx0, 0, zG1, hx0 + 0.03f, 0.1f, zC1);
            r.Box("counter_top", cx0 - 0.04f, 0.88f, zG1, hx0 + 0.06f, 0.92f, zC1);
            r.Box("metal", hx0 + 0.04f, 0.88f, zG1, hx0 + 0.065f, 0.92f, zC1);
            float gx = hx0 - 0.25f;
            int places = Mathf.Max(2, Mathf.RoundToInt((zC1 - zG1) / 1.5f));
            float pw = (zC1 - zG1) / places;
            for (int i = 0; i <= places; i++)
            {
                float z = zG1 + i * pw;
                r.Box("metal", gx - 0.03f, 0.92f, z - 0.03f, gx + 0.03f, 2.16f, z + 0.03f);
                r.Box("wood", cx0, 0.1f, Mathf.Max(zG1, z - 0.025f), hx0 - 0.05f, 0.88f, Mathf.Min(zC1, z + 0.025f));
            }
            r.Box("glass_pane", gx - 0.01f, 1.02f, zG1, gx + 0.01f, 2.16f, zC1);
            float zChloe = zG1 + pw * 0.5f;
            r.Anchor(p.Id, hx0 - 0.95f, zChloe, 90);                                  // Chloe, at her window
            r.Anchor(p.Id + "_counter", hx0 + 0.85f, zChloe, 270);
            // A tall stool at each window but the last, so a clerk sitting is level with whoever stands at the glass.
            for (int i = 0; i < places - 1; i++) Stool(r, hx0 - 0.95f, zG1 + pw * (i + 0.5f), 0.66f);
            // Behind the counter: the clerks' desks facing it, Chloe's nearest her window; files down the outside wall.
            for (int i = 1; i < Mathf.Min(places, 3); i++)
            {
                float z = zG1 + pw * (i + 0.5f);
                AnnexDesk(r, hx0 - 2.9f, z, 90f, i % 2 == 0 ? 1f : -1f, false);
                AnnexChair(r, hx0 - 3.6f, z, 90f);
            }
            AnnexDesk(r, r.X0 + 1.7f, zG1 + 1.2f, 270f, 1f, false);
            AnnexChair(r, r.X0 + 2.4f, zG1 + 1.2f, 270f);
            for (float z = zB + 1.6f; z < r.Z1 - 1.4f; z += 0.55f)
                if (z < zG1 + 0.4f || z > zG1 + 2.0f) r.Prop("filing_cabinet", r.X0 + 0.3f, z, 90);
            r.PanelSide("poster_calendar", r.X0 + 0.01f, zG1 + 0.6f, zG1 + 1.8f, 1.3f, 2.1f, true);
            r.Box("wood", r.X0 + 0.01f, 2.3f, zC1 - 0.4f, r.X0 + 0.05f, 2.55f, zC1 - 0.15f);          // the clock
            // Carpet tiles laid over the office's asphalt tile in the nineties, a seam showing where they meet the hall.
            r.QuadFacing("carpet_blue", new Vector3(r.X0, 0.007f, zB), new Vector3(r.X0, 0.007f, r.Z1), new Vector3(cx0, 0.007f, r.Z1), new Vector3(cx0, 0.007f, zB), Vector3.up);

            // ---- The back strip: the records vault and the deputy's room ----
            // The vault: poured concrete, a steel door standing open on the office in office hours.
            float vd = r.X0 + 0.7f, vw = 1.2f;
            r.Box("concrete", r.X0, 0, zB - 0.3f, vd, r.Ceil, zB);
            r.Box("concrete", vd + vw, 0, zB - 0.3f, xVault + 0.3f, r.Ceil, zB);
            r.Box("concrete", vd, 2.1f, zB - 0.3f, vd + vw, r.Ceil, zB);
            r.Box("concrete", xVault, 0, r.Z0, xVault + 0.3f, r.Ceil, zB - 0.3f);
            r.QuadFacing("concrete_floor", new Vector3(r.X0, 0.008f, r.Z0), new Vector3(r.X0, 0.008f, zB - 0.3f), new Vector3(xVault, 0.008f, zB - 0.3f), new Vector3(xVault, 0.008f, r.Z0), Vector3.up);
            r.Box("metal_dark", vd - 0.08f, 0, zB, vd, 2.18f, zB + 0.04f);
            r.Box("metal_dark", vd + vw, 0, zB, vd + vw + 0.08f, 2.18f, zB + 0.04f);
            r.Box("metal_dark", vd - 0.08f, 2.1f, zB, vd + vw + 0.08f, 2.18f, zB + 0.04f);
            // The door, hinged on the wall side and swung right back, so the deed books show from the office.
            r.Box("steel", vd - 0.34f, 0.02f, zB + 0.05f, vd - 0.08f, 2.08f, zB + 1.2f);
            r.Box("metal_dark", vd - 0.35f, 0.02f, zB + 0.05f, vd - 0.33f, 2.08f, zB + 1.2f);
            for (int k = 0; k < 4; k++) r.Box("metal", vd - 0.07f, 0.4f + k * 0.4f, zB + 0.2f, vd - 0.06f, 0.44f + k * 0.4f, zB + 1.05f);
            r.Box("metal", vd - 0.06f, 0.95f, zB + 0.5f, vd - 0.02f, 1.05f, zB + 0.75f);
            // The bolt wheel: four spokes on a hub.
            r.Box("metal", vd - 0.08f, 1.33f, zB + 0.45f, vd - 0.03f, 1.37f, zB + 0.81f);
            r.Box("metal", vd - 0.08f, 1.17f, zB + 0.61f, vd - 0.03f, 1.53f, zB + 0.65f);
            r.Box("metal_dark", vd - 0.08f, 1.3f, zB + 0.58f, vd - 0.01f, 1.4f, zB + 0.68f);
            // Deed books on steel shelving round the vault, in their canvas spines.
            for (int k = 0; k < 5; k++)
            {
                float y = 0.15f + k * 0.42f;
                r.Box("metal", r.X0 + 0.02f, y, r.Z0 + 0.02f, xVault - 0.02f, y + 0.03f, r.Z0 + 0.42f);
                r.Box("metal", r.X0 + 0.02f, y, r.Z0 + 0.42f, r.X0 + 0.42f, y + 0.03f, zB - 0.32f);
            }
            r.PanelFront("books", r.X0 + 0.02f, xVault - 0.02f, 0.18f, 2.2f, r.Z0 + 0.4f, 3f, 5f);
            r.PanelSide("books", r.X0 + 0.4f, r.Z0 + 0.42f, zB - 0.32f, 0.18f, 2.2f, true, 2f);
            r.Box("metal_dark", r.X0 + 1.4f, r.Ceil - 0.5f, r.Z0 + 1.5f, r.X0 + 1.42f, r.Ceil, r.Z0 + 1.52f);
            r.Box("light", r.X0 + 1.35f, r.Ceil - 0.6f, r.Z0 + 1.45f, r.X0 + 1.47f, r.Ceil - 0.5f, r.Z0 + 1.57f);
            r.Light("pendant", r.X0 + 1.41f, r.Ceil - 0.65f, r.Z0 + 1.51f);
            // The deputy's room: a partition glazed above the dado, so the office can see whether she is in.
            float dd1 = hx0 - 0.3f, dd0 = dd1 - 1.9f;      // 1.9 m: the glazing either side bakes as solid to the agent's height
            r.Box("partition", xDep0 - 0.3f, 0, zB - T, dd0, 1.0f, zB + T);
            r.Box("partition", dd1, 0, zB - T, hx0, 1.0f, zB + T);
            r.Box("partition", xDep0 - 0.3f, 2.2f, zB - T, hx0, r.Ceil, zB + T);
            foreach (var seg in new[] { new Vector2(xDep0, dd0), new Vector2(dd1, hx0 - T) })
            {
                r.Box("glass_pane", seg.x, 1.0f, zB - 0.01f, seg.y, 2.2f, zB + 0.01f);
                r.Box("trim_dark", seg.x, 0.98f, zB - T - 0.02f, seg.y, 1.03f, zB + T + 0.02f);
            }
            r.Box("trim_dark", dd0 - 0.06f, 0, zB - T - 0.02f, dd0, 2.26f, zB + T + 0.02f);
            r.Box("trim_dark", dd1, 0, zB - T - 0.02f, dd1 + 0.06f, 2.26f, zB + T + 0.02f);
            r.HangDoor((dd0 + dd1) * 0.5f, zB, 0, dd1 - dd0, 2.2f, "door_flat", true);      // open in hours: she keeps it so
            BackWindows(r);
            var glass = BackGlass(p);
            // Glass in the back windows, in the middle of the wall: it keeps the weather and the camera out.
            foreach (var g in glass) r.Box("glass_pane", r.X(g.x), g.z, r.Z0 - 0.13f, r.X(g.y), g.w, r.Z0 - 0.11f);
            float dwx = r.X((glass[0].x + glass[0].y) * 0.5f);
            // Alicia's desk faces her door, her back to the window, a chair across it for whoever comes in;
            // the way round to her chair is on the west side, the filing cabinet tucked in the east corner.
            float ax = dwx + 0.15f, adz = r.Z0 + 1.95f;
            AnnexDesk(r, ax, adz, 0f, 1f, true);          // her screen at one end, so nothing stands between her and her visitor
            AnnexChair(r, ax, r.Z0 + 1.15f, 0f);
            AnnexChair(r, ax, adz + 0.85f, 180f);
            r.Prop("filing_cabinet", hx0 - T - 0.26f, r.Z0 + 0.36f, 0);
            r.Box("metal_dark", xDep0 + 0.05f, 0, zB - T - 0.5f, xDep0 + 0.65f, 1.85f, zB - T);           // the gun locker
            r.Box("metal", xDep0 + 0.55f, 0.9f, zB - T - 0.51f, xDep0 + 0.6f, 1.0f, zB - T - 0.5f);
            r.Box("metal_dark", ax - 0.5f, 0.75f, adz + 0.08f, ax - 0.2f, 0.87f, adz + 0.3f);             // the radio set
            r.Box("metal_dark", ax - 0.24f, 0.87f, adz + 0.2f, ax - 0.22f, 1.2f, adz + 0.22f);
            // Her desk lamp: a weighted foot, a stem and a green shade over the blotter.
            float lx = ax - 0.55f, lz = adz - 0.15f;
            r.Prism("metal_dark", new Vector3(lx, 0.75f, lz), 0.08f, 0.025f, 8);
            r.Pipe("metal", new Vector3(lx, 0.77f, lz), new Vector3(lx, 1.1f, lz + 0.08f), 0.012f, 6);
            r.Prism("paint_green", new Vector3(lx, 1.02f, lz + 0.1f), 0.14f, 0.1f, 10, 0.06f);
            r.Box("light", lx - 0.03f, 1.0f, lz + 0.07f, lx + 0.03f, 1.03f, lz + 0.13f);
            r.Box("paint_white", ax - 0.3f, 0.751f, adz - 0.3f, ax + 0.15f, 0.755f, adz);                // the blotter, a report on it
            r.PanelSide("poster_notice", xDep0 + 0.01f, r.Z0 + 1.4f, r.Z0 + 2.4f, 1.2f, 2.0f, true);
            r.Light("lamp", lx, 0.98f, lz + 0.1f);
            r.Anchor(p.Id + "_deputy", ax, r.Z0 + 1.15f, 0);                     // Alicia at her desk, facing the door
            r.Anchor(p.Id + "_deputy_visitor", ax, adz + 0.85f, 180);           // across it from her, the door behind

            // ---- East: the clinic, the stair, the corridor, the board room ----
            r.Box("partition", hx1 - T, 0, r.Z0, hx1 + T, r.Ceil, zCl);
            r.Box("partition", hx1 - T, 2.2f, zCl, hx1 + T, r.Ceil, zBr);
            float bd0 = (zBr + zV) * 0.5f - 0.85f, bd1 = bd0 + 1.7f;
            r.Box("partition", hx1 - T, 0, zBr, hx1 + T, r.Ceil, bd0);
            r.Box("partition", hx1 - T, 2.2f, bd0, hx1 + T, r.Ceil, bd1);
            r.Box("partition", hx1 - T, 0, bd1, hx1 + T, r.Ceil, r.Z1);
            r.HangDoor(hx1, (bd0 + bd1) * 0.5f, 90, bd1 - bd0, 2.2f);
            r.Box("trim_dark", hx1 - T - 0.02f, 0, r.Z0, hx1 - T, 0.1f, zCl);
            r.Box("trim_dark", hx1 - T - 0.02f, 0, zBr, hx1 - T, 0.1f, bd0);
            r.Box("trim_dark", hx1 - T - 0.02f, 0, bd1, hx1 - T, 0.1f, zV);
            r.Box("partition", hx1, 0, zBr - T, r.X1, r.Ceil, zBr + T);
            // The clinic: a front wall with its door to the corridor, the stair hall beside it.
            float cd0 = (hx1 + xCl1) * 0.5f - 0.85f, cd1 = cd0 + 1.7f;
            r.Box("partition", hx1, 0, zCl - T, cd0, r.Ceil, zCl + T);
            r.Box("partition", cd1, 0, zCl - T, xCl1, r.Ceil, zCl + T);
            r.Box("partition", cd0, 2.2f, zCl - T, cd1, r.Ceil, zCl + T);
            r.HangDoor((cd0 + cd1) * 0.5f, zCl, 0, cd1 - cd0, 2.2f, "door_flat", true);
            r.Box("partition", xCl1 - T, 0, r.Z0, xCl1 + T, r.Ceil, zCl + T);
            r.QuadFacing("lino", new Vector3(hx1, 0.007f, r.Z0), new Vector3(hx1, 0.007f, zCl), new Vector3(xCl1, 0.007f, zCl), new Vector3(xCl1, 0.007f, r.Z0), Vector3.up);
            // The nurse's things: the sink put in on a run of cabinets, its pipes boxed in up the corner; the fridge
            // with a hasp and padlock for the vaccines; the beam scale; the couch with its curtain on a rail.
            r.Box("counter", hx1 + T, 0, r.Z0 + 0.3f, hx1 + 0.66f, 0.9f, r.Z0 + 1.7f);
            r.Box("counter_top", hx1 + T, 0.9f, r.Z0 + 0.28f, hx1 + 0.68f, 0.93f, r.Z0 + 1.72f);
            r.Box("metal", hx1 + 0.15f, 0.8f, r.Z0 + 0.7f, hx1 + 0.55f, 0.931f, r.Z0 + 1.2f);
            r.Box("metal", hx1 + 0.1f, 0.93f, r.Z0 + 0.93f, hx1 + 0.14f, 1.2f, r.Z0 + 0.97f);
            r.Box("partition", hx1 + T, 0, r.Z0, hx1 + 0.3f, r.Ceil, r.Z0 + 0.3f);
            r.Box("paint_white", hx1 + T, 1.25f, r.Z0 + 1.0f, hx1 + 0.2f, 1.6f, r.Z0 + 1.35f);
            r.Box("paint_white", hx1 + T, 0, r.Z0 + 1.75f, hx1 + 0.66f, 0.85f, r.Z0 + 2.35f);
            r.Box("metal_dark", hx1 + 0.66f, 0.6f, r.Z0 + 2.25f, hx1 + 0.68f, 0.7f, r.Z0 + 2.3f);
            r.Box("metal", hx1 + 0.3f, 0, r.Z0 + 2.75f, hx1 + 0.7f, 0.06f, r.Z0 + 3.15f);
            r.Box("metal", hx1 + 0.47f, 0.06f, r.Z0 + 3.06f, hx1 + 0.53f, 1.55f, r.Z0 + 3.12f);
            r.Box("metal_dark", hx1 + 0.3f, 1.4f, r.Z0 + 3.06f, hx1 + 0.75f, 1.44f, r.Z0 + 3.12f);
            r.Prop("exam_table", xCl1 - 0.55f, r.Z0 + 1.7f, 270);
            r.Box("metal", xCl1 - 1.2f, 2.2f, r.Z0 + 0.4f, xCl1 - 1.17f, 2.23f, r.Z0 + 3.0f);
            r.QuadFacing("upholstery", new Vector3(xCl1 - 1.185f, 0.4f, r.Z0 + 0.4f), new Vector3(xCl1 - 1.185f, 2.2f, r.Z0 + 0.4f), new Vector3(xCl1 - 1.185f, 2.2f, r.Z0 + 0.95f), new Vector3(xCl1 - 1.185f, 0.4f, r.Z0 + 0.95f), Vector3.left);     // drawn back to the head end
            // No desk between May and whoever comes in: a small writing table against the back wall with the
            // day's cards and the cuff, her chair turned from it into the room, the patient's chair facing hers.
            float mx = (cd0 + cd1) * 0.5f + 0.35f, tx0 = hx1 + 0.75f, tx1 = mx - 0.8f;      // off the door's line, toward the couch
            r.Loose(() =>
            {
                r.Box("wood", tx0, 0.7f, r.Z0 + 0.02f, tx1, 0.74f, r.Z0 + 0.6f);
                foreach (float x in new[] { tx0 + 0.04f, tx1 - 0.04f })
                    foreach (float z in new[] { r.Z0 + 0.06f, r.Z0 + 0.56f })
                        r.Box("metal", x - 0.015f, 0, z - 0.015f, x + 0.015f, 0.7f, z + 0.015f);
            });
            r.Box("paint_white", tx0 + 0.1f, 0.74f, r.Z0 + 0.12f, tx0 + 0.4f, 0.86f, r.Z0 + 0.32f);          // the card box
            r.Box("metal_dark", tx1 - 0.35f, 0.74f, r.Z0 + 0.15f, tx1 - 0.1f, 0.8f, r.Z0 + 0.35f);           // the cuff in its case
            AnnexChair(r, mx, r.Z0 + 1.15f, 0f);
            AnnexChair(r, mx, r.Z0 + 2.6f, 180f);
            r.PanelSide("poster_health", xCl1 - T - 0.01f, r.Z0 + 2.9f, zCl - 0.2f, 1.2f, 2.1f, false);
            r.Anchor(p.Id + "_clinic", mx, r.Z0 + 1.15f, 0);                    // May on her chair, turned to the patient
            r.Anchor(p.Id + "_clinic_patient", mx, r.Z0 + 2.6f, 180);         // on the patient's chair, the door behind
            // The stair to the shut offices upstairs: a dog-leg, the first flight back from the corridor, a half
            // landing, the second flight forward; it stops a riser short of the floor above, where its well will be.
            float s0 = xCl1 + T, s1 = s0 + 1.3f, s3 = r.X1, s2 = s3 - 1.3f, zl = r.Z0 + 1.3f;
            int n = 0;
            for (float z = zCl - 0.15f; z - Run >= zl - 0.01f; z -= Run, n++)
                r.Box("wood", s0, 0, z - Run, s1, (n + 1) * Rise, z);
            float land = (n + 1) * Rise;
            r.Box("wood", s0, 0, r.Z0, s3, land, zl);
            for (float z = zl; z + Run <= zCl + 0.01f; z += Run)
            {
                n++;
                if ((n + 2) * Rise > r.Ceil) break;
                r.Box("wood", s2, 0, z, s3, (n + 1) * Rise, z + Run);
            }
            r.Box("partition", s1, 0, zl, s2, land + 0.9f, zCl - 0.15f);
            // Where the second flight goes up, the well through the ceiling: dark above, a plaster edge round it.
            float wz0 = r.Z0 + 0.05f;
            // The well is the whole stair hall: dark up into the shut floor, with a plaster edge on the corridor side.
            r.QuadFacing("plain_dark", new Vector3(s0, r.Ceil - 0.01f, wz0), new Vector3(s3, r.Ceil - 0.01f, wz0), new Vector3(s3, r.Ceil - 0.01f, zCl - 0.1f), new Vector3(s0, r.Ceil - 0.01f, zCl - 0.1f), Vector3.down);
            r.Box("partition", s0, r.Ceil - 0.3f, zCl - 0.1f, s3, r.Ceil, zCl + T);
            // Shut upstairs: the stair hall closed off from the corridor by a partition and a locked door, a hasp and
            // padlock on it and the county's notice; the stair is behind it.
            r.Box("partition", s0, 0, zCl - T, s3, r.Ceil, zCl + T);
            float sd = (s0 + s1) * 0.5f;
            r.PanelFront("door_flat", sd - 0.46f, sd + 0.46f, 0.01f, 2.05f, zCl + T + 0.004f);
            r.Box("trim_dark", sd - 0.52f, 0, zCl + T, sd - 0.46f, 2.11f, zCl + T + 0.03f);
            r.Box("trim_dark", sd + 0.46f, 0, zCl + T, sd + 0.52f, 2.11f, zCl + T + 0.03f);
            r.Box("trim_dark", sd - 0.52f, 2.05f, zCl + T, sd + 0.52f, 2.11f, zCl + T + 0.03f);
            r.Box("metal_dark", sd + 0.3f, 1.0f, zCl + T, sd + 0.52f, 1.06f, zCl + T + 0.03f);
            r.Box("metal", sd + 0.36f, 0.9f, zCl + T + 0.02f, sd + 0.42f, 1.0f, zCl + T + 0.05f);
            r.Box("paint_white", sd - 0.15f, 1.35f, zCl + T + 0.004f, sd + 0.15f, 1.75f, zCl + T + 0.01f);
            r.Beam("metal_dark", new Vector3(s1 - 0.03f, 0.9f, zCl - 0.15f), new Vector3(s1 - 0.03f, land + 0.9f, zl), 0.04f);
            // The corridor: chairs along the board room's wall for the clinic, a fire extinguisher at the end.
            r.Prop("waiting_chairs", (hx1 + cd0) * 0.5f + 0.6f, zBr - 0.31f, 180);
            r.Box("paint_red_faded", r.X1 - 0.18f, 0.9f, zBr - 0.6f, r.X1 - 0.02f, 1.45f, zBr - 0.45f);
            // The board room: the board's table across the far end under the county seal, stacking chairs in rows.
            r.Box("wood", r.X1 - 1.6f, 0.72f, zBr + 0.9f, r.X1 - 0.8f, 0.77f, r.Z1 - 1.2f);
            foreach (float z in new[] { zBr + 1.0f, r.Z1 - 1.3f })
                foreach (float x in new[] { r.X1 - 1.55f, r.X1 - 0.85f })
                    r.Box("metal_dark", x - 0.03f, 0, z - 0.03f, x + 0.03f, 0.72f, z + 0.03f);
            r.PanelSide("poster_notice", r.X1 - 0.02f, (zBr + r.Z1) * 0.5f - 0.5f, (zBr + r.Z1) * 0.5f + 0.5f, 1.3f, 2.3f, false);
            r.Beam("metal", new Vector3(r.X1 - 0.3f, 0, r.Z1 - 0.5f), new Vector3(r.X1 - 0.3f, 2.4f, r.Z1 - 0.5f), 0.04f);
            r.Box("paint_white", r.X1 - 0.29f, 1.6f, r.Z1 - 0.5f, r.X1 - 0.27f, 2.35f, r.Z1 + 0.0f - 0.02f);
            r.Box("paint_red_faded", r.X1 - 0.295f, 1.6f, r.Z1 - 0.5f, r.X1 - 0.29f, 2.35f, r.Z1 - 0.3f);
            float bm = (zBr + r.Z1) * 0.5f;
            // The board's side: five chairs behind the table facing the room, name cards, a gavel block.
            for (int k = 0; k < 5; k++)
            {
                float z = zBr + 1.2f + k * ((r.Z1 - 1.5f) - (zBr + 1.2f)) / 4f;
                AnnexChair(r, r.X1 - 0.45f, z, false);
                r.Box("paint_white", r.X1 - 1.62f, 0.77f, z - 0.1f, r.X1 - 1.58f, 0.85f, z + 0.1f);
            }
            r.Box("wood", r.X1 - 1.3f, 0.77f, bm - 0.08f, r.X1 - 1.15f, 0.8f, bm + 0.08f);
            // Stacking chairs in two rows with an aisle down the middle; the public's lectern for comment off to one
            // side in front of them, so it hides no one at the table.
            foreach (float x in new[] { hx1 + 1.5f, hx1 + 2.35f })
                for (float z = zBr + 0.7f; z < r.Z1 - 0.6f; z += 0.55f)
                    if (Mathf.Abs(z - bm) > 0.6f) AnnexChair(r, x, z, true);
            float lz0 = bm - 1.15f, lx0 = hx1 + 3.75f;
            r.Box("wood", lx0, 0, lz0 - 0.2f, lx0 + 0.36f, 1.1f, lz0 + 0.2f);
            r.Box("wood", lx0 - 0.04f, 1.1f, lz0 - 0.25f, lx0 + 0.4f, 1.14f, lz0 + 0.25f);
            r.Anchor(p.Id + "_board", hx1 + 3.25f, lz0, 90);                    // at the lectern, speaking to the board
            r.Anchor(p.Id + "_vault", vd + vw * 0.5f + 0.3f, zB + 1.5f, 185);   // in front of the vault, looking in at the deed books
            WindowSills(r);
            foreach (var w in FrontGlass(r)) Radiator(r, w.x + 0.1f, w.y - 0.1f, r.Z1, -1f);
            // Plaster on the inside of the front wall, round the windows and the street door: the stone is outside only.
            var fholes = new List<Vector4>();
            foreach (var w in FrontGlass(r)) fholes.Add(new Vector4(w.x, w.y, FrontSill(r), w.z));
            fholes.Add(new Vector4(hc - DoorWidth * 0.5f - 0.1f, hc + DoorWidth * 0.5f + 0.1f, 0f, 2.6f));
            AroundHoles(r.X0, r.X1, 0, r.Ceil, fholes, (a0, a1, b0, b1) => r.PanelBack("wall_green", a0, a1, b0, b1, r.Z1 - 0.012f, (a1 - a0) / 2f, (b1 - b0) / 2f));

            // ---- Lights: troffers in the tile ceiling, one dead in the office, one ticking in the hall ----
            foreach (float z in new[] { r.Z0 + 1.8f, (zB + zV) * 0.5f, zV - 0.9f }) Troffer(r, hc, z, r.Ceil, true, false, true);
            foreach (float x in new[] { (r.X0 + cx0) * 0.5f - 1.2f, (r.X0 + cx0) * 0.5f + 1.2f })
                foreach (float z in new[] { zG1 + 0.6f, r.Z1 - 2.0f })
                    Troffer(r, x, z, r.Ceil, !(x < (r.X0 + cx0) * 0.5f && z > zG1 + 1f), false, true);
            Troffer(r, (xDep0 + hx0) * 0.5f, r.Z0 + 1.9f, r.Ceil, true, true, true);
            Troffer(r, (hx1 + xCl1) * 0.5f, r.Z0 + 2.0f, r.Ceil, true, true, true);
            Troffer(r, (hx1 + r.X1) * 0.5f, (zCl + zBr) * 0.5f, r.Ceil, true, true, true);
            Troffer(r, (s0 + s3) * 0.5f, r.Z0 + 2.5f, r.Ceil, false, true, true);
            foreach (float x in new[] { hx1 + 1.6f, r.X1 - 1.6f })
                foreach (float z in new[] { zBr + 1.6f, r.Z1 - 1.6f })
                    Troffer(r, x, z, r.Ceil, true, false, true);
        }

        /// <summary>A steel stacking chair with a moulded seat and back, facing +x (or -x).</summary>
        static void AnnexChair(Room r, float x, float z, bool facingPlusX) { AnnexChair(r, x, z, facingPlusX ? 90f : 270f); }

        /// <summary>The same chair facing any of the four ways: yaw 0 faces +z, 90 faces +x.</summary>
        static void AnnexChair(Room r, float x, float z, float yaw) { r.Loose(() => AnnexChairPiece(r, x, z, yaw)); }

        static void AnnexChairPiece(Room r, float x, float z, float yaw)
        {
            float fx = Mathf.Round(Mathf.Sin(yaw * Mathf.Deg2Rad)), fz = Mathf.Round(Mathf.Cos(yaw * Mathf.Deg2Rad));
            float bx = x - fx * 0.2f, bz = z - fz * 0.2f;
            float hx = fx != 0f ? 0.02f : 0.2f, hz = fz != 0f ? 0.02f : 0.2f;
            r.Box("upholstery", x - 0.21f, 0.43f, z - 0.21f, x + 0.21f, 0.47f, z + 0.21f);
            r.Box("upholstery", bx - hx, 0.5f, bz - hz, bx + hx, 0.85f, bz + hz);
            foreach (float lx in new[] { x - 0.18f, x + 0.18f })
                foreach (float lz in new[] { z - 0.18f, z + 0.18f })
                    r.Box("metal", lx - 0.012f, 0, lz - 0.012f, lx + 0.012f, 0.43f, lz + 0.012f);
            float sx = fx != 0f ? 0.012f : 0.19f, sz = fz != 0f ? 0.012f : 0.19f;
            r.Box("metal", bx - sx, 0.47f, bz - sz, bx + sx, 0.52f, bz + sz);
        }

        /// <summary>
        /// A steel office desk of the sixties, drawn in code: a laminate top on two drawer pedestals with a modesty
        /// panel, and a computer at one end (crtSide +1 on the sitter's right, -1 on the left) with a closed back.
        /// yaw is the way the sitter faces (0 is +z, 90 is +x); the sitter is on the near side.
        /// </summary>
        static void AnnexDesk(Room r, float x, float z, float yaw, float crtSide, bool loose)
        {
            if (loose) r.Loose(() => AnnexDeskPiece(r, x, z, yaw, crtSide));
            else AnnexDeskPiece(r, x, z, yaw, crtSide);
        }

        static void AnnexDeskPiece(Room r, float x, float z, float yaw, float crtSide)
        {
            float fx = Mathf.Round(Mathf.Sin(yaw * Mathf.Deg2Rad)), fz = Mathf.Round(Mathf.Cos(yaw * Mathf.Deg2Rad));
            float sx = fz, sz = -fx;         // the sitter's right
            // A box given along the desk (a, to the sitter's right) and across it (b, away from the sitter).
            System.Action<string, float, float, float, float, float, float> box = (mat, a0, y0, b0, a1, y1, b1) =>
            {
                float xa = x + sx * a0 + fx * b0, xb = x + sx * a1 + fx * b1, za = z + sz * a0 + fz * b0, zb = z + sz * a1 + fz * b1;
                r.Box(mat, Mathf.Min(xa, xb), y0, Mathf.Min(za, zb), Mathf.Max(xa, xb), y1, Mathf.Max(za, zb));
            };
            box("counter_top", -0.75f, 0.72f, -0.375f, 0.75f, 0.75f, 0.375f);
            box("metal", -0.73f, 0.03f, -0.35f, -0.33f, 0.72f, 0.33f);
            box("metal", 0.33f, 0.03f, -0.35f, 0.73f, 0.72f, 0.33f);
            box("metal", -0.73f, 0.25f, 0.33f, 0.73f, 0.72f, 0.35f);
            for (int k = 0; k < 3; k++)
                foreach (float c in new[] { -0.53f, 0.53f })
                    box("metal_dark", c - 0.06f, 0.2f + k * 0.2f, -0.36f, c + 0.06f, 0.22f + k * 0.2f, -0.35f);      // drawer pulls
            float m = crtSide * 0.45f;
            box("bus_wall", m - 0.2f, 0.75f, 0.0f, m + 0.2f, 1.12f, 0.36f);
            box("glass_screen", m - 0.16f, 0.82f, -0.01f, m + 0.16f, 1.08f, 0.0f);
            box("bus_wall", m - 0.2f, 0.75f, -0.3f, m + 0.2f, 0.775f, -0.14f);                                    // the keyboard
        }

        /// <summary>A tall counter stool: a weighted foot, a chrome stem with a foot ring, a padded round seat.</summary>
        static void Stool(Room r, float x, float z, float seat) { r.Loose(() => StoolPiece(r, x, z, seat)); }

        static void StoolPiece(Room r, float x, float z, float seat)
        {
            r.Prism("metal_dark", new Vector3(x, 0, z), 0.2f, 0.03f, 8);
            r.Pipe("metal", new Vector3(x, 0.03f, z), new Vector3(x, seat - 0.05f, z), 0.025f, 6);
            r.Prism("metal", new Vector3(x, 0.3f, z), 0.16f, 0.02f, 10);
            r.Prism("upholstery", new Vector3(x, seat - 0.05f, z), 0.18f, 0.05f, 10);
        }

        // ---- Sunny's Corner Market ----

        static void Bodega(Room r)
        {
            // A 1920s corner grocery under a flat, on the usual plan: the stair to the flat in its own hall down one
            // side with its own street door; the shop the rest of the width; a stockroom across the back, with the
            // drinks coolers standing against its partition; the counter by the door, down the side wall.
            var p = r.P;
            r.OwnLights = true;
            bool flat = p.Doors.Count > 1;
            if (flat && p.Doors[1] > p.Doors[0]) r.Flip = true;       // designed with the stair hall on the low-x side
            float dx = r.X(r.Door);
            float xs = flat ? r.X(p.Doors[1]) + 0.9f : r.X0;          // the stair hall's wall
            float zS = r.Z0 + 2.4f;                                   // the stockroom's partition
            const float T = 0.06f;

            // ---- The stair hall's wall, and the Gills' own door through it to their stair ----
            if (flat)
            {
                r.Box("partition", xs - T, 0, r.Z0, xs + T, r.Ceil, r.Z1);
                r.Box("trim_dark", xs + T, 0, zS, xs + T + 0.02f, 0.1f, r.Z1);
                float pd = r.Z1 - 0.95f;      // at the foot of their stair, by the street, clear of the gondolas
                r.PanelSide("door_flat", xs + T + 0.004f, pd - 0.43f, pd + 0.43f, 0.01f, 2.05f, true);
                r.Box("trim_dark", xs + T, 0, pd - 0.49f, xs + T + 0.03f, 2.11f, pd - 0.43f);
                r.Box("trim_dark", xs + T, 0, pd + 0.43f, xs + T + 0.03f, 2.11f, pd + 0.49f);
                r.Box("trim_dark", xs + T, 2.05f, pd - 0.49f, xs + T + 0.03f, 2.11f, pd + 0.49f);
                r.Box("metal", xs + T, 0.98f, pd + 0.3f, xs + T + 0.06f, 1.02f, pd + 0.36f);
                r.Box("paint_white", xs + T + 0.004f, 1.5f, pd - 0.15f, xs + T + 0.012f, 1.62f, pd + 0.15f);       // PRIVATE
                r.PanelSide("poster_notice", xs + T + 0.01f, zS + 0.5f, zS + 1.6f, 1.15f, 2.05f, true);
                r.Box("wood", xs + T, 0.86f, zS + 1.9f, xs + T + 0.03f, 0.92f, r.Z1 - 1.6f);                         // the old dado rail
            }

            // ---- The stockroom across the back: a cased opening at the stair end, the coolers against the rest ----
            float od0 = xs + 0.35f, od1 = od0 + 1.9f;
            r.Box("partition", xs, 0, zS - T, od0, r.Ceil, zS + T);
            r.Box("partition", od1, 0, zS - T, r.X1, r.Ceil, zS + T);
            r.Box("partition", od0, 2.3f, zS - T, od1, r.Ceil, zS + T);
            r.Box("trim_dark", od0 - 0.06f, 0, zS - T - 0.02f, od0, 2.36f, zS + T + 0.02f);
            r.Box("trim_dark", od1, 0, zS - T - 0.02f, od1 + 0.06f, 2.36f, zS + T + 0.02f);
            r.Box("trim_dark", od0 - 0.06f, 2.3f, zS - T - 0.02f, od1 + 0.06f, 2.36f, zS + T + 0.02f);
            r.Box("paint_white", od0 + 0.5f, 2.42f, zS + T, od1 - 0.5f, 2.6f, zS + T + 0.012f);
            r.HangDoor((od0 + od1) * 0.5f, zS, 0, od1 - od0 - 0.02f, 2.28f);                                   // the stockroom's swing doors                 // EMPLOYEES ONLY
            r.QuadFacing("concrete_floor", new Vector3(xs, 0.007f, r.Z0), new Vector3(xs, 0.007f, zS), new Vector3(r.X1, 0.007f, zS), new Vector3(r.X1, 0.007f, r.Z0), Vector3.up);
            // The coolers, a row of glass doors with a boxed soffit over them carrying their lights and pipes.
            float c0 = od1 + 0.5f, c1 = r.X1 - 0.15f;
            int coolers = Mathf.Max(1, Mathf.FloorToInt((c1 - c0) / 1.32f));
            float cw = (c1 - c0) / coolers;
            for (int i = 1; i < coolers; i++) r.Prop("cooler", c0 + cw * (i + 0.5f), zS + T + 0.4f, 0);
            // The dairy case, the old one nearest the stockroom: white enamel, open-fronted, milk in rows, its
            // compressor grille along the bottom. It clicks.
            float m0 = c0 + 0.04f, m1 = c0 + cw - 0.04f, mz = zS + T;
            r.Box("paint_white", m0, 0, mz, m1, 1.95f, mz + 0.12f);
            r.Box("paint_white", m0, 0, mz, m0 + 0.05f, 1.95f, mz + 0.72f);
            r.Box("paint_white", m1 - 0.05f, 0, mz, m1, 1.95f, mz + 0.72f);
            r.Box("paint_white", m0, 1.75f, mz, m1, 1.95f, mz + 0.76f);
            r.Box("paint_white", m0, 0, mz, m1, 0.42f, mz + 0.76f);
            r.Box("metal_dark", m0 + 0.1f, 0.08f, mz + 0.76f, m1 - 0.1f, 0.3f, mz + 0.765f);
            r.Box("sign_red", m0 + 0.05f, 1.8f, mz + 0.76f, m1 - 0.05f, 1.92f, mz + 0.765f);
            for (int k = 0; k < 3; k++)
            {
                float y = 0.42f + k * 0.44f;
                r.Box("metal", m0 + 0.05f, y, mz + 0.12f, m1 - 0.05f, y + 0.02f, mz + 0.66f);
                for (float x = m0 + 0.1f; x + 0.1f < m1 - 0.08f; x += 0.125f)
                    r.Box(k == 1 && x > (m0 + m1) * 0.5f ? "sign_orange" : "sign_white", x, y + 0.02f, mz + 0.3f, x + 0.095f, y + (k == 2 ? 0.2f : 0.26f), mz + 0.62f);
            }
            r.Light("lamp", (m0 + m1) * 0.5f, 1.6f, mz + 0.6f);
            r.Box("partition", c0 - 0.05f, 2.0f, zS + T, c1 + 0.05f, r.Ceil, zS + 0.85f);
            r.Box("trim_dark", c0 - 0.05f, 2.0f, zS + 0.85f, c1 + 0.05f, 2.06f, zS + 0.87f);
            r.Box("light", c0 + cw + 0.1f, 1.96f, zS + 0.78f, c1 - 0.1f, 1.995f, zS + 0.83f);                      // the tube under the soffit's lip
            r.Light("lamp", (c0 + c1) * 0.5f, 1.7f, zS + 1.0f);
            r.Anchor(p.Id + "_coolers", (c0 + c1) * 0.5f - 0.6f, zS + 1.75f, 180);
            // In the stockroom: steel shelving down the back wall, cases on the floor, a mop sink, a bare bulb.
            WallShelfBack(r, "shelf_grocery", od1 + 0.3f, r.X1 - 1.6f, 2.0f);
            r.Prop("crates", r.X1 - 0.8f, r.Z0 + 0.7f, 0);
            r.Prop("crates", r.X1 - 0.75f, zS - 0.7f, 8);
            r.Box("concrete", xs + T, 0, r.Z0 + 0.03f, xs + 0.75f, 0.3f, r.Z0 + 0.7f);                                // the mop sink
            r.Box("metal", xs + 0.15f, 0.3f, r.Z0 + 0.05f, xs + 0.19f, 1.1f, r.Z0 + 0.09f);
            r.Box("metal", xs + 0.15f, 1.06f, r.Z0 + 0.05f, xs + 0.19f, 1.1f, r.Z0 + 0.3f);
            r.Box("metal_dark", xs + 1.2f, r.Ceil - 0.5f, r.Z0 + 1.2f, xs + 1.22f, r.Ceil, r.Z0 + 1.22f);
            r.Box("light", xs + 1.15f, r.Ceil - 0.6f, r.Z0 + 1.15f, xs + 1.27f, r.Ceil - 0.5f, r.Z0 + 1.27f);
            r.Light("pendant", xs + 1.21f, r.Ceil - 0.65f, r.Z0 + 1.21f);
            r.Anchor(p.Id + "_stock", od0 + 0.95f, r.Z0 + 1.25f, 90);

            // ---- The counter: down the side wall by the door, a return at its back end ----
            float ka = r.X1 - 2.6f, kb = r.X1 - 2.0f, kz0 = r.Z1 - 4.1f, kz1 = r.Z1 - 1.5f;
            r.Anchors.RemoveAll(a => a.Name == p.Id + "_inside");
            r.Anchor(p.Id + "_inside", dx, r.Z1 - 1.3f, 125);                           // just inside the door, turned to the counter
            Counter(r, ka, kz0, kb, kz1, "panelling");
            Counter(r, ka, kz0 - 0.6f, r.X1, kz0, "panelling");
            r.Box("trim_dark", ka - 0.02f, 0, kz0 - 0.6f, ka, 0.1f, kz1);
            // The back counter under the cigarettes: a cabinet along the wall, the rack over it.
            r.Box("panelling", r.X1 - 0.42f, 0, kz0 + 0.02f, r.X1, 0.9f, kz1 - 0.3f);
            r.Box("counter_top", r.X1 - 0.44f, 0.9f, kz0 + 0.02f, r.X1, 0.93f, kz1 - 0.3f);
            r.Box("trim_dark", r.X1 - 0.3f, 1.2f, kz0 + 0.2f, r.X1, 2.35f, kz1 - 0.5f);
            string[] brands = { "sign_red", "sign_white", "sign_green", "sign_orange", "sign_white", "plain_dark" };
            int row = 0;
            foreach (float sy in new[] { 1.24f, 1.5f, 1.76f, 2.02f })
            {
                r.Box("metal", r.X1 - 0.38f, sy, kz0 + 0.2f, r.X1 - 0.3f, sy + 0.025f, kz1 - 0.5f);                      // the rack's rails
                int n = 0;
                for (float z = kz0 + 0.24f; z + 0.26f < kz1 - 0.52f; z += 0.29f, n++)
                    r.Box(brands[(n + row * 2) % brands.Length], r.X1 - 0.36f, sy + 0.025f, z, r.X1 - 0.3f, sy + 0.2f, z + 0.26f);      // cartons face out, a brand to a slot
                row++;
            }
            r.Box("trim_dark", r.X1 - 0.4f, 2.3f, kz0 + 0.2f, r.X1, 2.36f, kz1 - 0.5f);
            // On the counter: the till, the lottery terminal at the door end, the coffee on the return.
            float km = kz0 + 1.15f;                                                     // where Sunny and a customer face each other, the till to one side
            r.Prop("register", (ka + kb) * 0.5f, km + 0.65f, 90, 1.05f);
            r.Box("plain_dark", ka + 0.08f, 1.05f, kz1 - 0.55f, kb - 0.08f, 1.4f, kz1 - 0.12f);
            r.Box("sign_orange", ka + 0.075f, 1.12f, kz1 - 0.5f, ka + 0.08f, 1.36f, kz1 - 0.17f);
            r.Prop("coffee_machine", r.X1 - 0.6f, kz0 - 0.3f, 180, 1.05f);
            // The sweets down its front, where a child's eye is.
            r.Box("trim_dark", ka - 0.22f, 0.1f, kz0 + 0.9f, ka, 0.8f, kz1 - 0.2f);
            r.PanelSide("shelf_grocery", ka - 0.225f, kz0 + 0.9f, kz1 - 0.2f, 0.12f, 0.8f, false);
            r.Anchor(p.Id, r.X1 - 1.5f, km, 270);                                      // Sunny behind it
            r.Anchor(p.Id + "_counter", ka - 0.95f, km, 90);
            // The end of the counter: a stool on the shop side for whoever is doing homework, one behind for Priya.
            Stool(r, ka - 0.5f, kz0 + 0.3f, 0.72f);
            r.Anchor(p.Id + "_homework", ka - 0.5f, kz0 + 0.3f, 90);
            Stool(r, r.X1 - 1.5f, kz0 + 0.3f, 0.72f);
            r.Anchor(p.Id + "_priya", r.X1 - 1.5f, kz0 + 0.3f, 270);

            // ---- The floor: two low gondolas across the shop on the stair side, the way from the door straight
            // back to the coolers left clear. Aisles of 1.6 m: the walking agent is 1 m across. ----
            float f0 = xs + 1.9f, f1 = Mathf.Min(dx - 0.8f, ka - 2.6f);
            foreach (float gz in new[] { zS + 2.83f, zS + 5.09f })
            {
                r.Box("metal_dark", f0, 0, gz - 0.33f, f1, 0.12f, gz + 0.33f);
                r.Box("metal", f0, 0.12f, gz - 0.03f, f1, 1.4f, gz + 0.03f);
                r.PanelFront("shelf_grocery", f0 + 0.03f, f1 - 0.03f, 0.12f, 1.4f, gz + 0.3f);
                r.PanelBack("shelf_grocery", f0 + 0.03f, f1 - 0.03f, 0.12f, 1.4f, gz - 0.3f);
                foreach (float sy in new[] { 0.42f, 0.74f, 1.06f })
                {
                    r.Box("metal", f0 + 0.03f, sy - 0.02f, gz - 0.31f, f1 - 0.03f, sy, gz - 0.03f);
                    r.Box("metal", f0 + 0.03f, sy - 0.02f, gz + 0.03f, f1 - 0.03f, sy, gz + 0.31f);
                }
                r.Box("paint_white", f0 - 0.02f, 0.12f, gz - 0.33f, f0, 1.42f, gz + 0.33f);
                r.Box("paint_white", f1, 0.12f, gz - 0.33f, f1 + 0.02f, 1.42f, gz + 0.33f);
                r.Box("sign_red", f1 + 0.02f, 1.3f, gz - 0.33f, f1 + 0.025f, 1.4f, gz + 0.33f);                    // the price strip on the end by the main aisle
            }
            // By the front: the ice cream chest under the window, the cash machine by the door, papers by the Gills' door.
            // The ice cream chest against the stair wall between the gondolas; the papers under the front window.
            float iz = zS + 3.96f, ix = xs + T + 0.34f;
            r.Box("paint_white", ix - 0.32f, 0, iz - 0.7f, ix + 0.32f, 0.82f, iz + 0.7f);
            r.Box("metal", ix - 0.34f, 0.82f, iz - 0.72f, ix + 0.34f, 0.86f, iz + 0.72f);
            r.Box("glass_pane", ix - 0.27f, 0.86f, iz - 0.64f, ix + 0.27f, 0.87f, iz + 0.64f);
            r.Prop("atm", dx - 1.2f, r.Z1 - 0.4f, 180);
            r.Prop("magazine_rack", Mathf.Max(xs + 2.2f, dx - 2.9f), r.Z1 - 0.32f, 180);

            // ---- Built in: sills and the radiator under the windows, the old tin ceiling, strip lights hung from it ----
            WindowSills(r);
            // Plaster on the inside of the front wall, round the windows and the shop door.
            var fholes = new List<Vector4>();
            float ftop = DoorHeight + 0.1f;
            foreach (var w in FrontGlass(r)) if (w.x > xs) { fholes.Add(new Vector4(w.x, w.y, FrontSill(r), w.z)); ftop = Mathf.Max(ftop, w.z); }
            fholes.Add(new Vector4(dx - DoorWidth * 0.5f - 0.1f, dx + DoorWidth * 0.5f + 0.1f, 0f, ftop));       // the door and any light over it
            foreach (var lite in DoorLites)                                                                     // the side lights by the door
                fholes.Add(new Vector4(Mathf.Min(r.X(lite.x), r.X(lite.y)), Mathf.Max(r.X(lite.x), r.X(lite.y)), lite.z, lite.w));
            AroundHoles(xs + T, r.X1, 0, r.Ceil, fholes, (a0, a1, b0, b1) => r.PanelBack("wall_inside", a0, a1, b0, b1, r.Z1 - 0.012f, (a1 - a0) / 2f, (b1 - b0) / 2f));
            foreach (var w in FrontGlass(r)) if (w.x > xs) Radiator(r, w.x + 0.2f, Mathf.Min(w.y - 0.2f, w.x + 1.2f), r.Z1, -1f);
            float la = (f0 + f1) * 0.5f, lb = (f1 + ka) * 0.5f, ly = r.Ceil - 0.45f;
            // One over the counter, so the till and whoever is at it are lit.
            ShopStrip(r, (ka + kb) * 0.5f + 0.5f, km, ly, 1);                    // one of its two tubes is out: the light at the counter is poor
            // The roller shutter over the shop door, outside: its box, its guides, the last slats showing.
            float so = r.Z1 + Wall, sw = DoorWidth * 0.5f + 0.12f;
            r.Box("metal_dark", dx - sw - 0.05f, ftop, so, dx + sw + 0.05f, ftop + 0.28f, so + 0.2f);
            r.Box("corrugated_grey", dx - sw, ftop - 0.14f, so + 0.02f, dx + sw, ftop, so + 0.05f);
            r.Box("metal", dx - sw - 0.04f, 0, so, dx - sw, ftop, so + 0.06f);
            r.Box("metal", dx + sw, 0, so, dx + sw + 0.04f, ftop, so + 0.06f);
            foreach (float x in new[] { la, lb })
                foreach (float z in new[] { zS + 2.6f, r.Z1 - 2.0f })
                {
                    bool dead = x < lb - 0.1f && z < zS + 3f;
                    ShopStrip(r, x, z, ly, dead ? 0 : 2);
                }
        }

        /// <summary>
        /// A twin-tube fluorescent batten of the eighties hung on two rods below an old ceiling: a white steel
        /// channel 1.25 m long with two bare tubes under it. lit is how many tubes burn (0, 1 or 2).
        /// </summary>
        static void ShopStrip(Room r, float x, float z, float y, int lit)
        {
            r.Box("paint_white", x - 0.09f, y, z - 0.63f, x + 0.09f, y + 0.06f, z + 0.63f);
            r.Box("paint_white", x - 0.1f, y - 0.03f, z - 0.63f, x + 0.1f, y, z - 0.6f);
            r.Box("paint_white", x - 0.1f, y - 0.03f, z + 0.6f, x + 0.1f, y, z + 0.63f);
            for (int k = 0; k < 2; k++)
            {
                float tx = x + (k == 0 ? -0.045f : 0.045f);
                r.Box(k < lit ? "light" : "metal", tx - 0.016f, y - 0.034f, z - 0.6f, tx + 0.016f, y - 0.002f, z + 0.6f);
            }
            foreach (float hz in new[] { z - 0.45f, z + 0.45f }) r.Box("metal_dark", x - 0.008f, y + 0.06f, hz - 0.008f, x + 0.008f, r.Ceil, hz + 0.008f);
            if (lit > 0) r.Light("pendant", x, y - 0.1f, z);
        }

        // ---- Dale's Auto and Parts ----

        /// <summary>
        /// The garage's plan, in building x, shared by its front and its inside: which side of the street door the
        /// office is on (+1 toward +x), the block wall between shop and office (on the bay line at the door bay's
        /// shop edge), and the centres of the two roll-door bays, the outer one first.
        /// </summary>
        public static void GaragePlan(BuildingPlan p, out float side, out float part, out float lift1, out float lift2)
        {
            float hw = p.Width * 0.5f;
            int bays = Mathf.Max(2, Mathf.RoundToInt(p.Width / 3.4f));
            float bw = p.Width / bays, door = p.Doors.Count > 0 ? p.Doors[0] : 0f;
            int db = Mathf.Clamp(Mathf.FloorToInt((door + hw) / bw), 0, bays - 1);
            side = bays - 1 - db <= db ? 1f : -1f;                      // the office takes the shorter end, the shop the longer
            part = side > 0 ? -hw + db * bw : -hw + (db + 1) * bw;
            lift1 = side > 0 ? -hw + bw * 0.5f : hw - bw * 0.5f;
            lift2 = lift1 + side * bw;
        }

        static void GarageRoom(Room r)
        {
            // A block service garage of about 1955, on the usual plan: an office with plate glass at one end of the
            // front, the shop with its overhead doors the rest of it, the parts room behind the office. The shop was
            // 9 m deep as built; the back 6.4 m was added in the seventies, and a steel beam on piers stands where
            // the old back wall came out. Designed with the office on the high-x side.
            var p = r.P;
            r.OwnLights = true;
            float gside, gpart, g1, g2;
            GaragePlan(p, out gside, out gpart, out g1, out g2);
            if (gside < 0) r.Flip = true;
            float px = r.X(gpart), L1 = r.X(g1), L2 = r.X(g2), dx = r.X(r.Door);
            int bays = Mathf.Max(2, Mathf.RoundToInt(p.Width / 3.4f));
            float bw = p.Width / bays;
            const float T = 0.14f, low = 2.9f, head = 2.3f;
            float sx1 = px - T;                                       // the shop's side of the wall between
            float zO = r.Z1 - 5.2f;                                   // the back wall of the office
            float zP = r.Z0 + 3.7f;                                   // the front wall of Dale's room and the toilet
            float zA = r.Z0 + 6.4f;                                   // where the 1955 back wall stood

            // ---- The wall between shop and office: block to the roof, a cased opening to the office (the door is
            // long gone, its hinges are not), a second into the parts room, and the toilet's door at the back ----
            float a0 = r.Z0 + 7.7f, a1 = r.Z0 + 9.5f, b0 = r.Z1 - 5.0f, b1 = r.Z1 - 3.2f;
            r.Box("block_inside", sx1, 0, r.Z0, px, r.Ceil, a0);
            r.Box("block_inside", sx1, 0, a1, px, r.Ceil, b0);
            r.Box("block_inside", sx1, 0, b1, px, r.Ceil, r.Z1);
            foreach (var o in new[] { new Vector2(a0, a1), new Vector2(b0, b1) })
            {
                r.Box("block_inside", sx1, head, o.x, px, r.Ceil, o.y);
                r.Box("metal_dark", sx1 - 0.03f, 0, o.x - 0.06f, px + 0.03f, head + 0.06f, o.x);          // a steel frame
                r.Box("metal_dark", sx1 - 0.03f, 0, o.y, px + 0.03f, head + 0.06f, o.y + 0.06f);
                r.Box("metal_dark", sx1 - 0.03f, head, o.x - 0.06f, px + 0.03f, head + 0.06f, o.y + 0.06f);
            }
            foreach (float hg in new[] { 0.35f, 1.15f, 1.95f }) r.Box("metal", sx1 - 0.05f, hg, b0 - 0.02f, sx1 - 0.03f, hg + 0.12f, b0 + 0.03f);    // the hinges of a pair of doors, both gone
            foreach (float hk in new[] { 0.35f, 1.15f, 1.95f }) r.Box("metal", sx1 - 0.05f, hk, b1 - 0.03f, sx1 - 0.03f, hk + 0.12f, b1 + 0.02f);
            float tz = r.Z0 + 1.9f;
            r.PanelSide("door_flat", sx1 - 0.006f, tz - 0.43f, tz + 0.43f, 0.01f, 2.05f, false);
            r.Box("metal_dark", sx1 - 0.03f, 0, tz - 0.49f, sx1, 2.11f, tz - 0.43f);
            r.Box("metal_dark", sx1 - 0.03f, 0, tz + 0.43f, sx1, 2.11f, tz + 0.49f);
            r.Box("metal_dark", sx1 - 0.03f, 2.05f, tz - 0.49f, sx1, 2.11f, tz + 0.49f);
            r.Box("paint_white", sx1 - 0.012f, 1.55f, tz - 0.14f, sx1 - 0.006f, 1.66f, tz + 0.14f);     // MEN
            r.Box("metal", sx1 - 0.07f, 0.98f, tz + 0.3f, sx1 - 0.006f, 1.02f, tz + 0.36f);

            // ---- The office side: the back wall of the office, the wall of Dale's room, the toilet's wall, and a
            // low tile ceiling over all of it ----
            float o0 = r.X1 - 4.2f, o1 = r.X1 - 2.3f;                 // office to parts room, behind the counter
            r.Box("block_inside", px, 0, zO - 0.12f, o0, low, zO);
            r.Box("block_inside", o1, 0, zO - 0.12f, r.X1, low, zO);
            r.Box("block_inside", o0, head, zO - 0.12f, o1, low, zO);
            r.Box("trim_dark", o0 - 0.06f, 0, zO - 0.14f, o0, head + 0.06f, zO + 0.02f);
            r.Box("trim_dark", o1, 0, zO - 0.14f, o1 + 0.06f, head + 0.06f, zO + 0.02f);
            r.Box("trim_dark", o0 - 0.06f, head, zO - 0.14f, o1 + 0.06f, head + 0.06f, zO + 0.02f);
            float d0 = r.X1 - 2.5f, d1 = r.X1 - 0.7f;                 // parts room to Dale's room
            float tx = px + 3.4f;                                     // the toilet's wall
            r.Box("block_inside", px, 0, zP - 0.1f, d0, low, zP);
            r.Box("block_inside", d1, 0, zP - 0.1f, r.X1, low, zP);
            r.Box("block_inside", d0, head, zP - 0.1f, d1, low, zP);
            r.Box("trim_dark", d0 - 0.06f, 0, zP - 0.12f, d0, head + 0.06f, zP + 0.02f);
            r.Box("trim_dark", d1, 0, zP - 0.12f, d1 + 0.06f, head + 0.06f, zP + 0.02f);
            r.Box("trim_dark", d0 - 0.06f, head, zP - 0.12f, d1 + 0.06f, head + 0.06f, zP + 0.02f);
            // His door: one leaf of an old pair, open back into the room and never shut.
            r.Box("trim_dark", d1 - 0.045f, 0.01f, zP - 1.0f, d1, head - 0.03f, zP - 0.1f);
            r.PanelSide("door_flat", d1 - 0.05f, zP - 1.0f, zP - 0.1f, 0.01f, head - 0.03f, false);
            r.PanelSide("door_flat", d1 + 0.005f, zP - 1.0f, zP - 0.1f, 0.01f, head - 0.03f, true);
            r.Box("block_inside", tx - 0.1f, 0, r.Z0, tx, low, zP - 0.1f);
            r.Box("ceiling", px, low, r.Z0, r.X1, low + 0.08f, r.Z1);
            r.Box("block_inside", px, low + 0.08f, r.Z0, px + 0.02f, r.Ceil, r.Z1);

            // ---- The shop: its roof, the beam where the old back wall was, the newer slab behind it ----
            r.QuadFacing("corrugated_grey", new Vector3(r.X0, r.Ceil - 0.01f, r.Z0), new Vector3(sx1, r.Ceil - 0.01f, r.Z0),
                new Vector3(sx1, r.Ceil - 0.01f, r.Z1), new Vector3(r.X0, r.Ceil - 0.01f, r.Z1), Vector3.down);
            for (float jx = r.X0 + 1.1f; jx < sx1 - 0.4f; jx += 1.9f)
                r.Box("metal_dark", jx - 0.04f, r.Ceil - 0.28f, r.Z0, jx + 0.04f, r.Ceil - 0.02f, r.Z1);                              // bar joists, front to back, bearing on the beam
            r.Box("metal_dark", r.X0, r.Ceil - 0.5f, zA - 0.1f, sx1, r.Ceil - 0.02f, zA + 0.1f);
            r.Box("metal_dark", r.X0, r.Ceil - 0.52f, zA - 0.16f, sx1, r.Ceil - 0.48f, zA + 0.16f);
            r.Box("block_inside", r.X0, 0, zA - 0.3f, r.X0 + 0.4f, r.Ceil - 0.5f, zA + 0.3f);                 // what was left of the wall, as piers
            r.Box("block_inside", sx1 - 0.4f, 0, zA - 0.3f, sx1, r.Ceil - 0.5f, zA + 0.3f);
            float post = (L1 + L2) * 0.5f;
            r.Box("paint_yellow", post - 0.07f, 0, zA - 0.07f, post + 0.07f, 1.2f, zA + 0.07f);                // a pipe column between the bays
            r.Box("metal_dark", post - 0.07f, 1.2f, zA - 0.07f, post + 0.07f, r.Ceil - 0.5f, zA + 0.07f);
            r.QuadFacing("concrete_floor", new Vector3(r.X0, 0.006f, r.Z0), new Vector3(sx1, 0.006f, r.Z0), new Vector3(sx1, 0.006f, zA), new Vector3(r.X0, 0.006f, zA), Vector3.up);
            r.QuadFacing("concrete", new Vector3(r.X0, 0.008f, zA - 0.14f), new Vector3(sx1, 0.008f, zA - 0.14f), new Vector3(sx1, 0.008f, zA + 0.14f), new Vector3(r.X0, 0.008f, zA + 0.14f), Vector3.up);

            // The overhead doors' tracks: up the jambs, then back under the roof, hung on straps. A drain in each bay.
            foreach (float L in new[] { L1, L2 })
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    float x = Mathf.Max(r.X0 + 0.05f, L + s * (bw * 0.5f - 0.2f));
                    r.Box("steel", x - 0.03f, 0, r.Z1 - 0.1f, x + 0.03f, 3.4f, r.Z1 - 0.03f);
                    r.Box("steel", x - 0.03f, 3.4f, r.Z1 - 3.5f, x + 0.03f, 3.46f, r.Z1 - 0.03f);
                    r.Box("metal_dark", x - 0.015f, 3.46f, r.Z1 - 3.42f, x + 0.015f, r.Ceil, r.Z1 - 3.38f);
                }
                r.Box("metal_dark", L - 0.25f, 3.5f, r.Z1 - 0.3f, L + 0.25f, 3.62f, r.Z1 - 0.12f);              // the spring shaft's box
                r.Box("metal_dark", L - 0.2f, 0.004f, r.Z1 - 6.0f, L + 0.2f, 0.012f, r.Z1 - 5.6f);
            }
            // Bay one, the outer: the two-post lift, a car on it with the arms down. Bay two: a car on the floor.
            float cz = r.Z1 - 5.8f;
            // Bay one's car is up at working height. The lift stands a little toward the middle of the shop, clear of the side wall.
            float Lc = L1 + 0.35f;
            foreach (float s in new[] { -1f, 1f })
            {
                float lx = Lc + s * 1.45f;
                r.Box("sign_orange", lx - 0.12f, 0, cz - 0.15f, lx + 0.12f, 2.9f, cz + 0.15f);
                r.Box("metal_dark", lx - 0.3f, 0, cz - 0.3f, lx + 0.3f, 0.04f, cz + 0.3f);
                r.Box("metal_dark", lx - 0.17f, 1.0f, cz - 0.2f, lx + 0.17f, 1.4f, cz + 0.2f);                    // the carriage
                foreach (float e in new[] { -1f, 1f })
                {
                    r.Beam("metal_dark", new Vector3(lx - s * 0.12f, 1.19f, cz + e * 0.12f), new Vector3(Lc + s * 0.62f, 1.19f, cz + e * 0.95f), 0.09f);
                    r.Prism("plain_dark", new Vector3(Lc + s * 0.62f, 1.22f, cz + e * 0.95f), 0.08f, 0.04f, 8);     // the pad
                }
            }
            r.Box("metal_dark", Lc - 1.45f, 2.9f, cz - 0.08f, Lc + 1.45f, 3.0f, cz + 0.08f);
            r.Prop("car", Lc, cz, 90, 1.06f);
            r.Prop("car", L2 + 0.25f, cz + 0.7f, 264);                     // pulled in crooked, nose to the half-open door
            // The one that has been waiting on a part since spring, across the back under the beam.
            r.Prop("car", (L1 + L2) * 0.5f + 0.4f, r.Z0 + 4.3f, 4);

            // The back wall: one long bench Stan built, a vice at its end, the tool board over it, a tube on chains;
            // the roll cab pulled out beside it, the parts washer, a sink by the toilet.
            float w0 = L2 - 0.7f, w1 = L2 + 3.6f, wz = r.Z0 + 0.03f;
            r.Box("wood", w0, 0.86f, wz, w1, 0.94f, wz + 0.75f);
            for (float x = w0 + 0.06f; x < w1; x += (w1 - w0 - 0.12f) / 3f) { r.Box("wood", x - 0.05f, 0, wz + 0.05f, x + 0.05f, 0.86f, wz + 0.15f); r.Box("wood", x - 0.05f, 0, wz + 0.6f, x + 0.05f, 0.86f, wz + 0.7f); }
            r.Box("plywood_old", w0 + 0.05f, 0.3f, wz + 0.08f, w1 - 0.05f, 0.33f, wz + 0.68f);                   // the shelf under it
            r.Box("metal_dark", w0 + 0.3f, 0.33f, wz + 0.15f, w0 + 0.9f, 0.62f, wz + 0.6f);
            r.Box("paint_red_faded", w0 + 1.3f, 0.33f, wz + 0.2f, w0 + 1.7f, 0.7f, wz + 0.55f);
            r.Box("metal_dark", w1 - 0.5f, 0.94f, wz + 0.42f, w1 - 0.2f, 1.06f, wz + 0.72f);                     // the vice
            r.Box("steel", w1 - 0.42f, 1.06f, wz + 0.44f, w1 - 0.28f, 1.16f, wz + 0.8f);
            r.Box("plywood", w0 + 0.2f, 1.15f, r.Z0 + 0.012f, w1 - 0.2f, 2.15f, r.Z0 + 0.04f);                  // the tool board, an outline painted for each
            for (int i = 0; i < 13; i++)
            {
                float tx0 = w0 + 0.4f + i * 0.29f, th = 0.22f + (i * 7 % 5) * 0.09f, ty = (i % 2 == 0 ? 1.65f : 1.25f);
                if (i == 4 || i == 9) { r.Box("plain_dark", tx0, ty, r.Z0 + 0.04f, tx0 + 0.05f, ty + th, r.Z0 + 0.043f); continue; }       // the outline, the tool gone
                r.Box(i % 3 == 0 ? "steel" : "metal_dark", tx0, ty, r.Z0 + 0.04f, tx0 + 0.05f + (i % 3) * 0.02f, ty + th, r.Z0 + 0.06f);
            }
            r.Box("metal", w0 + 1.0f, 1.0f, r.Z0 + 0.012f, w0 + 1.12f, 1.1f, r.Z0 + 0.05f);                      // sockets
            r.Box("metal", w1 - 1.3f, 1.0f, r.Z0 + 0.012f, w1 - 1.18f, 1.1f, r.Z0 + 0.05f);
            r.Pipe("metal", new Vector3(w0 + 1.06f, 1.1f, r.Z0 + 0.03f), new Vector3(w0 + 1.06f, r.Ceil, r.Z0 + 0.03f), 0.015f, 6);
            r.Prop("tool_chest", w0 - 1.0f, r.Z0 + 0.75f, 18);
            r.Box("paint_red_faded", L1 - 0.3f, 0.35f, r.Z0 + 0.05f, L1 + 0.7f, 0.9f, r.Z0 + 0.6f);          // the parts washer
            r.Box("metal_dark", L1 - 0.25f, 0, r.Z0 + 0.1f, L1 + 0.65f, 0.35f, r.Z0 + 0.55f);
            r.Box("concrete", sx1 - 0.75f, 0.45f, r.Z0 + 0.03f, sx1 - 0.05f, 0.8f, r.Z0 + 0.6f);                // the slop sink
            r.Box("metal_dark", sx1 - 0.7f, 0, r.Z0 + 0.08f, sx1 - 0.1f, 0.45f, r.Z0 + 0.12f);
            r.Box("metal", sx1 - 0.42f, 0.8f, r.Z0 + 0.04f, sx1 - 0.38f, 1.15f, r.Z0 + 0.08f);
            r.Box("metal", sx1 - 0.42f, 1.11f, r.Z0 + 0.04f, sx1 - 0.38f, 1.15f, r.Z0 + 0.3f);
            // The compressor in the far back corner, and its air line round the walls with a drop at each bay.
            float kx = r.X0 + 0.95f, kz = r.Z0 + 0.75f;
            r.Pipe("paint_red_faded", new Vector3(kx - 0.7f, 0.55f, kz), new Vector3(kx + 0.7f, 0.55f, kz), 0.28f, 8);
            foreach (float s in new[] { -0.5f, 0.5f }) r.Box("metal_dark", kx + s - 0.04f, 0, kz - 0.25f, kx + s + 0.04f, 0.3f, kz + 0.25f);
            r.Box("metal_dark", kx - 0.45f, 0.83f, kz - 0.18f, kx - 0.05f, 1.15f, kz + 0.18f);                   // motor
            r.Box("paint_red_faded", kx + 0.1f, 0.83f, kz - 0.14f, kx + 0.5f, 1.2f, kz + 0.14f);                 // pump
            r.Box("metal_dark", kx - 0.3f, 0.9f, kz + 0.18f, kx + 0.4f, 1.25f, kz + 0.22f);                      // belt guard
            float ay = 3.0f, ax = r.X0 + 0.06f;
            r.Pipe("metal", new Vector3(kx + 0.3f, 1.2f, kz), new Vector3(kx + 0.3f, ay, kz), 0.02f, 6);
            r.Pipe("metal", new Vector3(kx + 0.3f, ay, kz), new Vector3(ax, ay, kz), 0.02f, 6);
            r.Pipe("metal", new Vector3(ax, ay, kz), new Vector3(ax, ay, r.Z1 - 4.2f), 0.02f, 6);
            r.Pipe("metal", new Vector3(ax, ay, r.Z1 - 4.2f), new Vector3(ax, 1.3f, r.Z1 - 4.2f), 0.02f, 6);
            r.Box("sign_red", ax - 0.03f, 1.0f, r.Z1 - 4.32f, ax + 0.08f, 1.3f, r.Z1 - 4.08f);                    // the hose reel
            r.Pipe("metal", new Vector3(kx + 0.3f, ay, r.Z0 + 0.06f), new Vector3(post, ay, r.Z0 + 0.06f), 0.02f, 6);
            r.Pipe("metal", new Vector3(kx + 0.3f, ay, kz), new Vector3(kx + 0.3f, ay, r.Z0 + 0.06f), 0.02f, 6);
            r.Pipe("metal", new Vector3(post, ay, r.Z0 + 0.06f), new Vector3(post, 1.5f, r.Z0 + 0.06f), 0.02f, 6);
            // The panel on the side wall, its conduit up to the roof.
            r.Box("metal_dark", r.X0 + 0.02f, 1.2f, zA + 1.2f, r.X0 + 0.14f, 2.0f, zA + 1.7f);
            r.Pipe("metal", new Vector3(r.X0 + 0.08f, 2.0f, zA + 1.45f), new Vector3(r.X0 + 0.08f, r.Ceil, zA + 1.45f), 0.025f, 6);
            // The gas unit heater hung in the back corner by the office wall, its flue through the roof.
            float hx = sx1 - 1.3f, hz = r.Z0 + 2.2f, hy = r.Ceil - 1.05f;
            r.Box("paint_brown", hx - 0.4f, hy, hz - 0.35f, hx + 0.4f, hy + 0.6f, hz + 0.35f);
            r.Box("metal_dark", hx - 0.34f, hy + 0.06f, hz + 0.35f, hx + 0.34f, hy + 0.54f, hz + 0.37f);
            r.Pipe("metal", new Vector3(hx, hy + 0.6f, hz - 0.2f), new Vector3(hx, r.Ceil, hz - 0.2f), 0.07f, 8);
            foreach (float s in new[] { -0.36f, 0.36f }) r.Box("metal_dark", hx + s - 0.01f, hy + 0.6f, hz - 0.01f, hx + s + 0.01f, r.Ceil, hz + 0.01f);
            // Along the office wall in the shop: used parts on steel shelving, drums of waste oil, tyres by the front.
            r.Box("metal_dark", sx1 - 0.4f, 0, r.Z0 + 3.2f, sx1, 2.1f, zA - 0.4f);
            r.PanelSide("shelf_hardware", sx1 - 0.405f, r.Z0 + 3.2f, zA - 0.4f, 0.08f, 2.1f, false, 1f);
            r.Prop("oil_drum", sx1 - 0.45f, zA + 0.75f, 0);
            r.Prop("oil_drum", r.X0 + 0.5f, zA + 0.8f, 30);
            r.Box("sign_red", sx1 - 0.2f, 0.9f, b0 - 0.55f, sx1 - 0.02f, 1.4f, b0 - 0.37f);                       // extinguisher by the office door
            r.PanelSide("poster_notice", sx1 - 0.006f, b1 + 0.6f, b1 + 1.6f, 1.25f, 2.05f, false);
            // Where you sit while he works: the bench seat out of a pickup, on two blocks against the office wall.
            float vz0 = b1 + 0.45f, vz1 = b1 + 1.85f;
            r.Box("block_inside", sx1 - 0.6f, 0, vz0 + 0.1f, sx1 - 0.1f, 0.2f, vz0 + 0.35f);
            r.Box("block_inside", sx1 - 0.6f, 0, vz1 - 0.35f, sx1 - 0.1f, 0.2f, vz1 - 0.1f);
            r.Box("paint_maroon", sx1 - 0.65f, 0.2f, vz0, sx1 - 0.08f, 0.42f, vz1);
            r.Box("paint_maroon", sx1 - 0.2f, 0.42f, vz0, sx1 - 0.04f, 0.9f, vz1);
            r.Anchor(p.Id + "_seat", sx1 - 1.15f, (vz0 + vz1) * 0.5f, 250);
            r.Prop("tyre_stack", sx1 - 0.55f, r.Z1 - 0.5f, 0);
            r.Prop("tyre_stack", sx1 - 1.35f, r.Z1 - 0.5f, 40);
            r.Prop("tyre_stack", sx1 - 2.15f, r.Z1 - 0.55f, 15);
            r.Prop("oil_drum", r.X0 + 0.5f, zA - 0.9f, 0);
            r.Prop("tyre_stack", r.X0 + 0.5f, zA - 1.7f, 0);

            // ---- The office: the parts counter across it, Dale's side toward the parts room ----
            float cx0 = px + 3.2f, kz0 = r.Z1 - 3.3f, kz1 = r.Z1 - 2.7f, km = px + 6.0f;
            r.QuadFacing("lino", new Vector3(px, 0.006f, zO), new Vector3(r.X1, 0.006f, zO), new Vector3(r.X1, 0.006f, r.Z1), new Vector3(px, 0.006f, r.Z1), Vector3.up);
            Counter(r, cx0, kz0, r.X1, kz1, "panelling");
            r.Box("trim_dark", cx0, 0, kz1, r.X1, 0.1f, kz1 + 0.02f);
            r.Prop("register", km + 1.3f, (kz0 + kz1) * 0.5f, 180, 1.05f);
            r.Box("paint_maroon", km - 0.55f, 1.05f, kz0 + 0.1f, km - 0.15f, 1.09f, kz0 + 0.42f);                 // the tab book
            r.Box("plain_dark", r.X1 - 1.3f, 1.05f, kz0 + 0.1f, r.X1 - 0.5f, 1.5f, kz0 + 0.5f);                   // the parts catalogues on their rack
            r.Box("sign_orange", r.X1 - 1.28f, 1.07f, kz0 + 0.5f, r.X1 - 0.52f, 1.48f, kz0 + 0.505f);
            r.Box("metal", cx0 + 0.3f, 1.05f, kz0 + 0.2f, cx0 + 0.4f, 1.11f, kz0 + 0.3f);                         // the bell
            Stool(r, km + 1.3f, kz0 - 0.8f, 0.72f);
            // Behind him: belts and hoses on pegboard, the key board, the phone.
            PartsRack(r, cx0 - 0.4f, o0 - 0.3f, zO, zO + 0.25f, 2.3f, 1, 3);
            r.Box("plywood_old", o1 + 0.3f, 1.3f, zO, o1 + 1.2f, 1.9f, zO + 0.03f);                               // keys on hooks
            for (int i = 0; i < 8; i++) r.Box(i % 3 == 0 ? "sign_orange" : "metal", o1 + 0.38f + i * 0.1f, 1.5f + (i % 2) * 0.18f, zO + 0.03f, o1 + 0.42f + i * 0.1f, 1.6f + (i % 2) * 0.18f, zO + 0.04f);
            r.Box("plain_dark", o1 + 1.5f, 1.25f, zO, o1 + 1.72f, 1.6f, zO + 0.1f);                               // the wall phone
            r.PanelFront("poster_calendar", o1 + 1.45f, o1 + 1.95f, 1.75f, 2.4f, zO + 0.012f);
            // The customers' side: chairs under the glass, a machine, the rates on the wall you face coming in.
            r.Prop("waiting_chairs", px + 8.1f, r.Z1 - 0.5f, 180);
            r.Prop("vending", r.X1 - 0.5f, r.Z1 - 1.15f, 270);
            r.Box("sign_white", px + 0.5f, 1.3f, zO, px + 1.3f, 2.2f, zO + 0.02f);                                 // the labour rates, hand-lettered
            r.Box("sign_red", px + 0.55f, 2.02f, zO + 0.02f, px + 1.25f, 2.14f, zO + 0.024f);
            for (int i = 0; i < 5; i++) r.Box("plain_dark", px + 0.58f, 1.42f + i * 0.11f, zO + 0.02f, px + 1.22f - (i % 3) * 0.12f, 1.46f + i * 0.11f, zO + 0.024f);
            r.PanelFront("poster_notice", px + 1.6f, px + 2.6f, 1.25f, 2.05f, zO + 0.012f);
            r.PanelSide("poster_calendar", px + 0.026f, r.Z1 - 2.6f, r.Z1 - 2.0f, 1.4f, 2.2f, true);
            // The gas wall heater at the end of the room, vented out through the block.
            r.Box("paint_brown", r.X1 - 0.24f, 0.1f, r.Z1 - 2.5f, r.X1 - 0.01f, 0.85f, r.Z1 - 1.9f);
            r.Box("metal_dark", r.X1 - 0.25f, 0.2f, r.Z1 - 2.44f, r.X1 - 0.24f, 0.7f, r.Z1 - 1.96f);
            r.Pipe("metal", new Vector3(r.X1 - 0.1f, 0.85f, r.Z1 - 2.2f), new Vector3(r.X1 - 0.1f, 1.5f, r.Z1 - 2.2f), 0.05f, 6);
            WindowSills(r);
            foreach (var w in FrontGlass(r)) r.Box("glass_pane", w.x, FrontSill(r), r.Z1 + 0.1f, w.y, w.z, r.Z1 + 0.12f);      // plate glass, so the camera stays in
            // Block on the inside of the front wall, round the glass, the door and the overhead doors.
            var fholes = new List<Vector4>();
            foreach (var w in FrontGlass(r)) fholes.Add(new Vector4(w.x, w.y, FrontSill(r), w.z));
            fholes.Add(new Vector4(dx - DoorWidth * 0.5f - 0.05f, dx + DoorWidth * 0.5f + 0.05f, 0f, DoorHeight + 0.05f));
            foreach (float L in new[] { L1, L2 }) fholes.Add(new Vector4(L - bw * 0.5f + 0.3f, L + bw * 0.5f - 0.3f, 0f, Mathf.Min(3.3f, p.Height - 0.6f)));
            float s0 = Mathf.Min(L2 + bw * 0.5f, sx1), gy0 = Mathf.Min(2.3f, p.Height - 1.2f);
            if (sx1 - s0 > 1.2f) fholes.Add(new Vector4(L2 + bw * 0.5f + 0.45f, L2 + bw * 1.5f - 0.45f, gy0, gy0 + 0.6f));      // the high strip of wired glass
            if (sx1 - s0 > 1.2f)
            {
                float q0 = L2 + bw * 0.5f + 0.45f, q1 = L2 + bw * 1.5f - 0.45f;
                r.Box("glass_pane", q0, gy0, r.Z1 + 0.1f, q1, gy0 + 0.6f, r.Z1 + 0.12f);
                r.Box("metal_dark", q0 - 0.05f, gy0 - 0.05f, r.Z1 - 0.03f, q1 + 0.05f, gy0, r.Z1 + 0.02f);
                r.Box("metal_dark", q0 - 0.05f, gy0 + 0.6f, r.Z1 - 0.03f, q1 + 0.05f, gy0 + 0.65f, r.Z1 + 0.02f);
                r.Box("metal_dark", q0 - 0.05f, gy0, r.Z1 - 0.03f, q0, gy0 + 0.6f, r.Z1 + 0.02f);
                r.Box("metal_dark", q1, gy0, r.Z1 - 0.03f, q1 + 0.05f, gy0 + 0.6f, r.Z1 + 0.02f);
                r.Light("window", (q0 + q1) * 0.5f, gy0 + 0.3f, r.Z1 - 0.15f, 180);
            }
            r.Light("window", L2, 0.9f, r.Z1 - 0.2f, 180);                              // grey light in under the half-open door
            AroundHoles(r.X0, r.X1, 0, r.Ceil, fholes, (x0, x1, y0, y1) => r.PanelBack("block_inside", x0, x1, y0, y1, r.Z1 - 0.012f, (x1 - x0) / 1.6f, (y1 - y0) / 1.6f));

            // ---- The parts room: steel shelving round the walls and one run down the middle ----
            float zm = (zP + zO - 0.12f) * 0.5f;
            r.QuadFacing("concrete_floor", new Vector3(px, 0.006f, r.Z0), new Vector3(r.X1, 0.006f, r.Z0), new Vector3(r.X1, 0.006f, zO - 0.12f), new Vector3(px, 0.006f, zO - 0.12f), Vector3.up);
            PartsRack(r, px + 2.0f, px + 6.0f, zm, zm + 0.3f, 2.2f, 1, 0);
            PartsRack(r, px + 2.0f, px + 6.0f, zm - 0.3f, zm, 2.2f, -1, 5);
            // The 1955 back wall's line carries through here too: a beam boxed in under the tiles, a pier, a joint in the slab.
            r.Box("block_inside", px, 0, zA - 0.3f, px + 0.35f, low, zA + 0.3f);
            r.Box("partition", px, low - 0.32f, zA - 0.16f, r.X1, low, zA + 0.16f);
            r.QuadFacing("concrete", new Vector3(px, 0.008f, zA - 0.14f), new Vector3(r.X1, 0.008f, zA - 0.14f), new Vector3(r.X1, 0.008f, zA + 0.14f), new Vector3(px, 0.008f, zA + 0.14f), Vector3.up);
            r.Box("metal_dark", px + 0.4f, 0, zP, d0 - 0.5f, 2.2f, zP + 0.4f);
            r.PanelFront("shelf_hardware", px + 0.4f, d0 - 0.5f, 0.08f, 2.2f, zP + 0.405f, 3f);
            r.Box("metal_dark", r.X1 - 0.4f, 0, zP + 0.4f, r.X1, 2.2f, zO - 2.4f);
            r.PanelSide("shelf_parts", r.X1 - 0.405f, zP + 0.4f, zO - 2.4f, 0.08f, 2.2f, false, 2f);
            r.Prop("pallets", px + 0.95f, zP + 1.3f, 0);
            r.Box("metal_dark", px + 0.55f, 1.0f, zP + 0.95f, px + 1.35f, 1.55f, zP + 1.65f);                      // an engine block on the pallets
            r.Prop("crates", r.X1 - 1.3f, zO - 0.8f, 6);
            r.Anchor(p.Id + "_parts", px + 1.2f, zm + 1.6f, 90);                         // at the end of the middle run, looking down the aisle

            // ---- Dale's room, the old tyre store: the tyre racks' rails still on the wall, a cot, what he owns, a heater ----
            foreach (float ry in new[] { 0.5f, 1.3f, 2.1f })
            {
                r.Box("metal_dark", tx + 0.7f, ry, r.Z0 + 0.012f, r.X1 - 2.9f, ry + 0.05f, r.Z0 + 0.06f);
                for (float x = tx + 0.8f; x < r.X1 - 2.95f; x += 0.9f) r.Box("metal_dark", x, ry, r.Z0 + 0.012f, x + 0.04f, ry + 0.05f, r.Z0 + 0.5f);     // the arms, empty
            }
            r.Box("metal", d0 - 1.4f, 1.05f, zP - 0.14f, d0 - 1.28f, 1.15f, zP - 0.1f);                           // a socket, surface run
            r.Pipe("metal", new Vector3(d0 - 1.34f, 1.15f, zP - 0.12f), new Vector3(d0 - 1.34f, low, zP - 0.12f), 0.015f, 6);
            r.Box("metal_dark", (tx + r.X1) * 0.5f - 0.06f, low - 0.1f, r.Z0 + 1.8f, (tx + r.X1) * 0.5f + 0.06f, low, r.Z0 + 1.92f);    // the ceiling fitting, no bulb in it
            float bx0 = r.X1 - 2.25f, bx1 = r.X1 - 0.3f;
            r.Box("metal_dark", bx0, 0.28f, r.Z0 + 0.06f, bx1, 0.34f, r.Z0 + 0.86f);
            foreach (float x in new[] { bx0 + 0.05f, bx1 - 0.05f }) foreach (float z in new[] { r.Z0 + 0.1f, r.Z0 + 0.82f }) r.Box("metal_dark", x - 0.02f, 0, z - 0.02f, x + 0.02f, 0.3f, z + 0.02f);
            r.Box("paint_cream", bx0 + 0.02f, 0.34f, r.Z0 + 0.08f, bx1 - 0.02f, 0.44f, r.Z0 + 0.84f);              // mattress
            r.Box("paint_green", bx0 + 0.5f, 0.44f, r.Z0 + 0.07f, bx1 - 0.02f, 0.47f, r.Z0 + 0.85f);               // an army blanket, pulled up
            r.Box("paint_white", bx0 + 0.06f, 0.44f, r.Z0 + 0.2f, bx0 + 0.44f, 0.52f, r.Z0 + 0.72f);               // pillow
            r.Box("plywood_old", bx0 - 0.55f, 0, r.Z0 + 0.1f, bx0 - 0.1f, 0.42f, r.Z0 + 0.5f);                     // a crate for a night table
            r.Box("lamp_warm", bx0 - 0.4f, 0.55f, r.Z0 + 0.22f, bx0 - 0.25f, 0.72f, r.Z0 + 0.37f);
            r.Box("metal_dark", bx0 - 0.34f, 0.42f, r.Z0 + 0.28f, bx0 - 0.31f, 0.55f, r.Z0 + 0.31f);
            r.Light("lamp", bx0 - 0.33f, 0.7f, r.Z0 + 0.3f);
            r.Prop("lockers", tx + 0.28f, r.Z0 + 1.0f, 90);
            r.Box("wood", tx, 1.6f, r.Z0 + 1.9f, tx + 0.04f, 1.68f, zP - 0.5f);                                    // hooks: his good jacket, a work shirt
            r.Box("plain_dark", tx + 0.04f, 0.9f, r.Z0 + 2.1f, tx + 0.16f, 1.62f, r.Z0 + 2.5f);
            r.Box("paint_blue_faded", tx + 0.04f, 1.0f, r.Z0 + 2.65f, tx + 0.14f, 1.62f, r.Z0 + 3.0f);
            r.Box("wood", tx + 1.6f, 0.85f, zP - 0.42f, d0 - 0.4f, 0.89f, zP - 0.1f);                              // a shelf: the hot plate, a pan, a radio
            foreach (float x in new[] { tx + 1.7f, d0 - 0.5f }) r.Box("metal_dark", x - 0.02f, 0.6f, zP - 0.4f, x + 0.02f, 0.85f, zP - 0.1f);
            r.Box("metal_dark", tx + 1.8f, 0.89f, zP - 0.4f, tx + 2.15f, 0.95f, zP - 0.14f);
            r.Box("plain_dark", d0 - 0.95f, 0.89f, zP - 0.36f, d0 - 0.55f, 1.1f, zP - 0.16f);
            r.Box("paint_brown", r.X1 - 0.5f, 0, r.Z0 + 1.6f, r.X1 - 0.1f, 0.5f, r.Z0 + 2.0f);                     // electric heater
            r.Box("sign_orange", r.X1 - 0.505f, 0.1f, r.Z0 + 1.65f, r.X1 - 0.5f, 0.4f, r.Z0 + 1.95f);
            r.Anchor(p.Id + "_cot", r.X1 - 2.0f, zP - 1.1f, 170);                          // just in at his door, the cot ahead

            // ---- Lights: twin-tube battens. In the shop one is out over the back; the office's hum ----
            float ly = 3.25f;
            ShopStrip(r, L1, cz, ly, 2);
            ShopStrip(r, L2, cz, ly, 2);
            ShopStrip(r, sx1 - 2.2f, cz + 0.6f, ly, 1);
            ShopStrip(r, L1, r.Z0 + 2.6f, ly, 0);
            ShopStrip(r, L2 + 1.4f, r.Z0 + 1.1f, 2.6f, 2);                               // low over the bench
            ShopStrip(r, km, r.Z1 - 2.2f, low - 0.1f, 2);
            ShopStrip(r, px + 1.6f, r.Z1 - 3.4f, low - 0.1f, 1);
            ShopStrip(r, px + 5.0f, zm + 1.6f, low - 0.1f, 1);

            // ---- Where people are ----
            r.Anchors.RemoveAll(a => a.Name == p.Id + "_inside");
            r.Anchor(p.Id + "_inside", dx + 1.0f, r.Z1 - 1.9f, 150);                            // in at the door, turned to the counter
            r.Anchor(p.Id, L2 + 2.0f, cz + 1.2f, 270);                                  // Dale, at the wing of the car on the floor
            r.Anchor(p.Id + "_bay", Lc + 1.0f, r.Z1 - 2.3f, 200);                              // in front of the car on the lift
            r.Anchor(p.Id + "_bench", L2 + 0.6f, r.Z0 + 2.0f, 160);
            r.Anchor(p.Id + "_counter", km, kz0 - 0.7f, 0);                            // behind the counter, at the tab book
            r.Anchor(p.Id + "_office", km, kz1 + 0.95f, 180);                           // the customer's side
        }

        /// <summary>
        /// A run of steel parts shelving along x between two z planes, open on the side dir faces (+1 toward +z):
        /// uprights every metre or so, five shelves, and cartons and loose parts on them, no two bays alike.
        /// </summary>
        static void PartsRack(Room r, float x0, float x1, float za, float zb, float height, int dir, int seed)
        {
            float back = dir > 0 ? za : zb, front = dir > 0 ? zb : za;
            r.Box("metal_dark", x0, 0, Mathf.Min(back, back + dir * 0.015f), x1, height, Mathf.Max(back, back + dir * 0.015f));
            int n = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 1.0f));
            float w = (x1 - x0) / n, step = (height - 0.2f) / 5f, gap = step - 0.06f;
            float c0 = Mathf.Min(front - dir * 0.03f, back + dir * 0.03f), c1 = Mathf.Max(front - dir * 0.03f, back + dir * 0.03f);
            for (int i = 0; i <= n; i++) r.Box("metal_dark", x0 + i * w - 0.02f, 0, za, x0 + i * w + 0.02f, height, zb);
            string[] mats = { "plywood_old", "sign_white", "sign_orange", "plain_dark", "paint_blue_faded", "sign_red", "paint_cream", "metal" };
            int k = seed;
            for (float y = 0.12f; y < height - 0.3f; y += step)
            {
                r.Box("metal", x0, y - 0.025f, za, x1, y, zb);
                for (int i = 0; i < n; i++)
                {
                    float x = x0 + i * w + 0.05f, end = x0 + (i + 1) * w - 0.04f;
                    for (int guard = 0; guard < 12; guard++, k++)
                    {
                        float bwid = 0.14f + (k * 7 % 5) * 0.05f, bh = gap * (0.45f + (k * 3 % 4) * 0.15f);
                        if (x + bwid > end) break;
                        if (k % 6 != 4) r.Box(mats[(k * 5 + i) % mats.Length], x, y, c0, x + bwid, y + bh, c1);
                        x += bwid + 0.02f + (k % 3) * 0.03f;
                    }
                }
            }
        }

        // ---- Tri-County Freight breakroom ----

        static void Breakroom(Room r)
        {
            // The men's room of a freight house, as these were made: a block room built in the sixties inside the
            // front of the shed, against the old brick wall of the 1900s freight house. In at the street door past the
            // time clock; double doors through the brick to the warehouse floor; a kitchenette across the back; and
            // the dispatcher's office in the back corner, glazed so he can see who comes in, with a hatch for paperwork.
            var p = r.P;
            r.OwnLights = true;
            const float T = 0.08f, head = 2.2f;
            float dx = r.Door, gx = r.X1 - 3.4f, gz = r.Z0 + 2.9f;

            // ---- The old freight house wall down one side: brick, the double doors cut through it under a steel lintel ----
            r.PanelSide("brick_brown", r.X0 + 0.014f, r.Z0, r.Z1, 0, r.Ceil, true, (r.Z1 - r.Z0) / 2.4f);
            float fd0 = r.Z0 + 2.9f, fd1 = fd0 + 1.8f;
            r.Box("metal_dark", r.X0, 0, fd0 - 0.08f, r.X0 + 0.09f, 2.2f, fd0);
            r.Box("metal_dark", r.X0, 0, fd1, r.X0 + 0.09f, 2.2f, fd1 + 0.08f);
            r.Box("metal_dark", r.X0, 2.12f, fd0 - 0.3f, r.X0 + 0.12f, 2.34f, fd1 + 0.3f);                        // the lintel, an I-beam let into the brick
            r.PanelSide("door_steel", r.X0 + 0.05f, fd0, fd0 + 0.9f, 0.01f, 2.12f, true);
            r.PanelSide("door_steel", r.X0 + 0.05f, fd0 + 0.9f, fd1, 0.01f, 2.12f, true);
            r.Box("metal_dark", r.X0 + 0.05f, 0, fd0 + 0.885f, r.X0 + 0.065f, 2.12f, fd0 + 0.915f);
            foreach (float lz in new[] { fd0 + 0.45f, fd0 + 1.35f })
            {
                r.Box("glass_screen", r.X0 + 0.052f, 1.35f, lz - 0.12f, r.X0 + 0.06f, 1.8f, lz + 0.12f);          // wired lights, the floor dark beyond
                r.Box("steel", r.X0 + 0.05f, 0.95f, lz - 0.35f, r.X0 + 0.1f, 1.0f, lz + 0.35f);                   // push bars
            }
            r.Box("paint_yellow", r.X0 + 0.02f, 2.4f, fd0 + 0.2f, r.X0 + 0.035f, 2.62f, fd1 - 0.2f);              // HARD HATS BEYOND THIS POINT
            r.Box("plain_dark", r.X0 + 0.035f, 2.47f, fd0 + 0.3f, r.X0 + 0.04f, 2.55f, fd1 - 0.3f);
            // The time clock by the street door, and the card racks either side of it: in and out.
            float tc = r.Z1 - 0.9f;                                       // clear of the floor doors' frame
            r.Box("plain_dark", r.X0 + 0.02f, 1.25f, tc - 0.15f, r.X0 + 0.2f, 1.6f, tc + 0.15f);
            r.Box("paint_white", r.X0 + 0.2f, 1.42f, tc - 0.09f, r.X0 + 0.205f, 1.56f, tc + 0.09f);
            foreach (float cz in new[] { tc - 0.65f, tc + 0.4f })
            {
                r.Box("metal", r.X0 + 0.02f, 1.0f, cz, r.X0 + 0.07f, 1.75f, cz + 0.28f);
                for (int i = 0; i < 9; i++)
                    if ((i * 5 + (cz > tc ? 2 : 0)) % 7 != 3) r.Box("paint_cream", r.X0 + 0.07f, 1.04f + i * 0.078f, cz + 0.03f, r.X0 + 0.085f, 1.09f + i * 0.078f, cz + 0.25f);    // cards, some slots empty
            }
            r.PanelSide("poster_notice", r.X0 + 0.02f, r.Z0 + 1.2f, r.Z0 + 2.4f, 1.15f, 2.05f, true);              // the union board
            r.Anchor("breakroom_clock", r.X0 + 0.95f, tc, 270);

            // ---- The dispatcher's office in the back corner: block to the waist, wired glass over, a boxed column at its corner ----
            float dd0 = gx + 0.15f, dd1 = dd0 + 1.8f;                                   // its door, in the wall that faces the street
            r.Box("block_inside", gx, 0, r.Z0, gx + T, 1.0f, gz);
            r.Box("block_inside", gx, 2.1f, r.Z0, gx + T, r.Ceil, gz);
            float hz0 = r.Z0 + 1.0f, hz1 = gz - 1.1f;                                    // the hatch, short of where the door leaf folds back
            r.Box("block_inside", gx, 1.0f, r.Z0, gx + T, 2.1f, hz0);
            r.Box("block_inside", gx, 1.0f, hz1, gx + T, 2.1f, gz);
            r.Box("glass_pane", gx + 0.03f, 1.32f, hz0, gx + 0.05f, 2.1f, hz1);
            r.Box("metal_dark", gx - 0.01f, 1.28f, hz0, gx + T + 0.01f, 1.32f, hz1);                              // the slot the paperwork goes through, under the glass
            r.Box("counter_top", gx - 0.22f, 0.97f, hz0 - 0.05f, gx + T + 0.22f, 1.01f, hz1 + 0.05f);             // its shelf, both sides
            r.Box("metal_dark", gx - 0.01f, 1.0f, hz0 - 0.04f, gx + T + 0.01f, 2.14f, hz0);
            r.Box("metal_dark", gx - 0.01f, 1.0f, hz1, gx + T + 0.01f, 2.14f, hz1 + 0.04f);
            r.Box("metal_dark", gx - 0.01f, 2.1f, hz0 - 0.04f, gx + T + 0.01f, 2.14f, hz1 + 0.04f);
            r.Box("block_inside", gx, 0, gz - T, dd0, r.Ceil, gz);
            r.Box("block_inside", dd0, head, gz - T, dd1, r.Ceil, gz);
            r.Box("block_inside", dd1, 0, gz - T, r.X1, 1.0f, gz);
            r.Box("block_inside", dd1, 2.1f, gz - T, r.X1, r.Ceil, gz);
            r.Box("block_inside", dd1, 1.0f, gz - T, dd1 + 0.12f, 2.1f, gz);
            r.Box("glass_pane", dd1 + 0.12f, 1.0f, gz - 0.05f, r.X1, 2.1f, gz - 0.03f);
            r.Box("metal_dark", dd1 + 0.1f, 0.98f, gz - T - 0.01f, r.X1, 1.02f, gz + 0.01f);
            r.Box("metal_dark", dd0 - 0.05f, 0, gz - T - 0.01f, dd0, head + 0.05f, gz + 0.01f);
            r.Box("metal_dark", dd1, 0, gz - T - 0.01f, dd1 + 0.05f, head + 0.05f, gz + 0.01f);
            r.Box("metal_dark", dd0 - 0.05f, head, gz - T - 0.01f, dd1 + 0.05f, head + 0.05f, gz + 0.01f);
            r.Box("sign_green", dd0 + 0.3f, head + 0.14f, gz, dd1 - 0.3f, head + 0.34f, gz + 0.012f);             // DISPATCH
            // Its doors, a pair of 0.9 m leaves that meet in the middle, both hooked open inside: one folded back
            // along the hatch wall, short of the hatch; the other flat against the glazed screen.
            // Each is solid to the waist and open framing above (the glass is left out so the screen and the hatch wall
            // are seen through it), so Ken still sees the room past the leaf that lies on the screen.
            float la = gz - T - 0.9f, lb = gz - T, lt = head - 0.03f;
            r.Box("trim_dark", dd0 - 0.045f, 0.01f, la, dd0, 1.0f, lb);
            r.Box("trim_dark", dd0 - 0.045f, 1.0f, la, dd0, lt, la + 0.09f);
            r.Box("trim_dark", dd0 - 0.045f, 1.0f, lb - 0.09f, dd0, lt, lb);
            r.Box("trim_dark", dd0 - 0.045f, lt - 0.1f, la, dd0, lt, lb);
            r.Box("metal", dd0, 1.0f, la + 0.06f, dd0 + 0.045f, 1.03f, la + 0.09f);
            float lx0 = dd1 + 0.05f, lx1 = dd1 + 0.95f, lz0 = gz - T - 0.05f, lz1 = gz - T - 0.005f;
            r.Box("trim_dark", lx0, 0.01f, lz0, lx1, 1.0f, lz1);
            r.Box("trim_dark", lx0, 1.0f, lz0, lx0 + 0.09f, lt, lz1);
            r.Box("trim_dark", lx1 - 0.09f, 1.0f, lz0, lx1, lt, lz1);
            r.Box("trim_dark", lx0, lt - 0.1f, lz0, lx1, lt, lz1);
            r.Box("metal", lx1 - 0.09f, 1.0f, lz0 - 0.045f, lx1 - 0.06f, 1.03f, lz0);
            // The shed's own steel column comes down at the office corner, boxed and striped to head height.
            r.Box("paint_yellow", gx - 0.14f, 0, gz - 0.14f, gx + 0.14f, 1.2f, gz + 0.14f);
            r.Box("metal_dark", gx - 0.14f, 1.2f, gz - 0.14f, gx + 0.14f, r.Ceil, gz + 0.14f);
            // Inside: Ken's desk facing the room, the window on the warehouse floor behind him, the keys, the cabinet.
            float kx = r.X1 - 2.3f;                                     // in line with the door, so whoever stands at the desk has the doorway behind them
            AnnexDesk(r, kx, r.Z0 + 1.45f, 0, 1, true);                 // a metre clear from its corner to the door wall: the way round to the chair
            AnnexChair(r, kx, r.Z0 + 0.86f, 0f);
            r.Box("metal_dark", gx + 0.5f, 0.95f, r.Z0 + 0.012f, r.X1 - 0.5f, 2.05f, r.Z0 + 0.05f);
            r.PanelFront("glass", gx + 0.56f, r.X1 - 0.56f, 1.0f, 2.0f, r.Z0 + 0.052f, 2f);                        // wired glass on the floor: racking, a light a long way down it
            foreach (float mx in new[] { gx + 1.3f, gx + 2.1f }) r.Box("metal_dark", mx - 0.02f, 1.0f, r.Z0 + 0.05f, mx + 0.02f, 2.0f, r.Z0 + 0.07f);
            r.Box("metal_dark", gx + 0.5f, 1.48f, r.Z0 + 0.05f, r.X1 - 0.5f, 1.52f, r.Z0 + 0.07f);
            // What shows through it at any hour: the near racking's frames, and two lamps a long way down the shed.
            foreach (float ux in new[] { gx + 0.72f, gx + 1.62f, gx + 2.52f }) r.Box("metal", ux - 0.025f, 1.0f, r.Z0 + 0.053f, ux + 0.025f, 2.0f, r.Z0 + 0.056f);
            foreach (float uy in new[] { 1.22f, 1.78f }) r.Box("metal", gx + 0.72f, uy - 0.02f, r.Z0 + 0.053f, gx + 2.52f, uy + 0.02f, r.Z0 + 0.056f);
            r.Box("plywood_old", gx + 0.8f, 1.24f, r.Z0 + 0.053f, gx + 1.25f, 1.5f, r.Z0 + 0.055f);
            r.Box("paint_cream", gx + 1.75f, 1.24f, r.Z0 + 0.053f, gx + 2.05f, 1.42f, r.Z0 + 0.055f);
            r.Box("light", gx + 1.4f, 1.9f, r.Z0 + 0.053f, gx + 1.47f, 1.93f, r.Z0 + 0.055f);
            r.Box("light", gx + 2.72f, 1.84f, r.Z0 + 0.053f, gx + 2.82f, 1.88f, r.Z0 + 0.055f);
            r.Box("trim", gx + 0.45f, 0.9f, r.Z0 + 0.012f, r.X1 - 0.45f, 0.95f, r.Z0 + 0.16f);                     // its sill, a mug on it
            r.Prism("paint_white", new Vector3(gx + 0.8f, 0.95f, r.Z0 + 0.1f), 0.04f, 0.09f, 6);
            r.Prop("filing_cabinet", r.X1 - 0.35f, r.Z0 + 0.3f, 270);                   // in the back corner, out of the way to the chair
            r.Box("plywood_old", r.X1 - 0.03f, 1.3f, r.Z0 + 0.8f, r.X1 - 0.012f, 1.8f, r.Z0 + 1.6f);                // truck keys on hooks
            for (int i = 0; i < 7; i++) r.Box(i % 3 == 1 ? "sign_red" : "metal", r.X1 - 0.045f, 1.45f + (i % 2) * 0.16f, r.Z0 + 0.87f + i * 0.1f, r.X1 - 0.03f, 1.55f + (i % 2) * 0.16f, r.Z0 + 0.91f + i * 0.1f);
            r.Anchor("breakroom_dispatch", kx, r.Z0 + 0.86f, 0);                         // Ken at the desk
            r.Anchor("breakroom_desk_front", kx, r.Z0 + 2.35f, 180);             // across the desk from him
            r.Anchor("breakroom_hatch", gx - 0.75f, (hz0 + hz1) * 0.5f, 90);            // at the hatch, where a form is handed in

            // ---- The kitchenette across the back: counter, sink, cupboards over, the fridge, the machine that eats dollars ----
            float k0 = r.X0 + 0.02f, k1 = r.X0 + 2.4f;
            Counter(r, k0, r.Z0, k1, r.Z0 + 0.6f, "wall_inside");
            r.Box("trim_dark", k0, 0, r.Z0 + 0.6f, k1, 0.1f, r.Z0 + 0.62f);
            r.Box("steel", k0 + 0.3f, 1.035f, r.Z0 + 0.1f, k0 + 0.9f, 1.055f, r.Z0 + 0.5f);                        // the sink
            r.Box("metal", k0 + 0.58f, 1.05f, r.Z0 + 0.05f, k0 + 0.62f, 1.3f, r.Z0 + 0.09f);
            r.Box("metal", k0 + 0.58f, 1.26f, r.Z0 + 0.05f, k0 + 0.62f, 1.3f, r.Z0 + 0.28f);
            r.Box("plain_dark", k1 - 0.6f, 1.05f, r.Z0 + 0.08f, k1 - 0.08f, 1.36f, r.Z0 + 0.46f);                  // the microwave
            r.Prop("coffee_machine", k0 + 1.35f, r.Z0 + 0.3f, 0, 1.05f);
            r.Box("wall_inside", k0, 1.55f, r.Z0, k1, 2.2f, r.Z0 + 0.34f);                                         // cupboards
            for (float x = k0 + 0.55f; x < k1 - 0.2f; x += 0.55f) r.Box("trim_dark", x - 0.005f, 1.57f, r.Z0 + 0.34f, x + 0.005f, 2.18f, r.Z0 + 0.345f);
            r.Light("lamp", (k0 + k1) * 0.5f, 1.45f, r.Z0 + 0.3f);
            r.Prop("fridge", r.X0 + 3.1f, r.Z0 + 0.45f, 0);
            r.Prop("vending", gx - 0.88f, r.Z0 + 0.45f, 0);                            // clear of the hatch and whoever stands at it
            r.Light("lamp", gx - 0.88f, 1.3f, r.Z0 + 1.0f);
            r.Anchor("breakroom_counter", (k0 + k1) * 0.5f, r.Z0 + 1.5f, 180);

            // ---- The far wall from the brick: lockers, hooks, the toilet's door ----
            r.Prop("lockers", r.X1 - 0.28f, gz + 0.95f, 270);
            r.Box("wood", r.X1 - 0.04f, 1.6f, gz + 1.75f, r.X1 - 0.012f, 1.68f, gz + 2.45f);                        // hooks: a hi-vis vest, a coat
            r.Box("paint_yellow", r.X1 - 0.16f, 0.95f, gz + 1.85f, r.X1 - 0.04f, 1.62f, gz + 2.1f);
            r.Box("plain_dark", r.X1 - 0.14f, 0.85f, gz + 2.15f, r.X1 - 0.04f, 1.62f, gz + 2.4f);
            float wc = r.Z1 - 0.65f;
            r.PanelSide("door_flat", r.X1 - 0.05f, wc - 0.43f, wc + 0.43f, 0.01f, 2.05f, false);
            r.Box("metal_dark", r.X1 - 0.09f, 0, wc - 0.5f, r.X1, 2.12f, wc - 0.43f);
            r.Box("metal_dark", r.X1 - 0.09f, 0, wc + 0.43f, r.X1, 2.12f, wc + 0.5f);
            r.Box("metal_dark", r.X1 - 0.09f, 2.05f, wc - 0.5f, r.X1, 2.12f, wc + 0.5f);
            r.Box("paint_white", r.X1 - 0.06f, 1.5f, wc - 0.12f, r.X1 - 0.05f, 1.62f, wc + 0.12f);
            r.Anchor("breakroom_lockers", r.X1 - 1.4f, gz + 1.0f, 90);

            // ---- The floor: two lunch tables, loose, one pushed out of line ----
            float t1x = r.X0 + 2.7f, t1z = r.Z0 + 3.15f;
            r.LooseProp("lunch_table", t1x, t1z, 0);
            float t2x = r.X0 + 6.0f, t2z = r.Z1 - 1.55f;                                // the second by the far window, clear of the street door
            r.LooseProp("lunch_table", t2x, t2z, 6);
            r.Anchor(p.Id, t1x + 0.9f, t1z + 1.25f, 230);                               // standing off the first table's corner, on the street side, out of the way through
            r.Anchor("breakroom", t1x + 0.9f, t1z + 1.25f, 230);                        // the place the schedules name: the same spot, inside
            r.Anchor("breakroom_table", t1x + 0.33f, t1z - 0.45f, 0);                   // on a chair of the first table, back to the kitchenette
            r.Anchor("breakroom_table_across", t1x + 0.33f, t1z + 0.45f, 180);          // on the chair facing it

            // ---- Overhead: the sprinkler main and its heads, strip lights hung under the tiles, the clock, the horn ----
            float sy = r.Ceil - 0.14f, sz = r.Z0 + 4.3f;
            r.Pipe("paint_red_faded", new Vector3(r.X0, sy, sz), new Vector3(r.X1, sy, sz), 0.04f, 8);
            for (float x = r.X0 + 1.2f; x < r.X1 - 0.5f; x += 2.2f)
            {
                r.Pipe("paint_red_faded", new Vector3(x, sy, sz), new Vector3(x, sy - 0.14f, sz), 0.018f, 6);
                r.Prism("metal", new Vector3(x, sy - 0.17f, sz), 0.04f, 0.03f, 6);
            }
            ShopStrip(r, t1x, t1z, r.Ceil - 0.2f, 2);
            ShopStrip(r, t2x, t2z, r.Ceil - 0.2f, 1);                   // one tube out by the windows
            ShopStrip(r, kx, r.Z0 + 1.45f, r.Ceil - 0.2f, 2);
            r.Box("paint_white", dd1 + 0.9f, 2.3f, gz, dd1 + 1.22f, 2.62f, gz + 0.03f);                            // the clock
            r.Box("plain_dark", dd1 + 1.05f, 2.45f, gz + 0.03f, dd1 + 1.07f, 2.58f, gz + 0.034f);
            r.Box("metal", dd1 + 0.2f, 2.35f, gz, dd1 + 0.5f, 2.6f, gz + 0.22f);                                   // the PA horn

            // ---- The street wall: block inside round the glass and the door, sills, a radiator, the safety board ----
            WindowSills(r);
            var fholes = new List<Vector4>();
            float ftop = DoorHeight + 0.1f;
            foreach (var w in FrontGlass(r)) { fholes.Add(new Vector4(w.x, w.y, FrontSill(r), w.z)); ftop = Mathf.Max(ftop, w.z); r.Box("glass_pane", w.x, FrontSill(r), r.Z1 + 0.1f, w.y, w.z, r.Z1 + 0.12f); }
            fholes.Add(new Vector4(dx - DoorWidth * 0.5f - 0.05f, dx + DoorWidth * 0.5f + 0.05f, 0f, DoorHeight + 0.05f));
            AroundHoles(r.X0, r.X1, 0, r.Ceil, fholes, (x0, x1, y0, y1) => r.PanelBack("block_inside", x0, x1, y0, y1, r.Z1 - 0.012f, (x1 - x0) / 1.6f, (y1 - y0) / 1.6f));
            bool first = true;
            foreach (var w in FrontGlass(r))
            {
                if (first) Radiator(r, w.x + 0.2f, Mathf.Min(w.y - 0.2f, w.x + 1.4f), r.Z1, -1f);
                first = false;
            }
            float sbx = dx + DoorWidth * 0.5f + 0.12f;                                   // DAYS SINCE A LOST-TIME ACCIDENT, by the door
            r.Box("sign_white", sbx, 1.35f, r.Z1 - 0.03f, sbx + 0.5f, 2.0f, r.Z1 - 0.012f);
            r.Box("sign_green", sbx + 0.03f, 1.85f, r.Z1 - 0.034f, sbx + 0.47f, 1.97f, r.Z1 - 0.03f);
            r.Box("plain_dark", sbx + 0.14f, 1.45f, r.Z1 - 0.034f, sbx + 0.36f, 1.75f, r.Z1 - 0.03f);
            r.Anchors.RemoveAll(a => a.Name == p.Id + "_inside");
            r.Anchor(p.Id + "_inside", dx, r.Z1 - 1.5f, 185);                            // in at the door, on open floor: the first table ahead, the office glass to one side
        }

        // ---- Birchwood House: the day room, the front desk, and the east wing's three rooms ----

        static void CareHome(Room r)
        {
            string id = r.P.Id;
            // Front desk, facing the door.
            float d0 = r.Door + 1.6f, d1 = r.Door + 4.4f, dz = r.Z1 - 4.2f;
            Counter(r, d0, dz - 0.3f, d1, dz + 0.3f, "wood");
            r.Prop("register", d0 + 0.5f, dz, 0, 1.05f);
            r.Prop("filing_cabinet", d1 - 0.4f, dz - 1.9f, 0);
            r.PanelFront("poster_notice", r.Door + 2.4f, r.Door + 3.6f, 1.2f, 2.1f, r.Z0 + 0.02f);
            r.Anchor(id, (d0 + d1) * 0.5f, dz - 1.0f, 0);
            r.Anchor(id + "_desk_front", (d0 + d1) * 0.5f, dz + 1.2f, 180);
            r.Prop("waiting_chairs", r.Door - 2.6f, r.Z1 - 0.45f, 180);

            // Day room: the west half. Chairs round the television, a card table, the piano nobody plays.
            float w = r.X0;
            r.Prop("tv", w + 0.45f, r.MidZ, 90);
            r.Prop("sofa", w + 3.6f, r.MidZ, 270);
            r.Prop("armchair", w + 2.6f, r.MidZ + 2.3f, 225);
            r.Prop("armchair", w + 2.6f, r.MidZ - 2.3f, 315);
            r.Prop("armchair", w + 5.6f, r.Z1 - 0.8f, 180);
            r.Prop("armchair", w + 7.0f, r.Z1 - 0.8f, 180);
            r.Prop("piano", w + 5.5f, r.Z0 + 0.7f, 0);
            r.Prop("lunch_table", w + 8.6f, r.Z0 + 3.2f, 0);
            r.Prop("plant", w + 0.5f, r.Z0 + 0.5f, 0);
            r.Prop("wheelchair", w + 1.0f, r.Z1 - 1.0f, 135);
            r.Prop("card_catalog", w + 2.2f, r.Z0 + 0.4f, 0);
            r.PanelSide("poster_calendar", w + 0.02f, r.MidZ + 2.6f, r.MidZ + 3.3f, 1.3f, 2.2f, true);
            r.Anchor(id + "_dayroom", w + 6.0f, r.MidZ, 270);
            r.Anchor(id + "_tv", w + 2.0f, r.MidZ, 270);
            r.Anchor(id + "_piano", w + 5.5f, r.Z0 + 1.9f, 180);
            r.Anchor(id + "_table", w + 8.6f, r.Z0 + 5.0f, 180);
            r.Anchor(id + "_window", w + 6.3f, r.Z1 - 2.0f, 0);

            // East wing: a corridor along the front, three rooms off it.
            float xw = r.Door + 5.0f, zc = r.Z1 - 3.4f;
            r.Box("wall_inside", xw - 0.07f, 0, r.Z0, xw + 0.07f, r.Ceil, r.Z1 - 3.0f);
            r.Box("wall_inside", xw - 0.07f, 0, r.Z1 - 1.5f, xw + 0.07f, r.Ceil, r.Z1);
            r.Box("wall_inside", xw - 0.07f, 2.2f, r.Z1 - 3.0f, xw + 0.07f, r.Ceil, r.Z1 - 1.5f);
            r.HangDoor(xw, r.Z1 - 2.25f, 90, 1.46f, 2.17f);                    // a pair of doors into the wing
            int rooms = 3;
            float rw = (r.X1 - xw) / rooms;
            for (int i = 0; i < rooms; i++)
            {
                float x0 = xw + i * rw, x1 = x0 + rw, gap = (x0 + x1) * 0.5f + 0.5f;
                r.Box("wall_inside", x0, 0, zc - 0.07f, gap - 0.65f, r.Ceil, zc + 0.07f);
                r.Box("wall_inside", gap + 0.65f, 0, zc - 0.07f, x1, r.Ceil, zc + 0.07f);
                r.Box("wall_inside", gap - 0.65f, 2.2f, zc - 0.07f, gap + 0.65f, r.Ceil, zc + 0.07f);
                r.HangDoor(gap, zc, 0, 1.26f, 2.17f);
                if (i > 0) r.Box("wall_inside", x0 - 0.07f, 0, r.Z0, x0 + 0.07f, r.Ceil, zc);
                r.Prop("hospital_bed", x0 + 0.7f, r.Z0 + 1.2f, 90);
                r.Prop("armchair", x1 - 0.7f, r.Z0 + 3.6f, 270);
                r.PanelFront(i == 1 ? "poster_calendar" : "win_2", x0 + 1.9f, x0 + 2.7f, 1.1f, 2.1f, r.Z0 + 0.02f);
                r.Anchor(id + "_room_" + (i + 1), x0 + 2.15f, r.Z0 + 1.6f, 270);
                r.Anchor(id + "_room_" + (i + 1) + "_door", gap, zc + 1.2f, 180);
            }
            r.Prop("wheelchair", r.X1 - 0.6f, r.Z1 - 0.9f, 250);
            r.Anchor(id + "_east_wing", xw + 1.5f, r.Z1 - 2.2f, 90);
        }

        // ---- Trimmings on the outside ----

        /// <summary>A small roof over a house door, on two posts.</summary>
        static void Porch(MeshBuilder mb, float cx, float curb)
        {
            mb.Box("roof", new Vector3(cx - 1.15f, 2.55f, 0), new Vector3(cx + 1.15f, 2.67f, 1.0f));
            mb.Box("trim", new Vector3(cx - 1.15f, 2.45f, 0.9f), new Vector3(cx + 1.15f, 2.55f, 1.0f));
            foreach (float x in new[] { cx - 1.05f, cx + 0.97f }) mb.Box("trim", new Vector3(x, 0, 0.88f), new Vector3(x + 0.08f, 2.45f, 0.96f));
            mb.Box("concrete", new Vector3(cx - 0.9f, -curb, 0), new Vector3(cx + 0.9f, 0.04f, 0.5f));
        }

        static void Chimney(MeshBuilder mb, BuildingPlan p, float h, float rise)
        {
            float hw = p.Width * 0.5f;
            float x = (Pick(p.Width, p.Depth, h, 2) == 0 ? -1f : 1f) * hw * 0.5f, z = -p.Depth * (0.3f + 0.1f * Pick(p.Depth, h, p.Width, 4));
            mb.Box("brick_red", new Vector3(x - 0.3f, h + rise * 0.35f, z - 0.3f), new Vector3(x + 0.3f, h + rise + 0.6f, z + 0.3f));
            mb.Box("trim_dark", new Vector3(x - 0.35f, h + rise + 0.6f, z - 0.35f), new Vector3(x + 0.35f, h + rise + 0.68f, z + 0.35f));
        }

        /// <summary>Iron balconies and ladders down one bay of a walk-up.</summary>
        static void FireEscape(MeshBuilder mb, float hw, float groundH, float upperH, int storeys, float bw, int bays)
        {
            int bay = Mathf.Clamp(bays - 2, 0, bays - 1);
            float x0 = -hw + bay * bw + 0.15f, x1 = x0 + bw - 0.3f;
            for (int s = 1; s < storeys; s++)
            {
                float y = groundH + (s - 1) * upperH + 0.72f;
                mb.Box("metal_dark", new Vector3(x0, y, 0), new Vector3(x1, y + 0.05f, 0.95f));
                mb.Box("metal_dark", new Vector3(x0, y + 0.9f, 0.91f), new Vector3(x1, y + 0.95f, 0.95f));
                mb.Box("metal_dark", new Vector3(x0, y + 0.45f, 0.92f), new Vector3(x1, y + 0.48f, 0.95f));
                foreach (float x in new[] { x0, x1 - 0.04f })
                {
                    mb.Box("metal_dark", new Vector3(x, y, 0.91f), new Vector3(x + 0.04f, y + 0.95f, 0.95f));
                    mb.Box("metal_dark", new Vector3(x, y + 0.9f, 0), new Vector3(x + 0.04f, y + 0.95f, 0.95f));
                }
                if (s + 1 < storeys)
                {
                    mb.Beam("metal_dark", new Vector3(x1 - 0.35f, y + 0.05f, 0.55f), new Vector3(x0 + 0.35f, y + upperH, 0.55f), 0.06f);
                    mb.Beam("metal_dark", new Vector3(x1 - 0.35f, y + 0.05f, 0.2f), new Vector3(x0 + 0.35f, y + upperH, 0.2f), 0.06f);
                }
            }
            float top = groundH + 0.72f;
            foreach (float x in new[] { x0 + 0.2f, x0 + 0.6f }) mb.Box("metal_dark", new Vector3(x, 2.7f, 0.8f), new Vector3(x + 0.04f, top, 0.84f));
            for (float y = 2.8f; y < top; y += 0.3f) mb.Box("metal_dark", new Vector3(x0 + 0.2f, y, 0.8f), new Vector3(x0 + 0.64f, y + 0.03f, 0.84f));
        }
    }
}
