using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// November trees, by kind and by how long they have stood: yard maples and silver maples that close the sky
    /// over a back lot, the ailanthus, sumac, mulberry and box elder that come up on any ground nobody mows, and
    /// the whips along a fence line. All bare; sumac keeps its dark red heads, spruce and hemlock keep their green.
    /// Built at the origin, y up.
    /// </summary>
    public static class LotTrees
    {
        static float F(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }
        static bool Chance(System.Random r, float p) { return r.NextDouble() < p; }

        sealed class Habit
        {
            public float Height, Trunk, Spread, Up, Taper = 0.62f, Shorten = 0.68f, Lean;
            public int Depth, Kids = 2, Stems = 1;
            public bool Heads;                       // sumac's seed heads at the tips
        }

        /// <summary>Builds the tree and returns its trunk's thickness at the ground, or 0 when it is too slight to walk into.</summary>
        public static float Build(MeshBuilder mb, string kind, string size, System.Random r, int age = 0)
        {
            kind = kind ?? "maple"; size = size ?? "small";
            if (size == "stump" || kind == "stump")
            {
                float rad = F(r, 0.25f, 0.5f);
                mb.Prism("bark", Vector3.zero, rad, F(r, 0.25f, 0.6f), 7, rad * 0.9f);
                return 0f;
            }
            if (kind == "bramble" || kind == "fireweed_clump") { Bramble(mb, r, size == "scrub" ? 0.9f : 1.5f); return 0f; }
            if (kind == "spruce" || kind == "hemlock" || kind == "yew" || kind == "cedar" || kind == "pine")
                return Conifer(mb, r, size == "big" || size == "wood" ? F(r, 11f, 17f) : size == "small" ? F(r, 4f, 7f) : F(r, 1.5f, 3f), kind == "yew" || kind == "cedar");

            var h = new Habit();
            switch (size)
            {
                case "scrub": h.Height = F(r, 1.6f, 3.4f); h.Trunk = F(r, 0.03f, 0.055f); h.Depth = 1; h.Stems = 2 + r.Next(4); h.Spread = 0.5f; h.Up = 0.9f; break;
                case "hedge": h.Height = F(r, 1.8f, 3.0f); h.Trunk = F(r, 0.04f, 0.07f); h.Depth = 2; h.Stems = 3 + r.Next(3); h.Spread = 0.9f; h.Up = 0.5f; break;
                case "small": h.Height = F(r, 4.2f, 7.0f); h.Trunk = F(r, 0.10f, 0.18f); h.Depth = 3; h.Spread = 0.9f; h.Up = 0.55f; break;
                case "medium": h.Height = F(r, 7f, 10f); h.Trunk = F(r, 0.18f, 0.3f); h.Depth = 3; h.Spread = 0.95f; h.Up = 0.5f; break;
                default: h.Height = F(r, 12f, 17f); h.Trunk = F(r, 0.45f, 0.75f); h.Depth = 4; h.Kids = 3; h.Spread = 1.0f; h.Up = 0.45f; break;
            }
            switch (kind)
            {
                case "ailanthus": h.Up += 0.35f; h.Spread *= 0.75f; h.Taper = 0.7f; if (size == "small") { h.Depth = 2; h.Kids = 3; } break;      // stout, few, reaching up
                case "sumac": h.Height *= 0.75f; h.Spread *= 1.25f; h.Up -= 0.1f; h.Heads = true; h.Lean = F(r, 0.1f, 0.3f); break;                // forked and flat-topped
                case "mulberry": h.Height *= 0.8f; h.Spread *= 1.35f; h.Up -= 0.2f; h.Lean = F(r, 0.05f, 0.25f); break;                           // low, crooked, wide
                case "box_elder": h.Stems = Mathf.Max(h.Stems, size == "scrub" ? h.Stems : 2); h.Lean = F(r, 0.15f, 0.4f); h.Spread *= 1.2f; break; // leaning, two trunks
                case "silver_maple": h.Height *= 1.15f; h.Up += 0.2f; h.Spread *= 1.1f; h.Kids = 3; break;                                         // tall vase
                case "willow": h.Spread *= 1.4f; h.Up -= 0.25f; h.Lean = F(r, 0.1f, 0.3f); break;
                case "birch": case "poplar": case "aspen": h.Up += 0.4f; h.Spread *= 0.6f; h.Trunk *= 0.7f; break;
                case "oak": case "sycamore": case "beech": h.Spread *= 1.25f; h.Trunk *= 1.15f; break;
                case "apple": case "pear": case "sour_cherry": case "hawthorn": h.Height = Mathf.Min(h.Height, F(r, 3.5f, 5.5f)); h.Spread *= 1.3f; h.Up -= 0.15f; h.Trunk = Mathf.Min(h.Trunk, 0.22f); break;
            }
            // Grown from nothing since the house went: sized by its years, and the clonal kinds (sumac, ailanthus, box elder,
            // locust) a thicket of stems, not one tree (evaluations Q and R: one even mature tree everywhere).
            if (age > 0 && size != "big")
            {
                h.Height = Mathf.Clamp(1.2f + 0.38f * age * F(r, 0.8f, 1.15f), 1.8f, 9f);
                h.Trunk = Mathf.Clamp(0.011f * age, 0.03f, 0.2f);
                h.Depth = age < 8 ? 2 : 3;
                if (kind == "sumac" || kind == "ailanthus" || kind == "box_elder" || kind == "black_locust") { h.Stems = 2 + r.Next(3); h.Spread *= 1.2f; }
            }
            // Pale-barked kinds in a grey-white bark, not the white trim paint that read as an untextured tree.
            string bark = kind == "birch" || kind == "aspen" || kind == "sycamore" ? "bark_pale" : "bark";
            for (int s = 0; s < h.Stems; s++)
            {
                var foot = h.Stems == 1 ? Vector3.zero : new Vector3(F(r, -0.35f, 0.35f), 0, F(r, -0.35f, 0.35f)) * (size == "big" ? 1.2f : 0.7f);
                var dir = (Vector3.up + new Vector3(F(r, -1f, 1f), 0, F(r, -1f, 1f)) * (h.Lean + (h.Stems > 1 ? 0.18f : 0.03f))).normalized;
                float first = h.Height * (h.Depth <= 1 ? F(r, 0.55f, 0.8f) : F(r, 0.3f, 0.42f)) * (h.Stems > 1 ? F(r, 0.7f, 1f) : 1f);
                float thick = h.Trunk * (h.Stems > 1 ? F(r, 0.6f, 1f) : 1f);
                if (size == "big" || size == "wood") mb.Prism(bark, foot, thick * 0.75f, 0.5f, 6, thick * 0.52f);       // the root flare
                Branch(mb, r, h, bark, foot, dir, first, thick, 0);
            }
            return size == "scrub" || size == "hedge" ? 0f : h.Trunk;
        }

        /// <summary>
        /// A tree of the woods, cheap: seen across a field or from the air, never up close. A tapered trunk, two or three
        /// limbs, and a crown of fine twigs drawn as one low-sided haze; oaks and beeches keep their brown leaves into
        /// November, the rest are grey. Conifers are a trunk and two tiers. About 50 to 80 triangles. Returns the trunk's
        /// thickness at the ground.
        /// </summary>
        public static float BuildWoods(MeshBuilder mb, string kind, string size, System.Random r)
        {
            kind = kind ?? "maple"; size = size ?? "medium";
            float tall = size == "big" || size == "wood" ? F(r, 14f, 21f) : size == "medium" ? F(r, 8f, 13f) : F(r, 2.5f, 5f);
            if (kind == "bramble" || kind == "fireweed_clump" || size == "scrub")
            {
                // A low thicket: one squat haze.
                float w = F(r, 0.8f, 1.6f);
                mb.Prism(kind == "sumac" ? "twigs_red" : "twigs", new Vector3(0, 0.05f, 0), w, F(r, 0.8f, 1.6f), 5, w * 0.45f);
                return 0f;
            }
            if (kind == "spruce" || kind == "hemlock" || kind == "pine" || kind == "cedar")
            {
                float trunk = tall * 0.03f;
                mb.Prism("bark", Vector3.zero, trunk, tall * 0.9f, 4, trunk * 0.3f);
                float skirt = tall * F(r, 0.2f, 0.26f);
                mb.Prism("evergreen", new Vector3(0, tall * 0.15f, 0), skirt, tall * 0.5f, 6, skirt * 0.35f);
                mb.Prism("evergreen", new Vector3(0, tall * 0.5f, 0), skirt * 0.7f, tall * 0.5f, 6, 0.05f);
                return trunk * 2f;
            }
            float thick = tall * F(r, 0.022f, 0.032f);
            float fork = tall * F(r, 0.3f, 0.42f);
            var lean = new Vector3(F(r, -1f, 1f), 0, F(r, -1f, 1f)) * tall * 0.03f;
            var top = Vector3.up * fork + lean;
            mb.Prism("bark", Vector3.zero, thick * 0.5f, fork, 4, thick * 0.32f);
            // Not one Y on every tree (evaluations Q and R): a straight leader on birch and poplar, two to four limbs on
            // the rest, each with a bend half way, and the odd tree leaning or forked low.
            bool leader = kind == "birch" || kind == "poplar" || r.NextDouble() < 0.2;
            int limbs = leader ? 1 + r.Next(2) : (size == "small" ? 2 : 2 + r.Next(3));
            float turn = F(r, 0f, 6.28f), spread = kind == "birch" || kind == "poplar" ? 0.16f : F(r, 0.18f, 0.3f);
            if (leader) Stick(mb, "bark", top, top + Vector3.up * tall * F(r, 0.35f, 0.5f) + lean, thick * 0.4f);
            for (int i = 0; i < limbs; i++)
            {
                float a = turn + i * 6.28f / limbs + F(r, -0.5f, 0.5f);
                float rise = tall * F(r, 0.2f, 0.4f) * (leader ? 0.6f : 1f);
                var tip = top + new Vector3(Mathf.Cos(a) * tall * spread, rise, Mathf.Sin(a) * tall * spread);
                var bend = Vector3.Lerp(top, tip, 0.5f) + new Vector3(F(r, -1f, 1f), F(r, 0f, 0.5f), F(r, -1f, 1f)) * tall * 0.04f;
                Stick(mb, "bark", top, bend, thick * 0.45f);
                Stick(mb, "bark", bend, tip, thick * 0.3f);
            }
            // The crown in November: bare twigs on two or three crossed cards, see-through, grey-brown with a thin haze;
            // a few oaks and beeches still hold brown leaves. Narrow on birch and poplar.
            bool leafy = (kind == "oak" || kind == "beech") && r.NextDouble() < 0.5;
            string card = leafy ? "twigs_leaves" : "twigs_bare";
            float wide = tall * (kind == "birch" || kind == "poplar" ? F(r, 0.38f, 0.5f) : F(r, 0.55f, 0.8f));
            float y0 = fork * 0.45f, y1 = tall * F(r, 0.95f, 1.05f);
            int planes = r.NextDouble() < 0.5 ? 2 : 3;
            for (int i = 0; i < planes; i++)
            {
                float a = turn + i * Mathf.PI / planes + F(r, -0.2f, 0.2f);
                var across = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (wide * 0.5f);
                var foot = lean * 0.5f + Vector3.up * y0;
                var head = lean * 1.4f + Vector3.up * y1;
                mb.Panel(card, foot - across, foot + across, head + across, head - across);
                mb.Panel(card, foot + across, foot - across, head - across, head + across);
            }
            return thick;
        }

        /// <summary>A three-sided limb with no ends: six triangles.</summary>
        static void Stick(MeshBuilder mb, string mat, Vector3 a, Vector3 b, float thick)
        {
            var dir = (b - a).normalized;
            var side = Vector3.Cross(Mathf.Abs(dir.y) > 0.9f ? Vector3.right : Vector3.up, dir).normalized;
            var up = Vector3.Cross(dir, side);
            float r0 = thick * 0.5f, r1 = thick * 0.15f;
            var o = new Vector3[3];
            for (int i = 0; i < 3; i++) { float t = i * 2.094f; o[i] = side * Mathf.Cos(t) + up * Mathf.Sin(t); }
            for (int i = 0; i < 3; i++)
            {
                var p = o[i]; var q = o[(i + 1) % 3];
                mb.QuadFacing(mat, a + p * r0, a + q * r0, b + q * r1, b + p * r1, (p + q).normalized);
            }
        }

        static void Branch(MeshBuilder mb, System.Random r, Habit h, string bark, Vector3 from, Vector3 dir, float length, float thick, int depth)
        {
            // A long limb is never straight: one kink on the way.
            var mid = from + dir * (length * 0.55f) + new Vector3(F(r, -1f, 1f), 0, F(r, -1f, 1f)) * (length * 0.05f);
            var to = from + dir * length + new Vector3(F(r, -1f, 1f), F(r, -0.3f, 0.3f), F(r, -1f, 1f)) * (length * 0.04f);
            float end = thick * h.Taper;
            if (length > 1.6f)
            {
                mb.Beam(bark, from, mid, thick, (thick + end) * 0.5f);
                mb.Beam(bark, mid, to, (thick + end) * 0.5f, end);
            }
            else mb.Beam(bark, from, to, thick, end);
            if (depth >= h.Depth)
            {
                if (h.Heads && Chance(r, 0.3f)) mb.Prism("sumac_red", to + Vector3.down * 0.06f, 0.04f, F(r, 0.09f, 0.14f), 4, 0.02f);     // a few dried heads left, small and dark
                else if (depth > 0)
                {
                    // Twigs: two or three fine ends, so the crown reads as a haze and not as sticks.
                    int twigs = 2 + r.Next(2);
                    for (int i = 0; i < twigs; i++)
                    {
                        var td = (dir + new Vector3(F(r, -1f, 1f), F(r, -0.2f, 0.6f), F(r, -1f, 1f)) * 0.8f).normalized;
                        mb.Beam(bark, to, to + td * length * F(r, 0.45f, 0.75f), end * 0.7f, end * 0.3f);
                    }
                }
                return;
            }
            int kids = depth == 0 ? Mathf.Max(h.Kids, 2) : 2 + (Chance(r, 0.35f) ? 1 : 0);
            float turn = F(r, 0f, 6.28f);
            int lead = r.Next(kids);                                         // one limb takes over; the others lose out
            for (int i = 0; i < kids; i++)
            {
                float ang = turn + i * 6.28f / kids + F(r, -1.0f, 1.0f);
                var outward = new Vector3(Mathf.Cos(ang), 0, Mathf.Sin(ang));
                bool main = i == lead;
                var d = (dir * (main ? 0.8f : 0.45f) + outward * h.Spread * F(r, 0.4f, 1.1f) + Vector3.up * (h.Up + F(r, -0.25f, 0.3f))).normalized;
                var at = main ? to : Vector3.Lerp(mid, to, F(r, 0.35f, 1f));   // side limbs leave the stem where they like
                float len = length * (main ? h.Shorten + F(r, 0.05f, 0.18f) : h.Shorten * F(r, 0.45f, 0.85f));
                if (depth >= 1 && !main && Chance(r, 0.14f))
                {
                    // A limb broken off in a storm: a stub, nothing beyond it.
                    mb.Beam(bark, at, at + d * len * F(r, 0.15f, 0.3f), end * 0.9f, end * 0.75f);
                    continue;
                }
                Branch(mb, r, h, bark, at, d, len, end * (main ? 1f : F(r, 0.6f, 0.85f)), depth + 1);
            }
            // The leader carries on up through the crown of a tall tree.
            if (depth == 0 && h.Depth >= 3 && Chance(r, 0.7f))
                Branch(mb, r, h, bark, to, (dir + new Vector3(F(r, -0.15f, 0.15f), 0, F(r, -0.15f, 0.15f))).normalized, length * 0.7f, end * 0.9f, depth + 1);
        }

        static void Bramble(MeshBuilder mb, System.Random r, float height)
        {
            int canes = 7 + r.Next(5);
            for (int i = 0; i < canes; i++)
            {
                var foot = new Vector3(F(r, -0.5f, 0.5f), 0, F(r, -0.5f, 0.5f));
                var top = foot + new Vector3(F(r, -0.7f, 0.7f), height * F(r, 0.6f, 1f), F(r, -0.7f, 0.7f));
                var tip = top + new Vector3(F(r, -0.9f, 0.9f), -height * F(r, 0.3f, 0.8f), F(r, -0.9f, 0.9f));
                mb.Beam("bark", foot, top, 0.025f, 0.02f);
                mb.Beam("bark", top, tip, 0.02f, 0.01f);
            }
        }

        static float Conifer(MeshBuilder mb, System.Random r, float height, bool round)
        {
            float trunk = height * 0.035f;
            mb.Prism("bark", Vector3.zero, trunk, height * 0.92f, 6, trunk * 0.25f);
            int tiers = round ? 3 : Mathf.Clamp(Mathf.RoundToInt(height / 2.2f), 3, 7);
            float skirt = round ? height * 0.35f : height * F(r, 0.2f, 0.26f), y = height * (round ? 0.12f : 0.16f);
            for (int i = 0; i < tiers; i++)
            {
                float t = i / (float)tiers, tierH = (height - y) / (tiers - i) * 1.35f;
                float rad = skirt * (1f - t * 0.82f) * F(r, 0.88f, 1.1f);
                mb.Prism("evergreen", new Vector3(F(r, -0.08f, 0.08f), y, F(r, -0.08f, 0.08f)), rad, tierH, 7, rad * 0.12f);
                y += tierH * 0.62f;
            }
            return trunk * 2f;
        }
    }
}
