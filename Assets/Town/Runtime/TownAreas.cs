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
                if (a.Walkable) r = Snap(r, a.Kind == "park" ? 30f : 12f);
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
                Rect r;
                if (!_areaRects.TryGetValue(a.Id, out r)) continue;
                switch (a.Kind)
                {
                    case "park": Park(a, r); break;
                    case "cemetery": Cemetery(a, r); break;
                    case "rail_yard": RailYard(r); break;
                    case "tracks": Track(r.center.x - 3.5f, r.yMin, r.yMax); Track(r.center.x + 3.5f, r.yMin, r.yMax); break;
                    case "industrial": Mill(r); break;
                    case "overpass": Overpass(r); break;
                    case "landmark": WaterTower(r); break;
                    case "lot": BackLot(a, r); break;
                    case "car_park": CarPark(a, r); break;
                    case "apron": Anchor(a.Anchor, new Vector3(r.center.x, _curb, r.center.y), Quaternion.Euler(0, 90f, 0)); break;
                    case "yard":
                        if (a.Id != null && a.Id.Contains("school"))
                        {
                            FenceRect(r, 2.4f, "metal", null);
                            Prop("hoop", new Vector3(r.center.x, _curb - 0.03f, r.yMax - 1f), 180f, null, false);
                        }
                        else Salvage(r);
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
            FenceRect(r, 1.1f, "metal_dark", new List<Rect> { Around(gx, r.yMin, 2.2f), Around(gx, r.yMax, 2.2f), Around(r.xMin, gz, 2.2f), Around(r.xMax, gz, 2.2f) });

            var court = Rect.MinMaxRect(o.xMin + 4f, o.yMin + 5f, o.xMin + 19f, Mathf.Min(o.yMin + 33f, gz - 4f));
            AddZone(court, Yard);
            Prop("hoop", new Vector3(court.center.x, _curb, court.yMin + 0.6f), 0f, null, true);
            Prop("hoop", new Vector3(court.center.x, _curb, court.yMax - 0.6f), 180f, null, true);
            var band = new Vector3(gx + 26f, _curb, gz + 16f);
            var memorial = new Vector3(gx + 5.5f, _curb, r.yMin + 6f);
            var fountain = new Vector3(gx - 7f, _curb, gz + 7f);
            Prop("bandstand", band, 0f, null, true);
            Prop("memorial", memorial, 180f, null, true);
            Prop("fountain", fountain, 0f, null, true);
            Prop("bench", new Vector3(gx + 2.2f, _curb, r.yMin + 22f), 270f, null, true);
            Prop("bench", new Vector3(gx - 2.2f, _curb, r.yMin + 34f), 90f, null, true);
            Prop("bench", new Vector3(gx + 2.2f, _curb, gz + 22f), 270f, null, true);
            Prop("bench", new Vector3(gx - 2.2f, _curb, gz + 30f), 90f, null, true);
            Prop("bench", new Vector3(gx - 40f, _curb, gz + 2.2f), 180f, null, true);
            Prop("bench", new Vector3(gx + 45f, _curb, gz + 2.2f), 180f, null, true);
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

        void Cemetery(AreaSpec a, Rect r)
        {
            float gx = a.Gates.Count > 0 ? a.Gates[0][0] : r.center.x, mz = r.center.y;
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
            Prop("memorial", new Vector3(gx + 40f, _curb, mz + 5.5f), 180f, null, true);
            Anchor(a.Id, new Vector3(gx, _curb, r.yMin + 2.5f), Quaternion.identity);
            Anchor(a.Id + "_memorial", new Vector3(gx + 40f, _curb, mz), Quaternion.identity);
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

        void Mill(Rect r)
        {
            FenceRect(r, 2.4f, "metal", null);
            var hall = Rect.MinMaxRect(r.xMin + 4f, r.yMin + 10f, r.xMax - 14f, r.yMin + 100f);
            Solid("brick_red", hall, 14f);
            for (float z = hall.yMin + 4f; z + 5f < hall.yMax; z += 9f)
                _sceneryMb.Box("glass_blind", new Vector3(hall.xMax, 7.5f, z), new Vector3(hall.xMax + 0.06f, 11.5f, z + 5f));
            Solid("brick_brown", Rect.MinMaxRect(r.xMin + 8f, r.yMax - 42f, r.xMax - 10f, r.yMax - 8f), 9f);
            _sceneryMb.Prism("brick_red", new Vector3(r.xMax - 9f, 0, r.yMin + 109f), 3.2f, 45f, 10, 2.0f);
        }

        void Salvage(Rect r)
        {
            FenceRect(r, 2.4f, "fence", null);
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
            Prop("water_tower", at, 180f, null, false);
            FenceRect(r, 2.4f, "metal", null);
            var holder = new GameObject("WaterTowerSign");
            holder.transform.SetParent(_scenery, false);
            holder.transform.localPosition = at;
            holder.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            Sign(holder.transform, new SignLabel { Text = (_l.Name ?? "").ToUpperInvariant(), Position = new Vector3(0, 25.65f, 6.23f), Height = 1.5f, MaxWidth = 9.6f, Color = new Color(0.22f, 0.22f, 0.23f) });
        }

        void BackLot(AreaSpec a, Rect r)
        {
            FenceRect(r, 1.8f, "fence", new List<Rect> { Rect.MinMaxRect(r.xMin - 0.5f, r.yMin, r.xMin + 0.5f, r.yMax) });
            Prop("car", new Vector3(r.center.x + 3f, _curb, r.center.y + 1.5f), 20f, "car_beige", true);
            for (int i = 0; i < 3; i++) Prop("bin", new Vector3(r.xMax - 1f, _curb, r.yMin + 1.5f + i * 0.9f), 0f, null, true);
            Prop("dumpster", new Vector3(r.xMax - 1.3f, _curb, r.yMax - 1.8f), 270f, null, true);
            Prop("trash_bags", new Vector3(r.xMax - 2.8f, _curb, r.yMax - 1.0f), 30f, null, true);
            Anchor(a.Id, new Vector3(r.xMin + 4f, _curb, r.center.y - 1f), Quaternion.Euler(0, 90f, 0));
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

        /// <summary>A steel footbridge out over the tracks. It goes nowhere, and it stays behind the fence.</summary>
        void Footbridge(Way w, Vector2 n, float u)
        {
            float f = w.Front, y = 6f;
            Vector2 a = w.P(u - 1.2f, n, f + 3f), b = w.P(u + 1.2f, n, f + 66f);
            var deck = Span(a, b);
            _sceneryMb.Box("metal", new Vector3(deck.xMin, y, deck.yMin), new Vector3(deck.xMax, y + 0.25f, deck.yMax));
            foreach (float du in new[] { -1.2f, 1.2f })
            {
                var rail = Span(w.P(u + du - 0.04f, n, f + 3f), w.P(u + du + 0.04f, n, f + 66f));
                _sceneryMb.Box("metal_dark", new Vector3(rail.xMin, y + 0.25f, rail.yMin), new Vector3(rail.xMax, y + 1.35f, rail.yMax));
            }
            foreach (float v in new[] { f + 3.4f, f + 22f, f + 48f, f + 65.6f })
            {
                var leg = Span(w.P(u - 1.1f, n, v - 0.2f), w.P(u + 1.1f, n, v + 0.2f));
                if ((Hits(Grow(leg, 2.5f)) & BTracks) != 0) continue;
                _sceneryMb.Box("metal_dark", new Vector3(leg.xMin, 0, leg.yMin), new Vector3(leg.xMax, y, leg.yMax));
            }
            for (int i = 0; i < 12; i++)
            {
                var step = Span(w.P(u + 1.2f + i * 0.6f, n, f + 3f), w.P(u + 1.8f + i * 0.6f, n, f + 5.2f));
                _sceneryMb.Box("metal", new Vector3(step.xMin, 0, step.yMin), new Vector3(step.xMax, y - i * 0.5f, step.yMax));
            }
        }
    }
}
