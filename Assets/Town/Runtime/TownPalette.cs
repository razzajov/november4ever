using System;
using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Every surface in the grey-box town: a desaturated tint over a tiny generated texture.
    /// Small textures, bilinear blur and no specular are the 2008 look, so nothing here is above 256 px.
    /// </summary>
    public sealed class TownPalette
    {
        struct Def
        {
            public string Tex; public float Tile; public Color Color;
            public Def(string tex, float tile, float r, float g, float b) { Tex = tex; Tile = tile; Color = new Color(r, g, b, 1); }
        }

        static readonly Dictionary<string, Def> Defs = new Dictionary<string, Def>
        {
            { "asphalt", new Def("asphalt", 4f, 0.30f, 0.30f, 0.31f) },
            { "road_line", new Def("plain", 2f, 0.66f, 0.63f, 0.48f) },
            { "concrete", new Def("slab", 3f, 0.62f, 0.62f, 0.60f) },
            // Sidewalks by district: the core's kept slab, the Flats' older grey, Ridge's mossy slab, the rail side's tarmac.
            { "sidewalk_flats", new Def("slab", 3f, 0.54f, 0.54f, 0.51f) },
            { "sidewalk_ridge", new Def("slab", 2.6f, 0.53f, 0.55f, 0.50f) },
            { "sidewalk_rail", new Def("asphalt", 4f, 0.38f, 0.38f, 0.38f) },
            { "blacktop_worn", new Def("asphalt", 4f, 0.36f, 0.36f, 0.36f) },
            { "curb", new Def("stucco", 3f, 0.68f, 0.68f, 0.66f) },
            { "ground", new Def("grass", 4f, 0.40f, 0.41f, 0.33f) },
            { "dirt", new Def("dirt", 4f, 0.44f, 0.39f, 0.33f) },
            { "gravel", new Def("gravel", 3f, 0.52f, 0.49f, 0.45f) },
            { "water", new Def("water", 8f, 0.25f, 0.30f, 0.32f) },

            { "brick_red", new Def("brick", 2.4f, 0.56f, 0.36f, 0.31f) },
            { "brick_brown", new Def("brick", 2.4f, 0.47f, 0.38f, 0.32f) },
            { "brick_tan", new Def("brick", 2.4f, 0.66f, 0.58f, 0.47f) },
            { "brick_grey", new Def("brick", 2.4f, 0.54f, 0.52f, 0.50f) },
            { "siding_cream", new Def("siding", 1.8f, 0.76f, 0.74f, 0.65f) },
            { "siding_grey", new Def("siding", 1.8f, 0.62f, 0.64f, 0.64f) },
            { "siding_green", new Def("siding", 1.8f, 0.53f, 0.58f, 0.51f) },
            { "siding_blue", new Def("siding", 1.8f, 0.53f, 0.60f, 0.66f) },
            { "siding_white", new Def("siding", 1.8f, 0.82f, 0.82f, 0.80f) },
            { "stucco", new Def("stucco", 3f, 0.70f, 0.66f, 0.58f) },
            { "stone", new Def("ashlar", 2.4f, 0.62f, 0.61f, 0.58f) },

            { "trim", new Def("plain", 2f, 0.80f, 0.80f, 0.77f) },
            { "trim_dark", new Def("plain", 2f, 0.24f, 0.24f, 0.25f) },
            { "glass", new Def("glass", 2f, 0.30f, 0.35f, 0.38f) },
            { "glass_blind", new Def("blind", 1f, 0.66f, 0.64f, 0.57f) },
            { "plywood", new Def("wood", 1.4f, 0.60f, 0.49f, 0.35f) },
            { "plywood_old", new Def("wood", 1.4f, 0.43f, 0.40f, 0.36f) },
            { "plywood_grey", new Def("wood", 1.4f, 0.42f, 0.41f, 0.38f) },
            { "asphalt_patch", new Def("asphalt", 4f, 0.22f, 0.22f, 0.23f) },
            { "leaf", new Def("plain", 2f, 0.44f, 0.33f, 0.20f) },
            { "leaf_dark", new Def("plain", 2f, 0.30f, 0.24f, 0.17f) },
            { "door", new Def("wood", 1.4f, 0.33f, 0.26f, 0.21f) },
            { "door_green", new Def("plain", 2f, 0.24f, 0.33f, 0.28f) },
            { "roof", new Def("shingle", 1.6f, 0.30f, 0.29f, 0.29f) },
            { "roof_brown", new Def("shingle", 1.6f, 0.34f, 0.30f, 0.27f) },
            { "roof_green", new Def("shingle", 1.6f, 0.29f, 0.31f, 0.28f) },
            { "roof_patch", new Def("shingle", 1.4f, 0.21f, 0.21f, 0.22f) },
            { "siding_asbestos", new Def("asbestos", 1.2f, 0.70f, 0.69f, 0.64f) },
            { "tarpaper", new Def("tar", 2f, 0.25f, 0.25f, 0.26f) },
            { "wood_grey", new Def("wood", 1.4f, 0.47f, 0.45f, 0.42f) },
            { "lattice", new Def("lattice", 1.2f, 0.42f, 0.40f, 0.36f) },
            { "roof_flat", new Def("tar", 4f, 0.31f, 0.31f, 0.32f) },
            { "sign_white", new Def("plain", 2f, 0.86f, 0.85f, 0.79f) },
            { "sign_red", new Def("plain", 2f, 0.55f, 0.22f, 0.19f) },
            { "sign_green", new Def("plain", 2f, 0.25f, 0.38f, 0.30f) },
            { "sign_orange", new Def("plain", 2f, 0.80f, 0.48f, 0.20f) },
            { "awning_blue", new Def("plain", 2f, 0.27f, 0.34f, 0.44f) },
            { "awning_red", new Def("plain", 2f, 0.50f, 0.23f, 0.21f) },
            { "awning_green", new Def("plain", 2f, 0.25f, 0.38f, 0.31f) },
            { "fence", new Def("wood", 1.4f, 0.42f, 0.37f, 0.32f) },

            { "metal", new Def("metal", 2f, 0.40f, 0.41f, 0.42f) },
            { "metal_dark", new Def("metal", 2f, 0.20f, 0.21f, 0.22f) },
            { "steel", new Def("plain", 2f, 0.66f, 0.68f, 0.69f) },
            { "wood_pole", new Def("wood", 1.4f, 0.36f, 0.30f, 0.25f) },
            { "wood", new Def("wood", 1.4f, 0.46f, 0.36f, 0.27f) },
            { "wire", new Def("plain", 2f, 0.07f, 0.07f, 0.08f) },
            { "bark", new Def("bark", 1.5f, 0.36f, 0.32f, 0.29f) },
            { "hydrant", new Def("plain", 2f, 0.58f, 0.25f, 0.20f) },
            { "mailbox", new Def("plain", 2f, 0.24f, 0.32f, 0.46f) },
            { "tyre", new Def("plain", 2f, 0.10f, 0.10f, 0.10f) },
            // The school yard's paint, all of it years old.
            { "paint_yellow", new Def("plain", 2f, 0.66f, 0.58f, 0.30f) },
            { "paint_white", new Def("plain", 2f, 0.70f, 0.69f, 0.64f) },
            { "fence_steel", new Def("metal", 2f, 0.50f, 0.50f, 0.48f) },
            { "paint_faded", new Def("plain", 2f, 0.52f, 0.51f, 0.47f) },
            { "paint_red_faded", new Def("plain", 2f, 0.50f, 0.34f, 0.31f) },
            { "paint_blue_faded", new Def("plain", 2f, 0.34f, 0.40f, 0.48f) },
            { "paint_green_faded", new Def("plain", 2f, 0.38f, 0.45f, 0.34f) },
            { "metal_green", new Def("metal", 2f, 0.20f, 0.30f, 0.22f) },
            { "yard_weeds", new Def("grass", 1.2f, 0.47f, 0.44f, 0.31f) },
            { "car_blue", new Def("plain", 2f, 0.31f, 0.38f, 0.50f) },
            { "car_green", new Def("plain", 2f, 0.38f, 0.43f, 0.35f) },
            { "car_red", new Def("plain", 2f, 0.50f, 0.25f, 0.23f) },
            { "car_beige", new Def("plain", 2f, 0.64f, 0.60f, 0.50f) },
            { "car_grey", new Def("plain", 2f, 0.52f, 0.53f, 0.54f) },
            { "car_white", new Def("plain", 2f, 0.80f, 0.80f, 0.78f) },

            // Plain pale lino in 30 cm squares: the old speckled tile read as gravel through a door.
            { "lino", new Def("lino_tiles", 1.2f, 0.82f, 0.80f, 0.74f) },
            { "garage_floor", new Def("concrete_stained", 3f, 0.58f, 0.57f, 0.55f) },
            { "carpet", new Def("carpet", 2f, 0.44f, 0.43f, 0.52f) },
            { "wall_inside", new Def("plain", 2f, 0.74f, 0.72f, 0.64f) },
            { "counter", new Def("plain", 2f, 0.55f, 0.30f, 0.26f) },
            { "seat", new Def("plain", 2f, 0.50f, 0.22f, 0.21f) },
            { "books", new Def("books", 2.0f, 0.90f, 0.88f, 0.85f) },

            { "block", new Def("block", 1.6f, 0.60f, 0.60f, 0.58f) },
            { "block_inside", new Def("block", 1.6f, 0.74f, 0.74f, 0.69f) },
            { "corrugated_grey", new Def("corrugated", 2.4f, 0.52f, 0.54f, 0.55f) },
            { "corrugated_rust", new Def("corrugated", 2.4f, 0.50f, 0.40f, 0.34f) },
            { "floorboards", new Def("floorboards", 2.0f, 0.55f, 0.43f, 0.31f) },
            { "panelling", new Def("panelling", 2.0f, 0.42f, 0.31f, 0.23f) },
            { "concrete_floor", new Def("slab", 3f, 0.50f, 0.50f, 0.49f) },
            { "wall_green", new Def("plain", 2f, 0.63f, 0.69f, 0.61f) },
            { "ceiling", new Def("ceiling", 1.2f, 0.80f, 0.80f, 0.76f) },
            { "light", new Def("plain", 2f, 1.00f, 1.00f, 0.94f) },
            { "counter_top", new Def("plain", 2f, 0.40f, 0.38f, 0.36f) },
            { "glass_screen", new Def("plain", 2f, 0.24f, 0.26f, 0.27f) },
            { "bulkhead", new Def("wood", 1.4f, 0.30f, 0.28f, 0.27f) },
            // Facade dressing: painted cornices and piers, brick painted over, a permastone remodel, newer brick in old holes.
            { "paint_green", new Def("stucco", 3f, 0.27f, 0.33f, 0.29f) },
            { "paint_cream", new Def("stucco", 3f, 0.74f, 0.70f, 0.60f) },
            { "paint_brown", new Def("stucco", 3f, 0.36f, 0.29f, 0.24f) },
            { "paint_maroon", new Def("stucco", 3f, 0.42f, 0.24f, 0.23f) },
            { "paint_grey", new Def("stucco", 3f, 0.52f, 0.53f, 0.52f) },
            { "paint_whitewash", new Def("stucco", 3f, 0.78f, 0.78f, 0.75f) },
            { "permastone", new Def("ashlar", 1.4f, 0.55f, 0.50f, 0.45f) },
            { "brick_patch", new Def("brick", 2.4f, 0.62f, 0.44f, 0.37f) },
            { "brick_dark", new Def("brick", 2.4f, 0.36f, 0.25f, 0.22f) },
            { "stone_buff", new Def("ashlar", 2.4f, 0.76f, 0.70f, 0.57f) },
            { "plain_dark", new Def("plain", 2f, 0.36f, 0.36f, 0.37f) },
            { "bus_floor", new Def("plain", 2f, 0.30f, 0.30f, 0.31f) },
            { "bus_wall", new Def("plain", 2f, 0.72f, 0.73f, 0.70f) },
            { "bus_window", new Def("plain", 3f, 0.74f, 0.76f, 0.75f) },
            { "upholstery", new Def("carpet", 1.5f, 0.30f, 0.34f, 0.46f) },

            // Inside the locals' homes (Tools/Town/gen_home_tiles.py). Walls are old paint or older paper; floors are worn.
            { "wall_cream", new Def("plaster", 2f, 0.78f, 0.74f, 0.62f) },
            { "wall_nicotine", new Def("plaster", 2f, 0.70f, 0.64f, 0.49f) },
            { "wall_blue", new Def("plaster", 2f, 0.62f, 0.67f, 0.68f) },
            { "wall_pink", new Def("plaster", 2f, 0.76f, 0.65f, 0.60f) },
            { "wall_mint", new Def("plaster", 2f, 0.66f, 0.72f, 0.62f) },
            { "wall_white", new Def("plaster", 2f, 0.80f, 0.79f, 0.75f) },
            { "paper_rose", new Def("paper_floral", 0.7f, 0.76f, 0.64f, 0.58f) },
            { "paper_brown", new Def("paper_floral", 0.7f, 0.60f, 0.50f, 0.39f) },
            { "paper_sage", new Def("paper_sprig", 0.5f, 0.66f, 0.69f, 0.57f) },
            { "paper_yellow", new Def("paper_sprig", 0.5f, 0.78f, 0.72f, 0.52f) },
            { "paper_stripe", new Def("paper_stripe", 0.8f, 0.72f, 0.68f, 0.56f) },
            { "paper_stripe_blue", new Def("paper_stripe", 0.8f, 0.60f, 0.64f, 0.68f) },
            { "carpet_brown", new Def("carpet_worn", 2f, 0.44f, 0.36f, 0.28f) },
            { "carpet_green", new Def("carpet_worn", 2f, 0.38f, 0.42f, 0.32f) },
            { "carpet_rust", new Def("carpet_worn", 2f, 0.54f, 0.38f, 0.28f) },
            { "carpet_blue", new Def("carpet_worn", 2f, 0.38f, 0.42f, 0.50f) },
            { "stair_runner", new Def("carpet_worn", 1f, 0.42f, 0.26f, 0.24f) },
            { "lino_check", new Def("lino_check", 1.2f, 0.76f, 0.73f, 0.66f) },
            { "lino_yellow", new Def("lino", 1.2f, 0.78f, 0.72f, 0.54f) },
            { "boards_dark", new Def("floorboards", 2.0f, 0.40f, 0.31f, 0.23f) },
            { "boards_painted", new Def("floorboards", 2.0f, 0.52f, 0.48f, 0.42f) },
            { "partition", new Def("plaster", 2f, 0.72f, 0.70f, 0.64f) },
            // The Millrace (MillraceFront.cs; tiles from Tools/Town/gen_bar.py).
            { "glass_block", new Def("glassblock", 0.8f, 0.80f, 0.86f, 0.84f) },
            { "ceiling_tin", new Def("tin", 0.6f, 0.46f, 0.27f, 0.17f) },
            { "ceiling_tin_cream", new Def("tin", 0.6f, 0.78f, 0.75f, 0.66f) },
            { "bar_panel", new Def("paintboard", 2.4f, 0.55f, 0.61f, 0.64f) },
            { "bar_base", new Def("paintboard", 2.4f, 0.22f, 0.31f, 0.27f) },
            { "bar_top", new Def("wood", 1.4f, 0.40f, 0.25f, 0.17f) },
            { "wall_smoke", new Def("stucco", 3f, 0.50f, 0.44f, 0.33f) },
            { "lamp_warm", new Def("plain", 2f, 1.00f, 0.86f, 0.58f) },
            { "neon_dead", new Def("plain", 2f, 0.52f, 0.20f, 0.19f) },
            { "bar_floor", new Def("floorboards", 2.0f, 0.33f, 0.25f, 0.18f) },
            { "booth_wood", new Def("wood", 1.4f, 0.30f, 0.20f, 0.14f) },
            { "booth_seat", new Def("plain", 2f, 0.20f, 0.27f, 0.23f) },
            { "bottle_brown", new Def("plain", 2f, 0.30f, 0.19f, 0.11f) },
            { "bottle_green", new Def("plain", 2f, 0.17f, 0.29f, 0.19f) },
        };

        /// <summary>
        /// Relief for the tiles that have a height and normal map in TownTextures/Depth (Tools/Town/gen_depth.py):
        /// how deep the joints go, in metres. Keep in step with RELIEF in gen_depth.py, which uses the same depths
        /// to set the normal maps' strength. Any palette key whose tile is listed here gets Town/Surface.
        /// </summary>
        static readonly Dictionary<string, float> Relief = new Dictionary<string, float>
        {
            { "brick", 0.012f }, { "block", 0.010f }, { "ashlar", 0.014f }, { "siding", 0.018f }, { "asbestos", 0.008f },
            { "shingle", 0.012f }, { "asphalt", 0.005f }, { "slab", 0.010f }, { "stucco", 0.003f },
            { "floorboards", 0.004f }, { "wood", 0.006f }, { "panelling", 0.006f }, { "lino", 0.0015f },
            { "corrugated", 0.020f }, { "ceiling", 0.006f }, { "gravel", 0.020f }, { "dirt", 0.010f },
        };

        /// <summary>How surfaces with relief are drawn. F7 in the game cycles it.</summary>
        public enum DepthMode { Off, Normals, Offset, Occlusion }

        /// <summary>Most steps the occlusion march takes, close up and at a low angle. Fewer straight on and further off.</summary>
        public const int OcclusionSteps = 12;
        /// <summary>Metres from the eye at which the relief has faded flat.</summary>
        public const float DepthFade = 30f;

        static DepthMode _depth = DepthMode.Occlusion;
        static readonly List<Material> DepthMaterials = new List<Material>();

        /// <summary>Switches every surface with relief at once, for comparing and for slow machines.</summary>
        public static DepthMode Depth
        {
            get { return _depth; }
            set
            {
                _depth = value;
                Shader.SetGlobalFloat("_TownDepthSteps", value == DepthMode.Occlusion ? OcclusionSteps : value == DepthMode.Offset ? 1f : 0f);
                DepthMaterials.RemoveAll(m => m == null);
                foreach (var m in DepthMaterials) ApplyDepth(m);
            }
        }

        static void ApplyDepth(Material m)
        {
            if (_depth == DepthMode.Off) m.DisableKeyword("_NORMALMAP"); else m.EnableKeyword("_NORMALMAP");
            if (_depth == DepthMode.Offset || _depth == DepthMode.Occlusion) m.EnableKeyword("_PARALLAXMAP"); else m.DisableKeyword("_PARALLAXMAP");
        }

        /// <summary>Pictures used whole, once, on a panel: windows, doors, shop fronts, posters, stocked shelves.</summary>
        static bool IsPicture(string key)
        {
            return key == "rollup" || key.StartsWith("signpic_") || key.StartsWith("win_") || key.StartsWith("shop_") || key.StartsWith("door_") || key.StartsWith("poster_") || key.StartsWith("shelf_") || key.StartsWith("home_");
        }

        /// <summary>Pictures with see-through parts: painted advertisements worn off a wall, lit signs in a window.</summary>
        static bool IsDecal(string key) { return key == "glass_pane" || key.StartsWith("chainlink") || key.StartsWith("twigs_") || key.StartsWith("home_pane_") || key.StartsWith("wear_") || key.StartsWith("moss_") || key.StartsWith("ghost_") || key.StartsWith("neon_") || key.StartsWith("signcut_") || key.StartsWith("signblade_"); }

        public static readonly string[] BrickWalls = { "brick_red", "brick_brown", "brick_tan", "brick_grey", "stucco" };
        public static readonly string[] SidingWalls = { "siding_cream", "siding_grey", "siding_green", "siding_blue", "siding_white" };
        public static readonly string[] CarPaints = { "car_blue", "car_green", "car_red", "car_beige", "car_grey", "car_white" };
        public static readonly string[] Awnings = { "awning_blue", "awning_red", "awning_green" };

        readonly TownKit _kit;
        readonly Dictionary<string, Material> _materials = new Dictionary<string, Material>();
        readonly Dictionary<string, Texture2D> _textures = new Dictionary<string, Texture2D>();
        Shader _shader;

        public TownPalette(TownKit kit) { _kit = kit; }

        /// <summary>Adds a surface, or changes one, before it is first used: a tile from TownTextures, its size in metres and its tint.</summary>
        public static void Define(string key, string tile, float metres, float r, float g, float b) { Defs[key] = new Def(tile, metres, r, g, b); }

        public Material Get(string key)
        {
            Material m;
            if (_materials.TryGetValue(key, out m)) return m;
            m = _kit != null ? _kit.MaterialFor(key) : null;
            if (m == null) m = Make(key);
            _materials[key] = m;
            return m;
        }

        /// <summary>A key ending in this is the same surface on a far landmark: Town/Landmark, the fog capped.</summary>
        public const string Far = "@far";
        public static float FarFogCap = 0.75f;
        static Shader _landmark;

        Material MakeFar(string key)
        {
            var baseKey = key.Substring(0, key.Length - Far.Length);
            var near = Get(baseKey);
            if (_landmark == null) _landmark = Resources.Load<Shader>("TownLandmark") ?? Shader.Find("Town/Landmark");
            if (_landmark == null) return near;
            var m = new Material(_landmark) { name = "Town_" + key, hideFlags = HideFlags.DontSave };
            var tex = near.HasProperty("_BaseMap") ? near.GetTexture("_BaseMap") : near.mainTexture;
            m.SetTexture("_BaseMap", tex);
            if (near.HasProperty("_BaseMap")) m.SetTextureScale("_BaseMap", near.GetTextureScale("_BaseMap"));
            m.SetColor("_BaseColor", near.HasProperty("_BaseColor") ? near.GetColor("_BaseColor") : near.color);
            m.SetFloat("_FogCap", FarFogCap);
            return m;
        }

        Material Make(string key)
        {
            if (key.EndsWith(Far)) return MakeFar(key);
            Def def;
            if (!Defs.TryGetValue(key, out def)) def = IsPicture(key) ? new Def(key, 1f, 0.90f, 0.90f, 0.90f) : new Def("plain", 2f, 0.55f, 0.55f, 0.55f);
            Material m;
            if (IsDecal(key))
            {
                // The material asset keeps the shader in a built game; Shader.Find alone would not.
                var decal = Resources.Load<Material>("TownDecal");
                m = decal != null ? new Material(decal) : new Material(Shader.Find("Town/Decal"));
                m.name = "Town_" + key;
                m.hideFlags = HideFlags.DontSave;
                m.SetTexture("_MainTex", Texture(key.StartsWith("chainlink") ? "chainlink" : key));
                // Chain-link by its age: new and bright, weathered dull, rusted brown.
                m.SetColor("_Color", key.StartsWith("home_pane_") ? new Color(0.86f, 0.86f, 0.84f, 1f) : key.StartsWith("neon_") ? Color.white : key.StartsWith("sign") ? new Color(0.84f, 0.84f, 0.82f, 1f)
                    : key == "glass_pane" ? new Color(0.82f, 0.88f, 0.9f, 0.07f)      // inside glass: a faint sheen you see through
                    : key == "chainlink_old" ? new Color(0.42f, 0.42f, 0.40f, 0.8f) : key == "chainlink_rust" ? new Color(0.42f, 0.33f, 0.26f, 0.8f) : new Color(0.80f, 0.80f, 0.78f, 0.9f));
                return m;
            }
            float relief;
            Texture2D heightMap = null, normalMap = null;
            if (Relief.TryGetValue(def.Tex, out relief))
            {
                heightMap = Resources.Load<Texture2D>("TownTextures/Depth/" + def.Tex + "_h");
                normalMap = Resources.Load<Texture2D>("TownTextures/Depth/" + def.Tex + "_n");
            }
            var surface = heightMap != null && normalMap != null ? Resources.Load<Material>("TownSurface") : null;
            if (surface != null) m = new Material(surface);
            else if (_kit != null && _kit.BaseMaterial != null) m = new Material(_kit.BaseMaterial);
            else
            {
                if (_shader == null) _shader = Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                m = new Material(_shader);
                Flatten(m);
            }
            m.name = "Town_" + key;
            m.hideFlags = HideFlags.DontSave;
            var tex = Texture(def.Tex);
            var scale = new Vector2(1f / def.Tile, 1f / def.Tile);
            if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", scale); }
            if (m.HasProperty("_MainTex")) { m.SetTexture("_MainTex", tex); m.SetTextureScale("_MainTex", scale); }
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", def.Color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", def.Color);
            if (surface != null)
            {
                Flatten(m);
                m.SetTexture("_BumpMap", normalMap);
                m.SetTexture("_ParallaxMap", heightMap);
                m.SetFloat("_Parallax", relief / def.Tile);   // metres of relief in UV units, UVs being metres / Tile
                m.SetFloat("_ParallaxSteps", OcclusionSteps);
                m.SetFloat("_ParallaxFade", DepthFade);
                if (DepthMaterials.Count == 0) Depth = _depth;  // first one: set the global step count too
                ApplyDepth(m);
                DepthMaterials.Add(m);
            }
            return m;
        }

        /// <summary>No specular, no gloss, no reflections: flat 2008 surfaces.</summary>
        public static void Flatten(Material m)
        {
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0f);
            if (m.HasProperty("_SpecColor")) m.SetColor("_SpecColor", Color.black);
            if (m.HasProperty("_SpecularHighlights")) m.SetFloat("_SpecularHighlights", 0f);
            if (m.HasProperty("_EnvironmentReflections")) m.SetFloat("_EnvironmentReflections", 0f);
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
        }

        Texture2D Texture(string kind)
        {
            Texture2D t;
            if (_textures.TryGetValue(kind, out t)) return t;
            t = TownTextures.Generate(kind);
            _textures[kind] = t;
            return t;
        }
    }
}
