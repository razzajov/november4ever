using System.Collections.Generic;
using UnityEngine;
using Unity.AI.Navigation;

namespace NovemberForever.Town
{
    /// <summary>
    /// The bus, and the places that are not on the map. Birchwood House stands 3.8 km out Corbin Road, so it
    /// is built far off in the fog on its own patch of ground, and the inside of the bus is a room of its own.
    /// Nobody can walk to either: the game moves people there. Their anchors start with the pocket's id.
    /// </summary>
    public sealed partial class TownGenerator
    {
        void Pockets()
        {
            if (_l.Pockets.Count == 0) return;
            if (_measure) { foreach (var q in _l.Pockets) { if (q.Kind == "care_home") TownTerrain.AddPad(new Rect(q.X - 80f, q.Z - 20f, 160f, 80f), 0f); else if (q.Kind == "bus_room") TownTerrain.AddPad(new Rect(q.X - 10f, q.Z - 6f, 20f, 12f), 0f); } return; }
            var walk = Container("Pockets", false);
            var solid = Container("PocketScenery", true);
            foreach (var p in _l.Pockets)
            {
                if (string.IsNullOrEmpty(p.Id)) continue;
                if (p.Kind == "care_home") CareHomePocket(p, walk, solid);
                else if (p.Kind == "bus_room") BusRoomPocket(p, walk, solid);
                else Debug.LogWarning("Town: unknown pocket kind '" + p.Kind + "'.");
            }
        }

        void Wall(Transform parent, Vector3 centre, Vector3 size)
        {
            var go = new GameObject("PocketWall");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = centre;
            go.AddComponent<BoxCollider>().size = size;
        }

