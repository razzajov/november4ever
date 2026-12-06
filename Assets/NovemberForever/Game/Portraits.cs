using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// The 2D portrait slot. Uses real art at Resources/Portraits/&lt;id&gt;/&lt;mood&gt; when it exists.
    /// Until then it draws a placeholder face per mood so the mood tag is visible.
    /// </summary>
    public sealed class Portraits
    {
        const int Size = 128;
        readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        public Texture2D Get(LocalDef def, string mood)
        {
            string key = def.Id + "/" + mood;
            Texture2D tex;
            if (cache.TryGetValue(key, out tex)) return tex;
            tex = Resources.Load<Texture2D>("Portraits/" + key);
            if (tex == null) tex = Draw(def, mood);
            cache[key] = tex;
            return tex;
        }

        struct Face
        {
            public float Brow;      // + inner ends up (worried), - inner ends down (cross)
            public float Mouth;     // + smile, - frown
            public float Skew;      // one-sided mouth
            public float Eyes;      // 0 closed .. 1 open
            public float Look;      // sideways glance
            public float Open;      // mouth open, for a sigh
        }

        static Face FaceFor(string mood)
        {
            switch (mood)
            {
                case "guarded": return new Face { Brow = -0.35f, Mouth = -0.05f, Eyes = 0.55f };
                case "smirk": return new Face { Brow = -0.1f, Mouth = 0.45f, Skew = 1f, Eyes = 0.7f };
                case "irritated": return new Face { Brow = -0.9f, Mouth = -0.45f, Eyes = 0.6f };
                case "distracted": return new Face { Brow = 0.1f, Mouth = 0f, Eyes = 0.8f, Look = 1f };
                case "sigh": return new Face { Brow = 0.4f, Mouth = -0.2f, Eyes = 0.2f, Open = 1f };
                case "warm": return new Face { Brow = 0.25f, Mouth = 0.8f, Eyes = 0.7f };
                case "hurt": return new Face { Brow = 0.9f, Mouth = -0.75f, Eyes = 0.75f };
                default: return new Face { Mouth = 0f, Eyes = 0.8f };
            }
        }

        static Texture2D Draw(LocalDef def, string mood)
        {
            var face = FaceFor(mood);
            var tint = new Color(def.Color[0], def.Color[1], def.Color[2]);
            var back = Color.Lerp(tint, new Color(0.2f, 0.2f, 0.22f), 0.7f);
            var skin = new Color(0.74f, 0.66f, 0.6f);
            var coat = Color.Lerp(tint, Color.black, 0.25f);
            var ink = new Color(0.12f, 0.1f, 0.1f);

            var px = new Color[Size * Size];
            for (int i = 0; i < px.Length; i++) px[i] = back;

            Ellipse(px, 64, 12, 52, 34, coat);            // shoulders
            Ellipse(px, 64, 72, 30, 36, skin);            // head
            Ellipse(px, 64, 100, 31, 14, Color.Lerp(tint, ink, 0.6f)); // hair

            // Eyes.
            float eyeH = 1.5f + 4.5f * face.Eyes;
            Ellipse(px, 52 + face.Look * 3, 76, 4, eyeH, ink);
            Ellipse(px, 76 + face.Look * 3, 76, 4, eyeH, ink);

            // Brows: inner ends move up or down.
            Line(px, 44, 86, 58, 86 + face.Brow * 5f, ink, 2.2f);
            Line(px, 84, 86, 70, 86 + face.Brow * 5f, ink, 2.2f);

            // Mouth: three points, bent by the mood.
            float my = 54, bend = face.Mouth * 7f;
            float left = my + (face.Skew > 0 ? 0 : bend), right = my + bend;
            Line(px, 52, left, 64, my - bend * 0.3f, ink, 2.2f);
            Line(px, 64, my - bend * 0.3f, 76, right, ink, 2.2f);
            if (face.Open > 0) Ellipse(px, 64, my - 2, 5, 3.5f, ink);

            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point; // chunky on purpose
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        static void Ellipse(Color[] px, float cx, float cy, float rx, float ry, Color c)
        {
            for (int y = Mathf.Max(0, (int)(cy - ry)); y <= Mathf.Min(Size - 1, (int)(cy + ry)); y++)
                for (int x = Mathf.Max(0, (int)(cx - rx)); x <= Mathf.Min(Size - 1, (int)(cx + rx)); x++)
                {
                    float dx = (x - cx) / rx, dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) px[y * Size + x] = c;
                }
        }

        static void Line(Color[] px, float x0, float y0, float x1, float y1, Color c, float width)
        {
            int steps = (int)(Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 2) + 1;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                Ellipse(px, Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t), width / 2, width / 2, c);
            }
        }
    }
}
