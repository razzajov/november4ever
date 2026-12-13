using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Pictures of the whole town, one eye-level view per block plus three air views, with cameras placed by rule so
    /// nobody picks a flattering angle; and the town's triangles counted block by block.
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownBlockShots.Shoot -townShotsOut Logs/town_shots
    /// The pilot block keeps its own 33 cameras in TownPilotShots and is skipped here.
    ///
    /// The rule for a block: of the two longest sides of its rect, take the one nearer the middle of the town (the outer
    /// side may face a river, a rail yard or nothing). Stand on the sidewalk 2 m outside the middle of that side, 1.7 m up,
    /// and look along the street toward the end of that side farther from the middle of the town, aiming 1 m inside the
    /// block's corner at 2.2 m so the fronts are in view.
    /// </summary>
    public static class TownBlockShots
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";
        const float SidewalkOut = 2f, Eye = 1.7f;

        public static void Shoot()
        {
            int code = 1;
            var report = new StringBuilder();
            try
            {
                string outDir = TownBatch.Arg("-townShotsOut") ?? "Logs/town_shots";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                var clock = System.Diagnostics.Stopwatch.StartNew();
                root.Build(root.LoadLayout());
                clock.Stop();
                var blocks = root.Layout.Lots.Blocks;
                report.AppendLine("Town shots: built in " + clock.ElapsedMilliseconds + " ms, NavMesh " + TownGenerator.LastNavMeshMs + " ms, blocks " + blocks.Count);

                CountTriangles(root, blocks, report);

                var cam = new GameObject("TownCamera") { hideFlags = HideFlags.DontSave }.AddComponent<Camera>();
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 1500f;
                cam.fieldOfView = 50f;

                // The middle of the town: the middle of all the block rects.
                float minX = blocks.Min(b => b.Rect[0]), minZ = blocks.Min(b => b.Rect[1]), maxX = blocks.Max(b => b.Rect[2]), maxZ = blocks.Max(b => b.Rect[3]);
                var mid = new Vector2((minX + maxX) * 0.5f, (minZ + maxZ) * 0.5f);
                report.AppendLine($"Town extent x {minX}..{maxX}, z {minZ}..{maxZ}; middle ({mid.x:0.0}, {mid.y:0.0})");

                // Air views from the heights of the pilot's 01 to 03, pulled back to take in the whole town, fog off.
                bool fog = RenderSettings.fog;
                RenderSettings.fog = false;
                var centre = new Vector3(mid.x, 2f, mid.y);
                float reach = Mathf.Max(maxX - minX, maxZ - minZ) * 0.62f;
                TownBatch.Capture(cam, 640, 360, Path.Combine(outDir, "warmup.png"));
                // The heights are above the ground under the camera: north of the town the hills stand higher than 34 m.
                Shot(cam, new Vector3(mid.x - reach, 46f, mid.y - reach), centre, outDir, "town_air_from_south_west", true, report);
                Shot(cam, new Vector3(mid.x + reach, 40f, mid.y - reach), centre, outDir, "town_air_from_south_east", true, report);
                Shot(cam, new Vector3(mid.x, 34f, maxZ + reach * 0.4f), centre, outDir, "town_air_from_north", true, report);
                RenderSettings.fog = fog;

                foreach (var b in blocks)
                {
                    if (b.Id == "pilot") continue;
                    float x0 = b.Rect[0], z0 = b.Rect[1], x1 = b.Rect[2], z1 = b.Rect[3];
                    Vector2 a, e, outward;
                    if (x1 - x0 >= z1 - z0)
                    {
                        // Long sides run along x: the south side (z0) or the north side (z1), whichever is nearer the middle.
                        bool south = Mathf.Abs(z0 - mid.y) <= Mathf.Abs(z1 - mid.y);
                        float z = south ? z0 : z1;
                        outward = new Vector2(0, south ? -1 : 1);
                        a = new Vector2(x0, z); e = new Vector2(x1, z);
                    }
                    else
                    {
                        bool west = Mathf.Abs(x0 - mid.x) <= Mathf.Abs(x1 - mid.x);
                        float x = west ? x0 : x1;
                        outward = new Vector2(west ? -1 : 1, 0);
                        a = new Vector2(x, z0); e = new Vector2(x, z1);
                    }
                    var far = (a - mid).sqrMagnitude >= (e - mid).sqrMagnitude ? a : e;
                    var stand = (a + e) * 0.5f + outward * SidewalkOut;
                    var along = (far - (a + e) * 0.5f).normalized;
                    var aim = far - along * 1f - outward * 1f;
                    var from = new Vector3(stand.x, Eye, stand.y);
                    var at = new Vector3(aim.x, 2.2f, aim.y);
                    Shot(cam, from, at, outDir, "town_" + b.Id, true, report);
                }

                // A rough frame time: the editor rendering one 1376 x 768 frame looking west down Mill Street, fog on.
                cam.targetTexture = new RenderTexture(1376, 768, 24);
                var eye = new Vector3(-10f, Eye, 1f); eye.y += TownTerrain.Height(eye);
                cam.transform.position = eye;
                cam.transform.LookAt(new Vector3(-200f, eye.y, 1f));
                for (int i = 0; i < 10; i++) cam.Render();
                var t = System.Diagnostics.Stopwatch.StartNew();
                const int frames = 60;
                for (int i = 0; i < frames; i++) cam.Render();
                GL.Flush();
                t.Stop();
                report.AppendLine($"Editor render, Mill Street looking west from (-10, 1.7, 1), 1376x768: {t.Elapsed.TotalMilliseconds / frames:0.00} ms a frame over {frames} frames (Camera.Render in batch mode, not play mode; CPU-side submit plus whatever the GPU finished)");
                cam.targetTexture = null;
                code = 0;
            }
            catch (Exception ex) { report.AppendLine("FAILED: " + ex); }
            File.WriteAllText(Path.Combine(TownBatch.Arg("-townShotsOut") ?? "Logs/town_shots", "town.txt"), report.ToString());
            EditorApplication.Exit(code);
        }

        static void Shot(Camera cam, Vector3 from, Vector3 at, string outDir, string name, bool onGround, StringBuilder report)
        {
            if (onGround) { from.y += TownTerrain.Height(from); at.y += TownTerrain.Height(at); }
            cam.transform.position = from;
            cam.transform.LookAt(at);
            TownBatch.Capture(cam, 1376, 768, Path.Combine(outDir, name + ".png"));
            report.AppendLine($"{name}: from ({from.x:0.0}, {from.y:0.0}, {from.z:0.0}) at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0})");
        }

        /// <summary>Every triangle counted once, by where its middle lies; the lower LODs of kit pieces left out.</summary>
        static void CountTriangles(TownRoot root, List<LotBlockSpec> blocks, StringBuilder report)
        {
            var per = new long[blocks.Count];
            long total = 0, lod0 = 0, outside = 0;
            var lowLod = new System.Text.RegularExpressions.Regex("LOD[1-9]");
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                bool lower = lowLod.IsMatch(mf.name) && mf.GetComponentInParent<LODGroup>() != null;
                var v = mesh.vertices;
                var m = mf.transform.localToWorldMatrix;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var idx = mesh.GetTriangles(s);
                    total += idx.Length / 3;
                    if (lower) continue;
                    for (int i = 0; i < idx.Length; i += 3)
                    {
                        var c = m.MultiplyPoint3x4((v[idx[i]] + v[idx[i + 1]] + v[idx[i + 2]]) / 3f);
                        lod0++;
                        int hit = -1;
                        for (int k = 0; k < blocks.Count; k++)
                        {
                            var r = blocks[k].Rect;
                            if (c.x >= r[0] && c.x <= r[2] && c.z >= r[1] && c.z <= r[3]) { hit = k; break; }
                        }
                        if (hit >= 0) per[hit]++; else outside++;
                    }
                }
            }
            report.AppendLine($"Triangles: whole town {total} (all meshes, all LODs); LOD0 only {lod0}");
            for (int k = 0; k < blocks.Count; k++)
            {
                var r = blocks[k].Rect;
                float area = (r[2] - r[0]) * (r[3] - r[1]);
                report.AppendLine($"  {blocks[k].Id,-14} {per[k],9}  ({per[k] / Mathf.Max(1f, area) * 100f:0} per 100 m2)");
            }
            report.AppendLine($"  {"outside blocks",-14} {outside,9}  (streets, sidewalks, rail, river, hills; and the first block wins where rects overlap)");
        }
    }
}
