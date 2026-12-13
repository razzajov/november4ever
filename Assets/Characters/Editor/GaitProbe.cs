// Measures how a gait clip travels against the way the body faces, from the stance foot's slide: an in-place cycle
// slides the planted foot straight back when the stride is square, and off to one side when the clip strides at an
// angle. Prints, per local, the angle and the ground speed the feet imply. The game turns the model back by the angle
// (BodyAnimation.WalkYawCorrection / RunYawCorrection) and plays the clip at the measured speed (WalkClipSpeed / RunClipSpeed).
//   Unity -batchmode -projectPath . -executeMethod NovemberForever.Characters.GaitProbe.Run -quit   (writes Logs/gait_probe.txt)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NovemberForever.Game;
using UnityEditor;
using UnityEngine;

namespace NovemberForever.Characters
{
    public static class GaitProbe
    {
        [MenuItem("November Forever/Characters/Probe Gaits")]
        public static void Run()
        {
            var sb = new StringBuilder();
            var all = new Dictionary<string, List<float>>();
            var speeds = new Dictionary<string, List<float>>();
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Characters/Resources/Characters" }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var go = (GameObject)Object.Instantiate(prefab);
                var anim = go.GetComponent<Animator>();
                var rig = go.GetComponent<BodyRig>();
                if (anim == null || rig == null || rig.LeftFoot == null || rig.RightFoot == null || anim.runtimeAnimatorController == null) { Object.DestroyImmediate(go); continue; }
                foreach (var clipName in new[] { "walk", "run" })
                {
                    var clip = anim.runtimeAnimatorController.animationClips.FirstOrDefault(c => c.name == clipName);
                    if (clip == null) continue;
                    int frames = Mathf.RoundToInt(clip.length * clip.frameRate);
                    var l = new List<Vector3>(); var r = new List<Vector3>();
                    for (int f = 0; f <= frames; f++)
                    {
                        clip.SampleAnimation(go, f / clip.frameRate);
                        l.Add(go.transform.InverseTransformPoint(rig.LeftFoot.position));
                        r.Add(go.transform.InverseTransformPoint(rig.RightFoot.position));
                    }
                    // Stance: the lower foot, while it is within 3 cm of its lowest. Its slide per frame, summed.
                    Vector3 slide = Vector3.zero; int stance = 0;
                    float lowL = l.Min(p => p.y), lowR = r.Min(p => p.y);
                    for (int f = 1; f <= frames; f++)
                    {
                        bool leftDown = l[f].y < r[f].y;
                        var feet = leftDown ? l : r; float low = leftDown ? lowL : lowR;
                        if (feet[f].y - low > 0.03f || feet[f - 1].y - low > 0.03f) continue;
                        Vector3 d = feet[f] - feet[f - 1]; d.y = 0;
                        if (d.magnitude > 0.2f) continue;   // the other foot just landed
                        slide += d; stance++;
                    }
                    if (stance < 3) continue;
                    // The planted foot slides back along the travel: the body travels along -slide.
                    Vector3 travel = -slide;
                    float angle = Mathf.Atan2(travel.x, travel.z) * Mathf.Rad2Deg;
                    float speed = slide.magnitude / (stance / clip.frameRate);
                    sb.AppendLine($"{go.name.Replace("(Clone)", "")} {clipName}: travel {angle:+0.0;-0.0} deg off facing (+ = to the right), ground speed {speed:0.00} m/s over {stance} stance frames");
                    if (!all.ContainsKey(clipName)) { all[clipName] = new List<float>(); speeds[clipName] = new List<float>(); }
                    all[clipName].Add(angle); speeds[clipName].Add(speed);
                }
                Object.DestroyImmediate(go);
            }
            foreach (var k in all.Keys)
            {
                var a = all[k].OrderBy(x => x).ToList(); var s = speeds[k].OrderBy(x => x).ToList();
                sb.AppendLine($"== {k}: angle median {a[a.Count / 2]:+0.0;-0.0} (range {a[0]:+0.0;-0.0} to {a[a.Count - 1]:+0.0;-0.0}), speed median {s[s.Count / 2]:0.00} m/s (range {s[0]:0.00} to {s[s.Count - 1]:0.00}), {a.Count} locals");
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/gait_probe.txt", sb.ToString());
            Debug.Log("[gait]\n" + sb);
        }
    }
}
