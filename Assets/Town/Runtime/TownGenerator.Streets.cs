using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;

namespace NovemberForever.Town
{
    /// <summary>
    /// The town as the plan draws it (Docs/TownMap/street-pass.md). When the layout says streets_from_lots, the streets
    /// may bend and run off the grid, every named place stands where the plan put it, and the ground, kerbs, street wear
    /// and street furniture come from the lots file instead of from rectangles. Without that flag nothing here runs.
    /// </summary>
    public sealed partial class TownGenerator
    {
        bool DataStreets { get { return _l.StreetsFromLots && _l.Lots != null && _l.Lots.Streets != null; } }

        /// <summary>
        /// A place's frame from the plan: the street it stands on, the side it stands on (n points from the street to the
        /// building), and u = 0 at the middle of its front. The way returned is a copy of the street piece, run along the
        /// front, so the code that builds along a street builds the place where the plan has it.
        /// </summary>
        bool PlanFrame(PlaceSpec p, out Way w, out Vector2 n, out float u)
        {
            w = null; n = Vector2.up; u = 0;
            if (!DataStreets) return false;
            var at = p.Door != null && p.Door.Length >= 2 ? new Vector2(p.Door[0], p.Door[1])
                   : p.Center != null && p.Center.Length >= 2 ? new Vector2(p.Center[0], p.Center[1]) : (Vector2?)null;
            if (at == null) return false;
            // The piece of the street nearest the place.
            Way best = null; float bestD = float.MaxValue, bestT = 0;
            foreach (var x in _ways)
            {
                if (x.S.Id != p.Street) continue;
                float t = Mathf.Clamp(Vector2.Dot(at.Value - x.A, x.D), 0, x.L);
                float d = (x.A + x.D * t - at.Value).magnitude;
                if (d < bestD) { bestD = d; best = x; bestT = t; }
            }
            if (best == null) return false;
            var onLine = best.A + best.D * bestT;
            if (p.Facing != null && p.Facing.Length >= 2 && new Vector2(p.Facing[0], p.Facing[1]).sqrMagnitude > 0.01f)
                n = -new Vector2(p.Facing[0], p.Facing[1]).normalized;
            else
                n = (at.Value - onLine).sqrMagnitude > 0.01f ? (at.Value - onLine).normalized : best.Normals[0];
            // Along the front, pointed east (or north, on a front that runs nearer north-south), as door offsets are written.
            var t2 = new Vector2(n.y, -n.x);
            bool ew = Mathf.Abs(t2.x) > Mathf.Abs(t2.y);
            if ((ew ? t2.x : t2.y) < 0) t2 = -t2;
            // A spot is measured out from the street's own centre line. A building stands with its front on the plan
            // footprint's front edge, which lies Front metres out from where the copied centre line runs.
            float front = best.Front;
            var origin = onLine;
            if (p.Kind != "spot" && p.Center != null && p.Center.Length >= 2)
            {
                var c = new Vector2(p.Center[0], p.Center[1]);
                float near = Vector2.Dot(at.Value - c, n) - 1f;          // without a footprint: the door anchor stands 1 m out
                if (p.Footprint != null && p.Footprint.Count >= 3)
                {
                    near = float.MaxValue;
                    foreach (var q in p.Footprint) near = Mathf.Min(near, Vector2.Dot(new Vector2(q[0], q[1]) - c, n));
                }
                var frontMid = c + n * near;
                origin = frontMid - n * front;
            }
            else origin = onLine + t2 * Vector2.Dot(at.Value - onLine, t2);   // level with the spot along the street
            w = new Way
            {
                S = best.S, A = origin - t2 * 500f, D = t2, L = 1000f, Rh = best.Rh, Sw = best.Sw, EW = ew,
                Slanted = best.Slanted, OpenA = true, OpenB = true,
                Normals = new[] { n, -n },
            };
            u = 500f;
            return true;
        }

