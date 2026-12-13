using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Pictures for before and after comparisons, always from the same cameras:
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownLook.Shoot -lookOut folder [-lookOnly stops,library,homes,props,rooms,fronts]
    /// Tools/Town/look_sheet.py turns the folders into sheets.
    /// </summary>
    public static class TownLook
    {
        static readonly string[] Homes = { "sam_house", "ames_house", "kessler_house", "okafor_house", "marcus_duplex", "jo_home" };
        static readonly string[] HandBuilt =
        {
            "register", "washer", "dryer", "fridge", "filing_cabinet", "lockers", "lunch_table", "bus_seat", "cooler", "vending", "water_cooler", "arcade",
        };

        public static void Shoot()
        {
            int code = 1;
            try
            {
                string outDir = TownBatch.Arg("-lookOut") ?? "Logs/look";
                string only = TownBatch.Arg("-lookOnly") ?? "stops,library,homes,props,rooms";
                Directory.CreateDirectory(outDir);
                EditorSceneManager.OpenScene("Assets/Town/Scenes/CoreStrip.unity", OpenSceneMode.Single);
                var root = UnityEngine.Object.FindFirstObjectByType<TownRoot>();
                root.Build();
                Physics.SyncTransforms();
                var camGo = new GameObject("LookCamera") { hideFlags = HideFlags.DontSave };
                var cam = camGo.AddComponent<Camera>();
                cam.nearClipPlane = 0.05f;
                cam.farClipPlane = 900f;
                cam.fieldOfView = 50f;
                // The first picture of a batch run can come out before everything is ready.
                Take(cam, new Vector3(0, 20f, 0), Vector3.forward * 40f, outDir, "warmup", 320, 180);
                // Parked cars and the bus stand in front of half the street. Out of the way for the street pictures.
                var traffic = new List<GameObject>();
                foreach (Transform t in root.transform.Find("Props")) if (t.name == "car" || t.name == "bus") traffic.Add(t.gameObject);
                var busGo = root.GetComponentInChildren<TownBus>(true);
                if (busGo != null) traffic.Add(busGo.gameObject);
                foreach (string what in only.Split(','))
                {
                    foreach (var t in traffic) t.SetActive(what == "rooms");
                    if (what == "stops") Stops(root, cam, outDir);
                    else if (what == "library") Library(root, cam, outDir);
                    else if (what == "homes") HomesShots(root, cam, outDir);
                    else if (what == "props") Props(root, cam, outDir);
                    else if (what == "rooms") Rooms(root, cam, outDir);
                    else if (what == "fronts") Fronts(root, cam, outDir);
                }
                code = 0;
            }
            catch (Exception e) { Debug.LogError("Town look: failed. " + e); }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        static Vector3 Ground(Vector3 p, float up) { p.y = TownTerrain.Height(p) + up; return p; }

        static void Stops(TownRoot root, Camera cam, string dir)
        {
            foreach (string id in new[] { "bus_stop", "stop_pell", "stop_school", "stop_depot", "stop_park", "birchwood_stop" })
            {
                Transform at = root.Anchors.Find(id), shelter = null;
                if (at == null) continue;
                foreach (Transform t in root.transform.Find("Props"))
                    if (t.name == "bus_shelter" && (shelter == null || (t.position - at.position).sqrMagnitude < (shelter.position - at.position).sqrMagnitude)) shelter = t;
                if (shelter == null) continue;
                // From across the road, whichever way the shelter itself is turned.
                Vector3 road = StreetSide(root, shelter.position), along = Vector3.Cross(Vector3.up, road);
                var mid = shelter.position + Vector3.up * 1.2f;
                Take(cam, Ground(shelter.position + road * 8.5f + along * 3.5f, 1.8f), mid, dir, "stop_" + id, 1376, 768);
                if (id == "bus_stop") Take(cam, Ground(shelter.position + road * 2.2f + along * 8.5f, 1.8f), mid, dir, "stop_" + id + "_walk", 1376, 768);
            }
        }

        /// <summary>The level direction from here to the nearest open road.</summary>
        static Vector3 StreetSide(TownRoot root, Vector3 from)
        {
            Vector3 best = Vector3.forward;
            float near = float.MaxValue;
            foreach (var s in root.Layout.Streets)
            {
                // Every segment of the centre line, so a bent street counts where it really runs.
                var line = s.Line();
                for (int i = 1; i < line.Count; i++)
                {
                    var a = new Vector3(line[i - 1].x, 0, line[i - 1].y); var b = new Vector3(line[i].x, 0, line[i].y);
                    var p = new Vector3(from.x, 0, from.z);
                    float t = Mathf.Clamp01(Vector3.Dot(p - a, b - a) / Mathf.Max(1f, (b - a).sqrMagnitude));
                    var d = a + (b - a) * t - p;
                    if (d.magnitude < near) { near = d.magnitude; best = d.normalized; }
                }
            }
            return near < 40f ? best : Vector3.back;
        }

        static void Library(TownRoot root, Camera cam, string dir)
        {
            var d = root.Anchors.Find("library_door");
            var mid = d.position + d.forward * -1f + Vector3.up * 3.0f;
            Take(cam, Ground(d.position + d.forward * 12.5f + d.right * 9f, 1.75f), mid, dir, "library_a", 1376, 768);
            Take(cam, Ground(d.position + d.forward * 12.5f - d.right * 8f, 1.75f), mid, dir, "library_b", 1376, 768);
            Take(cam, Ground(d.position + d.forward * 13.5f, 1.75f), mid, dir, "library_front", 1376, 768);
            var inside = root.Anchors.Find("library_inside");
            var desk = root.Anchors.Find("library");
            if (inside != null && desk != null) Take(cam, inside.position + Vector3.up * 1.7f - inside.forward * 0.2f, desk.position + Vector3.up, dir, "library_inside", 1376, 768);
        }

        static readonly string[] FrontIds = { "diner", "hardware", "laundromat", "annex", "savings_loan", "rialto", "bodega", "flats_tyler", "flats_elena", "dani_flat" };

        /// <summary>The shop and walk-up fronts: each named front from across the road, and the street itself from eye height.</summary>
        static void Fronts(TownRoot root, Camera cam, string dir)
        {
            cam.fieldOfView = 58f;
            foreach (string id in FrontIds)
            {
                var d = root.Anchors.Find(id + "_door");
                if (d == null) { Debug.LogWarning("Town look: no " + id + "_door"); continue; }
                Take(cam, Ground(d.position + d.forward * 11f + d.right * 7f, 1.7f), d.position + Vector3.up * 4.2f - d.right * 1.5f, dir, "front_" + id, 1376, 768);
            }
            Take(cam, Ground(new Vector3(-60f, 0, -3.5f), 1.7f), Ground(new Vector3(20f, 0, 4f), 4f), dir, "street_mill_east", 1376, 768);
            Take(cam, Ground(new Vector3(60f, 0, 3.5f), 1.7f), Ground(new Vector3(-20f, 0, -4f), 4f), dir, "street_mill_west", 1376, 768);
            Take(cam, Ground(new Vector3(2f, 0, 12f), 1.7f), Ground(new Vector3(2f, 0, 80f), 3f), dir, "street_court", 1376, 768);
            Take(cam, Ground(new Vector3(100f, 0, -8f), 1.7f), Ground(new Vector3(104f, 0, -60f), 2.5f), dir, "street_pell", 1376, 768);
            cam.fieldOfView = 50f;
        }

        static void HomesShots(TownRoot root, Camera cam, string dir)
        {
            foreach (string id in Homes)
            {
                var d = root.Anchors.Find(id + "_door");
                if (d == null) { Debug.LogWarning("Town look: no " + id); continue; }
                cam.fieldOfView = 62f;
                Take(cam, Ground(d.position + d.forward * 10f + d.right * 6.5f, 1.75f), d.position + Vector3.up * 3.6f, dir, "home_" + id, 1376, 768);
                cam.fieldOfView = 50f;
            }
            // A stretch of ordinary houses as well, the way they stand in a row.
            var all = new List<Transform>();
            foreach (Transform t in root.transform.Find("Facades"))
            {
                var box = t.GetComponent<BoxCollider>();
                if (t.name == "Lot" && box != null && box.size.x <= 12f && box.size.y >= 5.39f && box.size.y <= 6.41f) all.Add(t);
            }
            File.WriteAllText(Path.Combine(dir, "lots.txt"), string.Join("\n", all.ConvertAll(t => t.position.ToString("0.0") + " " + t.GetComponent<BoxCollider>().size.ToString("0.0"))));
        }

        static void Props(TownRoot root, Camera cam, string dir)
        {
            string folder = Path.Combine(dir, "props");
            Directory.CreateDirectory(folder);
            var info = new System.Text.StringBuilder();
            float fov = cam.fieldOfView;
            cam.fieldOfView = 30f;
            foreach (var piece in root.Kit.Pieces)
            {
                if (piece.Prefab == null) continue;
                var go = UnityEngine.Object.Instantiate(piece.Prefab);
                go.hideFlags = HideFlags.DontSave;
                go.transform.position = new Vector3(0, 300f, 0);
                var b = new Bounds(); bool any = false; int tris = 0;
                foreach (var r in go.GetComponentsInChildren<MeshRenderer>())
                {
                    if (any) b.Encapsulate(r.bounds); else { b = r.bounds; any = true; }
                    var m = r.GetComponent<MeshFilter>().sharedMesh;
                    if (!r.name.EndsWith("LOD1") && r.name != "Shadow") tris += (int)m.GetIndexCount(0) / 3;
                }
                float far = b.extents.magnitude * 1.08f / Mathf.Sin(15f * Mathf.Deg2Rad);
                Take(cam, b.center + new Vector3(0.55f, 0.38f, 1f).normalized * far, b.center, folder, piece.Prefab.name, 480, 480);
                Take(cam, b.center + new Vector3(-0.8f, 0.3f, -1f).normalized * far, b.center, folder, piece.Prefab.name + "__back", 480, 480);
                info.AppendLine(piece.Prefab.name + " " + tris + " " + b.size.x.ToString("0.00") + " " + b.size.y.ToString("0.00") + " " + b.size.z.ToString("0.00"));
                UnityEngine.Object.DestroyImmediate(go);
            }
            cam.fieldOfView = fov;
            File.WriteAllText(Path.Combine(folder, "props.txt"), info.ToString());
        }

        static void Rooms(TownRoot root, Camera cam, string dir)
        {
            float fov = cam.fieldOfView;
            cam.fieldOfView = 60f;
            foreach (string kind in HandBuilt)
            {
                Vector3 eye = Vector3.zero, look = Vector3.zero;
                float best = -1f;
                foreach (Transform t in root.transform.Find("Props"))
                {
                    if (t.name != kind) continue;
                    var b = t.GetComponentInChildren<MeshRenderer>().bounds;
                    foreach (float side in new[] { 35f, -35f, 15f, -15f, 55f, -55f })
                    {
                        var dirTo = Quaternion.Euler(0, side, 0) * t.forward;
                        float want = Mathf.Max(1.7f, b.extents.magnitude * 2.1f);
                        var from = new Vector3(b.center.x, Mathf.Max(t.position.y + 1.55f, b.center.y + 0.25f), b.center.z);
                        if (kind == "bus_seat") from.y = t.position.y + 1.5f;
                        // Walk out from the piece until something is in the way.
                        float free = want;
                        foreach (var hit in Physics.RaycastAll(from, dirTo, want + 0.3f))
                            if (!hit.transform.IsChildOf(t)) free = Mathf.Min(free, hit.distance - 0.3f);
                        float score = free / want - Mathf.Abs(Mathf.Abs(side) - 35f) * 0.002f;
                        if (score <= best) continue;
                        best = score; eye = from + dirTo * free; look = b.center;
                    }
                }
                if (best < 0) { Debug.LogWarning("Town look: no " + kind + " stands anywhere"); continue; }
                Take(cam, eye, look, dir, "room_" + kind, 1100, 800);
            }
            cam.fieldOfView = fov;
        }

        static void Take(Camera cam, Vector3 from, Vector3 at, string dir, string name, int w, int h)
        {
            cam.transform.position = from;
            cam.transform.LookAt(at);
            TownBatch.Capture(cam, w, h, Path.Combine(dir, name + ".png"));
        }
    }
}
