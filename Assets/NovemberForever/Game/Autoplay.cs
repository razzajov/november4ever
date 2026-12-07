using System.Collections;
using System.IO;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// A scripted play-through for checking the build without a person at the keyboard.
    /// Start the game with -nf-autoplay. It walks up to both locals over two in-game days,
    /// types real lines to the real model, and writes screenshots and a log next to the game.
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
            game.Session.Residents.Tick();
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

        IEnumerator Script()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            Log("Town anchors found: " + (GameObject.Find("TownAnchors") != null) + ". Model problem: " + (game.Session.Llm.Problem() ?? "none"));
            yield return Shot("start");
            // -nf-cart: only look at Walt and his cart, then stop.
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-nf-cart") >= 0)
            {
                yield return WaltShot();
                Log("DONE");
                log.Close();
                Application.Quit();
                yield break;
            }
            // A clear stretch of pavement: check that the player's body really walks.
            Vector3 before = game.Player.transform.position;
            yield return Walk(1.5f);
            LogAnimator("player", game.Player.Body);
            Log("walked " + Vector3.Distance(before, game.Player.transform.position).ToString("0.0") + " m in 1.5 s");
            yield return Shot("walk-test");
            game.Player.ScriptedMove = null;

            // Day 1, Tyler's smoke break.
            yield return GoTo("tyler", 1, 10 * 60 + 2);
            yield return Shot("tyler-before");
            game.Interact();
            yield return null;
            yield return WaitReply();
            yield return Shot("tyler-greets");
            yield return Pick(0);
            yield return Shot("tyler-reply");
            yield return Say("my brother was into trains at that age too. what's Cody into about them?");
            yield return Shot("tyler-cody");
            game.DebugOpen = true;
            yield return Shot("debug-view");
            game.DebugOpen = false;
            yield return Say("want to hang out after your shift tomorrow? bench, quarter past two?");
            yield return Shot("tyler-plan");
            game.EndConversation("goodbye");
            yield return new WaitForSecondsRealtime(6f);

            // Day 1, Elena's lunch, then walk together.
            yield return GoTo("elena", 1, 12 * 60 + 5);
            game.Interact();
            yield return null;
            yield return WaitReply();
            yield return Shot("elena-greets");
            yield return Pick(1);
            yield return Shot("elena-reply");
            game.Player.Teleport(game.Player.transform.position, 90f);
            yield return Walk(1.0f);
            yield return Say("walk with me a minute? I heard they might cut the library's days");
            yield return Walk(4.0f);
            LogAnimator("player", game.Player.Body);
            if (game.Partner != null) LogAnimator(game.Partner.Id, game.Partner.GetComponentInChildren<Animator>());
            yield return Shot("elena-walking");
            game.Player.ScriptedMove = null;
            yield return Say("I came back because my mum got sick. she's better now.");
            yield return Shot("elena-mum");
            // Stand still, let her stop, then walk off without a goodbye.
            yield return Say("anyway. this is me");
            if (game.Partner != null) game.Partner.MoveTag = "stop";
            yield return Walk(7.0f);
            game.Player.ScriptedMove = null;
            if (game.Partner != null) game.EndConversation("goodbye");
            Log("Walked off. Partner is now " + (game.Partner == null ? "none" : game.Partner.Id));
            yield return new WaitForSecondsRealtime(6f);

            // Sleep to day 2.
            game.Session.Clock.SkipTo(1, 21 * 60);
            game.SleepNow();
            Log("Slept.");
            foreach (var kv in game.Session.Residents.States)
            {
                Log(kv.Key + ": warmth " + kv.Value.Warmth + ", trust " + kv.Value.Trust + ". " + kv.Value.Summary);
                foreach (var f in kv.Value.Facts) Log("   - (day " + f.Day + ", " + f.Kind + ") " + f.Text);
                foreach (var p in kv.Value.Plans) Log("   plan: " + p.Place + " day " + p.Day + " minute " + p.Minute + " " + p.Status);
            }

            // Waiting at the bench skips time, in game minutes, and never past the time asked for.
            var bench = game.Session.World.Place("bench");
            double waitFrom = game.Session.Clock.AbsMinute;
            game.OpenWait(bench);
            Log("Wait chooser offers " + TimeUtil.FormatHm(GameClock.MinuteOf(game.WaitTarget)) + " at " + game.Session.Clock.Label);
            yield return null;
            yield return Shot("wait-chooser");
            game.CloseWait();
            var waited = game.WaitNow("bench", 2, 7 * 60 + 40);
            double waitedFor = game.Session.Clock.AbsMinute - waitFrom;
            Log("Waited at the bench: " + game.DescribeWait(waited) + " (" + waitedFor.ToString("0") + " game minutes, reason " + waited.Reason + ")"
                + (waitedFor < 1 || waitedFor > 40.01 ? "  FAILED wait did not move the clock as asked" : ""));

            // Elena calls out when the player comes near, with no conversation open; answering starts one.
            yield return GoTo("elena", 2, 7 * 60 + 50);
            yield return new WaitForSecondsRealtime(0.5f);
            Log("Hello: " + (game.Greeter == null ? "none  FAILED nobody called out" : game.OutLoudSpeaker(game.Greeter.Def.Name, game.GreetingLine) + ": " + game.GreetingLine) + ". In a conversation: " + (game.Partner != null));
            yield return Shot("hello");
            game.AnswerGreeting("Morning. That your bench, then?", false);
            yield return WaitReply();
            Log("After answering: partner " + (game.Partner == null ? "none  FAILED answering did not start a conversation" : game.Partner.Id) + ", turns " + game.Session.Conversation.Turns.Count);
            yield return Shot("hello-answered");
            if (game.Partner != null) game.EndConversation("goodbye");
            yield return new WaitForSecondsRealtime(6f);

            // In a scene the clock crawls: about five game minutes to a real minute.
            double sceneFrom = game.Session.Clock.AbsMinute;
            yield return new WaitForSeconds(6f);
            double scenePassed = game.Session.Clock.AbsMinute - sceneFrom;
            Log("Six real seconds in a scene took " + scenePassed.ToString("0.00") + " game minutes" + (scenePassed < 0.3 || scenePassed > 0.8 ? "  FAILED scene clock rate is off" : ""));

            // Day 2.
            yield return GoTo("elena", 2, 8 * 60);
            game.Interact();
            yield return null;
            yield return WaitReply();
            yield return Shot("day2-elena");
            yield return Say("morning. sorry I wandered off yesterday");
            yield return Shot("day2-elena-reply");
            game.EndConversation("goodbye");
            yield return new WaitForSecondsRealtime(5f);

            yield return GoTo("tyler", 2, 14 * 60 + 15);
            game.Interact();
            yield return null;
            yield return WaitReply();
            yield return Shot("day2-tyler");
            yield return Say("told you I'd be here. how's Cody?");
            yield return Shot("day2-tyler-reply");
            game.EndConversation("goodbye");
            yield return new WaitForSecondsRealtime(6f);

            // Walt and his oxygen cart, out at the bus shelter.
            yield return WaltShot();

            foreach (var kv in game.Session.Residents.States)
                Log(kv.Key + " end: warmth " + kv.Value.Warmth + ", trust " + kv.Value.Trust + ". " + kv.Value.Summary);
            Log("DONE");
            log.Close();
            Application.Quit();
        }
    }
}
