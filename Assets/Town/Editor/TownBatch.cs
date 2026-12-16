using System;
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
                    Vector3 fromIn = Vector3.Lerp(inRoom.position, backAt, 0.45f) + Vector3.up * 1.65f;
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
            cam.transform.position = from;
            cam.transform.LookAt(lookAt);
            Capture(cam, 1376, 768, file);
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
