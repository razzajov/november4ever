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

        static readonly string[] RequiredAnchors =
        {
            "diner", "diner_door", "library", "library_door", "bench", "bus_stop", "laundromat_door",
            "flats_tyler_door", "flats_elena_door", "player_home_door", "player_spawn", "library_table", "library_table_b",
        };

        [MenuItem("November Forever/Town/Rebuild Street In Open Scene")]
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

                bool ok = true;
                foreach (var id in RequiredAnchors)
                {
                    var t = root.Anchors.Find(id);
                    if (t == null) { report.AppendLine("MISSING anchor " + id); ok = false; continue; }
                    NavMeshHit hit;
                    bool on = NavMesh.SamplePosition(t.position, out hit, 0.6f, NavMesh.AllAreas);
                    report.AppendLine(string.Format("anchor {0,-18} at ({1,7:0.0},{2,5:0.00},{3,7:0.0})  navmesh {4}", id, t.position.x, t.position.y, t.position.z, on ? "ok, off by " + Vector3.Distance(hit.position, t.position).ToString("0.00") + " m" : "NOT ON NAVMESH"));
                    if (!on) ok = false;
                }
                var from = root.Anchors.Find("diner");
                if (from != null)
                {
                    foreach (var id in RequiredAnchors)
                    {
                        var to = root.Anchors.Find(id);
                        if (to == null || to == from) continue;
                        var path = new NavMeshPath();
                        NavMesh.CalculatePath(from.position, to.position, NavMesh.AllAreas, path);
                        float length = 0;
                        for (int i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
                        bool complete = path.status == NavMeshPathStatus.PathComplete;
                        report.AppendLine(string.Format("path diner -> {0,-18} {1,-12} {2,6:0.0} m, about {3:0} s on foot", id, path.status, length, length / 1.4f));
                        if (!complete) ok = false;
                    }
                }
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

        static void Shots(TownRoot root, string outDir)
        {
            var layout = root.Layout;
            float lane = layout.LaneZ("north");
            var camGo = new GameObject("ShotCamera") { hideFlags = HideFlags.DontSave };
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 600f;

            // Two stand-in people for scale, as in the reference shots.
            var player = Person(new Vector3(-59.3f, layout.Street.CurbHeight, lane + 0.45f), new Color(0.16f, 0.16f, 0.17f));
            var local = Person(new Vector3(-55.5f, layout.Street.CurbHeight, lane - 0.9f), new Color(0.38f, 0.38f, 0.40f));

            Shot(cam, new Vector3(-61.2f, 1.9f, lane - 0.2f), new Vector3(-40f, 1.3f, lane - 0.6f), Path.Combine(outDir, "warmup.png"));
            Shot(cam, new Vector3(-61.2f, 1.9f, lane - 0.2f), new Vector3(-40f, 1.3f, lane - 0.6f), Path.Combine(outDir, "01_walk_and_talk.png"));
            Shot(cam, new Vector3(20f, 1.7f, -layout.LaneZ("north") + 0.5f), new Vector3(60f, 2.2f, -9f), Path.Combine(outDir, "02_library_side.png"));
            Shot(cam, new Vector3(-30f, 1.7f, 0f), new Vector3(40f, 2.5f, 0f), Path.Combine(outDir, "03_down_the_road.png"));
            Shot(cam, new Vector3(-10f, 38f, -46f), new Vector3(0f, 0f, 2f), Path.Combine(outDir, "04_overview.png"));
            var inside = root.Anchors.Find("diner_inside");
            var fryer = root.Anchors.Find("diner");
            if (inside != null && fryer != null)
                Shot(cam, inside.position + new Vector3(3.5f, 1.7f, -0.6f), fryer.position + Vector3.up * 1.0f, Path.Combine(outDir, "05_diner_inside.png"));
            var desk = root.Anchors.Find("library");
            var libraryIn = root.Anchors.Find("library_inside");
            if (desk != null && libraryIn != null)
                Shot(cam, libraryIn.position + new Vector3(-3.5f, 1.7f, 0.5f), desk.position + Vector3.up * 1.0f, Path.Combine(outDir, "06_library_inside.png"));

            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(local);
            UnityEngine.Object.DestroyImmediate(camGo);
        }

        static GameObject Person(Vector3 feet, Color color)
        {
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
            const int w = 1376, h = 768;
            cam.transform.position = from;
            cam.transform.LookAt(lookAt);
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

        static string Arg(string name)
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
