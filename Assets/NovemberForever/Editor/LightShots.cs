using System;
using System.IO;
using NovemberForever.Game;
using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.EditorTools
{
    /// <summary>
    /// Pictures of the town at several times of day, to judge the light without playing.
    /// Unity -batchmode -projectPath . -executeMethod NovemberForever.EditorTools.LightShots.Run -lightOut Logs/light
    /// Optional: -lightTimes 07:15,12:00,16:50,17:30,20:00,02:00
    /// </summary>
    public static class LightShots
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";

        [MenuItem("November Forever/Town/Light Shots Through The Day")]
        public static void Run()
        {
            int code = 1;
            GameObject camGo = null, driver = null;
            try
            {
                string outDir = Arg("-lightOut") ?? "Logs/light";
                string[] times = (Arg("-lightTimes") ?? "07:15,12:00,16:50,17:30,20:00,02:00").Split(',');
                Directory.CreateDirectory(outDir);
                var data = Daylight.Load(Path.Combine(Application.streamingAssetsPath, "Data"));
                if (data == null) throw new Exception("No daylight.json in StreamingAssets/Data");

                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                root.Build();

                camGo = new GameObject("LightCamera") { hideFlags = HideFlags.DontSave };
                var cam = camGo.AddComponent<Camera>();
                cam.fieldOfView = 58f;
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 400f;

                driver = new GameObject("DayNight") { hideFlags = HideFlags.DontSave };
                var dayNight = driver.AddComponent<DayNight>();
                dayNight.Init(data, () => 12 * 60, cam, root.Anchors.transform);

                var views = new[]
                {
                    new View("mill_street", new Vector3(-61.2f, 1.9f, 5.97f), new Vector3(-40f, 1.3f, 5.57f)),
                    new View("lamplight", new Vector3(-48f, 1.7f, -5.5f), new Vector3(-42f, 4.0f, 8f)),
                    new View("down_mill_street", new Vector3(-30f, 1.7f, 0f), new Vector3(40f, 2.5f, 0f)),
                    new View("court_street", new Vector3(2f, 1.7f, 12f), new Vector3(2f, 3f, 80f)),
                    new View("sunnys", new Vector3(-100f, 1.7f, -112f), new Vector3(-90f, 2.5f, -127f)),
                    new View("millrace", new Vector3(-170f, 1.7f, -3f), new Vector3(-190f, 2.2f, 6f)),
                };
                var inside = root.Anchors.Find("diner_inside");
                var fryer = root.Anchors.Find("diner");

                // The first render after a build can come out with textures still missing: throw one away.
                Place(cam, views[0].From, views[0].To);
                dayNight.ApplyAt(12 * 60);
                Capture(cam, 1376, 768, Path.Combine(outDir, "warmup.png"));
                File.Delete(Path.Combine(outDir, "warmup.png"));

                foreach (var t in times)
                {
                    int minute = TimeUtil.ParseHm(t.Trim());
                    if (minute < 0) continue;
                    string stamp = t.Trim().Replace(":", "");
                    foreach (var v in views)
                    {
                        Place(cam, v.From, v.To);
                        dayNight.ApplyAt(minute);
                        Capture(cam, 1376, 768, Path.Combine(outDir, stamp + "_" + v.Name + ".png"));
                    }
                    if (inside != null && fryer != null)
                    {
                        cam.transform.position = inside.position + new Vector3(3.5f, 1.7f, -0.6f);
                        cam.transform.LookAt(fryer.position + Vector3.up);
                        dayNight.ApplyAt(minute);
                        Capture(cam, 1376, 768, Path.Combine(outDir, stamp + "_diner_inside.png"));
                    }
                }
                Debug.Log("[light] Shots written to " + outDir);
                code = 0;
            }
            catch (Exception e)
            {
                Debug.LogError("[light] Shots failed. " + e);
            }
            // OnDisable does not run for this component in the editor, so put the shared materials back by hand.
            if (driver != null) { var dn = driver.GetComponent<DayNight>(); if (dn != null) dn.RestoreGlass(); UnityEngine.Object.DestroyImmediate(driver); }
            if (camGo != null) UnityEngine.Object.DestroyImmediate(camGo);
            var lights = GameObject.Find("NightLights");
            if (lights != null) UnityEngine.Object.DestroyImmediate(lights);
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        struct View
        {
            public string Name; public Vector3 From, To;
            public View(string name, Vector3 from, Vector3 to) { Name = name; From = from; To = to; }
        }

        static void Place(Camera cam, Vector3 from, Vector3 to)
        {
            // Views are plain map positions: stand them on the hills.
            from.y += TownTerrain.Height(from);
            to.y += TownTerrain.Height(to);
            cam.transform.position = from;
            cam.transform.LookAt(to);
        }

        static void Capture(Camera cam, int w, int h, string file)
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
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
