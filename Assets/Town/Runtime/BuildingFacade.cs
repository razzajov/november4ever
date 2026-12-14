using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// What a western Pennsylvania mill-town main street front has, after the photographs in Docs/BuildingPass/refs:
    /// two- and three-storey brick "two-part commercial blocks" with a shop below and flats above. Each front picks
    /// its own roofline (a corbelled brick cornice, a bracketed sheet-metal one, a stepped or gabled parapet with a
    /// date stone, or a cornice long since torn off and capped in flashing), its window heads (stone lintels, brick
    /// arches, Italianate hoods), single or paired tall windows, sometimes an oriel. The shop gets cast-iron piers, a
    /// transom and a fascia, or a 1970s shingled pent roof; its brick may be painted over or faced in permastone.
    /// Then age: windows bricked up in block, air conditioners in the sash, streaks under sills, cornices that sag,
    /// chimneys, side parapets that step down. All choices come from the building's own seed, never the town's dice,
    /// so the rest of the town stays where it was. The Millrace (its own front), the library, houses, warehouses and
    /// the church keep their builders.
    /// </summary>
    public static partial class BuildingBuilder
    {
        enum CrownKind { Corbel, Bracketed, Stepped, Gable, Lost }
        enum HeadKind { Lintel, Arch, Hood }

        sealed class FrontLook
        {
            public bool On;
            public Look K;
            public CrownKind Crown;
            public HeadKind Head;
            public string Paint;          // cornice, hoods, oriel, piers
            public string GroundWall;     // the shop floor's face: the brick, painted over, or permastone
            public string Coping;
            public string Infill;
            public string Accent;         // the contrasting stone or brick of lintels, sills, corbels and string courses
            public bool Paired, Oriel, Pent, Piers, Transom, Pilasters, SillCourse;
            public float Parapet;
            public float Tilt, Sag;        // metres the cornice is off level end to end, and sinks in the middle
            public string DateStone;
            public Rect Sign;             // the shop sign on the front, which windows, heads and air conditioners keep clear of
        }

        static FrontLook _front = new FrontLook();

        static readonly string[] Paints = { "paint_green", "paint_cream", "paint_brown", "paint_maroon", "trim_dark", "paint_grey" };
        static readonly string[] GroundPaints = { "paint_cream", "paint_green", "paint_maroon", "paint_grey", "paint_whitewash" };
        static readonly string[] Names = { "HAUSER", "KRAUSS", "LYNCH", "I.O.O.F.", "DOLAN", "SOKOL", "WEISS", "McCREADY", "BRANDT", "ORR", "F.O.E.", "KOVACH" };

        /// <summary>Works out the front's character, or switches the dressing off for buildings that have their own.</summary>
        static void Dress(BuildingPlan p, bool carnegie, int storeys)
        {
            _front = new FrontLook();
            if (_plainPass || carnegie || p.Plain) return;
            if (p.Style != "shop" && p.Style != "civic") return;
            if (p.Id == "bar" || p.Id == "library" || p.Interior == "garage" || !string.IsNullOrEmpty(p.Feature)) return;      // the garage is a plain block front (TownWild.GarageDress)
            // A named building's look follows its name alone, so moving or resizing it keeps its character. Filler goes by its size.
            int seed = !string.IsNullOrEmpty(p.Id) ? StableId(p.Id) * 7919 + 17
                : Mathf.RoundToInt(p.Width * 173f) * 7907 + Mathf.RoundToInt(p.Depth * 89f) * 100003 + Mathf.RoundToInt(p.Height * 61f) * 37 + Mathf.RoundToInt(p.Doors[0] * 23f);
            var k = new Look { R = new System.Random(seed) };
            var f = _front;
            f.On = true; f.K = k;
            {
                float unit = p.Height / (1.13f + (storeys - 1));
                f.Sign = SignRect(p, storeys, storeys == 1 ? p.Height : unit * 1.13f, p.Height);
            }
            bool civic = p.Style == "civic";
            bool brick = p.Wall != null && (p.Wall.StartsWith("brick") || p.Wall == "stone");      // masonry, for corbels, pilasters and accents

            // The roofline. Walk-ups are mostly corbelled brick; shops take anything; one-storey shops want a tall parapet.
            float r = (float)k.R.NextDouble();
            if (civic) f.Crown = r < 0.5f ? CrownKind.Corbel : r < 0.76f ? CrownKind.Bracketed : r < 0.82f ? CrownKind.Lost : r < 0.92f ? CrownKind.Stepped : CrownKind.Gable;
            else if (storeys == 1) f.Crown = r < 0.4f ? CrownKind.Stepped : r < 0.7f ? CrownKind.Gable : r < 0.85f ? CrownKind.Corbel : CrownKind.Lost;
            else f.Crown = r < 0.28f ? CrownKind.Bracketed : r < 0.5f ? CrownKind.Corbel : r < 0.64f ? CrownKind.Stepped : r < 0.76f ? CrownKind.Gable : CrownKind.Lost;
            if (!brick && f.Crown == CrownKind.Corbel) f.Crown = CrownKind.Bracketed;      // a corbel table wants brick
            f.Parapet = f.Crown == CrownKind.Bracketed ? k.F(0.35f, 0.6f) : f.Crown == CrownKind.Lost ? k.F(0.25f, 0.6f) : storeys == 1 ? k.F(0.7f, 1.3f) : k.F(0.45f, 1.15f);
            if (f.Crown == CrownKind.Corbel) f.Parapet = Mathf.Max(f.Parapet, k.F(0.78f, 1.1f));      // room for the corbel table above the top windows
            f.Head = civic ? (k.Chance(0.6f) ? HeadKind.Lintel : HeadKind.Arch) : (HeadKind)k.Int(3);
            f.Paint = Paints[k.Int(Paints.Length)];
            // Buff stone or sandstone on red brick, dark brick on buff, as in the Homestead and South Side photographs.
            if (!brick) f.Accent = "trim";
            else if (p.Wall == "stone") f.Accent = "stone_buff";
            else if (p.Wall == "brick_tan") f.Accent = k.Chance(0.6f) ? "brick_dark" : "stone";
            else f.Accent = k.Chance(0.55f) ? "stone_buff" : k.Chance(0.5f) ? "stone" : "brick_dark";
            f.Pilasters = brick && k.Chance(civic ? 0.55f : 0.35f);
            f.SillCourse = k.Chance(0.4f);
            f.Coping = k.Chance(0.6f) ? "stone" : "metal";
            f.Infill = k.Chance(0.55f) ? "block" : "brick_patch";
            // Masonry barely sags; sheet metal and a cornice line that has lost its support do. Within the playbook's 5 to 45 cm.
            f.Tilt = (k.Chance(0.5f) ? 1 : -1) * k.F(0.03f, 0.14f);
            f.Sag = f.Crown == CrownKind.Bracketed || f.Crown == CrownKind.Lost ? k.F(0.07f, 0.16f) : k.F(0.02f, 0.06f);
            f.Paired = k.Chance(civic ? 0.25f : 0.45f);
            f.Oriel = storeys >= 2 && p.Width >= 7f && k.Chance(civic ? 0.25f : 0.45f);
            f.Piers = !civic && k.Chance(0.75f);
            f.Transom = !civic && k.Chance(0.7f);
            f.Pent = !civic && string.IsNullOrEmpty(p.Awning) && storeys >= 2 && k.Chance(0.22f);

            // The shop floor's face. Brick painted over in one colour, a permastone remodel, or left as it was.
            f.GroundWall = p.Wall;
            if (!civic && brick)
            {
                float g = (float)k.R.NextDouble();
                if (g < 0.3f) f.GroundWall = GroundPaints[k.Int(GroundPaints.Length)];
                else if (g < 0.4f) f.GroundWall = "permastone";
            }
            if (f.Crown == CrownKind.Stepped || f.Crown == CrownKind.Gable || (f.Crown == CrownKind.Corbel && k.Chance(0.3f)))
            {
                int year = 1888 + k.Int(38);
                f.DateStone = k.Chance(0.45f) ? year.ToString() : k.Chance(0.5f) ? Names[k.Int(Names.Length)] + " " + year : Names[k.Int(Names.Length)] + " BLOCK";
            }
        }

        static int StableId(string id)
        {
            int h = 0;
            if (id != null) foreach (char c in id) h = (h * 31 + c) % 100003;
            return h;
        }

        /// <summary>Where the building's own sign will hang on the front, worked out the way Build places it. Empty when there is none.</summary>
        static Rect SignRect(BuildingPlan p, int storeys, float groundH, float h)
        {
            if (string.IsNullOrEmpty(p.Sign) || p.Style == "house") return Rect.zero;
            if (SignPicture(p.Sign, "signcut_") != null)
            {
                float tall = Mathf.Clamp(p.Width * 0.2f, 1.4f, 2.4f), wide = Mathf.Min(p.Width - 0.4f, tall * 2f);
                tall = wide * 0.5f;
                float b0 = storeys == 1 ? h - tall * 0.4f : groundH + 0.02f;
                return Rect.MinMaxRect(-wide * 0.5f, b0, wide * 0.5f, b0 + tall);
            }
            float y0 = storeys == 1 ? h - 0.82f : groundH + 0.08f;
            if (SignPicture(p.Sign) != null)
            {
                float tall = Mathf.Clamp(p.Width * 0.085f, 0.8f, 1.25f), wide = Mathf.Min(p.Width - 0.5f, tall * 4f);
                tall = wide / 4f;
                return Rect.MinMaxRect(-wide * 0.5f - 0.05f, y0 - 0.05f, wide * 0.5f + 0.05f, y0 + tall + 0.05f);
            }
            float sw = Mathf.Min(p.Width - 0.8f, Mathf.Max(3f, p.Sign.Length * 0.42f + 1.2f));
            return Rect.MinMaxRect(-sw * 0.5f, y0, sw * 0.5f, y0 + 0.7f);
        }

        /// <summary>How high a shop window's opening runs: up through a transom when the front has one.</summary>
        static float ShopTop(BuildingPlan p, float windowTop, int storeys, float groundH)
        {
            var f = _front;
            if (!f.On || !f.Transom || p.Style != "shop") return windowTop;
            float top = storeys == 1 ? Mathf.Min(groundH - 0.9f, windowTop + 1.0f) : groundH - 0.16f;
            return Mathf.Min(windowTop + 0.48f, top - 0.25f) > windowTop + 0.2f ? Mathf.Min(windowTop + 0.48f, top - 0.25f) : windowTop;
        }

        /// <summary>
        /// A shop bay with its door: display windows either side of the door over a low bulkhead, so the shop floor is glass
        /// between piers rather than a wall with a door in it. The door stays exactly where the plan puts it.
        /// Returns false when the front is not dressed, and the plain door bay is built instead.
        /// </summary>
        /// <summary>The side lights ShopDoorBay glazed beside the last Build's shop door (x0, x1, sill, head), building x: a room that lines its front wall leaves them clear.</summary>
        internal static readonly List<Vector4> DoorLites = new List<Vector4>();

        static bool ShopDoorBay(MeshBuilder mb, BuildingPlan p, float x0, float x1, float groundH, float windowTop, float cx, Fill doorFill, string doorMat, bool mainDoor)
        {
            if (!_front.On || p.Style != "shop" || p.Interior == "garage" || !mainDoor) return false;
            float d0 = cx - DoorWidth * 0.5f - 0.2f, d1 = cx + DoorWidth * 0.5f + 0.2f;
            if (d0 - x0 < 0.9f && x1 - d1 < 0.9f) return false;
            string wall = GroundWall(p);
            Fill lite = p.Enterable ? Fill.OpenWindow : Fill.Shop;
            string glass = p.Vacant ? "vacant" : "glass";
            float a = Mathf.Max(x0, d0 - 0.0f), b = Mathf.Min(x1, d1);
            if (p.Enterable && !_plainPass)
            {
                if (d0 - x0 >= 0.9f) DoorLites.Add(new Vector4(x0 + 0.22f, a - 0.05f, 0.62f, windowTop));
                if (x1 - d1 >= 0.9f) DoorLites.Add(new Vector4(b + 0.05f, x1 - 0.22f, 0.62f, windowTop));
            }
            if (d0 - x0 >= 0.9f) { Bay(mb, wall, x0, a, 0, groundH, x0 + 0.22f, a - 0.05f, 0.62f, windowTop, lite, null, glass); mb.Box("bulkhead", new Vector3(x0 + 0.17f, 0, 0), new Vector3(a, 0.54f, 0.05f)); }
            else mb.Box(wall, new Vector3(x0, 0, -Wall), new Vector3(a, groundH, 0));
            if (x1 - d1 >= 0.9f) { Bay(mb, wall, b, x1, 0, groundH, b + 0.05f, x1 - 0.22f, 0.62f, windowTop, lite, null, glass); mb.Box("bulkhead", new Vector3(b, 0, 0), new Vector3(x1 - 0.17f, 0.54f, 0.05f)); }
            else mb.Box(wall, new Vector3(b, 0, -Wall), new Vector3(x1, groundH, 0));
            Bay(mb, wall, a, b, 0, groundH, cx - DoorWidth * 0.5f, cx + DoorWidth * 0.5f, 0, DoorHeight, doorFill, doorMat);
            return true;
        }

        /// <summary>The wall the ground floor bays are built of.</summary>
        static string GroundWall(BuildingPlan p) { return _front.On ? _front.GroundWall : p.Wall; }

        // ---- The shop floor ----

        /// <summary>Cast-iron piers between the bays, a strip of transom lights, and a fascia and cornice over the shop, or a shingled pent roof.</summary>
        static void Storefront(MeshBuilder mb, BuildingPlan p, int bays, float bw, float groundH, float windowTop, int storeys, int[] doorOfBay)
        {
            var f = _front; var k = f.K;
            if (!f.On || p.Style != "shop") return;
            float hw = p.Width * 0.5f;
            float top = storeys == 1 ? Mathf.Min(groundH - 0.9f, windowTop + 1.0f) : groundH - 0.16f;
            string pier = f.Paint == "paint_cream" ? "trim_dark" : f.Paint;

            // Transom lights over the display windows.
            // Transom lights over the display windows: the shop opening runs up past the window head (ShopTop),
            // and here a bar across it, glazing bars and glass, set back in the opening like the window below.
            float t0 = windowTop, t1 = ShopTop(p, windowTop, storeys, groundH);
            if (t1 > t0 + 0.2f)
                for (int i = 0; i < bays; i++)
                {
                    if (doorOfBay[i] >= 0 || p.Interior == "garage") continue;
                    float inset = 0.22f, x0 = -hw + i * bw + inset, x1 = -hw + (i + 1) * bw - inset;
                    mb.Box("trim_dark", new Vector3(x0, t0 - 0.04f, -0.2f), new Vector3(x1, t0 + 0.06f, -0.06f));
                    if (!p.Enterable) mb.PanelFront(p.Vacant ? "glass_blind" : "glass", x0, x1, t0 + 0.06f, t1, -0.09f);
                    int lights = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 0.42f));
                    for (int j = 1; j < lights; j++)
                    {
                        float x = Mathf.Lerp(x0, x1, j / (float)lights);
                        mb.Box("trim_dark", new Vector3(x - 0.02f, t0, -0.12f), new Vector3(x + 0.02f, t1, -0.07f));
                    }
                }

            // Piers at each bay line, with a plinth and a cap.
            if (f.Piers)
                for (int i = 0; i <= bays; i++)
                {
                    float x = Mathf.Clamp(-hw + i * bw, -hw + 0.17f, hw - 0.17f);
                    mb.Box(pier, new Vector3(x - 0.16f, 0, 0), new Vector3(x + 0.16f, top, 0.1f));
                    mb.Box(pier, new Vector3(x - 0.2f, 0, 0), new Vector3(x + 0.2f, 0.45f, 0.14f));
                    mb.Box(pier, new Vector3(x - 0.21f, top - 0.18f, 0), new Vector3(x + 0.21f, top, 0.16f));
                }

            if (f.Pent)
            {
                // The 1970s remodel: a strip of shingle roof across the shop, hiding the old sign band.
                float y1 = groundH + 0.25f, y0 = windowTop + 0.18f, out0 = 0.85f;
                string shingle = k.Chance(0.5f) ? "roof_brown" : "roof";
                float sag = k.F(0.02f, 0.07f);
                var warp = mb.Warp;
                mb.Warp = q => { q.y -= sag * Mathf.Sin(Mathf.PI * Mathf.Clamp01((q.x + hw) / (2f * hw))) * Mathf.Clamp01(q.z / out0); return q; };
                int pieces = Mathf.Max(2, Mathf.RoundToInt(hw));
                for (int j = 0; j < pieces; j++)
                {
                    float xa = Mathf.Lerp(-hw, hw, j / (float)pieces), xb = Mathf.Lerp(-hw, hw, (j + 1) / (float)pieces);
                    mb.QuadFacing(shingle, new Vector3(xa, y1, 0.02f), new Vector3(xb, y1, 0.02f), new Vector3(xb, y0, out0), new Vector3(xa, y0, out0), new Vector3(0, 1, 1));
                    mb.QuadFacing("wood", new Vector3(xa, y1 - 0.02f, 0.02f), new Vector3(xb, y1 - 0.02f, 0.02f), new Vector3(xb, y0 - 0.02f, out0), new Vector3(xa, y0 - 0.02f, out0), new Vector3(0, -1, -1));
                    mb.Box("trim_dark", new Vector3(xa, y0 - 0.16f, out0 - 0.04f), new Vector3(xb, y0 + 0.02f, out0 + 0.02f));
                }
                foreach (float x in new[] { -hw, hw })
                    mb.TriFacing(shingle, new Vector3(x, y1, 0.02f), new Vector3(x, y0, 0.02f), new Vector3(x, y0, out0), new Vector3(x < 0 ? -1 : 1, 0, 0));
                mb.Warp = warp;
                return;
            }

            // The fascia the sign hangs on, and the cornice that caps the shop.
            float fa = Mathf.Max(t1 + 0.06f, windowTop + 0.2f);
            if (top - fa > 0.2f) mb.Box(f.Paint, new Vector3(-hw + 0.05f, fa, 0), new Vector3(hw - 0.05f, top, 0.07f));
            mb.Box(f.Paint, new Vector3(-hw, top, 0), new Vector3(hw, top + 0.12f, 0.2f));
            mb.Box(f.Paint, new Vector3(-hw - 0.03f, top + 0.12f, 0), new Vector3(hw + 0.03f, top + 0.2f, 0.27f));
            if (storeys > 1 && k.Chance(0.5f)) mb.PanelFront("wear_streak", -hw + k.F(0.3f, hw), -hw + k.F(hw, 2f * hw - 0.3f), fa - 0.9f, fa, 0.075f);
        }

        // ---- Upper floors ----

        /// <summary>The windows of one upper bay: one tall window or a pair, with their heads and sills, and what age has put in them.</summary>
        static void UpperBay(MeshBuilder mb, BuildingPlan p, float x0, float x1, float y0, float y1, int storey, int storeys, string glass)
        {
            var f = _front; var k = f.K;
            float cx = (x0 + x1) * 0.5f, bw = x1 - x0;
            float sill = y0 + 0.78f, head = y0 + Mathf.Min(2.5f, y1 - y0 - 0.5f);
            if (storey == storeys - 1 && storeys >= 3) head -= 0.2f;    // the top floor's windows are a little shorter
            bool paired = f.Paired && bw >= 2.9f;
            float wide = paired ? cx + 0.15f + Mathf.Min(0.95f, (bw - 0.7f) * 0.5f) - cx : (p.Style == "civic" ? 0.62f : 0.6f);
            if (Overlaps(f.Sign, cx - wide, cx + wide, sill, head))
            {
                // The sign covers this window's lower part: start the window above it, or wall it over if too little is left.
                float above = f.Sign.yMax + 0.15f;
                if (head - above >= 0.9f) sill = above;
                else { mb.Box(p.Wall, new Vector3(x0, y0, -Wall), new Vector3(x1, y1, 0)); return; }
            }
            if (paired)
            {
                float w = Mathf.Min(0.95f, (bw - 0.7f) * 0.5f), pier = 0.15f;
                Bay(mb, p.Wall, x0, cx, y0, y1, cx - pier - w, cx - pier, sill, head, Fill.Glass, null, glass);
                Bay(mb, p.Wall, cx, x1, y0, y1, cx + pier, cx + pier + w, sill, head, Fill.Glass, null, glass);
                if (f.Head == HeadKind.Lintel) WindowHead(mb, cx - pier - w, cx + pier + w, sill, head);       // one long lintel over the pair
                else { WindowHead(mb, cx - pier - w, cx - pier, sill, head); WindowHead(mb, cx + pier, cx + pier + w, sill, head); }
                Aging(mb, p, cx - pier - w, cx - pier, sill, glass);
                Aging(mb, p, cx + pier, cx + pier + w, sill, glass);
            }
            else
            {
                float half = p.Style == "civic" ? 0.62f : 0.6f;
                Bay(mb, p.Wall, x0, x1, y0, y1, cx - half, cx + half, sill, head, Fill.Glass, null, glass);
                WindowHead(mb, cx - half, cx + half, sill, head);
                Aging(mb, p, cx - half, cx + half, sill, glass);
            }
        }

        /// <summary>A window that was bricked up, in block or newer brick, its lintel and sill still there.</summary>
        static void BrickedUp(MeshBuilder mb, BuildingPlan p, float x0, float x1, float y0, float y1)
        {
            var f = _front;
            float cx = (x0 + x1) * 0.5f, sill = y0 + 0.78f, head = y0 + Mathf.Min(2.5f, y1 - y0 - 0.5f), half = 0.5f;
            if (Overlaps(f.Sign, cx - half, cx + half, sill, head)) { mb.Box(p.Wall, new Vector3(x0, y0, -Wall), new Vector3(x1, y1, 0)); return; }
            mb.Box(p.Wall, new Vector3(x0, y0, -Wall), new Vector3(cx - half, y1, 0));
            mb.Box(p.Wall, new Vector3(cx + half, y0, -Wall), new Vector3(x1, y1, 0));
            mb.Box(p.Wall, new Vector3(cx - half, head, -Wall), new Vector3(cx + half, y1, 0));
            mb.Box(p.Wall, new Vector3(cx - half, y0, -Wall), new Vector3(cx + half, sill, 0));
            mb.Box(f.Infill, new Vector3(cx - half, sill, -Wall), new Vector3(cx + half, head, -0.05f));
            mb.Box("stone", new Vector3(cx - half - 0.08f, sill - 0.08f, -0.02f), new Vector3(cx + half + 0.08f, sill, 0.07f));
            WindowHead(mb, cx - half, cx + half, sill, head);
        }

        static bool Overlaps(Rect r, float x0, float x1, float y0, float y1)
        {
            return r.width > 0 && x1 > r.xMin - 0.1f && x0 < r.xMax + 0.1f && y1 > r.yMin - 0.1f && y0 < r.yMax + 0.1f;
        }

        static void WindowHead(MeshBuilder mb, float ox0, float ox1, float oy0, float oy1)
        {
            var f = _front;
            float cx = (ox0 + ox1) * 0.5f, w = ox1 - ox0;
            switch (f.Head)
            {
                case HeadKind.Lintel:
                    mb.Box(f.Accent, new Vector3(ox0 - 0.18f, oy1 - 0.02f, -0.02f), new Vector3(ox1 + 0.18f, oy1 + 0.3f, 0.1f));
                    mb.Box(f.Accent, new Vector3(ox0 - 0.12f, oy1 + 0.3f, -0.02f), new Vector3(ox1 + 0.12f, oy1 + 0.34f, 0.13f));
                    if (!f.SillCourse) mb.Box(f.Accent, new Vector3(ox0 - 0.12f, oy0 - 0.12f, -0.02f), new Vector3(ox1 + 0.12f, oy0 - 0.02f, 0.12f));
                    break;
                case HeadKind.Arch:
                    // A segmental arch of headers, roughed in with steps, and a stone keystone.
                    mb.Box(f.Accent, new Vector3(ox0 - 0.14f, oy1 - 0.02f, -0.02f), new Vector3(ox1 + 0.14f, oy1 + 0.16f, 0.07f));
                    mb.Box(f.Accent, new Vector3(ox0 + w * 0.06f, oy1 + 0.16f, -0.02f), new Vector3(ox1 - w * 0.06f, oy1 + 0.26f, 0.07f));
                    mb.Box(f.Accent, new Vector3(ox0 + w * 0.25f, oy1 + 0.26f, -0.02f), new Vector3(ox1 - w * 0.25f, oy1 + 0.33f, 0.07f));
                    mb.Box("stone", new Vector3(cx - 0.09f, oy1 - 0.06f, -0.02f), new Vector3(cx + 0.09f, oy1 + 0.36f, 0.11f));
                    if (!f.SillCourse) mb.Box(f.Accent, new Vector3(ox0 - 0.1f, oy0 - 0.11f, -0.02f), new Vector3(ox1 + 0.1f, oy0 - 0.02f, 0.11f));
                    break;
                case HeadKind.Hood:
                    // An Italianate hood: a projecting head with a cap and little drops at each end.
                    mb.Box(f.Paint, new Vector3(ox0 - 0.16f, oy1 + 0.01f, -0.02f), new Vector3(ox1 + 0.16f, oy1 + 0.17f, 0.11f));
                    mb.Box(f.Paint, new Vector3(ox0 - 0.21f, oy1 + 0.17f, -0.02f), new Vector3(ox1 + 0.21f, oy1 + 0.24f, 0.16f));
                    mb.Box(f.Paint, new Vector3(ox0 - 0.16f, oy1 - 0.2f, -0.02f), new Vector3(ox0 - 0.07f, oy1 + 0.01f, 0.09f));
                    mb.Box(f.Paint, new Vector3(ox1 + 0.07f, oy1 - 0.2f, -0.02f), new Vector3(ox1 + 0.16f, oy1 + 0.01f, 0.09f));
                    if (!f.SillCourse) mb.Box(f.Paint, new Vector3(ox0 - 0.12f, oy0 - 0.1f, -0.02f), new Vector3(ox1 + 0.12f, oy0 - 0.02f, 0.1f));
                    break;
            }
        }

        /// <summary>A window air conditioner, a streak of grime under the sill.</summary>
        static void Aging(MeshBuilder mb, BuildingPlan p, float ox0, float ox1, float oy0, string glass)
        {
            var k = _front.K;
            float cx = (ox0 + ox1) * 0.5f;
            bool nearSign = Overlaps(_front.Sign, ox0 - 0.3f, ox1 + 0.3f, oy0 - 0.5f, oy0 + 0.5f);
            if (!p.Vacant && glass != "plywood" && k.Chance(0.12f) && !nearSign)
            {
                mb.Box("metal", new Vector3(cx - 0.3f, oy0 + 0.02f, -0.2f), new Vector3(cx + 0.3f, oy0 + 0.42f, 0.32f));
                mb.Box("metal_dark", new Vector3(cx - 0.26f, oy0 + 0.06f, 0.32f), new Vector3(cx + 0.26f, oy0 + 0.38f, 0.33f));
                mb.Box("plywood", new Vector3(ox0 + 0.02f, oy0 + 0.02f, -0.12f), new Vector3(cx - 0.3f, oy0 + 0.42f, -0.1f));
                mb.Box("plywood", new Vector3(cx + 0.3f, oy0 + 0.02f, -0.12f), new Vector3(ox1 - 0.02f, oy0 + 0.42f, -0.1f));
                mb.PanelFront("wear_streak", cx - 0.35f, cx + 0.35f, oy0 - k.F(0.9f, 1.6f), oy0 - 0.12f, 0.015f);
            }
            else if (k.Chance(0.4f)) mb.PanelFront("wear_streak", ox0 - 0.05f, ox1 + 0.05f, oy0 - k.F(0.7f, 1.4f), oy0 - 0.12f, 0.012f);
        }

        /// <summary>A bay window hung out over the walk on the upper floors, three sided, on a corbel, under a little roof.</summary>
        static void Oriel(MeshBuilder mb, BuildingPlan p, float cx, float bw, float groundH, float upperH, int storeys)
        {
            var f = _front; var k = f.K;
            if (!f.On || !f.Oriel) return;
            float ow = Mathf.Min(bw - 0.3f, 2.9f), pj = Mathf.Min(0.62f, (ow - 1.1f) * 0.5f);
            if (pj < 0.35f) return;
            int top = storeys >= 3 && k.Chance(0.5f) ? storeys - 1 : 1;     // one floor, or every floor above the shop
            float yb = groundH + 0.3f, yt = groundH + top * upperH - 0.12f;
            if (Overlaps(f.Sign, cx - ow * 0.5f - 0.2f, cx + ow * 0.5f + 0.2f, yb - 0.5f, yt))
            {
                // Hang it from the middlemost bay clear of the sign, and not from an end bay, where the blade sign hangs. Or not at all.
                float hw = p.Width * 0.5f, best = float.MaxValue;
                int n = Mathf.RoundToInt(p.Width / bw);
                for (int i = 1; i < n - 1; i++)
                {
                    float c = -hw + (i + 0.5f) * bw;
                    if (Overlaps(f.Sign, c - ow * 0.5f - 0.2f, c + ow * 0.5f + 0.2f, yb - 0.5f, yt)) continue;
                    if (Mathf.Abs(c) < Mathf.Abs(best)) best = c;
                }
                if (best == float.MaxValue) return;
                cx = best;
            }
            float a = cx - ow * 0.5f, b = cx + ow * 0.5f, fa = a + pj, fb = b - pj;
            string body = f.Paint;

            Trap(mb, body, a, b, fa, fb, pj, yb, yt);
            // Corbel underneath in two steps, and a cap with a little overhang.
            Trap(mb, body, a + 0.15f, b - 0.15f, fa + 0.1f, fb - 0.1f, pj - 0.15f, yb - 0.22f, yb);
            Trap(mb, body, a + 0.4f, b - 0.4f, fa + 0.22f, fb - 0.22f, pj - 0.35f, yb - 0.45f, yb - 0.22f);
            Trap(mb, "metal_dark", a - 0.08f, b + 0.08f, fa - 0.05f, fb + 0.05f, pj + 0.1f, yt, yt + 0.14f);
            Trap(mb, body, a - 0.04f, b + 0.04f, fa - 0.02f, fb + 0.02f, pj + 0.05f, yt - 0.22f, yt);

            for (int s = 1; s <= top; s++)
            {
                float y0 = groundH + (s - 1) * upperH, sill = y0 + 0.85f, head = y0 + Mathf.Min(2.4f, upperH - 0.55f);
                // Front, then the two angled sides.
                OrielLight(mb, new Vector3(fb, 0, pj), new Vector3(fa, 0, pj), sill, head, k, p.Vacant);
                OrielLight(mb, new Vector3(fa, 0, pj), new Vector3(a, 0, 0), sill, head, k, p.Vacant);
                OrielLight(mb, new Vector3(b, 0, 0), new Vector3(fb, 0, pj), sill, head, k, p.Vacant);
                if (s < top) Trap(mb, "trim_dark", a - 0.02f, b + 0.02f, fa - 0.01f, fb + 0.01f, pj + 0.03f, y0 + upperH - 0.1f, y0 + upperH);
            }
        }

        /// <summary>A window on one face of an oriel, with its frame and sill. p0 and p1 are the face's ends at the viewer's left and right, seen from outside.</summary>
        static void OrielLight(MeshBuilder mb, Vector3 p0, Vector3 p1, float sill, float head, Look k, bool vacant)
        {
            var along = (p1 - p0).normalized;
            var outward = Vector3.Cross(Vector3.up, along).normalized;
            float len = (p1 - p0).magnitude, inset = Mathf.Min(0.12f, len * 0.12f);
            Vector3 a = p0 + along * inset, b = p1 - along * inset, up = Vector3.up;
            Vector3 o1 = outward * 0.012f, o2 = outward * 0.022f, o3 = outward * 0.06f;
            float fr = 0.06f;
            mb.Panel("trim_dark", a - along * fr + up * (sill - fr) + o1, b + along * fr + up * (sill - fr) + o1, b + along * fr + up * (head + fr) + o1, a - along * fr + up * (head + fr) + o1);
            mb.Panel(vacant ? (k.Chance(0.5f) ? "win_board" : "win_blind_1") : "win_" + (1 + k.Int(5)), a + up * sill + o2, b + up * sill + o2, b + up * head + o2, a + up * head + o2);
            mb.Panel("stone", a - along * 0.05f + up * (sill - 0.1f) + o3, b + along * 0.05f + up * (sill - 0.1f) + o3, b + along * 0.05f + up * sill + o3, a - along * 0.05f + up * sill + o3);
        }

        /// <summary>A solid with a trapezoid plan: back edge a..b on the wall (z = 0), front edge fa..fb at z = pj, from y0 to y1.</summary>
        static void Trap(MeshBuilder mb, string mat, float a, float b, float fa, float fb, float pj, float y0, float y1)
        {
            var A = new Vector3(a, 0, 0); var B = new Vector3(b, 0, 0); var FA = new Vector3(fa, 0, pj); var FB = new Vector3(fb, 0, pj);
            Vector3 up0 = Vector3.up * y0, up1 = Vector3.up * y1;
            mb.QuadFacing(mat, A + up1, FA + up1, FB + up1, B + up1, Vector3.up);
            mb.QuadFacing(mat, A + up0, FA + up0, FB + up0, B + up0, Vector3.down);
            mb.QuadFacing(mat, FA + up0, FB + up0, FB + up1, FA + up1, Vector3.forward);
            mb.QuadFacing(mat, A + up0, FA + up0, FA + up1, A + up1, Vector3.Cross(Vector3.up, A - FA));
            mb.QuadFacing(mat, FB + up0, B + up0, B + up1, FB + up1, Vector3.Cross(Vector3.up, FB - B));
        }

        /// <summary>Brick pilasters up the upper floors at the bay lines, and stone sill courses across them, so the wall is not one flat sheet.</summary>
        static void UpperFrame(MeshBuilder mb, BuildingPlan p, float h, int bays, float bw)
        {
            var f = _front;
            int storeys = Mathf.Max(1, Mathf.RoundToInt(h / 3.1f));
            if (storeys < 2) return;
            float unit = h / (1.13f + (storeys - 1)), groundH = unit * 1.13f, hw = p.Width * 0.5f;
            bool civic = p.Style == "civic";
            if (f.Pilasters)
                for (int i = 0; i <= bays; i++)
                {
                    bool end = i == 0 || i == bays;
                    if (!end && !civic && bays > 3 && i % 2 == 1) continue;
                    float half = end ? 0.24f : 0.15f, x = Mathf.Clamp(-hw + i * bw, -hw + half, hw - half);
                    // Ends in the accent, like stone quoins; the piers between in the wall brick, standing 12 cm proud.
                    float y0 = groundH + 0.04f;
                    if (Overlaps(f.Sign, x - half, x + half, y0, h)) y0 = f.Sign.yMax + 0.08f;      // the sign stays whole: the pilaster starts above it
                    if (h - y0 > 0.5f) mb.Box(end ? f.Accent : p.Wall, new Vector3(x - half, y0, 0), new Vector3(x + half, h, 0.12f));
                }
            if (f.SillCourse)
                for (int s = 1; s < storeys; s++)
                {
                    if (s == 1 && !string.IsNullOrEmpty(p.Sign)) continue;      // the sign band is there
                    float sill = groundH + (s - 1) * unit + 0.78f;
                    mb.Box(f.Accent, new Vector3(-hw, sill - 0.13f, 0), new Vector3(hw, sill - 0.02f, 0.12f));
                }
        }

        /// <summary>A box cut into lengths along x, so a warp can bend it.</summary>
        static void BoxRun(MeshBuilder mb, string mat, Vector3 min, Vector3 max, float piece = 1.2f)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((max.x - min.x) / piece));
            for (int i = 0; i < n; i++)
                mb.Box(mat, new Vector3(Mathf.Lerp(min.x, max.x, i / (float)n), min.y, min.z), new Vector3(Mathf.Lerp(min.x, max.x, (i + 1) / (float)n), max.y, max.z));
        }

        // ---- The roofline ----

        /// <summary>The parapet, its cornice and coping, the side walls stepping down toward the back, and chimneys.</summary>
        static void Roofline(MeshBuilder mb, BuildingPlan p, float h, int bays, float bw, List<SignLabel> signs)
        {
            var f = _front; var k = f.K;
            float hw = p.Width * 0.5f, d = p.Depth, ph = f.Parapet, top = h + ph;
            string wall = p.Wall;
            UpperFrame(mb, p, h, bays, bw);
            mb.Box("roof_flat", new Vector3(-hw + Wall, h - 0.5f, -d + Wall), new Vector3(hw - Wall, h - 0.38f, -Wall));

            // Front parapet, and the side parapets stepping down twice toward the back.
            float ret1 = Mathf.Min(d * 0.3f, k.F(1.2f, 2.6f)), ret2 = Mathf.Min(d * 0.6f, ret1 + k.F(1.5f, 3f));
            foreach (float sx in new[] { -1f, 1f })
            {
                float x0 = sx < 0 ? -hw : hw - Wall, x1 = x0 + Wall;
                mb.Box(wall, new Vector3(x0, h, -ret1), new Vector3(x1, top, -Wall));
                mb.Box(wall, new Vector3(x0, h, -ret2), new Vector3(x1, h + ph * 0.5f, -ret1));
                mb.Box(f.Coping, new Vector3(x0 - 0.03f, top, -ret1), new Vector3(x1 + 0.03f, top + 0.07f, 0));
                mb.Box(f.Coping, new Vector3(x0 - 0.03f, h + ph * 0.5f, -ret2), new Vector3(x1 + 0.03f, h + ph * 0.5f + 0.07f, -ret1));
                mb.Box(f.Coping, new Vector3(x0 - 0.03f, h, -d), new Vector3(x1 + 0.03f, h + 0.06f, -ret2));
            }
            mb.Box(f.Coping, new Vector3(-hw + Wall, h, -d - 0.03f), new Vector3(hw - Wall, h + 0.06f, -d + Wall));

            var warp = mb.Warp;
            float tilt = f.Tilt, sag = f.Sag;
            // The cornice and the parapet behind it settle together; the wall below the roof line stays put.
            float wt = h - 1.0f, span = top + 0.5f - wt;
            mb.Warp = q => { float t = Mathf.Clamp01((q.x + hw) / (2f * hw)), up = Mathf.Clamp01((q.y - wt) / span); q.y += (tilt * (t - 0.5f) - sag * Mathf.Sin(Mathf.PI * t)) * up; return q; };
            BoxRun(mb, wall, new Vector3(-hw, h, -Wall), new Vector3(hw, top, 0));

            switch (f.Crown)
            {
                case CrownKind.Corbel:
                    {
                        // An arched corbel table in the accent: drops every half metre under a band, then courses and dentils stepping out.
                        float c = top;
                        BoxRun(mb, f.Accent, new Vector3(-hw, c - 0.95f, 0), new Vector3(hw, c - 0.85f, 0.06f));
                        for (float x = -hw + 0.2f; x < hw - 0.3f; x += 0.5f)
                        {
                            mb.Box(f.Accent, new Vector3(x, c - 0.75f, 0), new Vector3(x + 0.12f, c - 0.5f, 0.12f));
                            mb.Box(f.Accent, new Vector3(x - 0.04f, c - 0.5f, 0), new Vector3(x + 0.16f, c - 0.42f, 0.14f));
                        }
                        BoxRun(mb, f.Accent, new Vector3(-hw, c - 0.42f, 0), new Vector3(hw, c - 0.32f, 0.16f));
                        BoxRun(mb, wall, new Vector3(-hw, c - 0.32f, 0), new Vector3(hw, c - 0.2f, 0.24f));
                        for (float x = -hw + 0.12f; x < hw - 0.2f; x += 0.3f)
                            mb.Box(wall, new Vector3(x, c - 0.2f, 0), new Vector3(x + 0.14f, c - 0.1f, 0.3f));
                        BoxRun(mb, wall, new Vector3(-hw, c - 0.1f, 0), new Vector3(hw, c, 0.34f));
                        BoxRun(mb, f.Coping, new Vector3(-hw - 0.03f, c, -Wall - 0.03f), new Vector3(hw + 0.03f, c + 0.08f, 0.38f));
                        break;
                    }
                case CrownKind.Bracketed:
                    {
                        // A deep painted sheet-metal cornice on scroll brackets, with a frieze under it.
                        // The frieze comes down to just over the top windows; the brackets drop between them.
                        float c = top, deep = k.F(0.42f, 0.6f), crown = k.F(0.35f, 0.45f), frieze = Mathf.Max(0.18f, ph + 0.3f - crown);
                        BoxRun(mb, f.Paint, new Vector3(-hw, c - crown - frieze, 0), new Vector3(hw, c - crown, 0.06f));
                        BoxRun(mb, f.Paint, new Vector3(-hw - 0.05f, c - crown, 0), new Vector3(hw + 0.05f, c, deep));
                        BoxRun(mb, f.Paint, new Vector3(-hw - 0.08f, c, -Wall), new Vector3(hw + 0.08f, c + 0.08f, deep + 0.06f));
                        for (float x = -hw + 0.1f; x < hw - 0.3f; x += 0.28f)
                            mb.Box(f.Paint, new Vector3(x, c - crown - 0.06f, 0.06f), new Vector3(x + 0.12f, c - crown, 0.16f));
                        int n = Mathf.Max(2, bays);
                        for (int i = 0; i <= n; i++)
                        {
                            float x = Mathf.Clamp(-hw + i * p.Width / n, -hw + 0.12f, hw - 0.12f);
                            mb.Box(f.Paint, new Vector3(x - 0.09f, c - crown - frieze, 0), new Vector3(x + 0.09f, c - crown, deep - 0.06f));
                            mb.Box(f.Paint, new Vector3(x - 0.07f, c - crown - frieze - 0.22f, 0), new Vector3(x + 0.07f, c - crown - frieze, 0.2f));
                        }
                        break;
                    }
                case CrownKind.Stepped:
                case CrownKind.Gable:
                    {
                        float c = top;
                        // A plain corbel band, a coping along the parapet.
                        BoxRun(mb, f.Accent, new Vector3(-hw, c - 0.45f, 0), new Vector3(hw, c - 0.3f, 0.1f));
                        for (float x = -hw + 0.15f; x < hw - 0.2f; x += 0.36f)
                            mb.Box(wall, new Vector3(x, c - 0.3f, 0), new Vector3(x + 0.16f, c - 0.16f, 0.16f));
                        BoxRun(mb, wall, new Vector3(-hw, c - 0.16f, 0), new Vector3(hw, c, 0.2f));
                        BoxRun(mb, f.Coping, new Vector3(-hw - 0.03f, c, -Wall - 0.03f), new Vector3(hw + 0.03f, c + 0.08f, 0.1f));
                        float cw = Mathf.Min(p.Width * 0.5f, 5f), rise;
                        if (f.Crown == CrownKind.Stepped)
                        {
                            float s1 = k.F(0.3f, 0.45f), s2 = k.F(0.35f, 0.6f), cw1 = cw + Mathf.Min(1.6f, p.Width * 0.15f);
                            mb.Box(wall, new Vector3(-cw1 * 0.5f, c, -Wall), new Vector3(cw1 * 0.5f, c + s1, 0));
                            mb.Box(f.Coping, new Vector3(-cw1 * 0.5f - 0.03f, c + s1, -Wall - 0.03f), new Vector3(cw1 * 0.5f + 0.03f, c + s1 + 0.08f, 0.1f));
                            mb.Box(wall, new Vector3(-cw * 0.5f, c + s1, -Wall), new Vector3(cw * 0.5f, c + s1 + s2, 0));
                            mb.Box(f.Coping, new Vector3(-cw * 0.5f - 0.03f, c + s1 + s2, -Wall - 0.03f), new Vector3(cw * 0.5f + 0.03f, c + s1 + s2 + 0.08f, 0.1f));
                            rise = s1 + s2;
                        }
                        else
                        {
                            rise = k.F(0.8f, 1.3f);
                            float hc = cw * 0.5f;
                            mb.TriFacing(wall, new Vector3(-hc, c, 0), new Vector3(hc, c, 0), new Vector3(0, c + rise, 0), Vector3.forward);
                            mb.TriFacing(wall, new Vector3(-hc, c, -Wall), new Vector3(hc, c, -Wall), new Vector3(0, c + rise, -Wall), Vector3.back);
                            mb.QuadFacing(wall, new Vector3(-hc, c, 0), new Vector3(0, c + rise, 0), new Vector3(0, c + rise, -Wall), new Vector3(-hc, c, -Wall), new Vector3(-1, 1, 0));
                            mb.QuadFacing(wall, new Vector3(hc, c, 0), new Vector3(0, c + rise, 0), new Vector3(0, c + rise, -Wall), new Vector3(hc, c, -Wall), new Vector3(1, 1, 0));
                            mb.Beam(f.Coping, new Vector3(-hc - 0.1f, c + 0.04f, -0.08f), new Vector3(0, c + rise + 0.06f, -0.08f), 0.2f);
                            mb.Beam(f.Coping, new Vector3(hc + 0.1f, c + 0.04f, -0.08f), new Vector3(0, c + rise + 0.06f, -0.08f), 0.2f);
                        }
                        if (!string.IsNullOrEmpty(f.DateStone))
                        {
                            float sy = f.Crown == CrownKind.Stepped ? c + 0.08f : c + 0.05f, st = Mathf.Min(0.5f, rise * 0.55f), sw2 = Mathf.Min(cw - 0.5f, 0.5f + f.DateStone.Length * 0.2f);
                            mb.Box("stone", new Vector3(-sw2 * 0.5f, sy, 0), new Vector3(sw2 * 0.5f, sy + st, 0.05f));
                            signs.Add(new SignLabel { Text = f.DateStone, Position = new Vector3(0, sy + st * 0.5f, 0.056f), Height = st * 0.55f, MaxWidth = sw2 - 0.2f, Color = new Color(0.3f, 0.29f, 0.27f) });
                        }
                        break;
                    }
                case CrownKind.Lost:
                    {
                        // The cornice was torn off years ago. Newer brick where it hung, and bent flashing over the top.
                        float c = top;
                        BoxRun(mb, "brick_patch", new Vector3(-hw, c - 0.55f, -0.01f), new Vector3(hw, c, 0.015f));
                        BoxRun(mb, "metal", new Vector3(-hw - 0.02f, c - 0.14f, 0.015f), new Vector3(hw + 0.02f, c + 0.05f, 0.05f));
                        BoxRun(mb, "metal", new Vector3(-hw - 0.02f, c, -Wall - 0.02f), new Vector3(hw + 0.02f, c + 0.05f, 0.05f));
                        for (int i = 0; i < 3; i++) if (k.Chance(0.6f))
                            {
                                float x = k.F(-hw + 0.3f, hw - 1.2f);
                                mb.PanelFront("wear_streak", x, x + k.F(0.6f, 1.1f), c - k.F(1.4f, 2.6f), c - 0.15f, 0.02f);
                            }
                        break;
                    }
            }
            mb.Warp = warp;

            // Grime run down from the cornice, darkest under it, so the relief reads in flat light.
            float under = f.Crown == CrownKind.Corbel ? top - 0.95f : f.Crown == CrownKind.Bracketed ? h - 0.55f : top - 0.45f;
            for (float x = -hw; x < hw - 0.3f; x += 1.4f)
                if (k.Chance(0.75f)) mb.PanelFront("wear_streak", x, Mathf.Min(hw, x + k.F(1.1f, 1.6f)), under - k.F(0.8f, 1.8f), under + 0.02f, 0.013f);

            // Chimneys on the party walls, a vent stack, a hatch.
            int chimneys = p.Style == "civic" ? 1 + k.Int(3) : k.Int(3);
            string cmat = wall.StartsWith("brick") ? wall : "brick_red";
            for (int i = 0; i < chimneys; i++)
            {
                float side = k.Chance(0.5f) ? -1f : 1f, z = -k.F(d * 0.3f, d * 0.85f), x = side * (hw - 0.45f), ch = top + k.F(0.6f, 1.5f);
                mb.Box(cmat, new Vector3(x - 0.38f, h - 0.4f, z - 0.28f), new Vector3(x + 0.38f, ch, z + 0.28f));
                mb.Box(f.Coping == "metal" ? "concrete" : "stone", new Vector3(x - 0.43f, ch, z - 0.33f), new Vector3(x + 0.43f, ch + 0.08f, z + 0.33f));
                if (k.Chance(0.5f)) mb.Prism("metal", new Vector3(x + 0.1f, ch + 0.08f, z), 0.1f, 0.4f, 6);
            }
            if (k.Chance(0.6f)) mb.Prism("metal_dark", new Vector3(k.F(-hw + 1f, hw - 1f), h - 0.38f, -k.F(2f, d - 2f)), 0.08f, 0.9f, 6);
            if (k.Chance(0.4f)) mb.Box("metal", new Vector3(-0.45f, h - 0.38f, -d * 0.55f - 0.45f), new Vector3(0.45f, h - 0.05f, -d * 0.55f + 0.45f));
        }
    }
}
