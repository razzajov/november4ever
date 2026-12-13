using System.Collections;
using System.Collections.Generic;
using System.IO;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// A check of the rest of the town without a person at the keyboard. Start the game with
    /// -nf-fillershots. It goes through one day, stands the player at the places fillers gather at the
    /// hours they gather, and writes screenshots and a log (who is there, what they are doing, what they
    /// said, any anchor the town does not have, and the frame time) to a fillershots folder next to the game.
    /// </summary>
    public sealed class FillerShots : MonoBehaviour
    {
        GameRoot game;
        string outDir;
        StreamWriter log;
        int shot;

        struct View
        {
            public string Label, Time, Stand, Look;
            /// <summary>Metres back from Stand, away from Look, to give the camera room.</summary>
            public float Back;
            public View(string label, string time, string stand, string look, float back = 0f) { Label = label; Time = time; Stand = stand; Look = look; Back = back; }
        }

        /// <summary>In the order of the day: the clock only goes forward.</summary>
        static readonly View[] Views =
        {
            new View("diner_breakfast", "05:08", "diner_inside", "diner_counter"),
            new View("yard_gate_going_in", "05:44", "rail_yard_gate", "bar_door", -9f),
            new View("library_bench", "10:00", "library_door", "bench"),
            new View("mill_street_morning", "10:40", "bus_stop", "diner_door"),
            new View("bodega", "10:55", "bodega_inside", "bodega_counter"),
            new View("mill_street_noon", "11:45", "hardware_door", "bus_stop"),
            new View("bar_lunchtime", "12:20", "bar_inside", "bar_counter"),
            new View("yard_gate_coming_out", "14:03", "rail_yard_gate", "bar_door", -9f),
            new View("bar_after_shift", "14:35", "bar_inside", "bar_counter"),
            new View("park", "15:55", "park_gate", "park_bench"),
            new View("mill_street_dusk", "16:35", "library_door", "bus_stop"),
            new View("diner_supper", "18:50", "diner_inside", "diner_counter"),
            new View("bar_night", "22:35", "bar_inside", "bar_counter"),
            new View("mill_street_small_hours", "03:10", "bus_stop", "diner_door"),
        };

        public void Run(GameRoot root)
        {
            game = root;
            outDir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "fillershots");
            Directory.CreateDirectory(outDir);
            foreach (var f in Directory.GetFiles(outDir)) File.Delete(f);
            log = new StreamWriter(Path.Combine(outDir, "log.txt")) { AutoFlush = true };
            game.FillerSpoke += (who, line) => log.WriteLine("    said  " + who + ": " + line);
            StartCoroutine(Script());
        }

        IEnumerator Script()
        {
            var fillers = game.Session.Fillers;
            log.WriteLine(fillers.Count + " fillers. " + (fillers.Problem ?? "fillers.json is clean."));
            if (fillers.Count == 0) { Application.Quit(); yield break; }
            yield return new WaitForSecondsRealtime(1.5f);

            // Every anchor the file names, so a missing one is a line in the log and not a person who never turns up.
            var names = new SortedSet<string>();
            foreach (var v in fillers.Settings.Venues)
            {
                names.Add(string.IsNullOrEmpty(v.Value.Door) ? v.Key + "_door" : v.Value.Door);
                if (!string.IsNullOrEmpty(v.Value.OrderAt)) names.Add(v.Value.OrderAt);
                if (!string.IsNullOrEmpty(v.Value.SmokeAt)) names.Add(v.Value.SmokeAt);
                foreach (var s in v.Value.Spots) names.Add(s);
            }
            foreach (var r in fillers.Settings.Roles.Values)
                foreach (var list in new[] { r.Routine, r.DayOff })
                    foreach (var e in list)
                        if (!fillers.Settings.Venues.ContainsKey(e.Where[0])) foreach (var w in e.Where) names.Add(w);
            for (int i = 0; i < fillers.Count; i++) names.Add(fillers.Def(i).Home);
            var missing = new List<string>();
            foreach (var n in names) if (!game.HasFillerSpot(n)) missing.Add(n);
            log.WriteLine(names.Count + " anchors named. Missing: " + (missing.Count == 0 ? "none" : string.Join(", ", missing.ToArray())));

            var looks = new SortedSet<string>();
            for (int i = 0; i < fillers.Count; i++) if (Resources.Load<GameObject>("Characters/" + fillers.Def(i).Look.Base) == null) looks.Add(fillers.Def(i).Look.Base);
            log.WriteLine("Looks with no character prefab: " + (looks.Count == 0 ? "none" : string.Join(", ", new List<string>(looks).ToArray())));

            int day = game.Session.Clock.Day + 1;     // a whole day from its start
            foreach (var view in Views)
            {
                int minute = TimeUtil.ParseHm(view.Time);
                // The small hours belong to the next calendar day.
                game.Session.Clock.SkipTo(minute < Fillers.DayStartsAt ? day + 1 : day, minute);
                game.Session.Tick();
                foreach (var a in game.Locals) a.Warp();

                Vector3 stand = game.AnchorPosition(view.Stand), look = game.AnchorPosition(view.Look);
                Vector3 to = look - stand; to.y = 0;
                if (to.sqrMagnitude < 0.01f) to = Vector3.forward;
                Vector3 at = stand - to.normalized * view.Back + Vector3.up * 0.2f;
                // A negative Back stands the player out in front of Stand, looking back at it.
                game.Player.Teleport(at, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg + (view.Back < 0 ? 180f : 0f));

                log.WriteLine("--- " + view.Label + "  " + game.Session.Clock.Label);
                // Let them be given bodies and get on with it, and time the frames meanwhile.
                float began = Time.realtimeSinceStartup; int frames = 0; float worst = 0f;
                while (Time.realtimeSinceStartup - began < 6f) { frames++; worst = Mathf.Max(worst, Time.unscaledDeltaTime); yield return null; }
                float average = (Time.realtimeSinceStartup - began) / Mathf.Max(1, frames);

                double now = game.Session.Clock.AbsMinute;
                log.WriteLine("    out " + fillers.Out(now) + ", bodies " + game.FillerBodies.Count + ", walking " + game.FillerBodies.FindAll(f => f.Step.Kind == "walk").Count
                    + ", locals in view " + game.Locals.FindAll(l => l.Visible).Count + ", frame " + (average * 1000f).ToString("0.0") + " ms (worst " + (worst * 1000f).ToString("0.0") + ")");
                foreach (var body in game.FillerBodies)
                {
                    float gap = Vector3.Distance(body.transform.position, game.Player.transform.position);
                    log.WriteLine("    " + body.Def.Name.PadRight(9) + fillers.Describe(body.Step).PadRight(54) + (body.Arrived ? " there  " : " on way ") + gap.ToString("0") + " m"
                        + (body.Step.Sit ? "  sitting" : "") + (body.Step.Carry ? "  carrying" : ""));
                }
                // The view as the player has it from where they were stood.
                yield return Shot(view.Label);

                // Then walk over to whoever is nearest the thing being looked at, so the shot has them in it.
                FillerActor subject = null; float nearest = 45f;
                foreach (var body in game.FillerBodies)
                {
                    float d = Vector3.Distance(body.transform.position, look);
                    if (d < nearest) { nearest = d; subject = body; }
                }
                if (subject != null && Vector3.Distance(subject.transform.position, game.Player.transform.position) >= 6f)
                {
                    Vector3 line = subject.transform.position - game.Player.transform.position; line.y = 0;
                    game.Player.Teleport(subject.transform.position - line.normalized * 4.5f + Vector3.up * 0.2f, Mathf.Atan2(line.x, line.z) * Mathf.Rad2Deg);
                    yield return new WaitForSecondsRealtime(1.2f);
                    log.WriteLine("    close on " + subject.Def.Name);
                    yield return Shot(view.Label + "_close");
                }

                // Try to talk to whoever is nearest: one line back, and no conversation opened.
                var near = game.NearestFiller();
                if (near != null)
                {
                    // Through the same key the player uses, unless a local is nearer and would answer instead.
                    if (game.NearestLocal() == null) game.Interact(); else game.SpeakToFiller(near);
                    yield return null;
                    log.WriteLine("    spoke to " + near.Def.Name + ". Conversation opened: " + (game.Partner != null ? "YES (wrong)" : "no"));
                    yield return new WaitForSecondsRealtime(0.6f);
                    yield return Shot(view.Label + "_spoken_to");
                }
            }
            log.WriteLine("Model calls: " + game.Session.Meter.Calls);
            log.WriteLine("done");
            log.Close();
            Application.Quit();
        }

        IEnumerator Shot(string label)
        {
            yield return new WaitForEndOfFrame();
            shot++;
            ScreenCapture.CaptureScreenshot(Path.Combine(outDir, shot.ToString("00") + "-" + label + ".png"));
            yield return null;
            yield return null;
        }
    }
}
