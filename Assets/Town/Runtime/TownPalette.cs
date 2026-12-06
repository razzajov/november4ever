using System;
using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Every surface in the grey-box town: a desaturated tint over a tiny generated texture.
    /// Small textures, bilinear blur and no specular are the 2008 look, so nothing here is above 128 px.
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
            { "asphalt", new Def("asphalt", 3f, 0.30f, 0.30f, 0.31f) },
            { "road_line", new Def("plain", 2f, 0.66f, 0.63f, 0.48f) },
            { "concrete", new Def("slab", 1.5f, 0.62f, 0.62f, 0.60f) },
            { "curb", new Def("plain", 2f, 0.68f, 0.68f, 0.66f) },
            { "ground", new Def("grass", 4f, 0.40f, 0.41f, 0.33f) },
            { "dirt", new Def("grass", 4f, 0.42f, 0.38f, 0.32f) },

            { "brick_red", new Def("brick", 0.9f, 0.56f, 0.36f, 0.31f) },
            { "brick_brown", new Def("brick", 0.9f, 0.47f, 0.38f, 0.32f) },
            { "brick_tan", new Def("brick", 0.9f, 0.66f, 0.58f, 0.47f) },
            { "brick_grey", new Def("brick", 0.9f, 0.54f, 0.52f, 0.50f) },
            { "siding_cream", new Def("siding", 1.2f, 0.76f, 0.74f, 0.65f) },
            { "siding_grey", new Def("siding", 1.2f, 0.62f, 0.64f, 0.64f) },
            { "siding_green", new Def("siding", 1.2f, 0.53f, 0.58f, 0.51f) },
            { "siding_blue", new Def("siding", 1.2f, 0.53f, 0.60f, 0.66f) },
            { "siding_white", new Def("siding", 1.2f, 0.82f, 0.82f, 0.80f) },
            { "stucco", new Def("plain", 2f, 0.70f, 0.66f, 0.58f) },
            { "stone", new Def("slab", 0.8f, 0.60f, 0.59f, 0.56f) },

            { "trim", new Def("plain", 2f, 0.80f, 0.80f, 0.77f) },
            { "trim_dark", new Def("plain", 2f, 0.24f, 0.24f, 0.25f) },
            { "glass", new Def("glass", 2f, 0.30f, 0.35f, 0.38f) },
            { "door", new Def("plain", 2f, 0.33f, 0.26f, 0.21f) },
            { "door_green", new Def("plain", 2f, 0.24f, 0.33f, 0.28f) },
            { "roof", new Def("shingle", 1.2f, 0.30f, 0.29f, 0.29f) },
            { "roof_flat", new Def("plain", 2f, 0.31f, 0.31f, 0.32f) },
            { "sign_white", new Def("plain", 2f, 0.86f, 0.85f, 0.79f) },
            { "sign_red", new Def("plain", 2f, 0.55f, 0.22f, 0.19f) },
            { "sign_green", new Def("plain", 2f, 0.25f, 0.38f, 0.30f) },
            { "sign_orange", new Def("plain", 2f, 0.80f, 0.48f, 0.20f) },
            { "awning_blue", new Def("plain", 2f, 0.27f, 0.34f, 0.44f) },
            { "awning_red", new Def("plain", 2f, 0.50f, 0.23f, 0.21f) },
            { "awning_green", new Def("plain", 2f, 0.25f, 0.38f, 0.31f) },
            { "fence", new Def("siding", 0.9f, 0.42f, 0.37f, 0.32f) },

            { "metal", new Def("plain", 2f, 0.40f, 0.41f, 0.42f) },
            { "metal_dark", new Def("plain", 2f, 0.20f, 0.21f, 0.22f) },
            { "steel", new Def("plain", 2f, 0.66f, 0.68f, 0.69f) },
            { "wood_pole", new Def("plain", 2f, 0.36f, 0.30f, 0.25f) },
            { "wood", new Def("plain", 2f, 0.46f, 0.36f, 0.27f) },
            { "wire", new Def("plain", 2f, 0.07f, 0.07f, 0.08f) },
            { "bark", new Def("plain", 2f, 0.25f, 0.22f, 0.20f) },
            { "hydrant", new Def("plain", 2f, 0.58f, 0.25f, 0.20f) },
            { "mailbox", new Def("plain", 2f, 0.24f, 0.32f, 0.46f) },
            { "tyre", new Def("plain", 2f, 0.10f, 0.10f, 0.10f) },
            { "car_blue", new Def("plain", 2f, 0.31f, 0.38f, 0.50f) },
            { "car_green", new Def("plain", 2f, 0.38f, 0.43f, 0.35f) },
            { "car_red", new Def("plain", 2f, 0.50f, 0.25f, 0.23f) },
            { "car_beige", new Def("plain", 2f, 0.64f, 0.60f, 0.50f) },
            { "car_grey", new Def("plain", 2f, 0.52f, 0.53f, 0.54f) },
            { "car_white", new Def("plain", 2f, 0.80f, 0.80f, 0.78f) },

            { "lino", new Def("checker", 1.2f, 0.78f, 0.75f, 0.69f) },
            { "carpet", new Def("asphalt", 2f, 0.42f, 0.40f, 0.50f) },
            { "wall_inside", new Def("plain", 2f, 0.74f, 0.72f, 0.64f) },
            { "counter", new Def("plain", 2f, 0.55f, 0.30f, 0.26f) },
            { "seat", new Def("plain", 2f, 0.50f, 0.22f, 0.21f) },
            { "books", new Def("books", 1.0f, 0.62f, 0.52f, 0.45f) },
        };

        public static readonly string[] BrickWalls = { "brick_red", "brick_brown", "brick_tan", "brick_grey", "stucco" };
        public static readonly string[] SidingWalls = { "siding_cream", "siding_grey", "siding_green", "siding_blue", "siding_white" };
        public static readonly string[] CarPaints = { "car_blue", "car_green", "car_red", "car_beige", "car_grey", "car_white" };
        public static readonly string[] Awnings = { "awning_blue", "awning_red", "awning_green" };

        readonly TownKit _kit;
        readonly Dictionary<string, Material> _materials = new Dictionary<string, Material>();
        readonly Dictionary<string, Texture2D> _textures = new Dictionary<string, Texture2D>();
        Shader _shader;

        public TownPalette(TownKit kit) { _kit = kit; }

        public Material Get(string key)
        {
            Material m;
            if (_materials.TryGetValue(key, out m)) return m;
            m = _kit != null ? _kit.MaterialFor(key) : null;
            if (m == null) m = Make(key);
            _materials[key] = m;
            return m;
        }

        Material Make(string key)
        {
            Def def;
            if (!Defs.TryGetValue(key, out def)) def = new Def("plain", 2f, 0.55f, 0.55f, 0.55f);
            Material m;
            if (_kit != null && _kit.BaseMaterial != null) m = new Material(_kit.BaseMaterial);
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
            t = Generate(kind);
            _textures[kind] = t;
            return t;
        }

        // ---- Tiny generated textures. Greyscale detail around 0.85; the material tint carries the colour. ----

        const int Size = 128;

        static Texture2D Generate(string kind)
        {
            var rng = new System.Random(kind.Length * 7919 + kind[0] * 31 + kind[kind.Length - 1]);
            var px = new Color32[Size * Size];
            var noise = Noise(rng, Size, 4);
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float n = noise[y * Size + x];
                    float v;
                    Color tint = Color.white;
                    switch (kind)
                    {
                        case "asphalt":
                            v = 0.78f + n * 0.20f + (rng.NextDouble() < 0.06 ? 0.10f : 0f) - (rng.NextDouble() < 0.05 ? 0.12f : 0f);
                            break;
                        case "slab":
                            v = 0.84f + n * 0.14f;
                            if (x < 2 || y < 2) v *= 0.62f;
                            break;
                        case "brick":
                        {
                            int row = y / 16, bx = (x + (row % 2) * 16) % Size;
                            int brick = bx / 32 + row * 7;
                            float shade = 0.80f + Hash(brick) * 0.18f;
                            bool mortar = y % 16 < 2 || bx % 32 < 2;
                            v = mortar ? 0.97f : shade + n * 0.06f;
                            break;
                        }
                        case "siding":
                            v = 0.90f + n * 0.05f;
                            if (y % 16 < 2) v *= 0.66f; else if (y % 16 < 4) v *= 0.88f;
                            break;
                        case "shingle":
                        {
                            int row = y / 16, sx = (x + (row % 2) * 8) % Size;
                            v = 0.80f + Hash(sx / 16 + row * 9) * 0.16f + n * 0.05f;
                            if (y % 16 < 2 || sx % 16 < 1) v *= 0.65f;
                            break;
                        }
                        case "grass":
                            v = 0.70f + n * 0.30f + (float)(rng.NextDouble() - 0.5) * 0.10f;
                            break;
                        case "glass":
                        {
                            float fy = y / (float)Size, fx = x / (float)Size;
                            v = 0.55f + fy * 0.35f;
                            float streak = Mathf.Abs(((fx + fy * 0.6f) % 0.5f) - 0.25f);
                            if (streak < 0.035f) v += 0.16f;
                            v += n * 0.04f;
                            break;
                        }
                        case "checker":
                            v = ((x / 64) + (y / 64)) % 2 == 0 ? 0.95f : 0.62f;
                            if (x % 64 < 1 || y % 64 < 1) v *= 0.8f;
                            v += n * 0.04f;
                            break;
                        case "books":
                        {
                            int shelf = y / 32, spine = x / (4 + (shelf * 3) % 5);
                            float h = Hash(spine + shelf * 53);
                            v = 0.62f + h * 0.33f;
                            tint = Color.Lerp(new Color(1f, 0.82f, 0.75f), new Color(0.75f, 0.9f, 1f), Hash(spine * 7 + shelf));
                            if (y % 32 < 3) { v = 0.45f; tint = Color.white; }
                            else if (y % 32 > 27 - (int)(h * 6)) { v = 0.30f; tint = Color.white; }
                            break;
                        }
                        default:
                            v = 0.90f + n * 0.08f;
                            break;
                    }
                    v = Mathf.Clamp01(v);
                    px[y * Size + x] = new Color(v * tint.r, v * tint.g, v * tint.b, 1f);
                }
            }
            var tex = new Texture2D(Size, Size, TextureFormat.RGB24, true)
            {
                name = "TownTex_" + kind,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 0,
                hideFlags = HideFlags.DontSave,
            };
            tex.SetPixels32(px);
            tex.Apply(true, true);
            return tex;
        }

        static float Hash(int i)
        {
            unchecked
            {
                uint h = (uint)i * 2654435761u;
                h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
                return (h & 0xFFFF) / 65535f;
            }
        }

        /// <summary>Tileable value noise in -0.5..0.5, a few octaves.</summary>
        static float[] Noise(System.Random rng, int size, int octaves)
        {
            var result = new float[size * size];
            float amp = 0.5f, total = 0;
            for (int o = 0; o < octaves; o++)
            {
                int cells = 4 << o;
                var grid = new float[cells * cells];
                for (int i = 0; i < grid.Length; i++) grid[i] = (float)rng.NextDouble() - 0.5f;
                for (int y = 0; y < size; y++)
                {
                    float fy = y * cells / (float)size; int y0 = (int)fy; float ty = fy - y0; int y1 = (y0 + 1) % cells;
                    for (int x = 0; x < size; x++)
                    {
                        float fx = x * cells / (float)size; int x0 = (int)fx; float tx = fx - x0; int x1 = (x0 + 1) % cells;
                        float a = Mathf.Lerp(grid[y0 * cells + x0], grid[y0 * cells + x1], tx);
                        float b = Mathf.Lerp(grid[y1 * cells + x0], grid[y1 * cells + x1], tx);
                        result[y * size + x] += Mathf.Lerp(a, b, ty) * amp;
                    }
                }
                total += amp; amp *= 0.5f;
            }
            for (int i = 0; i < result.Length; i++) result[i] /= total;
            return result;
        }
    }
}
