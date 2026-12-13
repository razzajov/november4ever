using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// The town's people for the review pictures, at one hour of a weekday: each local stands where their schedule in
    /// Data/locals puts them, when that is out of doors and the town has the place (a door, the bus stop, a bench, the
    /// park, the forecourt of the laundromat), posed as the place asks: sitting on a bench or the steps, waiting at the
    /// stop, walking in the park, standing at a door. Inside a shop or at work they are not seen. Then a few extras from
    /// the residents data, the households in the lots file, out on their own front steps or in their yards, each in the
    /// body of a local who is indoors at that hour, so nobody is seen twice. Pictures only: nothing here is the game's.
    /// </summary>
    public sealed class TownShotPeople
    {
        readonly List<GameObject> _made = new List<GameObject>();

        /// <summary>Places that are out of doors, and the pose each asks for.</summary>
        static string PoseFor(string place)
        {
            if (place == "bench" || place.EndsWith("_bench")) return "sit";
            if (place == "bus_stop" || place.StartsWith("stop_")) return "stand";
            if (place == "park" || place.EndsWith("_gate")) return "walk";
            if (place.EndsWith("_door")) return "stand";
            return null;                                   // inside, or somewhere the town does not draw
        }

        public static TownShotPeople Place(TownRoot root, float hour, StringBuilder report)
        {
            var p = new TownShotPeople();
            try { p.Fill(root, hour, report); }
            catch (Exception e) { report.AppendLine("People: could not place them. " + e.Message); }
            return p;
        }

        void Fill(TownRoot root, float hour, StringBuilder report)
        {
            string dir = Path.Combine(Application.streamingAssetsPath, "Data/locals");
            string hhmm = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(hour), Mathf.RoundToInt((hour % 1f) * 60f));
            var indoors = new List<string>();
            var lines = new List<string>();
            var usedSpots = new List<Vector3>();
            foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
            {
                var j = JObject.Parse(File.ReadAllText(file));
                string id = (string)j["id"] ?? Path.GetFileNameWithoutExtension(file);
                string place = null, activity = null;
                foreach (var e in j["schedule"] ?? new JArray())
                {
                    string from = (string)e["from"], to = (string)e["to"];
                    if (string.CompareOrdinal(from, hhmm) <= 0 && string.CompareOrdinal(hhmm, to) < 0) { place = (string)e["place"]; activity = (string)e["activity"]; break; }
                }
                if (place == null) continue;
                string pose = PoseFor(place);
                var anchor = root.Anchors.Find(place);
                if (pose == null || anchor == null) { indoors.Add(id); continue; }
                // Two people at one bench or one stop stand apart.
                var at = anchor.position;
                int k = usedSpots.Count(s => (s - at).sqrMagnitude < 4f);
                var dice = new System.Random(id.GetHashCode() & 0x7fff);
                var spot = at + anchor.right * (k * 0.9f) + (pose == "walk" ? anchor.forward * (2f + k * 1.5f) + anchor.right * (float)(dice.NextDouble() * 4 - 2) : Vector3.zero);
                usedSpots.Add(at);
                float yaw = anchor.eulerAngles.y + (pose == "walk" ? (float)(dice.NextDouble() * 120 - 60) : pose == "stand" ? (float)(dice.NextDouble() * 50 - 25) : 0f);
                if (Body(id, spot, yaw, pose)) lines.Add(string.Format("  {0,-8} {1,-5} at {2} ({3})", id, pose, place, activity));
                else indoors.Add(id);
            }
            // Extras from the residents data are placed shot by shot (ForView): a household or two out in front in the
            // stretch of street each camera looks down, in the bodies of locals who are indoors now.
            _root = root;
            _bodies = indoors;
            report.AppendLine(string.Format("People at {0}: {1} locals out of doors, {2} indoors or out of town; extras from the households are listed at the end", hhmm, lines.Count, indoors.Count));
            foreach (var l in lines) report.AppendLine(l);
        }

        static bool Inside(List<float[]> poly, Vector3 p)
        {
            bool inside = false;
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            {
                float xi = poly[i][0], zi = poly[i][1], xj = poly[j][0], zj = poly[j][1];
                if ((zi > p.z) != (zj > p.z) && p.x < (xj - xi) * (p.z - zi) / (zj - zi) + xi) inside = !inside;
            }
            return inside;
        }

        static string BlockOf(TownLotsData data, float x, float z)
        {
            foreach (var b in data.Blocks) if (x >= b.Rect[0] && x <= b.Rect[2] && z >= b.Rect[1] && z <= b.Rect[3]) return b.Id;
            return "loose";
        }

        /// <summary>A local's body from Resources/Characters, posed by its own Animator (Speed, Sitting) and frozen.</summary>
        bool Body(string id, Vector3 at, float yaw, string pose)
        {
            var prefab = Resources.Load<GameObject>("Characters/" + id);
            if (prefab == null) return false;
            var go = UnityEngine.Object.Instantiate(prefab);
            go.hideFlags = HideFlags.DontSave;
            go.name = "Person_" + id;
            // Feet on the ground: a sitter on steps or a bench sits down on to its seat height.
            go.transform.position = at + (pose == "sit" ? Vector3.up * 0.02f : Vector3.zero);
            go.transform.rotation = Quaternion.Euler(0, yaw, 0);
            foreach (var c in go.GetComponentsInChildren<Collider>()) c.enabled = false;
            var anim = go.GetComponentInChildren<Animator>();
            if (anim != null && anim.runtimeAnimatorController != null)
            {
                anim.Rebind();
                foreach (var prm in anim.parameters)
                {
                    if (prm.name == "Speed" && prm.type == AnimatorControllerParameterType.Float) anim.SetFloat("Speed", pose == "walk" ? 1.4f : 0f);
                    if (prm.name == "Sitting" && prm.type == AnimatorControllerParameterType.Bool) anim.SetBool("Sitting", pose == "sit");
                    if (prm.name == "Talking" && prm.type == AnimatorControllerParameterType.Bool) anim.SetBool("Talking", false);
                }
                // Let the state machine reach the pose, then hold it part way through a cycle so walkers are mid-stride.
                for (int i = 0; i < 12; i++) anim.Update(0.1f);
                anim.Update(Mathf.Abs(id.GetHashCode() % 10) * 0.05f);
            }
            _made.Add(go);
            return true;
        }

        readonly HashSet<string> _placedLots = new HashSet<string>();
        List<string> _bodies;
        int _nextBody;
        TownRoot _root;

        /// <summary>
        /// Before a picture: if no one is out in the stretch of street the camera looks down, one or two households
        /// there are out in front, in the yard or on the walk (residents data, the bodies of locals who are indoors).
        /// </summary>
        public void ForView(Vector3 from, Vector3 at)
        {
            if (_root == null || _bodies == null || _bodies.Count == 0 || _root.Layout.Lots == null) return;
            var fwd = at - from; fwd.y = 0; fwd.Normalize();
            int seen = 0;
            foreach (var go in _made)
            {
                var d = go.transform.position - from; d.y = 0;
                if (d.magnitude > 6f && d.magnitude < 32f && Vector3.Angle(fwd, d) < 24f) seen++;
            }
            if (seen >= 2) return;
            var cands = new List<(LotSpec lot, float dist)>();
            foreach (var lot in _root.Layout.Lots.Lots)
            {
                if (_placedLots.Contains(lot.Id) || lot.Vacant || string.IsNullOrEmpty(lot.Household) || lot.Buildings.Count == 0 || lot.Buildings[0].Style != "house") continue;
                if (lot.Household.StartsWith("nobody") || lot.Household.Contains("boarded") || lot.Household.Contains("empty")) continue;
                var b = lot.Buildings[0];
                var d = new Vector3(b.X, from.y, b.Z) - from; d.y = 0;
                float dist = d.magnitude;
                if (dist < 8f || dist > 34f || Vector3.Angle(fwd, d) > 27f) continue;
                cands.Add((lot, dist));
            }
            cands.Sort((p, q) => p.dist.CompareTo(q.dist));
            for (int i = 0; i < cands.Count && seen < 2; i += 2)
            {
                if (Extra(cands[i].lot, i % 4 == 0)) seen++;
            }
        }

        bool Extra(LotSpec lot, bool walking)
        {
            var b = lot.Buildings[0];
            var rot = Quaternion.Euler(0, b.Yaw, 0);
            float door = b.Doors != null && b.Doors.Length > 0 ? b.Doors[0] : 0f;
            float outBy = 2.6f;
            if (walking)
            {
                while (outBy < 14f && Inside(lot.Outline, new Vector3(b.X, 0, b.Z) + rot * new Vector3(door, 0, outBy))) outBy += 0.5f;
                outBy += 1.3f;
                if (outBy > 15f) { walking = false; outBy = 2.6f; }
            }
            var spot = new Vector3(b.X, _root.Layout.CurbHeight - (walking ? 0f : 0.03f), b.Z) + rot * new Vector3(door + (walking ? 0f : 1.4f), 0, outBy);
            spot.y += TownTerrain.Height(spot);
            string body = _bodies[_nextBody++ % _bodies.Count];
            int n = lot.Id.GetHashCode() & 0xff;
            float yaw = walking ? b.Yaw + (n % 2 == 0 ? 90f : -90f) : b.Yaw + (n % 80 - 40);
            if (!Body(body, spot, yaw, walking ? "walk" : "stand")) return false;
            _placedLots.Add(lot.Id);
            Report.AppendLine(string.Format("  extra    {0,-5} at {1} ({2}), in {3}'s body", walking ? "walk" : "stand", lot.Id, lot.Household.Length > 50 ? lot.Household.Substring(0, 50) : lot.Household, body));
            return true;
        }

        public StringBuilder Report = new StringBuilder();

        public void Clear()
        {
            foreach (var go in _made) if (go != null) UnityEngine.Object.DestroyImmediate(go);
            _made.Clear();
        }
    }
}
