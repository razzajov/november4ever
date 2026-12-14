using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The things a back yard holds, each from the household that put it there: the garage on the alley, the wash
    /// line, the woodpile, the camper that has not moved, rabbit hutches, a grape arbor, an oil tank, a dead
    /// fridge. Built at the origin with the thing's long side along z and its short side along x.
    /// </summary>
    public static class YardThings
    {
        static float F(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }
        static bool Chance(System.Random r, float p) { return r.NextDouble() < p; }
        static string Pick(System.Random r, params string[] of) { return of[r.Next(of.Length)]; }
        static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }

        /// <summary>False when the kind is not known. size is the box to keep people out of; a height under half a metre means none.</summary>
        public static bool Build(MeshBuilder mb, LotItemSpec it, LotSpec lot, System.Random r, out Vector3 size)
        {
            float w = Mathf.Max(0.3f, it.W), d = Mathf.Max(0.3f, it.D), hw = w * 0.5f, hd = d * 0.5f;
            float keep = lot != null ? lot.Upkeep : 0.5f;
            size = new Vector3(w, 0f, d);
            switch (it.Kind)
            {
                case "garage": case "carriage_house": size.y = Garage(mb, it, r, hw, hd, keep); return true;
                case "shed": case "coal_bin": case "pigeon_loft": size.y = Shed(mb, r, hw, hd, keep, it.Kind); return true;
                case "washline": WashLine(mb, r, hd, keep); return true;
                case "clothes_pole": ClothesPole(mb, r); return true;
                case "woodpile": case "log_pile": size.y = WoodPile(mb, r, hw, hd); return true;
                case "chopping_block":
                    mb.Prism("bark", Vector3.zero, 0.24f, 0.42f, 7);
                    mb.Beam("wood", V(0.05f, 0.42f, 0), V(0.3f, 0.95f, 0.1f), 0.035f);
                    mb.Box("metal_dark", V(0.0f, 0.42f, -0.05f), V(0.12f, 0.6f, 0.02f));
                    for (int i = 0; i < 4; i++) mb.Beam("wood", V(F(r, -0.8f, 0.8f), 0.05f, F(r, -0.8f, 0.8f)), V(F(r, -0.8f, 0.8f), 0.08f, F(r, -0.8f, 0.8f)), 0.1f);
                    return true;
                case "bins": Bins(mb, r, hd); size.y = 0.9f; return true;
                case "camper": size.y = Camper(mb, r, hw, hd); return true;
                case "boat_on_trailer": size.y = Boat(mb, r, hw, hd); return true;
                case "trailer": size.y = Trailer(mb, r, hw, hd); return true;
                case "kids_toys": Toys(mb, r, hw, hd); return true;
                case "tarp_pile": size.y = TarpPile(mb, r, hw, hd); return true;
                case "scrub": for (int i = 0; i < 3; i++) { mb.Matrix *= Matrix4x4.Translate(V(F(r, -hw, hw) * 0.6f, 0, F(r, -hd, hd) * 0.6f)); LotTrees.Build(mb, Pick(r, "ailanthus", "sumac", "mulberry"), "scrub", r); } return true;
                case "plastic_chairs": for (int i = 0; i < 2 + r.Next(2); i++) Chair(mb, r, V(F(r, -hw, hw) * 0.7f, 0, F(r, -hd, hd) * 0.7f), F(r, 0, 360f), Chance(r, 0.2f)); return true;
                case "pallets": for (int i = 0; i < 3 + r.Next(4); i++) mb.Box("wood_grey", V(-0.6f + F(r, -0.06f, 0.06f), i * 0.145f, -0.5f + F(r, -0.06f, 0.06f)), V(0.6f, i * 0.145f + 0.13f, 0.5f)); size.y = 0.6f; size.x = 1.2f; size.z = 1.0f; return true;
                case "shopping_cart": Cart(mb, r); return true;
                case "rose_bed": case "flower_bed": Bed(mb, r, hw, hd, it.Kind == "rose_bed"); return true;
                case "vegetable_garden": Garden(mb, r, hw, hd, keep); return true;
                case "cold_frame": mb.Box("wood_grey", V(-hw, 0, -hd), V(hw, 0.3f, hd)); mb.QuadFacing("glass", V(-hw, 0.3f, -hd), V(-hw, 0.45f, hd), V(hw, 0.45f, hd), V(hw, 0.3f, -hd), Vector3.up); return true;
                case "grape_arbor": size.y = Arbor(mb, r, hw, hd); size.y = 0f; return true;
                case "compost": mb.Box("wood_grey", V(-hw, 0, -hd), V(-hw + 0.05f, 0.9f, hd)); mb.Box("wood_grey", V(hw - 0.05f, 0, -hd), V(hw, 0.9f, hd)); mb.Box("wood_grey", V(-hw, 0, -hd), V(hw, 0.9f, -hd + 0.05f)); mb.Prism("soil", V(0, 0, 0), Mathf.Min(hw, hd) * 0.85f, 0.55f, 7, 0.2f); size.y = 0.9f; return true;
                case "rubble":
                {
                    // What fell in, pushed into a heap by the borough's loader: a low mound of brick and dirt with slab
                    // broken into it, a few bricks rolled off the foot, weeds coming through.
                    float rx = hw * 0.9f, rz = hd * 0.9f, peak = F(r, 0.6f, 1.1f);
                    for (int i = 0; i < 3; i++)
                    {
                        var c = V(F(r, -0.25f, 0.25f) * rx, 0, F(r, -0.25f, 0.25f) * rz);
                        float rad = Mathf.Min(rx, rz) * F(r, 0.55f, 0.85f);
                        mb.Prism(i == 0 ? "dirt" : Pick(r, "gravel", "dirt", "brick_brown"), c + V(0, -0.1f, 0), rad, peak * F(r, 0.6f, 1f), 7, rad * F(r, 0.15f, 0.35f));
                    }
                    for (int i = 0; i < 14; i++)
                    {
                        float a = F(r, 0, 6.28f), dd = F(r, 0.2f, 1.1f);
                        var at = V(Mathf.Cos(a) * rx * dd, 0, Mathf.Sin(a) * rz * dd);
                        float hgt = Mathf.Max(0f, peak * (1f - dd)) - 0.05f;
                        mb.BoxAt(Pick(r, "brick_red", "brick_brown", "brick_red", "block"), at.x, hgt, at.z, F(r, 0.2f, 0.25f), 0.07f, F(r, 0.09f, 0.12f));
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        // A piece of the old floor slab, broken and propped up on the heap.
                        var c = V(F(r, -0.5f, 0.5f) * rx, 0, F(r, -0.5f, 0.5f) * rz);
                        float sw = F(r, 0.7f, 1.3f), sd2 = F(r, 0.5f, 1.0f), lift = F(r, 0.25f, 0.6f);
                        mb.QuadFacing("concrete", c + V(-sw, 0.02f, -sd2), c + V(sw, 0.05f, -sd2), c + V(sw * 0.9f, lift, sd2), c + V(-sw, lift * 0.8f, sd2), Vector3.up);
                        mb.QuadFacing("concrete", c + V(-sw, lift * 0.8f, sd2), c + V(sw * 0.9f, lift, sd2), c + V(sw, 0.05f, -sd2), c + V(-sw, 0.02f, -sd2), Vector3.down);
                    }
                    for (int i = 0; i < 6; i++)
                    {
                        float a = F(r, 0, 6.28f), dd = F(r, 0.3f, 1.0f);
                        var at = V(Mathf.Cos(a) * rx * dd, Mathf.Max(0f, peak * (1f - dd)) - 0.1f, Mathf.Sin(a) * rz * dd);
                        mb.Prism("weeds", at, F(r, 0.15f, 0.3f), F(r, 0.3f, 0.7f), 5, 0.05f);
                    }
                    size.y = peak; return true;
                }
                case "junk": case "scrap_pile": size.y = Junk(mb, r, hw, hd); return true;
                case "grill": mb.Prism("metal_dark", V(0, 0.62f, 0), 0.28f, 0.2f, 8, 0.3f); mb.Prism("metal_dark", V(0, 0.82f, 0), 0.3f, 0.16f, 8, 0.08f); for (int i = 0; i < 3; i++) { float a = i * 2.09f; mb.Beam("steel", V(Mathf.Cos(a) * 0.14f, 0.62f, Mathf.Sin(a) * 0.14f), V(Mathf.Cos(a) * 0.3f, 0, Mathf.Sin(a) * 0.3f), 0.025f); } return true;
                case "birdbath": mb.Prism("stone", Vector3.zero, 0.16f, 0.1f, 8); mb.Prism("stone", V(0, 0.1f, 0), 0.07f, 0.6f, 6); mb.Prism("stone", V(0, 0.7f, 0), 0.12f, 0.08f, 8, 0.34f); return true;
                case "sundial": mb.Prism("stone", Vector3.zero, 0.14f, 0.85f, 6, 0.1f); mb.Prism("stone", V(0, 0.85f, 0), 0.2f, 0.04f, 8); return true;
                case "satellite_dish": Dish(mb, r); return true;
                case "ladders": Ladder(mb, r, hd); return true;
                case "truck_parts": mb.Box("rust", V(-0.4f, 0, -0.5f), V(0.3f, 0.55f, 0.2f)); mb.Beam("rust", V(-hw, 0.2f, hd * 0.5f), V(hw, 0.2f, hd * 0.6f), 0.12f); mb.Prism("tyre", V(hw * 0.5f, 0, -hd * 0.5f), 0.36f, 0.22f, 8); mb.QuadFacing(Pick(r, "car_red", "car_blue", "car_beige"), V(-hw, 0.05f, hd * 0.2f), V(hw * 0.4f, 0.5f, hd * 0.2f), V(hw * 0.4f, 0.55f, hd), V(-hw, 0.08f, hd), Vector3.up); size.y = 0.55f; return true;
                case "rabbit_hutch": for (int i = 0; i < Mathf.Max(1, Mathf.RoundToInt(d / 1.3f)); i++) Hutch(mb, r, -hd + 0.65f + i * 1.3f); return true;
                case "chicken_coop": size.y = Coop(mb, r, hw, hd); return true;
                case "kennel": case "dog_run": mb.Box("wood_grey", V(-0.45f, 0, -0.6f), V(0.45f, 0.7f, 0.6f)); mb.QuadFacing("tarpaper", V(-0.55f, 0.68f, -0.7f), V(-0.55f, 0.68f, 0.7f), V(0, 1.0f, 0.7f), V(0, 1.0f, -0.7f), V(-1, 1, 0)); mb.QuadFacing("tarpaper", V(0.55f, 0.68f, -0.7f), V(0.55f, 0.68f, 0.7f), V(0, 1.0f, 0.7f), V(0, 1.0f, -0.7f), V(1, 1, 0)); mb.PanelFront("plain_dark", -0.2f, 0.2f, 0.05f, 0.5f, 0.61f); mb.Beam("steel", V(0.8f, 0, 0.8f), V(0.8f, 0.4f, 0.8f), 0.03f); size.y = 0.9f; return true;
                case "back_wall": size.y = BackWall(mb, r, hd); size.x = 0.4f; return true;
                case "ghost_stair_wall": size.y = BackWall(mb, r, Mathf.Min(hd, 3.9f)); size.x = 0.4f; return true;
                case "hoarding": Hoarding(mb, r, hd); size.y = 2.4f; size.x = 0.3f; return true;
                case "sign_pole" when it.State == "stump":
                    // Cut off with a torch at head height; the bolts of the sign bracket still in it.
                    mb.Prism("rust", Vector3.zero, 0.1f, 1.45f, 6, 0.09f);
                    mb.Box("plain_dark", V(-0.1f, 1.44f, -0.1f), V(0.1f, 1.47f, 0.1f));
                    mb.Box("rust", V(-0.16f, 0.95f, -0.03f), V(0.16f, 1.05f, 0.03f));
                    size = V(0.25f, 1.5f, 0.25f); return true;
                case "sign_pole": case "light_pole": mb.Prism(Chance(r, 0.5f) ? "rust" : "steel", Vector3.zero, 0.08f, 5.5f, 6, 0.06f); if (it.Kind == "sign_pole") { mb.Beam("rust", V(-0.9f, 5.4f, 0), V(0.9f, 5.4f, 0), 0.05f); mb.Beam("rust", V(-0.9f, 4.3f, 0), V(0.9f, 4.3f, 0), 0.05f); mb.Beam("rust", V(-0.9f, 4.3f, 0), V(-0.9f, 5.4f, 0), 0.05f); mb.Beam("rust", V(0.9f, 4.3f, 0), V(0.9f, 5.4f, 0), 0.05f); } else mb.Box("metal_dark", V(-0.3f, 5.5f, -0.15f), V(0.3f, 5.62f, 0.5f)); size = V(0.3f, 3f, 0.3f); return true;
                case "madonna_shell":
                    // The Virgin in a bathtub stood on end and half buried, painted blue inside.
                    mb.Prism("concrete", Vector3.zero, 0.55f, 0.12f, 10, 0.55f);
                    for (int i = 0; i < 7; i++)
                    {
                        float a0 = Mathf.PI * (0.05f + i / 7f * 0.9f), a1 = Mathf.PI * (0.05f + (i + 1) / 7f * 0.9f);
                        var p0 = V(Mathf.Cos(a0) * 0.42f, 0.1f, -Mathf.Sin(a0) * 0.3f); var p1 = V(Mathf.Cos(a1) * 0.42f, 0.1f, -Mathf.Sin(a1) * 0.3f);
                        mb.QuadFacing("sheet_blue", p0, p1, p1 + V(0, 1.15f - Mathf.Abs(p1.x) * 0.6f, 0), p0 + V(0, 1.15f - Mathf.Abs(p0.x) * 0.6f, 0), V(-p0.x, 0, -p0.z));
                        mb.QuadFacing("plastic_white", p1 + V(0, 0, -0.04f), p0 + V(0, 0, -0.04f), p0 + V(0, 1.15f - Mathf.Abs(p0.x) * 0.6f, -0.04f), p1 + V(0, 1.15f - Mathf.Abs(p1.x) * 0.6f, -0.04f), V(p0.x, 0, p0.z));
                    }
                    mb.Prism("plastic_white", V(0, 0.12f, -0.1f), 0.1f, 0.62f, 6, 0.07f);
                    mb.Prism("sheet_blue", V(0, 0.5f, -0.1f), 0.1f, 0.2f, 6, 0.08f);
                    mb.Prism("sheet_pink", V(0, 0.74f, -0.1f), 0.07f, 0.13f, 6, 0.05f);
                    size = V(0.9f, 1.2f, 0.6f); return true;
                case "painted_rocks":
                    // White-painted stones edging the walk, one every half metre along its length.
                    for (float z = -hd; z <= hd; z += F(r, 0.4f, 0.6f))
                        mb.Prism("plastic_white", V(F(r, -0.05f, 0.05f), 0, z), F(r, 0.09f, 0.14f), F(r, 0.08f, 0.14f), 5, 0.05f);
                    return true;
                case "sign_stake":
                    // A board on a stake at the sidewalk, lettered by hand. The game letters it from the lot data.
                    mb.Beam("wood_grey", V(-0.5f, -0.3f, 0), V(-0.5f, 1.45f, 0), 0.06f);
                    mb.Beam("wood_grey", V(0.5f, -0.3f, 0), V(0.5f, 1.45f, 0), 0.06f);
                    mb.Box(Chance(r, 0.5f) ? "plywood_old" : "sign_white", V(-0.62f, 0.75f, -0.012f), V(0.62f, 1.4f, 0.012f));
                    if (string.IsNullOrEmpty(it.What))
                        for (int i = 0; i < 3; i++) mb.Box("plain_dark", V(-0.5f + i * 0.06f, 1.25f - i * 0.15f, 0.013f), V(0.45f - i * 0.1f, 1.3f - i * 0.15f, 0.016f));
                    size = V(1.2f, 1.4f, 0.1f); return true;
                case "tomato_cages":
                    for (int i = 0; i < 4; i++)
                    {
                        var c = V((i % 2 - 0.5f) * hw, 0, (i / 2 - 0.5f) * hd);
                        for (int j = 0; j < 3; j++) { float a0 = j * 2.09f; mb.Beam("rust", c + V(Mathf.Cos(a0) * 0.22f, 0, Mathf.Sin(a0) * 0.22f), c + V(Mathf.Cos(a0) * 0.18f, 1.0f, Mathf.Sin(a0) * 0.18f), 0.015f); }
                        mb.Beam("bark", c, c + V(0.05f, 0.7f, 0.03f), 0.02f, 0.008f);       // what is left of the plant
                    }
                    return true;
                case "shrub":
                    // A foundation yew that has outgrown the window.
                    for (int i = 0; i < 4; i++)
                    {
                        // Three or four clumps grown into each other, the one against the wall tallest.
                        var c = V(F(r, -0.35f, 0.35f) * hw, 0, F(r, -0.3f, 0.3f) * hd);
                        float rad = hw * F(r, 0.45f, 0.75f), tall = F(r, 0.55f, 1.15f);
                        mb.Prism(i == 3 && Chance(r, 0.3f) ? "hedge_brown" : "shrub_green", c, rad * 0.6f, tall * 0.45f, 7, rad);
                        mb.Prism("shrub_green", c + V(0, tall * 0.45f, 0), rad, tall * 0.55f, 7, rad * F(r, 0.25f, 0.5f));
                    }
                    size.y = 1.2f; return true;
                case "fridge": Fridge(mb, r); size = V(0.75f, Chance(r, 0f) ? 0 : 0.7f, 1.7f); return true;
                case "oil_tank": OilTank(mb, r); size = V(0.75f, 1.2f, 1.6f); return true;
                case "mattress": mb.Box("sheet_white", V(-hw, 0, -hd), V(hw, 0.2f, hd)); mb.Box("sheet_blue", V(-hw + 0.1f, 0.2f, -hd + 0.2f), V(hw - 0.3f, 0.21f, hd * 0.2f)); return true;
                case "burn_barrel": mb.Prism("rust", Vector3.zero, 0.29f, 0.88f, 8); mb.Prism("plain_dark", V(0, 0.86f, 0), 0.26f, 0.02f, 8); size = V(0.6f, 0.9f, 0.6f); return true;
                case "car_on_blocks": CarOnBlocks(mb, r); size = V(1.8f, 1.3f, 4.4f); return true;
                case "swing_set": SwingSet(mb, r); return true;
                case "basketball_hoop": mb.Prism("steel", Vector3.zero, 0.06f, 3.05f, 6); mb.Box("plastic_white", V(-0.6f, 2.7f, 0.1f), V(0.6f, 3.5f, 0.14f)); mb.Prism("rust", V(0, 3.0f, 0.4f), 0.23f, 0.02f, 8); return true;
                case "trampoline": mb.Prism("plain_dark", V(0, 0.8f, 0), Mathf.Min(hw, hd), 0.05f, 10); for (int i = 0; i < 5; i++) { float a = i * 1.257f; mb.Beam("steel", V(Mathf.Cos(a) * hw, 0, Mathf.Sin(a) * hw), V(Mathf.Cos(a) * hw, 0.8f, Mathf.Sin(a) * hw), 0.04f); } return true;
                case "above_ground_pool": mb.Prism("sheet_blue", Vector3.zero, Mathf.Min(hw, hd), 1.2f, 12); mb.Prism("tarp_brown", V(0, 1.15f, 0), Mathf.Min(hw, hd) * 0.98f, 0.06f, 12); size.y = 1.2f; return true;
                case "flagpole": mb.Prism("steel", Vector3.zero, 0.05f, 6f, 6, 0.03f); mb.QuadFacing("sign_red", V(0.03f, 5.0f, 0), V(1.0f, 4.7f, 0.1f), V(1.0f, 5.3f, 0.1f), V(0.03f, 5.9f, 0), Vector3.forward); mb.QuadFacing("sign_red", V(0.03f, 5.0f, 0), V(1.0f, 4.7f, 0.1f), V(1.0f, 5.3f, 0.1f), V(0.03f, 5.9f, 0), Vector3.back); return true;
                case "beehives": for (int i = 0; i < 3; i++) { mb.BoxAt("trim", (i - 1) * 0.75f, 0.2f, 0, 0.5f, 0.6f + (i % 2) * 0.25f, 0.42f); mb.BoxAt("metal", (i - 1) * 0.75f, 0.8f + (i % 2) * 0.25f, 0, 0.56f, 0.04f, 0.48f); } return true;
                case "gatepost":
                    {
                        // The post left of a front gate: pale concrete with its cap and a rusted hinge pin, or (the Hollis lot)
                        // dressed stone with a ball on top; on the 1972 flood lot, the high-water mark cut into it.
                        bool stone = it.State == "stone";
                        string pm = stone ? "retaining_stone" : "concrete_pale";
                        float ph = stone ? 1.7f : 1.35f;
                        mb.Box(pm, V(-0.2f, 0, -0.2f), V(0.2f, ph, 0.2f)); mb.Box(pm, V(-0.25f, ph, -0.25f), V(0.25f, ph + 0.1f, 0.25f));
                        if (stone) mb.Prism(pm, V(0, ph + 0.1f, 0), 0.17f, 0.3f, 8, 0.06f);
                        mb.Beam("rust", V(0.2f, 0.4f, 0), V(0.32f, 0.4f, 0), 0.03f); mb.Beam("rust", V(0.2f, 1.0f, 0), V(0.32f, 1.0f, 0), 0.03f);
                        if (it.State == "flood_mark")
                        {
                            mb.Box("char", V(-0.205f, 1.08f, -0.205f), V(0.205f, 1.11f, 0.205f));        // the line, a metre up
                            mb.Box("silt_grass", V(-0.203f, 0f, -0.203f), V(0.203f, 1.08f, 0.203f));      // stained below it
                        }
                        size = V(0.4f, ph + 0.1f, 0.4f); return true;
                    }
                case "gate": case "lone_gate": mb.Beam("steel", V(-hw, 0, 0), V(-hw, 1.6f, 0), 0.08f); mb.Beam("steel", V(hw, 0, 0), V(hw, 1.6f, 0), 0.08f); return true;
                case "fire_ring": for (int i = 0; i < 8; i++) { float a = i * 0.785f; mb.BoxAt("stone", Mathf.Cos(a) * 0.55f, 0, Mathf.Sin(a) * 0.55f, 0.3f, 0.2f, 0.25f); } mb.Prism("plain_dark", Vector3.zero, 0.42f, 0.04f, 8); return true;
                case "hay_bale": mb.Prism("straw", Vector3.zero, 0.75f, 1.2f, 10); size = V(1.5f, 1.2f, 1.5f); return true;
                case "survey_stake": mb.Beam("wood", Vector3.zero, V(0.03f, 0.7f, 0), 0.04f); mb.Box("sign_orange", V(-0.01f, 0.5f, -0.06f), V(0.05f, 0.62f, 0.06f)); return true;
                case "front_steps": case "carriage_step":
                    {
                        // Steps to a house that is gone, one of several ways (evaluations W and X: one kit on 44 lots): two to
                        // four risers by its height; concrete, brick or stone; the rail on the left, the right, bent flat, or
                        // gone; one cracked and tipped where the ground went; blackened after a fire.
                        float sh = it.H > 0.1f ? it.H : it.Kind == "carriage_step" ? 0.35f : 0.66f;
                        int n = Mathf.Clamp(Mathf.RoundToInt(sh / 0.22f), 1, 4);
                        string mat = it.State == "burnt" ? "concrete_sooty" : it.State == "brick" ? "brick_red" : it.State == "stone" ? "retaining_stone" : "concrete_old";
                        var keepM = mb.Matrix;
                        if (it.State == "cracked") mb.Matrix = keepM * Matrix4x4.Rotate(Quaternion.Euler(F(r, 4f, 7f), 0, F(r, -5f, 5f)));
                        float land = Mathf.Min(0.45f, d * 0.35f);
                        mb.Box(mat, V(-hw, -0.1f, -hd), V(hw, sh, -hd + land));
                        for (int i = 0; i < n; i++)
                        {
                            float z0 = -hd + land + i * (d - land) / n, z1 = -hd + land + (i + 1) * (d - land) / n;
                            mb.Box(mat, V(-hw, -0.1f, z0), V(hw, sh * (n - i) / (float)n, z1));
                        }
                        if (it.State == "cracked") mb.Box("dirt", V(-hw - 0.01f, 0.05f, -0.05f), V(hw + 0.01f, sh * 0.9f, 0.03f));      // the crack through it
                        else mb.Box("dirt", V(hw - 0.18f, sh - 0.12f, -hd), V(hw + 0.002f, sh + 0.002f, -hd + 0.2f));
                        int rail = it.Kind == "carriage_step" ? 0 : it.Rail >= 0 ? it.Rail : (Chance(r, 0.6f) ? 1 : 0);
                        if (rail > 0)
                        {
                            float x = rail == 2 ? hw - 0.05f : -hw + 0.05f;
                            if (rail == 3)
                            {
                                // Bent flat: hit by a plough or a car, lying along the steps.
                                mb.Beam("rust", V(x, sh, -hd + 0.05f), V(x + 0.1f, sh + 0.25f, -hd + 0.05f), 0.035f);
                                mb.Beam("rust", V(x + 0.1f, sh + 0.25f, -hd + 0.05f), V(x + 0.9f, 0.15f, hd + 0.3f), 0.035f);
                            }
                            else
                            {
                                mb.Beam("rust", V(x, sh, -hd + 0.05f), V(x, sh + 0.9f, -hd + 0.05f), 0.035f);
                                mb.Beam("rust", V(x, sh + 0.9f, -hd + 0.05f), V(x, sh * 0.4f + 0.9f, hd), 0.035f);
                                mb.Beam("rust", V(x, sh * 0.4f + 0.9f, hd), V(x, 0f, hd + 0.05f), 0.035f);
                            }
                        }
                        mb.Matrix = keepM;
                        size.y = sh; return true;
                    }
                case "foundation_lip":
                    {
                        // Where the house stood: its foundation wall broken off a hand or two above the grass, grey block
                        // darker than the ground, gone in one place where the cellar was filled from.
                        float lip = it.H > 0.1f ? it.H : F(r, 0.3f, 0.45f), th = 0.25f;
                        string blk = it.State == "burnt" ? "block_sooty" : "block_grey";
                        mb.Box(blk, V(-hw, -0.1f, -hd), V(hw, lip, -hd + th));
                        mb.Box(blk, V(-hw, -0.1f, -hd + th), V(-hw + th, lip * F(r, 0.7f, 1f), hd - th));
                        mb.Box(blk, V(hw - th, -0.1f, -hd + th), V(hw, lip, hd * F(r, -0.1f, 0.4f)));
                        mb.Box(blk, V(-hw, -0.1f, hd - th), V(hw * F(r, 0.1f, 0.5f), lip * F(r, 0.6f, 1f), hd));
                        for (int i = 0; i < 3; i++)                                                       // fallen block
                            mb.BoxAt(blk, F(r, -hw, hw) * 0.8f, 0, F(r, -hd, hd) * 0.8f, 0.4f, 0.2f, 0.2f);
                        mb.QuadFacing(it.State == "burnt" ? "char" : "dirt", V(-hw + th, 0.02f, -hd + th), V(hw - th, 0.02f, -hd + th), V(hw - th, 0.02f, hd - th), V(-hw + th, 0.02f, hd - th), Vector3.up);
                        size.y = 0f; return true;
                    }
                case "boat_tarp":
                    {
                        // A boat on its trailer behind a garage, under a blue tarp roped down, gone grey on top, with the
                        // trailer's tongue on a block and the tyres soft.
                        mb.Box("rust", V(-0.75f, 0.32f, -hd), V(-0.68f, 0.42f, hd * 0.8f)); mb.Box("rust", V(0.68f, 0.32f, -hd), V(0.75f, 0.42f, hd * 0.8f));
                        mb.Beam("rust", V(-0.7f, 0.37f, hd * 0.8f), V(0, 0.37f, hd + 0.4f), 0.05f); mb.Beam("rust", V(0.7f, 0.37f, hd * 0.8f), V(0, 0.37f, hd + 0.4f), 0.05f);
                        mb.Box("block_grey", V(-0.2f, 0, hd + 0.25f), V(0.2f, 0.3f, hd + 0.55f));
                        foreach (float s in new[] { -0.95f, 0.95f }) mb.Prism("tyre", V(s, 0, -hd * 0.25f), 0.3f, 0.18f, 8);
                        // The hull under the tarp: a long rounded lump, the bow end higher, the tarp's skirt hanging.
                        mb.Box("tarp_blue", V(-0.85f, 0.45f, -hd * 0.95f), V(0.85f, 1.25f, hd * 0.55f));
                        mb.Prism("tarp_blue", V(0, 0.45f, hd * 0.55f), 0.85f, 0.85f, 6, 0.25f);
                        mb.Box("tarp_grey", V(-0.8f, 1.25f, -hd * 0.9f), V(0.8f, 1.3f, hd * 0.5f));
                        for (int i = 0; i < 3; i++) { float z = -hd * 0.7f + i * hd * 0.6f; mb.Box("rope", V(-0.87f, 0.4f, z), V(0.87f, 1.32f, z + 0.03f)); }
                        size = V(1.9f, 1.3f, d); return true;
                    }
                case "garage_hoop":
                    {
                        // A hoop bolted over a garage door on the alley side: a bracket off the wall, a white board gone
                        // grey, an orange rim with a scrap of net.
                        mb.Box("metal_dark", V(-0.05f, 2.6f, -0.05f), V(0.05f, 2.7f, 0.55f));
                        mb.Box("metal_dark", V(-0.05f, 2.15f, -0.05f), V(0.05f, 2.25f, 0.5f));
                        mb.Box("plywood_old", V(-0.6f, 2.2f, 0.5f), V(0.6f, 3.0f, 0.55f));
                        mb.Box("sign_white", V(-0.22f, 2.35f, 0.555f), V(0.22f, 2.65f, 0.56f));
                        for (int i = 0; i < 8; i++)
                        {
                            float a0 = i * Mathf.PI / 4f, a1 = (i + 1) * Mathf.PI / 4f;
                            mb.Beam("sign_orange", V(Mathf.Cos(a0) * 0.23f, 2.3f, 0.8f + Mathf.Sin(a0) * 0.23f), V(Mathf.Cos(a1) * 0.23f, 2.3f, 0.8f + Mathf.Sin(a1) * 0.23f), 0.02f);
                        }
                        size.y = 0f; return true;
                    }                case "bean_poles":
                    {
                        // A row of bean poles in a garden plot, tied in wigwams, last summer's vines dead on them.
                        for (int k = 0; k < 3; k++)
                        {
                            var c = V(0, 0, -hd + (k + 0.5f) * d / 3f);
                            for (int s = 0; s < 4; s++)
                            {
                                float a = s * Mathf.PI * 0.5f + F(r, -0.2f, 0.2f);
                                mb.Beam("wood_grey", c + V(Mathf.Cos(a) * 0.4f, 0, Mathf.Sin(a) * 0.4f), c + V(0, F(r, 1.8f, 2.2f), 0), 0.025f);
                            }
                            mb.Prism("twigs", c + V(0, 0.2f, 0), 0.35f, 1.3f, 5, 0.08f);
                        }
                        size.y = 0f; return true;
                    }
                case "scarecrow":
                    {
                        // The gardens' scarecrow: a cross of poles, an old coat on it gone grey, a hat.
                        mb.Beam("wood_grey", V(0, -0.3f, 0), V(0, 2.0f, 0), 0.05f);
                        mb.Beam("wood_grey", V(-0.7f, 1.5f, 0), V(0.7f, 1.5f, 0), 0.04f);
                        mb.Box("tarp_brown", V(-0.32f, 0.85f, -0.14f), V(0.32f, 1.6f, 0.14f));
                        mb.Box("tarp_brown", V(-0.65f, 1.42f, -0.1f), V(-0.3f, 1.58f, 0.1f)); mb.Box("tarp_brown", V(0.3f, 1.42f, -0.1f), V(0.65f, 1.58f, 0.1f));
                        mb.Prism("straw", V(0, 1.6f, 0), 0.13f, 0.28f, 6, 0.11f);
                        mb.Prism("plain_dark", V(0, 1.85f, 0), 0.24f, 0.04f, 8); mb.Prism("plain_dark", V(0, 1.89f, 0), 0.13f, 0.14f, 8, 0.12f);
                        size = V(0.3f, 2f, 0.3f); return true;
                    }
                case "chip_pile": case "coal_heap":
                    {
                        // A heap of old wood chips gone grey on top, slumped, a loader's bite out of one side.
                        float ch = it.H > 0.3f ? it.H : 2.4f;
                        var keepM = mb.Matrix;
                        mb.Matrix = keepM * Matrix4x4.Scale(V(1f, 1f, d / Mathf.Max(w, 0.5f)));
                        mb.Prism(it.Kind == "coal_heap" ? "coal" : "chips", V(0, -0.1f, 0), hw, ch * 0.6f, 9, hw * 0.6f);
                        mb.Prism(it.Kind == "coal_heap" ? "coal" : "chips_grey", V(F(r, -0.3f, 0.3f), ch * 0.5f, F(r, -0.3f, 0.3f)), hw * 0.62f, ch * 0.5f, 9, hw * 0.12f);
                        mb.Matrix = keepM;
                        size = V(w, ch, d); return true;
                    }
                case "chimney_stack":
                    {
                        // The chimney left standing after the fire: a brick stack the height of the house it served, sooted
                        // at the top and in the firebox, its flashing gone, a little out of plumb.
                        float ch = it.H > 1f ? it.H : F(r, 4.5f, 7f);
                        var keepM = mb.Matrix;
                        mb.Matrix = keepM * Matrix4x4.Rotate(Quaternion.Euler(F(r, -2.5f, 2.5f), 0, F(r, -2.5f, 2.5f)));
                        mb.Box("block_grey", V(-hw - 0.1f, -0.1f, -hd - 0.1f), V(hw + 0.1f, 0.35f, hd + 0.1f));       // its footing
                        mb.Box("brick_red", V(-hw, 0.35f, -hd), V(hw, ch * 0.45f, hd));
                        float t = F(r, 0.1f, 0.2f);                                                       // it steps in once
                        mb.Box("brick_red", V(-hw + t, ch * 0.45f, -hd + t * 0.6f), V(hw - t, ch * 0.92f, hd - t * 0.6f));
                        mb.Box("brick_soot", V(-hw + t - 0.005f, ch * 0.7f, -hd + t * 0.6f - 0.005f), V(hw - t + 0.005f, ch * 0.92f, hd - t * 0.6f + 0.005f));
                        mb.Box("concrete_sooty", V(-hw + t - 0.05f, ch * 0.92f, -hd + t * 0.6f - 0.05f), V(hw - t + 0.05f, ch, hd - t * 0.6f + 0.05f));
                        mb.Box("char", V(-hw * 0.55f, 0.35f, -hd - 0.01f), V(hw * 0.55f, 1.1f, -hd + 0.1f));     // the firebox, open where the room was
                        mb.Box("brick_soot", V(-hw - 0.005f, 0.35f, -hd - 0.005f), V(hw + 0.005f, F(r, 1.6f, 2.6f), -hd + 0.02f));
                        mb.Matrix = keepM;
                        size = V(w, ch, d); return true;
                    }
                case "charred_timbers":
                    {
                        // The house's burnt sills along what was the foundation, joists fallen across the cellar, a post or
                        // two still standing black: all of it charcoal, none of it tidy.
                        foreach (float sg in new[] { -1f, 1f })
                            if (Chance(r, 0.8f)) mb.Beam("char", V(F(r, -hw, -hw * 0.3f), 0.12f, sg * hd * F(r, 0.8f, 1f)), V(F(r, hw * 0.3f, hw), 0.1f, sg * hd * F(r, 0.8f, 1f)), F(r, 0.16f, 0.22f));
                        if (Chance(r, 0.7f)) mb.Beam("char", V(-hw * F(r, 0.8f, 1f), 0.1f, F(r, -hd, 0)), V(-hw * F(r, 0.8f, 1f), 0.12f, F(r, 0, hd)), 0.18f);
                        int joists = 4 + r.Next(5);
                        for (int i = 0; i < joists; i++)
                        {
                            float z = F(r, -hd, hd) * 0.9f;
                            mb.Beam("char", V(F(r, -hw, -hw * 0.2f), F(r, 0.05f, 0.5f), z), V(F(r, hw * 0.2f, hw), F(r, 0.0f, 0.3f), z + F(r, -0.8f, 0.8f)), F(r, 0.09f, 0.15f));
                        }
                        int posts = 1 + r.Next(3);
                        for (int i = 0; i < posts; i++)
                        {
                            var b = V(F(r, -hw, hw) * 0.9f, 0, F(r, -hd, hd) * 0.9f);
                            mb.Beam("char", b, b + V(F(r, -0.3f, 0.3f), F(r, 1.1f, 2.4f), F(r, -0.3f, 0.3f)), F(r, 0.1f, 0.14f), 0.05f);
                        }
                        mb.QuadFacing("char", V(-hw * 0.9f, 0.025f, -hd * 0.9f), V(hw * 0.9f, 0.025f, -hd * 0.9f), V(hw * 0.9f, 0.025f, hd * 0.9f), V(-hw * 0.9f, 0.025f, hd * 0.9f), Vector3.up);
                        size.y = 0f; return true;
                    }
                case "cellar_hole":
                    {
                        // The open cellar: block walls a hand above the grass and a metre and more down, the floor brick and
                        // plaster where the house was pushed in (1997), or standing water and silt (the 1972 flood).
                        float th = 0.25f, top = F(r, 0.15f, 0.35f), deep = it.State == "water" ? 0.9f : 0.6f;
                        string blk = "block_grey";
                        mb.Box(blk, V(-hw, -deep, -hd), V(hw, top, -hd + th)); mb.Box(blk, V(-hw, -deep, hd - th), V(hw, top * F(r, 0.5f, 1f), hd));
                        mb.Box(blk, V(-hw, -deep, -hd), V(-hw + th, top, hd)); mb.Box(blk, V(hw - th, -deep, -hd), V(hw, top * F(r, 0.6f, 1f), hd));
                        // Inner faces, dark, so the hole reads as a hole from the walk.
                        mb.QuadFacing("char", V(-hw + th, -deep, -hd + th), V(hw - th, -deep, -hd + th), V(hw - th, -deep, hd - th), V(-hw + th, -deep, hd - th), Vector3.up);
                        if (it.State == "water") mb.QuadFacing("water_dark", V(-hw + th, -deep + 0.35f, -hd + th), V(hw - th, -deep + 0.35f, -hd + th), V(hw - th, -deep + 0.35f, hd - th), V(-hw + th, -deep + 0.35f, hd - th), Vector3.up);
                        else
                        {
                            int n = 10 + r.Next(10);
                            for (int i = 0; i < n; i++) mb.BoxAt(Pick(r, "brick_red", "brick_red", "block_grey", "plaster_old"), F(r, -hw + 0.5f, hw - 0.5f), -deep + F(r, 0f, 0.4f), F(r, -hd + 0.5f, hd - 0.5f), F(r, 0.3f, 0.9f), F(r, 0.15f, 0.5f), F(r, 0.3f, 0.9f));
                        }
                        size.y = 0f; return true;
                    }
                case "cellar_fence":
                    {
                        // The borough's rail fence round the hole: posts and two rails, one rail down, one post leaning.
                        Vector3[] cs = { V(-hw, 0, -hd), V(hw, 0, -hd), V(hw, 0, hd), V(-hw, 0, hd) };
                        int gone = r.Next(4);
                        for (int e = 0; e < 4; e++)
                        {
                            Vector3 a = cs[e], b = cs[(e + 1) % 4];
                            float len = (b - a).magnitude;
                            int bays = Mathf.Max(1, Mathf.RoundToInt(len / 2.4f));
                            for (int i = 0; i < bays; i++)
                            {
                                Vector3 p0 = Vector3.Lerp(a, b, i / (float)bays), p1 = Vector3.Lerp(a, b, (i + 1) / (float)bays);
                                var lean = Chance(r, 0.15f) ? V(F(r, -0.2f, 0.2f), 0, F(r, -0.2f, 0.2f)) : Vector3.zero;
                                mb.Beam("wood_grey", p0, p0 + V(0, 1.15f, 0) + lean, 0.07f);
                                if (e == gone && i == bays / 2) { mb.Beam("wood_grey", p0 + V(0, 0.05f, 0.1f), p1 + V(0, 0.05f, -0.1f), 0.05f); continue; }
                                mb.Beam("wood_grey", p0 + V(0, 1.05f, 0) + lean, p1 + V(0, 1.05f, 0), 0.05f);
                                mb.Beam("wood_grey", p0 + V(0, 0.55f, 0) + lean * 0.5f, p1 + V(0, 0.55f, 0), 0.05f);
                            }
                        }
                        size.y = 0f; return true;
                    }
                case "mailbox_post":
                    {
                        // The mailbox post at the walk, still up after the house went, the box rusted, its door hanging.
                        var keepM = mb.Matrix;
                        mb.Matrix = keepM * Matrix4x4.Rotate(Quaternion.Euler(it.Lean, 0, it.Lean * 0.5f));
                        mb.Beam("wood_grey", V(0, -0.2f, 0), V(0, 1.05f, 0), 0.09f);
                        mb.Box("wood_grey", V(-0.1f, 0.98f, -0.25f), V(0.1f, 1.04f, 0.25f));
                        mb.Box("rust", V(-0.11f, 1.04f, -0.24f), V(0.11f, 1.24f, 0.24f));
                        mb.Prism("rust", V(0, 1.24f, 0), 0.11f, 0.06f, 6);
                        if (Chance(r, 0.5f)) mb.Box("rust", V(-0.11f, 0.86f, -0.27f), V(0.11f, 1.04f, -0.25f));   // the door hanging open
                        if (Chance(r, 0.6f)) mb.Box("sign_red", V(0.11f, 1.12f, 0.05f), V(0.12f, 1.3f, 0.09f));     // the flag
                        mb.Matrix = keepM;
                        size = V(0.3f, 1.3f, 0.5f); return true;
                    }
                case "goldenrod":
                    {
                        // Goldenrod gone to seed over the old lot: knee- to waist-high stalks with grey plumes, in a patch.
                        int n = Mathf.Clamp(Mathf.RoundToInt(w * d * 1.4f), 3, 14);
                        for (int i = 0; i < n; i++)
                        {
                            var c = V(F(r, -hw, hw), -0.02f, F(r, -hd, hd));
                            float h = F(r, 0.7f, 1.3f), a = F(r, 0f, Mathf.PI);
                            for (int k = 0; k < 2; k++)
                            {
                                float aa = a + k * Mathf.PI * 0.5f;
                                var u = V(Mathf.Cos(aa), 0, Mathf.Sin(aa)) * F(r, 0.3f, 0.45f);
                                mb.Panel("wear_goldenrod", c - u, c + u, c + u + V(0, h, 0), c - u + V(0, h, 0));
                                mb.Panel("wear_goldenrod", c + u, c - u, c - u + V(0, h, 0), c + u + V(0, h, 0));
                            }
                        }
                        size.y = 0f; return true;
                    }
                case "chimney_base": mb.Box("brick_red", V(-hw, 0, -hd), V(hw, F(r, 0.8f, 1.8f), hd)); size.y = 1f; return true;
                // ---- Working yards and the odd things households keep ----
                case "pipe_rack": case "lumber_rack":
                    foreach (float z in new[] { -hd * 0.8f, 0f, hd * 0.8f }) { mb.Beam("rust", V(-hw, 0, z), V(-hw, 1.5f, z), 0.07f); mb.Beam("rust", V(hw, 0, z), V(hw, 1.5f, z), 0.07f); mb.Beam("rust", V(-hw, 0.5f, z), V(hw, 0.5f, z), 0.06f); mb.Beam("rust", V(-hw, 1.1f, z), V(hw, 1.1f, z), 0.06f); }
                    for (int i = 0; i < 9; i++) { float x = F(r, -hw, hw) * 0.8f, y = Chance(r, 0.5f) ? 0.58f : 1.18f; mb.Beam(it.Kind == "lumber_rack" ? "wood" : Pick(r, "rust", "metal", "metal_dark"), V(x, y, -hd * F(r, 0.6f, 1f)), V(x, y, hd * F(r, 0.6f, 1f)), F(r, 0.06f, 0.14f)); }
                    size.y = 1.5f; return true;
                case "wreck_stack":
                {
                    // Two wrecks, the top one on the roof of the one under it, its own roof stove in (evaluation O: the stacks
                    // read as plain red and white cubes).
                    WreckDefs();
                    WreckCar(mb, r, 0f, true, false);
                    var under = mb.Matrix;
                    mb.Matrix = under * Matrix4x4.TRS(V(F(r, -0.1f, 0.1f), 1.32f, F(r, -0.25f, 0.25f)), Quaternion.Euler(F(r, -3f, 3f), F(r, -10f, 10f), F(r, -3f, 3f)), Vector3.one);
                    WreckCar(mb, r, -0.28f, false, true);
                    mb.Matrix = under;
                    size = V(1.8f, 2.3f, 4.4f); return true;
                }
                case "tow_truck": case "backhoe": case "bus": case "box_truck":
                    {
                        float bh = it.Kind == "bus" ? 2.9f : 2.3f; string p = it.Kind == "bus" ? "plastic_yellow" : it.Kind == "backhoe" ? "plastic_yellow" : Pick(r, "car_white", "car_red", "car_blue");
                        mb.Box(p, V(-hw, 0.5f, -hd), V(hw, it.Kind == "bus" ? bh : 1.4f, hd)); mb.Box(p, V(-hw, 1.4f, hd * 0.3f), V(hw, bh, hd));
                        mb.Box("glass", V(-hw - 0.01f, 1.5f, hd * 0.35f), V(hw + 0.01f, bh - 0.3f, hd - 0.2f));
                        Wheels(mb, hw, -hd * 0.6f, 0.45f); Wheels(mb, hw, hd * 0.6f, 0.45f);
                        if (it.Kind == "tow_truck") mb.Beam("rust", V(0, 1.4f, -hd * 0.2f), V(0, 2.8f, -hd - 0.4f), 0.12f);
                        if (it.Kind == "backhoe") { mb.Beam("plastic_yellow", V(0, 1.4f, -hd), V(0, 3.0f, -hd - 1.2f), 0.2f); mb.Beam("plastic_yellow", V(0, 3.0f, -hd - 1.2f), V(0, 0.6f, -hd - 2.2f), 0.16f); }
                        size.y = bh; return true;
                    }
                case "motorcycle": mb.Box("plain_dark", V(-0.12f, 0.35f, -0.7f), V(0.12f, 0.8f, 0.5f)); mb.Prism("tyre", V(0, 0, -0.75f), 0.3f, 0.1f, 8); mb.Prism("tyre", V(0, 0, 0.75f), 0.3f, 0.1f, 8); mb.Box("tarp_brown", V(-0.3f, 0.3f, -0.9f), V(0.3f, 1.0f, 0.9f)); size.y = 1.0f; return true;
                case "mower_row": for (int i = 0; i < 5; i++) { float z = -hd + 0.5f + i * (d - 1f) / 4f; mb.Box(Pick(r, "sign_red", "sign_green", "plastic_yellow"), V(-0.25f, 0.12f, z - 0.3f), V(0.25f, 0.35f, z + 0.3f)); mb.Beam("metal_dark", V(0, 0.3f, z - 0.25f), V(0, 0.95f, z - 0.75f), 0.03f); } return true;
                case "kegs": for (int i = 0; i < 6; i++) mb.Prism("metal", V((i % 2) * 0.45f - 0.22f, 0, (i / 2) * 0.45f - 0.45f), 0.2f, 0.6f, 8); size.y = 0.6f; return true;
                case "grease_drum": mb.Prism("plain_dark", Vector3.zero, 0.3f, 0.9f, 8); mb.QuadFacing("plain_dark", V(-0.6f, 0.01f, -0.5f), V(-0.5f, 0.01f, 0.6f), V(0.7f, 0.01f, 0.5f), V(0.5f, 0.01f, -0.6f), Vector3.up); size = V(0.6f, 0.9f, 0.6f); return true;
                case "bathtub": mb.Box("plastic_white", V(-0.38f, 0.1f, -0.8f), V(0.38f, 0.6f, 0.8f)); mb.QuadFacing("plain_dark", V(-0.3f, 0.605f, -0.72f), V(-0.3f, 0.605f, 0.72f), V(0.3f, 0.605f, 0.72f), V(0.3f, 0.605f, -0.72f), Vector3.up); return true;
                case "safe": mb.Box("metal_dark", V(-0.4f, 0, -0.4f), V(0.4f, 1.3f, 0.4f)); mb.Box("rust", V(-0.3f, 0.2f, 0.4f), V(0.3f, 1.1f, 0.43f)); size = V(0.8f, 1.3f, 0.8f); return true;
                case "furnace": mb.Prism("rust", Vector3.zero, 0.45f, 1.5f, 8, 0.4f); mb.Beam("rust", V(0, 1.5f, 0), V(0.5f, 2.0f, 0), 0.18f); size = V(0.9f, 1.5f, 0.9f); return true;
                case "bait_cooler": mb.Box("plastic_white", V(-0.4f, 0, -0.7f), V(0.4f, 0.85f, 0.7f)); mb.Box("sign_red", V(0.4f, 0.3f, -0.5f), V(0.41f, 0.7f, 0.5f)); size.y = 0.85f; return true;
                case "bike_rack": for (int i = 0; i < 5; i++) { float z = -1f + i * 0.5f; mb.Beam("steel", V(-0.3f, 0, z), V(0, 0.8f, z), 0.03f); mb.Beam("steel", V(0.3f, 0, z), V(0, 0.8f, z), 0.03f); } return true;
                case "sale_sign": case "tin_sign": mb.Beam("wood_grey", V(0, 0, -0.4f), V(0, 1.4f, -0.4f), 0.06f); mb.Beam("wood_grey", V(0, 0, 0.4f), V(0, 1.4f, 0.4f), 0.06f); mb.Box(it.Kind == "tin_sign" ? "rust" : "sign_white", V(-0.02f, 0.7f, -0.5f), V(0.02f, 1.4f, 0.5f)); mb.Box("sign_red", V(-0.025f, 1.1f, -0.4f), V(0.025f, 1.25f, 0.4f)); return true;
                case "shingle_pile": for (int i = 0; i < 4; i++) mb.BoxAt("roof", F(r, -0.3f, 0.3f), i * 0.12f, F(r, -0.3f, 0.3f), 0.9f, 0.11f, 0.4f); return true;
                case "hay_targets": for (int i = 0; i < 2; i++) { mb.BoxAt("straw", 0, 0, (i - 0.5f) * 1.4f, 0.5f, 1.0f, 1.0f); mb.Box("sign_white", V(0.26f, 0.3f, (i - 0.5f) * 1.4f - 0.3f), V(0.27f, 0.9f, (i - 0.5f) * 1.4f + 0.3f)); } size.y = 1.0f; return true;
                case "wheelchair_ramp": mb.QuadFacing("plywood", V(-hw, 0.02f, -hd), V(hw, 0.02f, -hd), V(hw, 0.6f, hd), V(-hw, 0.6f, hd), Vector3.up); mb.Beam("wood_grey", V(-hw, 0.9f, -hd), V(-hw, 1.5f, hd), 0.05f); mb.Beam("wood_grey", V(-hw, 0, -hd), V(-hw, 0.9f, -hd), 0.07f); mb.Beam("wood_grey", V(-hw, 0, hd), V(-hw, 1.5f, hd), 0.07f); return true;
                case "office_front": mb.Box("siding_white", V(-hw, 0, -hd), V(hw, 2.6f, hd)); mb.PanelSide("door_steel", hw + 0.012f, -0.45f, 0.45f, 0.02f, 2.0f, true); mb.PanelSide("win_5", hw + 0.012f, 0.8f, 1.8f, 1.0f, 2.0f, true); mb.Box("roof_flat", V(-hw - 0.1f, 2.6f, -hd - 0.1f), V(hw + 0.1f, 2.7f, hd + 0.1f)); size.y = 2.6f; return true;
                case "dog_chain": mb.Beam("rust", Vector3.zero, V(0, 0.4f, 0), 0.04f); mb.Beam("wire", V(0, 0.05f, 0), V(1.6f, 0.02f, 0.9f), 0.02f); mb.Prism("dirt", V(0, 0.005f, 0), 2.0f, 0.01f, 10); mb.Prism("metal", V(0.9f, 0, -0.6f), 0.14f, 0.08f, 7); return true;
                case "gas_meter": case "gas_pipe": mb.Beam("metal", V(0, 0, 0), V(0, 0.9f, 0), 0.05f); mb.Box("metal", V(-0.15f, 0.6f, -0.1f), V(0.15f, 0.95f, 0.1f)); return true;
                case "kerb_cut": case "painted_kerb": case "moved_fence": return true;
                // The works and the rail side.
                case "column_stubs":
                    // What is left of a shed's steel frame: column stubs in a row, cut off above their concrete footings.
                    for (float z = -hd + 0.6f; z < hd; z += F(r, 2.6f, 3.4f))
                    {
                        mb.BoxAt("concrete", F(r, -0.1f, 0.1f), 0, z, 0.6f, 0.25f, 0.6f);
                        if (Chance(r, 0.8f)) mb.BoxAt("rust", 0, 0.25f, z, 0.22f, F(r, 0.4f, 1.6f), 0.22f);
                    }
                    size.y = 0.6f; return true;
                case "drain_outfall":
                    // A concrete headwall in the bank with a pipe through it, a stain down the face and stones below.
                    mb.Box("retaining_concrete", V(-hw, 0, hd - 0.4f), V(hw, 1.4f, hd));
                    mb.Prism("metal_dark", V(0, 0.15f, hd - 0.42f), 0.42f, 0.02f, 10);
                    mb.Box("plain_dark", V(-0.4f, 0.15f, hd - 0.41f), V(0.4f, 0.95f, hd - 0.4f));
                    mb.Box("worn", V(-0.35f, 0, hd - 0.42f), V(0.35f, 0.15f, hd - 0.41f));
                    for (int i = 0; i < 7; i++) mb.Prism("stone", V(F(r, -hw, hw) * 0.8f, -0.1f, F(r, -hd, hd - 0.6f)), F(r, 0.2f, 0.4f), F(r, 0.2f, 0.4f), 5, 0.1f);
                    size.y = 1.4f; return true;
                case "guardrail_stack":
                    // Spare W-beam rail on timber bearers, a few lengths askew, and a stack of posts beside it.
                    for (int i = 0; i < 2; i++) mb.Box("wood_grey", V(-hw, 0, -hd + 0.5f + i * (d - 1f) - 0.08f), V(hw, 0.1f, -hd + 0.5f + i * (d - 1f) + 0.08f));
                    for (int i = 0; i < 5; i++)
                    {
                        float x = F(r, -0.1f, 0.1f), y = 0.1f + i * 0.09f;
                        mb.Box("steel_dull", V(x - 0.3f, y, -hd), V(x + 0.3f, y + 0.08f, hd));
                    }
                    for (int i = 0; i < 4; i++) mb.Box("rust", V(hw * 0.5f + i * 0.12f, 0, -0.9f), V(hw * 0.5f + i * 0.12f + 0.1f, 0.1f, 0.9f));
                    size.y = 0.55f; return true;
                case "lift_piston":
                    // An in-ground car lift: the steel plunger in its pit, the saddle on top, the pit's steel edge.
                    mb.Box("metal_dark", V(-0.5f, -0.02f, -0.5f), V(0.5f, 0.03f, 0.5f));
                    mb.Prism("steel", V(0, 0.03f, 0), 0.14f, F(r, 0.3f, 1.4f), 8);
                    mb.Box("rust", V(-0.7f, 1.0f, -0.12f), V(0.7f, 1.1f, 0.12f));
                    size.y = 1.1f; return true;
                case "loading_dock":
                    // A concrete dock at truck-bed height: black rubber bumpers on its face, steel edge, steps at one end.
                    mb.Box("concrete", V(-hw, 0, -hd), V(hw, 1.2f, hd));
                    mb.Box("metal_dark", V(hw - 0.05f, 1.1f, -hd), V(hw + 0.02f, 1.2f, hd));
                    for (float z = -hd + 1f; z < hd - 0.5f; z += 2f) mb.Box("tyre", V(hw, 0.45f, z - 0.15f), V(hw + 0.12f, 1.0f, z + 0.15f));
                    for (int i = 0; i < 3; i++) mb.Box("concrete", V(-hw + 0.3f, 0, hd + i * 0.3f), V(-hw + 1.3f, 1.2f - (i + 1) * 0.3f, hd + (i + 1) * 0.3f));
                    size.y = 1.2f; return true;
                case "riprap":
                    // Broken stone tipped as a bank against the water: angular grey lumps of every size.
                    for (int i = 0; i < 18; i++)
                    {
                        float x = F(r, -hw, hw), z = F(r, -hd, hd), rad = F(r, 0.25f, 0.6f);
                        mb.Prism(Pick(r, "riprap_dark", "retaining_stone", "riprap_dark"), V(x, -0.15f, z), rad, rad * F(r, 0.6f, 1.1f), 5, rad * F(r, 0.3f, 0.6f));
                    }
                    size.y = 0.8f; return true;
                case "scale_pit":
                    // A truck scale: a steel deck flush in a concrete frame, a ramp lip at each end, and the readout post.
                    mb.Box("concrete", V(-hw, -0.02f, -hd), V(hw, 0.06f, hd));
                    mb.Box("metal_dark", V(-hw + 0.25f, 0.06f, -hd + 0.25f), V(hw - 0.25f, 0.09f, hd - 0.25f));
                    for (float z = -hd + 1.2f; z < hd - 1f; z += 1.2f) mb.Box("rust", V(-hw + 0.25f, 0.09f, z), V(hw - 0.25f, 0.1f, z + 0.06f));
                    mb.Beam("metal", V(hw + 0.6f, 0, 0), V(hw + 0.6f, 1.5f, 0), 0.1f);
                    mb.Box("sign_white", V(hw + 0.45f, 1.3f, -0.3f), V(hw + 0.75f, 1.75f, 0.3f));
                    return true;
                case "stone_blanks":
                    // Granite blanks for the monument works on timbers: grey blocks of every height, a few polished.
                    mb.Box("wood_grey", V(-hw, 0, -hd + 0.2f), V(hw, 0.12f, -hd + 0.4f));
                    mb.Box("wood_grey", V(-hw, 0, hd - 0.4f), V(hw, 0.12f, hd - 0.2f));
                    {
                        int n = 1 + r.Next(3); float z = -hd + 0.15f, tallest = 0f;
                        for (int i = 0; i < n && z < hd - 0.3f; i++)
                        {
                            float len = F(r, 0.5f, 1.0f), ht = F(r, 0.5f, 1.2f);
                            mb.Box(Chance(r, 0.25f) ? "trim_dark" : "stone", V(-hw * F(r, 0.6f, 0.9f), 0.12f, z), V(hw * F(r, 0.6f, 0.9f), 0.12f + ht, Mathf.Min(hd - 0.15f, z + len)));
                            z += len + 0.15f; tallest = Mathf.Max(tallest, ht);
                        }
                        size.y = tallest + 0.12f;
                    }
                    return true;
                case "storage_unit":
                    // A shipping box used for storage: corrugated sides, the doors on one end, a padlock, rust at the foot.
                    mb.Box(Pick(r, "corrugated_rust", "corrugated_grey", "metal_green"), V(-hw * 0.82f, 0.1f, -hd), V(hw * 0.82f, 2.6f, hd));
                    mb.Box("rust", V(-hw * 0.82f - 0.02f, 0.1f, -hd - 0.02f), V(hw * 0.82f + 0.02f, 0.3f, hd + 0.02f));
                    mb.Box("metal_dark", V(-hw * 0.82f, 0.1f, hd), V(hw * 0.82f, 2.6f, hd + 0.04f));
                    foreach (float x in new[] { -0.25f, 0.25f }) mb.Beam("steel", V(x, 0.2f, hd + 0.06f), V(x, 2.5f, hd + 0.06f), 0.05f);
                    mb.Box("wood_grey", V(-hw * 0.82f, 0, -hd + 0.3f), V(hw * 0.82f, 0.1f, -hd + 0.5f));
                    mb.Box("wood_grey", V(-hw * 0.82f, 0, hd - 0.5f), V(hw * 0.82f, 0.1f, hd - 0.3f));
                    size.y = 2.6f; return true;
                case "switch_stand":
                    // A hand-thrown switch stand by the track: a squat iron stand, the throw lever, a red and white target.
                    mb.Box("metal_dark", V(-0.2f, 0, -0.2f), V(0.2f, 0.45f, 0.2f));
                    mb.Prism("metal_dark", V(0, 0.45f, 0), 0.05f, 0.8f, 6);
                    mb.Box("sign_red", V(-0.22f, 1.0f, -0.01f), V(0.22f, 1.25f, 0.01f));
                    mb.Box("sign_white", V(-0.01f, 1.0f, -0.22f), V(0.01f, 1.25f, 0.22f));
                    mb.Beam("rust", V(0.2f, 0.4f, 0), V(0.75f, 0.12f, 0), 0.05f);
                    return true;
            }
            return false;
        }

        /// <summary>
        /// A trailer nobody has moved: most are old house trailers, sided, with windows and a door, up on blocks or sunk
        /// on flat tyres, the hitch on its A-frame at the front; some are freight boxes with their landing legs down, and
        /// a few flatbeds rusting. Long side along z, the hitch at +z.
        /// </summary>
        static float Trailer(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            float roll = F(r, 0f, 1f);
            float bw = Mathf.Min(hw, 1.3f), front = hd - 0.4f, back = -hd;
            if (roll < 0.62f)
            {
                // A house trailer: siding on a steel frame, the floor 0.7 m up.
                string skin = Pick(r, "siding_white", "siding_cream", "siding_tan", "siding_green", "siding_asbestos");
                float y0 = 0.7f, y1 = 3.0f;
                mb.Box("rust", V(-bw + 0.15f, 0.45f, back + 0.3f), V(bw - 0.15f, y0, front - 0.3f));
                mb.Box(skin, V(-bw, y0, back), V(bw, y1, front));
                mb.Box("trim", V(-bw - 0.03f, y1 - 0.12f, back - 0.03f), V(bw + 0.03f, y1 + 0.05f, front + 0.03f));
                mb.Box("roof_flat", V(-bw + 0.05f, y1, back + 0.05f), V(bw - 0.05f, y1 + 0.12f, front - 0.05f));
                foreach (float s in new[] { -1f, 1f })
                {
                    float x = s * (bw + 0.01f);
                    for (float z = back + 1.2f; z < front - 1.5f; z += F(r, 2.6f, 3.6f))
                    {
                        bool board = Chance(r, 0.3f);
                        mb.Box(board ? "plywood_old" : "glass", V(Mathf.Min(x, x + s * 0.02f), 1.5f, z), V(Mathf.Max(x, x + s * 0.02f), 2.4f, z + 1.1f));
                        mb.Box("trim", V(Mathf.Min(x, x + s * 0.04f), 1.42f, z - 0.05f), V(Mathf.Max(x, x + s * 0.04f), 1.5f, z + 1.15f));
                    }
                }
                float dz = F(r, back + 2f, front - 3f);
                mb.Box("door", V(bw, y0 + 0.05f, dz), V(bw + 0.03f, y0 + 2.0f, dz + 0.85f));
                for (int i = 0; i < 3; i++) mb.Box("wood_grey", V(bw + 0.05f, 0, dz - 0.1f + i * 0.0f), V(bw + 0.6f - i * 0.18f, y0 - i * 0.22f, dz + 0.95f));
                // Up on concrete blocks, or sunk on its tyres, skirting half gone.
                if (Chance(r, 0.6f))
                    foreach (float z in new[] { back + 1f, back * 0.3f, front * 0.3f, front - 1f })
                        foreach (float s in new[] { -0.8f, 0.8f }) mb.BoxAt("block", s * bw, 0, z, 0.4f, 0.45f, 0.4f);
                else { Wheels(mb, bw - 0.1f, back * 0.25f, 0.33f); Wheels(mb, bw - 0.1f, back * 0.25f - 0.8f, 0.33f); }
                if (Chance(r, 0.5f)) mb.Box("plywood_old", V(-bw - 0.02f, 0, back), V(-bw, y0, F(r, back + 2f, front)));
                // The hitch on its A-frame.
                mb.Beam("rust", V(-0.6f, 0.5f, front - 0.3f), V(0, 0.4f, hd + 1.2f), 0.09f);
                mb.Beam("rust", V(0.6f, 0.5f, front - 0.3f), V(0, 0.4f, hd + 1.2f), 0.09f);
                mb.Box("block", V(-0.15f, 0, hd + 0.9f), V(0.15f, 0.38f, hd + 1.3f));
                return y1;
            }
            if (roll < 0.86f)
            {
                // A freight box on its landing legs.
                string skin = Pick(r, "corrugated_grey", "corrugated_rust", "siding_white");
                mb.Box("metal_dark", V(-0.5f, 0.85f, back), V(0.5f, 1.05f, front));
                mb.Box(skin, V(-bw, 1.05f, back), V(bw, 3.9f, front));
                mb.Box("metal_dark", V(-bw, 1.05f, back - 0.05f), V(bw, 3.9f, back));
                foreach (float x in new[] { -0.35f, 0.35f }) mb.Beam("steel", V(x, 1.15f, back - 0.07f), V(x, 3.8f, back - 0.07f), 0.05f);
                Wheels(mb, bw - 0.05f, back + 1.6f, 0.5f); Wheels(mb, bw - 0.05f, back + 2.8f, 0.5f);
                // Dropped where it was: the landing gear wound down on to sand shoes, braced, the crank hanging; mud
                // flaps behind the axles and a bumper bar, so it stands on something and does not float.
                foreach (float x in new[] { -0.8f, 0.8f })
                {
                    mb.Box("metal_dark", V(x - 0.09f, 0.08f, front - 3.09f), V(x + 0.09f, 1.0f, front - 2.91f));
                    mb.Box("rust", V(x - 0.22f, 0f, front - 3.2f), V(x + 0.22f, 0.08f, front - 2.8f));
                }
                mb.Beam("metal_dark", V(-0.8f, 0.3f, front - 3f), V(0.8f, 0.9f, front - 3f), 0.06f);
                mb.Beam("metal_dark", V(0.8f, 0.3f, front - 3f), V(-0.8f, 0.9f, front - 3f), 0.06f);
                mb.Beam("metal", V(bw - 0.1f, 0.75f, front - 3f), V(bw + 0.15f, 0.55f, front - 3.1f), 0.03f);
                mb.Box("metal_dark", V(-bw + 0.05f, 0.25f, back + 0.15f), V(bw - 0.05f, 0.45f, back + 0.3f));
                foreach (float x in new[] { -0.7f, 0.7f }) mb.Beam("metal_dark", V(x, 0.45f, back + 0.22f), V(x, 1.0f, back + 0.22f), 0.08f);
                mb.Box("plain_dark", V(-bw + 0.05f, 0.15f, back + 0.95f), V(-bw + 0.6f, 0.95f, back + 0.98f));
                mb.Box("plain_dark", V(bw - 0.6f, 0.15f, back + 0.95f), V(bw - 0.05f, 0.95f, back + 0.98f));
                // Side skirting along the frame between the gear and the wheels.
                mb.Box("metal_dark", V(-bw + 0.02f, 0.75f, back + 3.5f), V(-bw + 0.06f, 1.05f, front - 3.4f));
                mb.Box("metal_dark", V(bw - 0.06f, 0.75f, back + 3.5f), V(bw - 0.02f, 1.05f, front - 3.4f));
                return 3.9f;
            }
            // A flatbed, the deck boards rotting, a few on the ground under it.
            mb.Box("metal_dark", V(-0.5f, 0.85f, back), V(0.5f, 1.05f, front));
            mb.Box("wood_grey", V(-bw, 1.05f, back), V(bw, 1.15f, front));
            mb.Box("rust", V(-bw, 0.95f, back), V(-bw + 0.1f, 1.2f, front));
            mb.Box("rust", V(bw - 0.1f, 0.95f, back), V(bw, 1.2f, front));
            Wheels(mb, bw - 0.05f, back + 1.6f, 0.5f); Wheels(mb, bw - 0.05f, back + 2.8f, 0.5f);
            foreach (float x in new[] { -0.8f, 0.8f }) mb.Beam("metal_dark", V(x, 0, front - 3f), V(x, 0.9f, front - 3f), 0.12f);
            return 1.2f;
        }

        static void Wheels(MeshBuilder mb, float hw, float z, float rad)
        {
            // Round, and sitting on the ground: a box wheel under a trailer read as a crate it floated on (evaluation P).
            Tyre(mb, V(-hw + 0.09f, rad, z), rad, 0.24f);
            Tyre(mb, V(hw - 0.09f, rad, z), rad, 0.24f);
        }

        /// <summary>
        /// A wheel on an axle along x: an eight-sided tyre with its tread, a dark hub on each face, the bottom flat on
        /// the ground (centre is the middle of the wheel, rad above the ground). In the builder's space.
        /// </summary>
        public static void Tyre(MeshBuilder mb, Vector3 centre, float rad, float width)
        {
            const int n = 8;
            float hw = width * 0.5f;
            for (int i = 0; i < n; i++)
            {
                // Turned half a step, so one flat of the octagon lies on the ground.
                float a0 = (i + 0.5f) * Mathf.PI * 2f / n, a1 = (i + 1.5f) * Mathf.PI * 2f / n;
                var p0 = new Vector3(0, -Mathf.Cos(a0), Mathf.Sin(a0)) * (rad / Mathf.Cos(Mathf.PI / n));
                var p1 = new Vector3(0, -Mathf.Cos(a1), Mathf.Sin(a1)) * (rad / Mathf.Cos(Mathf.PI / n));
                var o = (p0 + p1).normalized;
                mb.QuadFacing("tyre", centre + p0 + Vector3.left * hw, centre + p1 + Vector3.left * hw, centre + p1 + Vector3.right * hw, centre + p0 + Vector3.right * hw, o);
                foreach (float s in new[] { -1f, 1f })
                {
                    var face = centre + Vector3.right * (hw * s);
                    mb.TriFacing(i % 2 == 0 ? "tyre" : "plain_dark", face, face + p0, face + p1, Vector3.right * s);
                }
            }
            foreach (float s in new[] { -1f, 1f })
                mb.Box("metal_dark", centre + V(s > 0 ? hw : -hw - 0.02f, -rad * 0.35f, -rad * 0.35f), centre + V(s > 0 ? hw + 0.02f : -hw, rad * 0.35f, rad * 0.35f));
        }

        static bool _wreckDefs;

        /// <summary>Paint gone chalky on the yard's wrecks: the car colours, faded, on the metal tile so they are not flat colour.</summary>
        static void WreckDefs()
        {
            if (_wreckDefs) return;
            _wreckDefs = true;
            TownPalette.Define("wreck_red", "metal", 2f, 0.46f, 0.27f, 0.23f);
            TownPalette.Define("wreck_blue", "metal", 2f, 0.30f, 0.35f, 0.42f);
            TownPalette.Define("wreck_beige", "metal", 2f, 0.58f, 0.53f, 0.43f);
            TownPalette.Define("wreck_green", "metal", 2f, 0.32f, 0.38f, 0.32f);
            TownPalette.Define("wreck_white", "metal", 2f, 0.64f, 0.64f, 0.60f);
        }

        /// <summary>
        /// A wreck as the salvage yards stack them: a body with a hood and a trunk lower than the cabin, the glass gone
        /// dark or out, a door off, rust through the paint, on its wheels or on the roof of the one under it. Long along z.
        /// </summary>
        static void WreckCar(MeshBuilder mb, System.Random r, float y, bool wheels, bool crushed)
        {
            string p = Pick(r, "wreck_red", "wreck_blue", "wreck_beige", "wreck_green", "wreck_white", "rust");
            float sk = F(r, -0.12f, 0.12f), cab = crushed ? 0.22f : F(r, 0.4f, 0.5f);
            float b0 = y + 0.28f, b1 = y + 0.82f;
            // The body: sills, the hood sloping to the nose, the trunk lid.
            mb.Box(p, V(-0.86f + sk, b0, -2.15f), V(0.86f + sk, b1 - 0.08f, 2.15f));
            mb.QuadFacing(p, V(-0.86f + sk, b1 - 0.08f, 0.85f), V(0.86f + sk, b1 - 0.08f, 0.85f), V(0.86f + sk, b1, 0.6f), V(-0.86f + sk, b1, 0.6f), V(0, 1, 0.3f));
            mb.Box(p, V(-0.86f + sk, b1 - 0.08f, -2.15f), V(0.86f + sk, b1, 0.6f));
            // The cabin: pillars and a roof, the windows dark.
            float c0 = -1.25f, c1 = 0.45f;
            mb.Box(Chance(r, 0.35f) ? "rust" : p, V(-0.74f + sk, b1 + cab - 0.06f, c0 + 0.15f), V(0.74f + sk, b1 + cab, c1 - 0.3f));
            mb.Box("glass_screen", V(-0.75f + sk, b1, c0 + 0.1f), V(0.75f + sk, b1 + cab - 0.06f, c1 - 0.25f));
            mb.QuadFacing("glass_screen", V(-0.74f + sk, b1, c1), V(0.74f + sk, b1, c1), V(0.74f + sk, b1 + cab - 0.06f, c1 - 0.3f), V(-0.74f + sk, b1 + cab - 0.06f, c1 - 0.3f), V(0, 0.5f, 1));
            // Rust through the paint along the sills and over a wheel arch, and a door gone on one side.
            mb.QuadFacing("rust", V(0.87f + sk, b0, -1.9f), V(0.87f + sk, b0, F(r, -0.5f, 1.2f)), V(0.87f + sk, b0 + F(r, 0.12f, 0.3f), 0.4f), V(0.87f + sk, b0 + 0.1f, -1.9f), Vector3.right);
            mb.QuadFacing("rust", V(-0.87f + sk, b0, -1.0f), V(-0.87f + sk, b0 + 0.25f, -1.0f), V(-0.87f + sk, b0 + 0.2f, 0.9f), V(-0.87f + sk, b0, 1.3f), Vector3.left);
            if (Chance(r, 0.5f)) mb.Box("plain_dark", V(0.86f + sk, b0 + 0.05f, -0.9f), V(0.88f + sk, b1 - 0.05f, 0.3f));
            mb.Box("metal_dark", V(-0.88f + sk, b0 + 0.05f, 2.1f), V(0.88f + sk, b0 + 0.2f, 2.22f));
            mb.Box("metal_dark", V(-0.88f + sk, b0 + 0.05f, -2.22f), V(0.88f + sk, b0 + 0.2f, -2.1f));
            if (wheels)
                foreach (float z in new[] { -1.35f, 1.35f })
                    foreach (float s in new[] { -1f, 1f })
                        if (Chance(r, 0.85f)) Tyre(mb, V(s * 0.74f + sk, y + 0.3f, z), 0.3f, 0.2f);
                        else mb.BoxAt("block", s * 0.7f + sk, y, z, 0.35f, 0.28f, 0.35f);   // the wheel gone, on a block
        }

        /// <summary>One-car garage with its door on the +z end (or the +x side). Its state is the household's.</summary>
        static float Garage(MeshBuilder mb, LotItemSpec it, System.Random r, float hw, float hd, float keep)
        {
            string state = it.State ?? "sound";
            bool painted = state.StartsWith("painted"), gone = state.StartsWith("roof gone"), sag = state.Contains("sagging"), leaning = state == "leaning";
            string wall = painted ? Pick(r, "siding_white", "siding_cream") : Pick(r, "wood_grey", "block", "siding_asbestos", "wood_grey", "corrugated_rust", "siding_green", "brick_red");
            string roof = Pick(r, "roof", "tarpaper", "roof_brown", "corrugated_rust", "tarpaper");
            float eave = F(r, 2.15f, 2.45f), rise = hw * F(r, 0.5f, 0.8f), o = 0.2f;
            bool flat = wall == "block" && Chance(r, 0.4f);
            float lean = leaning ? (Chance(r, 0.5f) ? 1f : -1f) * F(r, 0.05f, 0.09f) : F(r, -0.012f, 0.012f);
            float dip = sag ? F(r, 0.25f, 0.45f) : F(r, 0f, 0.08f);
            mb.Warp = q =>
            {
                q.x += q.y * lean;
                if (q.y > eave + 0.02f) q.y -= dip * (1f - Mathf.Clamp01(Mathf.Abs(q.z) / hd) * Mathf.Clamp01(Mathf.Abs(q.z) / hd)) * Mathf.Clamp01((q.y - eave) / Mathf.Max(0.2f, rise));
                return q;
            };
            if (gone)
            {
                float t = 0.14f, top = eave - F(r, 0.1f, 0.5f);
                mb.Box(wall, V(-hw, 0, -hd), V(-hw + t, top, hd));
                mb.Box(wall, V(hw - t, 0, -hd), V(hw, top - 0.3f, hd));
                mb.Box(wall, V(-hw, 0, -hd), V(hw, top, -hd + t));
                mb.Box(wall, V(-hw, 0, hd - t), V(-hw + 0.5f, top, hd));
                mb.Box(wall, V(hw - 0.5f, 0, hd - t), V(hw, top - 0.3f, hd));
                mb.QuadFacing("dirt", V(-hw + t, 0.02f, -hd + t), V(-hw + t, 0.02f, hd), V(hw - t, 0.02f, hd), V(hw - t, 0.02f, -hd + t), Vector3.up);
                mb.Beam("wood_grey", V(-hw + 0.1f, top, -hd * 0.3f), V(hw - 0.1f, 0.3f, hd * 0.2f), 0.12f);     // a rafter come down
                for (int i = 0; i < 3; i++) mb.Prism("metal_dark", V(F(r, -hw, hw) * 0.5f, 0, F(r, -hd, hd) * 0.5f), 0.26f, 0.78f, 7, 0.29f);
                mb.Warp = null;
                return top;
            }
            mb.Box(wall, V(-hw, -0.4f, -hd), V(hw, eave, hd));
            if (flat)
            {
                mb.QuadFacing("roof_flat", V(-hw - o, eave + 0.3f, hd + o), V(hw + o, eave + 0.3f, hd + o), V(hw + o, eave + 0.02f, -hd - o), V(-hw - o, eave + 0.02f, -hd - o), Vector3.up);
                mb.QuadFacing(wall, V(-hw, eave, hd), V(hw, eave, hd), V(hw, eave + 0.3f, hd), V(-hw, eave + 0.3f, hd), Vector3.forward);
                mb.TriFacing(wall, V(-hw, eave, -hd), V(-hw, eave, hd), V(-hw, eave + 0.3f, hd), Vector3.left);
                mb.TriFacing(wall, V(hw, eave, -hd), V(hw, eave, hd), V(hw, eave + 0.3f, hd), Vector3.right);
            }
            else
            {
                mb.TriFacing(wall, V(-hw, eave, hd), V(hw, eave, hd), V(0, eave + rise, hd), Vector3.forward);
                mb.TriFacing(wall, V(-hw, eave, -hd), V(hw, eave, -hd), V(0, eave + rise, -hd), Vector3.back);
                // Two lengths each side, so a tired ridge can sag in the middle.
                foreach (float s in new[] { -1f, 1f })
                {
                    mb.QuadFacing(roof, V(s * (hw + o), eave - 0.08f, -hd - o), V(s * (hw + o), eave - 0.08f, 0), V(0, eave + rise, 0), V(0, eave + rise, -hd - o), V(s, 1, 0));
                    mb.QuadFacing(roof, V(s * (hw + o), eave - 0.08f, 0), V(s * (hw + o), eave - 0.08f, hd + o), V(0, eave + rise, hd + o), V(0, eave + rise, 0), V(s, 1, 0));
                }
                if (!painted && Chance(r, 0.45f)) mb.QuadFacing("tarp_blue", V(hw * 0.2f, eave + rise * 0.82f, -hd * 0.3f), V(hw * 0.2f, eave + rise * 0.82f, hd * 0.5f), V(hw * 0.95f, eave + rise * 0.07f, hd * 0.5f), V(hw * 0.95f, eave + rise * 0.07f, -hd * 0.3f), V(1, 1, 0));
            }
            // The door.
            float dw = Mathf.Min(hw - 0.25f, 1.25f), dh = Mathf.Min(2.05f, eave - 0.15f);
            if (it.DoorSide)
            {
                float cz = 0f, dz = Mathf.Min(hd - 0.3f, 1.25f);
                if (state == "door gone") mb.PanelSide("plain_dark", hw + 0.015f, cz - dz, cz + dz, 0.02f, dh, true);
                else mb.Box(painted ? "trim" : Pick(r, "fence", "wood_grey", "door_green"), V(hw, 0.03f, cz - dz), V(hw + 0.04f, dh, cz + dz));
            }
            else if (state == "door gone")
            {
                mb.PanelFront("plain_dark", -dw, dw, 0.02f, dh, hd + 0.015f);
                mb.Box("wood_grey", V(-dw - 0.1f, dh, hd), V(dw + 0.1f, dh + 0.14f, hd + 0.05f));
                if (Chance(r, 0.6f)) mb.Box("wood_grey", V(dw + 0.15f, 0, hd + 0.05f), V(dw + 0.2f, dh, hd + 0.9f));     // one leaf still leaning beside the opening
            }
            else
            {
                string door = painted ? "trim" : Pick(r, "fence", "wood_grey", "door_green", "siding_white", "rust");
                if (Chance(r, 0.4f) && !painted) mb.PanelFront("rollup", -dw, dw, 0.02f, dh, hd + 0.02f);
                else
                {
                    mb.Box(door, V(-dw, 0.03f, hd), V(-0.015f, dh, hd + 0.045f));
                    mb.Box(door, V(0.015f, 0.03f + (keep < 0.4f ? 0.05f : 0f), hd), V(dw, dh, hd + 0.045f));
                    mb.Beam("trim_dark", V(-dw + 0.05f, 0.15f, hd + 0.05f), V(-0.06f, dh - 0.1f, hd + 0.05f), 0.05f);
                    mb.Beam("trim_dark", V(dw - 0.05f, 0.15f, hd + 0.05f), V(0.06f, dh - 0.1f, hd + 0.05f), 0.05f);
                }
                if (state == "padlocked") mb.Box("steel", V(-0.07f, 1.0f, hd + 0.045f), V(0.07f, 1.12f, hd + 0.09f));
            }
            // A small window in one side, a side door in the other.
            mb.PanelSide(Chance(r, 0.3f) ? "win_board" : "win_5", -hw - 0.012f, -0.35f, 0.35f, 1.1f, 1.8f, false);
            if (hd > 2.4f && Chance(r, 0.6f)) mb.PanelSide("door_house_1", hw + 0.012f, -hd + 0.4f, -hd + 1.25f, 0.02f, 1.98f, true);
            // No wall is left bare: what will not fit inside leans against the back and the blind side.
            LeanTo(mb, r, new Vector3(F(r, -hw * 0.6f, hw * 0.6f), 0, -hd), Vector3.back, eave);
            if (Chance(r, 0.7f)) LeanTo(mb, r, new Vector3(-hw, 0, F(r, 0.8f, hd - 0.6f) * (Chance(r, 0.5f) ? 1f : -1f)), Vector3.left, eave);
            if (!it.DoorSide && Chance(r, 0.5f)) LeanTo(mb, r, new Vector3(hw, 0, F(r, 0.2f, hd - 0.6f)), Vector3.right, eave);
            if (it.DoorSide)
            {
                // The gable end with no door in it: a window someone boarded, and whatever is stood against it.
                mb.PanelFront(Chance(r, 0.5f) ? "win_board" : "win_5", -0.4f, 0.4f, 1.1f, 1.8f, hd + 0.012f);
                LeanTo(mb, r, new Vector3(F(r, -hw * 0.5f, hw * 0.5f), 0, hd), Vector3.forward, eave);
            }
            mb.Warp = null;
            return eave + (flat ? 0.3f : rise);
        }

        /// <summary>Something stood against a wall at <paramref name="at"/>, which faces <paramref name="outward"/>: a ladder, an old door, boards, a sheet of tin, a drum.</summary>
        static void LeanTo(MeshBuilder mb, System.Random r, Vector3 at, Vector3 outward, float eave)
        {
            var along = new Vector3(outward.z, 0, -outward.x);
            switch (r.Next(6))
            {
                case 0:     // a ladder hung flat on two hooks
                {
                    float len = F(r, 2.4f, 3.4f), y = F(r, 1.1f, 1.5f);
                    var a = at + outward * 0.06f - along * len * 0.5f;
                    mb.Beam("wood_grey", a + Vector3.up * y, a + along * len + Vector3.up * y, 0.05f);
                    mb.Beam("wood_grey", a + Vector3.up * (y + 0.36f), a + along * len + Vector3.up * (y + 0.36f), 0.05f);
                    for (float u = 0.2f; u < len; u += 0.3f) mb.Beam("wood_grey", a + along * u + Vector3.up * y, a + along * u + Vector3.up * (y + 0.36f), 0.03f);
                    break;
                }
                case 1:     // an old door, leaning
                {
                    var a = at - along * 0.42f;
                    mb.QuadFacing(Pick(r, "door_green", "siding_white", "wood_grey"), a + outward * 0.45f, a + along * 0.84f + outward * 0.45f, a + along * 0.84f + outward * 0.05f + Vector3.up * 1.95f, a + outward * 0.05f + Vector3.up * 1.95f, outward + Vector3.up * 0.3f);
                    break;
                }
                case 2:     // boards, stood on end
                    for (int i = 0; i < 5; i++)
                    {
                        var a = at + along * (i * 0.17f - 0.4f);
                        mb.Beam(Pick(r, "wood_grey", "fence", "wood"), a + outward * F(r, 0.3f, 0.5f), a + outward * 0.04f + Vector3.up * F(r, 1.6f, Mathf.Max(1.7f, eave - 0.1f)), 0.11f);
                    }
                    break;
                case 3:     // a sheet of roofing tin
                {
                    var a = at - along * 0.5f;
                    mb.QuadFacing("corrugated_rust", a + outward * 0.4f, a + along * 1.0f + outward * 0.4f, a + along * 1.0f + outward * 0.04f + Vector3.up * 1.8f, a + outward * 0.04f + Vector3.up * 1.8f, outward + Vector3.up * 0.3f);
                    break;
                }
                case 4:     // a drum for the rain, under where the gutter was
                    mb.Prism("rust", at + outward * 0.4f, 0.29f, 0.88f, 8, 0.29f);
                    break;
                default:    // a second window, long since painted over
                    mb.Box("trim", at + along * -0.4f + Vector3.up * 1.15f, at + along * 0.4f + Vector3.up * 1.8f + outward * 0.03f);
                    break;
            }
        }

        static float Shed(MeshBuilder mb, System.Random r, float hw, float hd, float keep, string kind)
        {
            hw = Mathf.Min(hw, 1.6f); hd = Mathf.Min(hd, 2.0f);
            float eave = F(r, 1.75f, 2.05f), rise = F(r, 0.3f, 0.55f), lean = F(r, -0.03f, 0.03f) * (1.4f - keep);
            string wall = kind == "coal_bin" ? "wood_grey" : Pick(r, "wood_grey", "corrugated_grey", "siding_grey", "plywood", "corrugated_rust", "siding_green");
            mb.Warp = q => { q.z += q.y * lean; return q; };
            mb.Box(wall, V(-hw, -0.3f, -hd), V(hw, eave, hd));
            // Lean-to roof falling to the back.
            mb.QuadFacing(Pick(r, "tarpaper", "corrugated_rust", "roof"), V(hw + 0.12f, eave + rise, -hd - 0.12f), V(hw + 0.12f, eave + rise, hd + 0.12f), V(-hw - 0.12f, eave - 0.03f, hd + 0.12f), V(-hw - 0.12f, eave - 0.03f, -hd - 0.12f), Vector3.up);
            mb.QuadFacing(wall, V(hw, eave, -hd), V(hw, eave, hd), V(hw, eave + rise, hd), V(hw, eave + rise, -hd), Vector3.right);
            mb.TriFacing(wall, V(-hw, eave, hd), V(hw, eave, hd), V(hw, eave + rise, hd), Vector3.forward);
            mb.TriFacing(wall, V(-hw, eave, -hd), V(hw, eave, -hd), V(hw, eave + rise, -hd), Vector3.back);
            mb.Box(Pick(r, "fence", "door_green", "wood_grey", "plywood"), V(hw, 0.03f, -0.4f), V(hw + 0.035f, 1.75f, 0.4f));
            if (kind == "pigeon_loft") mb.PanelSide("chainlink", hw + 0.02f, -hd + 0.1f, -0.5f, 1.0f, eave - 0.1f, true, 1.2f, 0.8f);
            mb.Warp = null;
            return eave + rise;
        }

        /// <summary>Two poles and the lines between them, the way every company yard had it. Some washing, even in November.</summary>
        static void WashLine(MeshBuilder mb, System.Random r, float hd, float keep)
        {
            bool tee = Chance(r, 0.65f);
            string post = Chance(r, 0.5f) ? "steel" : "wood_grey";
            float h = F(r, 1.85f, 2.05f), arm = tee ? 0.55f : 0.0f;
            foreach (float s in new[] { -1f, 1f })
            {
                var lean = V(F(r, -0.06f, 0.06f), 0, -s * F(r, 0.02f, 0.14f));        // pulled in toward each other
                mb.Beam(post, V(0, -0.3f, s * hd), V(0, h, s * hd) + lean, tee && post == "steel" ? 0.06f : 0.1f);
                if (tee) mb.Beam(post, V(-arm, h - 0.05f, s * hd) + lean, V(arm, h - 0.05f, s * hd) + lean, 0.05f);
            }
            int lines = tee ? 2 + r.Next(2) : 1;
            bool washing = Chance(r, 0.35f + keep * 0.35f);
            for (int i = 0; i < lines; i++)
            {
                float x = lines == 1 ? 0 : -arm + 2f * arm * i / (lines - 1);
                float sag = F(r, 0.12f, 0.3f);
                var prev = V(x, h - 0.06f, -hd + 0.05f);
                for (int k = 1; k <= 5; k++)
                {
                    float t = k / 5f;
                    var p = V(x, h - 0.06f - sag * 4f * t * (1f - t), Mathf.Lerp(-hd + 0.05f, hd - 0.05f, t));
                    mb.Beam("wire", prev, p, 0.012f);
                    prev = p;
                }
                if (!washing || (i > 0 && Chance(r, 0.5f))) continue;
                float z = -hd + F(r, 0.4f, 0.9f);
                while (z < hd - 1.0f)
                {
                    float wide = F(r, 0.45f, 1.3f), drop = F(r, 0.5f, 1.15f), t = (z + hd) / (2f * hd), y = h - 0.07f - sag * 4f * t * (1f - t);
                    string cloth = Pick(r, "sheet_white", "sheet_white", "sheet_blue", "sheet_pink", "plain_dark", "sign_red", "sheet_white");
                    float sway = F(r, -0.12f, 0.12f);
                    mb.QuadFacing(cloth, V(x, y, z), V(x, y, z + wide), V(x + sway, y - drop, z + wide), V(x + sway, y - drop, z), Vector3.right);
                    mb.QuadFacing(cloth, V(x, y, z), V(x, y, z + wide), V(x + sway, y - drop, z + wide), V(x + sway, y - drop, z), Vector3.left);
                    z += wide + F(r, 0.1f, 1.4f);
                }
            }
            if (Chance(r, 0.3f)) mb.Beam("wood_grey", V(0.1f, 0, F(r, -0.5f, 0.5f)), V(0.0f, h - 0.3f, F(r, -0.2f, 0.2f)), 0.04f);   // a prop pole
        }

        static void ClothesPole(MeshBuilder mb, System.Random r)
        {
            float h = F(r, 1.9f, 2.1f);
            mb.Beam("steel", V(0, -0.3f, 0), V(F(r, -0.08f, 0.08f), h, F(r, -0.08f, 0.08f)), 0.06f);
            mb.Beam("steel", V(-0.6f, h - 0.05f, 0), V(0.6f, h - 0.05f, 0), 0.04f);
        }

        static float WoodPile(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            float h = F(r, 0.9f, 1.4f);
            hw = Mathf.Min(hw, 0.6f);
            mb.Box("bark", V(-hw, 0.08f, -hd + 0.1f), V(hw, h, hd - 0.1f));
            // Split ends show on the face; the top is uneven.
            for (float z = -hd + 0.25f; z < hd - 0.2f; z += 0.42f) mb.Box("wood", V(hw, 0.12f + F(r, 0f, 0.1f), z - 0.12f), V(hw + 0.02f, h - F(r, 0.02f, 0.25f), z + 0.12f));
            for (int i = 0; i < 4; i++) mb.BoxAt("bark", F(r, -hw, hw) * 0.5f, h, F(r, -hd, hd) * 0.8f, hw * 1.6f, F(r, 0.08f, 0.2f), 0.4f);
            foreach (float s in new[] { -1f, 1f }) { mb.Beam("wood_grey", V(-hw, 0, s * hd), V(-hw, h + 0.2f, s * hd), 0.07f); mb.Beam("wood_grey", V(hw, 0, s * hd), V(hw, h + 0.2f, s * hd), 0.07f); }
            mb.Box("wood_grey", V(-hw, 0, -hd), V(hw, 0.08f, hd));
            if (Chance(r, 0.5f))
            {
                string tarp = Chance(r, 0.6f) ? "tarp_blue" : "tarp_brown";
                float z0 = F(r, -hd, -hd * 0.3f), z1 = F(r, hd * 0.2f, hd);
                mb.Box(tarp, V(-hw - 0.05f, h + 0.18f, z0), V(hw + 0.05f, h + 0.22f, z1));
                mb.Box(tarp, V(-hw - 0.06f, h - 0.35f, z0), V(-hw - 0.03f, h + 0.2f, z1));
            }
            return h;
        }

        static void Bins(MeshBuilder mb, System.Random r, float hd)
        {
            int n = 2 + r.Next(2);
            for (int i = 0; i < n; i++)
            {
                float z = (i - (n - 1) * 0.5f) * 0.62f;
                bool plastic = Chance(r, 0.4f);
                if (plastic) { mb.BoxAt(Pick(r, "sign_green", "plain_dark", "awning_blue"), 0, 0, z, 0.5f, 0.95f, 0.5f); mb.BoxAt("plain_dark", 0.02f, 0.95f, z, 0.54f, 0.05f, 0.54f); }
                else
                {
                    bool over = Chance(r, 0.12f);
                    if (over) mb.Beam("metal", V(0.3f, 0.26f, z), V(1.05f, 0.26f, z + 0.1f), 0.5f);
                    else { mb.Prism("metal", V(0, 0, z), 0.24f, 0.72f, 8, 0.27f); if (Chance(r, 0.8f)) mb.Prism("metal_dark", V(F(r, -0.03f, 0.03f), 0.72f, z), 0.29f, 0.06f, 8, 0.1f); }
                }
            }
            if (Chance(r, 0.5f)) mb.BoxAt("plain_dark", 0.5f, 0, F(r, -0.3f, 0.3f), 0.5f, 0.4f, 0.45f);        // a bag beside them
        }

        static float Camper(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            hw = Mathf.Min(hw, 1.15f);
            float fl = 0.55f, top = 2.6f, tilt = F(r, 0.0f, 0.05f);
            mb.Warp = q => { q.y -= (q.z + hd) * tilt; return q; };            // the hitch end has settled
            mb.Box("siding_white", V(-hw, fl, -hd + 0.9f), V(hw, top, hd));
            mb.Box("siding_cream", V(-hw - 0.01f, fl + 0.75f, -hd + 0.9f), V(hw + 0.01f, fl + 0.95f, hd + 0.01f));
            mb.Box("roof_patch", V(-hw - 0.02f, top, -hd + 0.88f), V(hw + 0.02f, top + 0.06f, hd + 0.02f));
            mb.PanelSide("win_blind_1", hw + 0.012f, -0.2f, 0.9f, fl + 0.95f, fl + 1.55f, true);
            mb.PanelSide("win_5", -hw - 0.012f, 0.4f, 1.3f, fl + 0.95f, fl + 1.55f, false);
            mb.PanelSide("door_steel", hw + 0.012f, hd - 1.5f, hd - 0.8f, fl + 0.05f, fl + 1.85f, true);
            mb.PanelFront("win_5", -hw + 0.3f, hw - 0.3f, fl + 0.95f, fl + 1.5f, hd + 0.012f);
            Wheels(mb, hw, 0.6f, 0.33f);
            mb.Beam("rust", V(-hw * 0.6f, fl, -hd + 0.9f), V(0, 0.45f, -hd), 0.07f);
            mb.Beam("rust", V(hw * 0.6f, fl, -hd + 0.9f), V(0, 0.45f, -hd), 0.07f);
            mb.BoxAt("block", 0, 0, -hd + 0.15f, 0.4f, 0.42f, 0.2f);
            mb.BoxAt("block", -hw + 0.2f, 0, hd - 0.4f, 0.4f, fl, 0.2f);
            mb.BoxAt("block", hw - 0.2f, 0, hd - 0.4f, 0.4f, fl, 0.2f);
            if (Chance(r, 0.6f)) mb.Box("tarp_blue", V(-hw - 0.03f, top - 0.5f, -0.5f), V(hw + 0.03f, top + 0.09f, hd * 0.6f));
            mb.Warp = null;
            return top;
        }

        /// <summary>
        /// A 14-foot aluminium fishing boat on its trailer (shortfall evaluations Q and R: the generated one was a shattered
        /// mass): a V hull with flared sides, a bow deck and three bench seats, a dull band along the gunwale, the outboard
        /// tilted up on the transom, a half-pulled tarp; under it a galvanised A-frame trailer on one axle with the winch post
        /// and a jack at the hitch. Long along z, the bow at +z.
        /// </summary>
        static float Boat(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            float len = Mathf.Min(hd * 2f, 4.6f), half = len * 0.5f, beam = 0.78f, keel = 0.62f, gun = 1.18f;
            string hull = Pick(r, "steel_dull", "metal", "steel_dull"), band = Pick(r, "sign_green", "sheet_blue", "car_red", "plain_dark");
            // Trailer: two rails, cross members, the tongue to the hitch, the axle and wheels, the jack, the winch post.
            foreach (float x in new[] { -0.55f, 0.55f }) mb.Box("steel_dull", V(x - 0.04f, 0.42f, -half + 0.2f), V(x + 0.04f, 0.5f, half - 0.4f));
            for (float z = -half + 0.4f; z < half - 0.4f; z += 0.9f) mb.Box("steel_dull", V(-0.58f, 0.42f, z - 0.03f), V(0.58f, 0.47f, z + 0.03f));
            mb.Beam("steel_dull", V(-0.55f, 0.46f, half - 0.4f), V(0, 0.44f, half + 0.9f), 0.07f);
            mb.Beam("steel_dull", V(0.55f, 0.46f, half - 0.4f), V(0, 0.44f, half + 0.9f), 0.07f);
            mb.Box("metal_dark", V(-0.06f, 0.38f, half + 0.85f), V(0.06f, 0.48f, half + 1.05f));
            mb.Box("steel_dull", V(0.12f, 0, half + 0.6f), V(0.18f, 0.5f, half + 0.66f));
            mb.Box("steel_dull", V(-0.05f, 0.45f, half - 0.05f), V(0.05f, 1.0f, half + 0.05f));
            mb.Beam("steel_dull", V(-0.75f, 0.3f, -0.2f), V(0.75f, 0.3f, -0.2f), 0.06f);
            Wheels(mb, 0.85f, -0.2f, 0.3f);
            foreach (float x in new[] { -0.85f, 0.85f }) mb.QuadFacing("metal_dark", V(x, 0.62f, -0.75f), V(x, 0.62f, 0.35f), V(x, 0.45f, 0.35f), V(x, 0.45f, -0.75f), V(Mathf.Sign(x), 0, 0));
            // The hull: a V bottom from the keel to the chines, flared sides to the gunwale, narrowing to the bow.
            System.Func<float, float> w = z => z < half - 1.4f ? 1f : Mathf.Lerp(1f, 0.08f, (z - (half - 1.4f)) / 1.4f);
            int n = 6;
            for (int i = 0; i < n; i++)
            {
                float z0 = -half + len * i / n, z1 = -half + len * (i + 1) / n;
                float k0 = keel + (z0 > half - 1.4f ? (z0 - half + 1.4f) * 0.25f : 0f), k1 = keel + (z1 > half - 1.4f ? (z1 - half + 1.4f) * 0.25f : 0f);
                foreach (float s in new[] { -1f, 1f })
                {
                    var c0 = V(s * beam * 0.8f * w(z0), keel + 0.14f, z0); var c1 = V(s * beam * 0.8f * w(z1), keel + 0.14f, z1);
                    var g0 = V(s * beam * w(z0), gun, z0); var g1 = V(s * beam * w(z1), gun, z1);
                    mb.QuadFacing(hull, V(0, k0, z0), V(0, k1, z1), c1, c0, V(s, -1, 0));
                    mb.QuadFacing(hull, c0, c1, g1, g0, V(s, 0.2f, 0));
                    mb.QuadFacing(hull, c0 + V(-s * 0.03f, 0.02f, 0), c1 + V(-s * 0.03f, 0.02f, 0), g1 + V(-s * 0.03f, 0, 0), g0 + V(-s * 0.03f, 0, 0), V(-s, 0.2f, 0));   // inside
                    mb.QuadFacing(band, g0 + V(s * 0.005f, -0.14f, 0), g1 + V(s * 0.005f, -0.14f, 0), g1 + V(s * 0.005f, -0.02f, 0), g0 + V(s * 0.005f, -0.02f, 0), V(s, 0, 0));
                }
            }
            // Floor inside, transom, bow deck, seats.
            mb.QuadFacing("steel_dull", V(-beam * 0.75f, keel + 0.16f, -half + 0.05f), V(beam * 0.75f, keel + 0.16f, -half + 0.05f), V(beam * 0.3f, keel + 0.3f, half - 0.4f), V(-beam * 0.3f, keel + 0.3f, half - 0.4f), Vector3.up);
            mb.Box(hull, V(-beam, keel, -half - 0.04f), V(beam, gun, -half));
            mb.QuadFacing(hull, V(-beam * w(half - 0.9f), gun - 0.02f, half - 0.9f), V(beam * w(half - 0.9f), gun - 0.02f, half - 0.9f), V(0.02f, gun + 0.04f, half), V(-0.02f, gun + 0.04f, half), Vector3.up);
            foreach (float z in new[] { -half + 0.5f, 0f, half - 1.2f }) mb.Box("wood_grey", V(-beam * w(z) + 0.05f, gun - 0.3f, z - 0.14f), V(beam * w(z) - 0.05f, gun - 0.25f, z + 0.14f));
            // The outboard, tilted up over the transom.
            mb.Box("plain_dark", V(-0.18f, gun - 0.05f, -half - 0.45f), V(0.18f, gun + 0.38f, -half - 0.05f));
            mb.Beam("plain_dark", V(0, gun, -half - 0.3f), V(0, gun - 0.05f, -half - 1.05f), 0.12f, 0.08f);
            // A tarp over the front half, sagging between the gunwales.
            if (Chance(r, 0.7f))
            {
                string tarp = Chance(r, 0.7f) ? "tarp_blue" : "tarp_brown";
                mb.QuadFacing(tarp, V(-beam - 0.02f, gun + 0.01f, -0.2f), V(beam + 0.02f, gun + 0.01f, -0.2f), V(beam * 0.4f, gun + 0.02f, half - 0.6f), V(-beam * 0.4f, gun + 0.02f, half - 0.6f), Vector3.up);
                mb.QuadFacing(tarp, V(-beam - 0.02f, gun + 0.01f, -0.2f), V(beam + 0.02f, gun + 0.01f, -0.2f), V(beam * 0.4f, gun + 0.02f, half - 0.6f), V(-beam * 0.4f, gun + 0.02f, half - 0.6f), Vector3.down);
            }
            return gun + 0.3f;
        }

        static void Toys(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            // A plastic slide, a ball, a trike on its side, a sandbox lid: sun-faded, left out since summer.
            mb.QuadFacing("plastic_yellow", V(-0.25f, 0.9f, -0.5f), V(0.25f, 0.9f, -0.5f), V(0.25f, 0.05f, 0.8f), V(-0.25f, 0.05f, 0.8f), Vector3.up);
            mb.Box("plastic_red", V(-0.3f, 0, -0.9f), V(0.3f, 0.9f, -0.5f));
            mb.Prism(Pick(r, "plastic_red", "sheet_blue", "plastic_yellow"), V(F(r, -hw, hw) * 0.7f, 0, F(r, 0, hd) * 0.8f), 0.13f, 0.24f, 7, 0.1f);
            var t = V(F(r, -hw, hw) * 0.6f, 0, F(r, -hd, 0) * 0.5f);
            mb.Box("plastic_red", t + V(-0.3f, 0.02f, -0.12f), t + V(0.3f, 0.2f, 0.12f));
            mb.Prism("plain_dark", t + V(0.35f, 0, 0), 0.14f, 0.06f, 7);
            if (Chance(r, 0.5f)) mb.Prism("sign_green", V(F(r, -hw, hw) * 0.6f, 0, F(r, -hd, hd) * 0.6f), 0.55f, 0.18f, 8);
        }

        static float TarpPile(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            string tarp = Pick(r, "tarp_blue", "tarp_brown", "tarp_blue", "plain_dark");
            float h = F(r, 0.6f, 1.1f), px = F(r, -hw, hw) * 0.3f, pz = F(r, -hd, hd) * 0.3f;
            var peak = V(px, h, pz);
            Vector3 a = V(-hw, 0.02f, -hd), b = V(hw, 0.02f, -hd), c = V(hw, 0.02f, hd), d = V(-hw, 0.02f, hd);
            Vector3 a1 = V(-hw * 0.8f, h * 0.6f, -hd * 0.8f), b1 = V(hw * 0.8f, h * 0.7f, -hd * 0.8f), c1 = V(hw * 0.8f, h * 0.55f, hd * 0.8f), d1 = V(-hw * 0.8f, h * 0.65f, hd * 0.8f);
            mb.QuadFacing(tarp, a, b, b1, a1, Vector3.back); mb.QuadFacing(tarp, b, c, c1, b1, Vector3.right);
            mb.QuadFacing(tarp, c, d, d1, c1, Vector3.forward); mb.QuadFacing(tarp, d, a, a1, d1, Vector3.left);
            mb.TriFacing(tarp, a1, b1, peak, Vector3.up); mb.TriFacing(tarp, b1, c1, peak, Vector3.up);
            mb.TriFacing(tarp, c1, d1, peak, Vector3.up); mb.TriFacing(tarp, d1, a1, peak, Vector3.up);
            for (int i = 0; i < 3; i++) mb.BoxAt(Pick(r, "brick_red", "block", "tyre"), F(r, -hw, hw) * 0.8f, h * 0.5f, F(r, -hd, hd) * 0.8f, 0.22f, 0.12f, 0.3f);    // weights holding it down
            return h;
        }

        static void Chair(MeshBuilder mb, System.Random r, Vector3 at, float yaw, bool tipped)
        {
            var keep = mb.Matrix;
            mb.Matrix = keep * Matrix4x4.TRS(at, Quaternion.Euler(tipped ? 90f : 0f, yaw, 0), Vector3.one);
            string p = Chance(r, 0.75f) ? "plastic_white" : "sign_green";
            mb.Box(p, V(-0.24f, 0.4f, -0.24f), V(0.24f, 0.44f, 0.24f));
            mb.Box(p, V(-0.24f, 0.44f, -0.26f), V(0.24f, 0.86f, -0.22f));
            foreach (float x in new[] { -0.22f, 0.22f }) foreach (float z in new[] { -0.22f, 0.22f }) mb.Beam(p, V(x, 0, z * 1.1f), V(x, 0.4f, z), 0.035f);
            mb.Matrix = keep;
        }

        static void Cart(MeshBuilder mb, System.Random r)
        {
            var keep = mb.Matrix;
            mb.Matrix = keep * Matrix4x4.Rotate(Quaternion.Euler(0, 0, Chance(r, 0.4f) ? 90f : 0f));
            string s = "steel";
            foreach (float x in new[] { -0.25f, 0.25f })
            {
                mb.Beam(s, V(x, 0.45f, -0.45f), V(x, 0.45f, 0.45f), 0.02f);
                mb.Beam(s, V(x, 0.95f, -0.5f), V(x, 0.9f, 0.45f), 0.02f);
                mb.Beam(s, V(x, 0.45f, -0.45f), V(x, 0.95f, -0.5f), 0.02f);
                mb.Beam(s, V(x, 0.45f, 0.45f), V(x, 0.9f, 0.45f), 0.02f);
                mb.Beam(s, V(x, 0.1f, -0.4f), V(x, 0.45f, 0.3f), 0.02f);
                mb.Beam(s, V(x, 0.1f, -0.4f), V(x, 0.1f, 0.4f), 0.02f);
            }
            mb.Panel("chainlink", V(0.25f, 0.45f, -0.45f), V(0.25f, 0.45f, 0.45f), V(0.25f, 0.92f, 0.45f), V(0.25f, 0.95f, -0.5f), 0.9f, 0.5f);
            mb.Panel("chainlink", V(-0.25f, 0.45f, 0.45f), V(-0.25f, 0.45f, -0.45f), V(-0.25f, 0.95f, -0.5f), V(-0.25f, 0.92f, 0.45f), 0.9f, 0.5f);
            mb.Beam("sign_red", V(-0.25f, 1.0f, -0.55f), V(0.25f, 1.0f, -0.55f), 0.03f);
            mb.Matrix = keep;
        }

        static void Bed(MeshBuilder mb, System.Random r, float hw, float hd, bool roses)
        {
            // Edging bricks set on the slant, and what is left standing in November.
            for (float z = -hd; z < hd; z += 0.24f) { mb.Box("brick_red", V(-hw - 0.05f, 0, z), V(-hw + 0.03f, 0.1f, z + 0.2f)); mb.Box("brick_red", V(hw - 0.03f, 0, z), V(hw + 0.05f, 0.1f, z + 0.2f)); }
            int n = Mathf.Clamp(Mathf.RoundToInt(hd * 2f / (roses ? 0.9f : 0.5f)), 2, 12);
            for (int i = 0; i < n; i++)
            {
                var foot = V(F(r, -hw, hw) * 0.6f, 0, -hd + (i + 0.5f) * 2f * hd / n);
                if (roses)
                {
                    for (int k = 0; k < 4; k++) mb.Beam("bark", foot, foot + V(F(r, -0.3f, 0.3f), F(r, 0.5f, 1.0f), F(r, -0.3f, 0.3f)), 0.025f, 0.012f);
                    if (Chance(r, 0.4f)) mb.Prism("straw", foot, 0.22f, 0.3f, 6, 0.08f);            // mounded with straw for the winter
                }
                else
                {
                    mb.Beam("straw", foot, foot + V(F(r, -0.1f, 0.1f), F(r, 0.25f, 0.6f), F(r, -0.1f, 0.1f)), 0.02f, 0.01f);
                    mb.Beam("leaf_dark", foot + V(0.08f, 0, 0.05f), foot + V(F(r, -0.1f, 0.2f), F(r, 0.2f, 0.45f), F(r, -0.1f, 0.2f)), 0.02f, 0.01f);
                }
            }
        }

        static void Garden(MeshBuilder mb, System.Random r, float hw, float hd, float keep)
        {
            // Rows across the short side: turned earth, bean poles left up, tomato cages, cabbage stalks.
            int rows = Mathf.Max(2, Mathf.RoundToInt(hd * 2f / 0.9f));
            for (int i = 0; i < rows; i++)
            {
                float z = -hd + (i + 0.5f) * 2f * hd / rows;
                mb.Box("soil", V(-hw + 0.15f, 0, z - 0.2f), V(hw - 0.15f, 0.1f, z + 0.2f));
                double kind = r.NextDouble();
                if (kind < 0.3)
                    for (float x = -hw + 0.4f; x < hw - 0.3f; x += 0.7f) { mb.Beam("wood_grey", V(x, 0, z - 0.15f), V(x + 0.05f, 1.9f, z), 0.025f); mb.Beam("wood_grey", V(x, 0, z + 0.15f), V(x + 0.05f, 1.9f, z), 0.025f); }
                else if (kind < 0.55)
                    for (float x = -hw + 0.5f; x < hw - 0.3f; x += 0.8f) { mb.Prism("rust", V(x, 0.1f, z), 0.16f, 0.9f, 5, 0.24f); mb.Beam("straw", V(x, 0.1f, z), V(x + 0.1f, 0.7f, z + 0.05f), 0.02f); }
                else if (kind < 0.8)
                    for (float x = -hw + 0.4f; x < hw - 0.3f; x += 0.5f) mb.Beam("leaf_dark", V(x, 0.1f, z), V(x + F(r, -0.05f, 0.05f), 0.1f + F(r, 0.15f, 0.4f), z), 0.04f, 0.02f);
            }
            if (keep > 0.6f) mb.Beam("wood", V(hw - 0.1f, 0, hd - 0.1f), V(hw, 1.2f, hd), 0.035f);          // the spade left standing
        }

        static float Arbor(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            float h = F(r, 2.0f, 2.3f);
            hw = Mathf.Max(hw, 0.9f);
            int bays = Mathf.Max(1, Mathf.RoundToInt(hd * 2f / 2.2f));
            for (int i = 0; i <= bays; i++)
            {
                float z = -hd + i * 2f * hd / bays;
                mb.Beam("wood_grey", V(-hw, -0.3f, z), V(-hw + F(r, -0.04f, 0.04f), h, z), 0.09f);
                mb.Beam("wood_grey", V(hw, -0.3f, z), V(hw + F(r, -0.04f, 0.04f), h, z), 0.09f);
                mb.Beam("wood_grey", V(-hw - 0.2f, h, z), V(hw + 0.2f, h - F(r, 0f, 0.08f), z), 0.07f);
            }
            for (float x = -hw; x <= hw + 0.01f; x += hw * 2f / 4f) mb.Beam("wood_grey", V(x, h + 0.05f, -hd - 0.15f), V(x, h + 0.05f, hd + 0.15f), 0.04f);
            // The vine: old trunks up the posts, bare canes tangled over the top and hanging.
            for (int i = 0; i <= bays; i++)
            {
                float z = -hd + i * 2f * hd / bays, s = i % 2 == 0 ? -1f : 1f;
                mb.Beam("bark", V(s * hw + 0.1f, 0, z + 0.1f), V(s * hw * 0.8f, h + 0.08f, z + 0.3f), 0.07f, 0.04f);
            }
            for (int k = 0; k < 14 + bays * 6; k++)
            {
                var a = V(F(r, -hw, hw), h + F(r, 0.06f, 0.14f), F(r, -hd, hd));
                var b = a + V(F(r, -0.9f, 0.9f), F(r, -0.5f, 0.1f), F(r, -0.9f, 0.9f));
                mb.Beam("bark", a, b, 0.02f, 0.01f);
            }
            return h;
        }

        static float Junk(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            float top = 0.5f;
            for (int i = 0; i < 7; i++)
            {
                var at = V(F(r, -hw, hw) * 0.75f, 0, F(r, -hd, hd) * 0.75f);
                switch (r.Next(7))
                {
                    case 0: mb.Prism("tyre", at, 0.33f, 0.2f, 8); break;
                    case 1: mb.BoxAt("rust", at.x, 0, at.z, F(r, 0.5f, 1.1f), F(r, 0.3f, 0.9f), F(r, 0.4f, 0.8f)); top = 0.9f; break;
                    case 2: mb.BoxAt("plastic_white", at.x, 0, at.z, 0.6f, 0.85f, 0.6f); break;                 // a washer
                    case 3: mb.Beam("rust", at, at + V(F(r, -1.5f, 1.5f), F(r, 0.1f, 0.5f), F(r, -1.5f, 1.5f)), 0.06f); break;
                    case 4: mb.BoxAt("wood_grey", at.x, 0, at.z, 1.1f, 0.13f, 0.9f); break;
                    case 5: mb.Prism("metal", at, 0.28f, 0.85f, 8); break;
                    default: mb.BoxAt("plain_dark", at.x, 0, at.z, 0.5f, 0.35f, 0.5f); break;
                }
            }
            return top;
        }

        static void Dish(MeshBuilder mb, System.Random r)
        {
            mb.Beam("steel", V(0, -0.2f, 0), V(0, 1.5f, 0), 0.07f);
            var keep = mb.Matrix;
            mb.Matrix = keep * Matrix4x4.TRS(V(0, 1.6f, 0), Quaternion.Euler(-55f, F(r, 150f, 210f), 0), Vector3.one);
            mb.Prism("metal", Vector3.zero, 0.2f, 0.25f, 10, 0.95f);
            mb.Beam("metal_dark", V(0, 0.25f, 0), V(0, 0.95f, 0), 0.03f);
            mb.Matrix = keep;
        }

        static void Ladder(MeshBuilder mb, System.Random r, float hd)
        {
            float len = Mathf.Min(hd * 2f, 4.5f), half = len * 0.5f;
            foreach (float x in new[] { -0.2f, 0.2f }) mb.Beam(Chance(r, 0.5f) ? "steel" : "wood_grey", V(x, 0.06f, -half), V(x, 0.06f, half), 0.05f);
            for (float z = -half + 0.2f; z < half; z += 0.3f) mb.Beam("steel", V(-0.2f, 0.06f, z), V(0.2f, 0.06f, z), 0.03f);
            if (Chance(r, 0.6f)) { foreach (float x in new[] { 0.35f, 0.75f }) mb.Beam("wood_grey", V(x, 0.12f, -half * 0.9f), V(x, 0.12f, half * 0.8f), 0.05f); }
        }

        static void Hutch(MeshBuilder mb, System.Random r, float z)
        {
            foreach (float x in new[] { -0.28f, 0.28f }) foreach (float dz in new[] { -0.55f, 0.55f }) mb.Beam("wood_grey", V(x, 0, z + dz), V(x, 0.75f, z + dz), 0.05f);
            mb.Box("wood_grey", V(-0.3f, 0.72f, z - 0.6f), V(0.3f, 1.25f, z + 0.6f));
            mb.PanelSide("chainlink", 0.31f, z - 0.55f, z + 0.15f, 0.78f, 1.2f, true, 0.8f, 0.5f);
            mb.QuadFacing("tarpaper", V(-0.38f, 1.25f, z - 0.68f), V(-0.38f, 1.25f, z + 0.68f), V(0.4f, 1.42f, z + 0.68f), V(0.4f, 1.42f, z - 0.68f), Vector3.up);
            if (Chance(r, 0.5f)) mb.Prism("straw", V(0.5f, 0, z), 0.25f, 0.18f, 6, 0.1f);
        }

        static float Coop(MeshBuilder mb, System.Random r, float hw, float hd)
        {
            float house = Mathf.Min(1.8f, hd), h = 1.5f;
            mb.Box(Pick(r, "wood_grey", "plywood", "siding_white"), V(-hw, 0.3f, -hd), V(hw, h, -hd + house));
            foreach (float x in new[] { -hw + 0.05f, hw - 0.05f }) mb.Beam("wood_grey", V(x, 0, -hd + 0.05f), V(x, 0.3f, -hd + 0.05f), 0.08f);
            mb.QuadFacing("corrugated_rust", V(-hw - 0.1f, h + 0.3f, -hd - 0.1f), V(hw + 0.1f, h + 0.3f, -hd - 0.1f), V(hw + 0.1f, h, -hd + house + 0.15f), V(-hw - 0.1f, h, -hd + house + 0.15f), Vector3.up);
            mb.Beam("wood_grey", V(0, 0.3f, -hd + house), V(0, 0, -hd + house + 0.7f), 0.12f);          // the ramp
            // The run: wire on a frame.
            float z0 = -hd + house, z1 = hd, rh = 1.2f;
            foreach (float x in new[] { -hw, hw })
            {
                mb.Beam("wood_grey", V(x, 0, z1), V(x, rh, z1), 0.05f);
                mb.Beam("wood_grey", V(x, rh, z0), V(x, rh, z1), 0.04f);
                bool plus = x > 0;
                mb.PanelSide("chainlink", x, z0, z1, 0, rh, plus, (z1 - z0) / 1.1f, 1.1f);
                mb.PanelSide("chainlink", x, z0, z1, 0, rh, !plus, (z1 - z0) / 1.1f, 1.1f);
            }
            mb.PanelFront("chainlink", -hw, hw, 0, rh, z1, hw * 2f / 1.1f, 1.1f);
            mb.PanelBack("chainlink", -hw, hw, 0, rh, z1, hw * 2f / 1.1f, 1.1f);
            mb.Beam("wood_grey", V(-hw, rh, z1), V(hw, rh, z1), 0.04f);
            return h;
        }

        /// <summary>What is left of a building's back wall: brick to head height, a doorway bricked up.</summary>
        /// <summary>
        /// A wall left standing when the building came down. A long one is the back wall of a store, full height,
        /// broken off ragged at the ends, with the lines of the floors and a stair still on it. A short one is a yard wall.
        /// </summary>
        static float BackWall(MeshBuilder mb, System.Random r, float hd)
        {
            if (hd < 3.9f)
            {
                float u = -hd;
                while (u < hd - 0.05f)
                {
                    float run = Mathf.Min(hd - u, F(r, 1.2f, 2.6f)), top = F(r, 1.2f, 2.6f);
                    mb.Box("brick_red", V(-0.17f, -0.3f, u), V(0.17f, top, u + run));
                    u += run;
                }
                mb.Box("block", V(-0.19f, 0, -0.5f), V(0.19f, 1.9f, 0.5f));
                return 2.2f;
            }
            float full = F(r, 9.0f, 10.2f), z = -hd;
            while (z < hd - 0.05f)
            {
                float run = Mathf.Min(hd - z, F(r, 0.6f, 1.3f));
                float m = (z + run * 0.5f) / hd;                                         // -1 at one end, 1 at the other
                float top = full * Mathf.Clamp01(1.25f - Mathf.Abs(m) * Mathf.Abs(m) * F(r, 0.6f, 1.0f)) - F(r, 0f, 0.6f);
                mb.Box("brick_brown", V(-0.17f, -0.3f, z), V(0.17f, Mathf.Max(1.2f, top), z + run));
                z += run;
            }
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * 0.18f;
                // The floor lines, where the joists sat, and a stair climbing between them.
                for (int k = 1; k <= 2; k++) mb.Beam("plain_dark", V(x, k * 3.2f, -hd * 0.72f), V(x, k * 3.2f, hd * 0.72f), 0.12f, 0.12f);
                // The rooms that were: plaster and paper left on the brick a storey at a time, lighter than the wall, so the
                // floors and the stair read from across the street (evaluations W and X).
                var nrm = V(side, 0, 0);
                for (int k = 0; k < 3; k++)
                {
                    float y0 = 0.3f + k * 3.2f, y1 = y0 + 2.7f;
                    if (y1 > full - 0.8f) break;
                    float z0 = -hd * F(r, 0.6f, 0.7f), z1 = hd * F(r, 0.55f, 0.7f);
                    mb.QuadFacing(k == 1 ? "paper_rose" : "plaster_old", V(x + side * 0.01f, y0, z0), V(x + side * 0.01f, y0, z1), V(x + side * 0.01f, y1, z1), V(x + side * 0.01f, y1, z0), nrm);
                }
                // The stair's scar: a dark stepped band climbing the wall.
                for (int s = 0; s < 14; s++)
                {
                    float zz = -hd * 0.55f + s * hd * 0.5f / 14f * 2f * 0.5f, yy = 0.2f + s * 0.43f;
                    mb.QuadFacing("char", V(x + side * 0.02f, yy, zz), V(x + side * 0.02f, yy, zz + 0.45f), V(x + side * 0.02f, yy + 0.43f, zz + 0.45f), V(x + side * 0.02f, yy + 0.43f, zz), nrm);
                }
                mb.Beam("plain_dark", V(x, 0.2f, -hd * 0.55f), V(x, 3.2f, -hd * 0.05f), 0.1f);
                mb.Beam("plain_dark", V(x, 3.4f, -hd * 0.05f), V(x, 6.4f, hd * 0.45f), 0.1f);
            }
            mb.PanelSide("plain_dark", 0.185f, hd * 0.2f, hd * 0.2f + 1.1f, 0f, 2.2f, true);        // the bricked-up back door
            mb.PanelSide("plain_dark", -0.185f, hd * 0.2f, hd * 0.2f + 1.1f, 0f, 2.2f, false);
            return full;
        }

        static void Hoarding(MeshBuilder mb, System.Random r, float hd)
        {
            // Put up after the fire and never taken down: the sheets gone grey, one replaced, the feet rotting.
            for (float z = -hd; z < hd - 0.05f; z += 1.22f)
            {
                float z1 = Mathf.Min(hd, z + 1.2f), top = 2.4f - F(r, 0f, 0.12f), lean = F(r, -0.08f, 0.08f);
                string sheet = Chance(r, 0.4f) ? "plywood_old" : "plywood_grey";
                if (z > -hd + 1f && z < hd - 2.4f && Chance(r, 0.22f))
                {
                    // The sheet kids pulled off to get in, lying flat in the weeds on the inside.
                    mb.QuadFacing(sheet, V(-0.1f, 0.04f, z + 0.1f), V(-0.1f, 0.06f, z1 - 0.1f), V(-2.4f, 0.03f, z1 + 0.1f), V(-2.4f, 0.03f, z + 0.05f), Vector3.up);
                    mb.Beam("wood_grey", V(-0.07f, -0.3f, z), V(-0.07f + lean, top, z), 0.09f);
                    continue;
                }
                mb.QuadFacing(sheet, V(0.02f, 0.05f, z), V(0.02f, 0.05f, z1), V(0.02f + lean, top, z1), V(0.02f + lean, top, z), Vector3.right);
                mb.QuadFacing(sheet, V(-0.02f, 0.05f, z), V(-0.02f, 0.05f, z1), V(-0.02f + lean, top, z1), V(-0.02f + lean, top, z), Vector3.left);
                float rot = F(r, 0.15f, 0.4f);
                mb.QuadFacing("dirt", V(0.025f, 0.05f, z), V(0.025f, 0.05f, z1), V(0.025f + lean * rot / top, rot, z1), V(0.025f + lean * rot / top, rot * 0.7f, z), Vector3.right);
                mb.QuadFacing("dirt", V(-0.025f, 0.05f, z), V(-0.025f, 0.05f, z1), V(-0.025f + lean * rot / top, rot, z1), V(-0.025f + lean * rot / top, rot * 0.7f, z), Vector3.left);
                mb.Beam("wood_grey", V(-0.07f, -0.3f, z), V(-0.07f + lean, top, z), 0.09f);
                if (Chance(r, 0.5f)) mb.PanelSide(Pick(r, "sign_white", "sign_red", "sheet_blue", "sign_orange"), 0.04f + Mathf.Max(0f, lean) * 0.9f, z + 0.15f, z + 0.95f, F(r, 0.9f, 1.2f), F(r, 1.7f, 2.1f), true);
            }
        }

        static void Fridge(MeshBuilder mb, System.Random r)
        {
            // On its back, door off: nobody will haul it and the borough charges to take it.
            bool down = Chance(r, 0.6f);
            if (down)
            {
                mb.Box("plastic_white", V(-0.35f, 0, -0.8f), V(0.35f, 0.62f, 0.8f));
                mb.QuadFacing("plain_dark", V(-0.3f, 0.625f, -0.75f), V(-0.3f, 0.625f, 0.4f), V(0.3f, 0.625f, 0.4f), V(0.3f, 0.625f, -0.75f), Vector3.up);
                mb.Box("plastic_white", V(0.45f, 0, -0.7f), V(0.5f, 0.6f, 0.5f));
            }
            else
            {
                mb.Box("plastic_white", V(-0.35f, 0, -0.33f), V(0.35f, 1.6f, 0.33f));
                mb.Box("rust", V(-0.3f, 0.02f, 0.33f), V(0.3f, 0.2f, 0.335f));
                mb.Box("steel", V(0.25f, 0.9f, 0.33f), V(0.29f, 1.3f, 0.37f));
            }
        }

        static void OilTank(MeshBuilder mb, System.Random r)
        {
            string paint = Pick(r, "rust", "metal", "sign_green", "rust");
            // 275 gallons on pipe legs against the house wall.
            mb.Box(paint, V(-0.3f, 0.35f, -0.75f), V(0.3f, 1.05f, 0.75f));
            mb.Box(paint, V(-0.2f, 0.27f, -0.75f), V(0.2f, 0.35f, 0.75f));
            mb.Box(paint, V(-0.2f, 1.05f, -0.75f), V(0.2f, 1.13f, 0.75f));
            foreach (float x in new[] { -0.22f, 0.22f }) foreach (float z in new[] { -0.6f, 0.6f }) mb.Beam("metal_dark", V(x, 0, z), V(x, 0.35f, z), 0.04f);
            mb.Beam("metal_dark", V(0, 1.13f, 0.5f), V(0, 1.5f, 0.5f), 0.04f);
            mb.Beam("metal_dark", V(0, 1.13f, -0.4f), V(0, 1.3f, -0.4f), 0.05f);
            mb.QuadFacing("plain_dark", V(-0.35f, 0.01f, -0.5f), V(-0.35f, 0.01f, 0.6f), V(0.4f, 0.01f, 0.7f), V(0.45f, 0.01f, -0.4f), Vector3.up);     // the stain under it
        }

        /// <summary>
        /// A car up on cinder blocks with its wheels gone, the hood open: the same wreck body as the salvage stacks (not
        /// a box), its sills resting on a block under each corner, one tyre lying in the grass beside it.
        /// </summary>
        static void CarOnBlocks(MeshBuilder mb, System.Random r)
        {
            WreckDefs();
            foreach (float x in new[] { -0.7f, 0.7f }) foreach (float z in new[] { -1.4f, 1.4f }) { mb.BoxAt("block", x, 0, z, 0.4f, 0.2f, 0.2f); mb.BoxAt("block", x, 0.2f, z, 0.4f, 0.2f, 0.2f); }
            WreckCar(mb, r, 0.12f, false, false);
            if (Chance(r, 0.6f)) mb.QuadFacing("rust", V(-0.8f, 0.95f, 0.85f), V(0.8f, 0.95f, 0.85f), V(0.8f, 1.65f, 1.45f), V(-0.8f, 1.65f, 1.45f), Vector3.up);   // the hood up
            mb.Prism("tyre", V(1.35f, 0, 0.5f), 0.33f, 0.2f, 8);
        }

        static void SwingSet(MeshBuilder mb, System.Random r)
        {
            string s = Chance(r, 0.5f) ? "rust" : "steel";
            float h = 2.1f, half = 1.3f;
            foreach (float z in new[] { -half, half })
            {
                mb.Beam(s, V(-0.9f, 0, z), V(0, h, z), 0.05f);
                mb.Beam(s, V(0.9f, 0, z), V(0, h, z), 0.05f);
            }
            mb.Beam(s, V(0, h, -half), V(0, h, half), 0.05f);
            for (int i = 0; i < 2; i++)
            {
                float z = -0.55f + i * 1.1f;
                bool broken = Chance(r, 0.3f);
                mb.Beam("wire", V(0, h, z - 0.2f), V(0, 0.5f, z - 0.2f), 0.015f);
                if (!broken) { mb.Beam("wire", V(0, h, z + 0.2f), V(0, 0.5f, z + 0.2f), 0.015f); mb.Box("plain_dark", V(-0.08f, 0.47f, z - 0.22f), V(0.08f, 0.5f, z + 0.22f)); }
                else mb.Beam("plain_dark", V(0, 0.5f, z - 0.2f), V(0.05f, 0.1f, z + 0.1f), 0.04f);
            }
        }
    }
}
