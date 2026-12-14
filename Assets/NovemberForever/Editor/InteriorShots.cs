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

        /// <summary>
        /// The interior playbook's own shots of named places, for judging a base interior (stage 1):
        /// Unity -batchmode -projectPath . -executeMethod NovemberForever.EditorTools.InteriorShots.Places -interiorOut Logs/interiors_base -interiorPlaces laundromat,hardware
        /// For each place and time (-interiorTimes, default 12:00,20:00): from the door; from every anchor of the place
        /// standing and seated, looking the way the anchor faces; the over-the-shoulder camera behind each anchor, with a
        /// note when it has had to come in because a wall or a fitting was in the way; the back door from inside and from
        /// the yard; and the front from across the pavement. A text file lists the anchors and the camera checks.
        /// </summary>
        [MenuItem("November Forever/Town/Interior Base Shots")]
        public static void Places()
        {
            int code = 1;
            GameObject camGo = null, driver = null;
            try
            {
                string outDir = Arg("-interiorOut") ?? "Logs/interiors_base";
                string[] times = (Arg("-interiorTimes") ?? "12:00,20:00").Split(',');
                string[] places = (Arg("-interiorPlaces") ?? "laundromat,hardware").Split(',');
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
                cam.fieldOfView = 68f; cam.nearClipPlane = 0.05f; cam.farClipPlane = 400f;
                driver = new GameObject("DayNight") { hideFlags = HideFlags.DontSave };
                var dayNight = driver.AddComponent<DayNight>();
                dayNight.Init(data, () => 12 * 60, cam, anchors.transform);
                dayNight.ApplyAt(12 * 60);
                Capture(cam, 640, 360, Path.Combine(outDir, "warmup.png"));
                File.Delete(Path.Combine(outDir, "warmup.png"));
                var doors = root.GetComponentsInChildren<TownDoor>(true);
                var log = new System.Text.StringBuilder();

                foreach (var raw in places)
                {
                    string id = raw.Trim();
                    var mine = new List<Transform>();
                    foreach (Transform a in anchors.transform)
                        if ((a.name == id || a.name.StartsWith(id + "_")) && !a.name.EndsWith("_door")) mine.Add(a);
                    mine.Sort((u, v) => string.CompareOrdinal(u.name, v.name));
                    TownDoor back = null;
                    foreach (var d in doors) if (d.Back && d.Place == id) back = d;
                    log.AppendLine(id + ": " + mine.Count + " anchors" + (back != null ? ", back door at " + back.transform.position.ToString("0.0") : ", no back door"));

                    // Inside doors held open in hours stand open, as they do in play once the doors' Update runs.
                    foreach (var d in doors)
                        if (!d.Back && d.Propped && (d.Place == id || d.transform.parent != null && d.transform.parent.name == "Place_" + id)) d.Pose(100f);
                    Physics.SyncTransforms();

                    // The over-the-shoulder camera, checked once: 2.4 m behind and 0.5 m to the right at 1.9 m, pulled in
                    // to just short of whatever is between it and the head.
                    var ots = new Dictionary<string, Vector3>();
                    foreach (var a in mine)
                    {
                        var head = a.position + Vector3.up * 1.6f;
                        var want = a.position - a.forward * 2.4f + a.right * 0.5f + Vector3.up * 1.9f;
                        var to = want - head;
                        RaycastHit hit;
                        string note = "clear";
                        var at = want;
                        if (Physics.Raycast(head, to.normalized, out hit, to.magnitude))
                        {
                            at = head + to.normalized * Mathf.Max(0.3f, hit.distance - 0.2f);
                            note = "pulled in to " + hit.distance.ToString("0.00") + " m by " + hit.collider.name;
                        }
                        ots[a.name] = at;
                        log.AppendLine("  " + a.name + " at " + a.position.ToString("0.0") + " facing " + a.eulerAngles.y.ToString("0") + ": camera " + note);
                    }

                    foreach (var t in times)
                    {
                        int minute = TimeUtil.ParseHm(t.Trim());
                        if (minute < 0) continue;
                        string stamp = t.Trim().Replace(":", "");
                        dayNight.ApplyAt(minute);
                        foreach (var a in mine)
                        {
                            foreach (var eye in new[] { 1.6f, 1.15f })
                            {
                                var from = a.position + Vector3.up * eye - a.forward * 0.15f;
                                cam.transform.position = from;
                                cam.transform.LookAt(from + a.forward * 4f + Vector3.down * (eye - 1.0f));
                                dayNight.ApplyAt(minute);
                                Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + a.name + (eye > 1.3f ? "_stand" : "_seat") + ".png"));
                            }
                            cam.transform.position = ots[a.name];
                            cam.transform.LookAt(a.position + a.forward * 3f + Vector3.up * 1.2f);
                            dayNight.ApplyAt(minute);
                            Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + a.name + "_ots.png"));
                        }
                        if (back != null)
                        {
                            var bt = back.transform;
                            back.Pose(100f);
                            cam.transform.position = bt.TransformPoint(new Vector3(0.6f, 1.6f, -3.0f));
                            cam.transform.LookAt(bt.TransformPoint(new Vector3(0, 1.2f, 0)));
                            dayNight.ApplyAt(minute);
                            Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + id + "_back_inside.png"));
                            back.Pose(0f);          // shut, so the open leaf is not in the way of the views along the back wall
                            foreach (var side in new[] { -1f, 1f })
                            {
                                // Further into the room and angled back at the wall, so a window in it is seen
                                // nearly face on; skipped when something solid is right in front of the lens.
                                // Tried from deepest to shallowest, so a narrow corridor still gets a shot.
                                Vector3 bFrom = Vector3.zero, bAt = bt.TransformPoint(new Vector3(side * 4f, 1.4f, -0.3f));
                                string why = null;
                                foreach (float depth in new[] { -2.2f, -1.6f, -1.15f, -0.85f })
                                {
                                    bFrom = bt.TransformPoint(new Vector3(side * 0.4f, 1.6f, depth));
                                    var inside = Physics.OverlapSphere(bFrom, 0.12f);
                                    if (inside.Length > 0) { why = "inside " + inside[0].name + " at " + depth.ToString("0.00"); continue; }
                                    if (Physics.Raycast(bFrom, (bAt - bFrom).normalized, out var bHit, 1.8f)) { why = bHit.collider.name + " " + bHit.distance.ToString("0.00") + " m from the lens at " + depth.ToString("0.00"); continue; }
                                    why = null;
                                    break;
                                }
                                if (why != null)
                                {
                                    log.AppendLine("  behind_" + (side < 0 ? "a" : "b") + ": skipped, " + why);
                                    continue;
                                }
                                cam.transform.position = bFrom;
                                cam.transform.LookAt(bAt);
                                dayNight.ApplyAt(minute);
                                Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + id + "_behind_" + (side < 0 ? "a" : "b") + ".png"));
                            }
                            cam.transform.position = bt.TransformPoint(new Vector3(1.5f, 1.7f, 7.5f));
                            cam.transform.LookAt(bt.TransformPoint(new Vector3(0, 1.6f, 0)));
                            dayNight.ApplyAt(minute);
                            Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + id + "_back_outside.png"));
                            back.Pose(back.Propped ? 100f : 0f);
                        }
                        var door = anchors.Find(id + "_door");
                        if (door != null)
                        {
                            var into = IntoBuilding(door);
                            // Back across the street, then nearer if that spot is inside something (a bus, a shelter).
                            var fAt = door.position + into * 1.5f + Vector3.up * 1.2f;
                            var fFrom = door.position - into * 7f + Vector3.up * 1.7f + Vector3.Cross(Vector3.up, into) * 2.5f;
                            foreach (float dist in new[] { 7f, 5.5f, 4f, 3f })
                            {
                                fFrom = door.position - into * dist + Vector3.up * 1.7f + Vector3.Cross(Vector3.up, into) * (dist * 0.36f);
                                if (Physics.OverlapSphere(fFrom, 0.3f).Length == 0 && !Physics.Linecast(fFrom, fAt - into * 1.4f)) break;
                            }
                            cam.transform.position = fFrom;
                            cam.transform.LookAt(fAt);
                            dayNight.ApplyAt(minute);
                            Capture(cam, 1280, 720, Path.Combine(outDir, stamp + "_" + id + "_front.png"));
                        }
                    }
                }
                File.WriteAllText(Path.Combine(outDir, "interiors.txt"), log.ToString());
                Debug.Log("[light] Base interior shots written to " + outDir + "\n" + log);
                code = 0;
            }
            catch (Exception e) { Debug.LogError("[light] Base interior shots failed. " + e); }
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
