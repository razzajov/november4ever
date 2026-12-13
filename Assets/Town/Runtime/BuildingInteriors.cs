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
            public float MidX { get { return (X0 + X1) * 0.5f; } }
            public float MidZ { get { return (Z0 + Z1) * 0.5f; } }
            public void Prop(string kind, float x, float z, float yaw, float y = 0) { Props.Add(new LocalProp(kind, new Vector3(x, y, z), yaw)); }
            public void Anchor(string name, float x, float z, float yaw) { Anchors.Add(new LocalAnchor(name, new Vector3(x, 0, z), yaw)); }
            public void Box(string mat, float x0, float y0, float z0, float x1, float y1, float z1) { Mb.Box(mat, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1)); }
            /// <summary>A door hung in an opening in an inside wall: yaw 0 for a wall running along x, 90 for one along z.</summary>
            public void HangDoor(float x, float z, float yaw, float width, float height, string mat = "door_flat") { DoorLeaf(Mb, new Vector3(x, 0, z), yaw, width, height, mat); }
            /// <summary>A light fitting for the lighting to light from: see LocalLight for the kinds. y is the bulb's height.</summary>
            public void Light(string kind, float x, float y, float z, float yaw = 0) { Fixture(Mb, kind, new Vector3(x, y, z), yaw); }
        }

        static string FloorOf(string interior)
        {
            switch (interior)
            {
                case "library": case "annex": return "carpet";
                case "hardware": case "bar": return "floorboards";
                case "garage": return "garage_floor";
                default: return "lino";
            }
        }

        static string WallOf(string interior)
        {
            switch (interior)
            {
                case "bar": return "panelling";
                case "garage": case "breakroom": return "block_inside";
                case "laundromat": case "annex": return "wall_green";
                default: return "wall_inside";
            }
        }

        static void Shell(Room r, string floor, string wall)
        {
            var mb = r.Mb;
            mb.Quad(floor, new Vector3(r.X0, 0.004f, r.Z0), new Vector3(r.X0, 0.004f, r.Z1), new Vector3(r.X1, 0.004f, r.Z1), new Vector3(r.X1, 0.004f, r.Z0));
            mb.Box("ceiling", new Vector3(r.X0, r.Ceil, r.Z0), new Vector3(r.X1, r.Ceil + 0.2f, r.Z1));
            mb.QuadFacing(wall, new Vector3(r.X0 + 0.01f, 0, r.Z0), new Vector3(r.X0 + 0.01f, r.Ceil, r.Z0), new Vector3(r.X0 + 0.01f, r.Ceil, r.Z1), new Vector3(r.X0 + 0.01f, 0, r.Z1), Vector3.right);
            mb.QuadFacing(wall, new Vector3(r.X1 - 0.01f, 0, r.Z0), new Vector3(r.X1 - 0.01f, r.Ceil, r.Z0), new Vector3(r.X1 - 0.01f, r.Ceil, r.Z1), new Vector3(r.X1 - 0.01f, 0, r.Z1), Vector3.left);
            mb.QuadFacing(wall, new Vector3(r.X0, 0, r.Z0 + 0.01f), new Vector3(r.X0, r.Ceil, r.Z0 + 0.01f), new Vector3(r.X1, r.Ceil, r.Z0 + 0.01f), new Vector3(r.X1, 0, r.Z0 + 0.01f), Vector3.forward);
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
                case "bar": Bar(r); break;
                case "garage": GarageRoom(r); break;
                case "breakroom": Breakroom(r); break;
                case "care_home": CareHome(r); break;
                default: return false;
            }
            CeilingLights(r.Mb, r.X0, r.X1, r.Z0, r.Z1, r.Ceil);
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
            r.Mb.PanelSide(picture, x + depth + (leftWall ? 0.005f : -0.005f), z0, z1, 0.08f, height, leftWall, tiles);
        }

        static void WallShelfBack(Room r, string picture, float x0, float x1, float height = 2.1f)
        {
            r.Box("trim_dark", x0, 0, r.Z0, x1, height, r.Z0 + 0.35f);
            float tiles = Mathf.Max(1f, Mathf.Round((x1 - x0) / 2.0f));
            r.Mb.PanelFront(picture, x0, x1, 0.08f, height, r.Z0 + 0.355f, tiles);
        }

        /// <summary>True where x is in front of the back door, which nothing may stand against.</summary>
        static bool NearBackDoor(Room r, float x, float clear = 1.15f) { return r.P.HasBackDoor && Mathf.Abs(x - r.P.BackDoor) < clear; }

        // ---- Wash-O-Mat ----

        static void Laundromat(Room r)
        {
            float zFront = r.Z1 - 2.6f;
            // Washers down the west wall, dryers across the back.
            for (float z = r.Z0 + 1.6f; z < zFront; z += 0.82f) r.Prop("washer", r.X0 + 0.45f, z, 90);
            for (float x = r.X0 + 1.9f; x < r.X1 - 2.2f; x += 1.02f) if (!NearBackDoor(r, x)) r.Prop("dryer", x, r.Z0 + 0.5f, 0);
            r.Prop("vending", r.X1 - 0.5f, r.Z0 + 1.0f, 270);
            // Folding table down the middle.
            float tx = r.MidX - 0.3f, tz0 = r.Z0 + 3.2f, tz1 = Mathf.Min(tz0 + 3.0f, zFront - 0.6f);
            r.Box("counter_top", tx - 0.42f, 0.86f, tz0, tx + 0.42f, 0.9f, tz1);
            foreach (float z in new[] { tz0 + 0.1f, tz1 - 0.16f })
                foreach (float x in new[] { tx - 0.38f, tx + 0.32f }) r.Box("steel", x, 0, z, x + 0.06f, 0.86f, z + 0.06f);
            r.Prop("laundry_cart", tx + 1.2f, tz0 + 0.4f, 20);
            r.Prop("laundry_cart", r.X0 + 1.7f, zFront + 0.6f, 100);
            // Chairs along the east wall, and the notice board over them.
            float cz = Mathf.Clamp(r.MidZ + 0.6f, r.Z0 + 3.5f, r.Z1 - 2.6f);
            r.Prop("waiting_chairs", r.X1 - 0.45f, cz, 270);
            r.Mb.PanelSide("poster_notice", r.X1 - 0.02f, cz - 0.6f, cz + 0.6f, 1.3f, 2.2f, false);
            r.Mb.PanelSide("poster_prices", r.X0 + 0.02f, zFront + 0.5f, zFront + 1.5f, 1.3f, 2.1f, true);
            r.Anchor(r.P.Id, tx + 1.3f, tz1 + 0.4f, 270);
            r.Anchor(r.P.Id + "_machines", r.X0 + 1.5f, r.Z0 + 3.0f, 270);
            r.Anchor(r.P.Id + "_table", tx - 1.1f, (tz0 + tz1) * 0.5f, 90);
            r.Anchor(r.P.Id + "_chairs", r.X1 - 1.4f, cz, 90);
        }

        // ---- Kessler's Hardware ----

        static void Hardware(Room r)
        {
            // Back room behind a partition, open at the east end.
            float zk = r.Z0 + 3.3f, px1 = r.X1 - 1.5f;
            r.Box("wall_inside", r.X0, 0, zk - 0.07f, px1, r.Ceil, zk + 0.07f);
            r.Prop("crates", r.X0 + 0.9f, r.Z0 + 0.8f, 0);
            r.Prop("pallets", r.X0 + 2.5f, r.Z0 + 0.8f, 0);
            // Counter along the east wall by the door, the till on it.
            float cx = r.X1 - 1.9f, cz0 = r.Z1 - 4.6f, cz1 = r.Z1 - 1.6f;
            Counter(r, cx - 0.3f, cz0, cx + 0.3f, cz1, "wood");
            r.Prop("register", cx, cz1 - 0.6f, 270, 1.05f);
            r.Mb.PanelSide("shelf_hardware", r.X1 - 0.02f, cz0 - 0.2f, cz1 + 0.4f, 0.9f, 2.2f, false, 2f);
            r.Anchor(r.P.Id, cx + 1.1f, (cz0 + cz1) * 0.5f, 270);
            r.Anchor(r.P.Id + "_counter", cx - 1.1f, (cz0 + cz1) * 0.5f, 90);
            // Aisles of shelving, running front to back.
            for (float x = r.X0 + 2.3f; x < cx - 2.6f; x += 2.5f)
            {
                if (Mathf.Abs(x - r.Door) < 0.9f) x += 0.6f;
                r.Prop("hardware_shelf", x, zk + 1.9f, 90);
                r.Prop("hardware_shelf", x, zk + 4.1f, 90);
            }
            WallShelfSide(r, "shelf_hardware", true, zk + 0.2f, r.Z1 - 1.0f);
            r.Mb.PanelFront("shelf_paint", r.X0 + 0.6f, px1 - 1.0f, 0.9f, 2.1f, zk + 0.075f, Mathf.Round((px1 - r.X0 - 1.6f) / 2.4f));
        }

        // ---- Corbin County Annex: the counter, the waiting chairs, and the clinic room ----

        static void Annex(Room r)
        {
            float xp = r.X1 - 5.2f, zc = r.Z1 - 4.4f;
            // Clinic: a room in the east corner with its doorway toward the front.
            r.Box("wall_green", xp - 0.07f, 0, r.Z0, xp + 0.07f, r.Ceil, r.Z1 - 3.4f);
            r.Box("wall_green", xp, 0, r.Z1 - 3.47f, r.X1 - 1.4f, r.Ceil, r.Z1 - 3.33f);
            // Its door: a wide one, for a wheelchair, under a lintel.
            r.Box("wall_green", r.X1 - 1.4f, 2.2f, r.Z1 - 3.47f, r.X1, r.Ceil, r.Z1 - 3.33f);
            r.HangDoor(r.X1 - 0.7f, r.Z1 - 3.4f, 0, 1.18f, 2.17f);
            r.Prop("exam_table", r.X1 - 0.6f, r.Z0 + 2.2f, 270);
            r.Prop("office_desk", xp + 1.0f, r.Z0 + 0.6f, 0);
            r.Prop("filing_cabinet", xp + 2.4f, r.Z0 + 0.4f, 0);
            r.Mb.PanelSide("poster_health", xp + 0.08f, r.Z0 + 3.0f, r.Z0 + 3.9f, 1.2f, 2.1f, true);
            r.Anchor("clinic", xp + 1.3f, r.Z0 + 2.0f, 180);
            r.Anchor("clinic_patient", r.X1 - 1.6f, r.Z0 + 2.2f, 90);
            r.Anchor("clinic_door", r.X1 - 0.75f, r.Z1 - 2.4f, 180);
            // Public counter across the west part, a gap at the wall for staff.
            Counter(r, r.X0 + 1.3f, zc - 0.3f, xp - 0.07f, zc + 0.3f, "wood");
            r.Box("glass_screen", r.X0 + 1.3f, 1.05f, zc - 0.02f, xp - 0.07f, 1.12f, zc + 0.02f);
            for (float x = r.X0 + 1.3f; x <= xp; x += 1.5f) r.Box("trim_dark", x - 0.03f, 1.05f, zc - 0.03f, x + 0.03f, 2.0f, zc + 0.03f);
            r.Box("trim_dark", r.X0 + 1.3f, 1.97f, zc - 0.03f, xp - 0.07f, 2.03f, zc + 0.03f);
            float cmid = (r.X0 + 1.3f + xp) * 0.5f;
            r.Prop("office_desk", r.X0 + 2.6f, r.Z0 + 0.6f, 0);
            r.Prop("office_desk", r.X0 + 5.2f, r.Z0 + 0.6f, 0);
            for (float x = r.X0 + 7.2f; x < xp - 0.5f; x += 0.55f) if (!NearBackDoor(r, x, 1.0f)) r.Prop("filing_cabinet", x, r.Z0 + 0.4f, 0);
            r.Mb.PanelFront("poster_calendar", r.X0 + 3.6f, r.X0 + 4.3f, 1.3f, 2.2f, r.Z0 + 0.02f);
            r.Anchor(r.P.Id, cmid, zc - 1.0f, 0);
            r.Anchor(r.P.Id + "_counter", cmid, zc + 1.2f, 180);
            // Waiting chairs under the front windows, away from the door.
            float side = r.Door > cmid ? -1f : 1f;
            float wx = Mathf.Clamp(r.Door + side * 3.6f, r.X0 + 1.6f, xp - 1.6f);
            r.Prop("waiting_chairs", wx, r.Z1 - 0.45f, 180);
            r.Prop("water_cooler", r.X0 + 0.4f, r.Z1 - 0.5f, 90);
            r.Prop("plant", xp - 0.6f, zc + 0.9f, 0);
            r.Mb.PanelSide("poster_notice", r.X0 + 0.02f, zc + 1.2f, zc + 2.4f, 1.2f, 2.1f, true);
            r.Anchor(r.P.Id + "_waiting", wx, r.Z1 - 1.3f, 180);
        }

        // ---- Sunny's Corner Market ----

        static void Bodega(Room r)
        {
            float side = r.Door > r.MidX ? -1f : 1f;
            float c0 = r.Door + side * 1.3f, c1 = Mathf.Clamp(r.Door + side * 4.2f, r.X0 + 0.6f, r.X1 - 0.6f), cz = r.Z1 - 2.3f;
            Counter(r, Mathf.Min(c0, c1), cz - 0.3f, Mathf.Max(c0, c1), cz + 0.3f);
            r.Prop("register", c0 + side * 0.6f, cz, 0, 1.05f);
            float cm = (c0 + c1) * 0.5f;
            r.Anchor(r.P.Id, cm, cz + 1.0f, 180);
            r.Anchor(r.P.Id + "_counter", cm, cz - 1.1f, 0);
            r.Mb.PanelBack("shelf_cigarettes", Mathf.Min(c0, c1) + 0.3f, Mathf.Max(c0, c1) - 0.3f, 1.3f, 2.3f, r.Z1 - 0.02f);
            // Drinks coolers across the back, two aisles of shelves.
            for (float x = r.X0 + 0.75f; x < r.X1 - 0.7f; x += 1.35f) r.Prop("cooler", x, r.Z0 + 0.45f, 0);
            foreach (float z in new[] { r.Z0 + 2.9f, r.Z0 + 4.9f })
                foreach (float x in new[] { r.MidX - 1.0f, r.MidX + 1.0f }) r.Prop("grocery_shelf", x, z, 0);
            WallShelfSide(r, "shelf_grocery", side > 0 ? false : true, r.Z0 + 1.6f, cz - 1.4f);
            r.Prop("magazine_rack", side > 0 ? r.X0 + 0.4f : r.X1 - 0.4f, r.Z0 + 3.9f, side > 0 ? 90 : 270);
            r.Prop("atm", Mathf.Clamp(r.Door - side * 2.2f, r.X0 + 0.5f, r.X1 - 0.5f), r.Z1 - 0.5f, 180);
            r.Anchor(r.P.Id + "_coolers", r.MidX, r.Z0 + 1.7f, 180);
        }

        // ---- The Millrace ----

        static void Bar(Room r)
        {
            // The bar down the west side, bottles behind it.
            float bx = r.X0 + 2.3f, bz0 = r.Z0 + 1.6f, bz1 = r.Z1 - 3.2f;
            Counter(r, bx - 0.3f, bz0, bx + 0.3f, bz1, "panelling");
            r.Box("steel", bx + 0.3f, 0.22f, bz0 + 0.1f, bx + 0.36f, 0.27f, bz1 - 0.1f);     // foot rail
            for (float z = bz0 + 1.2f; z < bz1 - 0.8f; z += 2.4f) r.Prop("back_bar", r.X0 + 0.28f, z, 90);
            for (float z = bz0 + 0.5f; z < bz1 - 0.2f; z += 0.85f) r.Prop("bar_stool", bx + 0.75f, z, 270);
            r.Box("metal_dark", bx - 0.12f, 1.05f, r.MidZ - 0.2f, bx + 0.02f, 1.4f, r.MidZ + 0.2f);   // beer taps
            r.Anchor(r.P.Id, bx - 1.05f, r.MidZ, 90);
            r.Anchor(r.P.Id + "_counter", bx + 1.5f, r.MidZ, 270);
            r.Anchor(r.P.Id + "_stool", bx + 1.4f, bz0 + 1.4f, 270);
            // Pool table at the back, the machines against the back wall.
            float tx = r.X1 - 3.4f, tz = r.Z0 + 3.0f;
            r.Prop("pool_table", tx, tz, 0);
            r.Box("light", tx - 0.5f, r.Ceil - 0.9f, tz - 0.12f, tx + 0.5f, r.Ceil - 0.82f, tz + 0.12f);
            r.Box("metal_dark", tx - 0.01f, r.Ceil - 0.82f, tz - 0.01f, tx + 0.01f, r.Ceil, tz + 0.01f);
            r.Light("pendant", tx, r.Ceil - 0.95f, tz);
            r.Anchor(r.P.Id + "_pool", tx - 1.9f, tz, 90);
            r.Prop("jukebox", r.X0 + 4.4f, r.Z0 + 0.5f, 0);
            r.Prop("arcade", r.X0 + 5.6f, r.Z0 + 0.45f, 0);
            r.Prop("tv", r.X0 + 7.0f, r.Z0 + 0.45f, 0);
            r.Mb.PanelSide("poster_beer", r.X1 - 0.02f, tz - 0.7f, tz + 0.7f, 1.3f, 2.2f, false);
            // Booths under the front windows, clear of the door.
            bool anchored = false;
            for (float x = bx + 1.6f; x + 1.9f < r.X1; x += 2.05f)
            {
                if (x < r.Door + 1.5f && x + 1.9f > r.Door - 1.5f) continue;
                Booth(r.Mb, x, r.Z1);
                if (!anchored) { r.Anchor(r.P.Id + "_booth", x + 0.95f, r.Z1 - 1.9f, 0); anchored = true; }
            }
        }

        // ---- Dale's Auto and Parts ----

        static void GarageRoom(Room r)
        {
            // Office in the corner by the door: a low partition, a desk, somewhere to wait.
            float side = r.Door > r.MidX ? 1f : -1f;
            float wallX = side > 0 ? r.X1 : r.X0, ox = r.Door - side * 1.6f;
            r.Box("block_inside", Mathf.Min(ox, ox - side * 0.14f), 0, r.Z1 - 4.6f, Mathf.Max(ox, ox - side * 0.14f), 1.2f, r.Z1 - 1.4f);
            r.Prop("office_desk", wallX - side * 1.3f, r.Z1 - 4.2f, 0);
            r.Prop("filing_cabinet", wallX - side * 0.35f, r.Z1 - 2.6f, side > 0 ? 270 : 90);
            r.Mb.PanelSide("poster_calendar", wallX - side * 0.02f, r.Z1 - 3.6f, r.Z1 - 2.9f, 1.4f, 2.3f, side < 0);
            r.Anchor(r.P.Id + "_office", wallX - side * 1.4f, r.Z1 - 3.0f, 180);
            // Two bays: one car up on the lift, one on the floor with its bonnet to the back wall.
            float span = Mathf.Abs(ox - (side > 0 ? r.X0 : r.X1));
            float b1 = (side > 0 ? r.X0 : r.X1) + side * span * 0.28f, b2 = (side > 0 ? r.X0 : r.X1) + side * span * 0.72f;
            r.Prop("car_lift", b1, r.MidZ - 0.5f, 90);
            r.Prop("car", b2, r.MidZ - 0.3f, 90);
            r.Prop("tool_chest", (b1 + b2) * 0.5f, r.Z0 + 0.5f, 0);
            r.Prop("workbench", b1 - side * 1.2f, r.Z0 + 0.5f, 0);
            r.Prop("tyre_stack", b2 + side * 1.6f, r.Z0 + 0.6f, 0);
            r.Prop("tyre_stack", b2 + side * 2.5f, r.Z0 + 0.6f, 40);
            r.Prop("oil_drum", (side > 0 ? r.X0 : r.X1) + side * 0.5f, r.Z0 + 0.5f, 0);
            r.Prop("oil_drum", (side > 0 ? r.X0 : r.X1) + side * 0.5f, r.Z0 + 1.3f, 0);
            WallShelfBack(r, "shelf_parts", b2 - 1.2f, b2 + 1.2f);
            r.Anchor(r.P.Id, (b1 + b2) * 0.5f, r.MidZ, side > 0 ? 270 : 90);
            r.Anchor(r.P.Id + "_bay", b2, r.Z1 - 2.2f, 180);
        }

        // ---- Tri-County Freight breakroom ----

        static void Breakroom(Room r)
        {
            r.Prop("lunch_table", r.MidX, r.MidZ - 0.4f, 0);
            r.Prop("lockers", r.X0 + 0.3f, r.Z0 + 1.4f, 90);
            r.Prop("lockers", r.X0 + 0.3f, r.Z0 + 2.7f, 90);
            r.Prop("fridge", r.X0 + 1.4f, r.Z0 + 0.45f, 0);
            float k0 = r.X0 + 2.3f, k1 = r.X1 - 1.4f;
            Counter(r, k0, r.Z0, k1, r.Z0 + 0.6f, "wall_inside");
            r.Prop("coffee_machine", k0 + 0.6f, r.Z0 + 0.3f, 0, 1.05f);
            r.Prop("vending", r.X1 - 0.5f, r.Z0 + 0.6f, 270);
            r.Mb.PanelSide("poster_notice", r.X1 - 0.02f, r.MidZ - 0.3f, r.MidZ + 0.9f, 1.2f, 2.1f, false);
            r.Anchor(r.P.Id, r.MidX + 1.6f, r.MidZ - 0.4f, 270);
            r.Anchor("breakroom_table", r.MidX - 1.6f, r.MidZ - 0.4f, 90);
            r.Anchor("breakroom_counter", (k0 + k1) * 0.5f, r.Z0 + 1.4f, 180);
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
            r.Mb.PanelFront("poster_notice", r.Door + 2.4f, r.Door + 3.6f, 1.2f, 2.1f, r.Z0 + 0.02f);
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
            r.Mb.PanelSide("poster_calendar", w + 0.02f, r.MidZ + 2.6f, r.MidZ + 3.3f, 1.3f, 2.2f, true);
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
                r.Mb.PanelFront(i == 1 ? "poster_calendar" : "win_2", x0 + 1.9f, x0 + 2.7f, 1.1f, 2.1f, r.Z0 + 0.02f);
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
