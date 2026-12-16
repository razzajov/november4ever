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
    /// A look at the counter stools, through the player's own camera. Start the game with -nf-autoplay -nf-stools. It measures
    /// every counter stool against the built town, shows the rows at the Lamplight and the Millrace at four hours, puts five
    /// builds in a row and measures their contacts, and records the player getting on and off a stool in each place at a
    /// steady 30 frames a second. Pictures, strips and stools.txt go to the autoplay folder.
    /// </summary>
    public sealed class StoolShots : MonoBehaviour
    {
        GameRoot game;
        string outDir;
        StreamWriter log;

        public IEnumerator Run(GameRoot root, string dir)
        {
            game = root;
            outDir = dir;
            log = new StreamWriter(Path.Combine(outDir, "stools.txt")) { AutoFlush = true };
            yield return Script();
            log.Close();
        }

        void Log(string text) { log.WriteLine("[" + game.Session.Clock.Label + "] " + text); }

        IEnumerator Shot(string label)
        {
            yield return new WaitForEndOfFrame();
            Save(label);
            yield return null;
        }

        void Save(string label)
        {
            var t = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(outDir, label + ".jpg"), t.EncodeToJPG(88));
            Destroy(t);
        }

        static float Flat(Vector3 v) { v.y = 0; return v.magnitude; }

        IEnumerator At(int day, int minute)
        {
            game.Session.Clock.SkipTo(day, minute);
            game.Session.Tick();
            game.ResettleFillers();
            foreach (var a in game.Locals) a.Warp();
            yield return null;
        }

        /// <summary>Stand the player here looking at that, the camera behind them as always.</summary>
        void Stand(Vector3 at, Vector3 look)
        {
            Vector3 d = look - at;
            game.Player.Teleport(at + Vector3.up * 0.1f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            game.Player.Pitch = 10f;
        }

        List<TownSeats.Seat> Row(string kind)
        {
            // Along the counter, from the sitters' right to their left; only stools with a counter to sit at.
            var all = TownSeats.Current.Seats.Where(s => s.Kind == kind && s.ReachNow() < 1f).ToList();
            if (all.Count == 0) return all;
            Vector3 side = all[0].Rotation * Vector3.left;
            return all.OrderBy(s => Vector3.Dot(s.Position, side)).ToList();
        }

        static string Who(Object o)
        {
            var a = o as LocalActor; if (a != null) return a.Id;
            var f = o as FillerActor; if (f != null) return f.Def.Id + " (townsfolk)";
            return o is PlayerController ? "player" : "nobody";
        }

        static string Contacts(Object o)
        {
            BodyHold.ContactReport r = null;
            var a = o as LocalActor; if (a != null) r = a.ContactsNow;
            var f = o as FillerActor; if (f != null) r = f.ContactsNow;
            var p = o as PlayerController; if (p != null) r = p.ContactsNow;
            return r != null ? r.ToString() : "no contacts";
        }

        void LogRow(string name, List<TownSeats.Seat> row)
        {
            Log(name + ": " + row.Count(s => !s.Free) + " of " + row.Count + " stools taken");
            for (int i = 0; i < row.Count; i++)
            {
                var s = row[i];
                if (s.Free) continue;
                Log("  stool " + (i + 1) + ": " + Who(s.Occupant) + ", " + s.HowTheySit + "; " + Contacts(s.Occupant));
                if (i > 0 && !row[i - 1].Free && row[i - 1].HowTheySit == s.HowTheySit && Flat(row[i - 1].Position - s.Position) < 1.4f) Log("  FAILED same pose as the next stool");
            }
            // Nobody stands or sits where somebody else is sitting.
            foreach (var s in row.Where(x => !x.Free))
            {
                foreach (var a in game.Locals.Where(x => x.Visible && x != (Object)s.Occupant && Flat(x.transform.position - s.Position) < 0.3f)) Log("  FAILED " + a.Id + " is in " + Who(s.Occupant) + "'s place");
                foreach (var b in game.FillerBodies.Where(x => x != (Object)s.Occupant && Flat(x.transform.position - s.Position) < 0.3f)) Log("  FAILED " + b.Def.Id + " (townsfolk) is in " + Who(s.Occupant) + "'s place");
            }
        }

        IEnumerator RowShots(string label, List<TownSeats.Seat> row, string door)
        {
            Vector3 mid = row.Aggregate(Vector3.zero, (v, s) => v + s.Position) / row.Count;
            Vector3 ahead = row[0].Rotation * Vector3.forward, left = row[0].Rotation * Vector3.left;
            if (game.HasFillerSpot(door))
            {
                Vector3 at = game.AnchorPosition(door);
                Stand(at, mid);
                yield return new WaitForSecondsRealtime(3f);
                yield return Shot(label + "-from-door");
            }
            Stand(row[0].Position - ahead * 1.9f - left * 0.4f, mid + left * 0.6f);
            yield return new WaitForSecondsRealtime(3f);
            LogRow(label, row);
            yield return Shot(label + "-from-right");
            Stand(row[row.Count - 1].Position - ahead * 1.9f + left * 0.4f, mid - left * 0.6f);
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Shot(label + "-from-left");
        }

        /// <summary>The player gets on this stool, sits a moment and gets off, every frame kept at 30 a second.</summary>
        IEnumerator Strip(string label, TownSeats.Seat seat, float yawOff, bool pictures)
        {
            var player = game.Player;
            Vector3 to = seat.Position - seat.Approach;
            player.Teleport(seat.Approach - seat.Rotation * Vector3.forward * 0.3f + Vector3.up * 0.1f, seat.Rotation.eulerAngles.y + yawOff);
            player.transform.rotation = seat.Rotation;
            yield return new WaitForSecondsRealtime(1.5f);
            Time.captureFramerate = 30;
            for (int i = 0; i < 5; i++) yield return null;
            var rig = player.GetComponentInChildren<BodyRig>();
            var bones = rig.Hips.GetComponentsInChildren<Transform>();
            var was = bones.Select(b => b.rotation).ToArray();
            Vector3 hips = rig.Hips.position, cam = Camera.main.transform.position;
            float worstTurn = 0, worstHips = 0, worstCam = 0, worstFoot = 0; int worstAt = 0;
            int seated = -1, upAt = -1, stood = -1;
            bool sat = false;
            for (int f = 0; f < 170; f++)
            {
                if (f == 5) { sat = game.SitDown(); if (!sat || player.Seat != seat) Log("  FAILED the player was not given that stool: " + sat); }
                if (f == 95) { player.StandUp(); upAt = f; }
                yield return new WaitForEndOfFrame();
                float turn = 0;
                for (int b = 0; b < bones.Length; b++) { turn += Quaternion.Angle(was[b], bones[b].rotation); was[b] = bones[b].rotation; }
                turn /= bones.Length;
                float dh = (rig.Hips.position - hips).magnitude, dc = (Camera.main.transform.position - cam).magnitude;
                hips = rig.Hips.position; cam = Camera.main.transform.position;
                float foot = Mathf.Min(rig.LeftFoot.position.y, rig.RightFoot.position.y) - seat.Position.y;
                if (turn > worstTurn) { worstTurn = turn; worstAt = f; }
                worstHips = Mathf.Max(worstHips, dh); worstCam = Mathf.Max(worstCam, dc);
                if (f < 45 || f > 100) worstFoot = Mathf.Max(worstFoot, foot);
                var r = player.ContactsNow;
                if (seated < 0 && r != null && r.Weight > 0.999f) seated = f;
                if (upAt >= 0 && stood < 0 && f > upAt && !player.GettingUp) stood = f;
                Log("  " + label + " f" + f.ToString("000") + " turn " + turn.ToString("0.0") + " hips +" + dh.ToString("0.000") + " y " + (hips.y - seat.Position.y).ToString("0.000") + " cam +" + dc.ToString("0.000")
                    + " lowest foot " + foot.ToString("0.000") + (r != null ? " w " + r.Weight.ToString("0.00") + " pitch " + r.HeadPitch.ToString("0") : ""));
                if (pictures) Save("strip-" + label + "-" + f.ToString("000"));
                if (f == 90) Log("  " + label + " seated: " + Contacts(player));
                yield return null;
            }
            Time.captureFramerate = 0;
            Log(label + ": on in " + ((seated - 5) / 30f).ToString("0.00") + " s, off in " + ((stood - upAt) / 30f).ToString("0.00") + " s; biggest change in one frame: bones " + worstTurn.ToString("0.0") + " degrees at f" + worstAt
                + ", hips " + worstHips.ToString("0.000") + " m, camera " + worstCam.ToString("0.000") + " m; highest lower foot getting on and off " + worstFoot.ToString("0.000") + " m; stool free after " + seat.Free);
        }

        IEnumerator Script()
        {
            var seats = TownSeats.Current;
            if (seats == null) { Log("FAILED no seats in town"); yield break; }
            var g = game.Session;
            Log("Seats open: " + game.SeatsOpen + ", kinds " + (g.Doings.SeatKinds != null ? string.Join(", ", g.Doings.SeatKinds.ToArray()) : "all"));
            // The table against the built town: feel for each stool's seat from above, and for the counter in front of it.
            foreach (var s in seats.Seats.Where(x => x.AtCounter))
            {
                RaycastHit hit;
                string top = Physics.Raycast(s.Position + Vector3.up * 1.0f, Vector3.down, out hit, 1.2f, ~0, QueryTriggerInteraction.Ignore) ? (hit.point.y - s.Position.y).ToString("0.000") : "none";
                float reach = s.ReachNow();
                string counter = "none";
                if (reach < 1f && Physics.Raycast(s.Position + s.Rotation * Vector3.forward * (reach + 0.03f) + Vector3.up * (s.CounterTop + 0.1f), Vector3.down, out hit, 0.3f, ~0, QueryTriggerInteraction.Ignore)) counter = (hit.point.y - s.Position.y).ToString("0.000");
                Log("stool " + s.Kind + " at " + s.Position + ": seat top " + top + " (table " + s.Height.ToString("0.00") + "), counter top " + counter + " (table " + s.CounterTop.ToString("0.00") + "), edge " + (reach < 1f ? reach.ToString("0.00") : "none") + " ahead (table " + s.CounterReach.ToString("0.00") + ")");
            }
            var diner = Row("seat:stool"); var bar = Row("bar_stool");
            if (diner.Count == 0 || bar.Count == 0) { Log("FAILED no row: diner " + diner.Count + ", bar " + bar.Count); yield break; }
            bool strips = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-nf-roomonly") < 0;
            int day = g.Clock.Day + 1;
            if (!strips)
            {
                // Just the empty counter from the door, for a before and after of the room.
                yield return At(day, 7 * 60 + 30);
                yield return RowShots("room-diner", diner, "diner_inside");
                yield return RowShots("room-bar", bar, "bar_inside");
                yield break;
            }
            foreach (var t in new[] { "05:30", "07:30", "12:30", "16:00", "20:30" })
            {
                Log("=== " + t);
                yield return At(day, TimeUtil.ParseHm(t));
                yield return RowShots(t.Replace(":", "") + "-diner", diner, "diner_inside");
                yield return RowShots(t.Replace(":", "") + "-bar", bar, "bar_inside");
            }

            // Five builds in a row at each counter, kept there, nobody else: the lab's measurements in the game.
            // Tyler is the player, so the player takes the first stool. By day, with the lights on; whoever is there gives up their stool.
            var five = new[] { "tyler", "elena", "rick", "deb", "cody" };
            foreach (var row in new[] { diner, bar })
            {
                string place = row == diner ? "diner" : "bar";
                yield return At(day + 1, row == diner ? 14 * 60 + 30 : 16 * 60);
                Log("=== five builds at the " + place);
                Stand(row[0].Position - row[0].Rotation * Vector3.forward * 1.9f, row[2].Position);
                yield return new WaitForSecondsRealtime(1f);
                foreach (var s in row)
                {
                    var l = s.Occupant as LocalActor; if (l != null) l.SeatForCheck(null);
                    var b = s.Occupant as FillerActor; if (b != null) b.LeaveStool();
                }
                game.Player.Teleport(row[0].Approach + Vector3.up * 0.1f, row[0].Rotation.eulerAngles.y);
                row[0].Occupant = game.Player;
                game.Player.Style = game.StyleOn("tyler", row[0]);
                game.Player.SitDown(row[0]);
                for (int i = 1; i < five.Length && i < row.Count; i++)
                {
                    var a = game.Locals.FirstOrDefault(x => x.Id == five[i]);
                    if (a != null) a.SeatForCheck(row[i]);
                }
                yield return new WaitForSecondsRealtime(3f);
                // The gaps over four seconds of the clip, not one lucky frame.
                var worst = new Dictionary<string, float[]>();
                for (float t0 = Time.time; Time.time - t0 < 4f;)
                {
                    foreach (var id in five)
                    {
                        var a = game.Locals.FirstOrDefault(x => x.Id == id);
                        var r = id == "tyler" ? game.Player.ContactsNow : a != null ? a.ContactsNow : null;
                        if (r == null) continue;
                        float[] w;
                        if (!worst.TryGetValue(id, out w)) worst[id] = w = new[] { 99f, -99f, 0f, 0f, 0f, 0f, 0f, 0f };
                        w[6] += r.HeadPitch; w[7] += 1f;
                        w[0] = Mathf.Min(w[0], r.HeadPitch); w[1] = Mathf.Max(w[1], r.HeadPitch);
                        foreach (var v in new[] { r.RightElbowGap, r.LeftElbowGap }) if (!float.IsNaN(v)) w[2] = Mathf.Max(w[2], Mathf.Abs(v));
                        foreach (var v in new[] { r.RightWristGap, r.LeftWristGap }) if (!float.IsNaN(v)) w[3] = Mathf.Max(w[3], Mathf.Abs(v));
                        if (!float.IsNaN(r.LapGap)) w[4] = Mathf.Max(w[4], r.LapGap);
                        w[5] = Mathf.Max(w[5], Mathf.Max(r.RightFootGap, r.LeftFootGap));
                    }
                    yield return null;
                }
                LogRow("five-" + place, row);
                foreach (var w in worst) Log("  " + w.Key + " worst over 4 s: head mean " + (w.Value[6] / w.Value[7]).ToString("0.0") + ", from " + w.Value[0].ToString("0.0") + " to " + w.Value[1].ToString("0.0") + ", elbow " + w.Value[2].ToString("0.000") + ", wrist " + w.Value[3].ToString("0.000") + ", lap " + w.Value[4].ToString("0.000") + ", foot " + w.Value[5].ToString("0.000"));
                // And from over the counter, where somebody working sees them.
                var follow = Camera.main.GetComponent<FollowCamera>();
                follow.enabled = false;
                foreach (int i in new[] { 0, 1, 2, 3, 4 })
                {
                    var s = row[i];
                    Vector3 at = s.Position + Vector3.up * 1.15f;
                    Camera.main.transform.position = at + s.Rotation * new Vector3(0.9f, 0.45f, 1.5f);
                    Camera.main.transform.LookAt(at);
                    yield return null; yield return null;
                    yield return Shot("close-" + place + "-" + five[i] + "-front");
                    Camera.main.transform.position = at + s.Rotation * new Vector3(1.5f, 0.1f, -1.1f);
                    Camera.main.transform.LookAt(at - Vector3.up * 0.35f);
                    yield return null; yield return null;
                    yield return Shot("close-" + place + "-" + five[i] + "-behind");
                }
                follow.enabled = true;
                // The player gets up and looks along the row from both ends, through their own camera.
                Stand(row[0].Position - row[0].Rotation * Vector3.forward * 1.9f, row[2].Position);
                yield return new WaitForSecondsRealtime(1f);
                yield return Shot("five-" + place + "-from-right");
                Stand(row[4].Position - row[4].Rotation * Vector3.forward * 1.9f, row[2].Position);
                yield return new WaitForSecondsRealtime(1f);
                yield return Shot("five-" + place + "-from-left");
                foreach (var id in five) { var a = game.Locals.FirstOrDefault(x => x.Id == id); if (a != null) a.SeatForCheck(null); }
            }

            // The player on and off, in both places, with nobody about.
            yield return At(day + 2, 14 * 60 + 30);
            Stand(diner[2].Approach, diner[2].Position);
            yield return new WaitForSecondsRealtime(2f);
            yield return Strip("diner", diner.First(x => x.Free), 0f, true);
            yield return Strip("diner-side", diner.First(x => x.Free), 55f, true);
            yield return At(day + 2, 16 * 60);
            Stand(bar[3].Approach, bar[3].Position);
            yield return new WaitForSecondsRealtime(2f);
            var free = bar.FirstOrDefault(x => x.Free && x.ReachNow() < 0.42f);
            if (free != null) { yield return Strip("bar", free, 0f, true); yield return Strip("bar-side", free, 55f, true); }
            else Log("FAILED no free bar stool for the player");
            Log("DONE");
        }
    }
}
