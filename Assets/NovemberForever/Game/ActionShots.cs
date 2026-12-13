using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// A look at what bodies do, for checking seats and actions without a person at the keyboard.
    /// Start the game with -nf-autoplay -nf-actions. At several hours of one day it puts everyone where
    /// their day has them, logs what each body is doing (pose, seat, hands, where the hips are against
    /// the seat) and takes close pictures of people sitting, lying, leaning or holding something. Then
    /// the player sits on a bench and a bar stool, stands up and runs, and a child runs. Pictures and
    /// actions.txt go to the autoplay folder next to the game.
    /// </summary>
    public sealed class ActionShots : MonoBehaviour
    {
        GameRoot game;
        string outDir;
        StreamWriter log;
        Camera cam;
        Behaviour follow;
        int shot;

        public IEnumerator Run(GameRoot root, string dir)
        {
            game = root;
            outDir = dir;
            log = new StreamWriter(Path.Combine(outDir, "actions.txt")) { AutoFlush = true };
            cam = Camera.main;
            follow = cam != null ? cam.GetComponent<FollowCamera>() : null;
            yield return Script();
            log.Close();
        }

        void Log(string text) { log.WriteLine("[" + game.Session.Clock.Label + "] " + text); }

        IEnumerator Shot(string label)
        {
            yield return new WaitForEndOfFrame();
            shot++;
            ScreenCapture.CaptureScreenshot(Path.Combine(outDir, "a" + shot.ToString("000") + "-" + label + ".png"));
            yield return null;
            yield return null;
        }

        /// <summary>Take the camera off the player and put it here.</summary>
        IEnumerator Look(Vector3 from, Vector3 at)
        {
            if (follow != null) follow.enabled = false;
            cam.transform.position = from;
            cam.transform.LookAt(at);
            // A few frames for anything that was off screen to be posed again.
            for (int i = 0; i < 4; i++) yield return null;
        }

        void Free() { if (follow != null) follow.enabled = true; }

        /// <summary>From in front and a little to the side of someone, at about eye height, and from their side.</summary>
        IEnumerator Close(LocalActor a, string label)
        {
            // Where the seat is against the model it belongs to: in the prop's own space, from every prop of that kind close by.
            var seat = a.SeatNow;
            var markers = new List<GameObject>();
            if (seat != null)
            {
                var props = GameObject.Find("Props");
                if (props != null)
                    foreach (Transform t in props.transform)
                        if (t.name == seat.Kind && (t.position - seat.Position).sqrMagnitude < 6f)
                        {
                            Vector3 local = Quaternion.Inverse(t.rotation) * (seat.Position - t.position);
                            Log("    " + a.Id + "'s seat in its " + t.name + " at " + t.position + " yaw " + t.eulerAngles.y.ToString("0") + ": local x " + local.x.ToString("0.00") + " y " + local.y.ToString("0.00") + " z " + local.z.ToString("0.00")
                                + ", facing " + (Quaternion.Inverse(t.rotation) * seat.Rotation).eulerAngles.y.ToString("0"));
                        }
                var m = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(m.GetComponent<Collider>());
                m.transform.position = seat.Position + Vector3.up * seat.Height;
                m.transform.localScale = new Vector3(0.06f, 0.06f, 0.06f);
                markers.Add(m);
            }
            Vector3 p = a.transform.position;
            Vector3 f = a.transform.forward, r = a.transform.right;
            float chest = a.SeatNow != null ? a.SeatNow.Height + 0.35f : 1.0f;
            if (a.BodyNow == BodyActions.Lie) chest = a.SeatNow.Height + 0.1f;
            Vector3 at = p + Vector3.up * chest;
            yield return Look(p + f * 1.9f + r * 0.9f + Vector3.up * (chest + 0.5f), at);
            yield return Shot(label + "-front");
            yield return Look(p + r * 2.0f - f * 0.3f + Vector3.up * (chest + 0.4f), at);
            yield return Shot(label + "-side");
            foreach (var m in markers) Destroy(m);
        }

        IEnumerator At(int day, int minute)
        {
            var g = game.Session;
            g.Clock.SkipTo(day, minute);
            g.Tick();
            foreach (var a in game.Locals) a.Warp();
            yield return new WaitForSecondsRealtime(2.5f);
        }

        string Describe(LocalActor a)
        {
            var where = game.Session.Residents.WhereIs(a.Id);
            string text = a.Id + " at " + where.Place + " (" + where.Activity + "): wants " + a.DoingNow + "; is " + a.BodyNow
                + (a.HandsNow != BodyActions.NoHands ? " + " + a.HandsNow + (a.PropNow.Length > 0 ? " (" + a.PropNow + ")" : "") : "");
            var seat = a.SeatNow;
            if (seat != null)
            {
                float top = seat.Position.y + seat.Height;
                var rig = a.GetComponentInChildren<BodyRig>();
                text += "; on " + seat.Kind + " h" + seat.Height.ToString("0.00");
                if (rig != null && rig.Hips != null) text += ", hips " + (rig.Hips.position.y - top).ToString("+0.00;-0.00") + " over seat";
                if (rig != null && rig.LeftFoot != null && rig.RightFoot != null)
                    text += ", feet " + (Mathf.Min(rig.LeftFoot.position.y, rig.RightFoot.position.y) - seat.Position.y).ToString("+0.00;-0.00") + " over floor";
                text += ", " + (a.transform.position - seat.Position).magnitude.ToString("0.00") + " m from seat point";
            }
            return text;
        }

        IEnumerator Script()
        {
            var g = game.Session;
            var seats = TownSeats.Current;
            if (seats == null) { Log("FAILED no seats in town"); yield break; }
            Log("Seats: " + seats.Seats.Count + " in all. " + string.Join(", ", seats.Seats.GroupBy(s => s.Kind).OrderBy(k => k.Key).Select(k => k.Key + " " + k.Count()).ToArray()));
            if (g.BodyProblem != null) Log("Body problem: " + g.BodyProblem);
            // Every prop kind in the town, so kinds that should be seats and are not show up.
            Log("Prop kinds: " + string.Join(", ", seats.PropKinds.Select(k => k.Key + " " + k.Value).ToArray()));

            int day = g.Clock.Day + 1;
            string[] times = { "05:30", "07:30", "09:30", "12:30", "16:00", "19:30", "21:30", "02:00" };
            var shotOf = new HashSet<string>();
            int last = -1;
            foreach (var t in times)
            {
                int minute = TimeUtil.ParseHm(t);
                if (minute <= last) day++;   // past midnight: the next day
                last = minute;
                yield return At(day, minute);
                Log("=== " + t);
                var taken = new Dictionary<TownSeats.Seat, string>();
                int shots = 0;
                foreach (var a in game.Locals)
                {
                    if (!a.Visible) continue;
                    Log("  " + Describe(a));
                    var s = a.SeatNow;
                    if (s != null)
                    {
                        if (taken.ContainsKey(s)) Log("  FAILED " + a.Id + " shares a seat with " + taken[s]);
                        else taken[s] = a.Id;
                    }
                    bool interesting = a.BodyNow != BodyActions.Stand || a.HandsNow != BodyActions.NoHands;
                    string key = a.Id + "/" + a.BodyNow + "/" + (s != null ? s.Kind : "") + "/" + a.HandsNow;
                    if (interesting && shots < 14 && shotOf.Add(key))
                    {
                        shots++;
                        yield return Close(a, t.Replace(":", "") + "-" + a.Id + "-" + a.BodyNow + (s != null ? "-" + s.Kind.Replace("seat:", "") : "") + (a.HandsNow != BodyActions.NoHands ? "-" + a.HandsNow : ""));
                    }
                }
            }
            Free();

            // The player sits on a bench and a bar stool, and gets up again, by day.
            yield return At(day + 1, 11 * 60);
            var player = game.Player;
            foreach (var kind in new[] { "bench", "bar_stool", "seat:stool", "seat:booth_right" })
            {
                var seat = seats.Seats.Where(s => s.Kind == kind && s.Free).OrderBy(s => (s.Position - player.transform.position).sqrMagnitude).FirstOrDefault();
                if (seat == null) { Log("player: no free " + kind); continue; }
                Vector3 to = seat.Position - seat.Approach;
                player.Teleport(seat.Approach + Vector3.up * 0.2f, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
                yield return new WaitForSecondsRealtime(0.6f);
                bool sat = game.SitDown();
                yield return new WaitForSecondsRealtime(1.5f);
                Log("player sat on " + kind + ": " + sat + (player.Seat != null ? " (" + player.Seat.Kind + ")" : ""));
                yield return Shot("player-sit-" + kind.Replace("seat:", ""));
                Vector3 p = player.transform.position, f = player.transform.forward, r = player.transform.right;
                yield return Look(p + f * 1.8f + r * 0.8f + Vector3.up * 1.3f, p + Vector3.up * (seat.Height + 0.35f));
                yield return Shot("player-sit-" + kind.Replace("seat:", "") + "-front");
                Free();
                player.ScriptedMove = new Vector2(0, -1);
                yield return null;
                yield return null;
                player.ScriptedMove = null;
                yield return new WaitForSecondsRealtime(0.8f);
                Log("player stood up: " + !player.Seated + " at " + player.transform.position + ", seat free again " + seat.Free);
                yield return Shot("player-stood-" + kind.Replace("seat:", ""));
            }

            // The player runs, then walks, down a clear stretch of street by the diner.
            Vector3 door = game.AnchorPosition("diner_door"), start = door;
            float runYaw = 90f;
            bool found = false;
            foreach (var k in new[] { 3f, 5f, 7f, 9f, 2f })
            {
                foreach (var side in new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left })
                {
                    Vector3 along = new Vector3(side.z, 0, -side.x);
                    UnityEngine.AI.NavMeshHit near, block;
                    if (!UnityEngine.AI.NavMesh.SamplePosition(door + side * k, out near, 0.5f, UnityEngine.AI.NavMesh.AllAreas)) continue;
                    foreach (var dir in new[] { along, -along })
                        if (!UnityEngine.AI.NavMesh.Raycast(near.position, near.position + dir * 22f, out block, UnityEngine.AI.NavMesh.AllAreas))
                        { start = near.position; runYaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; found = true; break; }
                    if (found) break;
                }
                if (found) break;
            }
            Log("run start " + start + " yaw " + runYaw + (found ? "" : " (no clear stretch found)"));
            player.Teleport(start + Vector3.up * 0.2f, runYaw);
            yield return new WaitForSecondsRealtime(0.5f);
            Vector3 from = player.transform.position;
            float t0 = Time.time;
            player.ScriptedBrisk = true;
            player.ScriptedMove = new Vector2(0, 1);
            for (int i = 0; i < 3; i++) { yield return new WaitForSecondsRealtime(0.45f); yield return Shot("player-run-" + (i + 1)); }
            var body = player.GetComponentInChildren<Animator>();
            if (body != null) Log("player running: Running " + body.GetBool("Running") + ", speed " + body.GetFloat("Speed").ToString("0.0") + ", animator x" + body.speed.ToString("0.00")
                + ", covered " + ((player.transform.position - from).magnitude / Mathf.Max(0.01f, Time.time - t0)).ToString("0.0") + " m/s");
            from = player.transform.position; t0 = Time.time;
            player.ScriptedBrisk = false;
            for (int i = 0; i < 2; i++) { yield return new WaitForSecondsRealtime(0.6f); yield return Shot("player-walk-" + (i + 1)); }
            if (body != null) Log("player walking: Running " + body.GetBool("Running") + ", speed " + body.GetFloat("Speed").ToString("0.0") + ", animator x" + body.speed.ToString("0.00")
                + ", covered " + ((player.transform.position - from).magnitude / Mathf.Max(0.01f, Time.time - t0)).ToString("0.0") + " m/s");
            player.ScriptedMove = null;

            // A child runs when there is far to go: put Cody well away from where he is going and watch.
            var cody = game.Locals.FirstOrDefault(a => a.Id == "cody");
            if (cody != null)
            {
                yield return At(day + 1, 15 * 60 + 30);
                Vector3 spot;
                if (cody.Visible && game.StandSpot(g.Residents.WhereIs("cody").Place, out spot))
                {
                    Vector3 away = spot + new Vector3(25f, 0, 0);
                    UnityEngine.AI.NavMeshHit hit;
                    if (UnityEngine.AI.NavMesh.SamplePosition(away, out hit, 6f, UnityEngine.AI.NavMesh.AllAreas)) cody.transform.position = hit.position;
                    for (int i = 0; i < 4; i++)
                    {
                        yield return new WaitForSecondsRealtime(0.5f);
                        Vector3 p = cody.transform.position;
                        yield return Look(p + cody.transform.right * 3.5f + cody.transform.forward * 1.5f + Vector3.up * 1.4f, p + Vector3.up * 0.8f);
                        var an = cody.GetComponentInChildren<Animator>();
                        Log("cody: running " + cody.RunningNow + (an != null ? ", Running " + an.GetBool("Running") + ", speed " + an.GetFloat("Speed").ToString("0.0") : "") + ", " + (p - spot).magnitude.ToString("0.0") + " m to go");
                        yield return Shot("cody-run-" + (i + 1));
                    }
                }
                else Log("cody not visible at 15:30 day " + (day + 1));
                Free();
            }
            Log("DONE");
        }
    }
}
