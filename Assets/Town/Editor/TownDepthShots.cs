using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Surface depth compared: the same cameras with depth off, normal maps only, one-step parallax and parallax occlusion,
    /// and how long a frame takes in each.
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownDepthShots.Shoot -depthOut Logs/depth
    /// Writes <shot>_<mode>.png and timing.txt. Tools/Town/depth_sheet.py lays them out side by side.
    /// </summary>
    public static class TownDepthShots
    {
        static readonly TownPalette.DepthMode[] Modes =
            { TownPalette.DepthMode.Off, TownPalette.DepthMode.Normals, TownPalette.DepthMode.Offset, TownPalette.DepthMode.Occlusion };

        struct Shot { public string Name; public Vector3 From, At; }

        public static void Shoot()
        {
            int code = 1;
            try
            {
                string outDir = TownBatch.Arg("-depthOut") ?? "Logs/depth";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene("Assets/Town/Scenes/CoreStrip.unity", OpenSceneMode.Single);
                var root = UnityEngine.Object.FindAnyObjectByType<TownRoot>();
                root.Build();
                Physics.SyncTransforms();
                var anchors = root.Anchors;   // built DontSave, which FindAnyObjectByType does not see
                var cam = new GameObject("DepthCamera") { hideFlags = HideFlags.DontSave }.AddComponent<Camera>();
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 900f;
                cam.fieldOfView = 55f;

                var shots = new List<Shot>();
                AddFacade(shots, anchors, "diner", "street_diner");
                AddFacade(shots, anchors, "library", "street_library");
                AddFacade(shots, anchors, "sam_house", "house_siding");
                AddFacade(shots, anchors, "hardware", "street_hardware");
                AddRoom(shots, anchors, "diner", "floor_diner");
                AddRoom(shots, anchors, "library", "floor_library");
                AddRoom(shots, anchors, "laundromat", "floor_laundromat");

                // The first picture of a batch run can come out before everything is ready.
                TownBatch.Capture(cam, 320, 180, Path.Combine(outDir, "warmup.png"));
                foreach (var s in shots)
                    foreach (var mode in Modes)
                    {
                        TownPalette.Depth = mode;
                        Place(cam, s);
                        TownBatch.Capture(cam, 1280, 720, Path.Combine(outDir, s.Name + "_" + mode.ToString().ToLowerInvariant() + ".png"));
                    }

                File.WriteAllText(Path.Combine(outDir, "timing.txt"), Timing(cam, shots));
                TownPalette.Depth = TownPalette.DepthMode.Occlusion;
                code = 0;
            }
            catch (Exception e) { Debug.LogError("Town depth: failed. " + e); }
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

        /// <summary>Standing on the sidewalk beside the door, looking along the front: wall, sidewalk and road at low angles.</summary>
        static void AddFacade(List<Shot> shots, TownAnchors anchors, string id, string name)
        {
            var door = anchors.Find(id + "_door");
            if (door == null) { Debug.LogWarning("Town depth: no anchor " + id + "_door"); return; }
            var inward = IntoBuilding(door);
            var along = Vector3.Cross(Vector3.up, inward).normalized;
            var eye = door.position - inward * 0.9f - along * 3f + Vector3.up * 1.65f;
            shots.Add(new Shot { Name = name, From = eye, At = eye + along * 10f + inward * 1.4f - Vector3.up * 2.2f });
        }

        /// <summary>Just inside the room, looking across the floor.</summary>
        static void AddRoom(List<Shot> shots, TownAnchors anchors, string id, string name)
        {
            var inside = anchors.Find(id + "_inside");
            if (inside == null) { Debug.LogWarning("Town depth: no anchor " + id + "_inside"); return; }
            var eye = inside.position + Vector3.up * 1.6f;
            shots.Add(new Shot { Name = name, From = eye, At = eye + inside.forward * 4f - Vector3.up * 1.8f });
        }

        static void Place(Camera cam, Shot s)
        {
            cam.transform.position = s.From;
            cam.transform.LookAt(s.At);
        }

        /// <summary>
        /// Milliseconds a frame at 1920 by 1080, rendered off screen, for each mode, averaged over every shot.
        /// Modes take turns, several rounds, so warm-up and clocks hit them all alike. The GPU is waited for each round.
        /// </summary>
        static string Timing(Camera cam, List<Shot> shots)
        {
            const int frames = 60, rounds = 4;
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            var one = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            cam.targetTexture = rt;
            var ms = new Dictionary<TownPalette.DepthMode, List<double>>();
            foreach (var m in Modes) ms[m] = new List<double>();
            var sb = new StringBuilder();
            sb.AppendLine("Surface depth timing: ms per frame at 1920x1080, off screen, " + SystemInfo.graphicsDeviceName);
            sb.AppendLine("shots: " + string.Join(", ", shots.ConvertAll(s => s.Name)));
            for (int r = 0; r < rounds + 1; r++)
                foreach (var mode in Modes)
                {
                    TownPalette.Depth = mode;
                    double total = 0;
                    foreach (var s in shots)
                    {
                        Place(cam, s);
                        Sync(rt, one);
                        var sw = Stopwatch.StartNew();
                        for (int i = 0; i < frames; i++) cam.Render();
                        Sync(rt, one);
                        total += sw.Elapsed.TotalMilliseconds / frames;
                    }
                    if (r > 0) ms[mode].Add(total / shots.Count);   // round 0 is warm-up
                }
            double baseMs = Median(ms[TownPalette.DepthMode.Off]);
            foreach (var mode in Modes)
            {
                double med = Median(ms[mode]);
                sb.AppendLine(string.Format("{0,-10} {1,6:0.00} ms  ({2:+0.00;-0.00;0.00} ms vs off)   rounds: {3}",
                    mode, med, med - baseMs, string.Join(" ", ms[mode].ConvertAll(x => x.ToString("0.00")))));
            }
            cam.targetTexture = null;
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(one);
            Debug.Log(sb.ToString());
            return sb.ToString();
        }

        /// <summary>Reading back one pixel makes the CPU wait for the GPU to finish what it was given.</summary>
        static void Sync(RenderTexture rt, Texture2D one)
        {
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0, false);
            RenderTexture.active = prev;
        }

        static double Median(List<double> v)
        {
            var s = new List<double>(v); s.Sort();
            return s.Count == 0 ? 0 : s.Count % 2 == 1 ? s[s.Count / 2] : (s[s.Count / 2 - 1] + s[s.Count / 2]) * 0.5;
        }
    }
}
