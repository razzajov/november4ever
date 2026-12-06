using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    public sealed class BuildingPlan
    {
        public string Id;
        public float Width = 12, Depth = 10, Height = 6;
        /// <summary>"shop", "house" or "civic".</summary>
        public string Style = "shop";
        public string Wall = "brick_red";
        public bool Enterable;
        public string Interior = "empty";
        public string Sign;
        public string SignMat = "sign_white";
        public string Awning;
        /// <summary>Empty premises: some windows are boarded up.</summary>
        public bool Vacant;
        public float Curb = 0.15f;
        /// <summary>Door centres in building space. The first is the main door.</summary>
        public List<float> Doors = new List<float>();
        /// <summary>Anchor names for the doors, same order. Empty entries get no anchor.</summary>
        public List<string> DoorAnchors = new List<string>();
        /// <summary>More named points: at the back of the room when it can be entered, otherwise at the door.</summary>
        public List<string> ExtraAnchors = new List<string>();
        /// <summary>"steeple" adds a tower and spire.</summary>
        public string Feature;
    }

    public struct LocalAnchor
    {
        public string Name; public Vector3 Position; public float Yaw;
        public LocalAnchor(string name, Vector3 position, float yaw) { Name = name; Position = position; Yaw = yaw; }
    }

    public struct SignLabel
    {
        public string Text; public Vector3 Position; public float Height; public float MaxWidth; public Color Color;
    }

    /// <summary>
    /// Builds one building from bays, in its own space: the front faces +Z on the plane z = 0,
    /// x runs along the frontage, y = 0 is sidewalk level. A bay is the kit unit: a slice of wall
    /// with one opening. Finished art replaces whole buildings through the TownKit, and later bays.
    /// </summary>
    public static class BuildingBuilder
    {
        public const float Wall = 0.25f;
        public const float DoorWidth = 1.4f;
        public const float DoorHeight = 2.3f;

        enum Fill { Glass, Door, OpenDoor, OpenWindow }

        public static void Build(MeshBuilder mb, BuildingPlan p, System.Random rng, List<LocalAnchor> anchors, List<SignLabel> signs)
        {
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height;
            int storeys = Mathf.Max(1, Mathf.RoundToInt(h / 3.1f));
            float unit = h / (1.13f + (storeys - 1));
            float groundH = unit * 1.13f, upperH = unit;
            bool house = p.Style == "house", civic = p.Style == "civic";
            if (p.Doors.Count == 0) p.Doors.Add(0);
            if (p.Style == "warehouse") { Warehouse(mb, p, rng, anchors, signs); return; }

            // Foundation, so the building meets the lot ground whatever the curb height.
            mb.Box("concrete", new Vector3(-hw, -p.Curb - 0.4f, -d), new Vector3(hw, 0, 0));

            // ---- Ground floor bays ----
            int bays = Mathf.Max(2, Mathf.RoundToInt(p.Width / 3.4f));
            float bw = p.Width / bays;
            float headroom = storeys == 1 ? 1.0f : 0.5f;
            float windowTop = Mathf.Min(2.7f, groundH - headroom);
            var doorOfBay = new int[bays];
            for (int i = 0; i < bays; i++) doorOfBay[i] = -1;
            for (int k = 0; k < p.Doors.Count; k++)
            {
                int bay = Mathf.Clamp(Mathf.FloorToInt((p.Doors[k] + hw) / bw), 0, bays - 1);
                if (doorOfBay[bay] < 0) doorOfBay[bay] = k;
            }
            for (int i = 0; i < bays; i++)
            {
                float x0 = -hw + i * bw, x1 = x0 + bw;
                int door = doorOfBay[i];
                if (door >= 0)
                {
                    float cx = Mathf.Clamp(p.Doors[door], x0 + DoorWidth * 0.5f + 0.2f, x1 - DoorWidth * 0.5f - 0.2f);
                    p.Doors[door] = cx;
                    bool open = p.Enterable && door == 0;
                    Bay(mb, p.Wall, x0, x1, 0, groundH, cx - DoorWidth * 0.5f, cx + DoorWidth * 0.5f, 0, DoorHeight, open ? Fill.OpenDoor : Fill.Door, door == 0 ? "door" : "door_green");
                    if (house) mb.Box("roof", new Vector3(cx - 1.1f, 2.55f, 0), new Vector3(cx + 1.1f, 2.67f, 0.9f));
                }
                else if (house)
                {
                    float cx = (x0 + x1) * 0.5f;
                    Bay(mb, p.Wall, x0, x1, 0, groundH, cx - 0.6f, cx + 0.6f, 0.95f, Mathf.Min(2.35f, windowTop), Fill.Glass, null, PickGlass(p, rng, 0.25f));
                }
                else
                {
                    if (civic) mb.Box("stone", new Vector3(x0, 0, 0), new Vector3(x1, 0.5f, 0.08f));
                    float inset = civic ? Mathf.Max(0.5f, bw * 0.5f - 0.75f) : 0.35f;
                    float sill = civic ? 0.9f : 0.7f;
                    Bay(mb, p.Wall, x0, x1, 0, groundH, x0 + inset, x1 - inset, sill, windowTop, p.Enterable ? Fill.OpenWindow : Fill.Glass, null, p.Vacant && rng.NextDouble() < 0.5 ? "plywood" : "glass");
                }
            }

            // ---- Upper floors ----
            for (int s = 1; s < storeys; s++)
            {
                float y0 = groundH + (s - 1) * upperH, y1 = y0 + upperH;
                for (int i = 0; i < bays; i++)
                {
                    float x0 = -hw + i * bw, x1 = x0 + bw, cx = (x0 + x1) * 0.5f;
                    if (rng.NextDouble() < 0.12) { mb.Box(p.Wall, new Vector3(x0, y0, -Wall), new Vector3(x1, y1, 0)); continue; }
                    float half = civic ? 0.7f : 0.55f;
                    Bay(mb, p.Wall, x0, x1, y0, y1, cx - half, cx + half, y0 + 0.95f, y0 + Mathf.Min(2.3f, upperH - 0.4f), Fill.Glass, null, PickGlass(p, rng, 0.35f));
                }
            }

            // ---- Side and back walls ----
            mb.Box(p.Wall, new Vector3(-hw, 0, -d), new Vector3(-hw + Wall, h, -Wall));
            mb.Box(p.Wall, new Vector3(hw - Wall, 0, -d), new Vector3(hw, h, -Wall));
            mb.Box(p.Wall, new Vector3(-hw + Wall, 0, -d), new Vector3(hw - Wall, h, -d + Wall));

            // ---- Roof ----
            if (house)
            {
                float rise = p.Width * 0.30f, o = 0.35f, slope = rise / hw;
                mb.TriFacing(p.Wall, new Vector3(-hw, h, 0), new Vector3(hw, h, 0), new Vector3(0, h + rise, 0), Vector3.forward);
                mb.TriFacing(p.Wall, new Vector3(-hw, h, -d), new Vector3(hw, h, -d), new Vector3(0, h + rise, -d), Vector3.back);
                float ye = h - o * slope, yr = h + rise + 0.02f;
                mb.QuadFacing("roof", new Vector3(-hw - o, ye, o), new Vector3(0, yr, o), new Vector3(0, yr, -d - o), new Vector3(-hw - o, ye, -d - o), new Vector3(-1, 1, 0));
                mb.QuadFacing("roof", new Vector3(hw + o, ye, o), new Vector3(0, yr, o), new Vector3(0, yr, -d - o), new Vector3(hw + o, ye, -d - o), new Vector3(1, 1, 0));
                mb.QuadFacing("trim_dark", new Vector3(-hw - o, ye - 0.01f, o), new Vector3(0, yr - 0.01f, o), new Vector3(0, yr - 0.01f, -d - o), new Vector3(-hw - o, ye - 0.01f, -d - o), new Vector3(1, -1, 0));
                mb.QuadFacing("trim_dark", new Vector3(hw + o, ye - 0.01f, o), new Vector3(0, yr - 0.01f, o), new Vector3(0, yr - 0.01f, -d - o), new Vector3(hw + o, ye - 0.01f, -d - o), new Vector3(-1, -1, 0));
                if (rise > 1.7f)
                {
                    mb.Box("glass", new Vector3(-0.45f, h + 0.25f, -0.02f), new Vector3(0.45f, h + 1.05f, 0.02f));
                    mb.Box("trim", new Vector3(-0.55f, h + 1.05f, -0.02f), new Vector3(0.55f, h + 1.15f, 0.06f));
                }
            }
            else
            {
                mb.Box("roof_flat", new Vector3(-hw + Wall, h - 0.5f, -d + Wall), new Vector3(hw - Wall, h - 0.38f, -Wall));
                mb.Box(civic ? "stone" : "trim", new Vector3(-hw - 0.06f, h - 0.14f, -0.04f), new Vector3(hw + 0.06f, h + 0.06f, 0.14f));
                if (p.Feature == "steeple")
                {
                    mb.Box(p.Wall, new Vector3(-2.2f, h, -4.6f), new Vector3(2.2f, h + 9f, -0.2f));
                    mb.Prism("roof", new Vector3(0, h + 9f, -2.4f), 3.1f, 9f, 4, 0.1f);
                }
            }

            // ---- Awning and sign ----
            if (!string.IsNullOrEmpty(p.Awning) && !house)
            {
                float yt = windowTop + 0.28f, yb = yt - 0.42f, ax = hw - 0.2f;
                mb.QuadFacing(p.Awning, new Vector3(-ax, yt, 0), new Vector3(ax, yt, 0), new Vector3(ax, yb, 1.0f), new Vector3(-ax, yb, 1.0f), new Vector3(0, 1, 1));
                mb.QuadFacing(p.Awning, new Vector3(-ax, yt - 0.01f, 0), new Vector3(ax, yt - 0.01f, 0), new Vector3(ax, yb - 0.01f, 1.0f), new Vector3(-ax, yb - 0.01f, 1.0f), new Vector3(0, -1, -1));
                mb.Box(p.Awning, new Vector3(-ax, yb - 0.2f, 0.98f), new Vector3(ax, yb, 1.01f));
            }
            if (!string.IsNullOrEmpty(p.Sign))
            {
                float y0 = storeys == 1 ? h - 0.82f : groundH + 0.08f;
                if (house) y0 = Mathf.Min(y0, 2.75f);
                float y1 = y0 + 0.7f;
                float sw = Mathf.Min(p.Width - 0.8f, Mathf.Max(3f, p.Sign.Length * 0.42f + 1.2f));
                mb.Box(p.SignMat, new Vector3(-sw * 0.5f, y0, 0), new Vector3(sw * 0.5f, y1, 0.12f));
                bool light = p.SignMat == "sign_white";
                signs.Add(new SignLabel
                {
                    Text = p.Sign, Position = new Vector3(0, (y0 + y1) * 0.5f, 0.135f), Height = 0.42f, MaxWidth = sw - 0.5f,
                    Color = light ? new Color(0.16f, 0.15f, 0.15f) : new Color(0.88f, 0.86f, 0.78f),
                });
            }

            // ---- Door anchors ----
            for (int k = 0; k < p.Doors.Count; k++)
            {
                string name = k < p.DoorAnchors.Count ? p.DoorAnchors[k] : null;
                if (!string.IsNullOrEmpty(name)) anchors.Add(new LocalAnchor(name, new Vector3(p.Doors[k], 0, 1.0f), 0));
            }

            // ---- Interior ----
            if (!p.Enterable)
            {
                if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id, new Vector3(p.Doors[0], 0, 1.0f), 0));
                foreach (var extra in p.ExtraAnchors) anchors.Add(new LocalAnchor(extra, new Vector3(p.Doors[0], 0, 1.0f), 0));
                return;
            }
            float xi0 = -hw + Wall, xi1 = hw - Wall, zi0 = -d + Wall, zi1 = -Wall, ceil = Mathf.Min(groundH - 0.2f, h - 0.75f);
            string floor = p.Interior == "library" ? "carpet" : "lino";
            mb.Quad(floor, new Vector3(xi0, 0.004f, zi0), new Vector3(xi0, 0.004f, zi1), new Vector3(xi1, 0.004f, zi1), new Vector3(xi1, 0.004f, zi0));
            mb.Box("wall_inside", new Vector3(xi0, ceil, zi0), new Vector3(xi1, ceil + 0.2f, zi1));
            mb.QuadFacing("wall_inside", new Vector3(xi0 + 0.01f, 0, zi0), new Vector3(xi0 + 0.01f, ceil, zi0), new Vector3(xi0 + 0.01f, ceil, zi1), new Vector3(xi0 + 0.01f, 0, zi1), Vector3.right);
            mb.QuadFacing("wall_inside", new Vector3(xi1 - 0.01f, 0, zi0), new Vector3(xi1 - 0.01f, ceil, zi0), new Vector3(xi1 - 0.01f, ceil, zi1), new Vector3(xi1 - 0.01f, 0, zi1), Vector3.left);
            mb.QuadFacing("wall_inside", new Vector3(xi0, 0, zi0 + 0.01f), new Vector3(xi0, ceil, zi0 + 0.01f), new Vector3(xi1, ceil, zi0 + 0.01f), new Vector3(xi1, 0, zi0 + 0.01f), Vector3.forward);

            float dx = p.Doors[0];
            anchors.Add(new LocalAnchor(p.Id + "_inside", new Vector3(dx, 0, zi1 - 1.3f), 180));
            if (p.Interior == "diner") Diner(mb, p, anchors, xi0, xi1, zi0, zi1, ceil, dx);
            else if (p.Interior == "library") Library(mb, p, anchors, xi0, xi1, zi0, zi1, ceil, dx);
            else anchors.Add(new LocalAnchor(p.Id, new Vector3(dx, 0, (zi0 + zi1) * 0.5f), 0));
            for (int k = 0; k < p.ExtraAnchors.Count; k++)
                anchors.Add(new LocalAnchor(p.ExtraAnchors[k], new Vector3(Mathf.Clamp(dx + (k + 1) * 1.5f, xi0 + 1f, xi1 - 1f), 0, zi0 + 1.4f), 0));
        }

        /// <summary>A plain shed: blank walls, roll-up doors, a strip of high windows.</summary>
        static void Warehouse(MeshBuilder mb, BuildingPlan p, System.Random rng, List<LocalAnchor> anchors, List<SignLabel> signs)
        {
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height, dx = Mathf.Clamp(p.Doors[0], -hw + 1f, hw - 1f);
            p.Doors[0] = dx;
            mb.Box(p.Wall, new Vector3(-hw, -p.Curb - 0.4f, -d), new Vector3(hw, h, 0));
            mb.Box("metal_dark", new Vector3(-hw - 0.05f, h, -d - 0.05f), new Vector3(hw + 0.05f, h + 0.12f, 0.05f));
            mb.Box("door", new Vector3(dx - 0.5f, 0, 0), new Vector3(dx + 0.5f, 2.1f, 0.07f));
            int docks = Mathf.Max(1, Mathf.RoundToInt(p.Width / 9f));
            for (int i = 0; i < docks; i++)
            {
                float cx = -hw + (i + 0.5f) * p.Width / docks;
                if (Mathf.Abs(cx - dx) < 2.6f) continue;
                mb.Box("metal_dark", new Vector3(cx - 1.7f, 0, 0), new Vector3(cx + 1.7f, Mathf.Min(3.4f, h - 1.2f), 0.06f));
                if (h > 5.6f) mb.Box(rng.NextDouble() < 0.3 ? "plywood" : "glass_blind", new Vector3(cx - 1.5f, h - 1.7f, 0), new Vector3(cx + 1.5f, h - 0.9f, 0.04f));
            }
            if (!string.IsNullOrEmpty(p.Sign))
            {
                float sw = Mathf.Min(p.Width - 0.8f, Mathf.Max(3f, p.Sign.Length * 0.42f + 1.2f)), y0 = Mathf.Min(h - 1.0f, 3.7f);
                mb.Box(p.SignMat, new Vector3(dx - sw * 0.5f, y0, 0), new Vector3(dx + sw * 0.5f, y0 + 0.7f, 0.12f));
                bool light = p.SignMat == "sign_white";
                signs.Add(new SignLabel { Text = p.Sign, Position = new Vector3(dx, y0 + 0.35f, 0.135f), Height = 0.42f, MaxWidth = sw - 0.5f, Color = light ? new Color(0.16f, 0.15f, 0.15f) : new Color(0.88f, 0.86f, 0.78f) });
            }
            for (int k = 0; k < p.Doors.Count; k++)
            {
                string name = k < p.DoorAnchors.Count ? p.DoorAnchors[k] : null;
                if (!string.IsNullOrEmpty(name)) anchors.Add(new LocalAnchor(name, new Vector3(p.Doors[k], 0, 1.0f), 0));
            }
            if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id, new Vector3(dx, 0, 1.0f), 0));
            foreach (var extra in p.ExtraAnchors) anchors.Add(new LocalAnchor(extra, new Vector3(dx, 0, 1.0f), 0));
        }

        static string PickGlass(BuildingPlan p, System.Random rng, float blinds)
        {
            double r = rng.NextDouble();
            if (p.Vacant && r < 0.22) return "plywood";
            return r > 1.0 - blinds ? "glass_blind" : "glass";
        }

        /// <summary>One slice of front wall with one opening, built from boxes so it has real depth.</summary>
        static void Bay(MeshBuilder mb, string wall, float x0, float x1, float y0, float y1, float ox0, float ox1, float oy0, float oy1, Fill fill, string doorMat, string glass = "glass")
        {
            ox0 = Mathf.Max(ox0, x0 + 0.1f); ox1 = Mathf.Min(ox1, x1 - 0.1f);
            oy1 = Mathf.Min(oy1, y1 - 0.15f);
            if (ox1 - ox0 < 0.3f || oy1 - oy0 < 0.3f) { mb.Box(wall, new Vector3(x0, y0, -Wall), new Vector3(x1, y1, 0)); return; }
            mb.Box(wall, new Vector3(x0, y0, -Wall), new Vector3(ox0, y1, 0));
            mb.Box(wall, new Vector3(ox1, y0, -Wall), new Vector3(x1, y1, 0));
            mb.Box(wall, new Vector3(ox0, oy1, -Wall), new Vector3(ox1, y1, 0));
            mb.Box(wall, new Vector3(ox0, y0, -Wall), new Vector3(ox1, oy0, 0));
            mb.Box("trim", new Vector3(ox0 - 0.1f, oy1, -0.02f), new Vector3(ox1 + 0.1f, oy1 + 0.12f, 0.05f));
            bool isDoor = fill == Fill.Door || fill == Fill.OpenDoor;
            if (!isDoor) mb.Box("trim", new Vector3(ox0 - 0.1f, oy0 - 0.08f, -0.02f), new Vector3(ox1 + 0.1f, oy0, 0.08f));
            switch (fill)
            {
                case Fill.Glass:
                    mb.Box(glass, new Vector3(ox0, oy0, -0.16f), new Vector3(ox1, oy1, -0.10f));
                    if (glass != "plywood") Mullions(mb, ox0, ox1, oy0, oy1, -0.17f, -0.08f);
                    break;
                case Fill.Door:
                    mb.Box(doorMat ?? "door", new Vector3(ox0, oy0, -0.20f), new Vector3(ox1, oy1, -0.12f));
                    mb.Box("glass", new Vector3(ox0 + 0.3f, oy0 + 1.25f, -0.125f), new Vector3(ox1 - 0.3f, oy0 + 2.0f, -0.105f));
                    mb.Box("metal", new Vector3(ox1 - 0.2f, oy0 + 1.0f, -0.12f), new Vector3(ox1 - 0.12f, oy0 + 1.1f, -0.06f));
                    break;
                case Fill.OpenWindow:
                    Mullions(mb, ox0, ox1, oy0, oy1, -0.16f, -0.09f);
                    mb.Box("trim_dark", new Vector3(ox0, oy0, -0.16f), new Vector3(ox1, oy0 + 0.05f, -0.09f));
                    mb.Box("trim_dark", new Vector3(ox0, oy1 - 0.05f, -0.16f), new Vector3(ox1, oy1, -0.09f));
                    break;
            }
        }

        static void Mullions(MeshBuilder mb, float ox0, float ox1, float oy0, float oy1, float z0, float z1)
        {
            int panes = Mathf.Max(1, Mathf.RoundToInt((ox1 - ox0) / 1.3f));
            for (int i = 0; i <= panes; i++)
            {
                float x = Mathf.Lerp(ox0 + 0.025f, ox1 - 0.025f, i / (float)panes);
                mb.Box("trim_dark", new Vector3(x - 0.025f, oy0, z0), new Vector3(x + 0.025f, oy1, z1));
            }
        }

        // ---- Interior templates. Everything is under 0.9 m wide on top so nothing bakes as walkable. ----

        static void Diner(MeshBuilder mb, BuildingPlan p, List<LocalAnchor> anchors, float xi0, float xi1, float zi0, float zi1, float ceil, float dx)
        {
            float depth = zi1 - zi0;
            float zc = zi0 + depth * 0.44f;                 // counter line
            float zk = zc - 1.9f;                           // kitchen partition
            bool kitchen = zk - zi0 > 2.0f;
            float cx0 = xi0 + 1.3f, cx1 = xi1 - 3.0f;

            // Counter with stools on the customer side.
            mb.Box("counter", new Vector3(cx0, 0, zc - 0.32f), new Vector3(cx1, 1.0f, zc + 0.32f));
            mb.Box("steel", new Vector3(cx0 - 0.04f, 1.0f, zc - 0.38f), new Vector3(cx1 + 0.04f, 1.05f, zc + 0.38f));
            for (float x = cx0 + 0.6f; x < cx1 - 0.3f; x += 0.95f)
            {
                mb.Prism("steel", new Vector3(x, 0, zc + 0.8f), 0.05f, 0.6f, 5);
                mb.Prism("seat", new Vector3(x, 0.6f, zc + 0.8f), 0.19f, 0.08f, 8);
            }

            if (kitchen)
            {
                // Partition with a pass-through, open at the east end as the kitchen doorway.
                float px1 = xi1 - 1.7f;
                mb.Box("wall_inside", new Vector3(xi0, 0, zk - 0.07f), new Vector3(px1, 1.1f, zk + 0.07f));
                mb.Box("wall_inside", new Vector3(xi0, 2.0f, zk - 0.07f), new Vector3(px1, ceil, zk + 0.07f));
                mb.Box("steel", new Vector3(xi0, 1.1f, zk - 0.16f), new Vector3(px1, 1.14f, zk + 0.16f));
                mb.Box("wall_inside", new Vector3(px1 - 0.14f, 0, zk - 0.07f), new Vector3(px1, ceil, zk + 0.07f));
                // Fryer against the back wall, with a hood. This is where Tyler works.
                mb.Box("steel", new Vector3(xi0 + 0.5f, 0, zi0), new Vector3(xi0 + 2.1f, 0.92f, zi0 + 0.8f));
                mb.Box("metal_dark", new Vector3(xi0 + 0.62f, 0.92f, zi0 + 0.12f), new Vector3(xi0 + 1.25f, 0.96f, zi0 + 0.7f));
                mb.Box("metal_dark", new Vector3(xi0 + 1.35f, 0.92f, zi0 + 0.12f), new Vector3(xi0 + 1.98f, 0.96f, zi0 + 0.7f));
                mb.Box("metal", new Vector3(xi0 + 0.4f, 1.95f, zi0), new Vector3(xi0 + 2.2f, 2.4f, zi0 + 0.9f));
                // Griddle and prep run along the rest of the back wall.
                mb.Box("steel", new Vector3(xi0 + 2.6f, 0, zi0), new Vector3(px1 - 0.6f, 0.9f, zi0 + 0.75f));
                mb.Box("metal", new Vector3(xi0 + 2.6f, 1.5f, zi0), new Vector3(px1 - 0.6f, 1.55f, zi0 + 0.4f));
                anchors.Add(new LocalAnchor(p.Id, new Vector3(xi0 + 1.3f, 0, zi0 + 1.45f), 180));
                anchors.Add(new LocalAnchor(p.Id + "_kitchen", new Vector3(xi0 + 1.3f, 0, zi0 + 1.45f), 180));
            }
            else
            {
                anchors.Add(new LocalAnchor(p.Id, new Vector3((cx0 + cx1) * 0.5f, 0, zc - 0.9f), 0));
            }
            anchors.Add(new LocalAnchor(p.Id + "_counter", new Vector3((cx0 + cx1) * 0.5f, 0, zc + 1.5f), 180));
            anchors.Add(new LocalAnchor(p.Id + "_behind_counter", new Vector3((cx0 + cx1) * 0.5f, 0, zc - 0.8f), 0));

            // Booths along the front windows, either side of the door.
            for (float x = xi0 + 0.15f; x + 1.9f < xi1; x += 2.05f)
            {
                if (x < dx + 1.5f && x + 1.9f > dx - 1.5f) continue;
                Booth(mb, x, zi1);
            }
        }

        static void Booth(MeshBuilder mb, float x, float zFront)
        {
            float z0 = zFront - 1.25f, z1 = zFront - 0.05f;
            for (int s = 0; s < 2; s++)
            {
                float bx = s == 0 ? x : x + 1.45f;
                float back = s == 0 ? bx : bx + 0.37f;
                mb.Box("seat", new Vector3(bx, 0, z0), new Vector3(bx + 0.45f, 0.45f, z1));
                mb.Box("seat", new Vector3(back, 0.45f, z0), new Vector3(back + 0.08f, 1.05f, z1));
            }
            mb.Box("steel", new Vector3(x + 0.92f, 0, z0 + 0.5f), new Vector3(x + 0.98f, 0.72f, z0 + 0.56f));
            mb.Box("wall_inside", new Vector3(x + 0.6f, 0.72f, z0 + 0.05f), new Vector3(x + 1.3f, 0.76f, z1));
        }

        static void Library(MeshBuilder mb, BuildingPlan p, List<LocalAnchor> anchors, float xi0, float xi1, float zi0, float zi1, float ceil, float dx)
        {
            // Front desk to one side of the door, facing it. This is where Elena works.
            float side = dx > (xi0 + xi1) * 0.5f ? -1f : 1f;
            float d0 = dx + side * 1.6f, d1 = dx + side * 4.4f;
            float dz = zi1 - 3.2f;
            mb.Box("wood", new Vector3(Mathf.Min(d0, d1), 0, dz - 0.35f), new Vector3(Mathf.Max(d0, d1), 1.0f, dz + 0.35f));
            mb.Box("wood", new Vector3(d1 - 0.35f, 0, dz - 1.6f), new Vector3(d1 + 0.35f, 1.0f, dz - 0.35f));
            mb.Box("metal_dark", new Vector3((d0 + d1) * 0.5f - 0.25f, 1.0f, dz - 0.2f), new Vector3((d0 + d1) * 0.5f + 0.25f, 1.38f, dz - 0.12f));
            anchors.Add(new LocalAnchor(p.Id, new Vector3((d0 + d1) * 0.5f, 0, dz - 0.95f), 0));
            anchors.Add(new LocalAnchor(p.Id + "_desk", new Vector3((d0 + d1) * 0.5f, 0, dz - 0.95f), 0));
            anchors.Add(new LocalAnchor(p.Id + "_desk_front", new Vector3((d0 + d1) * 0.5f, 0, dz + 1.2f), 180));

            // Stacks at the back, split by a centre aisle.
            float mid = (xi0 + xi1) * 0.5f;
            // The half away from the desk keeps its back corner clear for the back table.
            bool tableLeft = side > 0;
            for (float z = zi0 + 0.9f; z < dz - 2.6f; z += 1.9f)
            {
                bool clear = z < zi0 + 3.5f;
                if (!(clear && tableLeft)) Shelf(mb, xi0 + 1.1f, mid - 0.9f, z);
                if (!(clear && !tableLeft)) Shelf(mb, mid + 0.9f, xi1 - 1.1f, z);
            }
            // Shelving along the side walls and one reading table.
            mb.Box("books", new Vector3(xi0 + 0.02f, 0.1f, zi0 + 0.6f), new Vector3(xi0 + 0.4f, 2.1f, dz - 2.6f));
            mb.Box("books", new Vector3(xi1 - 0.4f, 0.1f, zi0 + 0.6f), new Vector3(xi1 - 0.02f, 2.1f, dz - 2.6f));
            // The back table, where the tutoring hour happens.
            float tx = tableLeft ? (xi0 + 1.1f + mid - 0.9f) * 0.5f : (mid + 0.9f + xi1 - 1.1f) * 0.5f;
            float tz = zi0 + 1.5f;
            mb.Box("wood", new Vector3(tx - 0.85f, 0.7f, tz - 0.42f), new Vector3(tx + 0.85f, 0.75f, tz + 0.42f));
            mb.Box("wood", new Vector3(tx - 0.05f, 0, tz - 0.05f), new Vector3(tx + 0.05f, 0.7f, tz + 0.05f));
            anchors.Add(new LocalAnchor(p.Id + "_table", new Vector3(tx - 0.4f, 0, tz + 1.05f), 180));
            anchors.Add(new LocalAnchor(p.Id + "_table_b", new Vector3(tx + 0.4f, 0, tz + 1.05f), 180));
        }

        static void Shelf(MeshBuilder mb, float x0, float x1, float z)
        {
            if (x1 - x0 < 1f) return;
            mb.Box("wood", new Vector3(x0, 0, z - 0.24f), new Vector3(x1, 0.1f, z + 0.24f));
            mb.Box("books", new Vector3(x0, 0.1f, z - 0.22f), new Vector3(x1, 2.0f, z + 0.22f));
            mb.Box("wood", new Vector3(x0 - 0.03f, 0, z - 0.25f), new Vector3(x0, 2.05f, z + 0.25f));
            mb.Box("wood", new Vector3(x1, 0, z - 0.25f), new Vector3(x1 + 0.03f, 2.05f, z + 0.25f));
            mb.Box("wood", new Vector3(x0, 2.0f, z - 0.25f), new Vector3(x1, 2.05f, z + 0.25f));
        }
    }
}