        /// <summary>A box in a frame of its own: from u0 to u1 along d, v0 to v1 across n, y0 to y1 up, about a point.</summary>
        static void OBox(MeshBuilder mb, string mat, Vector2 a, Vector2 d, Vector2 n, float u0, float u1, float v0, float v1, float y0, float y1)
        {
            System.Func<float, float, float, Vector3> P = (u, v, y) => new Vector3(a.x + d.x * u + n.x * v, y, a.y + d.y * u + n.y * v);
            Vector3 D = new Vector3(d.x, 0, d.y), N = new Vector3(n.x, 0, n.y);
            mb.QuadFacing(mat, P(u0, v0, y1), P(u1, v0, y1), P(u1, v1, y1), P(u0, v1, y1), Vector3.up);
            mb.QuadFacing(mat, P(u0, v0, y0), P(u1, v0, y0), P(u1, v0, y1), P(u0, v0, y1), -N);
            mb.QuadFacing(mat, P(u0, v1, y0), P(u1, v1, y0), P(u1, v1, y1), P(u0, v1, y1), N);
            mb.QuadFacing(mat, P(u0, v0, y0), P(u0, v1, y0), P(u0, v1, y1), P(u0, v0, y1), -D);
            mb.QuadFacing(mat, P(u1, v0, y0), P(u1, v1, y0), P(u1, v1, y1), P(u1, v0, y1), D);
        }

        /// <summary>The ground, kerbs, wear and street things from the lots file.</summary>
        void StreetsBuild(Transform ground)
        {
            var st = _l.Lots.Streets;
            if (_measure || st == null) return;
            var walk = new Dictionary<long, MeshBuilder>();
            var rest = new Dictionary<long, MeshBuilder>();
            var banks = new Dictionary<long, MeshBuilder>();
            foreach (var g in st.Ground)
            {
                if (g.Tris == null) continue;
                var chunks = g.Walk ? walk : rest;
                string gmat = FieldMat(g);
                for (int i = 0; i + 5 < g.Tris.Length; i += 6)
                {
                    var a = new Vector3(g.Tris[i], g.Y, g.Tris[i + 1]);
                    var b = new Vector3(g.Tris[i + 2], g.Y, g.Tris[i + 3]);
                    var c = new Vector3(g.Tris[i + 4], g.Y, g.Tris[i + 5]);
                    var mb = Chunk(chunks, (a + b + c) / 3f);
                    mb.Ground = true;
                    mb.TriFacing(gmat, a, b, c, Vector3.up);
                }
            }
            foreach (var w in st.Walls)
            {
                if (w.A == null || w.B == null) continue;
                var a = new Vector3(w.A[0], 0, w.A[1]);
                var b = new Vector3(w.B[0], 0, w.B[1]);
                var side = Vector3.Cross(Vector3.up, b - a).normalized;
                // A kerb is stepped over, so it goes in with the walkable street ground; built with the lots' ground it would be
                // marked not walkable and the navmesh would split along every kerb, road from sidewalk. Walls too high to step
                // stay with the lots.
                var mb = Chunk(w.Y1 - w.Y0 < 0.3f ? walk : banks, a);
                mb.Ground = true;
                // Seen from both sides: a kerb from the road, a bank from below.
                mb.QuadFacing(w.Mat, a + Vector3.up * w.Y0, b + Vector3.up * w.Y0, b + Vector3.up * w.Y1, a + Vector3.up * w.Y1, side);
                mb.QuadFacing(w.Mat, b + Vector3.up * w.Y0, a + Vector3.up * w.Y0, a + Vector3.up * w.Y1, b + Vector3.up * w.Y1, -side);
            }
            foreach (var g in st.Paint)
            {
                if (g.Tris == null) continue;
                for (int i = 0; i + 5 < g.Tris.Length; i += 6)
                {
                    var a = new Vector3(g.Tris[i], g.Y, g.Tris[i + 1]);
                    var b = new Vector3(g.Tris[i + 2], g.Y, g.Tris[i + 3]);
                    var c = new Vector3(g.Tris[i + 4], g.Y, g.Tris[i + 5]);
                    Chunk(_paintChunks, a).TriFacing(g.Mat, a, b, c, Vector3.up);
                }
            }
            int k = 0;
            foreach (var mb in walk.Values) mb.ToObject("Street_" + (k++), ground, _pal, true);
            var lotsParent = ground.parent != null ? ground.parent.Find("Lots") : null;
            // The land nobody walks on (yards, verges, banks) is left out of the NavMesh rather than baked as not walkable.
            // Baked, it won wherever it lay within a few centimetres of something walkable: the ground floor of a house
            // stood on the land, a back step, a path across a yard. Left out, nothing is walkable there unless something
            // walkable is built on it, which is what it meant; the steeper banks still go in with the lots, not walkable.
            _land = Container("Land", false);
            _land.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            k = 0;
            foreach (var mb in rest.Values) mb.ToObject("Land_" + (k++), _land, _pal, true);
            k = 0;
            foreach (var mb in banks.Values) mb.ToObject("Bank_" + (k++), lotsParent != null ? lotsParent : ground, _pal, true);

            // Street things; poles of one chain are strung together in order.
            var lastPole = new Dictionary<string, Vector3>();
            foreach (var t in st.Things)
            {
                var at = new Vector3(t.X, t.Y, t.Z);
                Prop(t.Kind, at, t.Yaw, null, t.Collide);
                if (t.Kind == "streetlight" || t.Kind == "pole") _curbUsed.Add(at);
                if (t.Kind != "pole" || string.IsNullOrEmpty(t.Chain)) continue;
                Vector3 last;
                if (lastPole.TryGetValue(t.Chain, out last) && (last - at).magnitude < 60f)
                {
                    var across = Quaternion.Euler(0, t.Yaw, 0) * Vector3.right;
                    Wire(last + Vector3.up * 8.05f - across, at + Vector3.up * 8.05f - across, 0.8f);
                    Wire(last + Vector3.up * 8.05f + across, at + Vector3.up * 8.05f + across, 0.8f);
                    Wire(last + Vector3.up * 7.0f, at + Vector3.up * 7.0f, 1.0f);
                }
                lastPole[t.Chain] = at;
            }
        }

