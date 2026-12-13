using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// The works family (WorksBuilder) on one sheet, for judging it against the architecture playbook:
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownWorksSheet.Shoot -worksOut Logs/works
    /// Ten works from ten seeds side by side, each from the street, the same ten as the plain sheds they replace, a
    /// triangle count for each, and the real works in town from their own streets. The town is built first, for its
    /// light and sky; the sheet stands far off to the east of it.
    /// </summary>
    public static class TownWorksSheet
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";
        static readonly string[] Walls = { "brick_brown", "corrugated_grey", "corrugated_rust", "brick_red", "siding_grey", "corrugated_rust", "brick_brown", "corrugated_grey", "brick_tan", "corrugated_rust" };

        public static void Shoot()
        {
            int code = 1;
            try
            {
                string outDir = TownBatch.Arg("-worksOut") ?? "Logs/works";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                root.Build();
                var pal = new TownPalette(root.Kit);
                var report = new StringBuilder();
                report.AppendLine("Works sheet: ten seeds. Budget 600 to 2,500 triangles each (architecture playbook).");

                var holder = new GameObject("WorksSheet") { hideFlags = HideFlags.DontSave };
                var dice = new System.Random(11);
                var plans = new List<BuildingPlan>();
                for (int i = 0; i < 10; i++)
                {
                    var p = new BuildingPlan
                    {
                        Id = "works_sheet_" + i, Style = "warehouse", Wall = Walls[i],
                        Width = 10f + (float)dice.NextDouble() * 16f, Depth = 16f + (float)dice.NextDouble() * 14f, Height = 4.2f + (float)dice.NextDouble() * 4.8f,
                        Curb = 0.15f, Sign = i == 3 ? "TRI-COUNTY FREIGHT" : i == 7 ? "COUNTY TRANSIT" : null, SignMat = "sign_white",
                    };
                    p.Doors.Add(((float)dice.NextDouble() - 0.5f) * (p.Width - 3f));
                    plans.Add(p);
                }
                var camGo = new GameObject("WorksCamera") { hideFlags = HideFlags.DontSave };
                var cam = camGo.AddComponent<Camera>();
                cam.nearClipPlane = 0.1f; cam.farClipPlane = 600f; cam.fieldOfView = 55f;

                // The ground they stand on.
                var ground = new MeshBuilder();
                ground.QuadFacing("concrete", new Vector3(1400f, 0f, -120f), new Vector3(1800f, 0f, -120f), new Vector3(1800f, 0f, 60f), new Vector3(1400f, 0f, 60f), Vector3.up);
                ground.ToObject("SheetGround", holder.transform, pal, false);

                foreach (bool plain in new[] { false, true })
                {
                    BuildingBuilder.PlainWorks = plain;
                    for (int i = 0; i < plans.Count; i++)
                    {
                        var src = plans[i];
                        var p = new BuildingPlan { Id = src.Id, Style = src.Style, Wall = src.Wall, Width = src.Width, Depth = src.Depth, Height = src.Height, Curb = src.Curb, Sign = src.Sign, SignMat = src.SignMat };
                        p.Doors.Add(src.Doors[0]);
                        var at = new Vector3(1420f + i * 36f, 0f, plain ? -70f : 0f);
                        var mb = new MeshBuilder();
                        mb.Matrix = Matrix4x4.Translate(at);
                        BuildingBuilder.Build(mb, p, new System.Random(5), new List<LocalAnchor>(), new List<SignLabel>(), new List<LocalProp>());
                        var go = mb.ToObject((plain ? "Plain_" : "Works_") + i, holder.transform, pal, false);
                        int tris = 0;
                        var mf = go.GetComponent<MeshFilter>();
                        if (mf != null && mf.sharedMesh != null) for (int s = 0; s < mf.sharedMesh.subMeshCount; s++) tris += (int)mf.sharedMesh.GetIndexCount(s) / 3;
                        if (!plain)
                            report.AppendLine(string.Format("seed {0}: {1,-16} {2,5:0.0} x {3,5:0.0} m, {4:0.0} m high  {5,5} triangles{6}", i, p.Wall, p.Width, p.Depth, p.Height, tris,
                                BuildingBuilder.LastWorksSetback > 0f ? ", office and apron " + BuildingBuilder.LastWorksSetback.ToString("0.0") + " m" : ""));
                        else report.AppendLine(string.Format("   plain shed {0}: {1,5} triangles", i, tris));
                    }
                }
                BuildingBuilder.PlainWorks = false;

                for (int i = 0; i < plans.Count; i++)
                {
                    float x = 1420f + i * 36f, w = plans[i].Width, d = plans[i].Depth, h = plans[i].Height;
                    float back = Mathf.Max(13f, w * 0.9f);
                    Shot(cam, new Vector3(x + w * 0.45f, 1.7f, back), new Vector3(x - w * 0.1f, h * 0.55f, -d * 0.25f), Path.Combine(outDir, string.Format("works_{0:00}.png", i)));
                    Shot(cam, new Vector3(x + w * 0.45f, 1.7f, back - 70f), new Vector3(x - w * 0.1f, h * 0.55f, -70f - d * 0.25f), Path.Combine(outDir, string.Format("plain_{0:00}.png", i)));
                    Shot(cam, new Vector3(x - w * 1.1f, 2.2f, -d - 9f), new Vector3(x, h * 0.5f, -d * 0.5f), Path.Combine(outDir, string.Format("works_{0:00}_back.png", i)));
                }
                // The whole row, high up, without the fog.
                bool fog = RenderSettings.fog;
                RenderSettings.fog = false;
                Shot(cam, new Vector3(1580f, 34f, 62f), new Vector3(1580f, 2f, -14f), Path.Combine(outDir, "works_row.png"), 2200, 900);
                Shot(cam, new Vector3(1580f, 34f, -8f), new Vector3(1580f, 2f, -84f), Path.Combine(outDir, "plain_row.png"), 2200, 900);
                RenderSettings.fog = fog;

                // The works in town, from their streets.
                var data = root.Layout.Lots;
                int n = 0;
                if (data != null)
                    foreach (var lot in data.Lots)
                        foreach (var b in lot.Buildings)
                        {
                            if (b.Style != "warehouse") continue;
                            var fwd = Quaternion.Euler(0, b.Yaw, 0) * Vector3.forward;
                            var right = Quaternion.Euler(0, b.Yaw, 0) * Vector3.right;
                            var c = new Vector3(b.X, 0, b.Z);
                            // From the street in front, or a little to one side, or further back: the first place with
                            // nothing between the eye and the front (evaluations S and T: lot_002 was shot into a fence).
                            var look = c + fwd * (b.Depth * 0.25f);
                            look.y = TownTerrain.Height(look) + b.Height * 0.5f;
                            var from = c + fwd * (b.Depth * 0.5f + 15f) + right * 6f;
                            foreach (var (back, aside) in new[] { (15f, 6f), (15f, -6f), (22f, 0f), (22f, 10f), (22f, -10f), (30f, 4f), (10f, 0f) })
                            {
                                var f0 = c + fwd * (b.Depth * 0.5f + back) + right * aside;
                                f0.y = TownTerrain.Height(f0) + 1.8f;
                                float dist = Vector3.Distance(f0, look);
                                bool blocked = false;
                                foreach (var hit in Physics.RaycastAll(f0, (look - f0).normalized, dist))
                                    if (hit.distance < dist - b.Depth * 0.5f - 1.5f) { blocked = true; break; }
                                if (!blocked) { from = f0; break; }
                            }
                            from.y = TownTerrain.Height(from) + 1.8f;
                            Shot(cam, from, look, Path.Combine(outDir, string.Format("town_{0:00}_{1}.png", n++, lot.Id)));
                        }
                foreach (var id in new[] { "bus_depot", "warehouse_door", "warehouse" })
                {
                    var a = root.Anchors.Find(id);
                    if (a == null) continue;
                    var from = a.position + a.forward * 16f + a.right * 7f + Vector3.up * 1.7f;
                    Shot(cam, from, a.position - a.forward * 6f + Vector3.up * 3.5f, Path.Combine(outDir, "town_" + id + ".png"));
                }

                // Dale's (TownWild.GarageDress): from across Depot Street, and close at the office door.
                foreach (Transform hub in root.GetComponentsInChildren<Transform>(true))
                {
                    if (hub.name != "Place_dales_garage") continue;
                    var f = hub.forward; var r = hub.right; var c = hub.position;
                    Shot(cam, c + f * 18f + r * 8f + Vector3.up * 1.7f, c - f * 4f + Vector3.up * 3f, Path.Combine(outDir, "garage_street.png"));
                    Shot(cam, c + f * 9f - r * 9f + Vector3.up * 1.7f, c + Vector3.up * 2.6f, Path.Combine(outDir, "garage_corner.png"));
                    break;
                }

                // St. Brigid's (TownWild.ChurchDress), from the street, the corner, the side and close at the door.
                var church = root.Anchors.Find("church");
                if (church != null)
                {
                    var cp = church.position; var cf = church.forward; var cr = church.right;
                    Shot(cam, cp + cf * 24f + cr * 9f + Vector3.up * 1.7f, cp - cf * 8f + Vector3.up * 9f, Path.Combine(outDir, "church_street.png"));
                    Shot(cam, cp + cf * 9f - cr * 16f + Vector3.up * 1.7f, cp - cf * 10f + Vector3.up * 6f, Path.Combine(outDir, "church_corner.png"));
                    Shot(cam, cp - cf * 14f + cr * 22f + Vector3.up * 1.7f, cp - cf * 14f + Vector3.up * 5f, Path.Combine(outDir, "church_side.png"));
                    Shot(cam, cp + cf * 5f + cr * 1.5f + Vector3.up * 1.7f, cp - cf * 1f + Vector3.up * 3f, Path.Combine(outDir, "church_door.png"));
                    Shot(cam, cp + cf * 120f + cr * 40f + Vector3.up * 6f, cp + Vector3.up * 14f, Path.Combine(outDir, "church_far.png"));
                }

                File.WriteAllText(Path.Combine(outDir, "works.txt"), report.ToString());
                Debug.Log(report.ToString());
                UnityEngine.Object.DestroyImmediate(camGo);
                UnityEngine.Object.DestroyImmediate(holder);
                code = 0;
            }
            catch (Exception e)
            {
                Debug.LogError("Town: works sheet failed. " + e);
            }
            BuildingBuilder.PlainWorks = false;
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        static void Shot(Camera cam, Vector3 from, Vector3 lookAt, string file, int w = 1376, int h = 768)
        {
            // The clearance rule for the shots in town (town_00_lot_002 stood inside a wedge); the sheet's own row is open ground.
            if (from.x < 1000f)
            {
                string moved = TownBatch.ClearCamera(cam, ref from, ref lookAt);
                if (moved.Length > 0) Debug.Log("Town works shot " + Path.GetFileName(file) + moved);
            }
            cam.transform.position = from;
            cam.transform.LookAt(lookAt);
            TownBatch.Capture(cam, w, h, file);
        }
    }
}
