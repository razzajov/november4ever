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

        static float Flat(Vector3 v) { v.y = 0; return v.magnitude; }

        string Describe(LocalActor a)
        {
            var where = game.Session.Residents.WhereIs(a.Id);
            string text = a.Id + " at " + where.Place + " (" + where.Activity + "): wants " + a.DoingNow + "; is " + a.BodyNow
                + (a.HandsNow != BodyActions.NoHands ? " + " + a.HandsNow + (a.PropNow.Length > 0 ? " (" + a.PropNow + ")" : "") : "");
            var seat = a.SeatNow;
            if (seat == null && TownSeats.Current != null)
            {
                // Standing where a seat is (inside a booth bench, on a stool) would be wrong with the sitting switched off.
                var near = TownSeats.Current.Seats.OrderBy(x => Flat(x.Position - a.transform.position)).FirstOrDefault();
                if (near != null && Flat(near.Position - a.transform.position) < 0.35f) text += "; STANDING ON A SEAT SPOT (" + near.Kind + ")";
            }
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
            Log("Seats open: " + game.SeatsOpen);
            Log("Seats: " + seats.Seats.Count + " in all. " + string.Join(", ", seats.Seats.GroupBy(s => s.Kind).OrderBy(k => k.Key).Select(k => k.Key + " " + k.Count()).ToArray()));
            if (g.BodyProblem != null) Log("Body problem: " + g.BodyProblem);
            // Every prop kind in the town, so kinds that should be seats and are not show up.
            Log("Prop kinds: " + string.Join(", ", seats.PropKinds.Select(k => k.Key + " " + k.Value).ToArray()));

            int day = g.Clock.Day + 1;

            // First, before any day is skipped (skipped shifts cost the job): Tyler at work. Find the first shift he can
            // clock in for, stand by a diner stool, and see what E and F do on the clock.
            for (int d = g.Clock.Day; d <= g.Clock.Day + 2; d++)
            {
                yield return At(d, 7 * 60 + 55);
                var stool = seats.Seats.Where(x => x.Kind == "seat:stool" && x.Free).OrderBy(x => x.Position.x).FirstOrDefault();
                if (stool == null) break;
                Vector3 to = stool.Position - stool.Approach;
                game.Player.Teleport(stool.Approach + Vector3.up * 0.2f, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
                yield return new WaitForSecondsRealtime(0.6f);
                string cannot = g.Economy.CannotClockIn();
                if (cannot != null) { Log("on shift test, day " + d + ": cannot clock in: " + cannot); continue; }
                Log("on shift test, day " + d + ": clock in -> " + (g.Economy.ClockIn() ?? "on the clock"));
                yield return new WaitForSecondsRealtime(0.5f);
                var step = game.NearStep();
                game.Interact();
                yield return new WaitForSecondsRealtime(0.8f);
                Log("interact by a stool on shift: at work " + game.AtWork() + ", on shift " + g.Economy.OnShift + ", F step here " + (step != null ? step.Label : "none")
                    + " -> menu open " + game.ListOpen + (game.ListOpen ? " [" + string.Join(" | ", game.ListLabels().ToArray()) + "]" : "") + ", seated " + game.Player.Seated);
                yield return Shot("interact-stool-on-shift");
                if (game.ListOpen) game.CloseList();
                if (game.Player.Seated) { game.Player.ScriptedMove = new Vector2(0, -1); yield return null; yield return null; game.Player.ScriptedMove = null; }
                // F where the fryer is: the work steps are still there with a seat in reach.
                {
                    Vector3 fryer = game.AnchorPosition("diner_kitchen");
                    game.Player.Teleport(fryer + Vector3.up * 0.2f, 180f);
                    yield return new WaitForSecondsRealtime(0.6f);
                    var s2 = game.NearStep();
                    Log("at the fryer on shift: F step " + (s2 != null ? s2.Label + (s2.NotYet != null ? " (not yet: " + s2.NotYet + ")" : "") : "none") + "; a seat in E's reach " + (game.NearSeat() != null));
                    yield return Shot("on-shift-fryer");
                }
                Log("clock out -> " + (g.Economy.ClockOut() ?? "off the clock"));
                break;
            }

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

            // Getting up and leaving: people seated at the diner at 12:30 whose day moves on by 13:45 walk out through the
            // door on their own, with no warp. Each should cover ground and not stick at a seat, a table or the door.
            yield return At(day + 1, 12 * 60 + 30);
            var seatedAt1230 = game.Locals.Where(x => x.Visible && x.Seated).ToList();
            var seatOf = seatedAt1230.ToDictionary(x => x, x => x.SeatNow);
            g.Clock.SkipTo(day + 1, 13 * 60 + 45);
            g.Tick();
            var leaving = seatedAt1230.Where(x => g.Residents.WhereIs(x.Id).Place != x.DoingPlaceForChecks).ToList();
            Log("=== leaving: " + leaving.Count + " of " + seatedAt1230.Count + " seated get up: " + string.Join(", ", leaving.Select(x => x.Id).ToArray()));
            var leftFrom = leaving.ToDictionary(x => x, x => x.transform.position);
            for (int sec = 1; sec <= 12; sec++)
            {
                yield return new WaitForSecondsRealtime(1f);
                if (sec % 3 == 0)
                    Log("  after " + sec + " s: " + string.Join(", ", leaving.Select(x => x.Id + " " + (x.transform.position - leftFrom[x]).magnitude.ToString("0.0") + " m" + (x.Seated ? " (seated)" : "") + (x.InConversation ? " (talking)" : "") + (x.Approaching ? " (approaching)" : "")).ToArray()));
                if (sec == 6)
                    foreach (var stuck in leaving.Where(x => (x.transform.position - leftFrom[x]).magnitude < 2f).Take(3))
                    {
                        Vector3 q = stuck.transform.position;
                        var was = seatOf[stuck];
                        Log("  stuck " + stuck.Id + " at " + q + " facing " + stuck.transform.eulerAngles.y.ToString("0") + "; its seat " + was.Kind + " at " + was.Position + ", get-on point " + was.Approach
                            + "; on the navmesh " + UnityEngine.AI.NavMesh.SamplePosition(q, out UnityEngine.AI.NavMeshHit nh, 0.3f, UnityEngine.AI.NavMesh.AllAreas));
                        yield return Look(q + Vector3.up * 1.9f - stuck.transform.forward * 2.6f + stuck.transform.right * 0.8f, q + Vector3.up * 0.8f);
                        yield return Shot("stuck-" + stuck.Id);
                    }
                if (leaving.Count > 0 && (sec == 2 || sec == 5 || sec == 9))
                {
                    var a = leaving[0];
                    Vector3 p = a.transform.position;
                    yield return Look(p - a.transform.forward * 3.2f + a.transform.right * 1.2f + Vector3.up * 1.9f, p + Vector3.up * 0.9f);
                    yield return Shot("leaving-" + a.Id + "-" + sec + "s");
                }
            }
            foreach (var a in leaving)
                Log("  " + a.Id + ": " + (a.Seated ? "STILL SEATED" : a.BodyNow) + ", " + (a.transform.position - leftFrom[a]).magnitude.ToString("0.0") + " m from the seat after 12 s, visible " + a.Visible + ", now heading for " + g.Residents.WhereIs(a.Id).Place);
            Free();

            // The player sits on a bench and a bar stool, and gets up again, by day.
            yield return At(day + 2, 11 * 60);
            var player = game.Player;
            foreach (var kind in game.SeatsOpen ? new[] { "bench", "bar_stool", "seat:stool", "seat:booth_right" } : new string[0])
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

            // E by a diner stool, off shift and on shift: does E sit, or open the work menu (main's Interact puts the menu first at work)?
            foreach (int minute in new[] { 11 * 60 })
            {
                yield return At(day + 3, minute);
                var stool = seats.Seats.Where(x => x.Kind == "seat:stool" && x.Free).OrderBy(x => x.Position.x).FirstOrDefault();
                if (stool == null) { Log("interact: no free diner stool"); continue; }
                Vector3 to = stool.Position - stool.Approach;
                player.Teleport(stool.Approach + Vector3.up * 0.2f, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
                yield return new WaitForSecondsRealtime(0.6f);
                bool atWork = game.AtWork();
                var step = game.NearStep();
                Log("by a stool off shift: the E Sit down hint would show " + (game.NearSeat() != null));
                game.Interact();
                yield return new WaitForSecondsRealtime(0.8f);
                Log("interact by a stool at " + TimeUtil.FormatHm(minute) + ": at work " + atWork + ", on shift " + g.Economy.OnShift + ", F step here " + (step != null ? step.Label : "none")
                    + " -> menu open " + game.ListOpen + (game.ListOpen ? " [" + string.Join(" | ", game.ListLabels().ToArray()) + "]" : "") + ", seated " + player.Seated);
                yield return Shot("interact-stool-" + TimeUtil.FormatHm(minute).Replace(":", ""));
                // The menu's own seat rows: Sit down, then Get up, and moving the selection with the menu open does not stand him up.
                if (game.ListOpen)
                {
                    int sit = game.ListLabels().IndexOf("Sit down");
                    if (sit >= 0)
                    {
                        yield return Shot("menu-sit-down-row");
                        game.PickList(sit);
                        yield return new WaitForSecondsRealtime(1.0f);
                        Log("  picked Sit down -> seated " + player.Seated);
                        game.Interact();
                        yield return new WaitForSecondsRealtime(0.5f);
                        Log("  E again -> menu [" + (game.ListOpen ? string.Join(" | ", game.ListLabels().ToArray()) : "closed") + "], seated " + player.Seated);
                        player.ScriptedMove = new Vector2(0, 1);                      // W held with the menu open
                        for (int i = 0; i < 5; i++) yield return null;
                        player.ScriptedMove = null;
                        Log("  W with the menu open -> still seated " + player.Seated);
                        int up = game.ListOpen ? game.ListLabels().IndexOf("Get up") : -1;
                        if (up >= 0) { game.PickList(up); yield return new WaitForSecondsRealtime(0.6f); }
                        Log("  picked Get up -> seated " + player.Seated);
                        game.SitDown();
                        yield return new WaitForSecondsRealtime(0.6f);
                        player.ScriptedMove = new Vector2(0, -1); yield return null; yield return null; player.ScriptedMove = null;
                        yield return new WaitForSecondsRealtime(0.4f);
                        Log("  sat again, then S with the menu closed -> seated " + player.Seated);
                    }
                    else Log("  no Sit down row in the menu");
                }
                if (game.ListOpen) game.CloseList();
                if (player.Seated) { player.ScriptedMove = new Vector2(0, -1); yield return null; yield return null; player.ScriptedMove = null; yield return new WaitForSecondsRealtime(0.5f); }

                // At home: no seat row unless a seat is really in reach.
                game.Player.Teleport(game.AnchorPosition(g.Player.Home) + Vector3.up * 0.2f, 0f);
                yield return new WaitForSecondsRealtime(0.6f);
                game.Interact();
                yield return new WaitForSecondsRealtime(0.5f);
                Log("E at home: menu [" + (game.ListOpen ? string.Join(" | ", game.ListLabels().ToArray()) : "closed") + "], a seat in reach " + (game.NearSeat() != null) + ", seated " + player.Seated);
                if (game.ListOpen) game.CloseList();

                // Where there is no menu, E sits straight away: the library bench, a Millrace bar stool.
                foreach (var kind in new[] { "bench", "bar_stool" })
                {
                    var seat = seats.Seats.Where(x => x.Kind == kind && x.Free).OrderBy(x => (x.Position - game.AnchorPosition(kind == "bench" ? "bench" : "bar")).sqrMagnitude).FirstOrDefault();
                    if (seat == null) continue;
                    Vector3 t2 = seat.Position - seat.Approach;
                    player.Teleport(seat.Approach + Vector3.up * 0.2f, Mathf.Atan2(t2.x, t2.z) * Mathf.Rad2Deg);
                    yield return new WaitForSecondsRealtime(0.6f);
                    game.Interact();
                    yield return new WaitForSecondsRealtime(0.8f);
                    Log("E by a " + kind + ": menu [" + (game.ListOpen ? string.Join(" | ", game.ListLabels().ToArray()) : "closed") + "], seated " + player.Seated + (game.Partner != null ? ", talking" : ""));
                    if (game.ListOpen) game.CloseList();
                    if (player.Seated) { player.ScriptedMove = new Vector2(0, -1); yield return null; yield return null; player.ScriptedMove = null; yield return new WaitForSecondsRealtime(0.4f); }
                }
                // Who is where at the diner now: nobody in the kitchen on a seat, Rick on his own spot.
                foreach (var a in game.Locals.Where(x => x.Visible && g.Residents.WhereIs(x.Id).Place != null && g.Residents.WhereIs(x.Id).Place.StartsWith("diner")))
                    Log("  diner: " + Describe(a) + " at " + a.transform.position);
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
            // Someone walks with the player, as when a conversation says walk_with: Rick, from the diner.
            var with = game.Locals.FirstOrDefault(x => x.Id == "rick" && x.Visible && !x.Seated) ?? game.Locals.FirstOrDefault(x => x.Visible && !x.Seated && x.Def.Age >= 13);
            if (with != null)
            {
                with.transform.position = player.transform.position + player.transform.right * 0.95f;
                with.transform.rotation = player.transform.rotation;
                with.InConversation = true;
                with.MoveTag = "walk_with";
                Log("walking with " + with.Id);
            }
            var body = player.GetComponentInChildren<Animator>();
            var withBody = with != null ? with.GetComponentInChildren<Animator>() : null;
            player.ScriptedMove = new Vector2(0, 1);
            // Walk, run (Shift), walk again: the run should start and stop cleanly, and the companion keep beside.
            string[] legs = { "walk", "run", "walk" };
            // Sampled every frame: the companion's real ground speed is its flat displacement over the last half second.
            var trail = new List<KeyValuePair<float, Vector3>>();
            foreach (var leg in legs)
            {
                player.ScriptedBrisk = leg == "run";
                Vector3 from = player.transform.position;
                float t0 = Time.time, nextLog = t0 + 0.25f;
                bool shot = false;
                float minGround = 99f, maxOff = 0f, sumRatio = 0f; int nRatio = 0, flips = 0; bool lastRunning = withBody != null && withBody.GetBool("Running");
                while (Time.time - t0 < 2.0f)
                {
                    yield return null;
                    if (with == null) continue;
                    trail.Add(new KeyValuePair<float, Vector3>(Time.time, with.transform.position));
                    while (trail.Count > 0 && trail[0].Key < Time.time - 0.5f) trail.RemoveAt(0);
                    if (withBody.GetBool("Running") != lastRunning) { flips++; lastRunning = !lastRunning; }
                    if (Time.time < nextLog) continue;
                    nextLog += 0.25f;
                    Vector3 d = trail[trail.Count - 1].Value - trail[0].Value; d.y = 0;
                    float span = trail[trail.Count - 1].Key - trail[0].Key;
                    float ground = span > 0.3f ? d.magnitude / span : -1f;
                    Vector3 beside = player.transform.position + player.transform.right * 0.95f;
                    float off = Vector3.Distance(with.transform.position, beside), animSpeed = withBody.GetFloat("Speed");
                    Log("  " + leg + " t+" + (Time.time - t0).ToString("0.00") + ": player Running " + body.GetBool("Running") + " speed " + body.GetFloat("Speed").ToString("0.0") + " x" + body.speed.ToString("0.00")
                        + "; " + with.Id + " ground " + ground.ToString("0.00") + " m/s, animator Speed " + animSpeed.ToString("0.00") + " x" + withBody.speed.ToString("0.00") + ", Running " + withBody.GetBool("Running") + ", " + off.ToString("0.00") + " m off beside");
                    if (Time.time - t0 > 0.75f && ground > 0f)   // after the change of pace has settled
                    {
                        minGround = Mathf.Min(minGround, ground); maxOff = Mathf.Max(maxOff, off);
                        sumRatio += animSpeed / ground; nRatio++;
                    }
                    if (!shot && Time.time - t0 > 1f) { shot = true; yield return Shot("player-" + leg); }
                }
                Log("player " + leg + ": covered " + ((player.transform.position - from).magnitude / Mathf.Max(0.01f, Time.time - t0)).ToString("0.0") + " m/s"
                    + (with != null ? "; " + with.Id + " after the first 0.75 s: slowest ground " + minGround.ToString("0.00") + " m/s, animator Speed / ground " + (nRatio > 0 ? (sumRatio / nRatio).ToString("0.00") : "-") + ", furthest off beside " + maxOff.ToString("0.00") + " m, Running flips " + flips : ""));
            }
            player.ScriptedBrisk = false;
            if (with != null) { with.InConversation = false; with.MoveTag = "stop"; }
            player.ScriptedMove = null;

            // A child runs when there is far to go: put Cody well away from where he is going and watch.
            var cody = game.Locals.FirstOrDefault(a => a.Id == "cody");
            if (cody != null)
            {
                yield return At(day + 2, 15 * 60 + 30);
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
                else Log("cody not visible at 15:30 day " + (day + 2));
                Free();
            }
            // The map opens and closes.
            Free();
            game.OpenMap();
            yield return new WaitForSecondsRealtime(0.6f);
            Log("map open " + game.MapOpen);
            yield return Shot("map");
            game.CloseMap();
            Log("DONE");
        }
    }
}
