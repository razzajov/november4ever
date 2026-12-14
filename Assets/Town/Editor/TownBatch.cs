using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Editor and command-line entry points for the town.
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownBatch.Setup
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownBatch.Verify -townOut some/folder
    /// </summary>
    public static class TownBatch
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";
        const string KitPath = "Assets/Town/Resources/TownKit.asset";

        // Names other code already relies on, on top of everything the layout itself promises.
        static readonly string[] RequiredAnchors =
        {
            "diner", "diner_door", "library", "library_door", "bench", "bus_stop", "laundromat_door",
            "flats_tyler_door", "flats_elena_door", "player_home_door", "player_spawn", "library_table", "library_table_b",
            "rick_home_door", "hardware_back", "bar", "bar_door", "rail_yard", "rail_yard_gate", "dales_garage", "bus_depot",
            "bus", "bodega", "mill_gate", "park", "diner_kitchen", "diner_pass", "diner_griddle",
        };

        [MenuItem("November Forever/Town/Rebuild Town In Open Scene")]
        public static void RebuildInScene()
        {
            var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
            if (root == null) { Debug.LogWarning("Town: no TownRoot in the open scene."); return; }
            root.Build();
        }

        /// <summary>Creates the kit asset, its materials, and the Core Strip scene. Safe to run again.</summary>
        [MenuItem("November Forever/Town/Create Kit And Core Strip Scene")]
        public static void Setup()
        {
            try
            {
                Directory.CreateDirectory("Assets/Town/Resources");
                Directory.CreateDirectory("Assets/Town/Scenes");
                AssetDatabase.Refresh();

                var baseMat = LoadOrCreateMaterial("Assets/Town/Resources/TownBase.mat", "Universal Render Pipeline/Simple Lit");
                TownPalette.Flatten(baseMat);
                EditorUtility.SetDirty(baseMat);
                var skyMat = LoadOrCreateMaterial("Assets/Town/Resources/TownSky.mat", "Town/Sky");
                var signMat = LoadOrCreateMaterial("Assets/Town/Resources/TownSignText.mat", "Town/SignText");
                LoadOrCreateMaterial("Assets/Town/Resources/TownDecal.mat", "Town/Decal");

                var kit = AssetDatabase.LoadAssetAtPath<TownKit>(KitPath);
                if (kit == null)
                {
                    kit = ScriptableObject.CreateInstance<TownKit>();
                    AssetDatabase.CreateAsset(kit, KitPath);
                }
                kit.BaseMaterial = baseMat;
                kit.SkyMaterial = skyMat;
                kit.SignTextMaterial = signMat;
                EditorUtility.SetDirty(kit);
                AssetDatabase.SaveAssets();

                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var town = new GameObject("Town");
                var atmosphere = town.AddComponent<TownAtmosphere>();
                atmosphere.SkyMaterial = skyMat;
                var root = town.AddComponent<TownRoot>();
                root.Kit = kit;
                atmosphere.Apply();
                RenderSettings.skybox = skyMat;     // saved with the scene; the runtime copy replaces it on play
                RenderSettings.sun = null;
                foreach (var light in town.GetComponentsInChildren<Light>()) UnityEngine.Object.DestroyImmediate(light.gameObject);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.SaveAssets();
                Debug.Log("Town: setup complete. Scene at " + ScenePath);
                Finish(0);
            }
            catch (Exception e)
            {
                Debug.LogError("Town: setup failed. " + e);
                Finish(1);
            }
        }

        static Material LoadOrCreateMaterial(string path, string shaderName)
        {
            var shader = Shader.Find(shaderName);
            if (shader == null) throw new Exception("Shader not found: " + shaderName);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else mat.shader = shader;
            return mat;
        }

        /// <summary>Builds the street, checks every anchor is there and reachable on the NavMesh, and takes pictures.</summary>
        public static void Verify()
        {
            int code = 1;
            try
            {
                string outDir = Arg("-townOut") ?? "Logs/town";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                var clock = System.Diagnostics.Stopwatch.StartNew();
                root.Build();
                clock.Stop();

                var report = new StringBuilder();
                report.AppendLine("Town verify: built in " + clock.ElapsedMilliseconds + " ms");
                int tris = 0, renderers = 0;
                foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
                {
                    if (mf.sharedMesh == null) continue;
                    renderers++;
                    for (int s = 0; s < mf.sharedMesh.subMeshCount; s++) tris += (int)mf.sharedMesh.GetIndexCount(s) / 3;
                }
                report.AppendLine("Meshes: " + renderers + ", triangles: " + tris);

                var wanted = new System.Collections.Generic.List<string>(RequiredAnchors);
                foreach (var id in root.Layout.PromisedAnchors()) if (!wanted.Contains(id)) wanted.Add(id);
                foreach (Transform t in root.Anchors.transform) if (!wanted.Contains(t.name)) wanted.Add(t.name);
                report.AppendLine("NavMesh built in " + TownGenerator.LastNavMeshMs + " ms. Anchors: " + wanted.Count);

                bool ok = true;
                var from = root.Anchors.Find("diner");
                foreach (var id in wanted)
                {
                    var t = root.Anchors.Find(id);
                    if (t == null) { report.AppendLine("MISSING anchor " + id); ok = false; continue; }
                    NavMeshHit hit;
                    bool on = NavMesh.SamplePosition(t.position, out hit, 0.6f, NavMesh.AllAreas);
                    string line = string.Format("anchor {0,-22} at ({1,7:0.0},{2,5:0.00},{3,7:0.0})  ", id, t.position.x, t.position.y, t.position.z);
                    if (!on)
                    {
                        NavMeshHit near;
                        bool any = NavMesh.SamplePosition(t.position, out near, 6f, NavMesh.AllAreas);
                        report.AppendLine(line + "NOT ON NAVMESH" + (any ? ", nearest at " + near.position.ToString("0.00") : ""));
                        ok = false; continue;
                    }
                    // A place off the map is reached from its own middle, not from the diner.
                    var start = from;
                    foreach (var pocket in root.Layout.Pockets)
                        if (!string.IsNullOrEmpty(pocket.Id) && id.StartsWith(pocket.Id)) start = root.Anchors.Find(pocket.Id);
                    if (start == null || t == start) { report.AppendLine(line + "ok"); continue; }
                    var path = new NavMeshPath();
                    NavMesh.CalculatePath(start.position, hit.position, NavMesh.AllAreas, path);
                    float length = 0;
                    for (int i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
                    bool complete = path.status == NavMeshPathStatus.PathComplete;
                    // One path query has a fixed budget, and on a long walk across the town it can run out short of a place
                    // it could reach. A local in the game re-plans from where they are every 0.6 s (LocalActor), so walk on
                    // as they would: from where the last leg ended, up to six legs, as long as each gets nearer.
                    int legs = 1;
                    while (!complete && path.status == NavMeshPathStatus.PathPartial && legs < 6 && path.corners.Length > 1)
                    {
                        var stop = path.corners[path.corners.Length - 1];
                        var leg = new NavMeshPath();
                        NavMesh.CalculatePath(stop, hit.position, NavMesh.AllAreas, leg);
                        if (leg.corners.Length < 2 || Vector3.Distance(leg.corners[leg.corners.Length - 1], hit.position) >= Vector3.Distance(stop, hit.position) - 1f) break;
                        for (int i = 1; i < leg.corners.Length; i++) length += Vector3.Distance(leg.corners[i - 1], leg.corners[i]);
                        path = leg; legs++;
                        complete = path.status == NavMeshPathStatus.PathComplete;
                    }
                    report.AppendLine(line + string.Format("{0,-13} {1,6:0} m from the fryer, {2:0.0} min on foot", complete ? "reachable" : path.status.ToString(), length, length / 1.4f / 60f)
                        + (complete && legs > 1 ? ", in " + legs + " legs (re-planned on the way, as a walker does)" : "")
                        + (!complete && path.corners.Length > 0 ? ", stops at " + path.corners[path.corners.Length - 1].ToString("0.00") : ""));
                    if (!complete) ok = false;
                }
                // Doors: each one's leaves are left out of the bake, so the way runs straight through the doorway.
                var doors = root.GetComponentsInChildren<TownDoor>(true);
                int entrances = 0;
                foreach (var door in doors)
                {
                    if (door.Entrance) entrances++;
                    var dt = door.transform;
                    Vector3 outside = dt.TransformPoint(new Vector3(0, 0, door.Back ? 2.0f : 0.9f)), inside = dt.TransformPoint(new Vector3(0, 0, -0.9f));
                    NavMeshHit a, b;
                    var through = new NavMeshPath();
                    bool outOk = NavMesh.SamplePosition(outside, out a, 0.6f, NavMesh.AllAreas), inOk = NavMesh.SamplePosition(inside, out b, 0.6f, NavMesh.AllAreas);
                    bool walk = outOk && inOk && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, through) && through.status == NavMeshPathStatus.PathComplete;
                    float len = 0;
                    for (int i = 1; walk && i < through.corners.Length; i++) len += Vector3.Distance(through.corners[i - 1], through.corners[i]);
                    string where = dt.parent != null ? dt.parent.name + "/" + dt.name : dt.name;
                    if (!walk || len > (door.Back ? 7f : 3.5f))      // a back door is tried from the yard past its step
                    {
                        string why = !outOk ? "no NavMesh " + (door.Back ? "2" : "0.9") + " m outside" : !inOk ? "no NavMesh 0.9 m inside" : walk ? "the way round is " + len.ToString("0") + " m" : "path " + through.status + ", ends at " + (through.corners.Length > 0 ? through.corners[through.corners.Length - 1].ToString("0.00") : "-");
                        report.AppendLine("door " + where + " at " + dt.position.ToString("0.00") + " BLOCKED: " + why + (outOk ? ", out " + a.position.ToString("0.00") : "") + (inOk ? ", in " + b.position.ToString("0.00") : ""));
                        ok = false;
                    }
                }
                // Back doors (the plan's back_doors): the way through from inside, the way on to the alley or lane as the plan
                // draws it, and for a staff or residents' door, that a walker without keys does not get through it.
                int backs = 0;
                foreach (var place in root.Layout.Places)
                {
                    var bd = place.BackDoor;
                    if (bd == null || string.IsNullOrEmpty(bd.Id)) continue;
                    backs++;
                    var outside = root.Anchors.Find(bd.Id);
                    var inside = root.Anchors.Find(place.Id + "_inside");
                    if (outside == null || inside == null) { report.AppendLine("back door " + bd.Id + ": MISSING " + (outside == null ? bd.Id : place.Id + "_inside")); ok = false; continue; }
                    float straight = Vector3.Distance(Flat(inside.position), Flat(outside.position));
                    float through = WalkLength(inside.position, outside.position, NavMesh.AllAreas);
                    bool throughOk = through > 0 && through < straight * 1.6f + 6f;
                    string line = string.Format("back door {0,-24} {1,-9} in to out {2,5:0.0} m (straight {3:0.0})", bd.Id, bd.Who, through, straight);
                    if (!throughOk) { report.AppendLine(line + "  NOT THROUGH THE DOOR"); ok = false; continue; }
                    if (bd.To != null && bd.To.Length >= 2)
                    {
                        NavMeshHit end;
                        var to = new Vector3(bd.To[0], outside.position.y, bd.To[1]);
                        float onward = NavMesh.SamplePosition(to, out end, 4f, NavMesh.AllAreas) ? WalkLength(outside.position, end.position, NavMesh.AllAreas) : -1f;
                        bool onOk = onward > 0 && onward < bd.ToMetres * 1.5f + 4f;
                        line += string.Format(", out to the alley {0,5:0.0} m (plan {1:0.0})", onward, bd.ToMetres);
                        if (!onOk) { report.AppendLine(line + "  BLOCKED OR ROUND ABOUT, by " + Corners(outside.position, end.position)); ok = false; continue; }
                    }
                    int area;
                    if (TownDoor.KeyAreas.TryGetValue(place.Id, out area))
                    {
                        float without = WalkLength(inside.position, outside.position, NavMesh.AllAreas & ~(1 << area));
                        bool kept = without < 0 || without > through + 8f;
                        line += without < 0 ? ", no way through without keys" : string.Format(", without keys the way round is {0:0} m", without);
                        if (!kept) { report.AppendLine(line + "  NOT KEPT TO KEYS"); ok = false; continue; }
                    }
                    else if (bd.Who != "anyone") { report.AppendLine(line + "  NO KEY AREA"); ok = false; continue; }
                    report.AppendLine(line + "  ok");
                }
                report.AppendLine("Back doors: " + backs + ", keyed areas: " + TownDoor.KeyAreas.Count);
                int enterable = 0;
                foreach (var place in root.Layout.Places) if (place.Enterable && place.Kind != "spot") enterable++;
                report.AppendLine("Doors: " + doors.Length + ", " + entrances + " of them entrances, for " + enterable + " enterable places (plus the care home)");
                if (entrances < enterable) { report.AppendLine("Some enterable place has no front door"); ok = false; }

                // Every vehicle on its wheels (shortfall evaluations S and T: the school bus hung over the ballast): no tyre more
                // than 5 cm off the ground under it after SettleVehicles.
                string wheelLine = string.Format("Wheels: {0} vehicles settled ({1} on tyre contacts measured from their models), widest gap under a tyre {2:0.000} m{3}",
                    TownGenerator.LastSettled, TownGenerator.LastWheelsMeasured, TownGenerator.LastWheelGap,
                    string.IsNullOrEmpty(TownGenerator.LastWheelGapAt) ? "" : " (" + TownGenerator.LastWheelGapAt + ")");
                if (TownGenerator.LastSettled == 0 || TownGenerator.LastWheelGap > 0.05f) { report.AppendLine(wheelLine + "  WHEELS OFF THE GROUND (" + TownGenerator.LastWheelsOff + " vehicles over 5 cm): " + TownGenerator.LastWheelsOffList); ok = false; }
                else report.AppendLine(wheelLine + "  ok");
                // Every feature of every plan area built (shortfall evaluations W and X: 39 of 103 were not).
                var feats = root.Layout.Lots != null ? root.Layout.Lots.AreaFeatures : null;
                if (feats != null && feats.Count > 0)
                {
                    var missing = new List<string>();
                    foreach (var f in feats) if (!TownGenerator.LastFeaturesBuilt.Contains(f.Id)) missing.Add(f.Area + "/" + f.Id);
                    string fl = string.Format("Plan features: {0} of {1} built", feats.Count - missing.Count, feats.Count);
                    if (missing.Count > 0) { report.AppendLine(fl + "  NOT BUILT: " + string.Join(", ", missing)); ok = false; }
                    else report.AppendLine(fl + "  ok");
                }
                Probe(report, Arg("-probe"));
                report.AppendLine(ok ? "RESULT: PASS" : "RESULT: FAIL");
                File.WriteAllText(Path.Combine(outDir, "verify.txt"), report.ToString());
                Debug.Log(report.ToString());

                Shots(root, outDir);
                code = ok ? 0 : 2;
            }
            catch (Exception e)
            {
                Debug.LogError("Town: verify failed. " + e);
            }
            Finish(code);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        /// <summary>
        /// For checking the clearance rule on given views: -views "fx,fy,fz,ax,ay,az;..." (heights over the ground). Writes
        /// what stands over each camera and what the rule says, to Logs/clear_probe.txt.
        /// </summary>
        public static void ClearProbe()
        {
            int code = 1;
            var sb = new StringBuilder();
            try
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindAnyObjectByType<TownRoot>();
                root.Build();
                var cam = new GameObject("ProbeCamera") { hideFlags = HideFlags.DontSave }.AddComponent<Camera>();
                cam.fieldOfView = 50f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 1500f;
                var ci = System.Globalization.CultureInfo.InvariantCulture;
                foreach (var v in (Arg("-views") ?? "").Split(';'))
                {
                    var n = v.Split(',');
                    if (n.Length < 6) continue;
                    var f = new Vector3(float.Parse(n[0], ci), float.Parse(n[1], ci), float.Parse(n[2], ci));
                    var a = new Vector3(float.Parse(n[3], ci), float.Parse(n[4], ci), float.Parse(n[5], ci));
                    f.y += TownTerrain.Height(f); a.y += TownTerrain.Height(a);
                    RaycastHit up;
                    bool roofed = Physics.Raycast(f, Vector3.up, out up, 25f, ~0, QueryTriggerInteraction.Ignore);
                    string why;
                    bool ok = ViewClear(cam, f, a, out why);
                    sb.AppendLine(string.Format(ci, "view {0} -> {1}: over it {2}; clear {3} {4}; upright things listed {5}", f, a, roofed ? up.collider.name + " at " + up.distance.ToString("0.0", ci) + " m (" + up.collider.GetType().Name + ")" : "sky", ok, why, UprightThings().Count));
                }
                code = 0;
            }
            catch (Exception e) { sb.AppendLine("FAILED " + e); }
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/clear_probe.txt", sb.ToString());
            Finish(code);
        }

        /// <summary>
        /// For finding why a spot is off the NavMesh: -probe "x,z;x,z;..." reports, for each point, the NavMesh there and
        /// everything a ray straight down meets, with the area each collider is baked as (its nearest NavMeshModifier),
        /// and any NavMeshModifierVolume over it.
        /// </summary>
        static void Probe(StringBuilder report, string spec)
        {
            if (string.IsNullOrEmpty(spec)) return;
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            var volumes = UnityEngine.Object.FindObjectsByType<Unity.AI.Navigation.NavMeshModifierVolume>(FindObjectsSortMode.None);
            foreach (var item in spec.Split(';'))
            {
                var xz = item.Split(',');
                float x, z;
                if (xz.Length < 2 || !float.TryParse(xz[0].Trim(), System.Globalization.NumberStyles.Float, ci, out x) || !float.TryParse(xz[1].Trim(), System.Globalization.NumberStyles.Float, ci, out z)) continue;
                var top = new Vector3(x, 80f, z);
                var hits = Physics.RaycastAll(top, Vector3.down, 200f, ~0, QueryTriggerInteraction.Collide);
                Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                report.AppendLine(string.Format(ci, "probe ({0:0.00}, {1:0.00}):", x, z));
                // Every surface straight down, colliders hit more than once included (RaycastAll gives one hit each).
                var from = top;
                for (int n = 0; n < 16; n++)
                {
                    RaycastHit s;
                    if (!Physics.Raycast(from, Vector3.down, out s, 200f, ~0, QueryTriggerInteraction.Collide)) break;
                    NavMeshHit sn;
                    string nav = NavMesh.SamplePosition(s.point, out sn, 0.3f, NavMesh.AllAreas) && Mathf.Abs(sn.position.y - s.point.y) < 0.3f
                        ? string.Format(ci, "NavMesh at y {0:0.00} area {1}", sn.position.y, IndexOfArea(sn.mask)) : "no NavMesh";
                    report.AppendLine(string.Format(ci, "    surface y {0,7:0.00}  {1}  (collider spans y {2:0.00} to {3:0.00})  {4}", s.point.y, s.collider.name, s.collider.bounds.min.y, s.collider.bounds.max.y, nav));
                    from = s.point + Vector3.down * 0.02f;
                }
                foreach (var h in hits)
                {
                    var mod = h.collider.GetComponentInParent<Unity.AI.Navigation.NavMeshModifier>();
                    string area = mod == null ? "walkable (no modifier)" : mod.ignoreFromBuild ? "ignored by " + mod.name : mod.overrideArea ? "area " + mod.area + " from " + mod.name : "no override at " + mod.name;
                    var t = h.collider.transform; string path = t.name;
                    for (var p = t.parent; p != null; p = p.parent) path = p.name + "/" + path;
                    report.AppendLine(string.Format(ci, "    hit y {0,7:0.00}  {1,-14} {2}{3}  [{4}]", h.point.y, h.collider.GetType().Name, path, h.collider.isTrigger ? " (trigger)" : "", area));
                    NavMeshHit nh;
                    if (NavMesh.SamplePosition(h.point, out nh, 0.5f, NavMesh.AllAreas))
                        report.AppendLine(string.Format(ci, "        NavMesh within 0.5 m at {0}, area {1}", nh.position.ToString("0.00"), IndexOfArea(nh.mask)));
                }
                if (hits.Length == 0) report.AppendLine("    nothing below");
                foreach (var v in volumes)
                {
                    var local = v.transform.InverseTransformPoint(new Vector3(x, v.transform.position.y + v.center.y, z)) - v.center;
                    if (Mathf.Abs(local.x) <= v.size.x * 0.5f && Mathf.Abs(local.z) <= v.size.z * 0.5f)
                        report.AppendLine("    under volume " + v.name + " area " + v.area + " size " + v.size.ToString("0.0"));
                }
            }
        }

        /// <summary>The corners of the walk between two points, for seeing which way a round-about route goes.</summary>
        static string Corners(Vector3 a, Vector3 b)
        {
            NavMeshHit ha, hb;
            if (!NavMesh.SamplePosition(a, out ha, 1.0f, NavMesh.AllAreas) || !NavMesh.SamplePosition(b, out hb, 1.0f, NavMesh.AllAreas)) return "-";
            var path = new NavMeshPath();
            NavMesh.CalculatePath(ha.position, hb.position, NavMesh.AllAreas, path);
            var sb = new StringBuilder();
            foreach (var c in path.corners) sb.Append(c.ToString("0.0")).Append(' ');
            return sb.ToString().Trim();
        }

        static int IndexOfArea(int mask) { for (int i = 0; i < 32; i++) if ((mask & (1 << i)) != 0) return i; return -1; }

        /// <summary>The length of the walk between two points on the NavMesh through the given areas, or -1 when there is none.</summary>
        static float WalkLength(Vector3 a, Vector3 b, int areas)
        {
            NavMeshHit ha, hb;
            if (!NavMesh.SamplePosition(a, out ha, 1.0f, NavMesh.AllAreas) || !NavMesh.SamplePosition(b, out hb, 1.0f, NavMesh.AllAreas)) return -1f;
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(ha.position, hb.position, areas, path) || path.status != NavMeshPathStatus.PathComplete) return -1f;
            float len = 0;
            for (int i = 1; i < path.corners.Length; i++) len += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            return len;
        }

        static void Shots(TownRoot root, string outDir)
        {
            float curb = root.Layout.CurbHeight, lane = 6.17f;
            var camGo = new GameObject("ShotCamera") { hideFlags = HideFlags.DontSave };
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 900f;

            // Two stand-in people for scale, as in the reference shots.
            var player = Person(new Vector3(-59.3f, curb, lane + 0.45f), new Color(0.16f, 0.16f, 0.17f));
            var local = Person(new Vector3(-55.5f, curb, lane - 0.9f), new Color(0.38f, 0.38f, 0.40f));

            Shot(cam, new Vector3(-61.2f, 1.9f, lane - 0.2f), new Vector3(-40f, 1.3f, lane - 0.6f), Path.Combine(outDir, "warmup.png"));
            Shot(cam, new Vector3(-61.2f, 1.9f, lane - 0.2f), new Vector3(-40f, 1.3f, lane - 0.6f), Path.Combine(outDir, "01_walk_and_talk.png"));
            Shot(cam, new Vector3(20f, 1.7f, -lane + 0.5f), new Vector3(60f, 2.2f, -9f), Path.Combine(outDir, "02_library_side.png"));
            Shot(cam, new Vector3(-30f, 1.7f, 0f), new Vector3(40f, 2.5f, 0f), Path.Combine(outDir, "03_down_mill_street.png"));
            Shot(cam, new Vector3(-48f, 1.7f, -5.5f), new Vector3(-42f, 4.0f, 8f), Path.Combine(outDir, "04_lamplight_two_storeys.png"));
            var inside = root.Anchors.Find("diner_inside");
            var fryer = root.Anchors.Find("diner_kitchen");
            if (inside != null && fryer != null)
                Shot(cam, inside.position + new Vector3(3.5f, 1.7f, -0.6f), fryer.position + Vector3.up * 1.0f, Path.Combine(outDir, "05_diner_inside.png"));
            var desk = root.Anchors.Find("library");
            var libraryIn = root.Anchors.Find("library_inside");
            if (desk != null && libraryIn != null)
                Shot(cam, libraryIn.position + new Vector3(-3.5f, 1.7f, 0.5f), desk.position + Vector3.up * 1.0f, Path.Combine(outDir, "06_library_inside.png"));
            Shot(cam, new Vector3(2f, 1.7f, 12f), new Vector3(2f, 3f, 80f), Path.Combine(outDir, "07_up_court_street.png"));
            Shot(cam, new Vector3(-8f, 1.7f, 180f), new Vector3(20f, 2f, 235f), Path.Combine(outDir, "08_park_gate.png"));
            Shot(cam, new Vector3(-212.5f, 1.7f, 99f), new Vector3(-232f, 2.2f, 114f), Path.Combine(outDir, "09_rail_yard_gate.png"));
            Shot(cam, new Vector3(-228f, 1.7f, -2f), new Vector3(-262f, 2.5f, 1f), Path.Combine(outDir, "10_level_crossing.png"));
            Shot(cam, new Vector3(100f, 1.7f, -8f), new Vector3(104f, 2.5f, -60f), Path.Combine(outDir, "11_down_pell_street.png"));
            Shot(cam, new Vector3(-100f, 1.7f, -112f), new Vector3(-90f, 2.5f, -127f), Path.Combine(outDir, "12_sunnys.png"));
            Shot(cam, new Vector3(-190f, 1.7f, -4f), new Vector3(-197f, 3f, 8f), Path.Combine(outDir, "13_millrace.png"));
            Shot(cam, new Vector3(-20f, 1.7f, 276f), new Vector3(-60f, 8f, 300f), Path.Combine(outDir, "14_st_brigids.png"));
            Shot(cam, new Vector3(-40f, 70f, -110f), new Vector3(0f, 0f, 10f), Path.Combine(outDir, "15_core_from_above.png"));
            // The lie of the land: up Court Street to the ridge, down Pell Street, along the hillside, and from the lookout.
            Shot(cam, new Vector3(2f, 1.7f, -40f), new Vector3(2f, 6f, 160f), Path.Combine(outDir, "5_hill_up_court.png"));
            Shot(cam, new Vector3(104f, 1.7f, 20f), new Vector3(104f, -1f, -200f), Path.Combine(outDir, "5_hill_down_pell.png"));
            Shot(cam, new Vector3(104f, 1.8f, 276f), new Vector3(60f, -8f, 60f), Path.Combine(outDir, "5_hill_from_ridge.png"));
            Shot(cam, new Vector3(-214f, 1.7f, 150f), new Vector3(-104f, 10f, 230f), Path.Combine(outDir, "5_hill_from_depot.png"));
            Shot(cam, new Vector3(-150f, 1.7f, 0f), new Vector3(-60f, 4f, 0f), Path.Combine(outDir, "5_hill_mill_street_rise.png"));
            Shot(cam, new Vector3(150f, 42f, 20f), new Vector3(0f, 22f, 170f), Path.Combine(outDir, "5_hill_overview.png"));
            Shot(cam, new Vector3(-60f, 26f, 110f), new Vector3(2f, 28f, 200f), Path.Combine(outDir, "5_hill_court_from_side.png"));
            Shot(cam, new Vector3(-190f, 1.7f, -8f), new Vector3(-100f, 12f, 2f), Path.Combine(outDir, "5_hill_up_from_depot.png"));
            Shot(cam, new Vector3(-170f, 1.7f, -3f), new Vector3(-190f, 2.2f, 6f), Path.Combine(outDir, "29_millrace_front.png"));
            Shot(cam, new Vector3(-186f, 1.7f, -2f), new Vector3(-192f, 1.9f, 6f), Path.Combine(outDir, "30_millrace_window.png"));
            Shot(cam, new Vector3(-160f, 1.7f, 2f), new Vector3(-183f, 5f, 12f), Path.Combine(outDir, "31_millrace_wall.png"));
            var ld = root.Anchors.Find("laundromat_door");
            if (ld != null)
            {
                Shot(cam, ld.position + new Vector3(-7f, 4.4f, -0.4f), ld.position + new Vector3(14f, 4.6f, 0.2f), Path.Combine(outDir, "32_blade_from_west.png"));
                Shot(cam, ld.position + new Vector3(16f, 4.4f, -0.4f), ld.position + new Vector3(-14f, 4.6f, 0.2f), Path.Combine(outDir, "33_blade_from_east.png"));
            }
            foreach (string id in new[] { "hardware", "diner", "bodega", "dales_garage" })
            {
                var d2 = root.Anchors.Find(id + "_door");
                if (d2 != null) Shot(cam, d2.position + d2.forward * 9f + d2.right * 5f + Vector3.up * 1.8f, d2.position + Vector3.up * 3.2f, Path.Combine(outDir, "4_front_" + id + ".png"));
            }
            // Each back door: from the yard as you come up from the alley, and from inside on the way out to it.
            foreach (var place in root.Layout.Places)
            {
                if (place.BackDoor == null || string.IsNullOrEmpty(place.BackDoor.Id)) continue;
                var bdA = root.Anchors.Find(place.BackDoor.Id);
                if (bdA == null) continue;
                Vector3 backAt = bdA.position - bdA.forward * 1.7f;          // the anchor stands out in the yard, facing away from the door
                Shot(cam, bdA.position + bdA.forward * 8f + bdA.right * 2.5f + Vector3.up * 1.7f, backAt + Vector3.up * 1.6f, Path.Combine(outDir, "34_back_" + place.Id + "_yard.png"));
                var inRoom = root.Anchors.Find(place.Id + "_inside");
                if (inRoom != null)
                {
                    // The flats' back hall is narrow: from its inside anchor, looking down it to the door (from 0.45 of the way the camera stood in the jamb).
                    Vector3 fromIn = Vector3.Lerp(inRoom.position, backAt, place.Id == "flats_tyler" ? 0f : 0.45f) + Vector3.up * 1.65f;
                    Shot(cam, fromIn, backAt + Vector3.up * 1.2f, Path.Combine(outDir, "35_back_" + place.Id + "_inside.png"));
                }
            }
            // The kit's pieces in rows, each at yaw 0 and seen from in front (+Z), to check which way they face.
            if (root.Kit != null)
            {
                var line = new StringBuilder();
                int n = 0;
                var made = new System.Collections.Generic.List<GameObject>();
                foreach (var piece in root.Kit.Pieces)
                {
                    if (piece.Prefab == null || piece.Id == "car" || piece.Id == "bus" || piece.Id == "boxcar" || piece.Id.StartsWith("tree")) continue;
                    int row = n / 8, col = n % 8;
                    var go = UnityEngine.Object.Instantiate(piece.Prefab);
                    go.hideFlags = HideFlags.DontSave;
                    go.transform.position = new Vector3(col * 3f, 300f, row * 40f);
                    made.Add(go);
                    line.Append(col == 0 ? "\nrow " + row + ": " : ", ").Append(piece.Prefab.name);
                    n++;
                }
                for (int row = 0; row * 8 < n; row++)
                    Shot(cam, new Vector3(10.5f, 301.6f, row * 40f + 13f), new Vector3(10.5f, 300.9f, row * 40f), Path.Combine(outDir, "9_kit_row_" + row + ".png"));
                File.WriteAllText(Path.Combine(outDir, "kit_rows.txt"), line.ToString());
                foreach (var go in made) UnityEngine.Object.DestroyImmediate(go);
            }

            // The cars side by side, front and back, then close up where they stand.
            if (root.Kit != null)
            {
                var cars = new System.Collections.Generic.List<GameObject>();
                foreach (var piece in root.Kit.Pieces)
                {
                    if (piece.Prefab == null || piece.Id != "car") continue;
                    var go = UnityEngine.Object.Instantiate(piece.Prefab);
                    go.hideFlags = HideFlags.DontSave;
                    go.transform.position = new Vector3((cars.Count % 3) * 6.5f, 340f, (cars.Count / 3) * 6f);
                    go.transform.rotation = Quaternion.Euler(0, 35f, 0);
                    cars.Add(go);
                }
                Shot(cam, new Vector3(6.5f, 345f, 17f), new Vector3(6.5f, 340f, 2.5f), Path.Combine(outDir, "40_cars_a.png"));
                Shot(cam, new Vector3(6.5f, 345f, -11f), new Vector3(6.5f, 340f, 3f), Path.Combine(outDir, "40_cars_b.png"));
                foreach (var go in cars) UnityEngine.Object.DestroyImmediate(go);
                int near = 0, far = 0;
                var shown = new System.Collections.Generic.HashSet<string>();
                foreach (var lod in root.GetComponentsInChildren<LODGroup>())
                {
                    var levels = lod.GetLODs();
                    if (levels.Length < 2) continue;
                    foreach (var r in levels[0].renderers) near += (int)r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) / 3;
                    foreach (var r in levels[1].renderers) far += (int)r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) / 3;
                    var mesh = levels[0].renderers[0].GetComponent<MeshFilter>().sharedMesh.name;
                    var at = lod.transform;
                    var eye = at.position + at.right * 5f + at.forward * 4.5f + Vector3.up * 2.1f;
                    RaycastHit hit;
                    if (Physics.CheckSphere(eye, 0.4f)) continue;
                    if (Physics.Linecast(eye, at.position + Vector3.up * 0.7f, out hit) && !hit.transform.IsChildOf(at)) continue;
                    if (shown.Count < 6 && Mathf.Abs(at.position.x) < 190f && shown.Add(mesh))
                        Shot(cam, eye, at.position + Vector3.up * 0.7f, Path.Combine(outDir, "41_street_" + mesh + ".png"));
                }
                File.WriteAllText(Path.Combine(outDir, "cars.txt"), "all cars near: " + near + " triangles, all cars far: " + far);
            }

            // Every room, seen from just inside its door, then the places off the map.
            int shot = 17;
            foreach (string id in new[] { "laundromat", "hardware", "annex", "bodega", "bar", "dales_garage", "warehouse", "birchwood" })
            {
                Transform door = root.Anchors.Find(id + "_inside"), main = root.Anchors.Find(id);
                if (door == null || main == null) continue;
                Vector3 look = main.position - door.position; look.y = 0;
                Vector3 eye = door.position - look.normalized * 0.3f + Vector3.up * 1.75f;
                Shot(cam, eye, main.position + Vector3.up * 1.0f, Path.Combine(outDir, (shot++) + "_" + id + "_inside.png"));
            }
            var day = root.Anchors.Find("birchwood_dayroom");
            var tv = root.Anchors.Find("birchwood_tv");
            if (day != null && tv != null) Shot(cam, day.position + new Vector3(0, 1.7f, 0) - (tv.position - day.position).normalized * 3f, tv.position + Vector3.up, Path.Combine(outDir, (shot++) + "_birchwood_dayroom.png"));
            var bw = root.Anchors.Find("birchwood_stop");
            var bwDoor = root.Anchors.Find("birchwood_door");
            if (bw != null && bwDoor != null) Shot(cam, bw.position + new Vector3(-6f, 1.7f, -5f), bwDoor.position + Vector3.up * 2f, Path.Combine(outDir, (shot++) + "_birchwood_outside.png"));
            var seat = root.Anchors.Find("busroom_seat_2");
            var driver = root.Anchors.Find("busroom_driver");
            if (seat != null && driver != null) Shot(cam, seat.position + new Vector3(-0.3f, 1.25f, 0.3f), driver.position + Vector3.up * 1.1f, Path.Combine(outDir, (shot++) + "_bus_inside.png"));
            var busGo = root.GetComponentInChildren<TownBus>(true);
            if (busGo != null) Shot(cam, busGo.transform.position + busGo.transform.forward * 14f + busGo.transform.right * 7f + Vector3.up * 2.2f, busGo.transform.position + Vector3.up * 1.5f, Path.Combine(outDir, (shot++) + "_bus_at_stop.png"));
            if (busGo != null) Shot(cam, busGo.transform.position - busGo.transform.forward * 13f - busGo.transform.right * 8f + Vector3.up * 3f, busGo.transform.position + Vector3.up * 1.5f, Path.Combine(outDir, (shot++) + "_bus_behind.png"));

            // The whole town from straight above, without the fog, to hold against the plan's map.
            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;
            cam.orthographic = true;
            cam.orthographicSize = 430f;
            cam.farClipPlane = 1500f;
            cam.transform.position = new Vector3(-50f, 800f, -40f);
            cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Capture(cam, 1600, 1600, Path.Combine(outDir, "16_map.png"));
            RenderSettings.fog = fog;

            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(local);
            UnityEngine.Object.DestroyImmediate(camGo);
        }

        static GameObject Person(Vector3 feet, Color color)
        {
            feet.y += TownTerrain.Height(feet);
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.hideFlags = HideFlags.DontSave;
            go.transform.position = feet + Vector3.up * 0.89f;
            go.transform.localScale = new Vector3(0.5f, 0.89f, 0.5f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
            TownPalette.Flatten(mat);
            mat.SetColor("_BaseColor", color);
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        static void Shot(Camera cam, Vector3 from, Vector3 lookAt, string file)
        {
            // Views given as plain map positions were written for a flat town: stand them on the ground.
            if (from.y - TownTerrain.Height(from) < 0.5f) { from.y += TownTerrain.Height(from); lookAt.y += TownTerrain.Height(lookAt); }
            string moved = ClearCamera(cam, ref from, ref lookAt);
            if (moved.Length > 0) Debug.Log("Town shot " + Path.GetFileName(file) + moved);
            cam.transform.position = from;
            cam.transform.LookAt(lookAt);
            Capture(cam, 1376, 768, file);
        }

        /// <summary>
        /// The camera-clearance rule for every fixed shot (evaluations O and P: a camera in a door jamb, one inside a wedge,
        /// four framed on a pole): nothing may stand within 1 m of the lens, and no pole, post, trunk, sign or other
        /// standing thing may fill the middle of the frame within 10 m. Tested by rendering: the near test draws everything
        /// between 5 cm and 1 m and counts what is drawn; the middle test draws only the props (poles, signs, trees,
        /// posts) out to 10 m and counts how much of a band down the middle of the picture they cover. When the view
        /// fails, the camera and its aim slide together sideways, then back, half a metre to four metres, and the first
        /// clear place is taken. Returns what was done, empty when the view was clear where it stood.
        /// </summary>
        internal static string ClearCamera(Camera cam, ref Vector3 from, ref Vector3 at)
        {
            string why;
            if (ViewClear(cam, from, at, out why)) return "";
            var fwd = at - from; fwd.y = 0;
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            fwd.Normalize();
            var side = new Vector3(fwd.z, 0, -fwd.x);
            float[] sides = { 0.7f, -0.7f, 1.4f, -1.4f, 2.2f, -2.2f, 3f, -3f, 4f, -4f };
            float[] backs = { 0f, -1.5f, -3f, 1.5f };
            foreach (float b in backs)
                foreach (float s in sides)
                {
                    var off = side * s + fwd * b;
                    var f = from + off; var a = at + off;
                    float lift = TownTerrain.Height(f) - TownTerrain.Height(from);
                    if (Mathf.Abs(lift) > 1.5f) continue;                   // never up a bank or down a drop
                    f.y += lift; a.y += lift;
                    // Only where someone could stand: on the walks, the alley, the floor of the room (not over a fence
                    // into a yard, which is what a sideways step found in alley_core_n2w).
                    NavMeshHit stand;
                    if (!NavMesh.SamplePosition(f, out stand, 3.5f, NavMesh.AllAreas) || new Vector2(stand.position.x - f.x, stand.position.z - f.z).magnitude > 0.4f) continue;
                    // Not standing over a parked car's hood either.
                    bool byCar = false;
                    foreach (var c in Physics.OverlapSphere(f, 2.6f, ~0, QueryTriggerInteraction.Ignore)) if (c.name == "car" || c.transform.root.name == "car" || (c.transform.parent != null && c.transform.parent.name == "car")) byCar = true;
                    if (byCar) continue;
                    string w2;
                    if (!ViewClear(cam, f, a, out w2, true)) continue;          // a moved camera keeps a margin: the thing well out of the middle
                    from = f; at = a;
                    return string.Format(", {0}: moved {1:0.0} m to the side{2}", why, s, b != 0f ? string.Format(" and {0:0.0} m {1}", Mathf.Abs(b), b < 0 ? "back" : "on") : "");
                }
            return ", " + why + ": NO CLEAR PLACE within 4 m";
        }

        static readonly Color Clear0 = new Color(1f, 0f, 1f, 1f);

        static readonly HashSet<string> UprightNames = new HashSet<string> { "pole", "streetlight", "sign_post", "tree", "floodlight", "payphone", "newspaper_box", "Pier", "sign_pole", "light_pole", "flagpole" };

        static List<(string name, Vector3 pos, float radius)> _upright;
        static int _uprightScene;

        /// <summary>
        /// The town's standing pieces (poles, lights, sign posts, payphones, trees): every named piece with a renderer, and
        /// every pole, light and post the lots file stands in the streets and alleys, which may have been built into a
        /// merged chunk with no object of its own. Found once per built town; positions on the ground.
        /// </summary>
        static List<(string name, Vector3 pos, float radius)> UprightThings()
        {
            var root = UnityEngine.Object.FindAnyObjectByType<TownRoot>();
            int id = root != null ? root.transform.childCount * 7919 + root.GetHashCode() : 0;
            if (_upright != null && _uprightScene == id) return _upright;
            _upright = new List<(string, Vector3, float)>();
            _uprightScene = id;
            if (root == null) return _upright;
            foreach (var t in root.GetComponentsInChildren<Transform>())
            {
                if (!UprightNames.Contains(t.name)) continue;
                var rs = t.GetComponentsInChildren<Renderer>();
                if (rs.Length == 0) continue;
                var bb = rs[0].bounds; foreach (var r in rs) bb.Encapsulate(r.bounds);
                _upright.Add((t.name, bb.center, Mathf.Max(0.1f, Mathf.Min(bb.extents.x, bb.extents.z))));
            }
            var lots = root.Layout != null ? root.Layout.Lots : null;
            if (lots != null)
            {
                if (lots.Streets != null)
                    foreach (var th in lots.Streets.Things)
                        if (th.Kind == "pole" || th.Kind == "streetlight" || th.Kind == "sign_post" || th.Kind == "payphone" || th.Kind == "newspaper_box")
                            _upright.Add((th.Kind, new Vector3(th.X, 0, th.Z), th.Kind == "pole" ? 0.16f : 0.25f));
                foreach (var a in lots.Alleys)
                    if (a.Poles != null) foreach (var p in a.Poles) if (p != null && p.Length >= 2) _upright.Add(("pole", new Vector3(p[0], 0, p[1]), 0.16f));
                foreach (var t in lots.Trees)
                    if (!t.Woods && (t.Size == "big" || t.Size == "medium" || t.Size == "small")) _upright.Add(("tree", new Vector3(t.X, 0, t.Z), t.Size == "big" ? 0.35f : 0.15f));
            }
            return _upright;
        }

        /// <summary>A pole, a post, a sign, a trunk: something upright and slim, by its collider's shape or its name.</summary>
        static bool Upright(Collider c)
        {
            if (c is CapsuleCollider) return true;
            for (var t = c.transform; t != null && t.parent != null; t = t.parent) if (UprightNames.Contains(t.name)) return true;
            var b = c.bounds;
            return b.size.y > 1.4f && Mathf.Min(b.size.x, b.size.z) < 0.6f && Mathf.Max(b.size.x, b.size.z) < 2.2f;
        }

        /// <summary>True when nothing is within 1 m of the lens and no standing prop fills the middle of the frame.</summary>
        internal static bool ViewClear(Camera cam, Vector3 from, Vector3 at, out string why, bool strict = false)
        {
            why = "";
            // Inside something solid (a wall, a shed, a car): the inside of a shell draws nothing, so the pictures cannot tell.
            // The land and the floors are big; anything the lens is in is small.
            Physics.SyncTransforms();
            foreach (var c in Physics.OverlapSphere(from, 0.3f, ~0, QueryTriggerInteraction.Ignore))
            {
                var bs = c.bounds.size;
                if (bs.x > 60f || bs.z > 60f || c is MeshCollider || c is TerrainCollider) continue;
                why = "the lens is inside " + c.name;
                return false;
            }
            // Out of doors (nothing over the camera), the middle of the frame out to 10 m must not be a pole, a post, a
            // sign or a trunk: rays through a band down the middle, counting what they hit first that is thin and upright.
            bool outdoors = !Physics.Raycast(from, Vector3.up, 25f, ~0, QueryTriggerInteraction.Ignore);
            if (outdoors)
            {
                cam.transform.position = from; cam.transform.LookAt(at);
                float aspectWas = cam.aspect; cam.aspect = 1376f / 768f;
                int rays = 0, thin = 0; string what = null;
                // Across most of the width: an upright thing within 4 m anywhere there looms (evaluations O and P: the pole in
                // outer_east_fields, the sign post in town_rail_2); in the middle fifth, out to 10 m.
                var nearCols = new HashSet<int>();
                for (int ix = 0; ix < 15; ix++)
                    for (int iy = 0; iy < 8; iy++)
                    {
                        float vx = 0.12f + ix * 0.76f / 14f;
                        bool middle = vx >= 0.4f && vx <= 0.6f;
                        var ray = cam.ViewportPointToRay(new Vector3(vx, 0.3f + iy * 0.55f / 7f, 0f));
                        if (middle) rays++;
                        RaycastHit h;
                        if (!Physics.Raycast(ray, out h, 10f, ~0, QueryTriggerInteraction.Ignore)) continue;
                        if (!Upright(h.collider)) continue;
                        if (h.distance < 4f) { nearCols.Add(ix); what = h.collider.name; }
                        if (middle) { thin++; what = h.collider.name; }
                    }
                // Poles and signs that walkers pass through (no collider) are found by name: where each stands in the picture.
                foreach (var t in UprightThings())
                {
                    var foot = new Vector3(t.pos.x, from.y, t.pos.z);
                    float dist = Vector3.Distance(foot, from);
                    if (dist > 10f) continue;
                    var v = cam.WorldToViewportPoint(foot);
                    if (v.z <= 0.2f) continue;
                    float half = Mathf.Max(0.02f, t.radius / (v.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2f * cam.aspect));
                    // The middle fifth out to 10 m; the middle third out to 7 m (a pole at 40% and 5 m still reads as in the
                    // middle: town_loose_furnace); anywhere across the frame within 4 m.
                    float m1 = strict ? 0.36f : 0.42f, m2 = strict ? 0.26f : 0.33f;
                    bool inMiddle = (v.x + half > m1 && v.x - half < 1f - m1) || (dist < 7f && v.x + half > m2 && v.x - half < 1f - m2);
                    bool inFrame = strict ? v.x > -0.02f && v.x < 1.02f : v.x > 0.1f && v.x < 0.9f;
                    if ((inMiddle && dist < 10f) || (inFrame && dist < 4f)) { cam.aspect = aspectWas; why = string.Format("{0} stands {1:0.0} m off in the {2} of the frame", t.name, dist, inMiddle ? "middle" : "side"); return false; }
                }
                cam.aspect = aspectWas;
                if (thin > rays * 0.22f) { why = string.Format("{0} fills the middle of the frame ({1:0}%)", what ?? "a pole", thin * 100f / rays); return false; }
                if (nearCols.Count >= 1) { why = string.Format("{0} stands within 4 m in the frame", what ?? "a pole"); return false; }
            }
            var keepPos = cam.transform.position; var keepRot = cam.transform.rotation;
            float near = cam.nearClipPlane, far = cam.farClipPlane; var flags = cam.clearFlags; var bg = cam.backgroundColor; var target = cam.targetTexture;
            float aspect = cam.aspect;
            cam.transform.position = from; cam.transform.LookAt(at);
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Clear0;
            const int W = 160, H = 90;
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            bool fogOn = RenderSettings.fog;
            RenderSettings.fog = false;
            try
            {
                cam.targetTexture = rt;
                cam.aspect = 1376f / 768f;
                // Within a metre: everything.
                cam.nearClipPlane = 0.05f; cam.farClipPlane = 1.0f;
                float within = Coverage(cam, rt, tex, 0, W, 0, H);
                if (within > 0.02f) { why = string.Format("something within 1 m of the lens ({0:0}% of the frame)", within * 100f); return false; }
                // A wall or a fence a step away that fills a third of the picture is as bad.
                cam.farClipPlane = 2.2f;
                float wall = Coverage(cam, rt, tex, 0, W, (int)(H * 0.25f), H);
                if (wall > 0.33f) { why = string.Format("a wall fills {0:0}% of the frame within 2 m", wall * 100f); return false; }
                // A board on posts, a sign, a crate stack a few steps off standing in the middle of the picture (town_rail_2's
                // works signboard): anything within 4.5 m over the middle of the frame, above the ground.
                if (outdoors)
                {
                    cam.farClipPlane = 4.5f;
                    float mid = Coverage(cam, rt, tex, (int)(W * (strict ? 0.15f : 0.3f)), (int)(W * (strict ? 0.85f : 0.7f)), (int)(H * 0.32f), (int)(H * 0.95f));
                    if (mid > (strict ? 0.05f : 0.12f)) { why = string.Format("something within 4.5 m covers {0:0}% of the middle of the frame", mid * 100f); return false; }
                }
                return true;
            }
            finally
            {
                RenderSettings.fog = fogOn;
                cam.targetTexture = target; cam.nearClipPlane = near; cam.farClipPlane = far; cam.clearFlags = flags; cam.backgroundColor = bg; cam.aspect = aspect;
                cam.transform.position = keepPos; cam.transform.rotation = keepRot;
                rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(tex);
            }
        }

        /// <summary>The share of the given pixel box that the camera drew something in (not the clear colour).</summary>
        static float Coverage(Camera cam, RenderTexture rt, Texture2D tex, int x0, int x1, int y0, int y1)
        {
            cam.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
            RenderTexture.active = prev;
            int hit = 0, n = 0;
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    var c = tex.GetPixel(x, y); n++;
                    if (!(c.r > 0.95f && c.g < 0.05f && c.b > 0.95f)) hit++;
                }
            return n > 0 ? hit / (float)n : 0f;
        }

        internal static void Capture(Camera cam, int w, int h, string file)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            cam.targetTexture = null;
            File.WriteAllBytes(file, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }

        internal static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return null;
        }

        static void Finish(int code)
        {
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }
    }
}
