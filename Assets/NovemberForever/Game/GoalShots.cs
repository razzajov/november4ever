using System.Collections;
using System.IO;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Pictures of the way down and the way out, for checking the screens without playing a
    /// fortnight. Start the game with -nf-goalshots. Tyler misses the rent, gets the notice, the
    /// ice storm sets him a goal, the locks change, Walt takes him in, and he walks out of town.
    /// No conversation is had, so no model is called for him. Screenshots and a log go next to the game.
    /// </summary>
    public sealed class GoalShots : MonoBehaviour
    {
        GameRoot game;
        string outDir;
        StreamWriter log;
        int shot;

        public void Run(GameRoot root)
        {
            game = root;
            outDir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "goalshots");
            Directory.CreateDirectory(outDir);
            foreach (var f in Directory.GetFiles(outDir)) File.Delete(f);
            log = new StreamWriter(Path.Combine(outDir, "log.txt")) { AutoFlush = true };
            StartCoroutine(Script());
        }

        void Log(string text) { log.WriteLine("[" + game.Session.Clock.Label + "] " + text); }

        IEnumerator Shot(string label)
        {
            yield return new WaitForSecondsRealtime(1.2f);   // Let the strip and lists fade in.
            yield return new WaitForEndOfFrame();
            shot++;
            ScreenCapture.CaptureScreenshot(Path.Combine(outDir, shot.ToString("00") + "-" + label + ".png"));
            Log("shot " + label + ". Goal line: " + (game.GoalOnScreen ?? "(none)") + ". List: " + string.Join(" | ", game.ListLabels().ToArray()));
            yield return null;
            yield return null;
        }

        /// <summary>Let the days go by at home, without working, the way a player who stops would.</summary>
        void Skip(int day, int minute)
        {
            var g = game.Session;
            int guard = 0;
            while (g.Ending == null && g.Clock.AbsMinute < GameClock.Abs(day, minute) - 0.001 && guard++ < 20000)
                g.WaitUntil(day, minute, g.PlayerPlace ?? g.Life.Home, false);
            foreach (var a in game.Locals) a.Warp();
            Log("skipped to here. Home: " + g.Housing.State.Status + ", " + Money.Format(g.Economy.Cents) + " in hand.");
        }

        IEnumerator At(string place)
        {
            game.CloseList();
            game.Player.Teleport(game.AnchorPosition(place) + Vector3.up * 0.1f, game.Player.Yaw);
            yield return null;
            yield return null;
            Log("at " + place + ", which the game reads as " + (game.Here() ?? "(the street)"));
        }

        IEnumerator Menu(string label)
        {
            game.OpenPlaceMenu();
            yield return Shot(label);
        }

        bool Pick(string part)
        {
            var labels = game.ListLabels();
            for (int i = 0; i < labels.Count; i++)
                if (labels[i].Contains(part)) { Log("picked: " + labels[i].Trim()); game.PickList(i); return true; }
            Log("FAILED nothing on the list says '" + part + "'");
            return false;
        }

        IEnumerator Script()
        {
            var g = game.Session;
            // The first moments' own steps would hold the strip; this is two weeks in.
            if (g.Onboard != null) g.Onboard.Def.Enabled = false;
            yield return new WaitForSecondsRealtime(3f);

            // The rent was missed; the notice is on the door.
            g.PlayerPlace = g.Life.Home;
            Skip(13, 12 * 60);
            yield return At(g.Life.Home);
            game.OpenPlaceMenu();
            Pick("notice");
            yield return Shot("notice-on-the-door");

            game.OpenPhone();
            game.OpenThread(GameRoot.NotesThread);
            yield return Shot("notes-on-the-phone");
            game.ClosePhone();

            // The ice storm asks something of him, with a deadline.
            Skip(16, 18 * 60);
            g.Stark.Enabled = true;
            string why;
            var storm = g.Stark.Force("ice_storm", null, null, out why);
            Log(storm == null ? "the storm did not happen: " + why : "the storm. Goals: " + string.Join(" | ", Goals.Open(g).ConvertAll(x => Goals.Line(g, x)).ToArray()));
            yield return At("bus_stop");
            game.CloseList();
            yield return Shot("storm-goal-in-the-street");
            game.OpenMap();
            yield return Shot("storm-goal-on-the-map");
            game.CloseMap();

            // The locks.
            Skip(20, 10 * 60 + 5);
            yield return At(g.Life.Home);
            game.OpenPlaceMenu();
            Pick("Try the key");
            yield return Shot("locked-out");

            yield return At("bus_stop");
            yield return Menu("bus-stop-at-night-ways-out");

            // A floor.
            var walt = g.Housing.AskToStay("walt");
            Log("asked Walt for a floor: " + walt.Line);
            yield return At(g.Residents.Defs["walt"].Home);
            yield return Menu("walts-door");
            game.CloseList();

            // Walking out, from the bench.
            yield return At("bench");
            game.OpenPlaceMenu();
            Pick("Walk out");
            yield return Shot("last-look-back");
            Pick("Go.");
            yield return new WaitForSecondsRealtime(8f);
            yield return Shot("the-ending-begins");
            float wait = 0f;
            while (g.Ending != null && wait < 90f && !game.EndingFinished) { wait += Time.unscaledDeltaTime; yield return null; }
            yield return Shot("the-ending");
            if (g.Ending != null) foreach (var line in g.Ending.Lines) Log("   " + line);
            Log("done");
            log.Close();
            Application.Quit();
        }
    }
}
