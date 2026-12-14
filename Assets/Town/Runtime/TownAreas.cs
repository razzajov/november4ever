using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>The open areas of the town: park, cemetery, rail yard, tracks, the mill, the river and the rest.</summary>
    public sealed partial class TownGenerator
    {
        readonly Dictionary<string, Rect> _areaRects = new Dictionary<string, Rect>();
        readonly MeshBuilder _sceneryMb = new MeshBuilder { Ground = true };

        /// <summary>Claims the ground for every area before anything is built, so buildings keep off it.</summary>
        void AreaZones()
        {
            foreach (var a in _l.Areas)
            {
                var r = Outline(a.Outline);
                if (r.width < 0.5f || r.height < 0.5f) continue;
                if (DataStreets && !(a.Kind == "park" || a.Kind == "lot" || a.Kind == "car_park" || a.Kind == "apron" || a.Id == "schoolyard"))
                {
                    // The lots file lays this area's ground; the dressing gets a rectangle inside its outline, if it has one.
                    Rect inner;
                    if (DataAreaRect(a, out inner)) { _areaRects[a.Id] = inner; AddBlock(inner, BArea); }
                    continue;
                }
                // In data mode the lots file gives the rectangle, already stretched to the sidewalks where it should be
                // and cleared of lots; the grid's own Snap knows only the straight streets.
                Rect given;
                if (DataStreets && DataAreaRect(a, out given)) r = given;
                else if (a.Walkable) r = Snap(r, a.Kind == "park" ? 30f : 12f);
                _areaRects[a.Id] = r;
                switch (a.Kind)
                {
                    case "park": case "cemetery": AddZone(r, Grass); AddBlock(r, BWalk); break;
                    case "lot": case "car_park": AddZone(r, Yard); AddBlock(r, BWalk); break;
                    case "apron": AddZone(r, GravelWalk); AddBlock(r, BWalk); break;
                    case "water": AddZone(r, Water); AddBlock(r, BArea); break;
                    case "tracks": AddZone(r, Gravel); AddBlock(r, BTracks); break;
                    case "overpass": AddBlock(r, BArea); break;
                    case "landmark": AddBlock(Grow(r, 4f), BArea); break;
                    default:
                        AddZone(r, a.Id != null && a.Id.Contains("school") ? Blacktop : Gravel);
                        AddBlock(Grow(r, 8f), BArea);
                        break;
                }
            }
        }

        /// <summary>Stretches a walkable area out to the sidewalks around it, so it can be walked into.</summary>
        Rect Snap(Rect r, float max)
        {
            float x0 = float.MinValue, x1 = float.MaxValue, z0 = float.MinValue, z1 = float.MaxValue;
            foreach (var w in _ways)
            {
                if (w.Slanted) continue;
                var c = w.Corridor;
                bool zOver = c.yMin < r.yMax && c.yMax > r.yMin, xOver = c.xMin < r.xMax && c.xMax > r.xMin;
                if (zOver && c.xMax <= r.xMin + 0.01f && r.xMin - c.xMax <= max) x0 = Mathf.Max(x0, c.xMax);
                if (zOver && c.xMin >= r.xMax - 0.01f && c.xMin - r.xMax <= max) x1 = Mathf.Min(x1, c.xMin);
                if (xOver && c.yMax <= r.yMin + 0.01f && r.yMin - c.yMax <= max) z0 = Mathf.Max(z0, c.yMax);
                if (xOver && c.yMin >= r.yMax - 0.01f && c.yMin - r.yMax <= max) z1 = Mathf.Min(z1, c.yMin);
            }
            return Rect.MinMaxRect(x0 > float.MinValue ? x0 : r.xMin, z0 > float.MinValue ? z0 : r.yMin, x1 < float.MaxValue ? x1 : r.xMax, z1 < float.MaxValue ? z1 : r.yMax);
        }

        void Areas()
        {
            foreach (var a in _l.Areas)
            {
                if (DataStreets && a.Kind == "tracks") { TrackLine(a.Line, a.Tracks > 0 ? a.Tracks : 2, 4.2f); continue; }
                if (DataStreets && a.Kind == "overpass")
                {
                    List<float[]> rails = null;
                    foreach (var t in _l.Areas) if (t.Kind == "tracks" && t.Line != null) rails = t.Line;
                    OverpassLine(a.Line, a.LineWidth > 0 ? a.LineWidth : 14f, rails);
                    continue;
                }
                Rect r;
                if (!_areaRects.TryGetValue(a.Id, out r)) continue;
                switch (a.Kind)
                {
                    case "park": Park(a, r); break;
                    case "cemetery": Cemetery(a, r); break;
                    case "rail_yard": RailYard(r); break;
                    case "tracks": Track(r.center.x - 3.5f, r.yMin, r.yMax); Track(r.center.x + 3.5f, r.yMin, r.yMax); break;
                    case "industrial": Mill(r, a); break;
                    case "overpass": Overpass(r); break;
                    case "landmark": Landmark(a, r); break;
                    case "ruin": Ruin(a, r); break;
                    case "tip": AshTip(a, r); break;
                    case "field": case "meadow": FieldTrack(a, r); break;
                    case "lot": BackLot(a, r); break;
                    case "car_park": CarPark(a, r); break;
                    case "apron": Anchor(a.Anchor, new Vector3(r.center.x, _curb, r.center.y), Quaternion.Euler(0, 90f, 0)); break;
                    case "yard":
                        if (a.Id != null && a.Id.Contains("school")) SchoolYard(r);
                        else if (!DataStreets || a.Id == "salvage") Salvage(r);     // the plan's other yards are open ground
                        break;
                }
                if (!string.IsNullOrEmpty(a.Anchor)) Anchor(a.Anchor, new Vector3(r.center.x, _curb, r.center.y), Quaternion.identity);
            }
            _sceneryMb.ToObject("Scenery", _scenery, _pal, false);
        }

        static Rect Around(float x, float z, float half) { return Rect.MinMaxRect(x - half, z - half, x + half, z + half); }

        /// <summary>A fence round a rectangle, left open wherever an opening covers it.</summary>
        void FenceRect(Rect r, float height, string mat, List<Rect> open)
        {
            FenceEdge(new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), height, mat, open);
            FenceEdge(new Vector2(r.xMin, r.yMax), new Vector2(r.xMax, r.yMax), height, mat, open);
            FenceEdge(new Vector2(r.xMin, r.yMin), new Vector2(r.xMin, r.yMax), height, mat, open);
            FenceEdge(new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), height, mat, open);
        }

        void FenceEdge(Vector2 a, Vector2 b, float height, string mat, List<Rect> open)
        {
            float len = (b - a).magnitude;
            if (len < 0.1f) return;
            var d = (b - a) / len;
            int steps = Mathf.CeilToInt(len);
            float start = -1;
            for (int i = 0; i <= steps; i++)
            {
                bool solid = i < steps;
                if (solid && open != null)
                {
                    var mid = a + d * ((i + 0.5f) * len / steps);
                    foreach (var o in open) if (o.Contains(mid)) { solid = false; break; }
                }
                float at = i * len / steps;
                if (solid && start < 0) start = at;
                if (!solid && start >= 0)
                {
                    Vector2 p = a + d * start, q = a + d * at;
                    _lots.Box(mat, new Vector3(Mathf.Min(p.x, q.x) - 0.04f, _curb - 0.03f, Mathf.Min(p.y, q.y) - 0.04f), new Vector3(Mathf.Max(p.x, q.x) + 0.04f, _curb + height, Mathf.Max(p.y, q.y) + 0.04f));
                    start = -1;
                }
            }
        }

        void Park(AreaSpec a, Rect r)
        {
            var o = Outline(a.Outline);
            float gx = a.Gates.Count > 0 ? a.Gates[0][0] : r.center.x, gz = r.center.y;
            AddZone(Rect.MinMaxRect(gx - 1.5f, r.yMin, gx + 1.5f, r.yMax), Path);
            AddZone(Rect.MinMaxRect(r.xMin, gz - 1.5f, r.xMax, gz + 1.5f), Path);
            var gates = new List<Rect> { Around(gx, r.yMin, 2.2f), Around(gx, r.yMax, 2.2f), Around(r.xMin, gz, 2.2f), Around(r.xMax, gz, 2.2f) };
            bool planned = PlanHasFeatures(a.Id);
            if (planned) ParkRailings(r, gates);       // iron railings on a stone kerb, a lumped, gapped hedge behind (evaluations W and X)
            else FenceRect(r, 1.1f, "metal_green", gates);

            var court = Rect.MinMaxRect(o.xMin + 4f, o.yMin + 5f, o.xMin + 19f, Mathf.Min(o.yMin + 33f, gz - 4f));
            AddZone(court, Yard);
            if (!planned) Prop("hoop", new Vector3(court.center.x, _curb, court.yMin + 0.6f), 0f, null, true);
            if (!planned) Prop("hoop", new Vector3(court.center.x, _curb, court.yMax - 0.6f), 180f, null, true);
            var band = new Vector3(gx + 26f, _curb, gz + 16f);
            var memorial = new Vector3(gx + 5.5f, _curb, r.yMin + 6f);
            var fountain = new Vector3(gx - 7f, _curb, gz + 7f);
            if (!planned) Prop("bandstand", band, 0f, null, true);
            if (!planned) Prop("memorial", memorial, 180f, null, true);
            if (!planned) Prop("fountain", fountain, 0f, null, true);
            if (!planned) Prop("bench", new Vector3(gx + 2.2f, _curb, r.yMin + 22f), 270f, null, true);
            if (!planned) Prop("bench", new Vector3(gx - 2.2f, _curb, r.yMin + 34f), 90f, null, true);
            if (!planned) Prop("bench", new Vector3(gx + 2.2f, _curb, gz + 22f), 270f, null, true);
            if (!planned) Prop("bench", new Vector3(gx - 2.2f, _curb, gz + 30f), 90f, null, true);
            if (!planned) Prop("bench", new Vector3(gx - 40f, _curb, gz + 2.2f), 180f, null, true);
            if (!planned) Prop("bench", new Vector3(gx + 45f, _curb, gz + 2.2f), 180f, null, true);
            Prop("picnic_table", new Vector3(gx + 12f, _curb, gz + 9f), 15f, null, true);
            Prop("picnic_table", new Vector3(gx + 17f, _curb, gz + 13f), 80f, null, true);
            Prop("picnic_table", new Vector3(gx - 16f, _curb, gz - 9f), 40f, null, true);
            Prop("bin", new Vector3(gx + 2.0f, _curb, gz + 2.0f), 0f, null, true);
            Prop("bin", new Vector3(gx + 14f, _curb, gz + 6.5f), 0f, null, true);
            for (float x = r.xMin + 6f; x < r.xMax - 6f; x += 9f)
                if (Mathf.Abs(x - gx) > 6f && Hash01(x, r.yMax) < 0.6f) Prop("shrub", new Vector3(x, _curb, r.yMax - 1.2f), 0f, null, true);
            var courtKeep = Grow(court, 2f);
            for (int i = 0; i < 46; i++)
            {
                var p = new Vector2(Mathf.Lerp(r.xMin + 3f, r.xMax - 3f, Rnd()), Mathf.Lerp(r.yMin + 3f, r.yMax - 3f, Rnd()));
                if (Mathf.Abs(p.x - gx) < 4f || Mathf.Abs(p.y - gz) < 4f || courtKeep.Contains(p)) continue;
                if ((p - new Vector2(band.x, band.z)).magnitude < 8f || (p - new Vector2(fountain.x, fountain.z)).magnitude < 4f || (p - new Vector2(memorial.x, memorial.z)).magnitude < 4f) continue;
                Prop("tree", new Vector3(p.x, _curb, p.y), Rnd() * 360f, null, true);
            }
            Anchor(a.Id, new Vector3(gx, _curb, gz), Quaternion.identity);
            Anchor(a.Id + "_gate", new Vector3(gx, _curb, r.yMin + 1.5f), Quaternion.identity);
            Anchor(a.Id + "_court", new Vector3(court.center.x, _curb, court.center.y), Quaternion.identity);
            Anchor(a.Id + "_bandstand", new Vector3(band.x, _curb, band.z - 5.5f), Quaternion.identity);
            Anchor(a.Id + "_bench", new Vector3(gx + 1.1f, _curb, r.yMin + 22f), Quaternion.Euler(0, 270f, 0));
        }

        /// <summary>The park's edge: iron railings on a low stone kerb, a hedge behind them in lumps with gaps where people
        /// cut through; open at the gates.</summary>
        void ParkRailings(Rect r, List<Rect> gates)
        {
            var corners = new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };
            var c = r.center;
            for (int e = 0; e < 4; e++)
            {
                Vector2 a = corners[e], b = corners[(e + 1) % 4];
                float len = (b - a).magnitude;
                var d = (b - a) / len;
                float start = -1;
                for (float u = 0; u <= len + 0.01f; u += 1f)
                {
                    var p = a + d * Mathf.Min(u, len);
                    bool open = u >= len;
                    foreach (var g in gates) if (g.Contains(p)) { open = true; break; }
                    if (!open && start < 0) start = u;
                    if ((open || u + 1f > len) && start >= 0)
                    {
                        float end = Mathf.Min(u, len);
                        if (end - start > 0.8f)
                        {
                            var A = a + d * start; var B = a + d * end;
                            LotFences.Build(_lots, new LotFenceSpec { Kind = "iron", A = new[] { A.x, A.y }, B = new[] { B.x, B.y }, Height = 1.2f, Upkeep = 0.5f, Lot = "park" }, _curb - 0.03f);
                            _lots.Box("stone", new Vector3(Mathf.Min(A.x, B.x) - 0.15f, _curb - 0.03f, Mathf.Min(A.y, B.y) - 0.15f), new Vector3(Mathf.Max(A.x, B.x) + 0.15f, _curb + 0.3f, Mathf.Max(A.y, B.y) + 0.15f));
                            var inward = (c - (A + B) * 0.5f).normalized;
                            var hA = A + inward * 1.1f; var hB = B + inward * 1.1f;
                            LotFences.Build(_lots, new LotFenceSpec { Kind = "hedge", A = new[] { hA.x, hA.y }, B = new[] { hB.x, hB.y }, Height = 1.5f, Upkeep = 0.35f, Lot = "park" }, _curb - 0.03f);
                        }
                        start = -1;
                    }
                }
            }
        }

        /// <summary>The mill's perimeter: corrugated sheets on posts every 3 m, rust-streaked, some leaning in, one or two
        /// gone, weeds at the foot; never across a street.</summary>
        void CorrugatedRect(Rect r)
        {
            TownPalette.Define("corrugated_rust", "corrugated", 1.5f, 0.46f, 0.38f, 0.32f);
            var corners = new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };
            var c = r.center;
            for (int e = 0; e < 4; e++)
            {
                Vector2 a = corners[e], b = corners[(e + 1) % 4];
                float len = (b - a).magnitude;
                var d = (b - a) / len;
                var inward = (c - (a + b) * 0.5f).normalized;
                for (float u = 0; u < len - 0.5f; u += 3f)
                {
                    Vector2 p = a + d * u, q = a + d * Mathf.Min(len, u + 3f);
                    if ((Hits(Around((p.x + q.x) * 0.5f, (p.y + q.y) * 0.5f, 1.6f)) & BCorridor) != 0) continue;
                    float h = Hash01(p.x * 1.3f, p.y * 0.7f);
                    float gp = _curb - 0.03f + TownTerrain.Height(p.x, p.y), gq = _curb - 0.03f + TownTerrain.Height(q.x, q.y);
                    _lots.Box("metal_dark", new Vector3(p.x - 0.06f, gp - 0.3f, p.y - 0.06f), new Vector3(p.x + 0.06f, gp + 2.5f, p.y + 0.06f));
                    if (h < 0.07f) continue;                                         // a sheet gone
                    float lean = h < 0.2f ? 0.6f : 0f;                               // one leaning in off its rail
                    var n = new Vector3(inward.x, 0, inward.y);
                    Vector3 P0 = new Vector3(p.x, gp + 0.05f, p.y), Q0 = new Vector3(q.x, gq + 0.05f, q.y);
                    Vector3 P1 = P0 + Vector3.up * 2.3f + n * lean, Q1 = Q0 + Vector3.up * 2.3f + n * lean;
                    string m = h > 0.75f ? "corrugated_rust" : "corrugated_grey";
                    _lots.QuadFacing(m, P0, Q0, Q1, P1, -n);
                    _lots.QuadFacing(m, Q0, P0, P1, Q1, n);
                }
            }
        }

        void Cemetery(AreaSpec a, Rect r)
        {
            float gx = a.Gates.Count > 0 ? a.Gates[0][0] : r.center.x, mz = DataStreets ? Mathf.Min(r.center.y, r.yMin + 8f) : r.center.y;
            AddZone(Rect.MinMaxRect(gx - 1.2f, r.yMin, gx + 1.2f, r.yMax - 5f), Path);
            AddZone(Rect.MinMaxRect(gx, mz - 1.2f, r.xMax - 5f, mz + 1.2f), Path);
            FenceRect(r, 1.3f, "stone", new List<Rect> { Around(gx, r.yMin, 1.8f) });
            var stones = new MeshBuilder { Ground = true };
            for (float z = r.yMin + 5f; z < r.yMax - 3f; z += 4f)
            {
                for (float x = r.xMin + 3f; x < r.xMax - 3f; x += 2.2f)
                {
                    if (Mathf.Abs(x - gx) < 2.2f || Mathf.Abs(z - mz) < 2.6f || _rng.NextDouble() < 0.3) continue;
                    float tall = 0.6f + Rnd() * 0.4f;
                    if (Hash01(x, z) < 0.45f) Prop("gravestone", new Vector3(x, _curb, z), 180f + (Hash01(z, x) - 0.5f) * 14f, null, true);
                    else stones.Box("stone", new Vector3(x - 0.3f, _curb, z - 0.08f), new Vector3(x + 0.3f, _curb + tall, z + 0.08f));
                }
            }
            stones.ToObject("Headstones", _props, _pal, true);
            // The war memorial stands by the lower cross path, near the gate, where the Legion lays its wreath.
            float memZ = mz;
            Prop("memorial", new Vector3(gx + 20f, _curb, memZ + 2.5f), 180f, null, true);
            // "The cemetery" is met at its gate, as people say they will meet there; in data mode the gate is the plan's,
            // at the foot of the path up from Ridge.
            var at = DataStreets && a.Gates.Count > 0 ? new Vector3(a.Gates[0][0], _curb, a.Gates[0][1]) : new Vector3(gx, _curb, r.yMin + 2.5f);
            Anchor(a.Id, at, Quaternion.identity);
            Anchor(a.Id + "_inside", new Vector3(gx, _curb, r.yMin + 2.5f), Quaternion.identity);
            Anchor(a.Id + "_memorial", new Vector3(gx + 20f, _curb, memZ), Quaternion.identity);
        }

        /// <summary>One track running north to south. Flush with the road where it crosses one.</summary>
        void Track(float x, float z0, float z1)
        {
            const float step = 1.2f;
            float runStart = z0;
            bool runRoad = false, first = true;
            for (float z = z0; z < z1 + step; z += step)
            {
                bool end = z >= z1;
                bool road = !end && (Hits(Around(x, z, 0.3f)) & BCorridor) != 0;
                if (!end && !road) _sceneryMb.Box("wood_pole", new Vector3(x - 1.25f, 0.05f, z - 0.11f), new Vector3(x + 1.25f, 0.11f, z + 0.11f));
                if (first) { runRoad = road; first = false; }
                if (end || road != runRoad)
                {
                    float zEnd = Mathf.Min(z, z1), y0 = runRoad ? -0.1f : 0.05f, y1 = runRoad ? 0.02f : 0.2f;
                    foreach (float s in new[] { -0.72f, 0.72f })
                        _sceneryMb.Box("metal_dark", new Vector3(x + s - 0.04f, y0, runStart), new Vector3(x + s + 0.04f, y1, zEnd));
                    runStart = zEnd;
                    runRoad = road;
                }
            }
        }

        void RailYard(Rect r)
        {
            var open = new List<Rect>();
            Rect apron;
            bool hasApron = _areaRects.TryGetValue("rail_yard_apron", out apron);
            if (hasApron) open.Add(Grow(apron, 0.5f));
            float lineX0 = float.MaxValue, lineX1 = float.MinValue;
            foreach (var a in _l.Areas)
            {
                Rect t;
                if (a.Kind != "tracks" || !_areaRects.TryGetValue(a.Id, out t)) continue;
                open.Add(Grow(t, 0.5f));
                lineX0 = Mathf.Min(lineX0, t.xMin); lineX1 = Mathf.Max(lineX1, t.xMax);
            }
            FenceRect(r, 2.4f, "metal", open);
            foreach (float x in new[] { r.xMin + 6f, r.xMin + 14f, r.xMin + 22f, r.xMax - 16f, r.xMax - 10f })
            {
                if (x > lineX0 - 3f && x < lineX1 + 3f) continue;
                Track(x, r.yMin + 4f, r.yMax - 4f);
                for (float z = r.yMin + 12f + Rnd() * 20f; z < r.yMax - 12f; z += 16f + Rnd() * 14f)
                    if (_rng.NextDouble() < 0.6) Prop("boxcar", new Vector3(x, 0.05f, z), 90f, null, false);
            }
            foreach (float fx in new[] { r.xMin + 5f, r.xMax - 5f })
                foreach (float fz in new[] { r.yMin + 5f, r.yMax - 5f })
                    Prop("floodlight", new Vector3(fx, 0.05f, fz), 0f, null, false);
            if (hasApron)
            {
                Prop("shed", new Vector3(apron.xMin + 3.5f, 0.05f, apron.yMax + 3.2f), 180f, null, false);
                Prop("pallets", new Vector3(apron.xMin + 8.5f, 0.05f, apron.yMax + 2.0f), 10f, null, false);
                Prop("oil_drum", new Vector3(apron.xMin + 10.2f, 0.05f, apron.yMax + 1.6f), 0f, null, false);
                Prop("oil_drum", new Vector3(apron.xMin + 10.9f, 0.05f, apron.yMax + 2.1f), 0f, null, false);
            }
        }

        void Solid(string mat, Rect r, float height)
        {
            _sceneryMb.Box(mat, new Vector3(r.xMin, 0, r.yMin), new Vector3(r.xMax, height, r.yMax));
            _sceneryMb.Box("roof_flat", new Vector3(r.xMin - 0.1f, height, r.yMin - 0.1f), new Vector3(r.xMax + 0.1f, height + 0.15f, r.yMax + 0.1f));
        }

        void Mill(Rect r, AreaSpec a)
        {
            bool planned = PlanHasFeatures("papermill");
            if (planned) CorrugatedRect(r);              // sheets on posts, some leaning, one gone (evaluation X: a flat grey wall)
            else FenceRect(r, 2.4f, "metal", null);
            if (DataStreets) { if (!planned) MillWorks(r); }     // with the plan's features the mill is built from them (TownFeatures)
            else
            {
                var hall = Rect.MinMaxRect(r.xMin + 4f, r.yMin + 10f, r.xMax - 14f, r.yMin + 100f);
                Solid("brick_red", hall, 14f);
                for (float z = hall.yMin + 4f; z + 5f < hall.yMax; z += 9f)
                    _sceneryMb.Box("glass_blind", new Vector3(hall.xMax, 7.5f, z), new Vector3(hall.xMax + 0.06f, 11.5f, z + 5f));
                Solid("brick_brown", Rect.MinMaxRect(r.xMin + 8f, r.yMax - 42f, r.xMax - 10f, r.yMax - 8f), 9f);
            }
            // The stack is a far landmark: its fog is capped so it shows down Mill Street as a dim shape.
            // In data mode it stands where the plan puts it, dead on Mill Street's line behind the gates, so the street
            // closes on it.
            var stackAt = DataStreets && a != null && a.Stack != null && a.Stack.Length >= 2
                ? new Vector3(a.Stack[0], 0, a.Stack[1]) : new Vector3(r.xMax - 9f, 0, r.yMin + 109f);
            _sceneryMb.Prism("brick_red" + TownPalette.Far, stackAt, 3.2f, 45f, 10, 2.0f);
        }

        /// <summary>
        /// The school's blacktop as the plan draws it: a half court with the key nearly worn away, two four-square
        /// grids and a hopscotch in yellow, the map of the states the class of 1994 painted, two tetherball poles set
        /// in tyres, a bike rack by the door, the kitchen's dumpster, and weeds along the foot of the fence. Placed
        /// by fractions of the yard so a resized yard keeps its layout.
        /// </summary>
        void SchoolYard(Rect r)
        {
            _builtBy.Add("schoolyard");
            // The gap cut at the Furnace Street corner.
            ChainLinkRect(r, 2.4f, Rect.MinMaxRect(r.xMin + 1.2f, r.yMin - 0.5f, r.xMin + 2.6f, r.yMin + 0.5f));
            float y = _curb - 0.03f + 0.008f;
            System.Func<float, float, Vector3> at = (fx, fz) => new Vector3(Mathf.Lerp(r.xMin, r.xMax, fx), y, Mathf.Lerp(r.yMin, r.yMax, fz));
            var mb = _sceneryMb;
            System.Action<string, Vector3, Vector3, float> line = (mat, a, b, wdt) =>
            {
                var d = b - a; d.y = 0;
                if (d.magnitude < 0.01f) return;
                var n = new Vector3(-d.z, 0, d.x).normalized * (wdt * 0.5f);
                mb.QuadFacing(mat, a - n, b - n, b + n, a + n, Vector3.up);
            };
            System.Action<string, Vector3, float, float, float, float> ring = (mat, c, rad, a0, a1, wdt) =>
            {
                int seg = Mathf.Max(4, Mathf.RoundToInt((a1 - a0) / 15f));
                for (int i = 0; i < seg; i++)
                {
                    float t0 = Mathf.Deg2Rad * Mathf.Lerp(a0, a1, i / (float)seg), t1 = Mathf.Deg2Rad * Mathf.Lerp(a0, a1, (i + 1) / (float)seg);
                    line(mat, c + new Vector3(Mathf.Sin(t0), 0, Mathf.Cos(t0)) * rad, c + new Vector3(Mathf.Sin(t1), 0, Mathf.Cos(t1)) * rad, wdt);
                }
            };

            // Half court, 15 m wide and 14 deep, from a baseline a third of the way up the yard.
            var b0 = at(0.5f, 0.36f);
            float hw = 7.5f, deep = 14f;
            var L0 = b0 + Vector3.left * hw; var R0 = b0 + Vector3.right * hw;
            line("paint_white", L0, R0, 0.11f);
            line("paint_white", L0, L0 + Vector3.forward * deep, 0.11f);
            line("paint_white", R0, R0 + Vector3.forward * deep * 0.55f, 0.11f);           // worn off past here
            line("paint_white", L0 + Vector3.forward * deep, R0 + Vector3.forward * deep - Vector3.right * 4f, 0.11f);
            // The key, repainted by the PTA in 1998 and worn since, filled in so it reads from the street in fog; the
            // free-throw circle over its top.
            line("paint_white", b0 + new Vector3(-1.8f, 0, 0), b0 + new Vector3(-1.8f, 0, 5.8f), 0.14f);
            line("paint_white", b0 + new Vector3(1.8f, 0, 0), b0 + new Vector3(1.8f, 0, 5.8f), 0.14f);
            line("paint_white", b0 + new Vector3(-1.8f, 0, 5.8f), b0 + new Vector3(1.8f, 0, 5.8f), 0.14f);
            ring("paint_white", b0 + Vector3.forward * 5.8f, 1.8f, -90f, 90f, 0.12f);
            mb.QuadFacing("paint_red_faded", b0 + new Vector3(-1.72f, 0.0005f, 0.07f), b0 + new Vector3(1.72f, 0.0005f, 0.07f), b0 + new Vector3(1.72f, 0.0005f, 5.73f), b0 + new Vector3(-1.72f, 0.0005f, 5.73f), Vector3.up);
            ring("paint_white", b0 + Vector3.forward * 1.2f, 6.0f, -78f, 78f, 0.11f);
            line("paint_white", b0 + new Vector3(-5.9f, 0, 0), b0 + new Vector3(-5.9f, 0, 1.2f + 6f * Mathf.Cos(78f * Mathf.Deg2Rad)), 0.11f);
            line("paint_white", b0 + new Vector3(5.9f, 0, 0), b0 + new Vector3(5.9f, 0, 1.2f + 6f * Mathf.Cos(78f * Mathf.Deg2Rad)), 0.11f);
            Prop("hoop", new Vector3(b0.x, _curb - 0.03f, b0.z - 1.25f), 0f, null, false);

            // Two four-square grids and a hopscotch, in yellow, laid on bold enough to read across the yard in fog,
            // the squares numbered with a filled corner square for the king.
            for (int g = 0; g < 2; g++)
            {
                var c = at(0.13f, 0.40f + g * 0.14f);
                float h = 2.6f;
                for (int k = -1; k <= 1; k++)
                {
                    line("paint_yellow", c + new Vector3(k * h, 0, -h), c + new Vector3(k * h, 0, h), 0.17f);
                    line("paint_yellow", c + new Vector3(-h, 0, k * h), c + new Vector3(h, 0, k * h), 0.17f);
                }
                mb.QuadFacing("paint_blue_faded", c + new Vector3(0.1f, 0.0005f, 0.1f), c + new Vector3(h - 0.1f, 0.0005f, 0.1f), c + new Vector3(h - 0.1f, 0.0005f, h - 0.1f), c + new Vector3(0.1f, 0.0005f, h - 0.1f), Vector3.up);
            }
            var hs = at(0.92f, 0.58f);
            float sq = 0.85f;
            int[] row = { 1, 1, 2, 1, 2, 1, 1 };
            for (int i = 0; i < row.Length; i++)
            {
                float z0 = hs.z + i * sq, x0 = hs.x - row[i] * sq * 0.5f;
                for (int j = 0; j < row[i]; j++)
                {
                    float xa = x0 + j * sq, xb = xa + sq;
                    line("paint_yellow", new Vector3(xa, y, z0), new Vector3(xb, y, z0), 0.11f);
                    line("paint_yellow", new Vector3(xa, y, z0 + sq), new Vector3(xb, y, z0 + sq), 0.11f);
                    line("paint_yellow", new Vector3(xa, y, z0), new Vector3(xa, y, z0 + sq), 0.11f);
                    line("paint_yellow", new Vector3(xb, y, z0), new Vector3(xb, y, z0 + sq), 0.11f);
                }
            }

            // The map of the states, half of them faded out: patches of four colours inside a ragged outline.
            var m = at(0.84f, 0.78f);
            string[] states = { "paint_red_faded", "paint_blue_faded", "paint_green_faded", "paint_yellow", "paint_faded" };
            var mr = new System.Random(_l.Seed * 13 + 1994);
            for (int i = 0; i < 26; i++)
            {
                if (mr.NextDouble() < 0.45) continue;                                         // faded to nothing
                float cx = m.x + (float)(mr.NextDouble() - 0.5) * 8.5f, cz = m.z + (float)(mr.NextDouble() - 0.5) * 5.2f;
                float sx = 0.6f + (float)mr.NextDouble() * 1.2f, sz = 0.5f + (float)mr.NextDouble() * 0.9f;
                mb.QuadFacing(states[i % states.Length], new Vector3(cx - sx, y + 0.001f, cz - sz), new Vector3(cx + sx, y + 0.001f, cz - sz),
                    new Vector3(cx + sx, y + 0.001f, cz + sz), new Vector3(cx - sx, y + 0.001f, cz + sz), Vector3.up);
            }
            ring("paint_white", m, 4.6f, -80f, 210f, 0.05f);

            // Tetherball poles set in tyres, no balls.
            foreach (float fx in new[] { 0.16f, 0.22f })
            {
                var c = at(fx, 0.2f); c.y = _curb - 0.03f;
                mb.Prism("tyre", c, 0.38f, 0.22f, 10, 0.34f);
                mb.Prism("metal", c, 0.04f, 3.0f, 6);
                mb.Beam("metal_dark", c + new Vector3(0, 2.95f, 0), c + new Vector3(0.05f, 1.3f, 0.03f), 0.008f);    // the rope, tied off
            }
            // The dumpster by the kitchen. (The bike rack, benches, fountain, flagpole and backstop are in the lots
            // file's area_dress list: TownDress.)
            var dump = at(0.86f, 0.95f); dump.y = _curb - 0.03f;
            mb.Box("metal_green", dump + new Vector3(-1.7f, 0.1f, -1.0f), dump + new Vector3(1.7f, 1.35f, 1.0f));
            mb.Box("metal_dark", dump + new Vector3(-1.75f, 1.35f, -1.05f), dump + new Vector3(1.75f, 1.42f, 1.05f));
            // Where the teachers park along the east fence, eight bays in old white paint, two cars left in them.
            for (int i = 0; i <= 8; i++)
            {
                var p0 = at(0.97f, 0.08f + i * 0.035f); var p1 = p0 + Vector3.left * 5.2f;
                line("paint_faded", p0, p1, 0.1f);
            }
            Prop("car", at(0.92f, 0.115f) + Vector3.up * 0.03f, 270f, null, false);
            Prop("car", at(0.92f, 0.22f) + Vector3.up * 0.03f, 92f, null, false);
            // The blacktop has been patched for thirty years: darker squares where it was cut out and filled, and a crack
            // line that wanders across the court.
            for (int i = 0; i < 14; i++)
            {
                var c = at(0.08f + (float)mr.NextDouble() * 0.84f, 0.05f + (float)mr.NextDouble() * 0.9f);
                float sx = 0.8f + (float)mr.NextDouble() * 2.5f, sz = 0.6f + (float)mr.NextDouble() * 1.8f;
                mb.QuadFacing(mr.NextDouble() < 0.6 ? "asphalt" : "asphalt_patch", new Vector3(c.x - sx, y - 0.003f, c.z - sz), new Vector3(c.x + sx, y - 0.003f, c.z - sz),
                    new Vector3(c.x + sx, y - 0.003f, c.z + sz), new Vector3(c.x - sx, y - 0.003f, c.z + sz), Vector3.up);
            }
            var ck = at(0.3f, 0.1f);
            for (int i = 0; i < 30; i++)
            {
                var nx = ck + new Vector3(0.9f + (float)mr.NextDouble() * 0.6f, 0, 0.7f + (float)(mr.NextDouble() - 0.3) * 1.2f);
                line("tyre", ck, nx, 0.03f);
                ck = nx;
                if (ck.x > r.xMax - 2f || ck.z > r.yMax - 2f) break;
            }
            // Two lunch tables by the kitchen door, and leaves blown into the corners against the fence.
            foreach (float fx in new[] { 0.66f, 0.74f })
            {
                var t = at(fx, 0.93f); t.y = _curb - 0.03f;
                mb.Box("wood_grey", t + new Vector3(-1.0f, 0.72f, -0.4f), t + new Vector3(1.0f, 0.77f, 0.4f));
                mb.Box("wood_grey", t + new Vector3(-1.0f, 0.42f, -0.85f), t + new Vector3(1.0f, 0.46f, -0.6f));
                mb.Box("wood_grey", t + new Vector3(-1.0f, 0.42f, 0.6f), t + new Vector3(1.0f, 0.46f, 0.85f));
                mb.Box("metal_dark", t + new Vector3(-0.8f, 0, -0.05f), t + new Vector3(-0.72f, 0.72f, 0.05f));
                mb.Box("metal_dark", t + new Vector3(0.72f, 0, -0.05f), t + new Vector3(0.8f, 0.72f, 0.05f));
            }
            for (int i = 0; i < 900; i++)
            {
                double cr = mr.NextDouble();
                var corner = cr < 0.25 ? at(0, 0) : cr < 0.5 ? at(1, 0) : cr < 0.75 ? at(0, 1) : at(1, 1);
                float rr = Mathf.Pow((float)mr.NextDouble(), 2f) * 7f, aa = (float)mr.NextDouble() * Mathf.PI * 2f;
                var p = corner + new Vector3(Mathf.Cos(aa), 0, Mathf.Sin(aa)) * rr;
                if (!r.Contains(new Vector2(p.x, p.z))) continue;
                float sz = 0.05f + (float)mr.NextDouble() * 0.06f;
                var e = new Vector3(Mathf.Cos(aa * 3f), 0, Mathf.Sin(aa * 3f)) * sz; var f = new Vector3(-e.z, 0, e.x) * 0.7f;
                mb.QuadFacing(mr.NextDouble() < 0.35 ? "leaf_dark" : "leaf", p - e - f + Vector3.up * 0.004f, p - e + f + Vector3.up * 0.004f, p + e + f + Vector3.up * 0.004f, p + e - f + Vector3.up * 0.004f, Vector3.up);
            }
            // Weeds where the blacktop meets the fence, in clumps with long bare stretches between: grass gone to straw,
            // the same tuft cards as the yards (the single triangles read as little grey cones in fog).
            var wd = new System.Random(_l.Seed * 7 + 31);
            for (int k = 0; k < 14; k++)
            {
                double side = wd.NextDouble();
                float u = 0.05f + (float)wd.NextDouble() * 0.9f;
                Vector3 c = side < 0.25 ? at(u, 0.012f) : side < 0.5 ? at(u, 0.988f) : side < 0.75 ? at(0.012f, u) : at(0.988f, u);
                bool alongX = side < 0.5;
                int n = 4 + wd.Next(5);
                for (int i = 0; i < n; i++)
                {
                    var p = c + (alongX ? Vector3.right : Vector3.forward) * ((float)wd.NextDouble() * 2.6f - 1.3f);
                    p += (alongX ? Vector3.forward * (side < 0.25 ? 1f : -1f) : Vector3.right * (side < 0.75 ? 1f : -1f)) * (float)wd.NextDouble() * 0.35f;
                    p.y = _curb - 0.03f;
                    Tuft(mb, p, 0.3f + (float)wd.NextDouble() * 0.5f, 0.18f + (float)wd.NextDouble() * 0.2f, wd);
                }
            }
        }

        /// <summary>A chain-link fence round a rectangle: galvanised posts every three metres, a top rail, and mesh you can see through.</summary>
        void ChainLinkRect(Rect r, float height, Rect gap)
        {
            var c = new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };
            for (int e = 0; e < 4; e++)
            {
                Vector2 a = c[e], b = c[(e + 1) % 4];
                float len = (b - a).magnitude;
                var d = (b - a) / len;
                int n = Mathf.Max(1, Mathf.RoundToInt(len / 3f));
                for (int i = 0; i < n; i++)
                {
                    Vector2 p = a + d * (len * i / n), q = a + d * (len * (i + 1) / n);
                    var mid = (p + q) * 0.5f;
                    var P = new Vector3(p.x, _curb - 0.03f, p.y); var Q = new Vector3(q.x, _curb - 0.03f, q.y);
                    _lots.Beam("fence_steel", P, P + Vector3.up * (height + 0.05f), 0.06f);
                    if (gap.Contains(mid)) continue;
                    var up = Vector3.up * height;
                    var lift = Vector3.up * 0.05f;
                    _lots.Panel("chainlink_old", P + lift, Q + lift, Q + up, P + up, len / n / 0.6f, height / 0.6f);
                    _lots.Panel("chainlink_old", Q + lift, P + lift, P + up, Q + up, len / n / 0.6f, height / 0.6f);
                    _lots.Beam("fence_steel", P + up, Q + up, 0.04f);
                }
            }
        }

        void Salvage(Rect r)
        {
            SalvageWall(r);
            for (int i = 0; i < 18; i++)
            {
                var p = new Vector3(Mathf.Lerp(r.xMin + 5f, r.xMax - 5f, Rnd()), 0.05f, Mathf.Lerp(r.yMin + 5f, r.yMax - 5f, Rnd()));
                float yaw = Rnd() * 360f;
                Prop("car", p, yaw, null, false);
                if (_rng.NextDouble() < 0.4) Prop("car", p + Vector3.up * 1.42f, yaw + 8f, null, false);
            }
            for (int i = 0; i < 14; i++)
            {
                float fx = Hash01(i * 3.1f, r.xMin), fz = Hash01(r.yMin, i * 5.7f);
                Prop(i % 3 == 0 ? "oil_drum" : "tyre_stack", new Vector3(Mathf.Lerp(r.xMin + 3f, r.xMax - 3f, fx), 0.05f, Mathf.Lerp(r.yMin + 3f, r.yMax - 3f, fz)), fx * 360f, null, false);
            }
        }

        void Overpass(Rect r)
        {
            _sceneryMb.Box("concrete", new Vector3(r.xMin, 7f, r.yMin), new Vector3(r.xMax, 8f, r.yMax));
            _sceneryMb.Box("concrete", new Vector3(r.xMin, 8f, r.yMin), new Vector3(r.xMax, 8.9f, r.yMin + 0.3f));
            _sceneryMb.Box("concrete", new Vector3(r.xMin, 8f, r.yMax - 0.3f), new Vector3(r.xMax, 8.9f, r.yMax));
            for (float x = r.xMin + 10f; x < r.xMax - 2f; x += 28f)
            {
                var pier = Rect.MinMaxRect(x - 0.8f, r.yMin + 1.5f, x + 0.8f, r.yMax - 1.5f);
                if ((Hits(Grow(pier, 2f)) & (BCorridor | BTracks)) != 0) continue;
                _sceneryMb.Box("concrete", new Vector3(pier.xMin, 0, pier.yMin), new Vector3(pier.xMax, 7f, pier.yMax));
                var go = new GameObject("Pier");
                go.transform.SetParent(_blockers, false);
                go.transform.localPosition = new Vector3(pier.center.x, 3.5f + TownTerrain.Height(pier.center.x, pier.center.y), pier.center.y);
                go.AddComponent<BoxCollider>().size = new Vector3(pier.width, 7f, pier.height);
            }
            _sceneryMb.Box("concrete", new Vector3(r.xMax - 5f, 0, r.yMin), new Vector3(r.xMax, 7f, r.yMax));
        }

        void WaterTower(Rect r)
        {
            var at = new Vector3(r.center.x, _curb - 0.03f, r.center.y);
            // Built as the prop would be (the same throw of the dice), but on its own, in the far-landmark materials.
            var tower = new MeshBuilder();
            PropBuilder.Build(tower, "water_tower", _rng, null);
            tower.Suffix(TownPalette.Far);
            var tgo = tower.ToObject("WaterTower", _scenery, _pal, false);
            tgo.transform.localPosition = at + Vector3.up * TownTerrain.Height(at);
            tgo.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            FenceRect(r, 2.4f, "metal", null);
            var holder = new GameObject("WaterTowerSign");
            holder.transform.SetParent(_scenery, false);
            holder.transform.localPosition = at;
            holder.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            Sign(holder.transform, new SignLabel { Text = (_l.Name ?? "").ToUpperInvariant(), Position = new Vector3(0, 25.65f, 6.23f), Height = 1.5f, MaxWidth = 9.6f, Color = new Color(0.22f, 0.22f, 0.23f) });
        }

        void BackLot(AreaSpec a, Rect r)
        {
            var open = new List<Rect> { Rect.MinMaxRect(r.xMin - 0.5f, r.yMin, r.xMin + 0.5f, r.yMax) };
            // A gap wherever a back door's way to the alley crosses the fence (the Garrow flats' back door).
            var corners = new[] { new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax) };
            foreach (var seg in BackSegments())
                for (int e = 0; e < 4; e++)
                {
                    float t, s;
                    if (!Cross(corners[e], corners[(e + 1) % 4], seg[0], seg[1], out t, out s)) continue;
                    var at = Vector2.Lerp(corners[e], corners[(e + 1) % 4], t);
                    float g = BackPathWidth * 0.5f + 0.5f;
                    open.Add(Rect.MinMaxRect(at.x - g, at.y - g, at.x + g, at.y + g));
                }
            FenceRect(r, 1.8f, "fence", open);
            // The dead Corolla, on the far side of the lot from the flats' back door and its path.
            Prop("car", new Vector3(r.xMin + 3.6f, _curb, r.center.y + 1.5f), 20f, "car_beige", true);
            for (int i = 0; i < 3; i++) Prop("bin", new Vector3(r.xMax - 1f, _curb, r.yMin + 1.5f + i * 0.9f), 0f, null, true);
            Prop("dumpster", new Vector3(r.xMax - 1.3f, _curb, r.yMax - 1.8f), 270f, null, true);
            Prop("trash_bags", new Vector3(r.xMax - 2.8f, _curb, r.yMax - 1.0f), 30f, null, true);
            Anchor(a.Id, new Vector3(r.xMin + 4f, _curb, r.center.y - 1f), Quaternion.Euler(0, 90f, 0));
            _builtBy.Add("back_lot");
        }

        void CarPark(AreaSpec a, Rect r)
        {
            FenceRect(r, 1.8f, "fence", new List<Rect> { Rect.MinMaxRect(r.xMin, r.yMax - 0.5f, r.xMax, r.yMax + 0.5f), Rect.MinMaxRect(r.xMin, r.yMin - 0.5f, r.xMax, r.yMin + 0.5f) });
            // The back edge stays fenced: only the street side is open.
            FenceEdge(new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), 1.8f, "fence", null);
            for (int i = 0; i < 3; i++)
                if (i != 1 || _rng.NextDouble() < 0.5) Prop("car", new Vector3(r.xMin + 2.6f + i * 3.4f, _curb, r.yMin + 3.4f), 90f, null, true);
            Anchor(a.Anchor ?? a.Id, new Vector3(r.center.x, _curb, r.yMax - 2f), Quaternion.identity);
        }

        /// <summary>
        /// A steel footbridge out over the tracks, going nowhere, behind the fence (evaluations W and X: it read as a black
        /// slab): a thin plate deck on two bottom chords, lattice sides of flat bar with a handrail, steel columns, and an
        /// open stair of two stringers and treads with the sky between them.
        /// </summary>
        void Footbridge(Way w, Vector2 n, float u)
        {
            float f = w.Front, y = 6f;
            System.Func<float, float, float, Vector3> P = (du, v, yy) => { var q = w.P(u + du, n, v); return new Vector3(q.x, yy, q.y); };
            var mb = _sceneryMb;
            float v0 = f + 3f, v1 = f + 66f;
            OBox(mb, "metal", w.A, w.D, n, u - 1.2f, u + 1.2f, v0, v1, y, y + 0.08f);                  // the deck plate
            foreach (float du in new[] { -1.2f, 1.2f })
            {
                mb.Beam("metal_dark", P(du, v0, y), P(du, v1, y), 0.12f);                                      // bottom chord
                mb.Beam("metal_dark", P(du, v0, y + 1.2f), P(du, v1, y + 1.2f), 0.05f);                        // handrail
                bool up = true;
                for (float v = v0; v < v1 - 0.01f; v += 1.4f)
                {
                    float vn = Mathf.Min(v1, v + 1.4f);
                    mb.Beam("metal_dark", P(du, v, y), P(du, v, y + 1.2f), 0.025f);                            // posts
                    mb.Beam("metal_dark", P(du, v, up ? y : y + 1.2f), P(du, vn, up ? y + 1.2f : y), 0.02f);   // the lattice
                    up = !up;
                }
            }
            List<float[]> rails = null;
            foreach (var t in _l.Areas) if (t.Kind == "tracks" && t.Line != null) rails = t.Line;
            foreach (float v in new[] { f + 3.4f, f + 22f, f + 48f, f + 65.6f })
            {
                var c = w.P(u, n, v);
                if (DataStreets ? NearLine(c, rails, 3.6f) : (Hits(Grow(Span(w.P(u - 1.1f, n, v - 0.2f), w.P(u + 1.1f, n, v + 0.2f)), 2.5f)) & BTracks) != 0) continue;
                foreach (float du in new[] { -1.1f, 1.1f }) mb.Beam("metal_dark", P(du, v, 0), P(du, v, y), 0.14f);
                mb.Beam("metal_dark", P(-1.1f, v, y - 0.4f), P(1.1f, v, y - 0.4f), 0.1f);
            }
            // The stair: two stringers from the ground to the deck, treads between, a handrail on each side.
            float sx0 = 1.5f, sx1 = 1.5f + 12 * 0.6f;
            foreach (float dv in new[] { 0.2f, 2.0f })
            {
                mb.Beam("metal_dark", P(sx1, v0 + dv, 0.05f), P(sx0, v0 + dv, y), 0.07f);
                mb.Beam("metal_dark", P(sx1, v0 + dv, 1.05f), P(sx0, v0 + dv, y + 1.0f), 0.025f);
            }
            for (int i = 0; i < 12; i++)
            {
                float du = sx1 - i * 0.6f, yy = (i + 1) * y / 13f;
                mb.Beam("metal", P(du, v0 + 0.2f, yy), P(du, v0 + 2.0f, yy), 0.06f);
            }
        }
    }
}
