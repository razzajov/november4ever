using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Small generated textures, 256 px, with the wear a stagnant town has: cracked asphalt, stained
    /// brick, peeling siding, rust. Mostly greyscale detail near 0.85; the material tint carries the colour.
    /// Deterministic per kind, so the street looks the same every run.
    /// </summary>
    public static class TownTextures
    {
        const int S = 256;

        /// <summary>True when a finished picture of this name exists, as opposed to one this file would make up.</summary>
        public static bool Has(string kind) { return Resources.Load<Texture2D>("TownTextures/" + kind) != null; }

        public static Texture2D Generate(string kind)
        {
            // A finished texture file wins. Tools/Town/gen_textures.py makes these with ComfyUI.
            var made = Resources.Load<Texture2D>("TownTextures/" + kind);
            if (made != null) return made;

            int seed = 17;
            unchecked { foreach (char c in kind) seed = seed * 31 + c; }
            var rng = new System.Random(seed);
            var fine = Noise(rng, 8, 5);
            var blotch = Noise(rng, 2, 4);
            var v = new float[S * S];
            var tint = new Color[S * S];
            for (int i = 0; i < tint.Length; i++) tint[i] = Color.white;

            switch (kind)
            {
                case "asphalt":
                    for (int i = 0; i < v.Length; i++)
                    {
                        double r = rng.NextDouble();
                        v[i] = 0.78f + fine[i] * 0.20f + blotch[i] * 0.26f + (r < 0.07 ? 0.13f : r > 0.95 ? -0.15f : 0f);
                    }
                    Patch(v, rng, 3, 0.86f);
                    Blobs(v, rng, 5, 8, 22, 0.72f);
                    Cracks(v, rng, 7, 50, 170, 0.50f);
                    break;

                case "slab":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x, sx = x / 128, sy = y / 128;
                            float tone = 0.80f + Hash(sx + sy * 2 + seed) * 0.13f;
                            int ex = Mathf.Min(x % 128, 127 - x % 128), ey = Mathf.Min(y % 128, 127 - y % 128), e = Mathf.Min(ex, ey);
                            float val = tone + fine[i] * 0.12f + blotch[i] * 0.16f;
                            if (e < 2) val *= 0.52f; else if (e < 9) val *= Mathf.Lerp(0.80f, 1f, (e - 2) / 7f);
                            v[i] = val;
                        }
                    Blobs(v, rng, 16, 2, 4, 0.62f);
                    Blobs(v, rng, 4, 14, 30, 0.86f);
                    Cracks(v, rng, 3, 40, 120, 0.58f);
                    break;

                case "brick":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x, row = y / 16, bx = (x + (row % 2) * 16) % S, id = bx / 32 + row * 11 + seed;
                            float h = Hash(id), h2 = Hash(id * 7 + 3);
                            bool mortar = y % 16 < 2 || bx % 32 < 2;
                            if (mortar) { v[i] = 0.86f + fine[i] * 0.16f; continue; }
                            float shade = h2 < 0.08f ? 0.52f : 0.70f + h * 0.28f;
                            bool edge = y % 16 == 2 || y % 16 == 15 || bx % 32 == 2 || bx % 32 == 31;
                            v[i] = (shade + fine[i] * 0.14f) * (edge ? 0.86f : 1f);
                            tint[i] = Color.Lerp(new Color(1f, 0.90f, 0.84f), new Color(0.90f, 0.95f, 1f), h2);
                        }
                    for (int i = 0; i < v.Length; i++) v[i] *= 0.84f + (blotch[i] + 0.5f) * 0.28f;
                    Streaks(v, rng, 7, 6, 18, 60, 200, 0.80f);
                    break;

                case "siding":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x, board = y / 16, yy = y % 16;
                            float val = 0.86f + Hash(board + seed) * 0.10f + fine[i] * 0.07f;
                            if (yy < 2) val *= 0.58f; else if (yy < 4) val *= 0.84f; else if (yy > 13) val *= 1.04f;
                            if (blotch[i] > 0.16f && fine[i] > -0.05f) { val *= 0.80f; tint[i] = new Color(0.94f, 0.92f, 0.88f); }
                            if ((x + board * 37) % 128 < 1) val *= 0.75f;
                            v[i] = val;
                        }
                    Streaks(v, rng, 8, 4, 12, 50, 160, 0.84f);
                    break;

                case "shingle":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x, row = y / 16, sx = (x + (row % 2) * 12) % S, id = sx / 24 + row * 13 + seed;
                            float val = 0.72f + Hash(id) * 0.24f + fine[i] * 0.10f;
                            if (y % 16 < 2 || sx % 24 < 1) val *= 0.60f;
                            if (blotch[i] > 0.2f) tint[i] = new Color(0.90f, 0.98f, 0.88f);
                            v[i] = val * (0.88f + (blotch[i] + 0.5f) * 0.2f);
                        }
                    break;

                case "grass":
                    for (int i = 0; i < v.Length; i++)
                    {
                        double r = rng.NextDouble();
                        v[i] = 0.66f + fine[i] * 0.34f + blotch[i] * 0.26f + (float)(rng.NextDouble() - 0.5) * 0.12f;
                        if (r < 0.035) { tint[i] = new Color(1f, 0.78f, 0.48f); v[i] += 0.12f; }
                        else if (blotch[i] < -0.18f) tint[i] = new Color(1f, 0.92f, 0.80f);
                    }
                    Blobs(v, rng, 6, 10, 26, 0.74f);
                    break;

                case "stucco":
                    for (int i = 0; i < v.Length; i++)
                        v[i] = 0.84f + fine[i] * 0.10f + blotch[i] * 0.20f + (rng.NextDouble() < 0.10 ? -0.07f : 0f);
                    Streaks(v, rng, 6, 5, 16, 60, 180, 0.84f);
                    Cracks(v, rng, 3, 40, 110, 0.66f);
                    break;

                case "tar":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x;
                            float val = 0.80f + fine[i] * 0.14f + blotch[i] * 0.26f;
                            if (x % 64 < 2) val *= 0.72f;
                            v[i] = val;
                        }
                    Patch(v, rng, 4, 0.80f);
                    Blobs(v, rng, 5, 10, 24, 1.14f);
                    break;

                case "metal":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x;
                            float val = 0.86f + blotch[i] * 0.16f + fine[i] * 0.05f;
                            if (Hash(y + seed) < 0.06f) val *= 0.90f;
                            if (fine[i] > 0.17f && blotch[i] > -0.05f) { tint[i] = new Color(1f, 0.74f, 0.55f); val *= 0.78f; }
                            v[i] = val;
                        }
                    Streaks(v, rng, 5, 3, 8, 40, 120, 0.82f);
                    break;

                case "wood":
                {
                    float grain = 0;
                    for (int x = 0; x < S; x++)
                    {
                        grain = grain * 0.6f + ((float)rng.NextDouble() - 0.5f) * 0.22f;
                        float plank = Hash(x / 32 + seed) * 0.10f;
                        for (int y = 0; y < S; y++)
                        {
                            int i = y * S + x;
                            float val = 0.82f + grain + plank + fine[i] * 0.07f + blotch[i] * 0.10f;
                            if (x % 32 < 1) val *= 0.62f;
                            v[i] = val;
                        }
                    }
                    Blobs(v, rng, 10, 2, 5, 0.66f);
                    Streaks(v, rng, 4, 4, 10, 50, 150, 0.85f);
                    break;
                }

                case "glass":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x;
                            float fy = y / (float)S, fx = x / (float)S;
                            float val = 0.50f + fy * 0.40f;
                            float streak = Mathf.Abs(((fx + fy * 0.6f) % 0.5f) - 0.25f);
                            if (streak < 0.03f) val += 0.16f; else if (streak < 0.06f) val += 0.06f;
                            val += fine[i] * 0.05f + blotch[i] * 0.12f;
                            if (fy < 0.18f) val *= Mathf.Lerp(0.80f, 1f, fy / 0.18f);
                            v[i] = val;
                        }
                    break;

                case "blind":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x, yy = y % 16;
                            float val = 0.92f + fine[i] * 0.05f + Hash(y / 16 + seed) * 0.05f;
                            if (yy < 3) val = 0.34f; else if (yy < 5) val *= 0.84f;
                            if (x % 128 > 62 && x % 128 < 65) val *= 0.7f;
                            v[i] = val * (0.90f + (blotch[i] + 0.5f) * 0.14f);
                        }
                    break;

                case "checker":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x;
                            float val = ((x / 128) + (y / 128)) % 2 == 0 ? 0.95f : 0.60f;
                            if (x % 128 < 2 || y % 128 < 2) val *= 0.78f;
                            v[i] = val + fine[i] * 0.06f + blotch[i] * 0.10f;
                        }
                    Blobs(v, rng, 10, 3, 8, 0.86f);
                    break;

                case "books":
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            int i = y * S + x, hx = x / 2, hy = y / 2;
                            int shelf = hy / 32, spine = hx / (4 + (shelf * 3) % 5);
                            float h = Hash(spine + shelf * 53);
                            float val = 0.62f + h * 0.33f;
                            tint[i] = Color.Lerp(new Color(1f, 0.82f, 0.75f), new Color(0.75f, 0.9f, 1f), Hash(spine * 7 + shelf));
                            if (hy % 32 < 3) { val = 0.45f; tint[i] = Color.white; }
                            else if (hy % 32 > 27 - (int)(h * 6)) { val = 0.30f; tint[i] = Color.white; }
                            v[i] = val;
                        }
                    break;

                default:    // "plain": painted or moulded surfaces, lightly soiled
                    for (int i = 0; i < v.Length; i++) v[i] = 0.88f + fine[i] * 0.07f + blotch[i] * 0.14f;
                    Streaks(v, rng, 4, 4, 12, 40, 140, 0.88f);
                    break;
            }

            var px = new Color32[S * S];
            for (int i = 0; i < px.Length; i++)
            {
                float val = Mathf.Clamp01(v[i]);
                px[i] = new Color(val * tint[i].r, val * tint[i].g, val * tint[i].b, 1f);
            }
            var tex = new Texture2D(S, S, TextureFormat.RGB24, true)
            {
                name = "TownTex_" + kind,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 2,
                hideFlags = HideFlags.DontSave,
            };
            tex.SetPixels32(px);
            tex.Apply(true, true);
            return tex;
        }

        static int Wrap(int a) { return ((a % S) + S) % S; }

        /// <summary>Thin wandering dark lines.</summary>
        static void Cracks(float[] v, System.Random rng, int count, int minLen, int maxLen, float dark)
        {
            for (int c = 0; c < count; c++)
            {
                float x = rng.Next(S), y = rng.Next(S), angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                int len = rng.Next(minLen, maxLen);
                for (int s = 0; s < len; s++)
                {
                    angle += ((float)rng.NextDouble() - 0.5f) * 0.9f;
                    x += Mathf.Cos(angle); y += Mathf.Sin(angle);
                    int i = Wrap((int)y) * S + Wrap((int)x);
                    v[i] *= dark;
                    if (rng.NextDouble() < 0.35) v[Wrap((int)y + 1) * S + Wrap((int)x)] *= Mathf.Lerp(dark, 1f, 0.4f);
                    if (rng.NextDouble() < 0.02 && s < len - 20)
                    {
                        // a short branch
                        float bx = x, by = y, ba = angle + ((float)rng.NextDouble() < 0.5f ? 1f : -1f);
                        for (int b = 0; b < 18; b++)
                        {
                            ba += ((float)rng.NextDouble() - 0.5f) * 0.8f;
                            bx += Mathf.Cos(ba); by += Mathf.Sin(ba);
                            v[Wrap((int)by) * S + Wrap((int)bx)] *= Mathf.Lerp(dark, 1f, 0.3f);
                        }
                    }
                }
            }
        }

        /// <summary>Soft round stains (mul below 1) or bleached spots (mul above 1).</summary>
        static void Blobs(float[] v, System.Random rng, int count, int rMin, int rMax, float mul)
        {
            for (int c = 0; c < count; c++)
            {
                int cx = rng.Next(S), cy = rng.Next(S), r = rng.Next(rMin, rMax + 1);
                float sx = 0.6f + (float)rng.NextDouble() * 0.8f;
                for (int dy = -r; dy <= r; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        float d = Mathf.Sqrt(dx * dx * sx + dy * dy / sx) / r;
                        if (d >= 1f) continue;
                        int i = Wrap(cy + dy) * S + Wrap(cx + dx);
                        v[i] *= Mathf.Lerp(mul, 1f, d * d);
                    }
            }
        }

        /// <summary>Vertical run-off stains, strongest at the top and fading down.</summary>
        static void Streaks(float[] v, System.Random rng, int count, int wMin, int wMax, int lenMin, int lenMax, float mul)
        {
            for (int c = 0; c < count; c++)
            {
                int x0 = rng.Next(S), y0 = rng.Next(S), w = rng.Next(wMin, wMax + 1), len = rng.Next(lenMin, lenMax + 1);
                for (int dx = 0; dx < w; dx++)
                {
                    float across = 1f - Mathf.Abs((dx + 0.5f) / w * 2f - 1f);
                    int thisLen = (int)(len * (0.6f + 0.4f * across));
                    for (int dy = 0; dy < thisLen; dy++)
                    {
                        float t = dy / (float)thisLen;
                        int i = Wrap(y0 - dy) * S + Wrap(x0 + dx);
                        v[i] *= Mathf.Lerp(Mathf.Lerp(1f, mul, across), 1f, t);
                    }
                }
            }
        }

        /// <summary>Rectangular repairs with a dark seam.</summary>
        static void Patch(float[] v, System.Random rng, int count, float mul)
        {
            for (int c = 0; c < count; c++)
            {
                int x0 = rng.Next(S), y0 = rng.Next(S), w = rng.Next(30, 90), h = rng.Next(20, 60);
                for (int dy = 0; dy < h; dy++)
                    for (int dx = 0; dx < w; dx++)
                    {
                        bool seam = dx < 2 || dy < 2 || dx >= w - 2 || dy >= h - 2;
                        v[Wrap(y0 + dy) * S + Wrap(x0 + dx)] *= seam ? mul * 0.78f : mul;
                    }
            }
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

        /// <summary>Tileable value noise in -0.5..0.5.</summary>
        static float[] Noise(System.Random rng, int baseCells, int octaves)
        {
            var result = new float[S * S];
            float amp = 0.5f, total = 0;
            for (int o = 0; o < octaves; o++)
            {
                int cells = baseCells << o;
                var grid = new float[cells * cells];
                for (int i = 0; i < grid.Length; i++) grid[i] = (float)rng.NextDouble() - 0.5f;
                for (int y = 0; y < S; y++)
                {
                    float fy = y * cells / (float)S; int y0 = (int)fy; float ty = fy - y0; int y1 = (y0 + 1) % cells;
                    ty = ty * ty * (3f - 2f * ty);
                    for (int x = 0; x < S; x++)
                    {
                        float fx = x * cells / (float)S; int x0 = (int)fx; float tx = fx - x0; int x1 = (x0 + 1) % cells;
                        tx = tx * tx * (3f - 2f * tx);
                        float a = Mathf.Lerp(grid[y0 * cells + x0], grid[y0 * cells + x1], tx);
                        float b = Mathf.Lerp(grid[y1 * cells + x0], grid[y1 * cells + x1], tx);
                        result[y * S + x] += Mathf.Lerp(a, b, ty) * amp;
                    }
                }
                total += amp; amp *= 0.5f;
            }
            for (int i = 0; i < result.Length; i++) result[i] /= total * 0.5f;
            return result;
        }
    }
}
