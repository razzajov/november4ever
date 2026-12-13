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
    /// Only the blocks in the lots file are shot; the pilot block also keeps its own 33 cameras in TownPilotShots.
    ///
    /// The rule for a block: find the streets in the layout that run along a side of the block's rect (the side lies at the
    /// street's centre line plus half the road and the sidewalk), and take the one that runs along it for the longest
    /// stretch; with no street, the alley that runs along a side. Stand in the middle of that sidewalk (or alley) at the
    /// middle of the stretch, 1.7 m up, and look along it toward the end farther from the middle of the town, aiming 1 m
    /// inside the block's corner at 2.2 m so the fronts are in view. Then, if a prop stands within 3.5 m in the lower two
    /// thirds of the picture (a parked car, a pole, a mailbox, a tree; buildings, fences and ground do not count), step back
    /// along the street 3 m at a time, up to five times, and if that does not clear it, lift the eye to 3 m and try again.
    /// A block with no street or alley on any side is not shot. FixedCameras overrides the rule for named blocks.
    ///
    /// Each block also gets one alley view: the longest alley run inside its rect, standing in the alley's middle 4 m in
    /// from the end nearer the middle of the town, 1.7 m up, looking along it to the far end, cleared the same way.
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
                // The off-map pockets (Birchwood at x 900) stand on their own flat ground well past the town's terrain;
                // from the air they read as a slab floating over the hills. The whole town lies within 700 m of these cameras.
                cam.farClipPlane = 850f;
                // The heights are above the ground under the camera: north of the town the hills stand higher than 34 m.
                Shot(cam, new Vector3(mid.x - reach, 46f, mid.y - reach), centre, outDir, "town_air_from_south_west", true, report);
                Shot(cam, new Vector3(mid.x + reach, 40f, mid.y - reach), centre, outDir, "town_air_from_south_east", true, report);
                Shot(cam, new Vector3(mid.x, 34f, maxZ + reach * 0.4f), centre, outDir, "town_air_from_north", true, report);
                RenderSettings.fog = fog;
                cam.farClipPlane = 1500f;

                var streets = root.Layout.Streets;
                var alleys = root.Layout.Lots.Alleys;
                var others = OtherRenderers(root);
                foreach (var b in blocks)
                {
                    Vector3 from, at;
                    Vector2 along;
                    string on;
                    Vector3 fixedFrom, fixedAt;
                    if (FixedCameras.TryGetValue(b.Id, out var fixedCam))
                    {
                        // A block whose rule view says nothing (flats_w2: the long blank flank of the flats) gets its camera by hand.
                        fixedFrom = fixedCam.from; fixedAt = fixedCam.at; on = fixedCam.on;
                        from = fixedFrom; at = fixedAt;
                        var d = new Vector2(at.x - from.x, at.z - from.z).normalized; along = d;
                    }
                    else
                    {
                        Vector2 stand, outward, far;
                        if (!PickFront(b, streets, alleys, mid, out stand, out along, out outward, out far, out on))
                        {
                            report.AppendLine($"town_{b.Id}: no street or alley along any side; not shot");
                            continue;
                        }
                        var aim = far - along * 1f - outward * 1f;
                        at = new Vector3(aim.x, 2.2f, aim.y);
                        from = new Vector3(stand.x, Eye, stand.y);
                    }
                    string moved = Clear(cam, others, ref from, at, along);
                    report.AppendLine($"town_{b.Id}: on {on}" + moved);
                    Shot(cam, from, at, outDir, "town_" + b.Id, true, report);
                    if (b.Id == "flats_w2")
                    {
                        // From Furnace Street at eye height the schoolyard's south fence fills the picture, so a second view over it.
                        var over = new Vector3(-52f, 5f, -331f);
                        Shot(cam, over, new Vector3(-52f, 0.5f, -290f), outDir, "town_flats_w2_over_the_fence", true, report);
                    }
                }

                // One view down each block's alley, like the pilot's 10 to 17: the longest alley run inside the block, standing
                // in its middle 4 m in from the end nearer the middle of the town, looking along it to the far end.
                foreach (var b in blocks)
                {
                    float x0 = b.Rect[0], z0 = b.Rect[1], x1 = b.Rect[2], z1 = b.Rect[3];
                    Vector2 bestA = Vector2.zero, bestB = Vector2.zero; float bestLen = 0f; string bestId = null;
                    foreach (var al in alleys)
                        for (int i = 1; i < al.Points.Count; i++)
                        {
                            var p = new Vector2(al.Points[i - 1][0], al.Points[i - 1][1]);
                            var q = new Vector2(al.Points[i][0], al.Points[i][1]);
                            // Clip the run to the block's rect.
                            Vector2 c0, c1;
                            if (!Clip(p, q, x0, z0, x1, z1, out c0, out c1)) continue;
                            float len = (c1 - c0).magnitude;
                            if (len > bestLen) { bestLen = len; bestA = c0; bestB = c1; bestId = al.Id; }
                        }
                    if (bestId == null || bestLen < 12f) { report.AppendLine($"alley_{b.Id}: no alley inside the block; not shot"); continue; }
                    var near = (bestA - mid).sqrMagnitude <= (bestB - mid).sqrMagnitude ? bestA : bestB;
                    var farEnd = near == bestA ? bestB : bestA;
                    var dir = (farEnd - near).normalized;
                    var stand = near + dir * 4f;
                    var from = new Vector3(stand.x, Eye, stand.y);
                    var at = new Vector3(farEnd.x, 1.9f, farEnd.y);
                    string moved = Clear(cam, others, ref from, at, dir);      // steps back toward the alley mouth
                    report.AppendLine($"alley_{b.Id}: down {bestId}" + moved);
                    Shot(cam, from, at, outDir, "alley_" + b.Id, true, report);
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

        /// <summary>Blocks whose camera is set by hand, not by the rule.</summary>
        static readonly Dictionary<string, (Vector3 from, Vector3 at, string on)> FixedCameras = new Dictionary<string, (Vector3, Vector3, string)>
        {
            // On Furnace Street, looking north into the schoolyard.
            { "flats_w2", (new Vector3(-52f, Eye, -328f), new Vector3(-52f, 1.6f, -290f), "street furnace (fixed camera)") },
        };

        /// <summary>
        /// Step back along the way 3 m at a time, up to five times, then lift the eye to 3 m and step back again, until
        /// nothing stands near. Returns what was done, for the report.
        /// </summary>
        static string Clear(Camera cam, List<Renderer> others, ref Vector3 from, Vector3 at, Vector2 back)
        {
            var start = from;
            string moved = "";
            for (int tryNo = 0; tryNo < 12; tryNo++)
            {
                if (!Blocked(cam, others, from, at)) return moved;
                if (tryNo < 5) { from = start - new Vector3(back.x, 0, back.y) * 3f * (tryNo + 1); moved = $", stepped back {3 * (tryNo + 1)} m"; }
                else if (tryNo == 5) { from = new Vector3(start.x, 3f, start.z); moved = ", lifted to 3 m"; }
                else { from = new Vector3(start.x, 3f, start.z) - new Vector3(back.x, 0, back.y) * 3f * (tryNo - 5); moved = $", lifted to 3 m, stepped back {3 * (tryNo - 5)} m"; }
            }
            return moved + (Blocked(cam, others, from, at) ? ", STILL BLOCKED" : "");
        }

        /// <summary>Every renderer that is not a prop: buildings, ground, fences, walls. The near test hides them.</summary>
        static List<Renderer> OtherRenderers(TownRoot root)
        {
            var props = root.transform.Find("Props");
            var list = new List<Renderer>();
            foreach (var r in root.GetComponentsInChildren<Renderer>())
                if (props == null || !r.transform.IsChildOf(props)) list.Add(r);
            return list;
        }

        /// <summary>The part of the segment p-q inside the rect, if any.</summary>
        static bool Clip(Vector2 p, Vector2 q, float x0, float z0, float x1, float z1, out Vector2 c0, out Vector2 c1)
        {
            float t0 = 0f, t1 = 1f; var d = q - p;
            c0 = c1 = Vector2.zero;
            foreach (var (pd, qv) in new[] { (-d.x, p.x - x0), (d.x, x1 - p.x), (-d.y, p.y - z0), (d.y, z1 - p.y) })
            {
                if (Mathf.Abs(pd) < 1e-6f) { if (qv < 0) return false; continue; }
                float t = qv / pd;
                if (pd < 0) { if (t > t1) return false; if (t > t0) t0 = t; }
                else { if (t < t0) return false; if (t < t1) t1 = t; }
            }
            c0 = p + d * t0; c1 = p + d * t1;
            return true;
        }

        /// <summary>The longest stretch of street (else alley) along a side of the block, and where to stand on it.</summary>
        static bool PickFront(LotBlockSpec b, List<StreetSpec> streets, List<AlleySpec> alleys, Vector2 mid,
            out Vector2 stand, out Vector2 along, out Vector2 outward, out Vector2 far, out string on)
        {
            stand = along = outward = far = Vector2.zero; on = null;
            float x0 = b.Rect[0], z0 = b.Rect[1], x1 = b.Rect[2], z1 = b.Rect[3];
            float best = 0f;
            // Candidate lines: (fixed coordinate, runs along x?, from, to, sidewalk centre offset from the block side, name)
            var lines = new List<(float c, bool alongX, float s0, float s1, float half, float width, string name)>();
            foreach (var st in streets)
            {
                bool alongX = Mathf.Abs(st.Start[1] - st.End[1]) < 0.01f;
                bool alongZ = Mathf.Abs(st.Start[0] - st.End[0]) < 0.01f;
                if (!alongX && !alongZ) continue;
                float c = alongX ? st.Start[1] : st.Start[0];
                float a0 = alongX ? Mathf.Min(st.Start[0], st.End[0]) : Mathf.Min(st.Start[1], st.End[1]);
                float a1 = alongX ? Mathf.Max(st.Start[0], st.End[0]) : Mathf.Max(st.Start[1], st.End[1]);
                lines.Add((c, alongX, a0, a1, st.RoadWidth * 0.5f + st.SidewalkWidth, st.SidewalkWidth, "street " + st.Id));
            }
            foreach (var al in alleys)
                for (int i = 1; i < al.Points.Count; i++)
                {
                    var p = al.Points[i - 1]; var q = al.Points[i];
                    bool alongX = Mathf.Abs(p[1] - q[1]) < 0.3f, alongZ = Mathf.Abs(p[0] - q[0]) < 0.3f;
                    if (!alongX && !alongZ) continue;
                    float c = alongX ? (p[1] + q[1]) * 0.5f : (p[0] + q[0]) * 0.5f;
                    lines.Add((c, alongX, Mathf.Min(alongX ? p[0] : p[1], alongX ? q[0] : q[1]), Mathf.Max(alongX ? p[0] : p[1], alongX ? q[0] : q[1]),
                        al.Width * 0.5f, -al.Width, "alley " + al.Id));
                }
            foreach (bool streetsFirst in new[] { true, false })
            {
                foreach (var ln in lines)
                {
                    bool isStreet = ln.width > 0;
                    if (isStreet != streetsFirst) continue;
                    // The four sides: (coordinate, along x?, outward sign)
                    var sides = new[] { (z0, true, -1f), (z1, true, 1f), (x0, false, -1f), (x1, false, 1f) };
                    foreach (var sd in sides)
                    {
                        if (sd.Item2 != ln.alongX) continue;
                        float side = sd.Item1, sign = sd.Item3;
                        // The street's centre line must lie outside the side, at half the road plus the sidewalk (an alley's at half its width).
                        float gap = (ln.c - side) * sign;
                        if (Mathf.Abs(gap - ln.half) > 1.5f) continue;
                        float s0 = Mathf.Max(ln.s0, sd.Item2 ? x0 : z0), s1 = Mathf.Min(ln.s1, sd.Item2 ? x1 : z1);
                        float len = s1 - s0;
                        if (len <= best) continue;
                        best = len;
                        float off = isStreet ? ln.width * 0.5f : ln.half;               // middle of the sidewalk, or the alley's middle
                        float m = (s0 + s1) * 0.5f;
                        outward = sd.Item2 ? new Vector2(0, sign) : new Vector2(sign, 0);
                        var e0 = sd.Item2 ? new Vector2(s0, side) : new Vector2(side, s0);
                        var e1 = sd.Item2 ? new Vector2(s1, side) : new Vector2(side, s1);
                        far = (e0 - mid).sqrMagnitude >= (e1 - mid).sqrMagnitude ? e0 : e1;
                        var centre = sd.Item2 ? new Vector2(m, side) : new Vector2(side, m);
                        stand = centre + outward * off;
                        along = (far - centre).normalized;
                        on = ln.name;
                    }
                }
                if (best > 0f) return true;
            }
            return false;
        }

        /// <summary>
        /// A prop stands within 3.5 m in the lower two thirds of the picture: a parked car, a pole, a mailbox, a hydrant, a
        /// tree. Everything else (buildings, ground, fences, walls) is hidden for the test, so a block's own fronts beside the
        /// sidewalk never count.
        /// </summary>
        static bool Blocked(Camera cam, List<Renderer> others, Vector3 from, Vector3 at)
        {
            foreach (var r in others) r.enabled = false;
            from.y += TownTerrain.Height(from); at.y += TownTerrain.Height(at);
            cam.transform.position = from;
            cam.transform.LookAt(at);
            float far = cam.farClipPlane; var flags = cam.clearFlags; var bg = cam.backgroundColor;
            cam.farClipPlane = 3.5f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.magenta;
            var rt = new RenderTexture(172, 96, 24);
            cam.targetTexture = rt;
            cam.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(172, 96, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 172, 96), 0, 0); tex.Apply();
            RenderTexture.active = prev; cam.targetTexture = null; rt.Release();
            cam.farClipPlane = far; cam.clearFlags = flags; cam.backgroundColor = bg;
            int hit = 0, n = 0;
            for (int y = 0; y < 64; y++)                 // the lower two thirds
                for (int x = 0; x < 172; x++)            // the whole width
                {
                    var c = tex.GetPixel(x, y); n++;
                    if (!(c.r > 0.95f && c.g < 0.05f && c.b > 0.95f)) hit++;
                }
            UnityEngine.Object.DestroyImmediate(tex);
            foreach (var r in others) r.enabled = true;
            return hit > n * 0.02f;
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
