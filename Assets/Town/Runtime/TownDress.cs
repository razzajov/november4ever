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
            TownPalette.Define("gravel_wet", "gravel", 2f, 0.40f, 0.39f, 0.37f);
            TownPalette.Define("pond_water", "water", 4f, 0.30f, 0.31f, 0.27f);
            TownPalette.Define("berm", "dirt", 3f, 0.42f, 0.40f, 0.36f);
            TownPalette.Define("chips", "dirt", 2f, 0.40f, 0.34f, 0.27f);
            TownPalette.Define("setts", "ashlar", 0.6f, 0.45f, 0.44f, 0.42f);
            TownPalette.Define("asphalt_dead", "asphalt", 4f, 0.40f, 0.40f, 0.39f);
            TownPalette.Define("chips_stain", "concrete_stained", 3f, 0.48f, 0.41f, 0.34f);
            TownPalette.Define("glass_dark", "glass", 2f, 0.20f, 0.22f, 0.23f);
            TownPalette.Define("brass", "metal", 2f, 0.55f, 0.47f, 0.28f);
            TownPalette.Define("wood_dark", "wood", 1.4f, 0.28f, 0.23f, 0.19f);
            TownPalette.Define("ditch_mud", "dirt", 2f, 0.22f, 0.21f, 0.18f);
            TownPalette.Define("glass_green", "plain", 2f, 0.32f, 0.42f, 0.38f);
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
                if (t.Area == "papermill") _builtBy.Add("mill_dress");
                // The forecourt's asphalt lies 5 cm over the land; the schoolyard's blacktop at the yards' level.
                float baseY = t.Area == "papermill" ? 0.05f : t.Area == "river" ? -1.0f : _curb - 0.03f;
                DressThing(t, baseY);
            }
            FeaturesBuild();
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
                case "tow_truck":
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
                    // Harlan's dam (the plan's lines.weir), a low stone weir on the ledge (evaluations W and X: a pale band,
                    // white triangles and box stones). The face is coursed stone with dark joints, the crest broken where
                    // stones are gone; over it the water runs as a dark wet sheet; at its foot a grey-white foam band with a
                    // ragged edge and streaks fading downstream; flat ledge slabs at the east end; stone abutments; the
                    // race's headgate above it in the mill bank. Local +z runs along the dam toward the mill bank, +x
                    // downstream.
                    TownPalette.Define("stone_wet", "ashlar", 1.2f, 0.36f, 0.35f, 0.33f);
                    TownPalette.Define("water_sheet", "water", 3f, 0.30f, 0.33f, 0.34f);
                    TownPalette.Define("joint_dark", "plain", 2f, 0.18f, 0.18f, 0.17f);
                    mb = Chunk(_facadeChunks, ground);
                    var origin = new Vector3(t.X, baseY, t.Z);
                    mb.Matrix = Matrix4x4.TRS(origin, rot, Vector3.one);
                    float head = t.H > 0.2f ? t.H : 1.5f, thick = t.W > 0.5f ? t.W : 4f, half = t.D * 0.5f;
                    for (float z = -half; z < half - 0.01f; z += 1.6f)
                    {
                        float z1 = Mathf.Min(half, z + 1.6f);
                        bool gone = dice.NextDouble() < 0.14;
                        float top = head + 0.06f - (gone ? LotF(dice, 0.3f, 0.6f) : LotF(dice, 0f, 0.08f));
                        // The block: a sloped downstream face in three courses.
                        mb.Box("retaining_stone", new Vector3(-thick * 0.5f, -2.0f, z), new Vector3(0.2f, top, z1));
                        for (int c = 0; c < 3; c++)
                        {
                            float y0 = -0.1f + c * top / 3f, y1 = -0.1f + (c + 1) * top / 3f, x0 = 0.2f + (2 - c) * 0.35f;
                            mb.Box("retaining_stone", new Vector3(0.2f, y0, z), new Vector3(x0 + 0.35f, y1, z1));
                            mb.QuadFacing("joint_dark", new Vector3(x0 + 0.351f, y1 - 0.04f, z), new Vector3(x0 + 0.351f, y1 - 0.04f, z1), new Vector3(x0 + 0.351f, y1, z1), new Vector3(x0 + 0.351f, y1, z), Vector3.right);
                        }
                        mb.QuadFacing("joint_dark", new Vector3(0.2f, 0f, z1 - 0.02f), new Vector3(1.25f, 0f, z1 - 0.02f), new Vector3(1.25f, top, z1 - 0.02f), new Vector3(0.2f, top, z1 - 0.02f), Vector3.forward);
                        // The water over it: a dark wet sheet from the crest to the foot.
                        mb.QuadFacing("water_sheet", new Vector3(-0.2f, top + 0.05f, z), new Vector3(-0.2f, top + 0.05f, z1), new Vector3(1.6f, 0.06f, z1), new Vector3(1.6f, 0.06f, z), new Vector3(1, 1.2f, 0));
                    }
                    // The foam band at the foot, one ragged strip with streaks fading downstream, laid in a few long pieces.
                    for (float z = -half; z < half - 0.01f; z += 6f)
                    {
                        float z1 = Mathf.Min(half, z + 6f), len = LotF(dice, 6f, 9f);
                        mb.Panel("wear_foam", new Vector3(1.4f, 0.04f, z1), new Vector3(1.4f, 0.04f, z), new Vector3(1.4f + len, 0.035f, z), new Vector3(1.4f + len, 0.035f, z1));
                    }
                    // Ledge slabs at the east end, where the rock shows below the dam.
                    for (int k = 0; k < 6; k++)
                    {
                        float sz = half - LotF(dice, 1f, 9f), sx = LotF(dice, 2f, 10f);
                        mb.Box("stone_wet", new Vector3(sx, -0.3f, sz), new Vector3(sx + LotF(dice, 1.5f, 3.5f), LotF(dice, 0.05f, 0.2f), sz + LotF(dice, 1f, 2.5f)));
                    }
                    foreach (float s in new[] { -1f, 1f })
                        mb.Box("retaining_stone", new Vector3(-thick * 0.5f - 1f, -2.0f, s > 0 ? half - 0.5f : -half - 2.5f), new Vector3(1.6f, head + 1.0f, s > 0 ? half + 2.5f : -half + 0.5f));
                    float zi = half + 1.2f;
                    mb.Box("retaining_stone", new Vector3(-9.0f, -1f, zi - 0.5f), new Vector3(-8.4f, head + 2.0f, zi + 0.8f));
                    mb.Box("retaining_stone", new Vector3(-4.6f, -1f, zi - 0.5f), new Vector3(-4.0f, head + 2.0f, zi + 0.8f));
                    mb.Box("retaining_stone", new Vector3(-9.0f, head + 2.0f, zi - 0.5f), new Vector3(-4.0f, head + 2.5f, zi + 0.8f));
                    mb.Box("wood_dark", new Vector3(-8.4f, head + 0.6f, zi - 0.05f), new Vector3(-4.6f, head + 1.8f, zi + 0.05f));
                    mb.Box("rust", new Vector3(-6.6f, head + 1.8f, zi - 0.08f), new Vector3(-6.4f, head + 2.5f, zi + 0.08f));
                    for (float x = -8.3f; x < -4.7f; x += 0.25f) mb.Beam("metal_dark", new Vector3(x, -0.6f, zi - 0.6f), new Vector3(x, head + 0.4f, zi - 0.35f), 0.03f);
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "flagpole_bare":
                {
                    // The mill's flagpole by the gate: no flag since 1999, the halyard hanging, the truck rusted.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Prism("concrete_old", Vector3.zero, 0.55f, 0.25f, 8, 0.5f);
                    mb.Prism("steel_dull", new Vector3(0, 0.25f, 0), 0.08f, 10f, 8, 0.045f);
                    mb.Prism("rust", new Vector3(0, 10.25f, 0), 0.1f, 0.18f, 6, 0.03f);
                    mb.Beam("wire", new Vector3(0.06f, 0.4f, 0), new Vector3(0.09f, 10.1f, 0.05f), 0.01f);
                    mb.Beam("wire", new Vector3(0.06f, 0.4f, 0), new Vector3(0.5f, 2.2f, 0.3f), 0.01f);
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "chained_gates":
                {
                    // The mill gates across the end of Mill Street (evaluations W and X: they read as a grey board wall): two
                    // leaves of steel tube and chain link, shut, so the yard and the stack's foot show through them, between
                    // brick piers with stone caps; a heavy chain round the meeting stiles and its padlock; the company's
                    // name on a board across the top, its letters going.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        mb.Box("brick_red", new Vector3(-0.45f, 0, s * hd - 0.45f), new Vector3(0.45f, 3.2f, s * hd + 0.45f));
                        mb.Box("concrete_old", new Vector3(-0.55f, 3.2f, s * hd - 0.55f), new Vector3(0.55f, 3.4f, s * hd + 0.55f));
                        float z0 = s * (hd - 0.45f), z1 = s * 0.05f;
                        float zl = Mathf.Min(z0, z1), zh = Mathf.Max(z0, z1);
                        mb.Beam("steel_dull", new Vector3(0, 0.1f, z0), new Vector3(0, 0.1f, z1), 0.05f);
                        mb.Beam("steel_dull", new Vector3(0, 2.3f, z0), new Vector3(0, 2.3f, z1), 0.05f);
                        mb.Beam("steel_dull", new Vector3(0, 0.1f, z1), new Vector3(0, 2.3f, z1), 0.06f);
                        mb.Beam("steel_dull", new Vector3(0, 0.1f, z0), new Vector3(0, 2.3f, z1), 0.035f);
                        mb.Panel("chainlink", new Vector3(0, 0.1f, zl), new Vector3(0, 0.1f, zh), new Vector3(0, 2.3f, zh), new Vector3(0, 2.3f, zl), (zh - zl) / 1.2f, 2f);
                        mb.Panel("chainlink", new Vector3(0, 0.1f, zh), new Vector3(0, 0.1f, zl), new Vector3(0, 2.3f, zl), new Vector3(0, 2.3f, zh), (zh - zl) / 1.2f, 2f);
                    }
                    for (int k = 0; k < 7; k++) mb.Box("metal_dark", new Vector3(-0.12f, 0.9f + k * 0.1f, -0.18f), new Vector3(0.12f, 0.97f + k * 0.1f, 0.18f));   // the chain, wound round
                    mb.Box("brass", new Vector3(-0.2f, 0.62f, -0.08f), new Vector3(-0.1f, 0.9f, 0.08f));                                                            // the padlock
                    mb.Box("wood_dark", new Vector3(-0.1f, 3.5f, -hd), new Vector3(0.1f, 4.3f, hd));                                                                // the name board
                    mb.Matrix = Matrix4x4.identity;
                    var holder = new GameObject("mill_gate_board"); holder.transform.SetParent(_props, false);
                    holder.transform.localPosition = ground + rot * new Vector3(0.13f, 3.9f, 0); holder.transform.localRotation = rot * Quaternion.Euler(0, 90f, 0);
                    Sign(holder.transform, new SignLabel { Text = "HARL N PAPER CO PANY", Position = Vector3.zero, Height = 0.5f, MaxWidth = t.D - 1f, Color = new Color(0.72f, 0.70f, 0.62f), Yaw = 0f });
                    Solid(ground, rot, new Vector3(0, 1.3f, 0), new Vector3(0.3f, 2.6f, t.D));
                    return;
                }
                case "faded_bays":
                {
                    // The bay lines of the car park, nearly gone: grey on grey, more of each line missing than left.
                    TownPalette.Define("paint_faded", "plain", 2f, 0.52f, 0.52f, 0.50f);
                    float y = baseY + TownTerrain.Height(t.X, t.Z) + 0.012f;
                    var c = new Vector3(t.X, y, t.Z);
                    int bays = Mathf.Max(1, Mathf.RoundToInt(t.D / 2.6f));
                    for (int i = 0; i <= bays; i++)
                    {
                        if (dice.NextDouble() < 0.45) continue;
                        var p = c + fwd * (-hd + i * t.D / bays);
                        float a0 = LotF(dice, -hw, 0f), a1 = LotF(dice, 0f, hw);
                        Line(p + right * a0, p + right * a1, 0.09f, "paint_faded");
                    }
                    return;
                }
                case "toppled_pole":
                {
                    // A light pole down: its stump in the base, the column lying across the bays, the lamp head smashed.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Prism("concrete_old", Vector3.zero, 0.4f, 0.5f, 8, 0.36f);
                    mb.Prism("steel_dull", new Vector3(0, 0.5f, 0), 0.12f, 0.35f, 8, 0.11f);
                    mb.Beam("steel_dull", new Vector3(0.1f, 0.18f, 0.3f), new Vector3(0.2f, 0.14f, t.D), 0.11f);
                    mb.Box("metal_dark", new Vector3(-0.3f, 0, t.D - 0.2f), new Vector3(0.6f, 0.3f, t.D + 0.5f));
                    for (int k = 0; k < 6; k++) mb.BoxAt("glass", LotF(dice, -0.8f, 1.2f), 0, t.D + LotF(dice, -0.5f, 1.2f), 0.12f, 0.02f, 0.1f);
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "pickup":
                case "car_flat":
                {
                    // The few vehicles a dead works still has, each with its reason in the data: the security contractor's
                    // pickup; a car left on four flat tyres, sunk a hand and down at one corner.
                    var keep = _rng; _rng = dice;
                    try
                    {
                        if (t.Kind == "pickup") _forcePrefab = _kit != null ? (_kit.Piece("car_13") ?? KitPrefabNamed("car_3")) : null;
                        var made = Prop("car", pos, t.Yaw - 90f, null, true);
                        if (made != null && t.Kind == "car_flat") made.name = "car_flat";
                    }
                    finally { _forcePrefab = null; _rng = keep; }
                    return;
                }
                case "tyres":
                    OwnProp("tyre_stack", pos, t.Yaw, null, true, dice);
                    return;
                case "rail_line":
                {
                    // The siding's rails still down in the weeds, rusted, the ties rotting; following the plan's line.
                    if (t.Pts == null || t.Pts.Count < 2) return;
                    for (int i = 0; i + 1 < t.Pts.Count; i++)
                    {
                        var a = new Vector3(t.Pts[i][0], 0, t.Pts[i][1]); var b = new Vector3(t.Pts[i + 1][0], 0, t.Pts[i + 1][1]);
                        var dir = (b - a); float len = dir.magnitude; if (len < 0.5f) continue; dir /= len;
                        var n = Vector3.Cross(Vector3.up, dir);
                        for (float u = 0; u < len; u += 3f)
                        {
                            float u1 = Mathf.Min(len, u + 3f);
                            Vector3 p0 = a + dir * u, p1 = a + dir * u1;
                            p0.y = _curb - 0.03f + TownTerrain.Height(p0.x, p0.z); p1.y = _curb - 0.03f + TownTerrain.Height(p1.x, p1.z);
                            var mbR = Chunk(_propChunks, p0);
                            foreach (float s in new[] { -0.72f, 0.72f }) mbR.Beam("rust", p0 + n * s + Vector3.up * 0.18f, p1 + n * s + Vector3.up * 0.18f, 0.07f);
                            for (float v = u; v < u1; v += 0.65f)
                            {
                                var q = a + dir * v; q.y = _curb - 0.03f + TownTerrain.Height(q.x, q.z);
                                if (dice.NextDouble() < 0.12) continue;                     // a tie rotted out
                                mbR.Beam("wood_dark", q - n * 1.25f + Vector3.up * 0.07f, q + n * 1.25f + Vector3.up * 0.07f, 0.12f);
                            }
                        }
                    }
                    return;
                }
                case "boxcar_left":
                {
                    // The one boxcar left on the siding (evaluations W and X: the kit's mesh came out crumpled): a plain
                    // 40 ft car in faded boxcar red, ribbed sides, a sliding door half open, the roof walk, two trucks.
                    TownPalette.Define("boxcar_red", "metal", 2f, 0.40f, 0.22f, 0.17f);
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground + Vector3.up * 0.2f, rot, Vector3.one);
                    float L = 6.4f;
                    mb.Box("boxcar_red", new Vector3(-1.45f, 1.1f, -L), new Vector3(1.45f, 4.1f, L));
                    for (float z = -L + 0.6f; z < L; z += 1.2f) foreach (float s in new[] { -1f, 1f }) mb.Box("boxcar_red", new Vector3(s * 1.45f - 0.04f, 1.1f, z - 0.05f), new Vector3(s * 1.45f + 0.04f, 4.1f, z + 0.05f));
                    mb.Box("roof", new Vector3(-1.55f, 4.1f, -L - 0.05f), new Vector3(1.55f, 4.25f, L + 0.05f));
                    mb.Box("wood_dark", new Vector3(-0.3f, 4.25f, -L), new Vector3(0.3f, 4.32f, L));
                    mb.Box("char", new Vector3(1.46f, 1.2f, -0.9f), new Vector3(1.47f, 3.6f, 0.4f));                       // the door gap, dark inside
                    mb.Box("boxcar_red", new Vector3(1.5f, 1.15f, 0.4f), new Vector3(1.56f, 3.7f, 2.3f));                   // the door slid back
                    foreach (float z in new[] { -L + 1.6f, L - 1.6f })
                    {
                        mb.Box("metal_dark", new Vector3(-1.2f, 0.45f, z - 1.2f), new Vector3(1.2f, 1.1f, z + 1.2f));
                        foreach (float s in new[] { -0.72f, 0.72f }) foreach (float dz in new[] { -0.85f, 0.85f })
                            mb.Prism("metal_dark", new Vector3(s, 0f, z + dz), 0.42f, 0.12f, 10);
                    }
                    mb.Matrix = Matrix4x4.identity;
                    Solid(ground, rot, new Vector3(0, 2.2f, 0), new Vector3(3f, 4.3f, L * 2f));
                    return;
                }
                case "fence_flap":
                {
                    // The hole in the mill fence by the footbridge: the chain link cut at a post and peeled back.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Panel("chainlink", new Vector3(-1.1f, 0.05f, 0), new Vector3(-0.2f, 0.05f, 0.9f), new Vector3(-0.3f, 1.6f, 0.7f), new Vector3(-1.1f, 2.3f, 0), 1f, 2f);
                    mb.Panel("chainlink", new Vector3(-0.2f, 0.05f, 0.9f), new Vector3(-1.1f, 0.05f, 0), new Vector3(-1.1f, 2.3f, 0), new Vector3(-0.3f, 1.6f, 0.7f), 1f, 2f);
                    mb.QuadFacing("worn", new Vector3(-1.2f, 0.02f, -2.5f), new Vector3(1.2f, 0.02f, -2.5f), new Vector3(1.2f, 0.02f, 2.5f), new Vector3(-1.2f, 0.02f, 2.5f), Vector3.up);
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "river_stone":
                {
                    // A stone half sunk in the shallow water below the dam: rounded, wet and dark, a lick of foam above it.
                    mb = Chunk(_facadeChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(new Vector3(t.X, baseY, t.Z), rot, Vector3.one);
                    mb.Prism("stone_wet", new Vector3(0, -0.35f, 0), hw, LotF(dice, 0.4f, 0.55f), 7, hw * 0.75f);
                    mb.Prism("stone_wet", new Vector3(0, 0.05f + LotF(dice, 0f, 0.1f), 0), hw * 0.75f, LotF(dice, 0.08f, 0.2f), 7, hw * 0.3f);
                    mb.Panel("wear_foam", new Vector3(-hw * 1.3f, 0.03f, -hd * 1.4f), new Vector3(hw * 1.3f, 0.03f, -hd * 1.4f), new Vector3(hw * 1.3f, 0.03f, hd * 0.2f), new Vector3(-hw * 1.3f, 0.03f, hd * 0.2f));
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "headwater":
                case "gravel_bar":
                case "chip_pad":
                case "settling_pond":
                {
                    // Flat shapes given as a polygon: the mill pond held up behind the weir (its water stands H over the
                    // river below), a gravel bar on the inside of the bend, a settling pond's still water in its berm.
                    if (t.Pts == null || t.Pts.Count < 3) return;
                    string m = t.Kind == "gravel_bar" ? "gravel_wet" : t.Kind == "chip_pad" ? "chips" : t.Kind == "settling_pond" ? "pond_water" : "water";
                    float y = t.Kind == "headwater" ? baseY + t.H : t.Kind == "gravel_bar" ? baseY + 0.06f : t.Kind == "chip_pad" ? _curb + 0.02f + TownTerrain.Height(t.X, t.Z) : _curb - 0.03f + TownTerrain.Height(t.X, t.Z) + t.H;
                    var c0 = Vector3.zero;
                    foreach (var q in t.Pts) c0 += new Vector3(q[0], y, q[1]);
                    c0 /= t.Pts.Count;
                    mb = Chunk(_facadeChunks, c0);
                    for (int i = 0; i < t.Pts.Count; i++)
                    {
                        var a = t.Pts[i]; var b = t.Pts[(i + 1) % t.Pts.Count];
                        mb.TriFacing(m, c0, new Vector3(a[0], y, a[1]), new Vector3(b[0], y, b[1]), Vector3.up);
                    }
                    if (t.Kind == "settling_pond")
                        for (int i = 0; i < t.Pts.Count; i++)
                        {
                            // The berm round it: a low bank of grey fill a metre wide, a little over the water.
                            var a = t.Pts[i]; var b = t.Pts[(i + 1) % t.Pts.Count];
                            var A = new Vector3(a[0], 0, a[1]); var B = new Vector3(b[0], 0, b[1]);
                            var n = Vector3.Cross(Vector3.up, B - A).normalized;
                            if (Vector3.Dot(n, A - c0) < 0) n = -n;
                            float ga = _curb - 0.03f + TownTerrain.Height(A.x, A.z), gb = _curb - 0.03f + TownTerrain.Height(B.x, B.z);
                            mb.QuadFacing("berm", A + Vector3.up * (y - 0.05f), B + Vector3.up * (y - 0.05f), B + n * 1.2f + Vector3.up * (gb + 0.6f), A + n * 1.2f + Vector3.up * (ga + 0.6f), Vector3.up - n);
                            mb.QuadFacing("berm", A + n * 1.2f + Vector3.up * (ga + 0.6f), B + n * 1.2f + Vector3.up * (gb + 0.6f), B + n * 2.6f + Vector3.up * gb, A + n * 2.6f + Vector3.up * ga, Vector3.up + n);
                        }
                    return;
                }
                case "bank_path":
                {
                    // A path worn along the top of the mill's bank by the men who fish below the weir: bare earth a
                    // pace wide, wandering, through the grass.
                    if (t.Pts == null || t.Pts.Count < 2) return;
                    for (int i = 0; i + 1 < t.Pts.Count; i++)
                    {
                        var a = new Vector3(t.Pts[i][0], 0, t.Pts[i][1]); var b = new Vector3(t.Pts[i + 1][0], 0, t.Pts[i + 1][1]);
                        a.y = _curb - 0.03f + TownTerrain.Height(a.x, a.z) + 0.03f; b.y = _curb - 0.03f + TownTerrain.Height(b.x, b.z) + 0.03f;
                        var n = Vector3.Cross(Vector3.up, b - a).normalized * LotF(dice, 0.35f, 0.55f);
                        _cover.QuadFacing("worn", a - n, b - n, b + n, a + n, Vector3.up);
                    }
                    return;
                }
                case "bank_seat":
                {
                    // The hidden place on the mill side: a slab of the old pump house's footing to sit on above the
                    // tailrace, a crate and a bucket left by it, cigarette-end ground.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("concrete_old", new Vector3(-hw, -0.4f, -hd), new Vector3(hw, 0.45f, hd));
                    mb.Box("block_grey", new Vector3(-hw, 0.45f, hd - 0.3f), new Vector3(hw * 0.4f, 1.0f, hd));
                    mb.Box("wood", new Vector3(hw + 0.3f, 0, -0.25f), new Vector3(hw + 0.8f, 0.4f, 0.25f));
                    mb.Prism("metal_dark", new Vector3(-hw - 0.4f, 0, 0.2f), 0.14f, 0.3f, 7, 0.16f);
                    mb.QuadFacing("worn", new Vector3(-hw - 1.2f, 0.02f, -hd - 1.2f), new Vector3(hw + 1.2f, 0.02f, -hd - 1.2f), new Vector3(hw + 1.2f, 0.02f, -hd), new Vector3(-hw - 1.2f, 0.02f, -hd), Vector3.up);
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "rail_spur":
                {
                    // A siding set into the forecourt's paving, rails flush, running to the loading door; a boxcar left on it.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    foreach (float s in new[] { -0.72f, 0.72f }) mb.Box("metal_dark", new Vector3(s - 0.04f, 0f, -hd), new Vector3(s + 0.04f, 0.04f, hd));
                    for (float z = -hd; z < hd; z += 3f) mb.Box("concrete_old", new Vector3(-1.1f, 0.0f, z), new Vector3(1.1f, 0.015f, z + 0.25f));
                    mb.Matrix = Matrix4x4.identity;
                    var keepR = _rng; _rng = dice;
                    try { Prop("boxcar", pos + rot * new Vector3(0, 0, hd * 0.2f), t.Yaw - 90f, null, true); }
                    finally { _rng = keepR; }
                    return;
                }
                case "cover_tris":
                {
                    // Ground laid over the field's own: the rough verge between Lowell and the hedgerow, triangle by triangle.
                    if (t.Pts == null) return;
                    string m = string.IsNullOrEmpty(t.Mat) ? "rough_grass" : t.Mat;
                    // Each triangle split until no side is over 3 m, every corner on the ground (evaluation V: long
                    // triangles bridged the land and cut hedgerow trunks and fence posts in two).
                    for (int i = 0; i + 2 < t.Pts.Count; i += 3)
                        GroundTri(m, new Vector2(t.Pts[i][0], t.Pts[i][1]), new Vector2(t.Pts[i + 1][0], t.Pts[i + 1][1]), new Vector2(t.Pts[i + 2][0], t.Pts[i + 2][1]), 0);
                    return;
                }
                case "ditch":
                case "farm_lane":
                {
                    // A ditch along the field's road side, dark and wet at the bottom with dead grass over its lips; or the
                    // farm lane out across the field, two ruts with the grass standing between.
                    if (t.Pts == null || t.Pts.Count < 2) return;
                    for (int i = 0; i + 1 < t.Pts.Count; i++)
                    {
                        var a = new Vector3(t.Pts[i][0], 0, t.Pts[i][1]); var b = new Vector3(t.Pts[i + 1][0], 0, t.Pts[i + 1][1]);
                        a.y = _curb - 0.03f + TownTerrain.Height(a.x, a.z) + 0.045f; b.y = _curb - 0.03f + TownTerrain.Height(b.x, b.z) + 0.045f;
                        var n = Vector3.Cross(Vector3.up, b - a).normalized;
                        if (t.Kind == "ditch")
                        {
                            _cover.QuadFacing("ditch_mud", a - n * 0.45f, b - n * 0.45f, b + n * 0.45f, a + n * 0.45f, Vector3.up);
                            _cover.QuadFacing("weeds", a - n * 1.2f, b - n * 1.2f, b - n * 0.45f, a - n * 0.45f, Vector3.up);
                            _cover.QuadFacing("weeds", a + n * 0.45f, b + n * 0.45f, b + n * 1.2f, a + n * 1.2f, Vector3.up);
                        }
                        else
                        {
                            _cover.QuadFacing("worn", a - n * 1.5f, b - n * 1.5f, b + n * 1.5f, a + n * 1.5f, Vector3.up);
                            foreach (float s in new[] { -0.8f, 0.8f })
                                _cover.QuadFacing("rut_dirt", a + n * (s - 0.18f) + Vector3.up * 0.004f, b + n * (s - 0.18f) + Vector3.up * 0.004f, b + n * (s + 0.18f) + Vector3.up * 0.004f, a + n * (s + 0.18f) + Vector3.up * 0.004f, Vector3.up);
                        }
                    }
                    return;
                }
                case "telegraph_pole":
                {
                    // The branch line's telegraph poles along the top of its bank: the line long dead, the crossarms
                    // still on, a few out of true, against the sky from the foot of Pell.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot * Quaternion.Euler(t.Lean, 0, t.Lean * 0.4f), Vector3.one);
                    mb.Prism("pole_wood", Vector3.zero, 0.14f, 8.5f, 6, 0.1f);
                    mb.Box("pole_wood", new Vector3(-0.06f, 7.6f, -1.1f), new Vector3(0.06f, 7.75f, 1.1f));
                    mb.Box("pole_wood", new Vector3(-0.06f, 6.9f, -0.8f), new Vector3(0.06f, 7.02f, 0.8f));
                    for (int k = -2; k <= 2; k++) mb.Box("glass_green", new Vector3(-0.04f, 7.75f, k * 0.45f - 0.04f), new Vector3(0.04f, 7.88f, k * 0.45f + 0.04f));
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "culvert":
                {
                    // Where Tanner Run goes under the old branch bank: a stone arch in a concrete headwall, black inside,
                    // a trickle of water out of it and a grate half off.
                    mb = Chunk(_facadeChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("retaining_concrete", new Vector3(-hw, -0.3f, -0.4f), new Vector3(-1.1f, 2.6f, 0.4f));
                    mb.Box("retaining_concrete", new Vector3(1.1f, -0.3f, -0.4f), new Vector3(hw, 2.6f, 0.4f));
                    mb.Box("retaining_concrete", new Vector3(-1.1f, 1.7f, -0.4f), new Vector3(1.1f, 2.6f, 0.4f));
                    mb.Box("retaining_concrete", new Vector3(-hw - 0.1f, 2.6f, -0.45f), new Vector3(hw + 0.1f, 2.8f, 0.45f));
                    mb.QuadFacing("char", new Vector3(-1.1f, -0.2f, 0.3f), new Vector3(1.1f, -0.2f, 0.3f), new Vector3(1.1f, 1.7f, 0.3f), new Vector3(-1.1f, 1.7f, 0.3f), Vector3.back);
                    mb.QuadFacing("water_dark", new Vector3(-0.9f, 0.02f, -6f), new Vector3(0.9f, 0.02f, -6f), new Vector3(0.9f, 0.02f, 0.3f), new Vector3(-0.9f, 0.02f, 0.3f), Vector3.up);
                    for (float x = -1.0f; x < 1.05f; x += 0.2f) mb.Beam("rust", new Vector3(x, -0.1f, -0.45f), new Vector3(x + 0.1f, 1.2f, -0.6f), 0.025f);
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "chalk":
                {
                    // Chalk on the blacktop by the door: loops, a sun, names, in pink, blue and yellow, half washed out.
                    TownPalette.Define("chalk_pink", "plain", 2f, 0.78f, 0.62f, 0.66f);
                    TownPalette.Define("chalk_blue", "plain", 2f, 0.58f, 0.66f, 0.78f);
                    TownPalette.Define("chalk_yellow", "plain", 2f, 0.80f, 0.76f, 0.56f);
                    string[] cols = { "chalk_pink", "chalk_blue", "chalk_yellow" };
                    var c = new Vector3(t.X, baseY + TownTerrain.Height(t.X, t.Z) + 0.014f, t.Z);
                    for (int k = 0; k < 7; k++)
                    {
                        string col = cols[k % 3];
                        Vector3 a = c + new Vector3(LotF(dice, -hw, hw), 0, LotF(dice, -hd, hd)), prev = a;
                        float ang = LotF(dice, 0f, 6.28f), r0 = LotF(dice, 0.2f, 0.6f);
                        for (int j = 1; j <= 8; j++)
                        {
                            var next = a + new Vector3(Mathf.Cos(ang + j * 0.8f) * r0, 0, Mathf.Sin(ang + j * 0.8f) * r0) * (k % 2 == 0 ? 1f : j / 8f);
                            Line(prev, next, 0.05f, col);
                            prev = next;
                        }
                    }
                    return;
                }
                case "crack_run":
                {
                    var c = new Vector3(t.X, baseY + TownTerrain.Height(t.X, t.Z) + 0.016f, t.Z);
                    Vector3 prev = c - fwd * hd;
                    for (int j = 1; j <= 10; j++)
                    {
                        var next = c - fwd * hd + fwd * (t.D * j / 10f) + right * LotF(dice, -0.25f, 0.25f);
                        Line(prev, next, 0.025f, "crack");
                        if (j % 3 == 0) Line(next, next + right * LotF(dice, 0.2f, 0.45f), 0.04f, "weeds");
                        prev = next;
                    }
                    return;
                }
                case "worn_patch":
                {
                    // The blacktop worn through to dirt under a hoop, where everyone stands.
                    var c = new Vector2(t.X, t.Z) + new Vector2(fwd.x, fwd.z) * 2.2f;
                    LotBlob("worn", c, hw, hd * 0.6f, t.Yaw * Mathf.Deg2Rad, dice, baseY + TownTerrain.Height(t.X, t.Z) + 0.013f, 0.3f);
                    return;
                }
                case "leaf_strip":
                {
                    // Leaves banked along the fence foot.
                    var a = new Vector3(t.X, baseY + TownTerrain.Height(t.X, t.Z) + 0.015f, t.Z);
                    var b = a + fwd * t.D;
                    _cover.QuadFacing("leaves", a, b, b + right * t.W, a + right * t.W * LotF(dice, 0.5f, 1.2f), Vector3.up);
                    _cover.QuadFacing("leaves", a - right * t.W * 0.4f, b - right * t.W * LotF(dice, 0.2f, 0.6f), b, a, Vector3.up);
                    return;
                }
                case "rock_outcrop":
                {
                    // The rock bank showing through: a few grey slabs tilted with the slope.
                    mb = Chunk(_propChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot * Quaternion.Euler(LotF(dice, -18f, -8f), 0, LotF(dice, -6f, 6f)), Vector3.one);
                    mb.Box("retaining_stone", new Vector3(-hw, -0.4f, -hd), new Vector3(hw, LotF(dice, 0.3f, 0.7f), hd));
                    mb.Box("retaining_stone", new Vector3(-hw * 0.5f, 0.2f, -hd * 0.4f), new Vector3(hw * 0.6f, LotF(dice, 0.6f, 1.0f), hd * 0.5f));
                    mb.Matrix = Matrix4x4.identity;
                    return;
                }
                case "bank_steps":
                {
                    // The church steps up the park bank: concrete treads following the slope, a pipe rail up one side.
                    if (t.Pts == null || t.Pts.Count < 2) return;
                    var a = new Vector2(t.Pts[0][0], t.Pts[0][1]); var b = new Vector2(t.Pts[1][0], t.Pts[1][1]);
                    float len = (b - a).magnitude; var dir = (b - a) / len; var nrm = new Vector2(-dir.y, dir.x);
                    mb = Chunk(_propChunks, new Vector3(a.x, 0, a.y));
                    float hw2 = t.W * 0.5f;
                    for (float s = 0; s < len; s += 0.33f)
                    {
                        var p = a + dir * s; var q = a + dir * Mathf.Min(len, s + 0.33f);
                        float gy = _curb - 0.03f + TownTerrain.Height(p.x, p.y), gq = _curb - 0.03f + TownTerrain.Height(q.x, q.y);
                        float top = Mathf.Max(gy, gq) + 0.05f;
                        mb.Box("concrete_old", new Vector3(Mathf.Min(p.x, q.x) - hw2, Mathf.Min(gy, gq) - 0.4f, Mathf.Min(p.y, q.y)), new Vector3(Mathf.Max(p.x, q.x) + hw2, top, Mathf.Max(p.y, q.y)));
                    }
                    for (float s = 0; s < len; s += 2f)
                    {
                        var p = a + dir * s + nrm * hw2;
                        float gy = _curb - 0.03f + TownTerrain.Height(p.x, p.y);
                        mb.Beam("rust", new Vector3(p.x, gy, p.y), new Vector3(p.x, gy + 0.95f, p.y), 0.03f);
                    }
                    var ra = a + nrm * hw2; var rb = b + nrm * hw2;
                    mb.Beam("rust", new Vector3(ra.x, _curb + TownTerrain.Height(ra.x, ra.y) + 0.92f, ra.y), new Vector3(rb.x, _curb + TownTerrain.Height(rb.x, rb.y) + 0.92f, rb.y), 0.03f);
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
                    // The gatehouse and time office, dark since 1999: two sides boarded, the third's glass dark and broken.
                    mb = Chunk(_facadeChunks, ground);
                    mb.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                    mb.Box("block", new Vector3(-hw, 0, -hd), new Vector3(hw, 1.0f, hd));
                    mb.Box("siding_white", new Vector3(-hw, 2.3f, -hd), new Vector3(hw, 2.6f, hd));
                    foreach (float x in new[] { -hw, hw }) foreach (float z in new[] { -hd, hd }) mb.Box("trim", new Vector3(x - 0.06f, 1.0f, z - 0.06f), new Vector3(x + 0.06f, 2.3f, z + 0.06f));
                    mb.Box("plywood_old", new Vector3(-hw + 0.06f, 1.0f, hd - 0.03f), new Vector3(hw - 0.06f, 2.3f, hd));      // boarded since 1999
                    mb.Box("plywood_old", new Vector3(-hw, 1.0f, -hd + 0.06f), new Vector3(-hw + 0.03f, 2.3f, hd - 0.06f));
                    mb.Box("glass_dark", new Vector3(hw - 0.03f, 1.0f, -hd + 0.06f), new Vector3(hw, 2.3f, hd - 0.06f));      // one side still glazed, dark, cracked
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
            {
                // Anything a yard can have (riprap, rubble, scrub, a sign) is built as the yards build it.
                var spec = new LotItemSpec { Kind = t.Kind, X = t.X, Z = t.Z, W = t.W, D = t.D, Yaw = t.Yaw, H = t.H };
                var mbY = Chunk(_propChunks, ground);
                mbY.Matrix = Matrix4x4.TRS(ground, rot, Vector3.one);
                Vector3 sizeY;
                bool knownY = YardThings.Build(mbY, spec, _alleyLot, dice, out sizeY);
                mbY.Matrix = Matrix4x4.identity;
                if (knownY) return;
            }
            Debug.LogWarning("Town: no dressing for '" + t.Kind + "' in " + t.Area + ". It is left out.");
        }

        /// <summary>A ground triangle laid on the land: split in four until its sides are 3 m or less.</summary>
        void GroundTri(string mat, Vector2 a, Vector2 b, Vector2 c, int depth)
        {
            float l = Mathf.Max((a - b).sqrMagnitude, Mathf.Max((b - c).sqrMagnitude, (c - a).sqrMagnitude));
            if (l > 9f && depth < 9)
            {
                Vector2 ab = (a + b) * 0.5f, bc = (b + c) * 0.5f, ca = (c + a) * 0.5f;
                GroundTri(mat, a, ab, ca, depth + 1); GroundTri(mat, ab, b, bc, depth + 1); GroundTri(mat, ca, bc, c, depth + 1); GroundTri(mat, ab, bc, ca, depth + 1);
                return;
            }
            System.Func<Vector2, Vector3> P = q => new Vector3(q.x, _curb - 0.03f + TownTerrain.Height(q.x, q.y) + 0.03f, q.y);
            _cover.TriFacing(mat, P(a), P(b), P(c), Vector3.up);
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
