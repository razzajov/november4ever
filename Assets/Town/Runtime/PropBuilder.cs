using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Grey-box street furniture. Each piece is built around its own origin at ground level.
    /// Pieces that face something face +Z. A prefab of the same id in the TownKit replaces any of them.
    /// </summary>
    public static class PropBuilder
    {
        public static bool Build(MeshBuilder mb, string kind, System.Random rng, string color)
        {
            switch (kind)
            {
                case "car": Car(mb, rng, color); return true;
                case "bench": Bench(mb); return true;
                case "bin": mb.Prism("metal_dark", Vector3.zero, 0.26f, 0.9f, 8, 0.3f); return true;
                case "hydrant": Hydrant(mb); return true;
                case "mailbox": Mailbox(mb); return true;
                case "sign_post": SignPost(mb); return true;
                case "tree": Tree(mb, rng); return true;
                case "bus_shelter": BusShelter(mb); return true;
                case "pole": Pole(mb, rng); return true;
                case "streetlight": Streetlight(mb); return true;
                case "barricade": Barricade(mb); return true;
            }
            return false;
        }

        /// <summary>Thin things get a capsule collider, the rest a box.</summary>
        public static bool IsThin(string kind)
        {
            return kind == "pole" || kind == "streetlight" || kind == "sign_post" || kind == "tree";
        }

        /// <summary>Length runs along X.</summary>
        static void Car(MeshBuilder mb, System.Random rng, string color)
        {
            string paint = string.IsNullOrEmpty(color) ? TownPalette.CarPaints[rng.Next(TownPalette.CarPaints.Length)] : color;
            bool wagon = rng.NextDouble() < 0.4;
            float c0 = wagon ? -2.0f : -1.15f, c1 = 0.65f;
            mb.Box(paint, new Vector3(-2.2f, 0.28f, -0.86f), new Vector3(2.2f, 0.88f, 0.86f));
            mb.Box("glass", new Vector3(c0, 0.88f, -0.78f), new Vector3(c1, 1.34f, 0.78f));
            mb.Box(paint, new Vector3(c0 + 0.06f, 1.34f, -0.76f), new Vector3(c1 - 0.2f, 1.40f, 0.76f));
            mb.Box("metal_dark", new Vector3(-2.27f, 0.32f, -0.84f), new Vector3(-2.2f, 0.52f, 0.84f));
            mb.Box("metal_dark", new Vector3(2.2f, 0.32f, -0.84f), new Vector3(2.27f, 0.52f, 0.84f));
            foreach (float x in new[] { -1.35f, 1.35f })
            {
                mb.Box("tyre", new Vector3(x - 0.32f, 0, 0.68f), new Vector3(x + 0.32f, 0.64f, 0.89f));
                mb.Box("tyre", new Vector3(x - 0.32f, 0, -0.89f), new Vector3(x + 0.32f, 0.64f, -0.68f));
            }
        }

        static void Bench(MeshBuilder mb)
        {
            mb.Box("wood", new Vector3(-0.8f, 0.40f, -0.22f), new Vector3(0.8f, 0.46f, 0.25f));
            mb.Box("wood", new Vector3(-0.8f, 0.52f, -0.25f), new Vector3(0.8f, 0.9f, -0.19f));
            foreach (float x in new[] { -0.7f, 0.7f })
                mb.Box("metal_dark", new Vector3(x - 0.03f, 0, -0.25f), new Vector3(x + 0.03f, 0.9f, 0.22f));
        }

        static void Hydrant(MeshBuilder mb)
        {
            mb.Prism("hydrant", Vector3.zero, 0.11f, 0.55f, 6);
            mb.Prism("hydrant", new Vector3(0, 0.55f, 0), 0.08f, 0.12f, 6, 0.03f);
            mb.Box("hydrant", new Vector3(-0.18f, 0.32f, -0.05f), new Vector3(0.18f, 0.42f, 0.05f));
        }

        static void Mailbox(MeshBuilder mb)
        {
            mb.Box("mailbox", new Vector3(-0.28f, 0.28f, -0.25f), new Vector3(0.28f, 1.15f, 0.25f));
            mb.Box("mailbox", new Vector3(-0.26f, 1.15f, -0.2f), new Vector3(0.26f, 1.24f, 0.2f));
            foreach (float x in new[] { -0.22f, 0.22f })
                foreach (float z in new[] { -0.19f, 0.19f })
                    mb.Box("metal_dark", new Vector3(x - 0.03f, 0, z - 0.03f), new Vector3(x + 0.03f, 0.28f, z + 0.03f));
        }

        static void SignPost(MeshBuilder mb)
        {
            mb.Prism("metal", Vector3.zero, 0.03f, 2.5f, 4);
            mb.Box("sign_white", new Vector3(-0.2f, 1.95f, 0.03f), new Vector3(0.2f, 2.45f, 0.05f));
        }

        static void Pole(MeshBuilder mb, System.Random rng)
        {
            mb.Prism("wood_pole", Vector3.zero, 0.15f, 8.6f, 6, 0.11f);
            mb.Box("wood_pole", new Vector3(-0.06f, 7.9f, -1.1f), new Vector3(0.06f, 8.02f, 1.1f));
            if (rng.NextDouble() < 0.4) mb.Prism("metal", new Vector3(0.28f, 6.6f, 0), 0.2f, 0.75f, 6);
        }

        /// <summary>The arm reaches toward +Z.</summary>
        static void Streetlight(MeshBuilder mb)
        {
            mb.Prism("metal", Vector3.zero, 0.1f, 7.2f, 6, 0.07f);
            mb.Beam("metal", new Vector3(0, 7.1f, 0), new Vector3(0, 7.5f, 2.2f), 0.09f);
            mb.Box("metal_dark", new Vector3(-0.16f, 7.42f, 2.0f), new Vector3(0.16f, 7.54f, 2.7f));
            mb.Box("trim", new Vector3(-0.12f, 7.39f, 2.1f), new Vector3(0.12f, 7.42f, 2.6f));
        }

        /// <summary>Open toward +Z.</summary>
        static void BusShelter(MeshBuilder mb)
        {
            foreach (float x in new[] { -1.5f, 1.5f })
                foreach (float z in new[] { -0.6f, 0.6f })
                    mb.Prism("metal_dark", new Vector3(x, 0, z), 0.04f, 2.4f, 4);
            mb.Box("metal_dark", new Vector3(-1.7f, 2.4f, -0.75f), new Vector3(1.7f, 2.5f, 0.75f));
            mb.Box("glass", new Vector3(-1.5f, 0.3f, -0.62f), new Vector3(1.5f, 2.3f, -0.58f));
            mb.Box("glass", new Vector3(-1.52f, 0.3f, -0.6f), new Vector3(-1.48f, 2.3f, 0.2f));
            mb.Box("glass", new Vector3(1.48f, 0.3f, -0.6f), new Vector3(1.52f, 2.3f, 0.2f));
            mb.Box("wood", new Vector3(-1.1f, 0.42f, -0.5f), new Vector3(1.1f, 0.48f, -0.15f));
            foreach (float x in new[] { -1.0f, 1.0f })
                mb.Box("metal_dark", new Vector3(x - 0.03f, 0, -0.5f), new Vector3(x + 0.03f, 0.42f, -0.15f));
        }

        static void Barricade(MeshBuilder mb)
        {
            mb.Box("sign_orange", new Vector3(-1.0f, 0.75f, -0.03f), new Vector3(1.0f, 1.0f, 0.03f));
            mb.Box("sign_white", new Vector3(-1.0f, 0.35f, -0.03f), new Vector3(1.0f, 0.55f, 0.03f));
            foreach (float x in new[] { -0.85f, 0.85f })
            {
                mb.Beam("metal", new Vector3(x, 1.02f, 0), new Vector3(x, 0, 0.35f), 0.06f);
                mb.Beam("metal", new Vector3(x, 1.02f, 0), new Vector3(x, 0, -0.35f), 0.06f);
            }
        }

        static void Tree(MeshBuilder mb, System.Random rng)
        {
            float height = 2.6f + (float)rng.NextDouble() * 1.2f;
            Branch(mb, rng, Vector3.zero, Vector3.up, height, 0.34f, 0);
        }

        static void Branch(MeshBuilder mb, System.Random rng, Vector3 from, Vector3 dir, float length, float thickness, int depth)
        {
            var to = from + dir * length;
            mb.Beam("bark", from, to, thickness, thickness * 0.62f);
            if (depth >= 4) return;
            int kids = depth == 0 ? 3 : 2 + (rng.NextDouble() < 0.35 ? 1 : 0);
            for (int i = 0; i < kids; i++)
            {
                var spread = new Vector3((float)rng.NextDouble() - 0.5f, 0.15f + (float)rng.NextDouble() * 0.5f, (float)rng.NextDouble() - 0.5f) * 1.5f;
                var d = (dir * 0.9f + spread).normalized;
                Branch(mb, rng, to, d, length * (0.62f + (float)rng.NextDouble() * 0.15f), thickness * 0.6f, depth + 1);
            }
        }
    }
}
