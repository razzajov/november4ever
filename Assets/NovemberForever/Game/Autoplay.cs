using System.Collections;
using System.IO;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// A scripted play-through for checking the build without a person at the keyboard.
    /// Start the game with -nf-autoplay. It plays Tyler's Monday: the flat, the phone, Cody, the
    /// shift and Rick, with real lines to the real model, and writes screenshots and a log next to the game.
    /// </summary>
    public sealed class Autoplay : MonoBehaviour
    {
        GameRoot game;
        string outDir;
        StreamWriter log;
        int shot;

        public void Run(GameRoot root)
        {
            game = root;
            outDir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "autoplay");
            Directory.CreateDirectory(outDir);
            foreach (var f in Directory.GetFiles(outDir)) File.Delete(f);
            log = new StreamWriter(Path.Combine(outDir, "log.txt")) { AutoFlush = true };
            StartCoroutine(Script());
        }

        void Log(string text)
        {
            log.WriteLine("[" + game.Session.Clock.Label + "] " + text);
        }

        IEnumerator Shot(string label)
        {
            yield return new WaitForEndOfFrame();
            shot++;
            ScreenCapture.CaptureScreenshot(Path.Combine(outDir, shot.ToString("00") + "-" + label + ".png"));
            yield return null;
            yield return null;
        }

        IEnumerator WaitReply()
        {
            float start = Time.unscaledTime;
            while (game.Waiting && Time.unscaledTime - start < 60f) yield return null;
            var r = game.LastReply;
            if (r != null)
                Log(r.Speaker + ": " + r.Say + "   [mood " + r.Mood + ", posture " + r.Posture + ", move " + r.Move + ", feel " + r.Feel
                    + (r.Plan != null ? ", plan " + r.Plan.Place + " " + r.Plan.Minute : "") + (r.Failed ? ", FAILED " + r.FailReason : "") + "]");
            if (r != null && game.Partner != null) Log("    could say: " + string.Join(" | ", r.Replies.ToArray()));
            yield return new WaitForSecondsRealtime(0.4f);
        }

        IEnumerator GoTo(string localId, int day, int minute)
        {
            game.Session.Clock.SkipTo(day, minute);
            game.Session.Tick();
            LocalActor actor = null;
            foreach (var a in game.Locals) { a.Warp(); if (a.Id == localId) actor = a; }
            yield return null;
            // Stand on the road side of them so the camera has room behind us.
            float roadSide = actor.transform.position.z > 0 ? -1f : 1f;
            Vector3 p = actor.transform.position + new Vector3(-1.0f, 0.2f, 1.9f * roadSide);
            Vector3 to = actor.transform.position - p;
            game.Player.Teleport(p, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
            yield return new WaitForSecondsRealtime(0.5f);
            Log("--- with " + localId + " at " + game.Session.Residents.WhereIs(localId).Place + ", visible " + actor.Visible + ", pos " + actor.transform.position);
        }

        IEnumerator Pick(int index)
        {
            if (game.Partner == null || game.LastReply == null || index >= game.LastReply.Replies.Count) { Log("(nothing to pick)"); yield break; }
            Log(game.Session.Player.Name + " (picked " + (index + 1) + "): " + game.LastReply.Replies[index]);
            game.PickSuggestion(index);
            yield return null;
            yield return WaitReply();
        }

        IEnumerator Say(string line, bool screenshotTyping = false)
        {
            if (game.Partner == null) { Log("(conversation already over, skipped: " + line + ")"); yield break; }
            game.OpenInput();
            for (int i = 1; i <= line.Length; i += 3) { game.Typed = line.Substring(0, i); yield return null; }
            game.Typed = line;
            if (screenshotTyping) yield return Shot("typing");
            yield return null; yield return null;
            Log(game.Session.Player.Name + ": " + line);
            game.SubmitInput();
            yield return null;
            yield return WaitReply();
        }

        void LogAnimator(string who, Animator animator)
        {
            if (animator == null) { Log("animation: " + who + " has no animator"); return; }
            var clips = animator.GetCurrentAnimatorClipInfo(0);
            Log("animation: " + who + " while walking: Speed " + animator.GetFloat("Speed").ToString("0.00") + ", clip " + (clips.Length > 0 ? clips[0].clip.name : "(none)")
                + ", controller " + (animator.runtimeAnimatorController != null ? animator.runtimeAnimatorController.name : "(none)"));
        }

        IEnumerator Walk(float seconds)
        {
            game.Player.ScriptedMove = new Vector2(0, 1);
            yield return new WaitForSeconds(seconds);
        }

        IEnumerator WaltShot()
        {
            if (!game.Session.Residents.Defs.ContainsKey("walt")) yield break;
            yield return GoTo("walt", game.Session.Clock.Day + 1, 13 * 60);
            LocalActor walt = null;
            foreach (var a in game.Locals) if (a.Id == "walt") walt = a;
            // From three sides, so the cart shows whichever way the street lies.
            Vector3[] from = { new Vector3(3.2f, 0.2f, -1.2f), new Vector3(-3.2f, 0.2f, -1.2f), new Vector3(0.8f, 0.2f, -3.4f) };
            for (int i = 0; i < from.Length; i++)
            {
                Vector3 p = walt.transform.position + from[i];
                Vector3 to = walt.transform.position - p;
                game.Player.Teleport(p, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
                yield return new WaitForSecondsRealtime(0.6f);
                yield return Shot("walt-cart-" + (i + 1));
            }
        }

        /// <summary>Pick the first row of the open list whose label contains the text.</summary>
        bool PickRow(string part)
        {
            var labels = game.ListLabels();
            for (int i = 0; i < labels.Count; i++)
                if (labels[i].Contains(part)) { Log("picked: " + labels[i].Trim()); game.PickList(i); return true; }
            Log("FAILED no row with '" + part + "' in: " + string.Join(" | ", labels.ToArray()));
            return false;
        }

        void Stand(string placeId, float yaw)
        {
            game.Player.Teleport(game.AnchorPosition(placeId) + Vector3.up * 0.2f, yaw);
        }

        void LogLife(string label)
        {
            var g = game.Session;
            Log(label + ": " + Money.Format(g.Economy.Cents) + " in hand, " + Money.Format(g.Economy.TotalOwed()) + " owed, " + g.Phone.UnreadTotal() + " unread, at '" + g.PlayerPlace + "'");
        }

        void LogJournal()
        {
            foreach (var e in game.Session.Story.State.Journal) Log("   told " + TimeUtil.FormatHm(e.Minute) + " day " + e.Day + " [" + e.Kind + "] " + e.Text);
        }

        IEnumerator Script()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            var g = game.Session;
            Log("Town anchors found: " + (GameObject.Find("TownAnchors") != null) + ". Model problem: " + (g.Llm.Problem() ?? "none"));
            // -nf-cart: only look at Walt and his cart, then stop.
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-nf-cart") >= 0)
            {
                yield return WaltShot();
                Log("DONE");
                log.Close();
                Application.Quit();
                yield break;
            }
            // -nf-stools: only look at the counter stools (rows, contacts, getting on and off), then stop.
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-nf-stools") >= 0)
            {
                yield return gameObject.AddComponent<StoolShots>().Run(game, outDir);
                Log("DONE");
                log.Close();
                Application.Quit();
                yield break;
            }
            // -nf-actions: only look at what bodies do (seats, leaning, things in the hand, running), then stop. -nf-bodies: the same
            // with the seats as the data has them (-nf-actions opens them), to check the game with the sitting switched off.
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-nf-actions") >= 0 || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-nf-bodies") >= 0)
            {
                yield return gameObject.AddComponent<ActionShots>().Run(game, outDir);
                Log("DONE");
                log.Close();
                Application.Quit();
                yield break;
            }
            if (g.Life == null) { Log("FAILED no life is loaded"); log.Close(); Application.Quit(); yield break; }
            Log("Playing " + g.Player.Name + ", " + g.Player.Age + ". " + g.Clock.Label);
            LogLife("Waking up");
            yield return Shot("wake");

            // The flat: look at his things.
            game.OpenPlaceMenu();
            yield return null;
            yield return Shot("home-menu");
            PickRow("jacket");
            yield return Shot("jacket");
            PickRow("coffee can");
            yield return null;
            yield return Shot("coffee-can");
            PickRow("Take the fourteen");
            PickRow("slip on the fridge");
            PickRow("Sign it");
            yield return null;
            yield return Shot("after-things");
            game.CloseList();
            LogLife("After the flat" + (g.Economy.Cents == 9840 ? "" : "  FAILED the coffee can money did not arrive"));

            // The phone: read the threads, answer Deb.
            game.OpenPhone();
            yield return null;
            yield return Shot("phone-threads");
            game.OpenThread("deb");
            yield return null;
            yield return Shot("phone-deb");
            var deb = g.Phone.Thread("deb");
            string answer = deb.Suggestions.Count > 0 ? deb.Suggestions[0] : "yeah. friday";
            Log("texts Deb: " + answer);
            game.SendTextNow("deb", answer);
            float sendStart = Time.unscaledTime;
            while (game.PhoneSending && Time.unscaledTime - sendStart < 60f) yield return null;
            yield return Shot("phone-deb-sent");
            Log("rent is now: " + (g.Story.Flag("rent") ?? "(open)") + ". Answers on their way: " + g.Phone.State.Pending.Count + (g.Phone.State.Pending.Count == 0 ? "  FAILED no answer was queued" : ""));
            game.ClosePhone();

            // 05:14, Cody in the doorway.
            game.WaitNow(g.Player.Home, 1, 5 * 60 + 15);
            Stand(g.Player.Home, 90f);
            yield return new WaitForSecondsRealtime(0.5f);
            game.OpenPlaceMenu();
            yield return null;
            yield return Shot("home-cody-up");
            if (PickRow("Talk to Cody"))
            {
                yield return null;
                yield return WaitReply();
                yield return Shot("cody");
                yield return Say("it's sorted. you'll have the 25 by wednesday. I mean it");
                yield return Shot("cody-promise");
                Log("cody_money is now: " + (g.Story.Flag("cody_money") ?? "(open)"));
                if (game.Partner != null) game.EndConversation("goodbye");
                yield return new WaitForSecondsRealtime(6f);
            }

            // The walk to the Lamplight, and the shift.
            g.Clock.SkipTo(1, 5 * 60 + 56);
            g.Tick();
            foreach (var a in game.Locals) a.Warp();
            Stand("diner", 0f);
            yield return new WaitForSecondsRealtime(1.0f);
            Log("At '" + g.PlayerPlace + "'. Clock in: " + (g.Economy.CannotClockIn() ?? "allowed"));
            yield return Shot("diner");
            game.OpenPlaceMenu();
            yield return null;
            yield return Shot("diner-menu");
            PickRow("Clock in");
            yield return null;
            var worked = game.WorkNow();
            Log("Worked until " + g.Clock.Label + ", stopped by " + worked.Reason + (worked.Entry != null ? ": " + worked.Entry.Text : ""));
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Shot("rick-asks");

            // Rick: Thursday, yes or no.
            yield return GoTo("rick", g.Clock.Day, (int)g.Clock.MinuteOfDay);
            game.Interact();
            // On the clock, E opens the kitchen's menu and the people in reach are rows on it.
            if (game.ListOpen) PickRow("Talk to Rick");
            yield return null;
            yield return WaitReply();
            yield return Shot("rick");
            yield return Say("yeah. I can stay till four thursday");
            yield return Shot("rick-thursday");
            Log("thursday is now: " + (g.Story.Flag("thursday") ?? "(open)"));
            if (game.Partner != null) game.EndConversation("goodbye");
            yield return new WaitForSecondsRealtime(6f);

            // The rest of the shift, scene by scene.
            Stand("diner", 0f);
            yield return new WaitForSecondsRealtime(0.5f);
            int scenes = 0;
            while (g.Economy.OnShift && scenes < 30)
            {
                worked = game.WorkNow();
                scenes++;
                Log("Worked until " + g.Clock.Label + ", stopped by " + worked.Reason + (worked.Entry != null ? ": " + worked.Entry.Text : ""));
                if (g.Clock.MinuteOfDay > 7 * 60 + 19 && g.Clock.MinuteOfDay < 7 * 60 + 22) { yield return new WaitForSecondsRealtime(0.5f); yield return Shot("mum-at-counter"); }
            }
            var shift = g.Economy.Shift(1);
            Log("Shift: " + (shift == null ? "none  FAILED" : shift.Status + ", " + g.Economy.State.UnpaidMinutes + " minutes banked") + ". Deb's answer: " + (g.Phone.Unread("deb") > 0 ? "arrived" : "not seen  FAILED"));
            yield return new WaitForSecondsRealtime(0.5f);
            game.OpenPlaceMenu();
            yield return null;
            yield return Shot("staff-meal");
            PickRow("staff meal");
            PickRow("carry it home");
            game.CloseList();

            // Four o'clock: the rota.
            game.WaitNow("bench", 1, 16 * 60 + 2);
            Stand("bench", 0f);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Shot("rota-text");
            game.OpenPhone();
            game.OpenThread("rick");
            yield return null;
            yield return Shot("phone-rick-rota");
            game.ClosePhone();

            // Home, sleep, Tuesday.
            Stand(g.Player.Home, 90f);
            g.Clock.SkipTo(1, 21 * 60);
            g.Tick();
            game.SaveNow();
            var remember = g.RememberTexts();
            float rememberStart = Time.unscaledTime;
            while (!remember.IsCompleted && Time.unscaledTime - rememberStart < 60f) yield return null;
            game.SleepNow();
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Shot("tuesday");
            LogLife("Tuesday morning, " + g.Clock.Label);
            LogJournal();
            foreach (var id in new[] { "cody", "deb", "rick", "elena", "walt" })
            {
                var st = g.Residents.States[id];
                Log(id + ": warmth " + st.Warmth + ", trust " + st.Trust + ". " + st.Summary);
                foreach (var f in st.Facts) Log("   - (day " + f.Day + ", " + f.Kind + ") " + f.Text);
            }
            foreach (var kv in g.Story.State.Flags) Log("   flag " + kv.Key + " = " + kv.Value);
            Log("DONE");
            log.Close();
            Application.Quit();
        }
    }
}