        /// <summary>A stretch of Corbin Road, the home behind its lawn, a few cars. Origin: the road's centre line opposite the door.</summary>
        void CareHomePocket(PocketSpec p, Transform walkParent, Transform solidParent)
        {
            float ox = p.X, oz = p.Z, c = _curb;
            const float half = 46f, roadH = 4f, walkW = 3f, front = 17f, width = 30f, depth = 14f;
            var walk = new MeshBuilder();
            var rest = new MeshBuilder();
            System.Func<float, float, float, Vector3> at = (x, y, z) => new Vector3(ox + x, y, oz + z);

            // What can be walked on: the road, the sidewalk, the path and lawn, the car park.
            walk.Box("asphalt", at(-half, -1.6f, -roadH), at(half, 0, roadH));
            walk.Box("concrete", at(-half, -1.6f, roadH), at(half, c, roadH + walkW));
            float z0 = roadH + walkW, back = front + depth;
            walk.Box("ground", at(-half, -1.6f, z0), at(-width * 0.5f, c, back + 8f));
            walk.Box("ground", at(width * 0.5f, -1.6f, z0), at(half, c, back + 8f));
            walk.Box("ground", at(-width * 0.5f, -1.6f, z0), at(width * 0.5f, c, front));
            walk.Box("ground", at(-width * 0.5f, -1.6f, back), at(width * 0.5f, c, back + 8f));
            walk.Box("concrete", at(-1.3f, c, z0), at(1.3f, c + 0.02f, front));
            walk.Box("asphalt_patch", at(19f, c, z0 + 1f), at(40f, c + 0.02f, front + 1f));
            walk.ToObject("Pocket_" + p.Id + "_Ground", walkParent, _pal, true);

            // What cannot: the ground running off into the fog, the road going on both ways, the far verge.
            rest.Box("ground", at(-260f, -1.7f, -120f), at(260f, c, -roadH));
            rest.Box("ground", at(-260f, -1.7f, back + 8f), at(260f, c, 160f));
            rest.Box("ground", at(-260f, -1.7f, roadH), at(-half, c, back + 8f));
            rest.Box("ground", at(half, -1.7f, roadH), at(260f, c, back + 8f));
            rest.Box("asphalt", at(-260f, -1.6f, -roadH), at(-half, 0, roadH));
            rest.Box("asphalt", at(half, -1.6f, -roadH), at(260f, 0, roadH));
            for (float x = -250f; x < 250f; x += 9f) rest.Quad("road_line", at(x, 0.012f, -0.06f), at(x, 0.012f, 0.06f), at(x + 3f, 0.012f, 0.06f), at(x + 3f, 0.012f, -0.06f));
            rest.Box("fence", at(-half, c - 0.03f, back + 8f), at(half, c + 1.6f, back + 8.08f));
            rest.Box("fence", at(-half - 0.08f, c - 0.03f, z0 + 6f), at(-half, c + 1.6f, back + 8f));
            rest.Box("fence", at(half, c - 0.03f, z0 + 6f), at(half + 0.08f, c + 1.6f, back + 8f));
            rest.ToObject("Pocket_" + p.Id + "_Scenery", solidParent, _pal, true);
            Wall(solidParent, at(0, 2f, -roadH - 0.3f), new Vector3(half * 2f + 2f, 6f, 0.5f));
            Wall(solidParent, at(0, 2f, back + 8.3f), new Vector3(half * 2f + 2f, 6f, 0.5f));
            Wall(solidParent, at(-half - 0.3f, 2f, 20f), new Vector3(0.5f, 6f, 60f));
            Wall(solidParent, at(half + 0.3f, 2f, 20f), new Vector3(0.5f, 6f, 60f));

            var plan = new BuildingPlan
            {
                Id = p.Id, Width = width, Depth = depth, Height = 4.2f, Style = "civic", Wall = "brick_tan", Enterable = true,
                Interior = "care_home", Curb = c, Sign = string.IsNullOrEmpty(p.Sign) ? "BIRCHWOOD HOUSE" : p.Sign, SignMat = "sign_white",
            };
            plan.Doors.Add(0);
            plan.DoorAnchors.Add(p.Id + "_door");
            Building(plan, at(0, c, front), Quaternion.LookRotation(Vector3.back), true);

            // The stop, somewhere to sit, cars belonging to the staff, bare trees on the lawn.
            Prop("bus_shelter", at(-9f, c, roadH + 1.05f), 180f, null, true); // open side to the road
            Prop("sign_post", at(-5.5f, c, roadH + 0.5f), 180f, null, true);
            Prop("bench", at(3.2f, c, front - 0.5f), 180f, null, true);
            Prop("bin", at(4.6f, c, front - 0.5f), 0f, null, true);
            Prop("mailbox", at(2.4f, c, roadH + 0.6f), 180f, null, true);
            Prop("car", at(23f, c + 0.02f, front - 3.5f), 90f, null, true);
            Prop("car", at(26.5f, c + 0.02f, front - 3.5f), 90f, null, true);
            Prop("car", at(34f, c + 0.02f, front - 3.2f), 86f, null, true);
            Prop("ac_unit", at(width * 0.5f + 1.2f, c, front + 4f), 90f, null, true);
            Prop("dumpster", at(width * 0.5f + 2.2f, c, back - 2f), 90f, null, true);
            for (float x = -width * 0.5f + 2f; x < width * 0.5f; x += 4.2f)
                if (Mathf.Abs(x) > 3f) Prop("shrub", at(x, c, front - 0.7f), 0f, null, true);
            foreach (var t in new[] { new Vector2(-34f, 13f), new Vector2(-24f, 24f), new Vector2(-38f, 33f), new Vector2(-12f, 11f), new Vector2(13f, 11.5f), new Vector2(42f, 28f), new Vector2(-20f, 36f), new Vector2(26f, 35f) })
                Prop("tree", at(t.x, c, t.y), Hash01(t.x, t.y) * 360f, null, true);
            for (float x = -240f; x < 240f; x += 21f)
            {
                if (Mathf.Abs(x) < half + 4f) { Prop("pole", at(x, c, -roadH - 1.4f), 0f, null, false); continue; }
                Prop("tree", at(x + Hash01(x, 3f) * 8f, c - 0.06f, 9f + Hash01(x, 1f) * 30f), Hash01(x, 2f) * 360f, null, false);
                Prop("pole", at(x, c - 0.06f, -roadH - 1.4f), 0f, null, false);
            }
            Anchor(p.Id + "_stop", at(-6.5f, c, roadH + 1.8f), Quaternion.Euler(0, 180f, 0));
            Anchor(p.Id + "_bench", at(3.2f, c, front - 1.3f), Quaternion.Euler(0, 180f, 0));
            Anchor(p.Id + "_car_park", at(29f, c, front - 6.5f), Quaternion.identity);
            Anchor(p.Id + "_bus", at(-9f, 0, roadH - 1.5f), Quaternion.Euler(0, 90f, 0));
        }

