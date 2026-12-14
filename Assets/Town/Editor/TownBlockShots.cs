using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Pictures of the whole town, one eye-level view per block plus three air views, with cameras placed by rule so
    /// nobody picks a flattering angle; and the town's triangles counted block by block.
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownBlockShots.Shoot -townShotsOut Logs/town_shots
    /// Only the blocks in the lots file are shot; the pilot block also keeps its own 33 cameras in TownPilotShots.
    ///
    /// The rule for a block: walk each street's centre line as the layout draws it (StreetSpec.Line, bends and all) and
    /// find where the far edge of its sidewalk runs along the block's rect; take the street with the longest such run.
    /// Stand in the middle of that sidewalk at the middle of the run, 1.7 m up, and look along the street as it runs there,
    /// toward the end of the run farther from the middle of the town, at a point 30 m on and 2.5 m in toward the block,
    /// 2.2 m up, so the fronts are in view. Then, if a prop stands within 3.5 m in the lower two
    /// thirds of the picture (a parked car, a pole, a mailbox, a tree; buildings, fences and ground do not count), step back
    /// along the street 3 m at a time, up to five times, and if that does not clear it, lift the eye to 3 m and try again.
    /// Before that, the camera and its aim slide together along the street, 3 m at a time up to 15 m either way, until no
    /// parked car or van stands within 6 m of the eye in the picture.
    /// A block with no street or alley on any side is not shot. FixedCameras overrides the rule for named blocks.
    ///
    /// Each block also gets one alley view: the longest alley run inside its rect, standing in the alley's middle 4 m in
    /// from the end nearer the middle of the town, 1.7 m up, looking along it to the far end, cleared the same way.
    /// </summary>
    public static class TownBlockShots
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";
        const float SidewalkOut = 2f, Eye = 1.7f;
        static TownShotPeople _people;

        public static void Shoot()
        {
            int code = 1;
            var report = new StringBuilder();
            try
            {
                string outDir = TownBatch.Arg("-townShotsOut") ?? "Logs/town_shots";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                var clock = System.Diagnostics.Stopwatch.StartNew();
                root.Build(root.LoadLayout());
                clock.Stop();
                var blocks = root.Layout.Lots.Blocks;
                report.AppendLine("Town shots: built in " + clock.ElapsedMilliseconds + " ms, NavMesh " + TownGenerator.LastNavMeshMs + " ms, blocks " + blocks.Count);

                CountTriangles(root, blocks, report);

                // The town at an hour of a weekday, with its people where their days put them (evaluation P: nobody in any
                // shot). The hour can be given with -townHour 16.5.
                float hour = 16.5f;
                float.TryParse(TownBatch.Arg("-townHour") ?? "16.5", System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out hour);
                report.AppendLine(string.Format("Game hour: {0:00}:{1:00} on a weekday in November (the locals' schedules in Data/locals)", Mathf.FloorToInt(hour), Mathf.RoundToInt((hour % 1f) * 60f)));
                var people = TownShotPeople.Place(root, hour, report);
                _people = people;
                report.AppendLine(string.Format("Vehicles set down on their four wheels (SettleVehicles): {0}, of them {1} raised out of the ground they had sunk into", TownGenerator.LastSettled, TownGenerator.LastSettledLift) + ", " + TownGenerator.LastSettledDropped + " left out where the data had them parked across a bank steeper than 20 degrees");

                var cam = new GameObject("TownCamera") { hideFlags = HideFlags.DontSave }.AddComponent<Camera>();
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 1500f;
                cam.fieldOfView = 50f;

                // The middle of the town: the middle of all the block rects.
                float minX = blocks.Min(b => b.Rect[0]), minZ = blocks.Min(b => b.Rect[1]), maxX = blocks.Max(b => b.Rect[2]), maxZ = blocks.Max(b => b.Rect[3]);
                var mid = new Vector2((minX + maxX) * 0.5f, (minZ + maxZ) * 0.5f);
                report.AppendLine($"Town extent x {minX}..{maxX}, z {minZ}..{maxZ}; middle ({mid.x:0.0}, {mid.y:0.0})");

                // Air views from the heights of the pilot's 01 to 03, pulled back to take in the whole town, fog off.
                bool fog = RenderSettings.fog;
                RenderSettings.fog = false;
                var centre = new Vector3(mid.x, 2f, mid.y);
                float reach = Mathf.Max(maxX - minX, maxZ - minZ) * 0.62f;
                TownBatch.Capture(cam, 640, 360, Path.Combine(outDir, "warmup.png"));
                // The off-map pockets (Birchwood at x 900) stand on their own flat ground well past the town's terrain;
                // from the air they read as a slab floating over the hills. The whole town lies within 700 m of these cameras.
                cam.farClipPlane = 850f;
                // The heights are above the ground under the camera: north of the town the hills stand higher than 34 m.
                Shot(cam, new Vector3(mid.x - reach, 46f, mid.y - reach), centre, outDir, "town_air_from_south_west", true, report);
                Shot(cam, new Vector3(mid.x + reach, 40f, mid.y - reach), centre, outDir, "town_air_from_south_east", true, report);
                // From the north the camera stands over the woods that now climb behind Ridge: high enough to see over them.
                Shot(cam, new Vector3(mid.x, 70f, maxZ + reach * 0.4f), centre, outDir, "town_air_from_north", true, report);
                RenderSettings.fog = fog;
                cam.farClipPlane = 1500f;

                var streets = root.Layout.Streets;
                var alleys = root.Layout.Lots.Alleys;
                var others = OtherRenderers(root);
                var cars = new List<Transform>();
                foreach (var tr in root.GetComponentsInChildren<Transform>()) if (tr.name == "car") cars.Add(tr);
                foreach (var b in blocks)
                {
                    Vector3 from, at;
                    Vector2 along;
                    string on;
                    Vector3 fixedFrom, fixedAt;
                    if (FixedCameras.TryGetValue(b.Id, out var fixedCam))
                    {
                        // A block whose rule view says nothing (flats_w2: the long blank flank of the flats) gets its camera by hand.
                        fixedFrom = fixedCam.from; fixedAt = fixedCam.at; on = fixedCam.on;
                        from = fixedFrom; at = fixedAt;
                        var d = new Vector2(at.x - from.x, at.z - from.z).normalized; along = d;
                    }
                    else
                    {
                        Vector2 stand, outward, far;
                        if (!PickFront(b, streets, alleys, mid, out stand, out along, out outward, out far, out on))
                        {
                            report.AppendLine($"town_{b.Id}: no street or alley along any side; not shot");
                            continue;
                        }
                        // 30 m along the street from where the camera stands, 2.5 m in toward the block so the fronts are in view.
                        var aim = stand + along * 30f - outward * 2.5f;
                        at = new Vector3(aim.x, 2.2f, aim.y);
                        from = new Vector3(stand.x, Eye, stand.y);
                    }
                    string slid = FixedCameras.ContainsKey(b.Id) ? "" : SlideClearOfCars(cam, cars, ref from, ref at, along);
                    string moved = Clear(cam, others, cars, ref from, at, along);
                    report.AppendLine($"town_{b.Id}: on {on}" + slid + moved);
                    Shot(cam, from, at, outDir, "town_" + b.Id, true, report);
                    if (b.Id == "flats_w2")
                    {
                        // From Furnace Street at eye height the schoolyard's south fence fills the picture, so a second view over it.
                        var over = new Vector3(-52f, 5f, -331f);
                        Shot(cam, over, new Vector3(-52f, 0.5f, -290f), outDir, "town_flats_w2_over_the_fence", true, report);
                    }
                }

                // One view down each block's alley, like the pilot's 10 to 17: the longest alley run inside the block, standing
                // in its middle 4 m in from the end nearer the middle of the town, looking along it to the far end.
                foreach (var b in blocks)
                {
                    float x0 = b.Rect[0], z0 = b.Rect[1], x1 = b.Rect[2], z1 = b.Rect[3];
                    Vector2 bestA = Vector2.zero, bestB = Vector2.zero; float bestLen = 0f; string bestId = null;
                    foreach (var al in alleys)
                        for (int i = 1; i < al.Points.Count; i++)
                        {
                            var p = new Vector2(al.Points[i - 1][0], al.Points[i - 1][1]);
                            var q = new Vector2(al.Points[i][0], al.Points[i][1]);
                            // Clip the run to the block's rect.
                            Vector2 c0, c1;
                            if (!Clip(p, q, x0, z0, x1, z1, out c0, out c1)) continue;
                            float len = (c1 - c0).magnitude;
                            if (len > bestLen) { bestLen = len; bestA = c0; bestB = c1; bestId = al.Id; }
                        }
                    if (bestId == null || bestLen < 12f) { report.AppendLine($"alley_{b.Id}: no alley inside the block; not shot"); continue; }
                    var near = (bestA - mid).sqrMagnitude <= (bestB - mid).sqrMagnitude ? bestA : bestB;
                    var farEnd = near == bestA ? bestB : bestA;
                    var dir = (farEnd - near).normalized;
                    var stand = near + dir * (AlleyStandIn.TryGetValue(b.Id, out var standIn) ? standIn : 4f);
                    var from = new Vector3(stand.x, Eye, stand.y);
                    var at = new Vector3(farEnd.x, 1.9f, farEnd.y);
                    string moved = Clear(cam, others, cars, ref from, at, dir);      // steps back toward the alley mouth
                    report.AppendLine($"alley_{b.Id}: down {bestId}" + moved);
                    Shot(cam, from, at, outDir, "alley_" + b.Id, true, report);
                }

                // The outer town at eye level, placed by hand from the layout's lines (street points, the church door, the bypass).
                foreach (var v in OuterViews)
                {
                    var from = v.from; var at = v.at;
                    var dir = new Vector2(at.x - from.x, at.z - from.z).normalized;
                    string moved = Clear(cam, others, cars, ref from, at, dir);
                    report.AppendLine($"{v.name}: {v.what}" + moved);
                    Shot(cam, from, at, outDir, v.name, true, report);
                }

                // Close views of what the district pass changed: two of a street of the 1920s hipped foursquares east of
                // Court (east_2, flats_e1), and two of the farm wire fence along the Kraus fields.
                foreach (var blockId in new[] { "east_2", "flats_e1" })
                {
                    var hip = root.Layout.Lots.Lots.Where(l => l.Buildings.Count > 0 && (l.Buildings[0].Feature ?? "").Contains("roof=hip")
                        && blocks.Any(bb => bb.Id == blockId && l.Buildings[0].X >= bb.Rect[0] && l.Buildings[0].X <= bb.Rect[2] && l.Buildings[0].Z >= bb.Rect[1] && l.Buildings[0].Z <= bb.Rect[3]))
                        .Select(l => l.Buildings[0]).OrderBy(b => b.X).ThenBy(b => b.Z).ToList();
                    if (hip.Count == 0) { report.AppendLine("close_hipped_" + blockId + ": no hipped house in the block"); continue; }
                    var hb = hip[hip.Count / 2];
                    var hrot = Quaternion.Euler(0, hb.Yaw, 0);
                    // From the far side of the house's street, a little along it, looking back across at it and its neighbours.
                    var hfrom = new Vector3(hb.X, Eye, hb.Z) + hrot * new Vector3(-9f, 0, 16f);
                    var hat = new Vector3(hb.X, 3.4f, hb.Z) + hrot * new Vector3(2f, 0, -3f);
                    string hm = Clear(cam, others, cars, ref hfrom, hat, new Vector2(hfrom.x - hat.x, hfrom.z - hat.z).normalized);
                    report.AppendLine("close_hipped_" + blockId + ": the hipped foursquare at (" + hb.X.ToString("0.0") + ", " + hb.Z.ToString("0.0") + ")" + hm);
                    Shot(cam, hfrom, hat, outDir, "close_hipped_" + blockId, true, report);
                }
                var wire = root.Layout.Lots.Fences.Where(f => f.Kind == "farm_wire" && f.A != null && f.B != null && f.A[0] > 230f && Vector2.Distance(new Vector2(f.A[0], f.A[1]), new Vector2(f.B[0], f.B[1])) > 3f)
                    .OrderBy(f => f.A[1]).ToList();
                for (int k = 0; k < 2 && wire.Count > 0; k++)
                {
                    var f = wire[k == 0 ? wire.Count / 3 : (wire.Count * 2) / 3];
                    var a2 = new Vector2(f.A[0], f.A[1]); var b2 = new Vector2(f.B[0], f.B[1]);
                    var dir2 = (b2 - a2).normalized; var nrm = new Vector2(-dir2.y, dir2.x);
                    var mid2 = (a2 + b2) * 0.5f;
                    // Standing on the road side a few metres off it, looking along it: posts, wire, a gate if one is near.
                    var ffrom = new Vector3(mid2.x + nrm.x * 3.5f - dir2.x * 6f, Eye, mid2.y + nrm.y * 3.5f - dir2.y * 6f);
                    if (k == 1) ffrom = new Vector3(mid2.x - nrm.x * 3.5f - dir2.x * 6f, Eye, mid2.y - nrm.y * 3.5f - dir2.y * 6f);
                    var fat = new Vector3(mid2.x + dir2.x * 14f, 1.0f, mid2.y + dir2.y * 14f);
                    report.AppendLine("close_farm_fence_" + (k + 1) + ": the farm wire fence of " + f.Lot + " at (" + mid2.x.ToString("0.0") + ", " + mid2.y.ToString("0.0") + ")");
                    Shot(cam, ffrom, fat, outDir, "close_farm_fence_" + (k + 1), true, report);
                }

                // Close views of vehicles standing on their wheels (Jov: "cars also sink into the ground"): the street car on
                // the steepest ground, a yard car on a terraced lot, a pickup, a car on blocks, and each of the yard vehicles
                // the asset pipeline made, low and from the side so the tyres and the ground meet in the picture.
                var vehicles = new List<Transform>();
                foreach (Transform vt0 in root.transform.Find("Props")) if (vt0.name == "car" || vt0.name == "pickup" || vt0.name == "cruiser" || vt0.name == "tow_truck" || vt0.name == "box_truck" || vt0.name == "backhoe" || vt0.name == "camper" || vt0.name == "utility_trailer" || vt0.name == "boat_trailer" || vt0.name == "school_bus") vehicles.Add(vt0);
                System.Func<Vector3, Transform> nearestVehicle = p => vehicles.OrderBy(v => (new Vector2(v.position.x - p.x, v.position.z - p.z)).sqrMagnitude).FirstOrDefault();
                var close = new List<(string name, Transform t, Vector3 at)>();
                var steep = vehicles.Where(v => v.name == "car" && v.up.y > 0.97f).OrderByDescending(v => Mathf.Abs(TownTerrain.Height(v.position.x + 1.5f, v.position.z) - TownTerrain.Height(v.position.x - 1.5f, v.position.z)) + Mathf.Abs(TownTerrain.Height(v.position.x, v.position.z + 1.5f) - TownTerrain.Height(v.position.x, v.position.z - 1.5f))).FirstOrDefault();
                if (steep != null) close.Add(("close_car_slope", steep, steep.position));
                var lotsData = root.Layout.Lots;
                var terr = lotsData.Lots.Where(l => l.Terrace != null).SelectMany(l => l.Items.Where(i => i.Kind == "parked_car" || i.Kind == "pickup")).FirstOrDefault();
                if (terr != null) { var v = nearestVehicle(new Vector3(terr.X, 0, terr.Z)); if (v != null) close.Add(("close_car_terrace", v, v.position)); }
                var pk = lotsData.Lots.SelectMany(l => l.Items.Where(i => i.Kind == "pickup")).FirstOrDefault();
                if (pk != null) { var v = nearestVehicle(new Vector3(pk.X, 0, pk.Z)); if (v != null) close.Add(("close_pickup", v, v.position)); }
                var blocksCar = lotsData.Lots.SelectMany(l => l.Items.Where(i => i.Kind == "car_on_blocks")).OrderBy(i => Mathf.Abs(TownTerrain.Height(i.X + 2f, i.Z) - TownTerrain.Height(i.X - 2f, i.Z)) + Mathf.Abs(TownTerrain.Height(i.X, i.Z + 2f) - TownTerrain.Height(i.X, i.Z - 2f))).FirstOrDefault();      // the one on the flattest ground
                if (blocksCar != null) close.Add(("close_car_on_blocks", null, new Vector3(blocksCar.X, TownTerrain.Height(blocksCar.X, blocksCar.Z) + root.Layout.CurbHeight, blocksCar.Z)));
                foreach (var kind in new[] { "backhoe", "tow_truck", "box_truck", "school_bus", "cruiser", "camper", "utility_trailer", "boat_trailer" })
                {
                    // The one of its kind with the clearest view from beside it (evaluations S and T: close_box_truck was a
                    // brick wall): nothing between the camera and the body.
                    Transform pick = null;
                    foreach (var v in vehicles.Where(x => x.name == kind).OrderBy(x => lotsData.Fences.Count(f => f.A != null && (new Vector2(f.A[0] - x.position.x, f.A[1] - x.position.z)).sqrMagnitude < 144f)))
                    {
                        if (pick == null) pick = v;
                        var sd = Quaternion.Euler(0, v.eulerAngles.y, 0) * Vector3.forward;
                        float reach0 = kind == "box_truck" || kind == "school_bus" || kind == "camper" ? 9f : 6.5f;
                        bool open = false;
                        foreach (float s in new[] { 1f, -1f })
                        {
                            var eye0 = v.position + sd * reach0 * s + Vector3.up * 1.3f;
                            var aim0 = v.position + Vector3.up * 0.9f;
                            bool blocked = false;
                            foreach (var hit in Physics.RaycastAll(eye0, (aim0 - eye0).normalized, (aim0 - eye0).magnitude - 1.2f))
                                if (!hit.collider.transform.IsChildOf(v)) { blocked = true; break; }
                            if (!blocked) { open = true; break; }
                        }
                        if (open) { pick = v; break; }
                    }
                    if (pick != null) close.Add(("close_" + kind, pick, pick.position));
                }
                foreach (var (cname, vt, vat) in close)
                {
                    var side = vt != null ? Quaternion.Euler(0, vt.eulerAngles.y, 0) * Vector3.forward : Vector3.forward;
                    float vreach = vt != null && (vt.name == "box_truck" || vt.name == "school_bus" || vt.name == "camper") ? 9f : 6.5f;
                    // From the side and a little ahead, low, looking at the wheels.
                    Vector3 cf = vat + side * vreach + Quaternion.Euler(0, vt != null ? vt.eulerAngles.y : 0, 0) * Vector3.right * 2.5f;
                    cf.y = TownTerrain.Height(cf.x, cf.z) + 1.3f;
                    var ca = vat + Vector3.up * 0.7f;
                    if (TownBatch.ClearCamera(cam, ref cf, ref ca).Contains("NO CLEAR"))
                    {
                        cf = vat - side * vreach; cf.y = TownTerrain.Height(cf.x, cf.z) + 1.3f;
                    }
                    report.AppendLine(string.Format("{0}: {1} at ({2:0.0}, {3:0.00}, {4:0.0})", cname, vt != null ? vt.name : "car on blocks (built in code)", vat.x, vat.y, vat.z));
                    Shot(cam, cf, ca, outDir, cname, false, report);
                }

                // One close view of each kind of loss (shortfall evaluations U and V): from the sidewalk a few metres off the
                // lot's evidence, looking in past it, eye height.
                foreach (var loss in new[] { "fire", "cellar", "flood", "walk", "teardown", "foreclosure", "never" })
                {
                    var ll = lotsData.Lots.FirstOrDefault(l => l.Loss == loss && l.Items.Any(i => i.Kind == "front_steps" || i.Kind == "survey_stake"));
                    if (ll == null) { report.AppendLine("close_loss_" + loss + ": no lot"); continue; }
                    var ev = ll.Items.First(i => i.Kind == "front_steps" || i.Kind == "survey_stake");
                    var fwdL = Quaternion.Euler(0, ev.Yaw, 0) * Vector3.forward;               // the steps face the street
                    var rightL = Quaternion.Euler(0, ev.Yaw, 0) * Vector3.right;
                    var at0 = new Vector3(ev.X, 0, ev.Z);
                    var from0 = at0 + fwdL * 5.5f + rightL * 3.0f;
                    from0.y = root.Layout.CurbHeight + 1.6f;                                      // over the ground there (Shot adds it)
                    var look0 = at0 - fwdL * 3.5f;
                    look0.y = root.Layout.CurbHeight + 0.6f;
                    report.AppendLine(string.Format("close_loss_{0}: {1}, {2}", loss, ll.Id, string.Join(", ", ll.Items.Where(i => !string.IsNullOrEmpty(i.What)).Select(i => i.What).Take(1))));
                    Shot(cam, from0, look0, outDir, "close_loss_" + loss, true, report);
                }

                // A rough frame time: the editor rendering one 1376 x 768 frame looking west down Mill Street, fog on.
                cam.targetTexture = new RenderTexture(1376, 768, 24);
                var eye = new Vector3(-10f, Eye, 1f); eye.y += TownTerrain.Height(eye);
                cam.transform.position = eye;
                cam.transform.LookAt(new Vector3(-200f, eye.y, 1f));
                for (int i = 0; i < 10; i++) cam.Render();
                var t = System.Diagnostics.Stopwatch.StartNew();
                const int frames = 60;
                for (int i = 0; i < frames; i++) cam.Render();
                GL.Flush();
                t.Stop();
                report.AppendLine($"Editor render, Mill Street looking west from (-10, 1.7, 1), 1376x768: {t.Elapsed.TotalMilliseconds / frames:0.00} ms a frame over {frames} frames (Camera.Render in batch mode, not play mode; CPU-side submit plus whatever the GPU finished)");
                cam.targetTexture = null;
                report.Append(people.Report);
                people.Clear();
                _people = null;
                code = 0;
            }
            catch (Exception ex) { report.AppendLine("FAILED: " + ex); }
            File.WriteAllText(Path.Combine(TownBatch.Arg("-townShotsOut") ?? "Logs/town_shots", "town.txt"), report.ToString());
            EditorApplication.Exit(code);
        }

        static void Shot(Camera cam, Vector3 from, Vector3 at, string outDir, string name, bool onGround, StringBuilder report)
        {
            if (onGround) { from.y += TownTerrain.Height(from); at.y += TownTerrain.Height(at); }
            // The clearance rule: nothing within 1 m of the lens, no pole, post or trunk filling the middle of the frame.
            string cleared = TownBatch.ClearCamera(cam, ref from, ref at);
            if (_people != null && !name.StartsWith("close_") && from.y - TownTerrain.Height(from) < 4f) _people.ForView(from, at);
            cam.transform.position = from;
            cam.transform.LookAt(at);
            TownBatch.Capture(cam, 1376, 768, Path.Combine(outDir, name + ".png"));
            report.AppendLine($"{name}: from ({from.x:0.0}, {from.y:0.0}, {from.z:0.0}) at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0})" + (cleared.Length > 0 ? "  clearance" + cleared : ""));
        }

        /// <summary>Eye-level views of the outer town, set by hand from the layout's lines.</summary>
        static readonly (string name, string what, Vector3 from, Vector3 at)[] OuterViews =
        {
            // Depot Road beside the rail yard gate (-222.8, 111.7), on its west sidewalk, looking south down the road.
            ("outer_depot_road_south", "Depot Road by the rail yard, looking south", new Vector3(-224f, Eye, 125f), new Vector3(-216f, 1.6f, 60f)),
            // Lowell Street, on its west sidewalk between Tanner East and Ash East, looking north toward Mill.
            ("outer_lowell_north", "Lowell Street looking north", new Vector3(235.7f, Eye, -140f), new Vector3(231f, 1.7f, -10f)),
            // Across Ridge Avenue from the church door (-105.0, 280.6; it faces Ridge, heading 168 degrees), on the far
            // sidewalk a little east, looking at the door and the tower.
            // Moved back across Ridge onto Garrow Street's east sidewalk, 35 m out along the church's own axis, so its front,
            // the nave roof, the tower and the spire are all in frame.
            // Moved again to the west sidewalk 8 m further down (evaluations O and P: the east sidewalk's streetlight crossed the church).
            ("outer_ridge_church", "Garrow Street looking up at the church across Ridge Avenue", new Vector3(-109f, Eye, 238f), new Vector3(-104.5f, 11f, 283f)),
            // Under the Route 9 overpass where it crosses Depot Road (the overpass anchor), looking north-west along the road.
            ("outer_under_overpass", "under the Route 9 overpass on Depot Road", new Vector3(-221.8f, Eye, 176.5f), new Vector3(-232f, 6f, 230f)),
            // The south ends of Garrow, Court and Pell, each looking down the street at what closes it: the tannery stack,
            // the waterworks, the salt shed.
            ("outer_garrow_south", "Garrow Street's south end, looking at the tannery ruin", new Vector3(-109f, Eye, -300f), new Vector3(-104f, 9f, -372f)),
            ("outer_court_south", "Court Street's south end, looking at the waterworks", new Vector3(-3.5f, Eye, -305f), new Vector3(2f, 2.5f, -360f)),
            ("outer_pell_south", "Pell Street's south end: the salt shed, and the old branch embankment across the end with its poles and the culvert", new Vector3(100f, Eye, -350f), new Vector3(106f, 5.0f, -437f)),
            // The substation from the mill side, and the fields east of Lowell.
            ("outer_substation", "the substation by the papermill", new Vector3(-308f, Eye, -112f), new Vector3(-332f, 3f, -131f)),
            ("outer_east_fields", "the fields east of Lowell Street", new Vector3(242f, Eye, -150f), new Vector3(330f, 1f, -175f)),
            // Down Kessler Alley to its closed end on Pell: the Kesslers' board fence and the gate in it (96.75, 38.4).
            // Mill Street looking west from the Lamplight's door at the mill stack, 300 m off at the west end.
            ("outer_mill_street_west", "Mill Street looking west from the Lamplight at the mill stack", new Vector3(-42f, Eye, 4.5f), new Vector3(-258f, 9f, -2f)),
            // Up Garrow Street from Ash, 450 m to St. Brigid's spire, which closes the street at its north end.
            ("outer_garrow_north_spire", "Garrow Street looking north to St. Brigid's spire", new Vector3(-107f, Eye, -150f), new Vector3(-105f, 22f, 300f)),
            ("alley_kessler_closed_end", "Kessler Alley looking east at its fenced end", new Vector3(72f, Eye, 37.5f), new Vector3(97f, 1.1f, 38.4f)),
            // Shortfall round 2 (evaluations Q and R): the river, the weir and the far bank, the hills that wall the town,
            // the mill's gate and forecourt with their guard hut, time clock and masts, and the schoolyard's court.
            ("outer_river_weir", "Harlan's dam from the mill bank below it: the drop, the white water, the stones, the riprap, the bank path and the seat", new Vector3(-400f, 4.0f, 50f), new Vector3(-420f, -0.6f, 80f)),
            ("outer_far_bank", "up the river from the mill's bank to the wooded far bank and the bypass", new Vector3(-391f, 6.5f, 4f), new Vector3(-468f, 4f, 40f)),        // over the mill's river wall
            ("outer_tanner_hill", "past the waterworks to Tanner Hill's woods, from the allotments' gate (the old frame stood in a tree)", new Vector3(30f, Eye, -340f), new Vector3(-6f, 22f, -520f)),
            ("outer_ridge_from_core", "Court Street from Mill Street up to the ridge", new Vector3(3.5f, Eye, 12f), new Vector3(2f, 48f, 320f)),
            ("outer_mill_gate", "the mill gate, chained since 1999: brick piers, the company board, the dark gatehouse, the stack behind", new Vector3(-301f, Eye, -3f), new Vector3(-322f, 2f, -4f)),
            ("outer_mill_forecourt", "the mill yard south of the gate, shut since 1999: faded bay lines, saplings, the siding's boxcar", new Vector3(-306f, Eye, -50f), new Vector3(-318f, 1.0f, -118f)),
            // Round 4 (shortfall evaluations U and V had no stills for these): views the plan promises.
            ("town_water_tower_alder", "Alder Road north from Mill Street: the water tower closing it", new Vector3(104.5f, Eye, 6f), new Vector3(106f, 40f, 338f)),
            ("town_war_memorial_court", "Court Street from Linden, 90 m out: the war memorial at the park gate closing it", new Vector3(3f, Eye, 150f), new Vector3(2f, 1.5f, 188f)),
            ("outer_overlook_view", "from the overlook bench on the burned Voss lot, down over the town to the stack", new Vector3(206f, 4.5f, 258f), new Vector3(100f, -20f, 120f)),
            ("outer_church_steps_view", "from the top of the church steps, down over the park to the war memorial and Court Street", new Vector3(1f, 3.4f, 277f), new Vector3(2f, -6f, 186f)),
            ("outer_under_bypass", "under the bypass by Sexton's Lane: the piers, the waste ground", new Vector3(-204f, Eye, 180f), new Vector3(-170f, 4f, 198f)),
            ("outer_footbridge", "the footbridge over the tracks at the end of Tanner Street", new Vector3(-210f, Eye, -114f), new Vector3(-242f, 4f, -122f)),
            ("outer_mill_fence_hole", "the hole in the mill fence everybody knows, by the footbridge", new Vector3(-283f, Eye, -106f), new Vector3(-292f, 1f, -113f)),
            ("town_tyler_back_lot", "Tyler's back lot off Lamplight Alley", new Vector3(-80f, Eye, 37.5f), new Vector3(-88f, 1f, 26f)),
            // Round 5: a shot facing each place newly built from the plan (shortfall evaluations W and X).
            ("outer_kraus_hay_barn", "Mill Street east to Kraus's hay barn, its Mail Pouch sign facing town", new Vector3(214f, Eye, 2f), new Vector3(266f, 3f, -2f)),
            ("outer_kraus_farm", "the Kraus farm: the brick farmhouse, the bank barn, the farmyard", new Vector3(298f, Eye, 40f), new Vector3(338f, 4f, 70f)),
            ("outer_under_bypass_couch", "under the bypass: the couch facing the tracks, the fire ring, the sprayed pier", new Vector3(-186f, Eye, 186f), new Vector3(-197f, 0.6f, 189f)),
            ("outer_overlook_cellar", "the overlook: the Voss cellar hole and its steps, the terraces, the Rotary bench at the lip", new Vector3(196f, Eye, 244f), new Vector3(194f, 0.5f, 258f)),
            ("town_voss_shed_garrow", "Garrow Street at the Voss yard: the lumber shed's back wall with VOSS on it, the hole at Spring Street", new Vector3(-102.5f, Eye, 76f), new Vector3(-111f, 3f, 102f)),
            ("outer_wood_yard", "the wood yard: the gantry crane on its rails, the pulpwood rows, the bark heap", new Vector3(-300f, Eye, 96f), new Vector3(-360f, 4f, 128f)),
            ("outer_ball_field", "the old ball field on the flood plain: the bent backstop, the infield gone to plantain", new Vector3(-352f, Eye, -244f), new Vector3(-382f, 1f, -276f)),
            ("outer_park_bank", "the park bank from the bandstand: rock, sumac and the church steps up to Ridge", new Vector3(2f, Eye, 236f), new Vector3(1f, 6f, 276f)),
            ("town_tyler_back_lot_inside", "inside Tyler's back lot: the dead Corolla, the bins, the wash line", new Vector3(-80.5f, Eye, 33f), new Vector3(-91f, 0.8f, 26f)),
            ("town_rexall_gap", "the Rexall gap across Mill Street from the library bench: the painted side wall and its ghost stair", new Vector3(60f, Eye, -3.2f), new Vector3(80f, 5f, 21f)),
                ("town_schoolyard_court", "the schoolyard's ball court, staff cars and portable from the Furnace Street corner", new Vector3(-28f, 3.2f, -326f), new Vector3(-50f, 0.3f, -296f)),
        };

        /// <summary>How far into the alley the camera stands, where 4 m puts it behind a fence or gate at the mouth.</summary>
        static readonly Dictionary<string, float> AlleyStandIn = new Dictionary<string, float>
        {
            // Cinder Lane 1 opens past a chain-link gate: from 4 m in the view was stepped back through the fence.
            { "rail_1", 14f },
        };

        /// <summary>Blocks whose camera is set by hand, not by the rule.</summary>
        static readonly Dictionary<string, (Vector3 from, Vector3 at, string on)> FixedCameras = new Dictionary<string, (Vector3, Vector3, string)>
        {
            // On Furnace Street, looking north into the schoolyard.
            { "flats_w2", (new Vector3(-52f, Eye, -328f), new Vector3(-52f, 1.6f, -290f), "street furnace (fixed camera)") },
            // Lowell Street's east side at the farm lane, looking out over the verge, the ditch and the hedgerow to Kraus's
            // field (evaluations S and T: the old frame faced a board fence at Furnace Street's end).
            { "loose_lowell", (new Vector3(247f, Eye, -238f), new Vector3(330f, 3.0f, -214f), "street lowell at the farm lane (fixed camera)") },
            // The rail blocks from Depot Road's west sidewalk, looking south-west down the road, the rail-side yards and the mainline beyond on the right:
            // from Garrow they read as the East.
            // rail_1 from Mill Street west's south sidewalk at the level crossing, looking south down the mainline past the block's
            // back (from the north side a billboard's back filled the frame; from 6 m east a trailer did).
            { "rail_1", (new Vector3(-255f, Eye, -8f), new Vector3(-265f, 1.2f, -95f), "street mill_west by the crossing (fixed camera)") },
            { "rail_2", (new Vector3(-229f, Eye, -140f), new Vector3(-268f, 2f, -215f), "street depot (fixed camera)") },
            { "rail_3", (new Vector3(-257f, Eye, -248f), new Vector3(-300f, 2f, -300f), "street depot (fixed camera)") },
        };

        /// <summary>
        /// Slide the camera, and where it looks, along the street (3 m steps, alternating ahead and back, up to 15 m either
        /// way) until no parked car or van stands within 6 m of the eye inside the picture. Returns what was done.
        /// </summary>
        static string SlideClearOfCars(Camera cam, List<Transform> cars, ref Vector3 from, ref Vector3 at, Vector2 along)
        {
            var dir = new Vector3(along.x, 0, along.y);
            foreach (float off in new[] { 0f, 3f, -3f, 6f, -6f, 9f, -9f, 12f, -12f, 15f, -15f })
            {
                var f = from + dir * off; var a = at + dir * off;
                if (CarNear(cam, cars, f, a)) continue;
                from = f; at = a;
                return off == 0f ? "" : $", slid {off:+0;-0} m along the street clear of a parked car";
            }
            return ", a parked car within 6 m wherever it slid";
        }

        static bool CarNear(Camera cam, List<Transform> cars, Vector3 from, Vector3 at)
        {
            from.y += TownTerrain.Height(from); at.y += TownTerrain.Height(at);
            cam.transform.position = from; cam.transform.LookAt(at);
            cam.aspect = 1376f / 768f;
            foreach (var c in cars)
            {
                if ((c.position - from).magnitude > 6f + 2.5f) continue;          // the car's middle, plus half its length
                var r = c.GetComponentsInChildren<Renderer>();
                var near = c.position;
                if (r.Length > 0) { var bb = r[0].bounds; foreach (var x in r) bb.Encapsulate(x.bounds); near = bb.ClosestPoint(from); }
                if ((near - from).magnitude > 6f) continue;
                var v = cam.WorldToViewportPoint(near);
                if (v.z > 0f && v.x > -0.05f && v.x < 1.05f && v.y > -0.05f && v.y < 1.05f) return true;
            }
            return false;
        }

        /// <summary>
        /// Step back along the way 3 m at a time, up to five times, then lift the eye to 3 m and step back again, until
        /// nothing stands near. Returns what was done, for the report.
        /// </summary>
        static string Clear(Camera cam, List<Renderer> others, List<Transform> cars, ref Vector3 from, Vector3 at, Vector2 back)
        {
            var start = from;
            string moved = "";
            for (int tryNo = 0; tryNo < 12; tryNo++)
            {
                if (!Blocked(cam, others, from, at) && !CarNear(cam, cars, from, at)) return moved;
                if (tryNo < 5) { from = start - new Vector3(back.x, 0, back.y) * 3f * (tryNo + 1); moved = $", stepped back {3 * (tryNo + 1)} m"; }
                else if (tryNo == 5) { from = new Vector3(start.x, 3f, start.z); moved = ", lifted to 3 m"; }
                else { from = new Vector3(start.x, 3f, start.z) - new Vector3(back.x, 0, back.y) * 3f * (tryNo - 5); moved = $", lifted to 3 m, stepped back {3 * (tryNo - 5)} m"; }
            }
            return moved + (Blocked(cam, others, from, at) || CarNear(cam, cars, from, at) ? ", STILL BLOCKED" : "");
        }

        /// <summary>Every renderer that is not a prop: buildings, ground, fences, walls. The near test hides them.</summary>
        static List<Renderer> OtherRenderers(TownRoot root)
        {
            var props = root.transform.Find("Props");
            var list = new List<Renderer>();
            foreach (var r in root.GetComponentsInChildren<Renderer>())
                if (props == null || !r.transform.IsChildOf(props)) list.Add(r);
            return list;
        }

        /// <summary>The part of the segment p-q inside the rect, if any.</summary>
        static bool Clip(Vector2 p, Vector2 q, float x0, float z0, float x1, float z1, out Vector2 c0, out Vector2 c1)
        {
            float t0 = 0f, t1 = 1f; var d = q - p;
            c0 = c1 = Vector2.zero;
            foreach (var (pd, qv) in new[] { (-d.x, p.x - x0), (d.x, x1 - p.x), (-d.y, p.y - z0), (d.y, z1 - p.y) })
            {
                if (Mathf.Abs(pd) < 1e-6f) { if (qv < 0) return false; continue; }
                float t = qv / pd;
                if (pd < 0) { if (t > t1) return false; if (t > t0) t0 = t; }
                else { if (t < t0) return false; if (t < t1) t1 = t; }
            }
            c0 = p + d * t0; c1 = p + d * t1;
            return true;
        }

        /// <summary>
        /// The longest stretch of street along the block, and where to stand on it. Each street's centre line (bent or
        /// straight, from StreetSpec.Line) is walked in 2 m steps; a step fronts the block on one side when the far edge of
        /// its sidewalk on that side (half the road plus the sidewalk out from the centre line) lies within 1.5 m of the
        /// block's rect. The longest unbroken run of such steps wins.
        /// </summary>
        static bool PickFront(LotBlockSpec b, List<StreetSpec> streets, List<AlleySpec> alleys, Vector2 mid,
            out Vector2 stand, out Vector2 along, out Vector2 outward, out Vector2 far, out string on)
        {
            stand = along = outward = far = Vector2.zero; on = null;
            float x0 = b.Rect[0], z0 = b.Rect[1], x1 = b.Rect[2], z1 = b.Rect[3];
            float best = 0f;
            foreach (var st in streets)
            {
                var line = st.Line();
                float edge = st.RoadWidth * 0.5f + st.SidewalkWidth, walkMid = st.RoadWidth * 0.5f + st.SidewalkWidth * 0.5f;
                // The samples along the line, each with its point and its direction.
                var pts = new List<(Vector2 p, Vector2 t)>();
                for (int i = 1; i < line.Count; i++)
                {
                    var a = line[i - 1]; var c = line[i]; var t = (c - a).normalized; float len = (c - a).magnitude;
                    for (float u = 0f; u < len; u += 2f) pts.Add((a + t * u, t));
                }
                if (pts.Count == 0) continue;
                foreach (float sideSign in new[] { 1f, -1f })
                {
                    int runStart = -1;
                    for (int i = 0; i <= pts.Count; i++)
                    {
                        bool fronts = false;
                        if (i < pts.Count)
                        {
                            var n = new Vector2(-pts[i].t.y, pts[i].t.x) * sideSign;
                            fronts = NearRect(pts[i].p + n * edge, x0, z0, x1, z1) <= 1.5f;
                        }
                        if (fronts && runStart < 0) runStart = i;
                        if ((!fronts || i == pts.Count) && runStart >= 0)
                        {
                            int runEnd = i - 1;
                            float len = (runEnd - runStart) * 2f;
                            if (len > best)
                            {
                                best = len;
                                int m = (runStart + runEnd) / 2;
                                var n = new Vector2(-pts[m].t.y, pts[m].t.x) * sideSign;
                                stand = pts[m].p + n * walkMid;
                                var nA = new Vector2(-pts[runStart].t.y, pts[runStart].t.x) * sideSign;
                                var nB = new Vector2(-pts[runEnd].t.y, pts[runEnd].t.x) * sideSign;
                                var e0 = pts[runStart].p + nA * edge; var e1 = pts[runEnd].p + nB * edge;
                                far = (e0 - mid).sqrMagnitude >= (e1 - mid).sqrMagnitude ? e0 : e1;
                                // Look along the street as it runs where the camera stands, toward the far end of the run: on a bent
                                // street the straight line to the far end can cut across the block and into a wall.
                                along = pts[m].t * (Vector2.Dot(pts[m].t, far - stand) >= 0f ? 1f : -1f);
                                outward = -n;                                    // from the block toward the street
                                on = "street " + st.Id;
                            }
                            runStart = -1;
                        }
                    }
                }
            }
            return best > 0f;
        }

        /// <summary>How far a point lies from the rect's edge, inside or out.</summary>
        static float NearRect(Vector2 p, float x0, float z0, float x1, float z1)
        {
            float dx = Mathf.Max(x0 - p.x, 0f, p.x - x1), dz = Mathf.Max(z0 - p.y, 0f, p.y - z1);
            if (dx > 0f || dz > 0f) return Mathf.Sqrt(dx * dx + dz * dz);
            return Mathf.Min(Mathf.Min(p.x - x0, x1 - p.x), Mathf.Min(p.y - z0, z1 - p.y));
        }

        /// <summary>
        /// A prop stands within 3.5 m in the lower two thirds of the picture: a parked car, a pole, a mailbox, a hydrant, a
        /// tree. Everything else (buildings, ground, fences, walls) is hidden for the test, so a block's own fronts beside the
        /// sidewalk never count.
        /// </summary>
        static bool Blocked(Camera cam, List<Renderer> others, Vector3 from, Vector3 at)
        {
            foreach (var r in others) r.enabled = false;
            from.y += TownTerrain.Height(from); at.y += TownTerrain.Height(at);
            cam.transform.position = from;
            cam.transform.LookAt(at);
            float far = cam.farClipPlane; var flags = cam.clearFlags; var bg = cam.backgroundColor;
            cam.farClipPlane = 3.5f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.magenta;
            var rt = new RenderTexture(172, 96, 24);
            cam.targetTexture = rt;
            cam.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(172, 96, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 172, 96), 0, 0); tex.Apply();
            RenderTexture.active = prev; cam.targetTexture = null; rt.Release();
            cam.farClipPlane = far; cam.clearFlags = flags; cam.backgroundColor = bg;
            int hit = 0, n = 0;
            for (int y = 0; y < 64; y++)                 // the lower two thirds
                for (int x = 0; x < 172; x++)            // the whole width
                {
                    var c = tex.GetPixel(x, y); n++;
                    if (!(c.r > 0.95f && c.g < 0.05f && c.b > 0.95f)) hit++;
                }
            UnityEngine.Object.DestroyImmediate(tex);
            foreach (var r in others) r.enabled = true;
            return hit > n * 0.02f;
        }

        /// <summary>Every triangle counted once, by where its middle lies; the lower LODs of kit pieces left out.</summary>
        static void CountTriangles(TownRoot root, List<LotBlockSpec> blocks, StringBuilder report)
        {
            var per = new long[blocks.Count];
            long total = 0, lod0 = 0, outside = 0;
            var lowLod = new System.Text.RegularExpressions.Regex("LOD[1-9]");
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                bool lower = lowLod.IsMatch(mf.name) && mf.GetComponentInParent<LODGroup>() != null;
                var v = mesh.vertices;
                var m = mf.transform.localToWorldMatrix;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var idx = mesh.GetTriangles(s);
                    total += idx.Length / 3;
                    if (lower) continue;
                    for (int i = 0; i < idx.Length; i += 3)
                    {
                        var c = m.MultiplyPoint3x4((v[idx[i]] + v[idx[i + 1]] + v[idx[i + 2]]) / 3f);
                        lod0++;
                        int hit = -1;
                        for (int k = 0; k < blocks.Count; k++)
                        {
                            var r = blocks[k].Rect;
                            if (c.x >= r[0] && c.x <= r[2] && c.z >= r[1] && c.z <= r[3]) { hit = k; break; }
                        }
                        if (hit >= 0) per[hit]++; else outside++;
                    }
                }
            }
            report.AppendLine($"Triangles: whole town {total} (all meshes, all LODs); LOD0 only {lod0}");
            for (int k = 0; k < blocks.Count; k++)
            {
                var r = blocks[k].Rect;
                float area = (r[2] - r[0]) * (r[3] - r[1]);
                report.AppendLine($"  {blocks[k].Id,-14} {per[k],9}  ({per[k] / Mathf.Max(1f, area) * 100f:0} per 100 m2)");
            }
            report.AppendLine($"  {"outside blocks",-14} {outside,9}  (streets, sidewalks, rail, river, hills; and the first block wins where rects overlap)");
        }
    }
}