        /// <summary>A rectangle inside an area that is not one, from the lots file, for the code that dresses areas.</summary>
        bool DataAreaRect(AreaSpec a, out Rect r)
        {
            r = default(Rect);
            float[] v;
            if (!DataStreets || _l.Lots.Streets.AreaRects == null || !_l.Lots.Streets.AreaRects.TryGetValue(a.Id, out v) || v == null || v.Length < 4) return false;
            r = Rect.MinMaxRect(v[0], v[1], v[2], v[3]);
            return true;
        }

        /// <summary>Is this point on a street (road or sidewalk), whichever way the street runs?</summary>
        /// <summary>
        /// Inside a carriageway (the road, kerb to kerb): no yard or street thing may stand there but a vehicle (evaluations
        /// Q and R: posts, a bench and a lumber pile in Depot Road at town_rail_2).
        /// </summary>
        bool OnRoad(Vector2 p, float margin = 0.2f)
        {
            if (_ways == null) return false;
            foreach (var w in _ways)
            {
                float t = Vector2.Dot(p - w.A, w.D);
                if (t < -w.RoadA + margin || t > w.L + w.RoadB - margin) continue;
                if (Mathf.Abs(Vector2.Dot(p - w.A, w.Normals[0])) <= w.Rh - margin) return true;
            }
            return false;
        }

        bool OnStreet(Vector2 p, float margin = 0f)
        {
            foreach (var w in _ways)
            {
                float t = Vector2.Dot(p - w.A, w.D);
                if (t < -w.RoadA - margin || t > w.L + w.RoadB + margin) continue;
                if (Mathf.Abs(Vector2.Dot(p - w.A, w.Normals[0])) <= w.Front + margin) return true;
            }
            return false;
        }

