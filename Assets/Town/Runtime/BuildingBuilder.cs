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
        /// <summary>How far the floor stands above the walk, up front steps. The door anchors stay down on the walk.</summary>
        public float Plinth;
        /// <summary>Set by Build: how high the rooms inside reach, when a home has upper floors. The solid cap over an
        /// enterable building starts above this and the ground storey, whichever is higher.</summary>
        public float RoomTop;
        /// <summary>A door in the back wall (the town plan's back_doors), out to the yard and the alley.</summary>
        public bool HasBackDoor;
        /// <summary>The back door's centre along the back wall, building x. Build may slide it to fit the wall.</summary>
        public float BackDoor;
        /// <summary>The anchor just outside the back door.</summary>
        public string BackDoorAnchor;
        /// <summary>"staff", "residents" or "anyone": who may come in by it. See TownDoor.Who.</summary>
        public string BackDoorWho = "anyone";
        /// <summary>Held open while the place is open, such as the Wash-O-Mat's on its brick.</summary>
        public bool BackDoorPropped;
        /// <summary>How far the yard behind the back door lies below the floor (less any plinth), metres; negative when it
        /// lies higher. Worked out by the generator from the terrain; NaN when unknown, and the step falls one kerb.</summary>
        public float BackDrop = float.NaN;
        /// <summary>Built bare, without the dressed front: a room set inside a bigger shell.</summary>
        public bool Plain;
    }

    public struct LocalAnchor
    {
        public string Name; public Vector3 Position; public float Yaw;
        public LocalAnchor(string name, Vector3 position, float yaw) { Name = name; Position = position; Yaw = yaw; }
    }

    /// <summary>A piece of furniture or equipment to stand in or by a building, in the building's own space.</summary>
    public struct LocalProp
    {
        public string Kind; public Vector3 Position; public float Yaw;
        /// <summary>Furniture in someone's home: left out of the NavMesh bake (see TownGenerator.Building).</summary>
        public bool Home;
        public LocalProp(string kind, Vector3 position, float yaw) { Kind = kind; Position = position; Yaw = yaw; Home = false; }
    }

    public struct SignLabel
    {
        public string Text; public Vector3 Position; public float Height; public float MaxWidth; public Color Color;
        /// <summary>Turn about the vertical. 0 reads from the street in front, 90 from the +X side, -90 from the -X side.</summary>
        public float Yaw;
    }

    /// <summary>
    /// Builds one building from bays, in its own space: the front faces +Z on the plane z = 0,
    /// x runs along the frontage, y = 0 is sidewalk level. A bay is the kit unit: a slice of wall
    /// with one opening. Finished art replaces whole buildings through the TownKit, and later bays.
    /// </summary>
    public static partial class BuildingBuilder
    {
        public const float Wall = 0.25f;
        public const float DoorWidth = 1.4f;
        public const float DoorHeight = 2.3f;

        /// <summary>How far walls run on below the floor, so a building on a slope never shows a gap on its downhill side.</summary>
        const float Footing = 8f;

        /// <summary>Build the works as the plain sheds they were before the works family (WorksBuilder), for before-and-after pictures.</summary>
        public static bool PlainWorks;

        enum Fill { Glass, Door, OpenDoor, OpenWindow, Shop }
        static readonly Dictionary<string, string> SignPictures = new Dictionary<string, string>();

        /// <summary>The picture made for a sign's words (Tools/Town/gen_shop_signs.py), or null when there is none.</summary>
        static string SignPicture(string text, string kind = "signpic_")
        {
            if (string.IsNullOrEmpty(text)) return null;
            string key;
            if (SignPictures.TryGetValue(kind + text, out key)) return key;
            var sb = new System.Text.StringBuilder(kind);
            bool gap = false;
            foreach (char ch in text.ToLowerInvariant())
            {
                if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9')) { if (gap && sb.Length > kind.Length) sb.Append('_'); sb.Append(ch); gap = false; }
                else gap = true;
            }
            key = TownTextures.Has(sb.ToString()) ? sb.ToString() : null;
            SignPictures[kind + text] = key;
            return key;
        }

        static bool _neonHung;
        /// <summary>Lit signs hung in the front window of a named place.</summary>
        static readonly Dictionary<string, string> Neon = new Dictionary<string, string>
        {
            { "diner", "neon_eat" }, { "bar", "neon_beer" }, { "bodega", "neon_lotto" }, { "laundromat", "neon_wash" }, { "hardware", "neon_open" },
        };
        static float _seedA, _seedB;

        /// <summary>Which picture a window, door or shop front gets. Worked out from where it is, so it never disturbs the town's seed.</summary>
        static int Pick(float a, float b, float c, int count)
        {
            unchecked
            {
                int h = Mathf.RoundToInt(a * 13.7f) * 73856093 ^ Mathf.RoundToInt(b * 9.1f) * 19349663 ^ Mathf.RoundToInt(c * 5.3f) * 83492791;
                h ^= h >> 13; h *= 1274126177; h ^= h >> 16;
                return (h & 0x7fffffff) % count;
            }
        }

        /// <summary>Where DoorLeaf records doors during one Build. Null in the passes that are thrown away.</summary>
        static List<LocalDoor> _doorsOut;
        static bool _entranceDone;

        /// <summary>
        /// Hangs a real door, one that swings open for whoever walks up, in a doorway the mesh leaves open.
        /// centre is the middle of the doorway at floor level and in the middle of the wall's thickness, in building
        /// space (it goes through mb.Matrix, not mb.Warp); yaw 0 is a wall facing +Z, 90 a wall facing +X. Leave the
        /// opening at least width + 0.1 wide and height + 0.05 tall. The first door a building hangs on its front
        /// wall is its entrance, the one locked when the place is shut. TownGenerator makes each one a TownDoor.
        /// </summary>
        internal static void DoorLeaf(MeshBuilder mb, Vector3 centre, float yaw, float width, float height, string mat, string backWho = null, bool propped = false)
        {
            if (_doorsOut == null || _plainPass) return;
            Vector3 c = mb.Matrix.MultiplyPoint3x4(centre);
            Vector3 f = mb.Matrix.MultiplyVector(Quaternion.Euler(0, yaw, 0) * Vector3.forward);
            bool back = backWho != null;
            bool entrance = !back && !_entranceDone && Mathf.Abs(Mathf.DeltaAngle(yaw, 0)) < 1f;
            if (entrance) _entranceDone = true;
            _doorsOut.Add(new LocalDoor { Centre = c, Yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg, Width = width, Height = height, Mat = mat, Entrance = entrance, Back = back, Who = backWho, Propped = propped });
        }

        /// <summary>
        /// Loose furniture the last Build drew in its rooms (chairs, stools, small tables), each its own piece in the
        /// building's space. Like a home's furniture it stops the player but stays out of the NavMesh bake, or a three
        /// metre office with a desk and two chairs in it has nothing left to walk on.
        /// </summary>
        public static readonly List<MeshBuilder> LastLoose = new List<MeshBuilder>();

        /// <summary>The room the last Build fitted out, for the lighting: null when the building has no inside.</summary>
        public sealed class InteriorPlan
        {
            public string Id, Mood;
            public Vector3 Min, Max;
            public List<LocalLight> Fixtures = new List<LocalLight>();
        }

        /// <summary>Set by Build for an enterable building; the generator hands it to an InteriorRoom.</summary>
        public static InteriorPlan LastInterior { get; private set; }

        /// <summary>
        /// Starts recording a room for the lighting: its box (in mb's current space) and its kind of light.
        /// Every enterable building gets one from Build; a template that builds its own rooms may call it itself.
        /// </summary>
        internal static void BeginInterior(MeshBuilder mb, string id, string mood, float x0, float x1, float z0, float z1, float ceil)
        {
            if (_plainPass) return;
            Vector3 a = mb.Matrix.MultiplyPoint3x4(new Vector3(x0, 0, z0)), b = mb.Matrix.MultiplyPoint3x4(new Vector3(x1, ceil, z1));
            LastInterior = new InteriorPlan { Id = id, Mood = mood, Min = Vector3.Min(a, b), Max = Vector3.Max(a, b) };
        }

        /// <summary>
        /// Records a light fitting at a point in mb's current space, for the room being built. Geometry is
        /// the caller's: this only says where light comes from. See LocalLight for the kinds.
        /// </summary>
        internal static void Fixture(MeshBuilder mb, string kind, Vector3 at, float yaw = 0f)
        {
            if (LastInterior == null || _plainPass) return;
            LastInterior.Fixtures.Add(new LocalLight(kind, mb.Matrix.MultiplyPoint3x4(at), yaw + mb.Matrix.rotation.eulerAngles.y));
        }

        /// <summary>Middles and tops of the front windows of the building being built.</summary>
        static readonly List<Vector2> _windowBays = new List<Vector2>();

        /// <summary>
        /// Window fittings along the shop front: daylight falls in through them by day, and at night the
        /// room's light spills out of them onto the pavement. At most four, spread along the front.
        /// </summary>
        static void ShopWindows(MeshBuilder mb, BuildingPlan p, float xi0, float xi1, float zi1, float ceil, float dx)
        {
            var at = new List<Vector2>(_windowBays);
            if (at.Count == 0)
            {
                // No bays to go by (the Carnegie front): every four metres or so, clear of the door.
                int n = Mathf.Max(1, Mathf.RoundToInt((xi1 - xi0) / 4f));
                for (int i = 0; i < n; i++)
                {
                    float x = xi0 + (i + 0.5f) * (xi1 - xi0) / n;
                    if (Mathf.Abs(x - dx) > 1.2f) at.Add(new Vector2(x, Mathf.Min(ceil - 0.3f, 2.6f)));
                }
            }
            int step = Mathf.Max(1, Mathf.CeilToInt(at.Count / 4f));
            for (int i = step / 2; i < at.Count; i += step)
                Fixture(mb, "window", new Vector3(at[i].x, Mathf.Min(at[i].y, ceil) - 0.25f, zi1 - 0.15f), 180f);
        }

        public static void Build(MeshBuilder mb, BuildingPlan p, System.Random rng, List<LocalAnchor> anchors, List<SignLabel> signs, List<LocalProp> props = null, List<LocalDoor> doors = null)
        {
            if (!_plainPass) { LastInterior = null; _windowBays.Clear(); LastStairs.Clear(); LastLoose.Clear(); DoorLites.Clear(); }
            if (props == null) props = new List<LocalProp>();
            _doorsOut = doors;
            _entranceDone = false;
            _seedA = p.Width; _seedB = p.Depth + p.Height;
            _neonHung = false;
            if (!_plainPass) { _recordHoles = IsHome(p) || Upstairs(p) != null; _holes.Clear(); }
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height;
            int storeys = Mathf.Max(1, Mathf.RoundToInt(h / 3.1f));
            float unit = h / (1.13f + (storeys - 1));
            float groundH = unit * 1.13f, upperH = unit;
            bool house = p.Style == "house", civic = p.Style == "civic";
            if (p.Doors.Count == 0) p.Doors.Add(0);
            if (p.Style == "warehouse")
            {
                LastWorksSetback = 0f; LastWorksOffice = new Vector2(1, 0);
                if (PlainWorks) Warehouse(mb, p, rng, anchors, signs); else Works(mb, p, rng, anchors, signs);
                return;
            }
            if (LivedIn(p))
            {
                // The plain house is still worked out and thrown away, so it takes its usual turns at the town's dice.
                _plainPass = true;
                var keepDoors = _doorsOut;
                try { Build(new MeshBuilder(), p, rng, new List<LocalAnchor>(), new List<SignLabel>(), new List<LocalProp>()); }
                finally { _plainPass = false; _doorsOut = keepDoors; _entranceDone = false; }
                House(mb, p, anchors, props);
                return;
            }

            bool carnegie = p.Id == "library" && p.Enterable && !_plainPass;
            bool millrace = p.Id == "bar" && p.Enterable && !_plainPass;       // its whole front is MillraceFront.cs
            int anchorsBefore = anchors.Count, propsBefore = props.Count;
            var matrixBefore = mb.Matrix;
            if (carnegie)
            {
                p.Plinth = 0.45f;
                mb.Matrix = mb.Matrix * Matrix4x4.Translate(new Vector3(0, p.Plinth, 0));
                p.Doors[0] = Mathf.Clamp(p.Doors[0], -2.2f, 2.2f);
            }
            Dress(p, carnegie, storeys);
            // Foundation, so the building meets the lot ground whatever the curb height.
            mb.Box("concrete", new Vector3(-hw, -p.Curb - Footing, -d), new Vector3(hw, 0, 0));

            // A painted advertisement, mostly worn away, high on a blank brick side wall.
            if (!house && storeys >= 2 && d >= 8f && p.Wall != null && p.Wall.StartsWith("brick"))
            {
                int roll = Pick(hw, d, h, 5);
                if (p.Id == "bar") roll = 1;            // the Millrace's wall over the empty lot
                if (roll < 2)
                {
                    float len = Mathf.Min(d - 2.5f, 8f), tall = len * 0.5f;
                    float top = Mathf.Min(h - 0.7f, groundH + 0.6f + tall), zc = -d * 0.5f;
                    mb.PanelSide("ghost_" + (1 + Pick(d, h, hw, 6)), roll == 0 ? hw + 0.02f : -hw - 0.02f, zc - len * 0.5f, zc + len * 0.5f, top - tall, top, roll == 0);
                }
            }

            // ---- Ground floor bays ----
            if (carnegie) CarnegieFront(mb, p, storeys == 1 ? h : groundH);
            if (millrace) MillraceFront(mb, p, groundH, upperH);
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
            // A garage's front follows its inside (GarageRoom): the office's plate glass by the door, a roll door in
            // front of each of its two working bays, and plain block between with a strip of high glass.
            float lift1 = float.NaN, lift2 = float.NaN, gside = 1f, gpart = 0f;
            bool garage = p.Interior == "garage" && p.Doors.Count > 0;
            if (garage) GaragePlan(p, out gside, out gpart, out lift1, out lift2);
            for (int i = 0; i < bays && !carnegie && !millrace; i++)
            {
                float x0 = -hw + i * bw, x1 = x0 + bw;
                int door = doorOfBay[i];
                bool rollBay = !garage || (lift1 >= x0 && lift1 < x1) || (lift2 >= x0 && lift2 < x1);
                bool officeBay = garage && !rollBay && ((x0 + x1) * 0.5f - gpart) * gside > 0f;     // the door's side of the work bays
                if (door >= 0)
                {
                    float cx = Mathf.Clamp(p.Doors[door], x0 + DoorWidth * 0.5f + 0.2f, x1 - DoorWidth * 0.5f - 0.2f);
                    p.Doors[door] = cx;
                    // The street door of a home upstairs opens too, onto its own stair; it is never the shop's entrance.
                    bool homeDoor = door > 0 && Upstairs(p) != null && door < p.DoorAnchors.Count && p.DoorAnchors[door] == Upstairs(p).Entry;
                    bool open = p.Enterable && door == 0 || homeDoor;
                    string doorMat = house ? "door_house_" + (1 + Pick(cx, p.Width, p.Depth, 2)) : door > 0 ? "door_flat" : civic ? "door_civic" : "door_shop";
                    bool entranceWas = _entranceDone;
                    if (homeDoor) _entranceDone = true;
                    if (!ShopDoorBay(mb, p, x0, x1, groundH, windowTop, cx, open ? Fill.OpenDoor : Fill.Door, doorMat, door == 0))
                        Bay(mb, GroundWall(p), x0, x1, 0, groundH, cx - DoorWidth * 0.5f, cx + DoorWidth * 0.5f, 0, DoorHeight, open ? Fill.OpenDoor : Fill.Door, doorMat);
                    if (homeDoor) _entranceDone = entranceWas;
                    if (house) Porch(mb, cx, p.Curb);
                    else if (door == 0 && !civic) mb.Box("concrete", new Vector3(cx - 0.9f, -p.Curb, 0), new Vector3(cx + 0.9f, 0.03f, 0.25f));
                }
                else if (garage && !rollBay && !officeBay)
                {
                    // Block between the bays, a strip of wired glass up high.
                    float gy0 = Mathf.Min(2.3f, groundH - 1.2f);
                    Bay(mb, p.Wall, x0, x1, 0, groundH, x0 + 0.45f, x1 - 0.45f, gy0, gy0 + 0.6f, p.Enterable ? Fill.OpenWindow : Fill.Glass, null, "glass");      // a real opening: the shop's daylight
                    mb.Box("concrete", new Vector3(x0 + 0.4f, gy0 - 0.08f, 0), new Vector3(x1 - 0.4f, gy0, 0.1f));
                }
                else if (p.Interior == "garage" && rollBay)
                {
                    // Closed bay doors, seen from both sides.
                    float top = Mathf.Min(3.3f, groundH - 0.6f);
                    if (garage && p.Enterable && lift2 >= x0 && lift2 < x1)
                    {
                        // The second bay's door is half up, as Dale keeps it: the wall round a real opening, the curtain
                        // hanging to chest height in its guides. Nobody walks in under it.
                        const float up = 1.45f;
                        mb.Box(p.Wall, new Vector3(x0, 0, -Wall), new Vector3(x0 + 0.3f, groundH, 0));
                        mb.Box(p.Wall, new Vector3(x1 - 0.3f, 0, -Wall), new Vector3(x1, groundH, 0));
                        mb.Box(p.Wall, new Vector3(x0 + 0.3f, top, -Wall), new Vector3(x1 - 0.3f, groundH, 0));
                        mb.Box("metal_dark", new Vector3(x0 + 0.3f, up, -0.15f), new Vector3(x1 - 0.3f, top, -0.11f));
                        mb.PanelFront("rollup", x0 + 0.3f, x1 - 0.3f, up, top, -0.105f, 1f, (top - up) / top);
                        mb.PanelBack("rollup", x0 + 0.3f, x1 - 0.3f, up, top, -0.155f, 1f, (top - up) / top);
                        mb.Box("steel", new Vector3(x0 + 0.3f, up - 0.07f, -0.17f), new Vector3(x1 - 0.3f, up, -0.09f));
                    }
                    else
                    {
                        mb.Box(p.Wall, new Vector3(x0, 0, -Wall), new Vector3(x1, groundH, 0));
                        mb.PanelFront("rollup", x0 + 0.3f, x1 - 0.3f, 0, top, 0.02f);
                        mb.PanelBack("rollup", x0 + 0.3f, x1 - 0.3f, 0, top, -Wall - 0.02f);
                    }
                    mb.Box("trim_dark", new Vector3(x0 + 0.2f, top, 0), new Vector3(x1 - 0.2f, top + 0.15f, 0.06f));
                    // An oil-dark concrete apron, ramped down from the door's sill across the walk to the kerb's level.
                    if (garage) mb.QuadFacing("garage_floor", new Vector3(x0 + 0.15f, 0.02f, 0), new Vector3(x1 - 0.15f, 0.02f, 0), new Vector3(x1 - 0.15f, -p.Curb + 0.03f, 1.6f), new Vector3(x0 + 0.15f, -p.Curb + 0.03f, 1.6f), Vector3.up);
                }
                else if (house)
                {
                    float cx = (x0 + x1) * 0.5f;
                    Bay(mb, p.Wall, x0, x1, 0, groundH, cx - 0.6f, cx + 0.6f, 0.95f, Mathf.Min(2.35f, windowTop), Fill.Glass, null, PickGlass(p, rng, 0.25f));
                }
                else
                {
                    if (civic) mb.Box("stone", new Vector3(x0, 0, 0), new Vector3(x1, 0.5f, 0.08f));
                    float inset = civic ? Mathf.Max(0.5f, bw * 0.5f - 0.75f) : _front.On ? 0.22f : 0.35f;
                    float sill = civic ? 0.9f : 0.7f;
                    bool home = IsHome(p);       // a home's windows are curtained glass, seen from inside by the rooms
                    float top = ShopTop(p, windowTop, storeys, groundH);
                    if (p.Enterable && !home) _windowBays.Add(new Vector2((x0 + x1) * 0.5f, top));
                    Bay(mb, GroundWall(p), x0, x1, 0, groundH, x0 + inset, x1 - inset, sill, top, p.Enterable && !home ? Fill.OpenWindow : civic ? Fill.Glass : Fill.Shop, null, p.Vacant && rng.NextDouble() < 0.5 ? "plywood" : p.Vacant ? "vacant" : "glass");
                    string neon;
                    if (!_neonHung && p.Id != null && Neon.TryGetValue(p.Id, out neon))
                    {
                        _neonHung = true;
                        float nx = (x0 + x1) * 0.5f, ny = Mathf.Min(windowTop - 0.75f, 1.75f);
                        mb.PanelFront(neon, nx - 0.55f, nx + 0.55f, ny, ny + 0.55f, -0.05f);
                        mb.PanelBackMirrored(neon, nx - 0.55f, nx + 0.55f, ny, ny + 0.55f, -0.07f);     // backwards from inside, as a real one is
                    }
                    if (!civic) mb.Box("bulkhead", new Vector3(x0 + inset - 0.05f, 0, 0), new Vector3(x1 - inset + 0.05f, sill - 0.08f, 0.05f));
                }
            }

            if (!carnegie) Storefront(mb, p, bays, bw, groundH, windowTop, storeys, doorOfBay);

            // ---- Upper floors ----
            for (int s = 1; s < storeys; s++)
            {
                float y0 = groundH + (s - 1) * upperH, y1 = y0 + upperH;
                for (int i = 0; i < bays; i++)
                {
                    float x0 = -hw + i * bw, x1 = x0 + bw, cx = (x0 + x1) * 0.5f;
                    bool blank = rng.NextDouble() < 0.12;
                    if (millrace) { if (!blank) PickGlass(p, rng, 0.35f); continue; }      // drawn by MillraceFront; the dice are still thrown
                    if (blank)
                    {
                        if (_front.On) BrickedUp(mb, p, x0, x1, y0, y1);
                        else mb.Box(p.Wall, new Vector3(x0, y0, -Wall), new Vector3(x1, y1, 0));
                        continue;
                    }
                    float half = civic ? 0.7f : 0.55f;
                    if (_front.On) UpperBay(mb, p, x0, x1, y0, y1, s, storeys, PickGlass(p, rng, 0.35f));
                    else Bay(mb, p.Wall, x0, x1, y0, y1, cx - half, cx + half, y0 + 0.95f, y0 + Mathf.Min(2.3f, upperH - 0.4f), Fill.Glass, null, PickGlass(p, rng, 0.35f));
                }
            }
            if (storeys > 1)
            {
                int ob = bays / 2;
                if (civic && storeys >= 3 && ob == bays - 2) ob = Mathf.Max(0, ob - 1);     // clear of the fire escape
                Oriel(mb, p, -hw + (ob + 0.5f) * bw, bw, groundH, upperH, storeys);
            }

            // ---- Side and back walls ----
            mb.Box(p.Wall, new Vector3(-hw, 0, -d), new Vector3(-hw + Wall, h, -Wall));
            mb.Box(p.Wall, new Vector3(hw - Wall, 0, -d), new Vector3(hw, h, -Wall));
            if (p.HasBackDoor && !house) BackWall(mb, p, hw, d, h);
            else mb.Box(p.Wall, new Vector3(-hw + Wall, 0, -d), new Vector3(hw - Wall, h, -d + Wall));

            // ---- Roof ----
            if (carnegie) { }
            else if (house)
            {
                float rise = p.Width * 0.30f, o = 0.35f, slope = rise / hw;
                mb.TriFacing(p.Wall, new Vector3(-hw, h, 0), new Vector3(hw, h, 0), new Vector3(0, h + rise, 0), Vector3.forward);
                mb.TriFacing(p.Wall, new Vector3(-hw, h, -d), new Vector3(hw, h, -d), new Vector3(0, h + rise, -d), Vector3.back);
                float ye = h - o * slope, yr = h + rise + 0.02f;
                mb.QuadFacing("roof", new Vector3(-hw - o, ye, o), new Vector3(0, yr, o), new Vector3(0, yr, -d - o), new Vector3(-hw - o, ye, -d - o), new Vector3(-1, 1, 0));
                mb.QuadFacing("roof", new Vector3(hw + o, ye, o), new Vector3(0, yr, o), new Vector3(0, yr, -d - o), new Vector3(hw + o, ye, -d - o), new Vector3(1, 1, 0));
                mb.QuadFacing("trim_dark", new Vector3(-hw - o, ye - 0.01f, o), new Vector3(0, yr - 0.01f, o), new Vector3(0, yr - 0.01f, -d - o), new Vector3(-hw - o, ye - 0.01f, -d - o), new Vector3(1, -1, 0));
                mb.QuadFacing("trim_dark", new Vector3(hw + o, ye - 0.01f, o), new Vector3(0, yr - 0.01f, o), new Vector3(0, yr - 0.01f, -d - o), new Vector3(hw + o, ye - 0.01f, -d - o), new Vector3(-1, -1, 0));
                Chimney(mb, p, h, rise);
                if (rise > 1.7f)
                {
                    mb.Box("glass", new Vector3(-0.45f, h + 0.25f, -0.02f), new Vector3(0.45f, h + 1.05f, 0.02f));
                    mb.Box("trim", new Vector3(-0.55f, h + 1.05f, -0.02f), new Vector3(0.55f, h + 1.15f, 0.06f));
                }
            }
            else
            {
                if (_front.On) Roofline(mb, p, h, bays, bw, signs);
                else
                {
                    mb.Box("roof_flat", new Vector3(-hw + Wall, h - 0.5f, -d + Wall), new Vector3(hw - Wall, h - 0.38f, -Wall));
                    mb.Box(civic ? "stone" : "trim", new Vector3(-hw - 0.06f, h - 0.14f, -0.04f), new Vector3(hw + 0.06f, h + 0.06f, 0.14f));
                    mb.Box(civic ? "stone" : "trim_dark", new Vector3(-hw - 0.03f, h - 0.42f, -0.02f), new Vector3(hw + 0.03f, h - 0.14f, 0.08f));
                }
                if (storeys > 1 && !millrace) mb.Box(civic ? "stone" : "trim", new Vector3(-hw, groundH - 0.12f, 0), new Vector3(hw, groundH + 0.04f, 0.07f));
                // A downpipe at one corner, and a fire escape on the taller walk-ups.
                float pipeX = Pick(p.Width, p.Depth, h, 2) == 0 ? -hw + 0.18f : hw - 0.18f;
                mb.Box("metal_dark", new Vector3(pipeX - 0.05f, 0, _front.On ? 0.1f : 0), new Vector3(pipeX + 0.05f, h - 0.4f, _front.On ? 0.26f : 0.1f));      // standing off the piers on a dressed front
                if (civic && storeys >= 3 && string.IsNullOrEmpty(p.Sign) && p.Feature == null) FireEscape(mb, hw, groundH, upperH, storeys, bw, bays);
                if (p.Feature == "steeple")
                {
                    mb.Box(p.Wall, new Vector3(-2.2f, h, -4.6f), new Vector3(2.2f, h + 9f, -0.2f));
                    mb.Prism("roof", new Vector3(0, h + 9f, -2.4f), 3.1f, 9f, 4, 0.1f);
                }
            }

            // ---- Awning and sign ----
            if (!string.IsNullOrEmpty(p.Awning) && !house && !carnegie)
            {
                float yt = windowTop + 0.28f, yb = yt - 0.42f, ax = hw - 0.2f;
                var awningWarp = mb.Warp;
                if (_front.On) { float droop = 0.04f + 0.05f * Pick(p.Width, p.Depth, 3f, 3); mb.Warp = q => { q.y -= droop * Mathf.Sin(Mathf.PI * Mathf.Clamp01((q.x + ax) / (2f * ax))) * Mathf.Clamp01(q.z); return q; }; }
                int pieces = _front.On ? Mathf.Max(2, Mathf.RoundToInt(ax)) : 1;      // in pieces, so the canvas can sag between its arms
                for (int j = 0; j < pieces; j++)
                {
                    float xa = Mathf.Lerp(-ax, ax, j / (float)pieces), xb = Mathf.Lerp(-ax, ax, (j + 1) / (float)pieces);
                    mb.QuadFacing(p.Awning, new Vector3(xa, yt, 0), new Vector3(xb, yt, 0), new Vector3(xb, yb, 1.0f), new Vector3(xa, yb, 1.0f), new Vector3(0, 1, 1));
                    mb.QuadFacing(p.Awning, new Vector3(xa, yt - 0.01f, 0), new Vector3(xb, yt - 0.01f, 0), new Vector3(xb, yb - 0.01f, 1.0f), new Vector3(xa, yb - 0.01f, 1.0f), new Vector3(0, -1, -1));
                    mb.Box(p.Awning, new Vector3(xa, yb - 0.2f, 0.98f), new Vector3(xb, yb, 1.01f));
                }
                mb.Warp = awningWarp;
            }
            if (!string.IsNullOrEmpty(p.Sign) && !carnegie && !millrace)
            {
                float y0 = storeys == 1 ? h - 0.82f : groundH + 0.08f;
                if (house) y0 = Mathf.Min(y0, 2.75f);
                float y1 = y0 + 0.7f;
                float sw = Mathf.Min(p.Width - 0.8f, Mathf.Max(3f, p.Sign.Length * 0.42f + 1.2f));
                bool light = p.SignMat == "sign_white";
                string picture = SignPicture(p.Sign);
                string shaped = SignPicture(p.Sign, "signcut_");
                if (shaped != null)
                {
                    // The business's own shaped sign, cut out, twice as wide as tall, standing a little off the wall.
                    // On one floor it rises above the roof line; on more it sits across the band above the shop.
                    float tall = Mathf.Clamp(p.Width * 0.2f, 1.4f, 2.4f), wide = Mathf.Min(p.Width - 0.4f, tall * 2f);
                    tall = wide * 0.5f;
                    float base0 = storeys == 1 ? h - tall * 0.4f : groundH + 0.02f;
                    mb.Box("trim_dark", new Vector3(-wide * 0.3f, base0 + tall * 0.45f, 0), new Vector3(-wide * 0.3f + 0.05f, base0 + tall * 0.55f, 0.16f));
                    mb.Box("trim_dark", new Vector3(wide * 0.3f - 0.05f, base0 + tall * 0.45f, 0), new Vector3(wide * 0.3f, base0 + tall * 0.55f, 0.16f));
                    mb.PanelFront(shaped, -wide * 0.5f, wide * 0.5f, base0, base0 + tall, 0.17f);
                }
                else if (picture != null)
                {
                    // The business's own sign: a picture four times as wide as it is tall, on a dark backing board.
                    float tall = Mathf.Clamp(p.Width * 0.085f, 0.8f, 1.25f), wide = Mathf.Min(p.Width - 0.5f, tall * 4f);
                    tall = wide / 4f;
                    mb.Box("trim_dark", new Vector3(-wide * 0.5f - 0.05f, y0 - 0.05f, 0), new Vector3(wide * 0.5f + 0.05f, y0 + tall + 0.05f, 0.1f));
                    mb.PanelFront(picture, -wide * 0.5f, wide * 0.5f, y0, y0 + tall, 0.105f);
                }
                else
                {
                    mb.Box(p.SignMat, new Vector3(-sw * 0.5f, y0, 0), new Vector3(sw * 0.5f, y1, 0.12f));
                    signs.Add(new SignLabel
                    {
                        Text = p.Sign, Position = new Vector3(0, (y0 + y1) * 0.5f, 0.135f), Height = 0.42f, MaxWidth = sw - 0.5f,
                        Color = light ? new Color(0.16f, 0.15f, 0.15f) : new Color(0.88f, 0.86f, 0.78f),
                    });
                }
                // A sign hung out over the sidewalk, read as you walk along it.
                bool dead = p.Sign == "FOR LEASE" || p.Sign == "CLOSED" || p.Sign == "FOR SALE" || p.Sign == "NO TRESPASSING";
                if (!house && !civic && !dead && storeys >= 2 && (p.Id != null || Pick(p.Width, h, d, 2) == 0))
                {
                    string word = p.Sign.Length <= 10 ? p.Sign : p.Sign.Split(' ')[p.Sign.StartsWith("THE ") ? 1 : 0];
                    float bx = (Pick(d, p.Width, h, 2) == 0 ? 1f : -1f) * (hw - 0.45f), by = groundH + 0.95f;
                    string blade = SignPicture(p.Sign, "signblade_");
                    if (blade == null)
                    {
                        mb.Box("trim_dark", new Vector3(bx - 0.025f, by + 0.66f, 0), new Vector3(bx + 0.025f, by + 0.71f, 1.4f));
                        mb.Box("trim_dark", new Vector3(bx - 0.02f, by + 0.6f, 0.3f), new Vector3(bx + 0.02f, by + 0.66f, 0.34f));
                        mb.Box("trim_dark", new Vector3(bx - 0.02f, by + 0.6f, 1.26f), new Vector3(bx + 0.02f, by + 0.66f, 1.3f));
                    }
                    if (blade != null)
                    {
                        // A tall blade with its letters stacked, 3 wide to 8 tall, on two arms.
                        float bh = Mathf.Min(2.4f, h - groundH - 0.3f), bwid = bh * 0.375f, b0 = groundH + 0.25f;
                        mb.Box("trim_dark", new Vector3(bx - 0.025f, b0 + bh * 0.8f, 0), new Vector3(bx + 0.025f, b0 + bh * 0.8f + 0.05f, 0.3f));
                        mb.Box("trim_dark", new Vector3(bx - 0.025f, b0 + bh * 0.2f, 0), new Vector3(bx + 0.025f, b0 + bh * 0.2f + 0.05f, 0.3f));
                        mb.PanelSide(blade, bx + 0.03f, 0.25f, 0.25f + bwid, b0, b0 + bh, true);
                        mb.PanelSide(blade, bx - 0.03f, 0.25f, 0.25f + bwid, b0, b0 + bh, false);
                    }
                    else if (picture != null)
                    {
                        mb.Box("trim_dark", new Vector3(bx - 0.05f, by + 0.1f, 0.2f), new Vector3(bx + 0.05f, by + 0.6f, 1.9f));
                        mb.Box("trim_dark", new Vector3(bx - 0.025f, by + 0.66f, 1.4f), new Vector3(bx + 0.025f, by + 0.71f, 1.9f));
                        mb.PanelSide(picture, bx + 0.055f, 0.25f, 1.85f, by + 0.15f, by + 0.55f, true);
                        mb.PanelSide(picture, bx - 0.055f, 0.25f, 1.85f, by + 0.15f, by + 0.55f, false);
                    }
                    else
                    {
                        mb.Box(p.SignMat, new Vector3(bx - 0.05f, by, 0.2f), new Vector3(bx + 0.05f, by + 0.6f, 1.4f));
                        var ink = light ? new Color(0.16f, 0.15f, 0.15f) : new Color(0.88f, 0.86f, 0.78f);
                        signs.Add(new SignLabel { Text = word, Position = new Vector3(bx + 0.06f, by + 0.3f, 0.8f), Height = 0.3f, MaxWidth = 1.05f, Color = ink, Yaw = 90 });
                        signs.Add(new SignLabel { Text = word, Position = new Vector3(bx - 0.06f, by + 0.3f, 0.8f), Height = 0.3f, MaxWidth = 1.05f, Color = ink, Yaw = -90 });
                    }
                }
            }

            // ---- Door anchors ----
            for (int k = 0; k < p.Doors.Count; k++)
            {
                string name = k < p.DoorAnchors.Count ? p.DoorAnchors[k] : null;
                if (!string.IsNullOrEmpty(name)) anchors.Add(new LocalAnchor(name, new Vector3(p.Doors[k], 0, 1.0f), 0));
            }
            // Out in the yard, at the foot of the back step, facing away from the door. It stays down on the ground
            // like the front door's (the Carnegie plinth does not lift it).
            if (p.HasBackDoor && !house && !string.IsNullOrEmpty(p.BackDoorAnchor))
                anchors.Add(new LocalAnchor(p.BackDoorAnchor, new Vector3(p.BackDoor, 0, -d - BackStepOut - 0.6f), 180));

            // ---- Interior ----
            if (!p.Enterable)
            {
                if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id, new Vector3(p.Doors[0], 0, 1.0f), 0));
                foreach (var extra in p.ExtraAnchors) anchors.Add(new LocalAnchor(extra, new Vector3(p.Doors[0], 0, 1.0f), 0));
                return;
            }
            float xi0 = -hw + Wall, xi1 = hw - Wall, zi0 = -d + Wall, zi1 = -Wall, ceil = Mathf.Min(groundH - 0.2f, h - 0.75f);
            float dx = p.Doors[0];
            if (IsHome(p))
            {
                BuildHome(mb, p, anchors, props, new HomeFrame { Xi0 = xi0, Xi1 = xi1, Zf = zi1, Zb = zi0, Base = 0f, Level1 = groundH, UpperH = upperH, Storeys = storeys, TopCeil = h - 0.6f, Height = h });
                if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id, new Vector3(dx, 0, zi1 - 1.3f), 180));
                foreach (var extra in p.ExtraAnchors) anchors.Add(new LocalAnchor(extra, new Vector3(dx, 0, zi1 - 1.3f), 180));
                _recordHoles = false;
                return;
            }
            // A home upstairs takes its stair out of one end of the shop.
            var upstairs = Upstairs(p);
            float fullX0 = xi0, fullX1 = xi1;
            if (upstairs != null) UpstairsStrip(upstairs, xi0, xi1, ref xi0, ref xi1);
            var room = new Room { Mb = mb, P = p, Anchors = anchors, Props = props, X0 = xi0, X1 = xi1, Z0 = zi0, Z1 = zi1, Ceil = ceil, Door = dx };
            BeginInterior(mb, p.Id, p.Interior, xi0, xi1, zi0, zi1, ceil);
            Shell(room, FloorOf(p.Interior), WallOf(p.Interior));
            anchors.Add(new LocalAnchor(p.Id + "_inside", new Vector3(dx, 0, zi1 - 1.3f), 180));
            if (!millrace) ShopWindows(mb, p, xi0, xi1, zi1, ceil, dx);     // the Millrace's windows are blacked
            if (p.Interior == "diner") Diner(mb, p, anchors, xi0, xi1, zi0, zi1, ceil, dx, props);
            else if (p.Interior == "library") Library(mb, p, anchors, xi0, xi1, zi0, carnegie ? zi1 - Recess : zi1, ceil, dx, props);      // the Carnegie front sets its doorway back
            else if (!Furnish(room)) anchors.Add(new LocalAnchor(p.Id, new Vector3(dx, 0, (zi0 + zi1) * 0.5f), 0));
            for (int k = 0; k < p.ExtraAnchors.Count; k++)
            {
                string extra = p.ExtraAnchors[k];
                if (anchors.Exists(a => a.Name == extra)) continue;          // the room's template put it somewhere real
                anchors.Add(new LocalAnchor(extra, new Vector3(Mathf.Clamp(dx + (k + 1) * 1.5f, xi0 + 1f, xi1 - 1f), 0, zi0 + 1.4f), 0));
            }
            if (upstairs != null && !_plainPass)
            {
                var shop = LastInterior;
                BuildHome(mb, p, anchors, props, new HomeFrame { Xi0 = fullX0, Xi1 = fullX1, Zf = zi1, Zb = zi0, Base = 0f, Level1 = groundH, UpperH = upperH, Storeys = storeys, TopCeil = h - 0.6f, Height = h });
                // One lit box for the shop and the home over it, in the shop's mood. BuildHome began its own: keep the shop's.
                if (shop != null && LastInterior != null && LastInterior != shop)
                {
                    shop.Fixtures.AddRange(LastInterior.Fixtures);
                    shop.Min = Vector3.Min(shop.Min, LastInterior.Min); shop.Max = Vector3.Max(shop.Max, LastInterior.Max);
                    LastInterior = shop;
                }
            }
            _recordHoles = false;
            if (carnegie)
            {
                // Everything inside stands on the raised floor; the door anchors stay down on the walk.
                mb.Matrix = matrixBefore;
                for (int i = anchorsBefore; i < anchors.Count; i++)
                {
                    var a = anchors[i];
                    if (!p.DoorAnchors.Contains(a.Name) && a.Name != p.BackDoorAnchor) { a.Position.y += p.Plinth; anchors[i] = a; }
                }
                for (int i = propsBefore; i < props.Count; i++) { var f = props[i]; f.Position.y += p.Plinth; props[i] = f; }
            }
        }

        /// <summary>A plain shed: blank walls, roll-up doors, a strip of high windows.</summary>
        static void Warehouse(MeshBuilder mb, BuildingPlan p, System.Random rng, List<LocalAnchor> anchors, List<SignLabel> signs)
        {
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height, dx = Mathf.Clamp(p.Doors[0], -hw + 1f, hw - 1f);
            p.Doors[0] = dx;
            mb.Box(p.Wall, new Vector3(-hw, -p.Curb - Footing, -d), new Vector3(hw, h, 0));
            mb.Box("metal_dark", new Vector3(-hw - 0.05f, h, -d - 0.05f), new Vector3(hw + 0.05f, h + 0.12f, 0.05f));
            mb.Box("trim_dark", new Vector3(dx - 0.5f, 0, 0), new Vector3(dx + 0.5f, 2.1f, 0.07f));
            mb.PanelFront("door_steel", dx - 0.5f, dx + 0.5f, 0, 2.1f, 0.075f);
            int docks = Mathf.Max(1, Mathf.RoundToInt(p.Width / 9f));
            for (int i = 0; i < docks; i++)
            {
                float cx = -hw + (i + 0.5f) * p.Width / docks;
                if (Mathf.Abs(cx - dx) < 2.6f) continue;
                mb.Box("metal_dark", new Vector3(cx - 1.7f, 0, 0), new Vector3(cx + 1.7f, Mathf.Min(3.4f, h - 1.2f), 0.06f));
                mb.PanelFront("rollup", cx - 1.7f, cx + 1.7f, 0, Mathf.Min(3.4f, h - 1.2f), 0.065f);
                if (h > 5.6f) mb.Box(rng.NextDouble() < 0.3 ? "plywood" : "glass_blind", new Vector3(cx - 1.5f, h - 1.7f, 0), new Vector3(cx + 1.5f, h - 0.9f, 0.04f));
            }
            if (!string.IsNullOrEmpty(p.Sign))
            {
                float sw = Mathf.Min(p.Width - 0.8f, Mathf.Max(3f, p.Sign.Length * 0.42f + 1.2f)), y0 = Mathf.Min(h - 1.0f, 3.7f);
                string picture = SignPicture(p.Sign);
                string shaped = SignPicture(p.Sign, "signcut_");
                if (shaped != null)
                {
                    float wide = Mathf.Min(p.Width - 0.8f, 4.6f), tall = wide * 0.5f;
                    mb.PanelFront(shaped, dx - wide * 0.5f, dx + wide * 0.5f, y0 - 0.3f, y0 - 0.3f + tall, 0.14f);
                }
                else if (picture != null)
                {
                    float wide = Mathf.Min(p.Width - 0.8f, 4.4f), tall = wide / 4f;
                    mb.Box("trim_dark", new Vector3(dx - wide * 0.5f - 0.05f, y0 - 0.05f, 0), new Vector3(dx + wide * 0.5f + 0.05f, y0 + tall + 0.05f, 0.1f));
                    mb.PanelFront(picture, dx - wide * 0.5f, dx + wide * 0.5f, y0, y0 + tall, 0.105f);
                }
                else
                {
                    mb.Box(p.SignMat, new Vector3(dx - sw * 0.5f, y0, 0), new Vector3(dx + sw * 0.5f, y0 + 0.7f, 0.12f));
                    bool light = p.SignMat == "sign_white";
                    signs.Add(new SignLabel { Text = p.Sign, Position = new Vector3(dx, y0 + 0.35f, 0.135f), Height = 0.42f, MaxWidth = sw - 0.5f, Color = light ? new Color(0.16f, 0.15f, 0.15f) : new Color(0.88f, 0.86f, 0.78f) });
                }
            }
            for (int k = 0; k < p.Doors.Count; k++)
            {
                string name = k < p.DoorAnchors.Count ? p.DoorAnchors[k] : null;
                if (!string.IsNullOrEmpty(name)) anchors.Add(new LocalAnchor(name, new Vector3(p.Doors[k], 0, 1.0f), 0));
            }
            if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id, new Vector3(dx, 0, 1.0f), 0));
            foreach (var extra in p.ExtraAnchors) anchors.Add(new LocalAnchor(extra, new Vector3(dx, 0, 1.0f), 0));
        }

        /// <summary>How far the back step stands out from the back wall.</summary>
        const float BackStepOut = 1.1f;

        /// <summary>
        /// The back wall with its door: a service door, narrower and plainer than the front's, under a steel lintel,
        /// with a caged bulb over it and a concrete step down to the yard. In a building you can walk into it is a real
        /// door (DoorLeaf) that swings for whoever may use it; otherwise a shut steel door. The wall is the slab from
        /// z = -d to -d + Wall, its outside face at z = -d.
        /// </summary>
        static void BackWall(MeshBuilder mb, BuildingPlan p, float hw, float d, float h)
        {
            const float w = DoorWidth;                  // as wide as the front's, so the NavMesh bakes through it as it does there
            float x = Mathf.Clamp(p.BackDoor, -hw + Wall + w * 0.5f + 0.15f, hw - Wall - w * 0.5f - 0.15f);
            p.BackDoor = x;
            float ox0 = x - w * 0.5f, ox1 = x + w * 0.5f, oy1 = 2.2f, zb = -d, zi = -d + Wall;
            // The wall round the door and round any windows the inside has planned (BackGlass): real openings, so
            // you see out of them from inside and in from the yard.
            var holes = new List<Vector4> { new Vector4(ox0, ox1, 0, oy1) };
            var glass = BackGlass(p);
            if (glass != null) holes.AddRange(glass);
            AroundHoles(-hw + Wall, hw - Wall, 0, h, holes, (a0, a1, b0, b1) => mb.Box(p.Wall, new Vector3(a0, b0, zb), new Vector3(a1, b1, zi)));
            // Outside: a rusted steel lintel, dark jambs, a worn threshold, and the stop across the head inside.
            mb.Box("metal_dark", new Vector3(ox0 - 0.22f, oy1, zb - 0.05f), new Vector3(ox1 + 0.22f, oy1 + 0.17f, zb + 0.02f));
            mb.Box("trim_dark", new Vector3(ox0 - 0.07f, 0, zb - 0.035f), new Vector3(ox0, oy1, zb + 0.02f));
            mb.Box("trim_dark", new Vector3(ox1, 0, zb - 0.035f), new Vector3(ox1 + 0.07f, oy1, zb + 0.02f));
            mb.Box("trim_dark", new Vector3(ox0, oy1 - 0.035f, zi - 0.09f), new Vector3(ox1, oy1, zi - 0.045f));
            string mat = p.Interior == "home" || p.BackDoorWho == "residents" ? "door_flat" : "door_steel";
            if (p.Enterable && _doorsOut != null && !_plainPass)
                DoorLeaf(mb, new Vector3(x, 0, -d + Wall * 0.5f), 180f, w - 0.02f, oy1 - 0.035f, mat, p.BackDoorWho ?? "anyone", p.BackDoorPropped);
            else
            {
                mb.Box("trim_dark", new Vector3(ox0, 0, zb + 0.08f), new Vector3(ox1, oy1, zb + 0.14f));
                mb.PanelBack(mat, ox0, ox1, 0, oy1, zb + 0.075f);
            }
            RecordBackHole(ox0, ox1, 0, oy1, zi);
            // The step: a slab at floor level, then steps down to the yard, however far that is (the Carnegie
            // library's floor stands on its plinth).
            // As wide as the path that leads from it (TownGenerator.BackPaths), so the NavMesh keeps a way across it.
            float drop = float.IsNaN(p.BackDrop) ? p.Curb + p.Plinth : Mathf.Max(0f, p.BackDrop + p.Plinth);
            float sw0 = x - w * 0.5f - 0.5f, sw1 = x + w * 0.5f + 0.5f;
            mb.Box("concrete", new Vector3(sw0, -drop - 0.3f, zb - BackStepOut), new Vector3(sw1, 0, zb));
            int steps = Mathf.CeilToInt(drop / 0.18f - 0.01f);
            for (int i = 1; i < steps; i++)
            {
                float top = -drop * i / steps;
                mb.Box("concrete", new Vector3(sw0, -drop - 0.3f, zb - BackStepOut - 0.3f * i), new Vector3(sw1, top, zb - BackStepOut - 0.3f * (i - 1)));
            }
            // The door's NavMesh link reaches past the step and its stairs to the yard, where the back door's anchor stands.
            if (_doorsOut != null && _doorsOut.Count > 0 && _doorsOut[_doorsOut.Count - 1].Back)
            {
                var last = _doorsOut[_doorsOut.Count - 1];
                last.Reach = Wall * 0.5f + BackStepOut + 0.3f * Mathf.Max(0, steps - 1) + 0.6f;
                last.ReachDown = drop;
                _doorsOut[_doorsOut.Count - 1] = last;
            }
            // A caged bulb over the door.
            mb.Box("metal_dark", new Vector3(x - 0.11f, oy1 + 0.32f, zb - 0.2f), new Vector3(x + 0.11f, oy1 + 0.36f, zb));
            mb.Box("light", new Vector3(x - 0.07f, oy1 + 0.2f, zb - 0.17f), new Vector3(x + 0.07f, oy1 + 0.32f, zb - 0.05f));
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
            if (fill == Fill.Glass || fill == Fill.OpenDoor) RecordHole(ox0, ox1, oy0, oy1, fill == Fill.Glass);
            if (!isDoor) mb.Box("trim", new Vector3(ox0 - 0.1f, oy0 - 0.08f, -0.02f), new Vector3(ox1 + 0.1f, oy0, 0.08f));
            switch (fill)
            {
                case Fill.Glass:
                    mb.Box("trim_dark", new Vector3(ox0, oy0, -0.16f), new Vector3(ox1, oy1, -0.10f));
                    if (glass == "plywood") mb.PanelFront("win_board", ox0, ox1, oy0, oy1, -0.095f);
                    else if (glass == "glass_blind") mb.PanelFront("win_blind_" + (1 + Pick(ox0 + _seedA, oy0, _seedB, 2)), ox0, ox1, oy0, oy1, -0.095f);
                    else mb.PanelFront("win_" + (1 + Pick(ox0 + _seedA, oy0, _seedB, 5)), ox0, ox1, oy0, oy1, -0.095f);
                    break;
                case Fill.Shop:
                    mb.Box("trim_dark", new Vector3(ox0, oy0, -0.16f), new Vector3(ox1, oy1, -0.10f));
                    if (glass == "plywood") mb.PanelFront("win_board", ox0, ox1, oy0, oy1, -0.095f, Mathf.Max(1f, Mathf.Round((ox1 - ox0) / 1.4f)));
                    else if (glass == "vacant") mb.PanelFront("shop_vacant_" + (1 + Pick(ox0 + _seedA, oy0, _seedB, 2)), ox0, ox1, oy0, oy1, -0.095f);
                    else mb.PanelFront("shop_" + (1 + Pick(ox0 + _seedA, oy0, _seedB, 4)), ox0, ox1, oy0, oy1, -0.095f);
                    mb.Box("trim_dark", new Vector3(ox0, oy0, -0.11f), new Vector3(ox0 + 0.05f, oy1, -0.06f));
                    mb.Box("trim_dark", new Vector3(ox1 - 0.05f, oy0, -0.11f), new Vector3(ox1, oy1, -0.06f));
                    break;
                case Fill.Door:
                    mb.Box("trim_dark", new Vector3(ox0, oy0, -0.20f), new Vector3(ox1, oy1, -0.12f));
                    mb.PanelFront(doorMat ?? "door_flat", ox0, ox1, oy0, oy1, -0.115f);
                    break;
                case Fill.OpenDoor:
                    // A real door in the opening, which swings open for whoever walks up. A dark stop across the head for it to shut
                    // against; none down the sides, which would narrow a doorway that only just bakes through at 1.4 m.
                    mb.Box("trim_dark", new Vector3(ox0, oy1 - 0.035f, -0.20f), new Vector3(ox1, oy1, -0.155f));
                    DoorLeaf(mb, new Vector3((ox0 + ox1) * 0.5f, oy0, -Wall * 0.5f), 0, ox1 - ox0 - 0.02f, oy1 - oy0 - 0.035f, doorMat ?? "door_shop");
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

        static void Diner(MeshBuilder mb, BuildingPlan p, List<LocalAnchor> anchors, float xi0, float xi1, float zi0, float zi1, float ceil, float dx, List<LocalProp> props)
        {
            float depth = zi1 - zi0;
            float zc = zi0 + depth * 0.48f;                 // counter line
            float zk = zc - 1.9f;                           // kitchen partition
            bool kitchen = zk - zi0 > 2.0f;
            float cx0 = xi0 + 1.3f, cx1 = xi1 - 3.0f;

            // Counter with stools on the customer side. The top overhangs the front panel by 0.18 m so a sitter's knees go
            // under it and their forearms can rest on it: its edge is 0.30 m in front of the stool (TownSeats "seat:stool").
            mb.Box("counter", new Vector3(cx0, 0, zc - 0.32f), new Vector3(cx1, 1.0f, zc + 0.32f));
            mb.Box("steel", new Vector3(cx0 - 0.04f, 1.0f, zc - 0.38f), new Vector3(cx1 + 0.04f, 1.05f, zc + 0.5f));
            int stool = 0;
            for (float x = cx0 + 0.6f; x < cx1 - 0.3f; x += 0.95f)
            {
                mb.Prism("steel", new Vector3(x, 0, zc + 0.8f), 0.05f, 0.6f, 5);
                mb.Prism("steel", new Vector3(x, 0.27f, zc + 0.8f), 0.17f, 0.025f, 8);     // the foot ring
                mb.Prism("seat", new Vector3(x, 0.6f, zc + 0.8f), 0.19f, 0.08f, 8);
                props.Add(new LocalProp("seat:stool", new Vector3(x, 0, zc + 0.8f), 180));
                // A seat somebody can be sat on: on the stool, facing the counter.
                if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id + "_stool_" + (++stool), new Vector3(x, 0, zc + 0.8f), 180));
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
                props.Add(new LocalProp("fryer", new Vector3(xi0 + 0.95f, 0, zi0 + 0.42f), 0));
                props.Add(new LocalProp("fryer", new Vector3(xi0 + 1.75f, 0, zi0 + 0.42f), 0));
                mb.Box("metal", new Vector3(xi0 + 0.4f, 1.95f, zi0), new Vector3(xi0 + 4.4f, 2.4f, zi0 + 0.9f));
                // Griddle, prep table and the fridge along the rest of the back wall.
                props.Add(new LocalProp("stove", new Vector3(xi0 + 3.2f, 0, zi0 + 0.44f), 0));
                mb.Box("steel", new Vector3(xi0 + 4.6f, 0.86f, zi0), new Vector3(px1 - 2.0f, 0.9f, zi0 + 0.75f));
                mb.Box("steel", new Vector3(xi0 + 4.65f, 0, zi0 + 0.05f), new Vector3(xi0 + 4.71f, 0.86f, zi0 + 0.7f));
                mb.Box("steel", new Vector3(px1 - 2.11f, 0, zi0 + 0.05f), new Vector3(px1 - 2.05f, 0.86f, zi0 + 0.7f));
                mb.Box("metal", new Vector3(xi0 + 4.6f, 1.5f, zi0), new Vector3(px1 - 2.0f, 1.55f, zi0 + 0.4f));
                props.Add(new LocalProp("fridge", new Vector3(px1 - 1.1f, 0, zi0 + 0.42f), 0));
                CeilingLights(mb, xi0, px1, zi0, zk, ceil);      // the kitchen has its own tubes, behind the partition
                // The place itself is the customers' side of the counter: that is where people who come in stand.
                // The kitchen is the cook's. Whoever is named after the underscore stands at their own spot.
                anchors.Add(new LocalAnchor(p.Id, new Vector3((cx0 + cx1) * 0.5f, 0, zc + 1.5f), 180));
                anchors.Add(new LocalAnchor(p.Id + "_kitchen", new Vector3(xi0 + 1.3f, 0, zi0 + 1.78f), 180));
                anchors.Add(new LocalAnchor(p.Id + "_rick", new Vector3(xi0 + 3.7f, 0, zi0 + 1.05f), 180));
                // Where the shift is worked by hand: in front of the flat-top, and the kitchen side of the pass.
                anchors.Add(new LocalAnchor(p.Id + "_griddle", new Vector3(xi0 + 3.2f, 0, zi0 + 1.5f), 180));
                anchors.Add(new LocalAnchor(p.Id + "_pass", new Vector3(xi0 + 4.6f, 0, zk - 0.75f), 0));
            }
            else
            {
                anchors.Add(new LocalAnchor(p.Id, new Vector3((cx0 + cx1) * 0.5f, 0, zc - 0.9f), 0));
            }
            props.Add(new LocalProp("register", new Vector3(cx1 - 0.5f, 1.05f, zc), 0));
            props.Add(new LocalProp("coffee_machine", new Vector3(cx0 + 0.5f, 1.05f, zc - 0.05f), 180));
            props.Add(new LocalProp("jukebox", new Vector3(xi1 - 0.6f, 0, zc + 0.2f), 270));
            mb.PanelSide("poster_menu", xi1 - 0.02f, zc + 1.4f, zc + 2.6f, 1.3f, 2.2f, false);
            CeilingLights(mb, xi0, xi1, zc + 0.3f, zi1, ceil);
            anchors.Add(new LocalAnchor(p.Id + "_counter", new Vector3((cx0 + cx1) * 0.5f, 0, zc + 1.5f), 180));
            anchors.Add(new LocalAnchor(p.Id + "_behind_counter", new Vector3((cx0 + cx1) * 0.5f, 0, zc - 0.8f), 0));

            // Booths along the front windows, either side of the door.
            for (float x = xi0 + 0.15f; x + 1.9f < xi1; x += 2.05f)
            {
                if (x < dx + 1.5f && x + 1.9f > dx - 1.5f) continue;
                Booth(mb, x, zi1);
                BoothSeats(props, x, zi1);
            }
        }

        /// <summary>The two benches of a booth as places to sit, facing each other across the table. People get in from the room side.</summary>
        public static void BoothSeats(List<LocalProp> props, float x, float zFront, string kind = "booth") { BoothSeats(props, x, zFront, Matrix4x4.identity, kind); }

        /// <summary>The same for a booth built under a turn, such as one set against a wall: place is the turn the booth was built with.</summary>
        public static void BoothSeats(List<LocalProp> props, float x, float zFront, Matrix4x4 place, string kind = "booth")
        {
            float z = zFront - 0.9f, turn = place.rotation.eulerAngles.y;
            props.Add(new LocalProp("seat:" + kind + "_right", place.MultiplyPoint3x4(new Vector3(x + 0.27f, 0, z)), 90 + turn));
            props.Add(new LocalProp("seat:" + kind + "_left", place.MultiplyPoint3x4(new Vector3(x + 1.63f, 0, z)), 270 + turn));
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

        static void Library(MeshBuilder mb, BuildingPlan p, List<LocalAnchor> anchors, float xi0, float xi1, float zi0, float zi1, float ceil, float dx, List<LocalProp> props)
        {
            // Front desk to one side of the door, facing it. This is where Elena works.
            float side = dx > (xi0 + xi1) * 0.5f ? -1f : 1f;
            float d0 = dx + side * 1.6f, d1 = dx + side * 4.4f;
            float dz = zi1 - 3.2f;
            mb.Box("wood", new Vector3(Mathf.Min(d0, d1), 0, dz - 0.35f), new Vector3(Mathf.Max(d0, d1), 1.0f, dz + 0.35f));
            mb.Box("wood", new Vector3(d1 - 0.35f, 0, dz - 1.6f), new Vector3(d1 + 0.35f, 1.0f, dz - 0.35f));
            mb.Box("metal_dark", new Vector3((d0 + d1) * 0.5f - 0.25f, 1.0f, dz - 0.2f), new Vector3((d0 + d1) * 0.5f + 0.25f, 1.38f, dz - 0.12f));
            // A reading lamp on the desk: Elena's pool of warm light when the room is dark around it.
            float lx = (d0 + d1) * 0.5f + side * 0.9f;
            mb.Box("metal_dark", new Vector3(lx - 0.08f, 1.0f, dz - 0.08f), new Vector3(lx + 0.08f, 1.03f, dz + 0.08f));
            mb.Box("metal_dark", new Vector3(lx - 0.012f, 1.03f, dz - 0.012f), new Vector3(lx + 0.012f, 1.36f, dz + 0.012f));
            mb.Box("light", new Vector3(lx - 0.16f, 1.34f, dz - 0.07f), new Vector3(lx + 0.16f, 1.42f, dz + 0.07f));
            Fixture(mb, "lamp", new Vector3(lx, 1.32f, dz));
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
            props.Add(new LocalProp("card_catalog", new Vector3(dx - side * 2.4f, 0, zi1 - 0.45f), 180));
            props.Add(new LocalProp("plant", new Vector3(dx - side * 4.2f, 0, zi1 - 0.6f), 0));
            props.Add(new LocalProp("armchair", new Vector3(dx - side * 6.0f, 0, zi1 - 0.8f), 180));
            mb.PanelBack("poster_notice", dx - side * 1.0f - 0.5f, dx - side * 1.0f + 0.5f, 1.2f, 2.0f, zi1 - 0.02f);
            CeilingLights(mb, xi0, xi1, zi0, zi1, ceil);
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