        /// <summary>The inside of the county bus: an aisle, eight rows, the driver's seat. Its front is toward +X.</summary>
        void BusRoomPocket(PocketSpec p, Transform walkParent, Transform solidParent)
        {
            float c = _curb;
            const float len = 5.2f, hw = 1.3f, top = 2.45f;
            var origin = new Vector3(p.X, c, p.Z);
            var floor = new MeshBuilder();
            floor.Box("bus_floor", new Vector3(-len, -0.3f, -hw), new Vector3(len, 0, hw));
            var floorGo = floor.ToObject("Pocket_" + p.Id + "_Floor", walkParent, _pal, true);
            floorGo.transform.localPosition = origin;

            var mb = new MeshBuilder();
            foreach (float s in new[] { -1f, 1f })
            {
                float z = s * hw, zo = s * (hw + 0.1f);
                mb.Box("bus_wall", new Vector3(-len, 0, Mathf.Min(z, zo)), new Vector3(len, 0.95f, Mathf.Max(z, zo)));
                mb.Box("bus_window", new Vector3(-len, 0.95f, Mathf.Min(z, zo)), new Vector3(len, 1.9f, Mathf.Max(z, zo)));
                mb.Box("bus_wall", new Vector3(-len, 1.9f, Mathf.Min(z, zo)), new Vector3(len, top, Mathf.Max(z, zo)));
                for (float x = -len + 0.6f; x < len; x += 1.45f) mb.Box("trim_dark", new Vector3(x - 0.04f, 0.95f, z - s * 0.02f), new Vector3(x + 0.04f, 1.85f, z - s * 0.03f));
                // Grab rail under the roof.
                mb.Box("steel", new Vector3(-len + 0.8f, 2.36f, s * 0.42f - 0.015f), new Vector3(len - 2.2f, 2.39f, s * 0.42f + 0.015f));
            }
            mb.Box("bus_wall", new Vector3(-len - 0.1f, 0, -hw), new Vector3(-len, 0.95f, hw));
            mb.Box("bus_window", new Vector3(-len - 0.1f, 0.95f, -hw), new Vector3(-len, 1.85f, hw));
            mb.Box("bus_wall", new Vector3(-len - 0.1f, 1.85f, -hw), new Vector3(-len, top, hw));
            mb.Box("bus_wall", new Vector3(len, 0, -hw), new Vector3(len + 0.1f, 0.85f, hw));
            mb.Box("bus_window", new Vector3(len, 0.85f, -hw), new Vector3(len + 0.1f, 1.95f, hw));
            mb.Box("bus_wall", new Vector3(len, 1.95f, -hw), new Vector3(len + 0.1f, top, hw));
            mb.Box("ceiling", new Vector3(-len, top, -hw), new Vector3(len, top + 0.1f, hw));
            for (float x = -len + 1.2f; x < len - 1f; x += 2.6f) mb.Box("light", new Vector3(x - 0.5f, top - 0.04f, -0.1f), new Vector3(x + 0.5f, top, 0.1f));
            // The doors, on the kerb side by the driver, and the driver's place.
            mb.Box("trim_dark", new Vector3(len - 2.0f, 0, -hw + 0.01f), new Vector3(len - 0.9f, 1.95f, -hw + 0.04f));
            mb.Box("bus_window", new Vector3(len - 1.9f, 0.3f, -hw + 0.04f), new Vector3(len - 1.0f, 1.85f, -hw + 0.05f));
            mb.Box("plain_dark", new Vector3(len - 0.55f, 0, 0.1f), new Vector3(len, 0.95f, hw));
            mb.Prism("trim_dark", new Vector3(len - 0.75f, 0.95f, 0.72f), 0.2f, 0.04f, 10);
            mb.Box("plain_dark", new Vector3(len - 2.0f, 0, 0.15f), new Vector3(len - 1.94f, 1.2f, hw));
            mb.Box("steel", new Vector3(len - 2.0f, 0, 0.12f), new Vector3(len - 1.94f, top, 0.18f));
            var shell = mb.ToObject("Pocket_" + p.Id, solidParent, _pal, true);
            shell.transform.localPosition = origin;

            Prop("bus_seat", origin + new Vector3(len - 1.3f, 0, 0.75f), 90f, null, false);
            int n = 0;
            for (float x = -len + 0.6f; x < len - 2.6f; x += 0.95f)
            {
                foreach (float s in new[] { 1f, -1f })
                {
                    if (s < 0 && x > len - 3.3f) continue;          // the doors
                    Prop("bus_seat", origin + new Vector3(x, 0, s * 0.85f), 90f, null, false);
                    n++;
                    Anchor(p.Id + "_seat_" + n, origin + new Vector3(x + 0.1f, 0, s * 0.72f), Quaternion.Euler(0, 90f, 0));
                }
            }
            Anchor(p.Id, origin + new Vector3(0.5f, 0, 0), Quaternion.Euler(0, 90f, 0));
            Anchor(p.Id + "_door", origin + new Vector3(len - 1.45f, 0, -0.55f), Quaternion.Euler(0, 0, 0));
            Anchor(p.Id + "_driver", origin + new Vector3(len - 1.3f, 0, 0.72f), Quaternion.Euler(0, 90f, 0));
            Anchor(p.Id + "_fare_box", origin + new Vector3(len - 2.3f, 0, 0), Quaternion.Euler(0, 90f, 0));
        }