        /// <summary>Tracks along a line, as many as given, gap metres apart: ties and two rails each, flush where a street crosses.</summary>
        void TrackLine(List<float[]> pts, int tracks, float gap)
        {
            if (pts == null || pts.Count < 2) return;
            tracks = Mathf.Max(1, tracks);
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                var a = new Vector2(pts[i][0], pts[i][1]);
                var b = new Vector2(pts[i + 1][0], pts[i + 1][1]);
                float L = (b - a).magnitude;
                if (L < 0.5f) continue;
                var d = (b - a) / L;
                var n = new Vector2(-d.y, d.x);
                for (int k = 0; k < tracks; k++)
                {
                    float off = (k - (tracks - 1) * 0.5f) * gap;
                    float runStart = 0;
                    bool runRoad = OnStreet(a + n * off), first = true;
                    for (float u = 0; u <= L + 1.2f; u += 1.2f)
                    {
                        bool end = u >= L;
                        float uu = Mathf.Min(u, L);
                        var c = a + d * uu + n * off;
                        bool road = !end && OnStreet(c, 0.3f);
                        if (!end && !road) OBox(_sceneryMb, "wood_pole", a, d, n, uu - 0.11f, uu + 0.11f, off - 1.25f, off + 1.25f, 0.05f, 0.11f);
                        if (first) { runRoad = road; first = false; }
                        if (end || road != runRoad)
                        {
                            float y0 = runRoad ? -0.1f : 0.05f, y1 = runRoad ? 0.02f : 0.2f;
                            foreach (float s in new[] { -0.72f, 0.72f })
                                OBox(_sceneryMb, "metal_dark", a, d, n, runStart, uu, off + s - 0.04f, off + s + 0.04f, y0, y1);
                            runStart = uu;
                            runRoad = road;
                        }
                    }
                }
            }
        }

        /// <summary>The bypass on its line: a deck 7 m up, parapets, and piers every 28 m wherever they do not stand in a street or on the tracks.</summary>
        void OverpassLine(List<float[]> pts, float width, List<float[]> tracks)
        {
            if (pts == null || pts.Count < 2) return;
            float h = Mathf.Max(6f, width) * 0.5f;
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                var a = new Vector2(pts[i][0], pts[i][1]);
                var b = new Vector2(pts[i + 1][0], pts[i + 1][1]);
                float L = (b - a).magnitude;
                if (L < 0.5f) continue;
                var d = (b - a) / L;
                var n = new Vector2(-d.y, d.x);
                OBox(_sceneryMb, "concrete", a, d, n, -0.5f, L + 0.5f, -h, h, 7f, 8f);
                OBox(_sceneryMb, "concrete", a, d, n, -0.5f, L + 0.5f, -h, -h + 0.3f, 8f, 8.9f);
                OBox(_sceneryMb, "concrete", a, d, n, -0.5f, L + 0.5f, h - 0.3f, h, 8f, 8.9f);
                GuardRail(a, d, n, L, h);
                OverpassCrossings(a, d, n, L, h, tracks);
                for (float u = 10f; u < L - 2f; u += 28f)
                {
                    var c = a + d * u;
                    // Keep clear of the banks and bents that stand either side of a street or the tracks.
                    if (OnStreet(c, 13f) || NearLine(c, tracks, 9f)) continue;
                    // A bent of two columns and a cap beam, not a solid wall: seen end on, a wall reads as a building.
                    Bent(a, d, n, u, h);
                }
            }
        }

        static bool NearLine(Vector2 p, List<float[]> pts, float within)
        {
            if (pts == null) return false;
            for (int i = 0; i + 1 < pts.Count; i++)
                if (SegDist(p, new Vector2(pts[i][0], pts[i][1]), new Vector2(pts[i + 1][0], pts[i + 1][1])) < within) return true;
            return false;
        }
    }
}
