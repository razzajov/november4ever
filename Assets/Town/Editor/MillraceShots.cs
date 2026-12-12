using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Pictures of the Millrace only, outside and in, to hold against its reference photographs.
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.MillraceShots.Shoot -barOut Logs/bar
    /// Views are given in the building's own space (x along the front, z out toward the street, y up from the walk).
    /// </summary>
    public static class MillraceShots
    {
        public static void Shoot()
        {
            int code = 1;
            try
            {
                string outDir = TownBatch.Arg("-barOut") ?? "Logs/bar";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene("Assets/Town/Scenes/CoreStrip.unity", OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in the scene.");
                root.Build();
                Transform door = root.Anchors.Find("bar_door"), inside = root.Anchors.Find("bar_inside");
                if (door == null || inside == null) throw new Exception("The bar has no door or no room.");
                var f = door.position - inside.position; f.y = 0; f.Normalize();
                var x = Vector3.Cross(Vector3.up, f);       // the building's own +x: its front faces +z, and it is turned to face the street
                var o = door.position - f * 1.0f;

                var camGo = new GameObject("ShotCamera") { hideFlags = HideFlags.DontSave };
                var cam = camGo.AddComponent<Camera>();
                cam.nearClipPlane = 0.1f; cam.farClipPlane = 900f;
                Func<float, float, float, Vector3> at = (lx, ly, lz) => o + x * lx + Vector3.up * ly + f * lz;
                Action<string, float, Vector3, Vector3> shot = (name, fov, eye, look) =>
                {
                    cam.fieldOfView = fov;
                    cam.transform.position = eye;
                    cam.transform.LookAt(look);
                    TownBatch.Capture(cam, 1376, 768, Path.Combine(outDir, name + ".png"));
                };
                shot("warmup", 55, at(1, 1.7f, 15), at(0, 3, 0));
                shot("1_front", 74, at(3.5f, 1.7f, 9.3f), at(-0.4f, 2.7f, 0));
                shot("2_from_stair_end", 55, at(12, 1.7f, 9), at(-1, 2.7f, 0));
                shot("3_from_far_end", 55, at(-12.5f, 1.7f, 8.5f), at(0, 2.9f, 0));
                shot("4_entry", 55, at(2.6f, 1.65f, 4.6f), at(-0.4f, 1.8f, 0));
                shot("5_window", 55, at(6.2f, 1.6f, 3.6f), at(3.2f, 2.0f, 0));
                shot("6_inside_from_door", 68, at(0.9f, 1.7f, -2.7f), at(-4.6f, 1.15f, -8f));
                shot("7_along_the_bar", 68, at(-2.4f, 1.6f, -8.9f), at(-5.3f, 1.15f, -3f));
                shot("8_from_the_back", 68, at(0.4f, 1.7f, -8.8f), at(-3.2f, 1.25f, -2f));
                shot("9_booths", 68, at(-3.3f, 1.65f, -2.6f), at(1.6f, 1.05f, -7.5f));
                shot("10_pool", 68, at(2.8f, 1.7f, -1.2f), at(5.0f, 1.0f, -6.6f));
                UnityEngine.Object.DestroyImmediate(camGo);
                // A plan of where a person can stand: # joined to the door, o cut off, . nowhere. Left of the page is local -x, top is the street.
                var map = new System.Text.StringBuilder();
                var path = new UnityEngine.AI.NavMeshPath();
                for (float lz = 0.5f; lz > -12.01f; lz -= 0.25f)
                {
                    for (float lx = -8f; lx < 8.01f; lx += 0.25f)
                    {
                        UnityEngine.AI.NavMeshHit hit;
                        var p = at(lx, 0, lz); p.y = inside.position.y;
                        if (!UnityEngine.AI.NavMesh.SamplePosition(p, out hit, 0.3f, UnityEngine.AI.NavMesh.AllAreas)
                            || new Vector2(hit.position.x - p.x, hit.position.z - p.z).magnitude > 0.13f) { map.Append('.'); continue; }
                        UnityEngine.AI.NavMesh.CalculatePath(inside.position, hit.position, UnityEngine.AI.NavMesh.AllAreas, path);
                        map.Append(path.status == UnityEngine.AI.NavMeshPathStatus.PathComplete ? '#' : 'o');
                    }
                    map.Append('\n');
                }
                File.WriteAllText(Path.Combine(outDir, "navmap.txt"), map.ToString());
                code = 0;
            }
            catch (Exception e)
            {
                Debug.LogError("Millrace shots failed. " + e);
            }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }
    }
}