        // ---- The bus on the street ----

        void Bus()
        {
            var b = _l.Bus;
            if (b == null || b.Route.Count < 3) return;
            int n = b.Route.Count;
            var centre = new Vector2[n];
            for (int i = 0; i < n; i++) centre[i] = new Vector2(b.Route[i][0], b.Route[i][1]);
            var path = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                Vector2 din = (centre[i] - centre[(i + n - 1) % n]).normalized, dout = (centre[(i + 1) % n] - centre[i]).normalized;
                Vector2 rin = new Vector2(din.y, -din.x), rout = new Vector2(dout.y, -dout.x);
                Vector2 off = Vector2.Dot(din, dout) > 0.9f ? rout * b.Lane : (rin + rout) * b.Lane;
                path[i] = _root.TransformPoint(new Vector3(centre[i].x + off.x, TownTerrain.Height(centre[i].x + off.x, centre[i].y + off.y), centre[i].y + off.y));
            }
            var cum = new float[n + 1];
            for (int i = 0; i < n; i++) cum[i + 1] = cum[i] + Vector3.Distance(path[i], path[(i + 1) % n]);

            var stopAt = new List<float>();
            var stopIds = new List<string>();
            foreach (string id in b.Stops)
            {
                var t = _anchors.Find(id);
                if (t == null) { Debug.LogWarning("Town: the bus stops at '" + id + "', which is not a place."); continue; }
                float best = float.MaxValue, bestAt = 0;
                for (int i = 0; i < n; i++)
                {
                    Vector3 a = path[i], d = path[(i + 1) % n] - a;
                    float len = d.magnitude;
                    if (len < 0.01f) continue;
                    float u = Mathf.Clamp(Vector3.Dot(t.position - a, d / len), 8f, Mathf.Max(8f, len - 8f));
                    float gap = (a + d / len * u - t.position).sqrMagnitude;
                    if (gap < best) { best = gap; bestAt = cum[i] + u; }
                }
                // The middle of the bus stops a little past the shelter, so its front door is at it.
                stopAt.Add(Mathf.Repeat(bestAt - 3.5f, cum[n]));
                stopIds.Add(id);
            }
            // In the order the loop reaches them, starting from the first one listed.
            if (stopAt.Count > 1)
            {
                float first = stopAt[0];
                var order = new List<int>();
                for (int i = 0; i < stopAt.Count; i++) order.Add(i);
                order.Sort((x, y) => Mathf.Repeat(stopAt[x] - first, cum[n]).CompareTo(Mathf.Repeat(stopAt[y] - first, cum[n])));
                var sa = new List<float>(); var si = new List<string>();
                foreach (int i in order) { sa.Add(stopAt[i]); si.Add(stopIds[i]); }
                stopAt = sa; stopIds = si;
            }

            var holder = new GameObject("Moving");
            holder.transform.SetParent(_root, false);
            holder.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            var go = new GameObject("Bus");
            go.transform.SetParent(holder.transform, false);
            var prefab = _kit != null ? _kit.Piece("bus") : null;
            GameObject body;
            if (prefab != null)
            {
                body = Object.Instantiate(prefab, go.transform);
                foreach (var col in body.GetComponentsInChildren<Collider>()) { if (Application.isPlaying) Object.Destroy(col); else Object.DestroyImmediate(col); }
            }
            else
            {
                var mb = new MeshBuilder();
                PropBuilder.Build(mb, "bus", new System.Random(1), null);
                body = mb.ToObject("Body", go.transform, _pal, false);
            }
            body.name = "Body";
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.Euler(0, -90f, 0);       // the model's length runs along X, its front toward +X
            var box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0, 1.6f, 0);
            box.size = new Vector3(2.5f, 3.0f, 10.8f);
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            var bus = go.AddComponent<TownBus>();
            bus.Path = path;
            bus.StopAt = stopAt.ToArray();
            bus.StopIds = stopIds.ToArray();
            bus.Speed = b.Speed;
            bus.StopSeconds = b.StopSeconds;
            bus.Begin();
        }
    }
}
