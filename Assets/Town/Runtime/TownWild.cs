using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// What stands outside the lots: the woods round the town, the three works at its south and west edge (the
    /// waterworks, the salt shed, the substation), the tannery ruin and its stack, the farm land, the church's own
    /// read on Ridge, and the bypass's piers. Low-poly, in the town's 2008 style. Nothing here rolls the town's
    /// shared dice (_rng): each piece throws its own, so the rest of the town comes out as it did.
    /// </summary>
    public sealed partial class TownGenerator
    {
        static void WildPalette()
        {
            TownPalette.Define("twigs", "bark", 1.5f, 0.37f, 0.35f, 0.34f);
            TownPalette.Define("twigs_red", "bark", 1.5f, 0.40f, 0.30f, 0.27f);
            TownPalette.Define("leaves_held", "dirt", 2f, 0.47f, 0.35f, 0.24f);
            TownPalette.Define("salt", "stucco", 3f, 0.80f, 0.80f, 0.78f);
            TownPalette.Define("furrow", "furrow", 6f, 0.42f, 0.36f, 0.30f);
            TownPalette.Define("stubble", "stubble", 4f, 0.60f, 0.54f, 0.40f);
            TownPalette.Define("stubble_meadow", "stubble", 5f, 0.53f, 0.51f, 0.39f);
            TownPalette.Define("tank_water", "water", 4f, 0.21f, 0.25f, 0.25f);
            TownPalette.Define("soot", "brick", 2.4f, 0.30f, 0.26f, 0.24f);
            TownPalette.Define("porcelain", "plain", 2f, 0.55f, 0.42f, 0.32f);
            TownPalette.Define("louvre", "wood", 1.4f, 0.24f, 0.23f, 0.22f);
            TownPalette.Define("riprap", "gravel", 0.7f, 0.50f, 0.49f, 0.47f);
            TownPalette.Define("woods_floor", "dirt", 3f, 0.27f, 0.25f, 0.22f);
        }

        // ---- Woods ----

        void WoodsTree(LotTreeSpec t, Vector3 pos, System.Random r)
        {
            var mb = Chunk(_woodsChunks, pos);
            mb.Matrix = Matrix4x4.TRS(pos, Quaternion.Euler(LotF(r, -7f, 7f), LotF(r, 0, 360f), LotF(r, -7f, 7f)), Vector3.one * LotF(r, 0.8f, 1.15f));
            float trunk = LotTrees.BuildWoods(mb, t.Kind, t.Size, r);
            mb.Matrix = Matrix4x4.identity;
            // Only the first row, the trees that stand where someone can walk up to them, is solid.
            if (trunk < 0.1f || (Hits(Around(t.X, t.Z, 6f)) & (BCorridor | BWalk | BBuilding | BLots)) == 0) return;
            var go = new GameObject("tree");
            go.transform.SetParent(_props, false);
            go.transform.localPosition = pos;
            var capsule = go.AddComponent<CapsuleCollider>();
            capsule.radius = trunk * 0.5f + 0.05f;
            capsule.height = 3f;
            capsule.center = new Vector3(0, 1.5f, 0);
        }

        /// <summary>
        /// The woods that wall the town (shortfall evaluations S and T: the hills were bare brown planes, the town sat on a
        /// plain): every woods area is planted solid out past the fog with cheap trees, a trunk and two crossed crown
        /// cards each, an eighth of them hemlock, close enough together that from the street and the air the slopes read
        /// as a dark mass of woods. The planned trees near the town are left as they are; this fills between them and beyond.
        /// </summary>
        void HillWoods(List<LotTreeSpec> planted)
        {
            if (_l.Areas == null) return;
            // Where the planned trees stand, so the fill does not stand in them.
            var taken = new HashSet<long>();
            System.Func<float, float, long> cell = (x, z) => ((long)Mathf.FloorToInt(x / 4f) << 32) ^ (uint)Mathf.FloorToInt(z / 4f);
            if (planted != null) foreach (var p in planted) taken.Add(cell(p.X, p.Z));
            float bx0 = _l.BoundsX[0] - 320f, bx1 = _l.BoundsX[1] + 320f, bz0 = _l.BoundsZ[0] - 320f, bz1 = _l.BoundsZ[1] + 320f;
            int made = 0;
            foreach (var a in _l.Areas)
            {
                if (a.Kind != "woods" || a.Outline == null || a.Outline.Count < 3) continue;
                float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
                foreach (var q in a.Outline) { x0 = Mathf.Min(x0, q[0]); x1 = Mathf.Max(x1, q[0]); z0 = Mathf.Min(z0, q[1]); z1 = Mathf.Max(z1, q[1]); }
                x0 = Mathf.Max(x0, bx0); x1 = Mathf.Min(x1, bx1); z0 = Mathf.Max(z0, bz0); z1 = Mathf.Min(z1, bz1);
                var dice = LotDice(x0, z0, 71);
                const float step = 6.5f;
                for (float x = x0; x < x1; x += step)
                    for (float z = z0; z < z1; z += step)
                    {
                        float px = x + LotF(dice, -2.6f, 2.6f), pz = z + LotF(dice, -2.6f, 2.6f);
                        if (!InOutline(a.Outline, px, pz)) continue;
                        bool near = px > _l.BoundsX[0] - 70f && px < _l.BoundsX[1] + 70f && pz > _l.BoundsZ[0] - 70f && pz < _l.BoundsZ[1] + 70f;
                        if (near && (taken.Contains(cell(px, pz)) || LotF(dice, 0f, 1f) < 0.45f)) continue;    // thinner among the planned trees
                        if (OnRoad(new Vector2(px, pz), 3f)) continue;
                        var pos = new Vector3(px, _curb - 0.03f + TownTerrain.Height(px, pz), pz);
                        var mb = Chunk(_woodsChunks, pos);
                        float tall = LotF(dice, 11f, 19f);
                        float turn = LotF(dice, 0f, Mathf.PI);
                        if (LotF(dice, 0f, 1f) < 0.13f)
                        {
                            float skirt = tall * LotF(dice, 0.2f, 0.26f);
                            mb.Prism("evergreen", pos + new Vector3(0, tall * 0.1f, 0), skirt, tall * 0.55f, 5, skirt * 0.35f);
                            mb.Prism("evergreen", pos + new Vector3(0, tall * 0.5f, 0), skirt * 0.7f, tall * 0.5f, 5, 0.05f);
                        }
                        else
                        {
                            var lean = new Vector3(LotF(dice, -1f, 1f), 0, LotF(dice, -1f, 1f)) * tall * 0.03f;
                            mb.Prism("bark", pos, tall * 0.013f, tall * 0.5f, 3, tall * 0.008f);
                            float wide = tall * LotF(dice, 0.5f, 0.75f), y0 = tall * LotF(dice, 0.15f, 0.3f);
                            for (int k = 0; k < 2; k++)
                            {
                                float ang = turn + k * Mathf.PI * 0.5f;
                                var across = new Vector3(Mathf.Cos(ang), 0, Mathf.Sin(ang)) * (wide * 0.5f);
                                Vector3 foot = pos + Vector3.up * y0, head = pos + lean + Vector3.up * tall;
                                mb.Panel("twigs_dense", foot - across, foot + across, head + across, head - across);
                                mb.Panel("twigs_dense", foot + across, foot - across, head - across, head + across);
                            }
                        }
                        made++;
                    }
            }
            LastHillTrees = made;
        }

        public static int LastHillTrees;
        // ---- Shared pieces ----

        /// <summary>A builder for one structure in its own space, set down level at the ground under (x, z).</summary>
        GameObject Structure(MeshBuilder mb, string name, float x, float z, float yaw)
        {
            var go = mb.ToObject(name, _scenery, _pal, false);
            go.transform.localPosition = new Vector3(x, _curb - 0.03f + TownTerrain.Height(x, z), z);
            go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            return go;
        }

        /// <summary>A solid box people cannot walk through, in a structure's space.</summary>
        void Solid(Transform parent, Vector3 centre, Vector3 size)
        {
            var go = new GameObject("Solid");
            go.transform.SetParent(_blockers, false);
            go.transform.position = parent.TransformPoint(centre);
            go.transform.rotation = parent.rotation;
            go.AddComponent<BoxCollider>().size = size;
        }

        /// <summary>Walls and a pitched roof over x0..x1, z0..z1: the ridge runs along z, or along x.</summary>
        static void Gable(MeshBuilder mb, string wall, string roof, float x0, float x1, float z0, float z1, float eave, float ridge, bool alongZ, float o)
        {
            if (wall != null) mb.Box(wall, new Vector3(x0, 0, z0), new Vector3(x1, eave, z1));
            if (alongZ)
            {
                float xm = (x0 + x1) * 0.5f, drop = o * (ridge - eave) / (xm - x0);
                mb.QuadFacing(roof, new Vector3(x0 - o, eave - drop, z0 - o), new Vector3(xm, ridge, z0 - o), new Vector3(xm, ridge, z1 + o), new Vector3(x0 - o, eave - drop, z1 + o), new Vector3(-1, 1, 0));
                mb.QuadFacing(roof, new Vector3(x1 + o, eave - drop, z0 - o), new Vector3(xm, ridge, z0 - o), new Vector3(xm, ridge, z1 + o), new Vector3(x1 + o, eave - drop, z1 + o), new Vector3(1, 1, 0));
                mb.QuadFacing("trim_dark", new Vector3(x0 - o, eave - drop - 0.01f, z0 - o), new Vector3(xm, ridge - 0.01f, z0 - o), new Vector3(xm, ridge - 0.01f, z1 + o), new Vector3(x0 - o, eave - drop - 0.01f, z1 + o), new Vector3(1, -1, 0));
                mb.QuadFacing("trim_dark", new Vector3(x1 + o, eave - drop - 0.01f, z0 - o), new Vector3(xm, ridge - 0.01f, z0 - o), new Vector3(xm, ridge - 0.01f, z1 + o), new Vector3(x1 + o, eave - drop - 0.01f, z1 + o), new Vector3(-1, -1, 0));
                if (wall != null)
                {
                    mb.TriFacing(wall, new Vector3(x0, eave, z0), new Vector3(x1, eave, z0), new Vector3(xm, ridge, z0), Vector3.back);
                    mb.TriFacing(wall, new Vector3(x0, eave, z1), new Vector3(x1, eave, z1), new Vector3(xm, ridge, z1), Vector3.forward);
                }
            }
            else
            {
                float zm = (z0 + z1) * 0.5f, drop = o * (ridge - eave) / (zm - z0);
                mb.QuadFacing(roof, new Vector3(x0 - o, eave - drop, z0 - o), new Vector3(x0 - o, ridge, zm), new Vector3(x1 + o, ridge, zm), new Vector3(x1 + o, eave - drop, z0 - o), new Vector3(0, 1, -1));
                mb.QuadFacing(roof, new Vector3(x0 - o, eave - drop, z1 + o), new Vector3(x0 - o, ridge, zm), new Vector3(x1 + o, ridge, zm), new Vector3(x1 + o, eave - drop, z1 + o), new Vector3(0, 1, 1));
                mb.QuadFacing("trim_dark", new Vector3(x0 - o, eave - drop - 0.01f, z0 - o), new Vector3(x0 - o, ridge - 0.01f, zm), new Vector3(x1 + o, ridge - 0.01f, zm), new Vector3(x1 + o, eave - drop - 0.01f, z0 - o), new Vector3(0, -1, 1));
                mb.QuadFacing("trim_dark", new Vector3(x0 - o, eave - drop - 0.01f, z1 + o), new Vector3(x0 - o, ridge - 0.01f, zm), new Vector3(x1 + o, ridge - 0.01f, zm), new Vector3(x1 + o, eave - drop - 0.01f, z1 + o), new Vector3(0, -1, -1));
                if (wall != null)
                {
                    mb.TriFacing(wall, new Vector3(x0, eave, z0), new Vector3(x0, eave, z1), new Vector3(x0, ridge, zm), Vector3.left);
                    mb.TriFacing(wall, new Vector3(x1, eave, z0), new Vector3(x1, eave, z1), new Vector3(x1, ridge, zm), Vector3.right);
                }
            }
        }

        /// <summary>A tall window or door with a pointed head, flat on a wall: c is the bottom middle.</summary>
        static void Lancet(MeshBuilder mb, string mat, Vector3 c, Vector3 right, Vector3 normal, float width, float height)
        {
            var up = Vector3.up;
            float hw = width * 0.5f, shoulder = height - width * 0.75f;
            var lift = normal * 0.02f;
            mb.QuadFacing(mat, c - right * hw + lift, c + right * hw + lift, c + right * hw + up * shoulder + lift, c - right * hw + up * shoulder + lift, normal);
            mb.TriFacing(mat, c - right * hw + up * shoulder + lift, c + right * hw + up * shoulder + lift, c + up * height + lift, normal);
        }

        /// <summary>A round window, flat on a wall, as an octagon.</summary>
        static void Rose(MeshBuilder mb, string mat, Vector3 c, Vector3 right, Vector3 normal, float radius)
        {
            var lift = normal * 0.02f;
            for (int i = 0; i < 8; i++)
            {
                float a0 = i * Mathf.PI / 4f, a1 = (i + 1) * Mathf.PI / 4f;
                mb.TriFacing(mat, c + lift, c + (right * Mathf.Cos(a0) + Vector3.up * Mathf.Sin(a0)) * radius + lift, c + (right * Mathf.Cos(a1) + Vector3.up * Mathf.Sin(a1)) * radius + lift, normal);
            }
        }

        /// <summary>
        /// A wall from x0 to x1 and y0 to y1, its face at z = 0 and thick deep behind it, with pointed openings cut
        /// right through it: each opening is (centre x, sill, width, height to the point), several may stand one over
        /// another. What fills each (glass, a door, louvres) sits at the back of its reveal; a stone sill below and a
        /// hood mould with label stops over each stand forward of the face.
        /// </summary>
        static void LancetWall(MeshBuilder mb, string wall, string trim, float x0, float x1, float y0, float y1, float thick, Vector4[] openings, string[] fills)
        {
            var order = new List<int>();
            for (int n = 0; n < openings.Length; n++) order.Add(n);
            order.Sort((p, q) => openings[p].x != openings[q].x ? openings[p].x.CompareTo(openings[q].x) : openings[p].y.CompareTo(openings[q].y));
            float cur = x0;
            int i = 0;
            while (i < order.Count)
            {
                float cx = openings[order[i]].x, wmax = 0f;
                int j = i;
                while (j < order.Count && Mathf.Abs(openings[order[j]].x - cx) < 0.01f) { wmax = Mathf.Max(wmax, openings[order[j]].z); j++; }
                float c0 = cx - wmax * 0.5f, c1 = cx + wmax * 0.5f, yc = y0;
                if (c0 > cur) mb.Box(wall, new Vector3(cur, y0, -thick), new Vector3(c0, y1, 0f));
                for (int q = i; q < j; q++)
                {
                    var o = openings[order[q]];
                    string fill = fills != null && order[q] < fills.Length ? fills[order[q]] : null;
                    float ox0 = cx - o.z * 0.5f, ox1 = cx + o.z * 0.5f, sill = o.y, apex = o.y + o.w, sh = apex - o.z * 0.75f;
                    mb.Box(wall, new Vector3(c0, yc, -thick), new Vector3(c1, sill, 0f));
                    if (ox0 > c0) mb.Box(wall, new Vector3(c0, sill, -thick), new Vector3(ox0, apex, 0f));
                    if (c1 > ox1) mb.Box(wall, new Vector3(ox1, sill, -thick), new Vector3(c1, apex, 0f));
                    // The pointed head: the corners above the arch filled, their undersides as the head's reveal.
                    mb.TriFacing(wall, new Vector3(ox0, sh, 0f), new Vector3(ox0, apex, 0f), new Vector3(cx, apex, 0f), Vector3.forward);
                    mb.TriFacing(wall, new Vector3(ox1, sh, 0f), new Vector3(ox1, apex, 0f), new Vector3(cx, apex, 0f), Vector3.forward);
                    mb.QuadFacing(wall, new Vector3(ox0, sh, 0f), new Vector3(cx, apex, 0f), new Vector3(cx, apex, -thick), new Vector3(ox0, sh, -thick), new Vector3(apex - sh, -(cx - ox0), 0f));
                    mb.QuadFacing(wall, new Vector3(ox1, sh, 0f), new Vector3(cx, apex, 0f), new Vector3(cx, apex, -thick), new Vector3(ox1, sh, -thick), new Vector3(-(apex - sh), -(ox1 - cx), 0f));
                    if (fill != null) Lancet(mb, fill, new Vector3(cx, sill, -thick + 0.01f), Vector3.right, Vector3.forward, o.z, o.w);
                    mb.Box(trim, new Vector3(ox0 - 0.08f, sill - 0.12f, -0.03f), new Vector3(ox1 + 0.08f, sill, 0.07f));
                    mb.Beam(trim, new Vector3(ox0 - 0.13f, sh - 0.05f, 0.05f), new Vector3(cx, apex + 0.17f, 0.05f), 0.14f);
                    mb.Beam(trim, new Vector3(ox1 + 0.13f, sh - 0.05f, 0.05f), new Vector3(cx, apex + 0.17f, 0.05f), 0.14f);
                    mb.Box(trim, new Vector3(ox0 - 0.24f, sh - 0.3f, -0.01f), new Vector3(ox0 - 0.04f, sh - 0.05f, 0.11f));
                    mb.Box(trim, new Vector3(ox1 + 0.04f, sh - 0.3f, -0.01f), new Vector3(ox1 + 0.24f, sh - 0.05f, 0.11f));
                    yc = apex;
                }
                mb.Box(wall, new Vector3(c0, yc, -thick), new Vector3(c1, y1, 0f));
                cur = c1; i = j;
            }
            if (x1 > cur) mb.Box(wall, new Vector3(cur, y0, -thick), new Vector3(x1, y1, 0f));
        }

        /// <summary>
        /// A buttress against a wall whose face is at z = zw: a deep lower stage and a shallower upper one, each ending in
        /// a sloped weathering that sheds the rain back to the wall; the slopes are capped in dressed stone.
        /// </summary>
        static void Buttress(MeshBuilder mb, string mat, string trim, float x0, float x1, float zw, float out1, float out2, float y0, float y1, float y2)
        {
            mb.Box(mat, new Vector3(x0, y0, zw), new Vector3(x1, y1 - 0.45f, zw + out1));
            Weathering(mb, trim, x0, x1, y1 - 0.45f, zw, zw + out1, 0.45f);
            mb.Box(mat, new Vector3(x0, y1 - 0.45f, zw), new Vector3(x1, y2 - 0.35f, zw + out2));
            Weathering(mb, trim, x0, x1, y2 - 0.35f, zw, zw + out2, 0.35f);
        }

        /// <summary>A sloped top falling from the wall (z = zw, at yb + rise) to the front (z = zo, at yb).</summary>
        static void Weathering(MeshBuilder mb, string mat, float x0, float x1, float yb, float zw, float zo, float rise)
        {
            mb.QuadFacing(mat, new Vector3(x0, yb, zo), new Vector3(x1, yb, zo), new Vector3(x1, yb + rise, zw), new Vector3(x0, yb + rise, zw), new Vector3(0f, zo - zw, rise));
            mb.TriFacing(mat, new Vector3(x0, yb, zo), new Vector3(x0, yb, zw), new Vector3(x0, yb + rise, zw), Vector3.left);
            mb.TriFacing(mat, new Vector3(x1, yb, zo), new Vector3(x1, yb, zw), new Vector3(x1, yb + rise, zw), Vector3.right);
            mb.Box(mat, new Vector3(x0, yb - 0.08f, zo - 0.02f), new Vector3(x1, yb, zo + 0.05f));
        }

        /// <summary>A chain-link fence round a rectangle with a gate gap: centred on an edge, given as (x or z, width).</summary>
        void YardFence(Rect r, float height, bool gapOnNorth, float gapAt, float gapWidth)
        {
            var gap = gapOnNorth
                ? Rect.MinMaxRect(gapAt - gapWidth * 0.5f, r.yMax - 0.5f, gapAt + gapWidth * 0.5f, r.yMax + 0.5f)
                : Rect.MinMaxRect(gapAt - gapWidth * 0.5f, r.yMin - 0.5f, gapAt + gapWidth * 0.5f, r.yMin + 0.5f);
            ChainLinkRect(r, height, gap);
        }

        // ---- Rooms ----

        /// <summary>The floor plans of the rooms that can be walked into: where, which way, how wide and deep.</summary>
        readonly List<(Vector3 pos, Quaternion inv, float hw, float d)> _rooms = new List<(Vector3, Quaternion, float, float)>();

        void RoomFootprint(Vector3 pos, Quaternion rot, float width, float depth) { _rooms.Add((pos, Quaternion.Inverse(rot), width * 0.5f, depth)); }

        bool InRoom(Vector3 p, float margin)
        {
            foreach (var r in _rooms)
            {
                var l = r.inv * new Vector3(p.x - r.pos.x, 0, p.z - r.pos.z);
                if (Mathf.Abs(l.x) < r.hw - margin && l.z < -margin && l.z > -r.d + margin) return true;
            }
            return false;
        }

        bool NearRoom(Vector3 a, Vector3 b, Vector3 c)
        {
            float x0 = Mathf.Min(a.x, Mathf.Min(b.x, c.x)), x1 = Mathf.Max(a.x, Mathf.Max(b.x, c.x));
            float z0 = Mathf.Min(a.z, Mathf.Min(b.z, c.z)), z1 = Mathf.Max(a.z, Mathf.Max(b.z, c.z));
            foreach (var r in _rooms)
            {
                float reach = r.hw + r.d;
                if (r.pos.x + reach < x0 || r.pos.x - reach > x1 || r.pos.z + reach < z0 || r.pos.z - reach > z1) continue;
                return true;
            }
            return false;
        }

        /// <summary>
        /// A triangle of a lot's ground cover, kept out of rooms: the lots file lays its gravel or grass right across a
        /// shop's footprint, and laid over the terrain it stood above the room's floor and showed through the door as
        /// gravel. The room's rectangle is cut out of the triangle exactly, leaving at most four pieces round it.
        /// </summary>
        void CoverTri(string mat, Vector3 a, Vector3 b, Vector3 c, int depth)
        {
            var pieces = new List<List<Vector3>> { new List<Vector3> { a, b, c } };
            if (NearRoom(a, b, c))
                foreach (var r in _rooms)
                {
                    var next = new List<List<Vector3>>();
                    foreach (var poly in pieces) Subtract(poly, r, next);
                    pieces = next;
                    if (pieces.Count == 0) return;
                }
            foreach (var poly in pieces)
                for (int i = 1; i + 1 < poly.Count; i++) _cover.TriFacing(mat, poly[0], poly[i], poly[i + 1], Vector3.up);
        }

        /// <summary>A convex polygon less a room's rectangle, as convex pieces added to output.</summary>
        static void Subtract(List<Vector3> poly, (Vector3 pos, Quaternion inv, float hw, float d) r, List<List<Vector3>> output)
        {
            var rot = Quaternion.Inverse(r.inv);
            // The room's four edges as half-planes in its own space: x > -hw, x < hw, z < 0, z > -d (inside).
            var axes = new[] { (Vector3.right, -r.hw), (Vector3.left, -r.hw), (Vector3.back, 0f), (Vector3.forward, -r.d) };
            var rest = poly;
            foreach (var (n, off) in axes)
            {
                // Inside the room is where dot(local, n) > off. The part of rest outside this edge is kept whole.
                var wn = rot * n; float wo = off + Vector3.Dot(wn, new Vector3(r.pos.x, 0, r.pos.z));
                var outside = Clip(rest, wn, wo, false);
                if (outside.Count >= 3) output.Add(outside);
                rest = Clip(rest, wn, wo, true);
                if (rest.Count < 3) return;
            }
            // What is left of rest lies in the room: dropped.
        }

        /// <summary>Sutherland-Hodgman against the plane dot(p, n) = off (x and z only): keep the side above when above.</summary>
        static List<Vector3> Clip(List<Vector3> poly, Vector3 n, float off, bool above)
        {
            var res = new List<Vector3>();
            for (int i = 0; i < poly.Count; i++)
            {
                var p = poly[i]; var q = poly[(i + 1) % poly.Count];
                float dp = (p.x * n.x + p.z * n.z - off) * (above ? 1f : -1f), dq = (q.x * n.x + q.z * n.z - off) * (above ? 1f : -1f);
                if (dp >= 0) res.Add(p);
                if ((dp >= 0) != (dq >= 0)) res.Add(Vector3.Lerp(p, q, dp / (dp - dq)));
            }
            return res;
        }

        // ---- Works ----

        /// <summary>The business of the lot whose building is being built, for the works' dressing.</summary>
        string _works;

        /// <summary>A low-poly wreck: a body, a cab, black wheels; dented and stripped. At the origin, long along z.</summary>
        static void Wreck(MeshBuilder mb, System.Random r)
        {
            string paint = new[] { "car_blue", "car_green", "car_red", "car_beige", "car_grey", "rust", "rust" }[r.Next(7)];
            float lean = LotF(r, -0.08f, 0.08f);
            mb.Box(paint, new Vector3(-0.85f, 0.35f, -2.2f), new Vector3(0.85f, 0.95f + lean, 2.2f));
            mb.Box(LotF(r, 0f, 1f) < 0.5f ? paint : "rust", new Vector3(-0.75f, 0.95f, -1.0f), new Vector3(0.75f, 1.42f, 0.9f));
            mb.Box("glass_screen", new Vector3(-0.76f, 1.0f, -0.9f), new Vector3(0.76f, 1.35f, 0.8f));
            foreach (float z in new[] { -1.4f, 1.4f })
                foreach (float x in new[] { -0.8f, 0.8f })
                    if (LotF(r, 0f, 1f) < 0.75f) mb.Box("tyre", new Vector3(x - 0.12f, 0, z - 0.32f), new Vector3(x + 0.12f, 0.62f, z + 0.32f));
        }

        /// <summary>
        /// The front and yard of a works on the rail side, so it shows its business: a loading dock with bumpers in front
        /// of the roll doors, dents and rust on them, a lean-to on one side wall, its stock against the walls (tyres for
        /// the tyre yard, stone for the monument works, pallets, pipe, wrecks for salvage, drums for the rest), and a
        /// signboard on posts at the gate. In the building's own space: the front is the plane z = 0, facing +z.
        /// </summary>
        void WorksFront(BuildingPlan p, Vector3 pos, Quaternion rot, string what)
        {
            what = (what ?? "").ToLowerInvariant();
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height;
            if (p.Width < 8f) return;
            var dice = LotDice(pos.x * 1.3f, pos.z * 0.7f, 97);
            var mb = Chunk(_facadeChunks, pos);
            mb.Matrix = Matrix4x4.TRS(pos, rot, Vector3.one);
            float dx = p.Doors.Count > 0 ? p.Doors[0] : 0f;
            // The works family (WorksBuilder) may set the shed back behind an apron with an office on the corner: the dock
            // goes against the shed's own front and keeps clear of the office.
            bool plain = BuildingBuilder.PlainWorks;
            float zs = plain ? 0f : -BuildingBuilder.LastWorksSetback;
            var office = BuildingBuilder.LastWorksOffice;
            // The dock: a concrete apron at truck-bed height along part of the front, bumpers, a steel edge, steps.
            float x0 = -hw + 0.6f, x1 = Mathf.Min(hw - 0.6f, x0 + Mathf.Max(6f, p.Width * 0.45f));
            if (Mathf.Abs(dx - (x0 + x1) * 0.5f) < (x1 - x0) * 0.5f + 1f) { x0 = Mathf.Max(-hw + 0.6f, dx + 1.6f); x1 = hw - 0.6f; }
            if (!plain && office.y > office.x)
            {
                if (office.x <= -hw + 0.01f) x0 = Mathf.Max(x0, office.y + 1.4f);
                else x1 = Mathf.Min(x1, office.x - 0.4f);
            }
            if (x1 - x0 > 4f)
            {
                mb.Box("concrete", new Vector3(x0, -0.4f, zs), new Vector3(x1, 1.2f, zs + 2.2f));
                mb.Box("metal_dark", new Vector3(x0, 1.12f, zs + 2.18f), new Vector3(x1, 1.2f, zs + 2.24f));
                for (float x = x0 + 1f; x < x1 - 0.5f; x += 2.6f) mb.Box("tyre", new Vector3(x - 0.18f, 0.45f, zs + 2.2f), new Vector3(x + 0.18f, 1.05f, zs + 2.36f));
                for (int i = 0; i < 4; i++) mb.Box("concrete", new Vector3(x0 - 1.1f, -0.4f, zs + 2.2f - (i + 1) * 0.3f), new Vector3(x0, 1.2f - (i + 1) * 0.3f, zs + 2.2f - i * 0.3f));
                Solid(EmptyAt(pos, rot), new Vector3((x0 + x1) * 0.5f, 0.6f, zs + 1.1f), new Vector3(x1 - x0, 1.6f, 2.2f));
            }
            // Dents and rust on the plain sheds' roll doors (the works family marks its own doors).
            for (float x = -hw + 2f; x < hw - 2f; x += LotF(dice, 3f, 7f))
            {
                float a = LotF(dice, 0f, 1f), b1 = LotF(dice, 0.4f, 1.1f), b2 = LotF(dice, 0.4f, 1.0f), c = LotF(dice, 0.6f, 1.4f), e = LotF(dice, 0.5f, 1.2f);
                if (plain) mb.QuadFacing(a < 0.5f ? "rust" : "metal_dark", new Vector3(x, 0.2f, 0.09f), new Vector3(x + b1, 0.25f, 0.09f), new Vector3(x + b2, c, 0.09f), new Vector3(x, e, 0.09f), Vector3.forward);
            }
            // A lean-to down one side wall: posts, a corrugated roof falling away from the wall.
            float side = LotF(dice, 0f, 1f) < 0.5f ? -1f : 1f, lx = side * hw, lw = 3.6f, lz0 = -Mathf.Min(d - 1f, LotF(dice, 8f, 14f)), lz1 = Mathf.Min(-1f, zs - 0.5f);
            lz0 = Mathf.Max(-d + 0.5f, Mathf.Min(lz0, lz1 - 3f));
            float ly0 = Mathf.Min(h - 0.5f, 3.6f), ly1 = ly0 - 1.0f;
            mb.QuadFacing("corrugated_rust", new Vector3(lx, ly0, lz0), new Vector3(lx, ly0, lz1), new Vector3(lx + side * lw, ly1, lz1), new Vector3(lx + side * lw, ly1, lz0), new Vector3(side * 0.3f, 1f, 0));
            mb.QuadFacing("corrugated_rust", new Vector3(lx, ly0 - 0.02f, lz0), new Vector3(lx, ly0 - 0.02f, lz1), new Vector3(lx + side * lw, ly1 - 0.02f, lz1), new Vector3(lx + side * lw, ly1 - 0.02f, lz0), new Vector3(-side * 0.3f, -1f, 0));
            foreach (float z in new[] { lz0 + 0.2f, (lz0 + lz1) * 0.5f, lz1 - 0.2f }) mb.Beam("wood_grey", new Vector3(lx + side * (lw - 0.2f), 0, z), new Vector3(lx + side * (lw - 0.2f), ly1, z), 0.14f);
            // The stock, under the lean-to and along the front.
            string kind = what.Contains("tyre") || what.Contains("tire") ? "tyres" : what.Contains("monument") || what.Contains("stone") ? "stone"
                : what.Contains("pallet") || what.Contains("lumber") ? "pallets" : what.Contains("plumb") || what.Contains("pipe") ? "pipe"
                : what.Contains("salvage") || what.Contains("wreck") ? "wrecks" : what.Contains("bus") || what.Contains("transit") ? "drums" : what.Contains("freight") ? "pallets" : "drums";
            for (int i = 0; i < 7; i++)
            {
                bool under = i < 4;
                var at = under ? new Vector3(lx + side * LotF(dice, 0.6f, lw - 0.8f), 0, LotF(dice, lz0 + 0.8f, lz1 - 0.8f))
                               : new Vector3(LotF(dice, -hw + 1f, hw - 1f), 0, LotF(dice, 2.8f, 4.2f));
                if (!under && at.x > x0 - 1.5f && at.x < x1 + 0.5f) continue;
                { var aw = pos + rot * at; if (OnRoad(new Vector2(aw.x, aw.z))) continue; }      // never out in the road
                var keep = mb.Matrix;
                mb.Matrix = keep * Matrix4x4.TRS(at, Quaternion.Euler(0, LotF(dice, 0f, 360f), 0), Vector3.one);
                switch (kind)
                {
                    case "tyres": { int n = 3 + (int)LotF(dice, 0f, 5f); for (int k = 0; k < n; k++) mb.Prism("tyre", new Vector3(LotF(dice, -0.03f, 0.03f), k * 0.22f, LotF(dice, -0.03f, 0.03f)), 0.36f, 0.21f, 8, 0.36f); break; }
                    case "stone": mb.Box("wood_grey", new Vector3(-0.8f, 0, -0.5f), new Vector3(0.8f, 0.12f, 0.5f)); mb.Box(LotF(dice, 0f, 1f) < 0.3f ? "trim_dark" : "stone", new Vector3(-0.6f, 0.12f, -0.25f), new Vector3(0.6f, 0.12f + LotF(dice, 0.5f, 1.1f), 0.25f)); break;
                    case "pallets": { int n = 3 + (int)LotF(dice, 0f, 6f); for (int k = 0; k < n; k++) mb.Box("wood_grey", new Vector3(-0.6f, k * 0.145f, -0.5f), new Vector3(0.6f, k * 0.145f + 0.13f, 0.5f)); break; }
                    case "pipe": for (int k = 0; k < 5; k++) mb.Beam(LotF(dice, 0f, 1f) < 0.5f ? "rust" : "metal", new Vector3(-0.2f + k * 0.1f, 0.1f + (k % 2) * 0.1f, -2f), new Vector3(-0.2f + k * 0.1f, 0.1f + (k % 2) * 0.1f, 2f), 0.1f); break;
                    case "wrecks": Wreck(mb, dice); break;
                    default: for (int k = 0; k < 3; k++) mb.Prism(LotF(dice, 0f, 1f) < 0.5f ? "rust" : "metal_green", new Vector3(k * 0.62f - 0.6f, 0, 0), 0.29f, 0.9f, 8); break;
                }
                mb.Matrix = keep;
            }
            // A signboard on two posts at the front corner, by the gate.
            float sx = side < 0 ? hw - 1.2f : -hw + 1.2f, sz = 5.5f;
            // The board stands at the gate, inside the yard: where the road comes within 5.5 m of the front, it moves in to
            // the front's edge, or goes (evaluations Q and R: its posts stood in Depot Road).
            for (; sz > 1.0f; sz -= 0.75f) { var bw = pos + rot * new Vector3(sx, 0, sz + 1.5f); if (!OnRoad(new Vector2(bw.x, bw.z), -0.6f)) break; }
            bool board = sz > 1.0f;
            if (board) mb.Box("wood_grey", new Vector3(sx - 1.3f, 0, sz), new Vector3(sx - 1.15f, 2.6f, sz + 0.15f));
            if (board) mb.Box("wood_grey", new Vector3(sx + 1.15f, 0, sz), new Vector3(sx + 1.3f, 2.6f, sz + 0.15f));
            if (board) mb.Box("sign_white", new Vector3(sx - 1.4f, 1.6f, sz + 0.15f), new Vector3(sx + 1.4f, 2.5f, sz + 0.22f));
            mb.Matrix = Matrix4x4.identity;
            string text = BoardText(what, p.Sign);
            if (board && !string.IsNullOrEmpty(text))
            {
                var holder = EmptyAt(pos, rot);
                Sign(holder, new SignLabel { Text = text, Position = new Vector3(sx, 2.05f, sz + 0.24f), Height = 0.3f, MaxWidth = 2.6f, Color = new Color(0.2f, 0.18f, 0.17f) });
            }
        }

        /// <summary>The name on a works' gate board: its sign, or the business named in the lot's line.</summary>
        static string BoardText(string what, string sign)
        {
            if (!string.IsNullOrEmpty(sign)) return sign;
            if (string.IsNullOrEmpty(what)) return null;
            int colon = what.IndexOf(':');
            if (colon > 3 && colon < 40) return what.Substring(0, colon).ToUpperInvariant();
            if (what.Contains("pallet")) return "PALLETS BOUGHT & SOLD";
            if (what.Contains("plumb")) return "STOLTZ PLUMBING SUPPLY";
            return null;
        }

        Transform EmptyAt(Vector3 pos, Quaternion rot)
        {
            var go = new GameObject("WorksFront");
            go.transform.SetParent(_props, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            return go.transform;
        }

        // ---- Pruitt Salvage ----

        /// <summary>
        /// The salvage yard's wall, three metres a bay, of whatever came in: boards, sheets of rusted tin, a run of
        /// chain-link; and inside it the wrecks stacked two and three high against the wall, so they show over it.
        /// </summary>
        void SalvageWall(Rect r)
        {
            var dice = LotDice(r.xMin, r.yMax, 101);
            var c = new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };
            for (int e = 0; e < 4; e++)
            {
                Vector2 a = c[e], b = c[(e + 1) % 4];
                float len = (b - a).magnitude;
                var d = (b - a) / len;
                int run = 0; string kind = "board";
                for (float u = 0f; u < len - 0.1f; u += 3f)
                {
                    if (run-- <= 0) { double roll = dice.NextDouble(); kind = roll < 0.45 ? "board" : roll < 0.8 ? "tin" : "chain_link"; run = 1 + dice.Next(4); }
                    var p = a + d * u; var q = a + d * Mathf.Min(len, u + 3f);
                    var f = new LotFenceSpec { Kind = kind, A = new[] { p.x, p.y }, B = new[] { q.x, q.y }, Height = kind == "chain_link" ? 2.2f : LotF(dice, 2.2f, 2.7f), Upkeep = 0.25f, Lot = "salvage" };
                    LotFences.Build(_lots, f, _curb - 0.03f);
                }
            }
            // Wrecks stacked against the inside of the wall.
            for (int i = 0; i < 10; i++)
            {
                int e = dice.Next(4);
                Vector2 a = c[e], b = c[(e + 1) % 4];
                var d = (b - a).normalized; var inward = new Vector2(-d.y, d.x);
                if (Vector2.Dot(inward, r.center - a) < 0) inward = -inward;
                var at = Vector2.Lerp(a, b, LotF(dice, 0.1f, 0.9f)) + inward * 2.6f;
                var pos = new Vector3(at.x, _curb + TownTerrain.Height(at.x, at.y), at.y);
                var mb = Chunk(_propChunks, pos);
                float yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
                int high = 2 + dice.Next(2);
                for (int k = 0; k < high; k++)
                {
                    mb.Matrix = Matrix4x4.TRS(pos + Vector3.up * (k * 1.25f), Quaternion.Euler(LotF(dice, -4f, 4f), yaw + LotF(dice, -12f, 12f), LotF(dice, -4f, 4f)), Vector3.one * (k == 0 ? 1f : 0.97f));
                    Wreck(mb, dice);
                }
                mb.Matrix = Matrix4x4.identity;
                var go = new GameObject("wreck_stack");
                go.transform.SetParent(_props, false);
                go.transform.localPosition = pos + Vector3.up * (high * 0.65f);
                go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
                go.AddComponent<BoxCollider>().size = new Vector3(1.8f, high * 1.3f, 4.5f);
            }
        }

        // ---- The paper mill ----

        /// <summary>
        /// The paper mill as a works, not two boxes: the machine hall to the south under a sawtooth roof, the beater house
        /// to the north, tall and gabled, a low finishing house beyond the machine hall, the boiler house against the
        /// river behind the stack, a covered conveyor bridge from the beater house across the yard to the machine hall,
        /// a tank on legs, and the gatehouse at the end of Mill Street west. The yard in front of the stack stays open,
        /// so the street ends on it.
        /// </summary>
        void MillWorks(Rect r)
        {
            var mb = _sceneryMb;
            float xa = r.xMin + 3f, xb = r.xMax - 4f;
            // The machine hall: south of the yard, a sawtooth roof whose glass faces north.
            var machine = Rect.MinMaxRect(xa, -118f, xb, -22f);
            Hall(mb, machine, "brick_red", 12f);
            for (float z = machine.yMin; z < machine.yMax - 0.5f; z += 8f)
            {
                float z1 = Mathf.Min(machine.yMax, z + 8f);
                mb.QuadFacing("roof", new Vector3(machine.xMin, 12f, z), new Vector3(machine.xMax, 12f, z), new Vector3(machine.xMax, 15f, z1), new Vector3(machine.xMin, 15f, z1), new Vector3(0, 1, -0.4f));
                mb.QuadFacing("glass_blind", new Vector3(machine.xMin, 12f, z1), new Vector3(machine.xMax, 12f, z1), new Vector3(machine.xMax, 15f, z1), new Vector3(machine.xMin, 15f, z1), Vector3.forward);
                mb.TriFacing("brick_red", new Vector3(machine.xMin, 12f, z), new Vector3(machine.xMin, 12f, z1), new Vector3(machine.xMin, 15f, z1), Vector3.left);
                mb.TriFacing("brick_red", new Vector3(machine.xMax, 12f, z), new Vector3(machine.xMax, 12f, z1), new Vector3(machine.xMax, 15f, z1), Vector3.right);
            }
            Windows(mb, machine, 6f, 10f);
            // The finishing and shipping house beyond it, low, gabled across.
            var finish = Rect.MinMaxRect(xa + 6f, Mathf.Max(r.yMin + 4f, -160f), xb - 6f, -126f);
            if (finish.height > 8f) { Hall(mb, finish, "brick_brown", 8f); Gable(mb, null, "roof_brown", finish.xMin, finish.xMax, finish.yMin, finish.yMax, 8f, 12f, false, 0.4f); Windows(mb, finish, 3f, 6f); }
            // The beater house: north of the yard, the tallest, gabled along the street.
            var beater = Rect.MinMaxRect(xa + 4f, 14f, xb - 8f, 58f);
            Hall(mb, beater, "brick_red", 16f);
            Gable(mb, null, "roof", beater.xMin, beater.xMax, beater.yMin, beater.yMax, 16f, 22f, true, 0.4f);
            mb.TriFacing("brick_red", new Vector3(beater.xMin, 16f, beater.yMin), new Vector3(beater.xMax, 16f, beater.yMin), new Vector3((beater.xMin + beater.xMax) * 0.5f, 22f, beater.yMin), Vector3.back);
            mb.TriFacing("brick_red", new Vector3(beater.xMin, 16f, beater.yMax), new Vector3(beater.xMax, 16f, beater.yMax), new Vector3((beater.xMin + beater.xMax) * 0.5f, 22f, beater.yMax), Vector3.forward);
            Windows(mb, beater, 8f, 14f);
            // The boiler house by the river, north-west of the stack and clear of the street's line.
            var boiler = Rect.MinMaxRect(r.xMin + 2f, 16f, r.xMin + 14f, 36f);
            Hall(mb, boiler, "brick_brown", 10f);
            Gable(mb, null, "roof", boiler.xMin, boiler.xMax, boiler.yMin, boiler.yMax, 10f, 13f, true, 0.3f);
            mb.TriFacing("brick_brown", new Vector3(boiler.xMin, 10f, boiler.yMin), new Vector3(boiler.xMax, 10f, boiler.yMin), new Vector3((boiler.xMin + boiler.xMax) * 0.5f, 13f, boiler.yMin), Vector3.back);
            mb.TriFacing("brick_brown", new Vector3(boiler.xMin, 10f, boiler.yMax), new Vector3(boiler.xMax, 10f, boiler.yMax), new Vector3((boiler.xMin + boiler.xMax) * 0.5f, 13f, boiler.yMax), Vector3.forward);
            // A covered conveyor bridge, high across the yard behind the stack, from the beater house to the machine hall.
            // (The beater house starts 4 m in from the river side, so the bridge lands on its west end.)
            float cx = r.xMin + 8f;               // west of the stack, so it never crosses the street's view of it
            mb.Box("corrugated_grey", new Vector3(cx - 1.4f, 9f, machine.yMax - 1f), new Vector3(cx + 1.4f, 11.6f, beater.yMin + 1f));
            mb.Box("roof_flat", new Vector3(cx - 1.55f, 11.6f, machine.yMax - 1f), new Vector3(cx + 1.55f, 11.8f, beater.yMin + 1f));
            foreach (float z in new[] { -12f, 4f }) foreach (float s in new[] { -1.2f, 1.2f }) mb.Beam("metal_dark", new Vector3(cx + s, 0, z), new Vector3(cx + s, 9f, z), 0.25f);
            // A tank on legs over the north yard.
            var tk = new Vector3(xb - 2.5f, 0, 34f);
            foreach (float s in new[] { -1f, 1f }) foreach (float t in new[] { -1f, 1f }) mb.Beam("metal_dark", tk + new Vector3(s * 2.4f, 0, t * 2.4f), tk + new Vector3(s * 2f, 12f, t * 2f), 0.3f);
            mb.Prism("rust", tk + Vector3.up * 12f, 3.4f, 4.5f, 10);
            mb.Prism("metal_dark", tk + Vector3.up * 16.5f, 3.5f, 0.9f, 10, 0.4f);
            // The gatehouse by the gates at the end of Mill Street west.
            var g = new Vector3(r.xMax - 1f, 0, -16f);
            mb.Box("brick_brown", g + new Vector3(-4.5f, 0, -2.5f), g + new Vector3(-0.5f, 3.2f, 2.5f));
            Gable(mb, null, "roof", g.x - 4.8f, g.x - 0.2f, g.z - 2.8f, g.z + 2.8f, 3.2f, 4.6f, true, 0.25f);
            mb.Box("glass", new Vector3(g.x - 0.48f, 1.1f, g.z - 1.2f), new Vector3(g.x - 0.44f, 2.3f, g.z + 1.2f));
            mb.Box("door", new Vector3(g.x - 3.2f, 0, g.z + 2.5f), new Vector3(g.x - 2.2f, 2.1f, g.z + 2.55f));
        }

        void Hall(MeshBuilder mb, Rect r, string wall, float height)
        {
            mb.Box(wall, new Vector3(r.xMin, -0.5f, r.yMin), new Vector3(r.xMax, height, r.yMax));
            mb.Box("stone", new Vector3(r.xMin - 0.05f, height - 0.4f, r.yMin - 0.05f), new Vector3(r.xMax + 0.05f, height, r.yMax + 0.05f));
        }

        /// <summary>Tall arched mill windows down both long sides, half of them blinded or boarded.</summary>
        void Windows(MeshBuilder mb, Rect r, float y0, float y1)
        {
            var dice = LotDice(r.xMin, r.yMin, 103);
            bool alongZ = r.height >= r.width;
            float len = alongZ ? r.height : r.width;
            for (float u = 3f; u < len - 3f; u += 4.5f)
            {
                string mat = LotF(dice, 0f, 1f) < 0.5f ? "glass_blind" : LotF(dice, 0f, 1f) < 0.5f ? "plywood_old" : "glass";
                if (alongZ)
                {
                    Lancet(mb, mat, new Vector3(r.xMax + 0.01f, y0, r.yMin + u), Vector3.forward, Vector3.right, 1.8f, y1 - y0);
                    Lancet(mb, mat, new Vector3(r.xMin - 0.01f, y0, r.yMin + u), Vector3.back, Vector3.left, 1.8f, y1 - y0);
                }
                else
                {
                    Lancet(mb, mat, new Vector3(r.xMin + u, y0, r.yMax + 0.01f), Vector3.right, Vector3.forward, 1.8f, y1 - y0);
                    Lancet(mb, mat, new Vector3(r.xMin + u, y0, r.yMin - 0.01f), Vector3.left, Vector3.back, 1.8f, y1 - y0);
                }
            }
        }

        // ---- Backs ----

        /// <summary>
        /// The back of a shop, a works or the school, where the street never looks: downpipes at the corners, the back
        /// door on a concrete step, windows in rows (some boarded), a fire escape down the taller ones, a window AC unit
        /// or two, vents, stains under the roof line, and a dumpster by the door. In the building's own space: the back
        /// wall is the plane z = -Depth, facing -z.
        /// </summary>
        void RearDress(BuildingPlan p, Vector3 pos, Quaternion rot)
        {
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height;
            if (p.Width < 5f || h < 2.5f) return;
            var dice = LotDice(pos.x * 1.7f, pos.z * 1.3f, 71);
            int storeys = Mathf.Max(1, Mathf.RoundToInt(h / 3.1f));
            float unit = h / (1.13f + (storeys - 1)), groundH = unit * 1.13f;
            var mb = Chunk(_facadeChunks, pos);
            mb.Matrix = Matrix4x4.TRS(pos, rot, Vector3.one);
            float z = -d - 0.02f;
            var back = Vector3.back;
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s * (hw - 0.25f);
                mb.Box("metal_dark", new Vector3(x - 0.05f, 0, -d - 0.12f), new Vector3(x + 0.05f, h - 0.25f, -d));
                mb.Box("metal_dark", new Vector3(x - 0.05f, h - 0.35f, -d - 0.12f), new Vector3(x + 0.05f, h - 0.25f, -d + 0.02f));
            }
            // Stains run down from the roof line and the downpipes' joints.
            for (int i = 0; i < 2 + (int)(p.Width / 12f); i++)
            {
                float x = LotF(dice, -hw + 0.5f, hw - 1.5f), len = LotF(dice, 1.2f, Mathf.Min(4f, h - 0.5f)), wd = LotF(dice, 0.4f, 1.4f);
                // Soft run-off under the coping (a see-through decal, not a hard dark patch); rust where a steel lintel or
                // tin flashing drips.
                mb.PanelBack(Hash01(x, h) < 0.35f ? "wear_rust" : "wear_streak", x, x + wd + 0.4f, h - len, h - 0.3f, z - 0.005f);
            }
            // The back door and its step, a little off centre, and a light over it. A building the plan gives a real
            // back door has it built in its wall (BuildingBuilder.BackWall): the rest of the back is dressed round that.
            float dx = LotF(dice, -hw + 1.5f, hw - 2.5f);
            float sill = 0.3f;
            bool real = p.HasBackDoor;
            if (real) dx = p.BackDoor - 0.7f;
            float doorPick = LotF(dice, 0f, 1f);
            if (!real)
            {
                mb.QuadFacing(doorPick < 0.5f ? "door_green" : "metal_dark", new Vector3(dx, sill, z - 0.01f), new Vector3(dx + 1.0f, sill, z - 0.01f), new Vector3(dx + 1.0f, sill + 2.1f, z - 0.01f), new Vector3(dx, sill + 2.1f, z - 0.01f), back);
                mb.Box("trim_dark", new Vector3(dx - 0.08f, sill, -d - 0.05f), new Vector3(dx + 1.08f, sill + 2.2f, -d - 0.02f));
                mb.Box("concrete", new Vector3(dx - 0.3f, -0.4f, -d - 0.9f), new Vector3(dx + 1.3f, sill - 0.15f, -d));
                mb.Box("concrete", new Vector3(dx - 0.3f, -0.4f, -d - 0.45f), new Vector3(dx + 1.3f, sill, -d));
                mb.Box("metal_dark", new Vector3(dx + 0.35f, sill + 2.35f, -d - 0.25f), new Vector3(dx + 0.65f, sill + 2.5f, -d));
            }
            float doorW = real ? 1.4f : 1.0f;
            // Windows in rows, dark behind old glass; a few boarded. Ground floor windows only now and then.
            for (int k = 0; k < storeys; k++)
            {
                float y0 = k == 0 ? 1.0f : groundH + (k - 1) * unit + 0.8f, wh = k == 0 ? 1.2f : Mathf.Min(1.4f, unit - 1.1f);
                if (wh < 0.6f) continue;
                for (float x = -hw + 1.4f; x + 1f < hw - 0.8f; x += LotF(dice, 2.8f, 3.6f))
                {
                    if (x + 1.0f > dx - 0.4f && x < dx + doorW + 0.4f && k == 0) continue;
                    if (k == 0 && LotF(dice, 0f, 1f) < 0.5f) continue;
                    string glass = LotF(dice, 0f, 1f) < 0.18f ? "plywood_old" : "glass_screen";
                    mb.QuadFacing(glass, new Vector3(x, y0, z), new Vector3(x + 1.0f, y0, z), new Vector3(x + 1.0f, y0 + wh, z), new Vector3(x, y0 + wh, z), back);
                    mb.Box("trim", new Vector3(x - 0.06f, y0 - 0.08f, -d - 0.07f), new Vector3(x + 1.06f, y0, -d));
                    // A frame and a lintel standing proud, so the window reads as set into the wall and not painted on it.
                    mb.Box("trim_dark", new Vector3(x - 0.05f, y0, -d - 0.06f), new Vector3(x, y0 + wh, -d));
                    mb.Box("trim_dark", new Vector3(x + 1.0f, y0, -d - 0.06f), new Vector3(x + 1.05f, y0 + wh, -d));
                    mb.Box(Hash01(x, y0) < 0.5f ? "concrete" : "metal_dark", new Vector3(x - 0.12f, y0 + wh, -d - 0.08f), new Vector3(x + 1.12f, y0 + wh + 0.16f, -d));
                    if (Hash01(y0, x) < 0.45f) mb.PanelBack("wear_streak", x - 0.05f, x + 1.05f, y0 - 1.3f, y0 - 0.08f, -d - 0.012f);
                    if (k > 0 && LotF(dice, 0f, 1f) < 0.12f)
                        mb.Box("metal", new Vector3(x + 0.15f, y0 - 0.02f, -d - 0.55f), new Vector3(x + 0.85f, y0 + 0.42f, -d));
                }
            }
            for (int i = 0; i < 1 + (int)(p.Width / 15f); i++)
            {
                float x = LotF(dice, -hw + 0.8f, hw - 1.2f);
                mb.Box("metal", new Vector3(x, h - 1.2f, -d - 0.14f), new Vector3(x + 0.45f, h - 0.8f, -d));
            }
            // A fire escape down the back of anything three storeys or more, or two on a wide front.
            if (storeys >= 3 || (storeys == 2 && p.Width >= 10f && LotF(dice, 0f, 1f) < 0.5f))
            {
                float xa = Mathf.Clamp(dx + 2f, -hw + 0.6f, hw - 3.4f), xb = xa + 2.8f, out0 = -d - 1.15f;
                for (int k = 1; k < storeys; k++)
                {
                    float y = groundH + (k - 1) * unit;
                    mb.Box("metal_dark", new Vector3(xa, y - 0.06f, out0), new Vector3(xb, y, -d));
                    mb.Box("metal_dark", new Vector3(xa, y + 0.95f, out0), new Vector3(xb, y + 1.0f, out0 + 0.04f));
                    foreach (float x in new[] { xa, xb }) mb.Box("metal_dark", new Vector3(x, y, out0), new Vector3(x + 0.04f, y + 1.0f, out0 + 0.04f));
                    float yn = k + 1 < storeys ? y + unit : -1f;
                    if (yn > 0)
                    {
                        mb.Beam("metal_dark", new Vector3(xa + 0.2f, y, out0 + 0.55f), new Vector3(xb - 0.2f, yn, out0 + 0.55f), 0.08f);
                        mb.Beam("metal_dark", new Vector3(xa + 0.2f, y, out0 + 1.0f), new Vector3(xb - 0.2f, yn, out0 + 1.0f), 0.08f);
                        for (int t = 1; t < 7; t++)
                        {
                            var c = Vector3.Lerp(new Vector3(xa + 0.2f, y, 0), new Vector3(xb - 0.2f, yn, 0), t / 7f);
                            mb.Box("metal_dark", new Vector3(c.x - 0.12f, c.y - 0.03f, out0 + 0.55f), new Vector3(c.x + 0.12f, c.y, out0 + 1.0f));
                        }
                    }
                    else
                    {
                        // The drop ladder from the lowest landing, hooked up out of reach.
                        mb.Beam("metal_dark", new Vector3(xa + 0.3f, y, out0 + 0.1f), new Vector3(xa + 0.3f, 2.3f, out0 + 0.1f), 0.04f);
                        mb.Beam("metal_dark", new Vector3(xa + 0.75f, y, out0 + 0.1f), new Vector3(xa + 0.75f, 2.3f, out0 + 0.1f), 0.04f);
                    }
                }
            }
            // Each real back door has the one thing its place leaves out back (the plan's back_doors sentences).
            if (real) BackOfPlace(mb, p, pos, rot, p.BackDoor, d, h);
            // A dumpster by the door.
            if (p.Style != "warehouse" && LotF(dice, 0f, 1f) < 0.55f)
            {
                float bx = dx + (dx > 0 ? -2.6f : doorW + 0.8f);
                if (bx > -hw && bx + 1.9f < hw)
                {
                    mb.Box("metal_green", new Vector3(bx, 0, -d - 1.5f), new Vector3(bx + 1.9f, 1.1f, -d - 0.35f));
                    mb.Box("plain_dark", new Vector3(bx - 0.02f, 1.1f, -d - 1.52f), new Vector3(bx + 1.92f, 1.16f, -d - 0.33f));
                }
            }
            mb.Matrix = Matrix4x4.identity;
        }

        /// <summary>
        /// What each place keeps behind its back door, so the six backs are told apart: the Lamplight's grease drum and
        /// the milk crate the cook sits on to smoke; the Wash-O-Mat's dryer vents, furred with lint; Kessler's lumber rack;
        /// the library's book drop and a bike rack; the Annex's car park bollards. In building space, back wall at -d.
        /// Loose things stand 2.6 m or more to the side of the door, off the way out.
        /// </summary>
        void BackOfPlace(MeshBuilder mb, BuildingPlan p, Vector3 pos, Quaternion rot, float bx, float d, float h)
        {
            System.Func<float, float, Vector3> at = (x, z) => { var w = pos + rot * new Vector3(x, 0, z); w.y = _curb - 0.03f; return w; };
            float yaw = rot.eulerAngles.y;
            float side = bx > 0f ? -1f : 1f;           // toward the middle of the wall
            switch (p.Id)
            {
                case "diner":
                    Prop("oil_drum", at(bx + side * 2.7f, -d - 0.6f), yaw, null, true);
                    Prop("oil_drum", at(bx + side * 3.4f, -d - 0.7f), yaw + 30f, null, true);
                    Prop("crates", at(bx + side * 2.8f, -d - 1.6f), yaw + 12f, null, true);
                    mb.PanelBack("wear_rust", bx + side * 2.7f - 0.6f, bx + side * 2.7f + 0.6f, 0.2f, 1.6f, -d - 0.012f);
                    // The kitchen's extract fan high on the wall, and the grease it has run down the brick.
                    mb.Box("metal", new Vector3(bx + side * 1.6f - 0.35f, 2.6f, -d - 0.3f), new Vector3(bx + side * 1.6f + 0.35f, 3.3f, -d));
                    mb.Box("metal_dark", new Vector3(bx + side * 1.6f - 0.28f, 2.67f, -d - 0.31f), new Vector3(bx + side * 1.6f + 0.28f, 3.23f, -d - 0.3f));
                    mb.PanelBack("wear_streak", bx + side * 1.6f - 0.5f, bx + side * 1.6f + 0.5f, 0.9f, 2.6f, -d - 0.012f);
                    break;
                case "laundromat":
                    // A row of dryer vents, each with its hood and a grey fur of lint under it.
                    for (int i = 0; i < 4; i++)
                    {
                        float x = bx + side * (1.6f + i * 0.9f);
                        if (Mathf.Abs(x) > p.Width * 0.5f - 0.5f) break;
                        mb.Box("metal", new Vector3(x - 0.2f, 2.3f, -d - 0.22f), new Vector3(x + 0.2f, 2.62f, -d));
                        mb.Box("metal_dark", new Vector3(x - 0.16f, 2.3f, -d - 0.23f), new Vector3(x + 0.16f, 2.34f, -d - 0.02f));
                        mb.PanelBack("wear_base", x - 0.35f, x + 0.35f, 1.4f, 2.3f, -d - 0.012f);
                    }
                    break;
                case "hardware":
                {
                    // The lumber rack: three uprights with arms, boards stacked on them under a tin lean-to.
                    float x0 = bx + side * 2.6f, x1 = bx + side * 7.6f, a = Mathf.Min(x0, x1), b = Mathf.Max(x0, x1);
                    if (b > p.Width * 0.5f) { b = p.Width * 0.5f - 0.2f; a = Mathf.Min(a, b - 3f); }
                    for (int i = 0; i < 3; i++)
                    {
                        float x = Mathf.Lerp(a + 0.2f, b - 0.2f, i / 2f);
                        mb.Box("metal_dark", new Vector3(x - 0.06f, 0f, -d - 1.3f), new Vector3(x + 0.06f, 2.4f, -d - 1.18f));
                        for (int k = 0; k < 3; k++)
                            mb.Box("metal_dark", new Vector3(x - 0.04f, 0.5f + k * 0.65f, -d - 1.2f), new Vector3(x + 0.04f, 0.56f + k * 0.65f, -d - 0.1f));
                    }
                    for (int k = 0; k < 3; k++)
                        mb.Box(k == 1 ? "wood_grey" : "wood", new Vector3(a, 0.56f + k * 0.65f, -d - 1.15f), new Vector3(b, 0.56f + k * 0.65f + 0.22f - k * 0.05f, -d - 0.15f));
                    mb.QuadFacing("corrugated_rust", new Vector3(a - 0.2f, 2.9f, -d), new Vector3(b + 0.2f, 2.9f, -d), new Vector3(b + 0.2f, 2.5f, -d - 1.6f), new Vector3(a - 0.2f, 2.5f, -d - 1.6f), new Vector3(0, 1, -0.25f));
                    Prop("pallets", at(bx - side * 2.8f, -d - 1.0f), yaw + 5f, null, true);
                    break;
                }
                case "library":
                    // The staff side: a book drop by the door, and a bike rack with one bike that is always there.
                    mb.Box("metal_green", new Vector3(bx + side * 2.7f - 0.35f, 0f, -d - 0.75f), new Vector3(bx + side * 2.7f + 0.35f, 1.05f, -d - 0.15f));
                    mb.Box("metal_dark", new Vector3(bx + side * 2.7f - 0.25f, 0.85f, -d - 0.76f), new Vector3(bx + side * 2.7f + 0.25f, 0.95f, -d - 0.74f));
                    for (int i = 0; i < 4; i++)
                    {
                        float x = bx - side * (2.8f + i * 0.5f);
                        mb.Beam("metal", new Vector3(x, 0f, -d - 0.6f), new Vector3(x, 0.75f, -d - 0.6f), 0.03f);
                        mb.Beam("metal", new Vector3(x, 0.75f, -d - 0.6f), new Vector3(x, 0.75f, -d - 1.3f), 0.03f);
                        mb.Beam("metal", new Vector3(x, 0.75f, -d - 1.3f), new Vector3(x, 0f, -d - 1.3f), 0.03f);
                    }
                    break;
                case "annex":
                    // Where the car park meets the back: concrete bollards, one knocked crooked, and a pallet of salt bags.
                    for (int i = 0; i < 3; i++)
                    {
                        float x = bx + side * (2.6f + i * 1.4f);
                        var lean = i == 1 ? 0.12f : 0f;
                        mb.Beam("concrete", new Vector3(x, 0f, -d - 1.8f), new Vector3(x + lean, 0.9f, -d - 1.8f), 0.24f);
                        mb.Beam("paint_yellow", new Vector3(x + lean * 0.8f, 0.7f, -d - 1.8f), new Vector3(x + lean, 0.8f, -d - 1.8f), 0.25f);
                    }
                    Prop("pallets", at(bx - side * 2.9f, -d - 0.9f), yaw, null, true);
                    break;
            }
        }

        // ---- Alley ends ----

        /// <summary>
        /// A gate across the end of an alley is never locked, but a 1.2 m gate standing ajar leaves less than the agent's
        /// metre, so the navmesh closes it. A link through it, 2 m either side, keeps the back way open.
        /// </summary>
        void AlleyGateLink(LotFenceSpec f)
        {
            if (f.Lot == null || !f.Lot.EndsWith("_alley") || f.A == null || f.B == null) return;
            var a = new Vector2(f.A[0], f.A[1]); var b = new Vector2(f.B[0], f.B[1]);
            var mid = (a + b) * 0.5f;
            var along = (b - a).normalized;
            var across = new Vector3(-along.y, 0, along.x);
            var go = new GameObject("AlleyGate_" + f.Lot);
            go.transform.SetParent(_props, false);
            go.transform.localPosition = new Vector3(mid.x, _curb + TownTerrain.Height(mid.x, mid.y), mid.y);
            var link = go.AddComponent<Unity.AI.Navigation.NavMeshLink>();
            link.startPoint = -across * 2f;
            link.endPoint = across * 2f;
            link.width = 0.6f;
            link.bidirectional = true;
        }

        // ---- Landmarks ----

        void Landmark(AreaSpec a, Rect r)
        {
            switch (a.Id)
            {
                case "water_tower": WaterTower(r); return;
                case "waterworks": Waterworks(r); break;
                case "salt_shed": SaltShed(r); break;
                case "substation": Substation(r); break;
                default: Debug.LogWarning("Town: no landmark is drawn for '" + a.Id + "'."); break;
            }
            // The tower these used to get took its turn at the town's dice; still take it, so nothing after moves.
            PropBuilder.Build(new MeshBuilder(), "water_tower", _rng, null);
        }

        /// <summary>
        /// The borough waterworks at the bottom of Court Street: a low brick pump house of 1911 with its gable and two
        /// tall windows turned up Court, two round settling tanks behind it, pipes between, all inside chain-link.
        /// </summary>
        void Waterworks(Rect r)
        {
            var dice = LotDice(r.xMin, r.yMin, 41);
            float cx = r.center.x, cz = r.center.y;
            var mb = new MeshBuilder();
            // Pump house at the north end, facing Court.
            float hx = 4.6f, z0 = 1.2f, z1 = r.yMax - cz - 1.6f;
            Gable(mb, "brick_red", "roof", -hx, hx, z0, z1, 4.4f, 7.2f, true, 0.35f);
            mb.Box("stone", new Vector3(-hx - 0.05f, 0, z0 - 0.05f), new Vector3(hx + 0.05f, 0.6f, z1 + 0.05f));
            mb.Box("stone", new Vector3(-hx - 0.05f, 4.2f, z1), new Vector3(hx + 0.05f, 4.45f, z1 + 0.08f));
            var front = new Vector3(0, 0, z1 + 0.01f);
            foreach (float x in new[] { -2.6f, 2.6f })
            {
                Lancet(mb, "glass", front + new Vector3(x, 1.4f, 0), Vector3.right, Vector3.forward, 1.3f, 2.6f);
                mb.Box("stone", new Vector3(x - 0.8f, 1.25f, z1), new Vector3(x + 0.8f, 1.4f, z1 + 0.12f));
            }
            Lancet(mb, "door_green", front, Vector3.right, Vector3.forward, 1.5f, 2.9f);
            Rose(mb, "glass", front + new Vector3(0, 5.6f, 0), Vector3.right, Vector3.forward, 0.55f);
            for (float z = z0 + 1.8f; z < z1 - 1f; z += 3.2f)
                foreach (float s in new[] { -1f, 1f })
                    Lancet(mb, "glass", new Vector3(s * (hx + 0.01f), 1.6f, z), Vector3.forward * s, Vector3.right * s, 1.0f, 2.0f);
            mb.Box("brick_red", new Vector3(hx - 1.6f, 5f, z0 + 1.2f), new Vector3(hx - 0.8f, 8.3f, z0 + 2.0f));
            // Two settling tanks to the south, a walkway between and a pipe to the pump house.
            float tz = r.yMin - cz + 4.6f;
            foreach (float s in new[] { -1f, 1f })
            {
                var tc = new Vector3(s * 6.2f, -0.3f, tz);
                mb.Prism("retaining_concrete", tc, 4.0f, 2.1f, 14);
                mb.Prism("tank_water", tc + Vector3.up * 1.75f, 3.75f, 0.06f, 14);
                mb.Prism("metal_dark", tc + Vector3.up * 2.1f, 0.25f, 1.0f, 6);
                mb.Beam("metal", tc + new Vector3(-s * 0.2f, 2.7f, 0), tc + new Vector3(-s * 3.8f, 2.7f, 0), 0.12f);
                mb.Beam("metal_dark", new Vector3(s * 2.4f, 0.5f, tz + 1.5f), new Vector3(s * 2.4f, 0.5f, z0), 0.3f);
            }
            mb.Box("metal", new Vector3(-2.2f, 1.7f, tz - 0.6f), new Vector3(2.2f, 1.8f, tz + 0.6f));
            var go = Structure(mb, "Waterworks", cx, cz, 0f);
            Solid(go.transform, new Vector3(0, 2.5f, (z0 + z1) * 0.5f), new Vector3(hx * 2f, 5f, z1 - z0));
            foreach (float s in new[] { -1f, 1f }) Solid(go.transform, new Vector3(s * 6.2f, 1f, tz), new Vector3(7.6f, 2f, 7.6f));
            var plate = new GameObject("WaterworksSign");
            plate.transform.SetParent(go.transform, false);
            Sign(plate.transform, new SignLabel { Text = "WATER WORKS 1911", Position = new Vector3(0, 4.75f, z1 + 0.1f), Height = 0.35f, MaxWidth = 5f, Color = new Color(0.25f, 0.23f, 0.22f) });
            YardFence(r, 2.2f, true, cx, 4f);
        }

        /// <summary>
        /// The township's salt shed at the bottom of Pell: a big gabled timber barn, open to the north where the trucks
        /// load, a grey heap of road salt inside spilling out over the sill, and a concrete ramp the loader runs up.
        /// </summary>
        void SaltShed(Rect r)
        {
            float cx = r.center.x, cz = r.center.y;
            var mb = new MeshBuilder();
            float hx = 8f, hz = 6.5f, eave = 5.2f, ridge = 10.2f;
            // Three walls of boards; the north side is open between posts.
            mb.Box("wood_grey", new Vector3(-hx, 0, -hz), new Vector3(hx, eave, -hz + 0.2f));
            mb.Box("wood_grey", new Vector3(-hx, 0, -hz), new Vector3(-hx + 0.2f, eave, hz));
            mb.Box("wood_grey", new Vector3(hx - 0.2f, 0, -hz), new Vector3(hx, eave, hz));
            mb.Box("retaining_concrete", new Vector3(-hx - 0.1f, 0, -hz - 0.1f), new Vector3(hx + 0.1f, 1.4f, -hz + 0.3f));
            mb.Box("retaining_concrete", new Vector3(-hx - 0.1f, 0, -hz - 0.1f), new Vector3(-hx + 0.3f, 1.4f, hz + 0.1f));
            mb.Box("retaining_concrete", new Vector3(hx - 0.3f, 0, -hz - 0.1f), new Vector3(hx + 0.1f, 1.4f, hz + 0.1f));
            for (float x = -hx; x <= hx + 0.01f; x += hx / 2f) mb.Box("wood", new Vector3(x - 0.15f, 0, hz - 0.3f), new Vector3(x + 0.15f, eave, hz));
            mb.Box("wood", new Vector3(-hx, eave - 0.45f, hz - 0.3f), new Vector3(hx, eave, hz));
            Gable(mb, null, "corrugated_grey", -hx, hx, -hz, hz, eave, ridge, false, 0.5f);
            mb.TriFacing("wood_grey", new Vector3(-hx, eave, -hz), new Vector3(-hx, eave, hz), new Vector3(-hx, ridge, 0), Vector3.left);
            mb.TriFacing("wood_grey", new Vector3(hx, eave, -hz), new Vector3(hx, eave, hz), new Vector3(hx, ridge, 0), Vector3.right);
            mb.TriFacing("wood_grey", new Vector3(-hx, eave, -hz), new Vector3(-hx, eave, hz), new Vector3(-hx, ridge, 0), Vector3.right);
            mb.TriFacing("wood_grey", new Vector3(hx, eave, -hz), new Vector3(hx, eave, hz), new Vector3(hx, ridge, 0), Vector3.left);
            // The heap, and what spilled out over the sill.
            mb.Prism("salt", new Vector3(-1.5f, -0.1f, -1.2f), 6.2f, 4.6f, 9, 0.9f);
            mb.Prism("salt", new Vector3(2.8f, -0.1f, 2.6f), 3.6f, 2.0f, 8, 0.5f);
            mb.Prism("salt", new Vector3(1.5f, -0.1f, hz + 1.2f), 2.2f, 0.5f, 7, 0.6f);
            // The loader's ramp along the east side: up to a dock as high as a truck bed, between low walls.
            float rx0 = hx + 0.8f, rx1 = hx + 3.6f, rz0 = -hz, rz1 = hz + 2f, deck = 1.3f;
            mb.QuadFacing("concrete", new Vector3(rx0, 0.02f, rz1), new Vector3(rx1, 0.02f, rz1), new Vector3(rx1, deck, rz0 + 4f), new Vector3(rx0, deck, rz0 + 4f), new Vector3(0, 1, 0.3f));
            mb.Box("concrete", new Vector3(rx0, 0, rz0), new Vector3(rx1, deck, rz0 + 4f));
            foreach (float x in new[] { rx0 - 0.25f, rx1 })
            {
                mb.QuadFacing("retaining_concrete", new Vector3(x, 0, rz1), new Vector3(x, 0, rz0), new Vector3(x, deck + 0.5f, rz0), new Vector3(x, 0.4f, rz1), Vector3.right);
                mb.QuadFacing("retaining_concrete", new Vector3(x + 0.25f, 0, rz1), new Vector3(x + 0.25f, 0, rz0), new Vector3(x + 0.25f, deck + 0.5f, rz0), new Vector3(x + 0.25f, 0.4f, rz1), Vector3.left);
            }
            var go = Structure(mb, "SaltShed", cx, cz, 0f);
            Solid(go.transform, new Vector3(0, 2.6f, -hz + 0.1f), new Vector3(hx * 2f, 5.2f, 0.4f));
            Solid(go.transform, new Vector3(-hx + 0.1f, 2.6f, 0), new Vector3(0.4f, 5.2f, hz * 2f));
            Solid(go.transform, new Vector3(hx - 0.1f, 2.6f, 0), new Vector3(0.4f, 5.2f, hz * 2f));
            Solid(go.transform, new Vector3(-1.5f, 1.5f, -1.2f), new Vector3(9f, 3f, 9f));
            Solid(go.transform, new Vector3((rx0 + rx1) * 0.5f, deck * 0.5f, rz0 + 2f), new Vector3(rx1 - rx0, deck, 4f));
        }

        /// <summary>
        /// The substation by the papermill: a fenced gravel pad, two transformers with their fins and bushings, a steel
        /// frame the lines come in on, and wooden poles carrying them away over the fence.
        /// </summary>
        void Substation(Rect r)
        {
            float cx = r.center.x, cz = r.center.y;
            var mb = new MeshBuilder();
            float hx = r.width * 0.5f - 0.3f, hz = r.height * 0.5f - 0.3f;
            mb.Box("gravel", new Vector3(-hx, -0.05f, -hz), new Vector3(hx, 0.06f, hz));
            foreach (float s in new[] { -1f, 1f })
            {
                // A transformer on its plinth.
                var c = new Vector3(s * 3.6f, 0, -1.8f);
                mb.Box("concrete", c + new Vector3(-1.8f, 0, -1.4f), c + new Vector3(1.8f, 0.35f, 1.4f));
                mb.Box("metal_green", c + new Vector3(-1.2f, 0.35f, -0.9f), c + new Vector3(1.2f, 2.6f, 0.9f));
                for (int i = 0; i < 5; i++)
                    foreach (float f in new[] { -1f, 1f })
                        mb.Box("metal_green", c + new Vector3(-1f + i * 0.5f - 0.03f, 0.6f, f * 0.9f), c + new Vector3(-1f + i * 0.5f + 0.03f, 2.3f, f * 1.35f));
                mb.Beam("metal_green", c + new Vector3(-1.1f, 3.1f, -0.5f), c + new Vector3(1.1f, 3.1f, -0.5f), 0.6f);
                for (int i = -1; i <= 1; i++) mb.Prism("porcelain", c + new Vector3(i * 0.7f, 2.6f, 0.4f), 0.13f, 0.95f, 6, 0.07f);
            }
            // The steel frame across the north side.
            float fz = hz - 2.5f, top = 7.5f;
            foreach (float x in new[] { -hx + 1.5f, -1.2f, 1.2f, hx - 1.5f })
            {
                mb.Beam("steel_dull", new Vector3(x, 0, fz), new Vector3(x, top, fz), 0.32f);
                mb.Box("concrete", new Vector3(x - 0.5f, 0, fz - 0.5f), new Vector3(x + 0.5f, 0.3f, fz + 0.5f));
            }
            mb.Beam("steel_dull", new Vector3(-hx + 1.3f, top, fz), new Vector3(hx - 1.3f, top, fz), 0.35f);
            mb.Beam("steel_dull", new Vector3(-hx + 1.3f, top - 2.4f, fz), new Vector3(hx - 1.3f, top - 2.4f, fz), 0.25f);
            for (float x = -hx + 2.5f; x < hx - 2f; x += 2.6f)
            {
                mb.Beam("steel_dull", new Vector3(x, top - 2.4f, fz), new Vector3(x + 1.3f, top, fz), 0.08f);
                for (int i = 0; i < 2; i++) mb.Prism("porcelain", new Vector3(x + 0.6f + i * 0.8f, top - 1.05f, fz), 0.1f, 1.0f, 6, 0.1f);
            }
            var go = Structure(mb, "Substation", cx, cz, 0f);
            foreach (float s in new[] { -1f, 1f }) Solid(go.transform, new Vector3(s * 3.6f, 1.5f, -1.8f), new Vector3(3.6f, 3f, 2.8f));
            ChainLinkRect(r, 2.4f, Rect.MinMaxRect(r.xMax - 0.5f, cz - 2f, r.xMax + 0.5f, cz + 2f));
            // Barbed wire on arms along the top of the fence.
            var corners = new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };
            for (int e = 0; e < 4; e++)
                for (int k = 0; k < 3; k++)
                {
                    var a = corners[e]; var b = corners[(e + 1) % 4];
                    var mbW = Chunk(_propChunks, new Vector3(a.x, 0, a.y));
                    var pa = new Vector3(a.x, _curb + 2.5f + k * 0.15f + TownTerrain.Height(a.x, a.y), a.y);
                    var pb = new Vector3(b.x, _curb + 2.5f + k * 0.15f + TownTerrain.Height(b.x, b.y), b.y);
                    mbW.Beam("wire", pa, pb, 0.02f);
                }
            // Wooden poles carry the lines out west, toward the mill.
            var last = new Vector3(cx - hx + 1.5f, top, cz + fz);
            for (int i = 1; i <= 3; i++)
            {
                var p = new Vector3(cx - hx - 2f - (i - 1) * 30f, 0, cz + fz + i * 1.5f);
                float g = _curb + TownTerrain.Height(p.x, p.z);
                var pole = Chunk(_propChunks, p);
                pole.Prism("wood_pole", new Vector3(p.x, g - 0.5f, p.z), 0.17f, 10f, 6, 0.13f);
                pole.Box("wood_pole", new Vector3(p.x - 0.08f, g + 8.6f, p.z - 1.3f), new Vector3(p.x + 0.08f, g + 8.8f, p.z + 1.3f));
                var top2 = new Vector3(p.x, 8.8f, p.z);
                Wire(new Vector3(last.x, last.y, last.z - 1f), top2 + new Vector3(0, 0, -1.1f), 0.6f);
                Wire(new Vector3(last.x, last.y, last.z + 1f), top2 + new Vector3(0, 0, 1.1f), 0.6f);
                last = top2;
                var b = new GameObject("pole");
                b.transform.SetParent(_props, false);
                b.transform.localPosition = new Vector3(p.x, g + 1.5f, p.z);
                b.AddComponent<CapsuleCollider>().radius = 0.2f;
            }
            var plate = new GameObject("SubstationSign");
            plate.transform.SetParent(_scenery, false);
            plate.transform.localPosition = new Vector3(r.xMax + 0.05f, _curb + TownTerrain.Height(r.xMax, cz + 2.6f), cz + 2.6f);
            plate.transform.localRotation = Quaternion.Euler(0, 90f, 0);
            Sign(plate.transform, new SignLabel { Text = "DANGER HIGH VOLTAGE", Position = new Vector3(0, 1.5f, 0), Height = 0.18f, MaxWidth = 1.4f, Color = new Color(0.55f, 0.15f, 0.12f) });
        }

        // ---- The tannery ruin ----

        /// <summary>
        /// The tannery that closed in 1958 and burned in 1971: brick walls with the floors gone, empty window holes in
        /// two rows, the tops broken back in steps, no roof, sumac and ailanthus inside, and its square stack still
        /// standing 30 m up behind it, on Garrow's line, so the street ends on it.
        /// </summary>
        void Ruin(AreaSpec a, Rect r)
        {
            var dice = LotDice(r.xMin, r.yMin, 53);
            float cx = r.center.x, cz = r.center.y;
            var mb = new MeshBuilder();
            float hx = r.width * 0.5f - 2f, hz = r.height * 0.5f - 3.5f;
            var corners = new[] { new Vector2(-hx, -hz), new Vector2(hx, -hz), new Vector2(hx, hz), new Vector2(-hx, hz) };
            var go = new GameObject("TanneryRuin");
            go.transform.SetParent(_scenery, false);
            go.transform.localPosition = new Vector3(cx, _curb - 0.03f + TownTerrain.Height(cx, cz), cz);
            for (int e = 0; e < 4; e++)
            {
                Vector2 p = corners[e], q = corners[(e + 1) % 4];
                float len = (q - p).magnitude;
                var d = (q - p) / len;
                var nrm = new Vector2(d.y, -d.x);                 // outward
                int bays = Mathf.Max(1, Mathf.RoundToInt(len / 3.2f));
                float bw = len / bays;
                // The fire took the west end worst: walls lower toward it, and a run of bays gone to the sill.
                for (int i = 0; i < bays; i++)
                {
                    var b0 = p + d * (i * bw);
                    var mid = b0 + d * (bw * 0.5f);
                    float sound = Mathf.InverseLerp(-hx, hx, mid.x) * 0.7f + 0.3f;
                    float top = Mathf.Lerp(1.2f, 8.4f, sound) * LotF(dice, 0.55f, 1.1f);
                    if (LotF(dice, 0f, 1f) < 0.2f) top = LotF(dice, 0.3f, 0.9f);
                    string brick = LotF(dice, 0f, 1f) < 0.75f ? "brick_red" : "brick_brown";
                    float pierL = top + LotF(dice, -0.6f, 0.4f), pierR = top + LotF(dice, -0.6f, 0.4f);
                    WallPiece(mb, brick, b0, d, nrm, 0f, 0.7f, 0f, pierL);
                    WallPiece(mb, brick, b0, d, nrm, bw - 0.7f, bw, 0f, pierR);
                    // Between the piers: a sill, two rows of empty windows, lintels where the wall still reaches them.
                    WallPiece(mb, brick, b0, d, nrm, 0.7f, bw - 0.7f, 0f, Mathf.Min(top, 1.0f));
                    if (top > 3.0f) WallPiece(mb, brick, b0, d, nrm, 0.7f, bw - 0.7f, 3.0f, Mathf.Min(top, 4.3f));
                    if (top > 6.1f) WallPiece(mb, brick, b0, d, nrm, 0.7f, bw - 0.7f, 6.1f, top);
                    if (top > 3.0f) WallPiece(mb, "soot", b0, d, nrm, 0.75f, bw - 0.75f, 2.9f, 3.05f);
                    if (top < 1.0f)
                    {
                        var heap = b0 + d * (bw * 0.5f) - nrm * 1.2f;
                        mb.Prism(LotF(dice, 0f, 1f) < 0.5f ? "brick_brown" : "dirt", new Vector3(heap.x, -0.2f, heap.y), LotF(dice, 1.0f, 1.7f), LotF(dice, 0.5f, 1.1f), 6, 0.3f);
                    }
                    if (top > 0.8f)
                    {
                        var cc = b0 + d * (bw * 0.5f);
                        Solid(go.transform, new Vector3(cc.x, 1.5f, cc.y), new Vector3(Mathf.Abs(d.x) * bw + Mathf.Abs(nrm.x) * 0.45f, 3f, Mathf.Abs(d.y) * bw + Mathf.Abs(nrm.y) * 0.45f));
                    }
                }
            }
            // A fallen floor beam or two, and rubble inside.
            for (int i = 0; i < 4; i++)
            {
                var h0 = new Vector3(LotF(dice, -hx + 2f, hx - 2f), 0, LotF(dice, -hz + 2f, hz - 2f));
                mb.Prism("brick_brown", h0 + Vector3.down * 0.2f, LotF(dice, 1.2f, 2.4f), LotF(dice, 0.4f, 1.0f), 6, 0.4f);
                mb.Beam("wood_grey", h0 + new Vector3(-2f, 0.1f, LotF(dice, -1f, 1f)), h0 + new Vector3(2.2f, LotF(dice, 0.8f, 2.4f), LotF(dice, -1f, 1f)), 0.3f);
            }
            // The stack, behind the south wall on Garrow Street's line: a far landmark, its fog capped.
            float sx = -104f - cx, sz = -hz - 2.4f;
            var s0 = new Vector3(sx, 0, sz);
            var stack = new MeshBuilder();
            stack.Box("brick_red", s0 + new Vector3(-1.9f, 0, -1.9f), s0 + new Vector3(1.9f, 3.2f, 1.9f));
            stack.Box("stone", s0 + new Vector3(-2.0f, 3.2f, -2.0f), s0 + new Vector3(2.0f, 3.45f, 2.0f));
            StackShaft(stack, s0 + Vector3.up * 3.45f, 1.6f, 1.05f, 26.5f);
            stack.Box("brick_brown", s0 + new Vector3(-1.3f, 29.3f, -1.3f), s0 + new Vector3(1.3f, 29.9f, 1.3f));
            stack.Box("soot", s0 + new Vector3(-1.2f, 29.9f, -1.2f), s0 + new Vector3(1.2f, 30.3f, 1.2f));
            stack.Suffix(TownPalette.Far);
            stack.ToObject("TanneryStack", go.transform, _pal, false);
            mb.Box("metal_dark", s0 + new Vector3(-1.5f, 1.2f, 1.9f), s0 + new Vector3(-0.3f, 2.4f, 1.95f));
            var built = mb.ToObject("TanneryRuin_Walls", go.transform, _pal, false);
            Solid(go.transform, new Vector3(sx, 2f, sz), new Vector3(3.8f, 4f, 3.8f));
            // Sumac and ailanthus come up through the floor and along the walls.
            for (int i = 0; i < 9; i++)
            {
                LotTree(new LotTreeSpec
                {
                    X = cx + LotF(dice, -hx + 1f, hx - 1f), Z = cz + LotF(dice, -hz + 1f, hz - 1f),
                    Kind = i % 3 == 0 ? "ailanthus" : i % 3 == 1 ? "sumac" : "box_elder", Size = i < 3 ? "small" : "scrub",
                });
            }
        }

        /// <summary>A square stack, tapering, in its own courses: a band of darker brick every few metres.</summary>
        static void StackShaft(MeshBuilder mb, Vector3 foot, float r0, float r1, float height)
        {
            int bands = 6;
            for (int i = 0; i < bands; i++)
            {
                float t0 = i / (float)bands, t1 = (i + 1) / (float)bands;
                float a = Mathf.Lerp(r0, r1, t0), b = Mathf.Lerp(r0, r1, t1);
                var c = foot + Vector3.up * (height * t0);
                float h = height * (t1 - t0);
                // Four faces of a tapering square: a prism of four sides turned 45 degrees.
                for (int k = 0; k < 4; k++)
                {
                    var d0 = new Vector3(k < 2 ? -1 : 1, 0, k == 0 || k == 3 ? -1 : 1);
                    var d1 = new Vector3((k + 1) % 4 < 2 ? -1 : 1, 0, (k + 1) % 4 == 0 || (k + 1) % 4 == 3 ? -1 : 1);
                    mb.QuadFacing(i == bands - 1 ? "soot" : "brick_red", c + d0 * a, c + d1 * a, c + Vector3.up * h + d1 * b, c + Vector3.up * h + d0 * b, (d0 + d1).normalized);
                }
            }
        }

        static void WallPiece(MeshBuilder mb, string mat, Vector2 b0, Vector2 d, Vector2 n, float u0, float u1, float y0, float y1)
        {
            if (y1 <= y0 + 0.05f || u1 <= u0 + 0.05f) return;
            OBox(mb, mat, b0, d, n, u0, u1, -0.45f, 0f, y0 <= 0f ? -0.6f : y0, y1);
        }

        // ---- The ash tip ----

        /// <summary>
        /// The mill's ash tip: not a flat black floor but heaps of cinder and clinker tipped one after another, slumped
        /// and grassed over at the edges, birch and sumac on the old ones, a few dumped things on top.
        /// </summary>
        void AshTip(AreaSpec a, Rect r)
        {
            var dice = LotDice(r.xMin, r.yMin, 81);
            var mb = _sceneryMb;
            for (int i = 0; i < 9; i++)
            {
                var c = new Vector3(LotF(dice, r.xMin + 4f, r.xMax - 4f), -0.3f, LotF(dice, r.yMin + 4f, r.yMax - 4f));
                float rad = LotF(dice, 4f, 9f), ht = LotF(dice, 1.2f, 3.5f);
                bool old = LotF(dice, 0f, 1f) < 0.4f;
                mb.Prism(old ? "weeds" : "cinder", c, rad, ht, 8, rad * LotF(dice, 0.2f, 0.45f));
                if (old)
                    for (int k = 0; k < 3; k++)
                        LotTree(new LotTreeSpec { X = c.x + LotF(dice, -rad, rad) * 0.5f, Z = c.z + LotF(dice, -rad, rad) * 0.5f, Kind = k == 0 ? "birch" : "sumac", Size = k == 0 ? "small" : "scrub" });
            }
            for (int i = 0; i < 6; i++)
            {
                // A rough ring of weeds round the foot, so the tip has no hard edge.
                var c = new Vector3(LotF(dice, r.xMin, r.xMax), -0.1f, LotF(dice, 0f, 1f) < 0.5f ? r.yMin + LotF(dice, 0f, 3f) : r.yMax - LotF(dice, 0f, 3f));
                mb.Prism("weeds", c, LotF(dice, 3f, 6f), 0.5f, 7, LotF(dice, 1f, 2f));
            }
            var junk = new LotItemSpec { Kind = "junk", W = 2f, D = 3f };
            for (int i = 0; i < 2; i++)
            {
                var c = new Vector3(LotF(dice, r.xMin + 6f, r.xMax - 6f), 0, LotF(dice, r.yMin + 6f, r.yMax - 6f));
                c.y = _curb + TownTerrain.Height(c);
                var jb = Chunk(_propChunks, c);
                jb.Matrix = Matrix4x4.TRS(c, Quaternion.Euler(0, LotF(dice, 0f, 360f), 0), Vector3.one);
                Vector3 size;
                YardThings.Build(jb, junk, null, dice, out size);
                jb.Matrix = Matrix4x4.identity;
            }
        }

        // ---- Farm land ----

        Dictionary<string, string> _areaKinds;

        /// <summary>The ground a field or meadow area is drawn in: ploughed, stubble or mown, by its kind and id.</summary>
        string FieldMat(StreetGround g)
        {
            if (string.IsNullOrEmpty(g.Area)) return g.Mat;
            if (_areaKinds == null)
            {
                _areaKinds = new Dictionary<string, string>();
                foreach (var a in _l.Areas) if (!string.IsNullOrEmpty(a.Id)) _areaKinds[a.Id] = a.Kind;
            }
            string kind;
            if (!_areaKinds.TryGetValue(g.Area, out kind)) return g.Mat;
            if (kind == "field") return g.Area == "kraus_paddock" ? g.Mat : g.Area == "kraus_farm" ? "stubble" : "furrow";
            if (kind == "meadow") return "rough_grass";       // the bottoms: rough, never mown (evaluation U: mown stripes)
            if (kind == "flood_plain") return "weeds";
            if (kind == "tip") return "weeds";               // the old tip grassed over between the heaps
            if (kind == "woods") return "woods_floor";       // leaf litter under the trees, dark in the fog (evaluation S: bare brown planes)
            return g.Mat;
        }

        /// <summary>A farm track down the long side of a field: two worn ruts with the grass left between them.</summary>
        void FieldTrack(AreaSpec a, Rect r)
        {
            if (a.Id == "kraus_paddock") return;
            var dice = LotDice(r.xMin, r.yMax, 61);
            bool alongZ = r.height > r.width;
            float across = alongZ ? Mathf.Lerp(r.xMin, r.xMax, LotF(dice, 0.25f, 0.4f)) : Mathf.Lerp(r.yMin, r.yMax, LotF(dice, 0.3f, 0.45f));
            float s0 = alongZ ? r.yMin + 2f : r.xMin + 2f, s1 = alongZ ? r.yMax - 2f : r.xMax - 2f;
            float wob = 0f;
            for (float s = s0; s < s1; s += 8f)
            {
                float e = Mathf.Min(s + 8f, s1), w1 = wob + LotF(dice, -0.35f, 0.35f);
                foreach (float off in new[] { -0.85f, 0.85f })
                {
                    Vector3 A, B, C, D;
                    if (alongZ)
                    {
                        A = new Vector3(across + wob + off - 0.28f, 0.15f, s); B = new Vector3(across + wob + off + 0.28f, 0.15f, s);
                        C = new Vector3(across + w1 + off + 0.28f, 0.15f, e); D = new Vector3(across + w1 + off - 0.28f, 0.15f, e);
                    }
                    else
                    {
                        A = new Vector3(s, 0.15f, across + wob + off - 0.28f); B = new Vector3(s, 0.15f, across + wob + off + 0.28f);
                        C = new Vector3(e, 0.15f, across + w1 + off + 0.28f); D = new Vector3(e, 0.15f, across + w1 + off - 0.28f);
                    }
                    // On the field, not at a fixed height (evaluation V: a ruler-straight strip stood above the ploughing).
                    System.Func<Vector3, Vector3> G = v => new Vector3(v.x, _curb - 0.03f + TownTerrain.Height(v.x, v.z) + 0.04f, v.z);
                    _sceneryMb.QuadFacing("worn", G(A), G(B), G(C), G(D), Vector3.up);
                }
                wob = Mathf.Clamp(w1, -2f, 2f);
            }
        }

        // ---- St. Brigid's ----

        /// <summary>
        /// The church, read as a church without touching how buildings are built: a stone front over the plain one
        /// (the cut sign goes behind it) with a pointed door, two lancets and a round window under a steep gable, the
        /// nave under a pitched slate roof the tower rises through, lancets and buttresses down the sides, a landing
        /// and steps up from Ridge Avenue, louvres in the belfry and a cross on the spire, and a notice board.
        /// </summary>
        /// <summary>
        /// Dale's: a 1950s service garage of painted block, the kind on every Route 88 and Route 40 town edge. Its front is
        /// a false front: the parapet steps up over the middle to carry the name, block piers between the bays, a flat
        /// tin canopy on rods over the office door, and the roll doors' frames painted out in a darker colour.
        /// Reading: Docs/Architecture/garage/reading.md.
        /// </summary>
        void GarageDress(Transform garage, BuildingPlan plan)
        {
            float hw = plan.Width * 0.5f, h = plan.Height;
            int bays = Mathf.Max(2, Mathf.RoundToInt(plan.Width / 3.4f));
            float bw = plan.Width / bays;
            var mb = new MeshBuilder();
            string wall = plan.Wall ?? "stucco";
            // The false front: shoulders a half metre up across three quarters of it, the middle a metre up, coped.
            float sh = hw * 0.75f, mid = Mathf.Min(hw * 0.42f, 4.2f);
            mb.Box(wall, new Vector3(-sh, h, -0.25f), new Vector3(sh, h + 0.5f, 0.02f));
            mb.Box(wall, new Vector3(-mid, h + 0.5f, -0.25f), new Vector3(mid, h + 1.05f, 0.02f));
            mb.Box("trim_dark", new Vector3(-sh - 0.05f, h + 0.5f, -0.3f), new Vector3(-mid, h + 0.58f, 0.07f));
            mb.Box("trim_dark", new Vector3(mid, h + 0.5f, -0.3f), new Vector3(sh + 0.05f, h + 0.58f, 0.07f));
            mb.Box("trim_dark", new Vector3(-mid - 0.05f, h + 1.05f, -0.3f), new Vector3(mid + 0.05f, h + 1.13f, 0.07f));
            // Its back is bare block seen from the roof, with the braces that hold it up.
            mb.QuadFacing("block", new Vector3(-sh, h, -0.26f), new Vector3(sh, h, -0.26f), new Vector3(sh, h + 0.5f, -0.26f), new Vector3(-sh, h + 0.5f, -0.26f), Vector3.back);
            foreach (float bx in new[] { -sh * 0.6f, sh * 0.6f, -mid * 0.5f, mid * 0.5f })
                mb.Beam("metal_dark", new Vector3(bx, h + (Mathf.Abs(bx) < mid ? 0.9f : 0.4f), -0.26f), new Vector3(bx, h - 0.35f, -1.3f), 0.05f);
            // Block piers between the bays, standing proud, up to the cornice.
            for (int i = 1; i < bays; i++)
            {
                float x = -hw + i * bw;
                mb.Box("concrete", new Vector3(x - 0.18f, 0, 0), new Vector3(x + 0.18f, h - 0.42f, 0.13f));
                mb.Box("trim_dark", new Vector3(x - 0.2f, h - 0.5f, 0), new Vector3(x + 0.2f, h - 0.42f, 0.16f));
            }
            // A painted band at the foot, where the slush and the oil splash.
            mb.Box("trim_dark", new Vector3(-hw - 0.02f, 0, 0), new Vector3(hw + 0.02f, 0.45f, 0.04f));
            // Seventy Novembers on it: grime up the foot, run-off under the coping, rust from the canopy's rods.
            mb.PanelFront("wear_base", -hw, hw, 0.45f, 1.4f, 0.05f, plan.Width / 3f);
            for (int i = 0; i < bays; i++)
            {
                float x = -hw + i * bw + bw * (0.2f + 0.5f * Hash01(i, h));
                mb.PanelFront(i % 3 == 1 ? "wear_rust" : "wear_streak", x, x + 0.9f, h - 1.1f - Hash01(h, i) * 0.9f, h - 0.15f, 0.015f);
            }
            // The canopy over the office door: a flat of tin on two rods back to the wall.
            if (plan.Doors.Count > 0)
            {
                float dx = plan.Doors[0], y = BuildingBuilder.DoorHeight + 0.55f;
                mb.Box("metal", new Vector3(dx - 1.6f, y, 0), new Vector3(dx + 1.6f, y + 0.1f, 1.8f));
                mb.Box("trim_dark", new Vector3(dx - 1.63f, y - 0.2f, 1.72f), new Vector3(dx + 1.63f, y + 0.14f, 1.82f));
                mb.Box("trim_dark", new Vector3(dx - 1.63f, y - 0.2f, 0), new Vector3(dx - 1.55f, y + 0.14f, 1.8f));
                mb.Box("trim_dark", new Vector3(dx + 1.55f, y - 0.2f, 0), new Vector3(dx + 1.63f, y + 0.14f, 1.8f));
                foreach (float s in new[] { -1f, 1f })
                    mb.Beam("metal_dark", new Vector3(dx + s * 1.4f, y + 0.1f, 1.7f), new Vector3(dx + s * 1.4f, y + 1.1f, 0.02f), 0.035f);
                // A lamp under it.
                mb.Box("metal_dark", new Vector3(dx - 0.12f, y - 0.14f, 0.8f), new Vector3(dx + 0.12f, y, 1.0f));
            }
            mb.ToObject("GarageFront", garage, _pal, false);
        }

        void ChurchDress(Transform church, BuildingPlan plan)
        {
            // St. Brigid's, after the river-stone Gothic Revival parishes of the Monongahela towns (St. Peter's, Church
            // Street, Brownsville, 1843): a stone nave with a tower stood forward of its front, the door deep in the
            // tower's foot under a pointed arch, lancets set back in the walls under stone hoods, stepped buttresses down
            // the sides, a five-sided apse at the back. Reading: Docs/Architecture/st_brigids/reading.md.
            float hw = plan.Width * 0.5f, d = plan.Depth, h = plan.Height, rise = 7.5f, f = 0.3f;
            const string stone = "stone", dressed = "concrete";
            const float tw = 2.4f;
            float tf = f + 0.6f, tTop = h + 9.04f, wing = hw + 0.15f;
            var mb = new MeshBuilder();
            var far = new MeshBuilder();
            // The nave's roof, and its gables front and back.
            Gable(mb, null, "roof", -wing, wing, -d, f, h, h + rise, true, 0.45f);
            mb.TriFacing(stone, new Vector3(-wing, h, f), new Vector3(wing, h, f), new Vector3(0, h + rise, f), Vector3.forward);
            mb.TriFacing(stone, new Vector3(-wing, h, -d), new Vector3(wing, h, -d), new Vector3(0, h + rise, -d), Vector3.back);
            // The front either side of the tower: a skin over the old flat front, a lancet set back in each half.
            float wx = (tw + wing) * 0.5f;
            mb.Matrix = Matrix4x4.Translate(new Vector3(0, 0, f));
            LancetWall(mb, stone, dressed, -wing, -tw, -1f, h, f, new[] { new Vector4(-wx, 2.2f, 1.3f, 5.2f) }, new[] { "glass" });
            LancetWall(mb, stone, dressed, tw, wing, -1f, h, f, new[] { new Vector4(wx, 2.2f, 1.3f, 5.2f) }, new[] { "glass" });
            mb.Box(dressed, new Vector3(-wing, -1f, 0f), new Vector3(-tw, 0.6f, 0.1f));
            mb.Box(dressed, new Vector3(tw, -1f, 0f), new Vector3(wing, 0.6f, 0.1f));
            // Stepped buttresses at the front corners.
            Buttress(mb, stone, dressed, -wing - 0.2f, -wing + 0.55f, 0f, 0.75f, 0.45f, -1f, 4.6f, h + 0.3f);
            Buttress(mb, stone, dressed, wing - 0.55f, wing + 0.2f, 0f, 0.75f, 0.45f, -1f, 4.6f, h + 0.3f);
            mb.Matrix = Matrix4x4.identity;

            // The tower, in the far materials so it still shows through the fog from across town. Its front stands
            // forward of the nave with the door, a lancet and the belfry stacked in it; above the roof its sides and back
            // close round the old tower inside, with a belfry opening each side; a cornice and pinnacles at the top.
            far.Matrix = Matrix4x4.Translate(new Vector3(0, 0, tf));
            LancetWall(far, stone, dressed, -tw, tw, -1f, tTop, 0.6f,
                new[] { new Vector4(0, 0.45f, 2.4f, 4.9f), new Vector4(0, 6.9f, 1.1f, 3.3f), new Vector4(0, tTop - 3.3f, 1.2f, 2.8f) },
                new[] { "door", "glass", "louvre" });
            Buttress(far, stone, dressed, -tw - 0.15f, -tw + 0.45f, 0f, 0.55f, 0.35f, -1f, 5.2f, h + 1.2f);
            Buttress(far, stone, dressed, tw - 0.45f, tw + 0.15f, 0f, 0.55f, 0.35f, -1f, 5.2f, h + 1.2f);
            far.Matrix = Matrix4x4.identity;
            const float tb = -4.65f;
            float tc = (tb + f) * 0.5f;
            foreach (float sg in new[] { -1f, 1f })
            {
                far.Matrix = Matrix4x4.TRS(new Vector3(sg * tw, 0, 0), Quaternion.Euler(0, sg * 90f, 0), Vector3.one);
                float lx0 = sg > 0f ? -f : tb, lx1 = sg > 0f ? -tb : f, oc = sg > 0f ? -tc : tc;
                LancetWall(far, stone, dressed, lx0, lx1, h, tTop, 0.2f, new[] { new Vector4(oc, tTop - 3.3f, 1.2f, 2.8f) }, new[] { "louvre" });
            }
            far.Matrix = Matrix4x4.identity;
            far.Box(stone, new Vector3(-tw, h, tb), new Vector3(tw, tTop, tb + 0.4f));
            far.Box(stone, new Vector3(-tw, tTop - 0.3f, tb), new Vector3(tw, tTop, tf));
            far.Box(dressed, new Vector3(-tw - 0.1f, tTop - 0.45f, tb - 0.1f), new Vector3(tw + 0.1f, tTop - 0.2f, tf + 0.1f));
            foreach (var c in new[] { new Vector3(-tw + 0.25f, tTop, tb + 0.25f), new Vector3(tw - 0.25f, tTop, tb + 0.25f), new Vector3(-tw + 0.25f, tTop, tf - 0.25f), new Vector3(tw - 0.25f, tTop, tf - 0.25f) })
                far.Prism(stone, c, 0.26f, 1.9f, 4, 0.02f);
            // The spire and its cross, on the old tower's top.
            far.Prism("roof", new Vector3(0, tTop - 0.02f, -2.4f), 3.16f, 9.08f, 4, 0.1f);
            far.Beam("metal_dark", new Vector3(0, h + 17.6f, -2.4f), new Vector3(0, h + 19.8f, -2.4f), 0.12f);
            far.Beam("metal_dark", new Vector3(-0.6f, h + 19.0f, -2.4f), new Vector3(0.6f, h + 19.0f, -2.4f), 0.1f);
            far.Suffix(TownPalette.Far);
            far.ToObject("ChurchSpire", church, _pal, false);

            // The sides: lancets set back between stepped buttresses, on a water table.
            foreach (float sg in new[] { -1f, 1f })
            {
                mb.Matrix = Matrix4x4.TRS(new Vector3(sg * wing, 0, 0), Quaternion.Euler(0, sg * 90f, 0), Vector3.one);
                float lx0 = sg > 0f ? -f : -d, lx1 = sg > 0f ? d : f;
                var wins = new List<Vector4>();
                var fills = new List<string>();
                var butts = new List<float>();
                for (float z = -3.5f; z > -d + 2f; z -= 4.4f)
                {
                    wins.Add(new Vector4(sg > 0f ? -z : z, 1.6f, 1.1f, 5.0f));
                    fills.Add("glass");
                    float bz = z - 2.2f;
                    if (bz > -d + 0.5f) butts.Add(sg > 0f ? -bz : bz);
                }
                LancetWall(mb, stone, dressed, lx0, lx1, -1f, h, 0.15f, wins.ToArray(), fills.ToArray());
                mb.Box(dressed, new Vector3(lx0, -1f, 0f), new Vector3(lx1, 0.6f, 0.1f));
                foreach (float bx in butts) Buttress(mb, stone, dressed, bx - 0.3f, bx + 0.3f, 0f, 0.8f, 0.45f, -1f, h * 0.5f, h * 0.85f);
            }
            mb.Matrix = Matrix4x4.identity;
            // The apse, five-sided out of the back wall, and its roof.
            mb.Prism(stone, new Vector3(0, -1f, -d), hw * 0.55f, h * 0.8f + 1f, 8);
            mb.Prism("roof", new Vector3(0, h * 0.8f - 0.05f, -d), hw * 0.55f + 0.35f, 3.2f, 8, 0.12f);

            // A landing at the door and steps down to the street, stood on footings in case the ground falls away.
            mb.Box("stone", new Vector3(-4f, -1f, tf), new Vector3(4f, 0.45f, tf + 1.4f));
            mb.Box("stone", new Vector3(-4.4f, -1f, tf + 1.4f), new Vector3(4.4f, 0.3f, tf + 1.8f));
            mb.Box("stone", new Vector3(-4.8f, -1f, tf + 1.8f), new Vector3(4.8f, 0.15f, tf + 2.2f));
            foreach (float x in new[] { -4.1f, 4.1f }) mb.Beam("metal_dark", new Vector3(x, 0.15f, tf + 2.1f), new Vector3(x, 1.25f, tf + 2.1f), 0.05f);
            // The notice board by the front corner.
            float nx = hw + 1.2f, nz = f + 1.2f;
            mb.Box("wood", new Vector3(nx - 0.75f, 0, nz - 0.05f), new Vector3(nx - 0.65f, 1.9f, nz + 0.05f));
            mb.Box("wood", new Vector3(nx + 0.65f, 0, nz - 0.05f), new Vector3(nx + 0.75f, 1.9f, nz + 0.05f));
            mb.Box("door_green", new Vector3(nx - 0.7f, 0.9f, nz - 0.04f), new Vector3(nx + 0.7f, 1.85f, nz + 0.04f));
            mb.Box("trim", new Vector3(nx - 0.62f, 0.98f, nz + 0.04f), new Vector3(nx + 0.62f, 1.6f, nz + 0.05f));
            var dress = mb.ToObject("ChurchFront", church, _pal, false);
            var board = new GameObject("ChurchNotice");
            board.transform.SetParent(church, false);
            Sign(board.transform, new SignLabel { Text = "ST. BRIGID'S", Position = new Vector3(nx, 1.68f, nz + 0.06f), Height = 0.13f, MaxWidth = 1.3f, Color = new Color(0.86f, 0.84f, 0.76f) });
            Sign(board.transform, new SignLabel { Text = "MASS SAT 5 PM  SUN 9 AM", Position = new Vector3(nx, 1.3f, nz + 0.06f), Height = 0.09f, MaxWidth = 1.15f, Color = new Color(0.15f, 0.15f, 0.16f) });
        }

        // ---- The bypass ----

        /// <summary>
        /// Where the bypass crosses a street, solid abutment walls stand either side of it, with a drip stain under the
        /// deck's edge; where it crosses the tracks, a bent of two columns and a cap beam stands either side.
        /// </summary>
        void OverpassCrossings(Vector2 a, Vector2 d, Vector2 n, float L, float h, List<float[]> tracks)
        {
            bool was = false;
            float start = 0f;
            for (float u = 0f; u <= L + 1f; u += 1f)
            {
                var c = a + d * Mathf.Min(u, L);
                bool road = u <= L && OnStreet(c, 0.5f), rail = u <= L && NearLine(c, tracks, 3.5f);
                bool now = road || rail;
                if (now && !was) start = u;
                if (!now && was)
                {
                    bool isRoad = OnStreet(a + d * ((start + u) * 0.5f), 0.5f);
                    foreach (float at in new[] { start - 3f, u + 2f })
                    {
                        if (at < 0.5f || at > L - 0.5f) continue;
                        var p = a + d * at;
                        if (OnStreet(p, 0.3f) || NearLine(p, tracks, 3.2f)) continue;
                        if (isRoad) Abutment(a, d, n, at, h, at < start ? -1f : 1f);
                        else Bent(a, d, n, at, h);
                    }
                }
                was = now;
            }
        }

        /// <summary>
        /// A spill-through abutment: a bank of riprap sloping from under the deck down to the ground, away from the
        /// street, with a short concrete seat wall at its top carrying the deck. away is +1 when the bank runs out toward
        /// higher u.
        /// </summary>
        void Abutment(Vector2 a, Vector2 d, Vector2 n, float u, float h, float away)
        {
            const float soffit = 7f, seat = 1.4f, run = 9f;
            float top = soffit - seat, v0 = -h + 0.3f, v1 = h - 0.3f;
            float uf = u, ub = u + away * run;                  // the foot of the slope, where it meets the ground, and its far end
            System.Func<float, float, float, Vector3> P = (uu, v, y) => new Vector3(a.x + d.x * uu + n.x * v, y, a.y + d.y * uu + n.y * v);
            var D = new Vector3(d.x, 0, d.y) * away;
            // The slope face, and the flat top under the deck back to the seat wall.
            float crest = u + away * (run * 0.75f);
            _sceneryMb.QuadFacing("riprap", P(uf, v0, -0.2f), P(uf, v1, -0.2f), P(crest, v1, top), P(crest, v0, top), (Vector3.up - D).normalized);
            _sceneryMb.QuadFacing("riprap", P(crest, v0, top), P(crest, v1, top), P(ub, v1, top), P(ub, v0, top), Vector3.up);
            foreach (float v in new[] { v0, v1 })
            {
                var side = new Vector3(n.x, 0, n.y) * (v > 0 ? 1f : -1f);
                _sceneryMb.QuadFacing("riprap", P(uf, v, -0.2f), P(ub, v, -0.2f), P(ub, v, top), P(crest, v, top), side);
            }
            // The seat wall on the crest, form joints down its face, a drip stain under the deck's edge.
            float s0 = Mathf.Min(crest, crest + away * 0.6f), s1 = Mathf.Max(crest, crest + away * 0.6f);
            OBox(_sceneryMb, "retaining_concrete", a, d, n, s0, s1, v0, v1, top - 0.3f, soffit);
            for (float v = v0 + 1.2f; v < v1 - 0.5f; v += 1.2f)
                OBox(_sceneryMb, "trim_dark", a, d, n, s0 - 0.01f, s1 + 0.01f, v - 0.015f, v + 0.015f, top - 0.2f, soffit - 0.05f);
            OBox(_sceneryMb, "asphalt_patch", a, d, n, s0 - 0.015f, s1 + 0.015f, v0 + 0.2f, v1 - 0.2f, soffit - 0.45f, soffit - 0.05f);
            // Solid where the bank stands more than knee high.
            float mid = u + away * run * 0.6f;
            Pierside(a, d, n, mid, (h - 0.3f) * 2f, run * 0.8f);
        }

        void Bent(Vector2 a, Vector2 d, Vector2 n, float u, float h)
        {
            foreach (float v in new[] { -h + 2.2f, h - 2.2f })
            {
                OBox(_sceneryMb, "retaining_concrete", a, d, n, u - 0.55f, u + 0.55f, v - 0.55f, v + 0.55f, -0.3f, 6.3f);
                var c = a + d * u + n * v;
                var go = new GameObject("Pier");
                go.transform.SetParent(_blockers, false);
                go.transform.localPosition = new Vector3(c.x, 3.2f + TownTerrain.Height(c.x, c.y), c.y);
                go.transform.localRotation = Quaternion.LookRotation(new Vector3(d.x, 0, d.y));
                go.AddComponent<BoxCollider>().size = new Vector3(1.1f, 6.4f, 1.1f);
            }
            OBox(_sceneryMb, "concrete", a, d, n, u - 0.7f, u + 0.7f, -h + 1.2f, h - 1.2f, 6.2f, 7f);
        }

        void Pierside(Vector2 a, Vector2 d, Vector2 n, float u, float width, float thick)
        {
            var c = a + d * u;
            var go = new GameObject("Pier");
            go.transform.SetParent(_blockers, false);
            go.transform.localPosition = new Vector3(c.x, 3.5f + TownTerrain.Height(c.x, c.y), c.y);
            go.transform.localRotation = Quaternion.LookRotation(new Vector3(d.x, 0, d.y));
            go.AddComponent<BoxCollider>().size = new Vector3(width, 7f, thick);
        }

        /// <summary>Steel guard rail along both deck edges, inside the parapets: a W-beam on posts every 2 m.</summary>
        void GuardRail(Vector2 a, Vector2 d, Vector2 n, float L, float h)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                float v = s * (h - 0.75f);
                OBox(_sceneryMb, "steel_dull", a, d, n, -0.5f, L + 0.5f, v - 0.05f, v + 0.05f, 8.45f, 8.78f);
                for (float u = 0f; u <= L; u += 2f)
                    OBox(_sceneryMb, "metal_dark", a, d, n, u - 0.06f, u + 0.06f, Mathf.Min(v + s * 0.05f, v + s * 0.17f), Mathf.Max(v + s * 0.05f, v + s * 0.17f), 8f, 8.7f);
            }
        }
    }
}
