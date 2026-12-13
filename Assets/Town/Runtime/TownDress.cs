using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The schoolyard and the papermill's forecourt, dressed from the lots file's area_dress list (Tools/Town/build_lots.py)
    /// so they read in fog: the schoolyard's bike rack, benches, drinking fountain, flagpole, backstop, hoop and portable
    /// classroom; the forecourt's painted bays and wheel stops, the time-clock shelter, pallets and a forklift, puddles,
    /// the guard hut and barrier at the gate, a light mast. Each throws its own dice, never the town's.
    /// </summary>
    public sealed partial class TownGenerator
    {
        static bool _dressPalette;

        static void DressPalette()
        {
            if (_dressPalette) return;
            _dressPalette = true;
            TownPalette.Define("paint_bay_white", "plain", 2f, 0.80f, 0.80f, 0.76f);
            TownPalette.Define("forklift_yellow", "metal", 2f, 0.70f, 0.58f, 0.22f);
            TownPalette.Define("flag_red", "plain", 2f, 0.55f, 0.18f, 0.17f);
            TownPalette.Define("flag_white", "plain", 2f, 0.82f, 0.81f, 0.78f);
            TownPalette.Define("flag_blue", "plain", 2f, 0.18f, 0.22f, 0.36f);
            TownPalette.Define("portable_wall", "siding", 1.8f, 0.70f, 0.66f, 0.55f);
        }

        /// <summary>Builds every thing in the lots file's area_dress list. Called once the lots are built.</summary>
        void AreaDress()
        {
            var d = _l.Lots;
            if (d == null || d.AreaDress == null || d.AreaDress.Count == 0 || _measure) return;
            DressPalette();
            foreach (var t in d.AreaDress)
            {
                // The forecourt's asphalt lies 5 cm over the land; the schoolyard's blacktop at the yards' level.
                float baseY = t.Area == "papermill" ? 0.05f : t.Area == "river" ? -1.0f : _curb - 0.03f;
                DressThing(t, baseY);
            }
        }

        void DressThing(AreaThingSpec t, float baseY)
        {
            var dice = LotDice(t.X, t.Z, 131);
            var pos = new Vector3(t.X, baseY, t.Z);
            var ground = pos; ground.y += TownTerrain.Height(pos);
            var rot = Quaternion.Euler(0, t.Yaw, 0);
            var fwd = rot * Vector3.forward; var right = rot * Vector3.right;
            float hw = t.W * 0.5f, hd = t.D * 0.5f;
            MeshBuilder mb;
            switch (t.Kind)
            {
                case "bench":
                    OwnProp("bench", pos, t.Yaw - 90f, null, true, dice);
                    return;
                case "drums":
                    OwnProp("oil_drum", pos, t.Yaw, null, true, dice);
                    OwnProp("oil_drum", pos + right * 0.65f + fwd * 0.2f, t.Yaw + 30f, null, false, dice);
                    OwnProp("oil_drum", pos - right * 0.3f + fwd * 0.62f, t.Yaw + 70f, null, false, dice);
                    return;
                case "car":
                case "dumpster":
                {
                    // The staff's and the shift's cars, the kitchen's dumpster: the street's own pieces.
                    var keep = _rng; _rng = dice;
                    try { Prop(t.Kind, pos, t.Yaw - 90f, null, true); }
                    finally { _rng = keep; }
                    return;
                }
                case "box_truck":
                case "pipe_rack":
                {
                    // A delivery truck backed to the dock (the kit's model), pipe on its rack: as the yards place them.
                    var spec = new LotItemSpec { Kind = t.Kind, X = t.X, Z = t.Z, W = t.W, D = t.D, Yaw = t.Yaw };
                    var keep = _rng; _rng = dice;
                    try { LotItem(_alleyLot, spec); }
                    finally { _rng = keep; }
                    return;
                }
                case "planter":
                    // A concrete planter by the door with the summer's dead stalks in it.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("concrete", new Vector3(-hw, 0, -hd), new Vector3(hw, 0.6f, hd));
                    mb.Box("soil", new Vector3(-hw + 0.08f, 0.6f, -hd + 0.08f), new Vector3(hw - 0.08f, 0.62f, hd - 0.08f));
                    mb.Matrix = Matrix4x4.identity;
                    for (int i = 0; i < 4; i++) Tuft(mb, ground + rot * new Vector3(LotF(dice, -hw * 0.5f, hw * 0.5f), 0.62f, LotF(dice, -hd * 0.6f, hd * 0.6f)), LotF(dice, 0.4f, 0.7f), 0.25f, dice);
                    Solid(ground, rot, new Vector3(0, 0.3f, 0), new Vector3(t.W, 0.6f, t.D));
                    return;
                case "fence_run":
                {
                    // A run of chain link: the kindergarten corner fenced off from the big yard.
                    var a2 = new Vector2(t.X, t.Z) - new Vector2(fwd.x, fwd.z) * hd; var b2 = new Vector2(t.X, t.Z) + new Vector2(fwd.x, fwd.z) * hd;
                    LotFences.Build(_lots, new LotFenceSpec { Kind = "chain_link", A = new[] { a2.x, a2.y }, B = new[] { b2.x, b2.y }, Height = t.W, Upkeep = 0.5f, Lot = "schoolyard" }, baseY);
                    return;
                }
                case "paint_court":
                {
                    // A full ball court in fresher white paint, big enough to read from the street in fog: sidelines and
                    // baselines, the centre line and circle, a key and a three-point arc at each end.
                    float y = baseY + 0.013f;
                    var c = new Vector3(t.X, y, t.Z);
                    var A = c - fwd * hd - right * hw; var B = c + fwd * hd - right * hw; var C = c + fwd * hd + right * hw; var D = c - fwd * hd + right * hw;
                    Line(A, B, 0.16f, "paint_white"); Line(B, C, 0.16f, "paint_white"); Line(C, D, 0.16f, "paint_white"); Line(D, A, 0.16f, "paint_white");
                    Line(c - right * hw, c + right * hw, 0.16f, "paint_white");
                    for (int i = 0; i < 16; i++)
                    {
                        float a0 = i * Mathf.PI / 8f, a1 = (i + 1) * Mathf.PI / 8f;
                        Line(c + (fwd * Mathf.Cos(a0) + right * Mathf.Sin(a0)) * 1.8f, c + (fwd * Mathf.Cos(a1) + right * Mathf.Sin(a1)) * 1.8f, 0.14f, "paint_white");
                    }
                    foreach (float s in new[] { -1f, 1f })
                    {
                        var end = c + fwd * (s * hd);
                        var k0 = end - right * 2.4f; var k1 = end + right * 2.4f;
                        Line(k0, k0 - fwd * (s * 5.8f), 0.14f, "paint_white"); Line(k1, k1 - fwd * (s * 5.8f), 0.14f, "paint_white");
                        Line(k0 - fwd * (s * 5.8f), k1 - fwd * (s * 5.8f), 0.14f, "paint_white");
                        for (int i = 0; i < 12; i++)
                        {
                            float a0 = -Mathf.PI * 0.5f + i * Mathf.PI / 12f, a1 = a0 + Mathf.PI / 12f;
                            Line(end - fwd * (s * 1.6f) + (-fwd * s * Mathf.Cos(a0) + right * Mathf.Sin(a0)) * 6.0f, end - fwd * (s * 1.6f) + (-fwd * s * Mathf.Cos(a1) + right * Mathf.Sin(a1)) * 6.0f, 0.12f, "paint_white");
                        }
                    }
                    return;
                }
                case "weir":
                {
                    // The mill's weir: a concrete sill across the river a hand above the water, its downstream face a
                    // stepped apron with the white of the water going over it, a wing wall into each bank.
                    TownPalette.Define("foam", "plain", 2f, 0.80f, 0.82f, 0.82f);
                    mb = Chunk(_facadeChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("retaining_concrete", new Vector3(-hw, -2.2f, -hd), new Vector3(hw, 0.35f, hd));
                    mb.Box("retaining_concrete", new Vector3(hw, -2.2f, -hd), new Vector3(hw + 1.6f, -0.15f, hd));
                    mb.Box("retaining_concrete", new Vector3(hw + 1.6f, -2.2f, -hd), new Vector3(hw + 3.0f, -0.6f, hd));
                    mb.QuadFacing("foam", new Vector3(hw, 0.36f, -hd), new Vector3(hw, 0.36f, hd), new Vector3(hw + 1.6f, -0.13f, hd), new Vector3(hw + 1.6f, -0.13f, -hd), new Vector3(1, 1.5f, 0));
                    mb.QuadFacing("foam", new Vector3(hw + 1.6f, -0.14f, -hd), new Vector3(hw + 1.6f, -0.14f, hd), new Vector3(hw + 4.5f, 0.02f, hd), new Vector3(hw + 4.5f, 0.02f, -hd), Vector3.up);
                    foreach (float s in new[] { -1f, 1f }) mb.Box("retaining_stone", new Vector3(-hw - 1f, -2.2f, s * hd - (s > 0 ? 0f : 1.2f)), new Vector3(hw + 3.2f, 1.6f, s * hd + (s > 0 ? 1.2f : 0f)));
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "light_mast":
                    OwnProp("floodlight", pos, t.Yaw, null, true, dice);
                    return;
                case "pallets":
                case "bike_rack":
                case "hoop_post":
                {
                    var spec = new LotItemSpec { Kind = t.Kind == "hoop_post" ? "basketball_hoop" : t.Kind, X = t.X, Z = t.Z, W = t.W, D = t.D, Yaw = t.Yaw };
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    Vector3 size;
                    YardThings.Build(mb, spec, _alleyLot, dice, out size);
                    if (t.Kind == "bike_rack")
                    {
                        // Two bikes left in it, chained.
                        for (int i = 0; i < 2; i++) Bike(mb, new Vector3(0.05f, 0, -0.75f + i * 1.0f + LotF(dice, -0.1f, 0.1f)), LotF(dice, -6f, 6f));
                    }
                    if (t.Kind == "hoop_post")
                    {
                        // A pad of fresher paint under it: the free-throw line and the edge of a key.
                        mb.Matrix = Matrix4x4.identity;
                        var c = new Vector3(t.X, baseY + 0.012f, t.Z) + rot * new Vector3(0, 0, 4.6f);
                        Line(c - right * 1.8f, c + right * 1.8f, 0.14f, "paint_white");
                        Line(c - right * 1.8f, c - right * 1.8f - fwd * 4.3f, 0.14f, "paint_white");
                        Line(c + right * 1.8f, c + right * 1.8f - fwd * 4.3f, 0.14f, "paint_white");
                    }
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, 0.6f, 0), new Vector3(Mathf.Max(0.3f, t.W), 1.2f, Mathf.Max(0.3f, t.D)));
                    return;
                }
                case "drinking_fountain":
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("concrete_old", new Vector3(-0.45f, 0, -0.45f), new Vector3(0.45f, 0.05f, 0.45f));
                    mb.Prism("concrete", new Vector3(0, 0.05f, 0), 0.17f, 0.8f, 8, 0.15f);
                    mb.Prism("steel", new Vector3(0, 0.85f, 0), 0.24f, 0.1f, 8, 0.27f);
                    mb.Prism("metal_dark", new Vector3(0, 0.95f, 0), 0.2f, 0.01f, 8);
                    mb.Beam("steel", new Vector3(0, 0.9f, 0.12f), new Vector3(0, 1.0f, 0.16f), 0.03f);
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, 0.5f, 0), new Vector3(0.5f, 1f, 0.5f));
                    return;
                case "flagpole":
                {
                    // The school's flag on a nine-metre pole in a concrete base, hanging limp in the damp.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Prism("concrete_old", Vector3.zero, 0.55f, 0.25f, 8, 0.5f);
                    mb.Prism("steel", new Vector3(0, 0.25f, 0), 0.07f, 9f, 8, 0.04f);
                    mb.Prism("metal", new Vector3(0, 9.25f, 0), 0.09f, 0.16f, 6, 0.02f);
                    // Seven stripes and the canton, hanging down from the top with a sag.
                    float top = 8.9f, len = 1.8f, drop = 1.15f;
                    for (int s = 0; s < 7; s++)
                    {
                        float y0 = top - s * drop / 7f, y1 = y0 - drop / 7f;
                        string m = s % 2 == 0 ? "flag_red" : "flag_white";
                        var a = new Vector3(0.06f, y0, 0); var b = new Vector3(0.06f + len, y0 - 0.25f, 0.12f);
                        var c = new Vector3(0.06f + len, y1 - 0.25f, 0.12f); var e = new Vector3(0.06f, y1, 0);
                        mb.QuadFacing(m, e, c, b, a, Vector3.forward); mb.QuadFacing(m, a, b, c, e, Vector3.back);
                    }
                    var k0 = new Vector3(0.065f, top, 0.005f); var k1 = new Vector3(0.065f + len * 0.42f, top - 0.105f, 0.055f);
                    var k2 = new Vector3(0.065f + len * 0.42f, top - drop * 0.55f - 0.105f, 0.055f); var k3 = new Vector3(0.065f, top - drop * 0.55f, 0.005f);
                    mb.QuadFacing("flag_blue", k3, k2, k1, k0, Vector3.forward); mb.QuadFacing("flag_blue", k0 - Vector3.forward * 0.01f, k1 - Vector3.forward * 0.01f, k2 - Vector3.forward * 0.01f, k3 - Vector3.forward * 0.01f, Vector3.back);
                    mb.Beam("wire", new Vector3(0.05f, 0.3f, 0), new Vector3(0.05f, 9.1f, 0), 0.012f);
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, 1.5f, 0), new Vector3(0.4f, 3f, 0.4f));
                    return;
                }
                case "backstop":
                {
                    // A chain-link backstop: a centre panel and two wings angled forward, 3.6 m high, posts and a top rail.
                    var mid = new Vector2(t.X, t.Z);
                    var f2 = new Vector2(fwd.x, fwd.z); var r2 = new Vector2(right.x, right.z);
                    var a = mid - r2 * 2.2f; var b = mid + r2 * 2.2f;
                    var wa = a - r2 * 1.8f + f2 * 1.8f; var wb = b + r2 * 1.8f + f2 * 1.8f;
                    foreach (var (p, q) in new[] { (wa, a), (a, b), (b, wb) })
                        LotFences.Build(_lots, new LotFenceSpec { Kind = "chain_link", A = new[] { p.x, p.y }, B = new[] { q.x, q.y }, Height = 3.6f, Upkeep = 0.4f, Lot = "schoolyard" }, baseY);
                    return;
                }
                case "portable":
                {
                    // The portable classroom that came in 1979 for two years: on blocks, skirted, wooden steps and a rail.
                    mb = Chunk(_facadeChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    float y0 = 0.55f, y1 = 3.2f;
                    mb.Box("plywood_old", new Vector3(-hw + 0.05f, 0, -hd + 0.05f), new Vector3(hw - 0.05f, y0, hd - 0.05f));
                    mb.Box("portable_wall", new Vector3(-hw, y0, -hd), new Vector3(hw, y1, hd));
                    mb.Box("roof_flat", new Vector3(-hw - 0.15f, y1, -hd - 0.15f), new Vector3(hw + 0.15f, y1 + 0.18f, hd + 0.15f));
                    mb.Box("trim", new Vector3(-hw - 0.16f, y1 - 0.02f, -hd - 0.16f), new Vector3(hw + 0.16f, y1 + 0.05f, hd + 0.16f));
                    for (float z = -hd + 1.0f; z < hd - 1.2f; z += 2.1f)
                    {
                        if (Mathf.Abs(z) < 1.1f) continue;
                        mb.PanelSide("win_5", -hw - 0.012f, z, z + 1.2f, 1.5f, 2.5f, false);
                        mb.Box("trim", new Vector3(-hw - 0.04f, 1.42f, z - 0.06f), new Vector3(-hw, 1.5f, z + 1.26f));
                    }
                    mb.PanelSide("door_steel", -hw - 0.012f, -0.45f, 0.45f, y0 + 0.02f, y0 + 2.05f, false);
                    for (int i = 0; i < 3; i++)
                        mb.Box("wood_grey", new Vector3(-hw - 0.45f - i * 0.28f, 0, -0.75f), new Vector3(-hw - 0.05f - i * 0.28f, y0 - i * 0.17f, 0.75f));
                    mb.Box("wood_grey", new Vector3(-hw - 1.0f, 0, 0.75f), new Vector3(-hw - 0.92f, 1.4f, 0.83f));
                    mb.Beam("wood_grey", new Vector3(-hw - 0.96f, 1.35f, 0.79f), new Vector3(-hw - 0.05f, y0 + 0.95f, 0.79f), 0.06f);
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, y1 * 0.5f, 0), new Vector3(t.W, y1, t.D));
                    return;
                }
                case "paint_bays":
                {
                    // Bays for the day shift's cars along the machine hall, the white gone grey and broken.
                    float y = baseY + 0.012f;
                    var c = new Vector3(t.X, y, t.Z);
                    int bays = Mathf.Max(1, Mathf.RoundToInt(t.D / 2.6f));
                    for (int i = 0; i <= bays; i++)
                    {
                        var p = c + fwd * (-hd + i * t.D / bays);
                        if (dice.NextDouble() < 0.15) continue;
                        Line(p - right * hw, p + right * (hw - LotF(dice, 0f, 1.2f)), 0.11f, "paint_bay_white");
                    }
                    Line(c - fwd * hd - right * hw, c + fwd * hd - right * hw, 0.11f, "paint_bay_white");
                    return;
                }
                case "wheel_stops":
                {
                    int bays = Mathf.Max(1, Mathf.RoundToInt(t.D / 2.6f));
                    mb = Chunk(_propChunks, ground);
                    for (int i = 0; i < bays; i++)
                    {
                        if (dice.NextDouble() < 0.2) continue;                  // one gone, one knocked askew
                        var p = pos + fwd * (-hd + (i + 0.5f) * t.D / bays) - right * (hw - 0.6f);
                        p.y += TownTerrain.Height(p);
                        mb.Matrix = Matrix4x4.TRS(p, rot * Quaternion.Euler(0, LotF(dice, -8f, 8f), 0), Vector3.one);
                        mb.Box(dice.NextDouble() < 0.7 ? "concrete_old" : "concrete", new Vector3(-0.1f, 0, -0.85f), new Vector3(0.1f, 0.13f, 0.85f));
                    }
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "puddle":
                    Puddle(new Vector2(t.X, t.Z), hd, hw, t.Yaw * Mathf.Deg2Rad, baseY + 0.012f);
                    return;
                case "time_clock":
                {
                    // The time clock under its shelter by the hall door: posts, a tin roof sloping back, a plywood back with
                    // the card racks and the clock, a bench where the shift waited for the whistle.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    foreach (float x in new[] { -hw, hw }) foreach (float z in new[] { -hd, hd }) mb.Box("metal_dark", new Vector3(x - 0.05f, 0, z - 0.05f), new Vector3(x + 0.05f, z > 0 ? 2.6f : 2.35f, z + 0.05f));
                    mb.QuadFacing("corrugated_rust", new Vector3(-hw - 0.2f, 2.35f, -hd - 0.3f), new Vector3(hw + 0.2f, 2.35f, -hd - 0.3f), new Vector3(hw + 0.2f, 2.62f, hd + 0.3f), new Vector3(-hw - 0.2f, 2.62f, hd + 0.3f), Vector3.up);
                    mb.QuadFacing("corrugated_rust", new Vector3(-hw - 0.2f, 2.33f, -hd - 0.3f), new Vector3(hw + 0.2f, 2.33f, -hd - 0.3f), new Vector3(hw + 0.2f, 2.6f, hd + 0.3f), new Vector3(-hw - 0.2f, 2.6f, hd + 0.3f), Vector3.down);
                    mb.Box("plywood_old", new Vector3(-hw, 0.1f, hd - 0.05f), new Vector3(hw, 2.3f, hd));
                    mb.Box("metal", new Vector3(-0.3f, 1.2f, hd - 0.3f), new Vector3(0.3f, 1.8f, hd - 0.05f));
                    mb.Prism("plastic_white", new Vector3(0, 1.85f, hd - 0.06f), 0.16f, 0.02f, 8);
                    foreach (float x in new[] { -0.9f, 0.7f }) mb.Box("metal_dark", new Vector3(x, 0.9f, hd - 0.12f), new Vector3(x + 0.35f, 2.0f, hd - 0.05f));
                    mb.Box("wood_grey", new Vector3(-hw + 0.1f, 0.42f, hd - 0.55f), new Vector3(hw - 0.1f, 0.47f, hd - 0.2f));
                    foreach (float x in new[] { -hw + 0.3f, hw - 0.3f }) mb.Box("metal_dark", new Vector3(x - 0.03f, 0, hd - 0.4f), new Vector3(x + 0.03f, 0.42f, hd - 0.34f));
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, 1.2f, hd - 0.1f), new Vector3(t.W, 2.4f, 0.3f));
                    return;
                }
                case "forklift":
                {
                    // A yellow forklift parked with its forks down: the pipeline's model when the kit has it, else built here.
                    if (_kit != null && _kit.Piece("forklift") != null) { OwnProp("forklift", pos, t.Yaw - 90f, null, true, dice); return; }
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("forklift_yellow", new Vector3(-0.55f, 0.3f, -1.0f), new Vector3(0.55f, 1.15f, 0.6f));
                    mb.Box("metal_dark", new Vector3(-0.58f, 0.25f, -1.25f), new Vector3(0.58f, 1.1f, -0.95f));
                    mb.Box("plain_dark", new Vector3(-0.3f, 1.15f, -0.55f), new Vector3(0.3f, 1.55f, -0.15f));
                    foreach (float x in new[] { -0.5f, 0.5f })
                    {
                        mb.Beam("metal_dark", new Vector3(x, 1.1f, -0.9f), new Vector3(x, 2.15f, -0.85f), 0.06f);
                        mb.Beam("metal_dark", new Vector3(x, 1.1f, 0.35f), new Vector3(x, 2.15f, 0.3f), 0.06f);
                        mb.Beam("metal_dark", new Vector3(x, 2.15f, -0.85f), new Vector3(x, 2.15f, 0.3f), 0.06f);
                        mb.Box("metal_dark", new Vector3(x - 0.06f, 0.1f, 0.62f), new Vector3(x + 0.06f, 2.3f, 0.72f));
                        mb.Box("metal_dark", new Vector3(x * 0.6f - 0.06f, 0.02f, 0.72f), new Vector3(x * 0.6f + 0.06f, 0.08f, 1.8f));
                    }
                    mb.Beam("metal_dark", new Vector3(-0.5f, 2.15f, -0.3f), new Vector3(0.5f, 2.15f, -0.3f), 0.06f);
                    YardThings.Tyre(mb, new Vector3(-0.6f, 0.32f, 0.35f), 0.32f, 0.22f);
                    YardThings.Tyre(mb, new Vector3(0.6f, 0.32f, 0.35f), 0.32f, 0.22f);
                    YardThings.Tyre(mb, new Vector3(-0.58f, 0.25f, -0.75f), 0.25f, 0.18f);
                    YardThings.Tyre(mb, new Vector3(0.58f, 0.25f, -0.75f), 0.25f, 0.18f);
                    for (int i = 0; i < 2; i++) mb.Box("wood_grey", new Vector3(-0.6f, 0.08f + i * 0.145f, 0.75f), new Vector3(0.6f, 0.21f + i * 0.145f, 1.85f));
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, 1.1f, 0.2f), new Vector3(1.3f, 2.2f, 3.0f));
                    return;
                }
                case "guard_hut":
                {
                    // The gate guard's hut: glass on three sides, a flat roof with an overhang, the light over the door.
                    mb = Chunk(_facadeChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("block", new Vector3(-hw, 0, -hd), new Vector3(hw, 1.0f, hd));
                    mb.Box("siding_white", new Vector3(-hw, 2.3f, -hd), new Vector3(hw, 2.6f, hd));
                    foreach (float x in new[] { -hw, hw }) foreach (float z in new[] { -hd, hd }) mb.Box("trim", new Vector3(x - 0.06f, 1.0f, z - 0.06f), new Vector3(x + 0.06f, 2.3f, z + 0.06f));
                    mb.Box("glass", new Vector3(-hw + 0.06f, 1.0f, hd - 0.03f), new Vector3(hw - 0.06f, 2.3f, hd));
                    mb.Box("glass", new Vector3(-hw, 1.0f, -hd + 0.06f), new Vector3(-hw + 0.03f, 2.3f, hd - 0.06f));
                    mb.Box("glass", new Vector3(hw - 0.03f, 1.0f, -hd + 0.06f), new Vector3(hw, 2.3f, hd - 0.06f));
                    mb.Box("siding_white", new Vector3(-hw, 1.0f, -hd), new Vector3(hw, 2.3f, -hd + 0.05f));
                    mb.PanelBack("door_steel", -0.45f, 0.45f, 0.02f, 2.05f, -hd - 0.012f);
                    mb.Box("roof_flat", new Vector3(-hw - 0.35f, 2.6f, -hd - 0.35f), new Vector3(hw + 0.35f, 2.75f, hd + 0.35f));
                    mb.Box("metal_dark", new Vector3(-0.15f, 2.3f, -hd - 0.25f), new Vector3(0.15f, 2.45f, -hd));
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, 1.4f, 0), new Vector3(t.W, 2.8f, t.D));
                    return;
                }
                case "barrier_arm":
                {
                    // The barrier at the gate, raised and left raised since the mill shut: a post, a counterweight, the
                    // striped arm pointing at the sky.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("concrete_old", new Vector3(-0.3f, 0, -0.3f), new Vector3(0.3f, 0.12f, 0.3f));
                    mb.Box("metal_dark", new Vector3(-0.15f, 0.12f, -0.15f), new Vector3(0.15f, 1.1f, 0.15f));
                    mb.Box("metal_dark", new Vector3(-0.25f, 0.7f, -0.6f), new Vector3(0.25f, 1.05f, -0.2f));
                    var pivot = new Vector3(0, 1.05f, 0);
                    var tip = pivot + Quaternion.Euler(-78f, 0, 0) * Vector3.forward * 4.6f;
                    for (int s = 0; s < 6; s++)
                        mb.Beam(s % 2 == 0 ? "flag_red" : "flag_white", Vector3.Lerp(pivot, tip, s / 6f), Vector3.Lerp(pivot, tip, (s + 1) / 6f), 0.1f);
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
            }
            Debug.LogWarning("Town: no dressing for '" + t.Kind + "' in " + t.Area + ". It is left out.");
        }

        /// <summary>A painted line on the ground, on the ground cover.</summary>
        void Line(Vector3 a, Vector3 b, float width, string mat)
        {
            var d = b - a; d.y = 0;
            if (d.magnitude < 0.01f) return;
            var n = new Vector3(-d.z, 0, d.x).normalized * (width * 0.5f);
            _cover.QuadFacing(mat, a - n, b - n, b + n, a + n, Vector3.up);
        }

        /// <summary>A bicycle on its wheels: two rings, a frame, bars and a seat. In the builder's space, along z.</summary>
        static void Bike(MeshBuilder mb, Vector3 at, float lean)
        {
            var tilt = Matrix4x4.TRS(at, Quaternion.Euler(0, 0, lean), Vector3.one);
            var keep = mb.Matrix;
            mb.Matrix = keep * tilt;
            foreach (float z in new[] { -0.52f, 0.52f })
                for (int i = 0; i < 10; i++)
                {
                    float a0 = i * Mathf.PI * 2f / 10f, a1 = (i + 1) * Mathf.PI * 2f / 10f;
                    mb.Beam("tyre", new Vector3(0, 0.34f + Mathf.Sin(a0) * 0.32f, z + Mathf.Cos(a0) * 0.32f), new Vector3(0, 0.34f + Mathf.Sin(a1) * 0.32f, z + Mathf.Cos(a1) * 0.32f), 0.035f);
                }
            mb.Beam("rust", new Vector3(0, 0.34f, -0.52f), new Vector3(0, 0.75f, 0.1f), 0.035f);
            mb.Beam("rust", new Vector3(0, 0.34f, -0.52f), new Vector3(0, 0.36f, 0.05f), 0.035f);
            mb.Beam("rust", new Vector3(0, 0.36f, 0.05f), new Vector3(0, 0.75f, 0.1f), 0.035f);
            mb.Beam("rust", new Vector3(0, 0.75f, 0.1f), new Vector3(0, 0.72f, 0.42f), 0.035f);
            mb.Beam("rust", new Vector3(0, 0.72f, 0.42f), new Vector3(0, 0.34f, 0.52f), 0.035f);
            mb.Beam("metal_dark", new Vector3(-0.24f, 0.95f, 0.45f), new Vector3(0.24f, 0.95f, 0.45f), 0.03f);
            mb.Beam("rust", new Vector3(0, 0.72f, 0.42f), new Vector3(0, 0.95f, 0.45f), 0.03f);
            mb.Box("plain_dark", new Vector3(-0.07f, 0.85f, -0.05f), new Vector3(0.07f, 0.9f, 0.2f));
            mb.Matrix = keep;
        }

        /// <summary>A collider for a dressed thing, so walkers go round it.</summary>
        void Solid(Vector3 ground, Quaternion rot, Vector3 centre, Vector3 size)
        {
            var go = new GameObject("dress");
            go.transform.SetParent(_props, false);
            go.transform.localPosition = ground;
            go.transform.localRotation = rot;
            var box = go.AddComponent<BoxCollider>();
            box.center = centre;
            box.size = size;
        }
    }
}
