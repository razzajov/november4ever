using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Pictures of the doors shut, half open and open, from outside and inside.
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownDoorShots.Shoot -doorOut Logs/doors
    /// </summary>
    public static class TownDoorShots
    {
        static readonly string[] Places = { "diner", "library", "laundromat", "annex", "bar", "bodega", "hardware" };

        public static void Shoot()
        {
            int code = 1;
            try
            {
                string outDir = TownBatch.Arg("-doorOut") ?? "Logs/doors";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene("Assets/Town/Scenes/CoreStrip.unity", OpenSceneMode.Single);
                var root = UnityEngine.Object.FindAnyObjectByType<TownRoot>();
                root.Build();
                Physics.SyncTransforms();
                var cam = new GameObject("DoorCamera") { hideFlags = HideFlags.DontSave }.AddComponent<Camera>();
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 600f;
                cam.fieldOfView = 55f;
                TownBatch.Capture(cam, 320, 180, Path.Combine(outDir, "warmup.png"));

                var doors = root.GetComponentsInChildren<TownDoor>(true);
                var log = new System.Text.StringBuilder();
                int inner = 0;
                foreach (var door in doors)
                {
                    string name = door.Entrance ? door.Place : null;
                    if (name != null && Array.IndexOf(Places, name) < 0 && name != "birchwood") continue;
                    if (name == null) { if (inner >= 3) continue; name = "inner_" + (++inner); }
                    var t = door.transform;
                    log.AppendLine(name + ": " + (door.Width > 1.35f ? "pair" : "single") + " " + door.Width.ToString("0.00") + " x " + door.Height.ToString("0.00") + " at " + t.position.ToString("0.0"));
                    foreach (float a in new[] { 0f, 45f, 100f })
                    {
                        door.Pose(a);
                        // Outside, a little off to one side; then inside looking back out.
                        cam.transform.position = t.TransformPoint(new Vector3(-1.2f, 1.6f, 3.2f));
                        cam.transform.LookAt(t.TransformPoint(new Vector3(0, 1.1f, 0)));
                        TownBatch.Capture(cam, 960, 540, Path.Combine(outDir, name + "_out_" + (int)a + ".png"));
                        cam.transform.position = t.TransformPoint(new Vector3(1.0f, 1.6f, -2.8f));
                        cam.transform.LookAt(t.TransformPoint(new Vector3(0, 1.1f, 0)));
                        TownBatch.Capture(cam, 960, 540, Path.Combine(outDir, name + "_in_" + (int)a + ".png"));
                    }
                    door.Pose(0);
                }
                File.WriteAllText(Path.Combine(outDir, "doors.txt"), "Doors: " + doors.Length + "\n" + log);
                Debug.Log(log.ToString());
                code = 0;
            }
            catch (Exception e) { Debug.LogError("Town doors: failed. " + e); }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }
    }
}
