using System;
using System.Collections.Generic;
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
    /// Every room people can walk into, from just inside its door, at noon and at night; and each shop front
    /// from across the pavement at night, to see the light spill out. For judging the interior lighting.
    /// Unity -batchmode -projectPath . -executeMethod NovemberForever.EditorTools.InteriorShots.Run -interiorOut Logs/interiors
    /// Optional: -interiorTimes 12:00,20:00
    /// </summary>
    public static class InteriorShots
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";

        [MenuItem("November Forever/Town/Interior Light Shots")]
        public static void Run()
        {
            int code = 1;
            GameObject camGo = null, driver = null;
            try
            {
                string outDir = Arg("-interiorOut") ?? "Logs/interiors";
                string[] times = (Arg("-interiorTimes") ?? "12:00,20:00").Split(',');
                Directory.CreateDirectory(outDir);
                var data = Daylight.Load(Path.Combine(Application.streamingAssetsPath, "Data"));
                if (data == null) throw new Exception("No daylight.json in StreamingAssets/Data");

                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                root.Build();
                Physics.SyncTransforms();
                var anchors = root.Anchors;

                camGo = new GameObject("InteriorCamera") { hideFlags = HideFlags.DontSave };
                var cam = camGo.AddComponent<Camera>();
                cam.fieldOfView = 68f;
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 400f;

                driver = new GameObject("DayNight") { hideFlags = HideFlags.DontSave };
                var dayNight = driver.AddComponent<DayNight>();
                dayNight.Init(data, () => 12 * 60, cam, anchors.transform);

                var ids = new List<string>();
                foreach (Transform a in anchors.transform)
                    if (a.name.EndsWith("_inside")) ids.Add(a.name.Substring(0, a.name.Length - "_inside".Length));
                ids.Sort(StringComparer.Ordinal);

                // The first render after a build can come out with textures still missing: throw one away.
                dayNight.ApplyAt(12 * 60);
                Capture(cam, 640, 360, Path.Combine(outDir, "warmup.png"));
                File.Delete(Path.Combine(outDir, "warmup.png"));

                foreach (var t in times)
                {
                    int minute = TimeUtil.ParseHm(t.Trim());
                    if (minute < 0) continue;
                    string stamp = t.Trim().Replace(":", "");
                    foreach (var id in ids)
                    {
                        var inside = anchors.Find(id + "_inside");
                        var eye = inside.position + Vector3.up * 1.65f - inside.forward * 0.4f;
                        cam.transform.position = eye;
                        cam.transform.LookAt(eye + inside.forward * 5f + Vector3.down * 1.1f);
                        dayNight.ApplyAt(minute);
                        Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + id + "_inside.png"));

                        var door = anchors.Find(id + "_door");
                        if (door == null || minute > 7 * 60 && minute < 16 * 60) continue;
                        var into = IntoBuilding(door);
                        var front = door.position - into * 7f + Vector3.up * 1.7f + Vector3.Cross(Vector3.up, into) * 2.5f;
                        cam.transform.position = front;
                        cam.transform.LookAt(door.position + into * 1.5f + Vector3.up * 1.2f);
                        dayNight.ApplyAt(minute);
                        Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + id + "_front.png"));
                    }
                }
                Debug.Log("[light] Interior shots of " + ids.Count + " rooms written to " + outDir);
                code = 0;
            }
            catch (Exception e)
            {
                Debug.LogError("[light] Interior shots failed. " + e);
            }
            if (driver != null) { var dn = driver.GetComponent<DayNight>(); if (dn != null) dn.RestoreGlass(); UnityEngine.Object.DestroyImmediate(driver); }
            if (camGo != null) UnityEngine.Object.DestroyImmediate(camGo);
            var lights = GameObject.Find("NightLights");
            if (lights != null) UnityEngine.Object.DestroyImmediate(lights);
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        /// <summary>Which way from a door anchor the building is: the side a short ray hits.</summary>
        static Vector3 IntoBuilding(Transform door)
        {
            var from = door.position + Vector3.up * 1.4f;
            foreach (var d in new[] { door.forward, -door.forward, door.right, -door.right })
                if (Physics.Raycast(from, d, 6f)) return d;
            return door.forward;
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
            UnityEngine.Object.DestroyImmediate(rt);
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}
