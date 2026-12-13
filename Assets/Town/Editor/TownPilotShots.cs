using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Pictures of the blocks built from the lots file, for judging them against the town plan:
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownPilotShots.Shoot -pilotOut Logs/pilot [-noLots]
    /// -noLots builds the same town without the lots file, for the picture of what stood there before.
    /// </summary>
    public static class TownPilotShots
    {
        const string ScenePath = "Assets/Town/Scenes/CoreStrip.unity";

        public static void Shoot()
        {
            int code = 1;
            try
            {
                string outDir = TownBatch.Arg("-pilotOut") ?? "Logs/pilot";
                bool noLots = Array.IndexOf(Environment.GetCommandLineArgs(), "-noLots") >= 0;
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                if (root == null) throw new Exception("No TownRoot in " + ScenePath);
                var layout = root.LoadLayout();
                if (noLots) layout.Lots = new TownLotsData();
                var clock = System.Diagnostics.Stopwatch.StartNew();
                root.Build(layout);
                clock.Stop();

                var report = new StringBuilder();
                int tris = 0, meshes = 0;
                foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
                {
                    if (mf.sharedMesh == null) continue;
                    meshes++;
                    for (int s = 0; s < mf.sharedMesh.subMeshCount; s++) tris += (int)mf.sharedMesh.GetIndexCount(s) / 3;
                }
                var lots = root.Layout.Lots;
                report.AppendLine("Pilot shots: built in " + clock.ElapsedMilliseconds + " ms, NavMesh " + TownGenerator.LastNavMeshMs + " ms");
                report.AppendLine("Meshes: " + meshes + ", triangles: " + tris);
                report.AppendLine(lots == null || lots.Lots.Count == 0 ? "No lots file: the town as it was." : "Lots: " + lots.Lots.Count + ", fences: " + lots.Fences.Count + ", trees: " + lots.Trees.Count + ", alleys: " + lots.Alleys.Count);

                // Can the alleys be walked from the street? From the diner's door to the middle of each.
                var from = root.Anchors.Find("diner_door");
                if (lots != null && from != null)
                {
                    foreach (var a in lots.Alleys)
                    {
                        if (a.Points.Count < 2) continue;
                        var mid = new Vector3((a.Points[0][0] + a.Points[1][0]) * 0.5f, 0, (a.Points[0][1] + a.Points[1][1]) * 0.5f);
                        mid.y = TownTerrain.Height(mid) + 0.2f;
                        UnityEngine.AI.NavMeshHit hit;
                        bool on = UnityEngine.AI.NavMesh.SamplePosition(mid, out hit, 1.5f, UnityEngine.AI.NavMesh.AllAreas);
                        string line = "alley " + a.Id + ": ";
                        if (!on) { report.AppendLine(line + "NOT ON NAVMESH"); continue; }
                        var path = new UnityEngine.AI.NavMeshPath();
                        UnityEngine.AI.NavMesh.CalculatePath(from.position, hit.position, UnityEngine.AI.NavMesh.AllAreas, path);
                        float length = 0;
                        for (int i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
                        report.AppendLine(line + path.status + ", " + length.ToString("0") + " m from the diner door");
                    }
                }

                var camGo = new GameObject("PilotCamera") { hideFlags = HideFlags.DontSave };
                var cam = camGo.AddComponent<Camera>();
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 900f;

                // From above, with the fog off so the whole block reads.
                bool fog = RenderSettings.fog;
                RenderSettings.fog = false;
                cam.orthographic = true;
                cam.orthographicSize = 62f;
                cam.transform.position = new Vector3(-51f, 220f, -60f);
                cam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                TownBatch.Capture(cam, 1400, 1400, Path.Combine(outDir, "warmup.png"));
                TownBatch.Capture(cam, 1400, 1400, Path.Combine(outDir, "00_plan_from_above.png"));
                cam.orthographic = false;
                cam.fieldOfView = 50f;
                Eye(cam, new Vector3(-125f, 46f, -150f), new Vector3(-50f, 2f, -58f), outDir, "01_air_from_south_west", false);
                Eye(cam, new Vector3(22f, 40f, -142f), new Vector3(-52f, 2f, -60f), outDir, "02_air_from_south_east", false);
                Eye(cam, new Vector3(-52f, 34f, 22f), new Vector3(-52f, 2f, -62f), outDir, "03_air_from_mill_street", false);
                Eye(cam, new Vector3(-88f, 16f, -92f), new Vector3(-58f, 1f, -66f), outDir, "04_low_air_back_yards", false);
                RenderSettings.fog = fog;

                // At eye level, as the player walks it.
                cam.fieldOfView = 55f;
                Eye(cam, new Vector3(-97f, 1.7f, -37f), new Vector3(-40f, 1.9f, -37f), outDir, "10_annex_alley_east", true);
                Eye(cam, new Vector3(-7f, 1.7f, -37f), new Vector3(-60f, 1.9f, -37f), outDir, "11_annex_alley_west", true);
                Eye(cam, new Vector3(-66f, 1.7f, -38.5f), new Vector3(-80f, 4.5f, -24f), outDir, "12_backs_of_mill_street", true);
                Eye(cam, new Vector3(-51.9f, 1.7f, -40.5f), new Vector3(-51.4f, 1.5f, -80f), outDir, "13_the_cut_south", true);
                Eye(cam, new Vector3(-51.1f, 1.7f, -76.5f), new Vector3(-51.6f, 2.2f, -40f), outDir, "14_the_cut_north", true);
                Eye(cam, new Vector3(-97f, 1.7f, -82f), new Vector3(-40f, 1.9f, -82f), outDir, "15_water_alley_east", true);
                Eye(cam, new Vector3(-7f, 1.7f, -82f), new Vector3(-60f, 1.9f, -82f), outDir, "16_water_alley_west", true);
                Eye(cam, new Vector3(-30f, 1.7f, -82.5f), new Vector3(-42f, 2.4f, -95f), outDir, "17_water_alley_into_a_yard", true);
                Eye(cam, new Vector3(-88f, 1.7f, -116.2f), new Vector3(-50f, 3.2f, -110f), outDir, "20_tanner_street_fronts", true);
                Eye(cam, new Vector3(-18.1f, 1.7f, -116.6f), new Vector3(-55f, 2.6f, -111.5f), outDir, "21_tanner_street_fronts_west", true);
                Eye(cam, new Vector3(-101.65f, 1.7f, -85.6f), new Vector3(-92f, 3.2f, -58f), outDir, "22_garrow_street_side", true);
                Eye(cam, new Vector3(0.6f, 1.7f, -86f), new Vector3(-14f, 3.5f, -58f), outDir, "23_court_street_side", true);
                Eye(cam, new Vector3(-54.9f, 1.7f, -6.2f), new Vector3(-84f, 3.5f, -8.6f), outDir, "24_mill_street_south_side", true);
                Eye(cam, new Vector3(-108f, 1.7f, -124f), new Vector3(-70f, 4f, -90f), outDir, "25_corner_garrow_and_tanner", true);
                Eye(cam, new Vector3(-1.5f, 1.7f, -3.5f), new Vector3(-11f, 3.5f, -24f), outDir, "26_the_ruin_from_court_street", true);
                Eye(cam, new Vector3(-58f, 1.7f, -116.4f), new Vector3(-74f, 1.6f, -111f), outDir, "27_porches_on_tanner", true);
                Eye(cam, new Vector3(-0.13f, 1.7f, -52.03f), new Vector3(-7f, 1.8f, -72f), outDir, "28_court_street_fronts", true);
                Eye(cam, new Vector3(-51.5f, 1.8f, -62f), new Vector3(-75f, 1.2f, -65f), outDir, "30_over_the_fence_west", true);
                Eye(cam, new Vector3(-51.5f, 1.8f, -75f), new Vector3(-28f, 1.6f, -72f), outDir, "31_over_the_fence_east", true);
                Eye(cam, new Vector3(-45f, 1.7f, -82f), new Vector3(-45.5f, 1.4f, -100f), outDir, "32_garages_on_water_alley", true);
                // The households, at the distance a player walking past would see them.
                Eye(cam, new Vector3(-103f, 1.7f, -50f), new Vector3(-96.5f, 1.8f, -55f), outDir, "33_the_barber_on_garrow", true);
                Eye(cam, new Vector3(-13f, 1.7f, -119.5f), new Vector3(-19.5f, 1.4f, -113f), outDir, "34_firewood_on_tanner", true);
                Eye(cam, new Vector3(-31f, 1.7f, -118.5f), new Vector3(-36f, 2.0f, -110f), outDir, "35_the_mendozas_radio", true);
                Eye(cam, new Vector3(-58.5f, 1.7f, -119.5f), new Vector3(-64f, 2.8f, -111f), outDir, "36_the_chicken_plant_house", true);
                Eye(cam, new Vector3(-102.5f, 1.7f, -40f), new Vector3(-95.5f, 2.6f, -46f), outDir, "37_antlers_on_garrow", true);
                Eye(cam, new Vector3(-84f, 1.7f, -82.5f), new Vector3(-86f, 1.0f, -93f), outDir, "38_hutches_from_water_alley", true);
                Eye(cam, new Vector3(-1f, 1.7f, -40f), new Vector3(-10f, 1.5f, -45f), outDir, "39_the_empty_double_on_court", true);
                Eye(cam, new Vector3(-102.5f, 1.7f, -59.5f), new Vector3(-96f, 1.3f, -64f), outDir, "40_alterations_on_garrow", true);

                File.WriteAllText(Path.Combine(outDir, "pilot.txt"), report.ToString());
                Debug.Log(report.ToString());
                code = 0;
            }
            catch (Exception e)
            {
                Debug.LogError("Town: pilot shots failed. " + e);
            }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        static void Eye(Camera cam, Vector3 from, Vector3 lookAt, string outDir, string name, bool onGround)
        {
            if (onGround) { from.y += TownTerrain.Height(from); lookAt.y += TownTerrain.Height(lookAt); }
            cam.transform.position = from;
            cam.transform.LookAt(lookAt);
            TownBatch.Capture(cam, 1376, 768, Path.Combine(outDir, name + ".png"));
        }
    }
}
