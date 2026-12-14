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
    /// Pictures of the locals' homes from inside: every room from two corners, the street door from inside, and the
    /// front from across the street, at noon and at night. For checking a home laid out in Data/town/homes/.
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.EditorTools.HomeShots.Run -homes flats_tyler -homeOut Logs/homes
    /// Leave out -homes for every home that has a file. Optional: -homeTimes 12:00,20:00
    /// The plan drawing (Tools/Town/home_plan.py) is quicker for layout; this is for how it looks and is lit.
    /// </summary>
    public static class HomeShots
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";

        [MenuItem("November Forever/Town/Home Shots")]
        public static void Run()
        {
            int code = 1;
            GameObject camGo = null, driver = null;
            try
            {
                string outDir = Arg("-homeOut") ?? "Logs/homes";
                string[] times = (Arg("-homeTimes") ?? "12:00,20:00").Split(',');
                Directory.CreateDirectory(outDir);
                var homes = new List<string>();
                if (Arg("-homes") != null) homes.AddRange(Arg("-homes").Split(','));
                else
                    foreach (var f in Directory.GetFiles(HomePlan.Folder, "*.json"))
                        if (!Path.GetFileName(f).StartsWith("_")) homes.Add(Path.GetFileNameWithoutExtension(f));

                var data = Daylight.Load(Path.Combine(Application.streamingAssetsPath, "Data"));
                if (data == null) throw new Exception("No daylight.json in StreamingAssets/Data");
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                root.Build();
                Physics.SyncTransforms();
                var anchors = root.Anchors;

                camGo = new GameObject("HomeCamera") { hideFlags = HideFlags.DontSave };
                var cam = camGo.AddComponent<Camera>();
                cam.fieldOfView = 75f;
                cam.nearClipPlane = 0.03f;
                cam.farClipPlane = 400f;
                driver = new GameObject("DayNight") { hideFlags = HideFlags.DontSave };
                var dayNight = driver.AddComponent<DayNight>();
                dayNight.Init(data, () => 12 * 60, cam, anchors.transform);
                dayNight.ApplyAt(12 * 60);
                Capture(cam, 640, 360, Path.Combine(outDir, "warmup.png"));
                File.Delete(Path.Combine(outDir, "warmup.png"));

                var log = new System.Text.StringBuilder();
                foreach (var id in homes)
                {
                    var plan = HomePlan.For(id.Trim());
                    if (plan == null) { log.AppendLine(id + ": no home file"); continue; }
                    int shots = 0;
                    foreach (var t in times)
                    {
                        int minute = TimeUtil.ParseHm(t.Trim());
                        if (minute < 0) continue;
                        string stamp = t.Trim().Replace(":", "");
                        dayNight.ApplyAt(minute);
                        foreach (var r in plan.Rooms)
                        {
                            var a = anchors.Find(id + "_room_" + r.Id);
                            if (a == null) { log.AppendLine(id + ": room " + r.Id + " has no anchor (is the place enterable with interior home?)"); continue; }
                            // File +x is the anchor's -right, file +z its -forward (the anchor faces the street).
                            float w = r.X[1] - r.X[0], d = r.Z[1] - r.Z[0];
                            Vector3 Fx = -a.right, Fz = -a.forward;
                            float ex = Mathf.Max(0.1f, w * 0.5f - 0.4f), ez = Mathf.Max(0.1f, d * 0.5f - 0.4f);
                            float eyeY = r.Stair != null ? 1.75f : 1.6f;
                            foreach (int corner in new[] { 0, 1 })
                            {
                                if (r.Stair != null && corner == 1) continue;       // the far end of a stair room is inside the stairs
                                float s = corner == 0 ? -1f : 1f;
                                var eye = a.position + Fx * (s * ex) + Fz * (s * ez) + Vector3.up * eyeY;
                                var look = a.position - Fx * (s * ex) - Fz * (s * ez) + Vector3.up * 0.9f;
                                if (r.Stair != null && corner == 0) look += Vector3.up * 2.2f;          // up the stairs
                                cam.transform.position = eye;
                                cam.transform.LookAt(look);
                                Capture(cam, 1280, 720, Path.Combine(outDir, id + "_" + stamp + "_" + r.Id + "_" + corner + ".png"));
                                shots++;
                            }
                        }
                        var inside = anchors.Find(id + "_inside");
                        var door = anchors.Find(id + "_door");
                        if (door != null && inside != null)
                        {
                            Vector3 into = inside.position - door.position; into.y = 0; into.Normalize();
                            var side = Vector3.Cross(Vector3.up, into);
                            cam.transform.position = door.position - into * 9f + side * 3f + Vector3.up * 2.2f;
                            cam.transform.LookAt(door.position + into * 2f + Vector3.up * 3.5f);
                            Capture(cam, 1280, 720, Path.Combine(outDir, id + "_" + stamp + "_front.png"));
                            cam.transform.position = inside.position + into * 0.6f + Vector3.up * 1.6f;
                            cam.transform.LookAt(door.position + Vector3.up * 1.2f);
                            Capture(cam, 1280, 720, Path.Combine(outDir, id + "_" + stamp + "_doorway.png"));
                            shots += 2;
                        }
                    }
                    foreach (var who in plan.Who)
                        if (anchors.Find("home_" + who) == null && plan.Spots.ContainsKey(who)) log.AppendLine(id + ": no anchor for home_" + who);
                    log.AppendLine(id + ": " + plan.Rooms.Count + " rooms, " + plan.Things.Count + " things, " + shots + " shots");
                }
                File.WriteAllText(Path.Combine(outDir, "homes.txt"), log.ToString());
                Debug.Log("[homes] " + log);
                code = 0;
            }
            catch (Exception e) { Debug.LogError("[homes] Home shots failed. " + e); }
            if (driver != null) { var dn = driver.GetComponent<DayNight>(); if (dn != null) dn.RestoreGlass(); UnityEngine.Object.DestroyImmediate(driver); }
            if (camGo != null) UnityEngine.Object.DestroyImmediate(camGo);
            var lights = GameObject.Find("NightLights");
            if (lights != null) UnityEngine.Object.DestroyImmediate(lights);
            if (Application.isBatchMode) EditorApplication.Exit(code);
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
