using System;
using System.Collections.Generic;
using System.IO;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>The first moments: which key hint fits, when it goes for good, and who nudges Tyler on Monday. No graphics, no model.</summary>
    static partial class Tests
    {
        static HashSet<string> Moment(params string[] words) { return new HashSet<string>(words); }

        /// <summary>Let real seconds pass in small steps, as frames would, and return the hint that is up at the end.</summary>
        static string Hint(GameSession g, double seconds, params string[] words)
        {
            var moment = Moment(words);
            HintDef h = null;
            for (double t = 0; t < seconds - 0.0001; t += 0.25) h = g.Onboard.Pick(moment, 0.25);
            return h == null ? null : h.Id;
        }

        static void OnboardingChecks()
        {
            var g = Tyler(new ScriptedLlm());
            var o = g.Onboard;
            Check(o != null && o.Def.Enabled && o.Def.Hints.Count > 0 && o.Def.Problem() == null, "onboarding.json loads and is sound");
            Check(o.Def.Keys.Count > 0 && o.Def.Tools.Count > 0, "the pause menu has the player's keys and, apart from them, ours");
            foreach (var h in o.Def.Hints)
                Check(h.Text.Length <= 60 && h.Keys.Length <= 12, "hint '" + h.Id + "' is one short line");

            // Standing in the room at 05:02 with seven unread texts.
            Check(Hint(g, 1, "free", "home", "unread") == null, "nothing is said in the first second");
            Check(Hint(g, 2, "free", "home", "unread") == "look", "then the first hint is how to look around");
            o.Used("look");
            Check(o.Current == null, "moving the mouse takes it away at once");
            Check(Hint(g, 2, "free", "home", "unread") == null, "there is a pause before the next one");
            Check(Hint(g, 3, "free", "home", "unread") == "move", "then how to walk");
            Check(Hint(g, 5, "free", "home", "unread") == "move", "one hint at a time: the phone waits while walking is still up");
            o.Used("move");
            Check(Hint(g, 6, "free", "home", "unread") == "phone", "with texts unread, the phone is next");
            Check(Hint(g, 1, "home", "phone") == null, "it goes when the phone is in his hand");
            o.Used("phone");
            Check(Hint(g, 8, "free", "home", "unread") == null, "and never comes back, however many texts arrive");

            // A player who already knows never sees a hint for it.
            var k = Tyler(new ScriptedLlm());
            k.Onboard.Used("look"); k.Onboard.Used("move"); k.Onboard.Used("phone");
            Check(Hint(k, 8, "free", "home", "unread") == null, "someone who walked and opened the phone straight away is told nothing at home");
            Check(Hint(k, 10, "free", "street") == "map", "out on the street, the map");
            k.Onboard.Used("map");
            Check(Hint(k, 5, "free", "street", "moving", "due_soon") == "late", "walking to a shift that is about to start, how to walk faster");
            k.Onboard.Used("hurry");
            Check(Hint(k, 30, "free", "street", "moving") == null, "learning it once covers both hints for the same key");

            // Typing.
            Check(Hint(k, 1, "talking", "typing") == "say", "the first time the text box opens, it says there are no set lines");
            k.Onboard.Used("say");
            Check(Hint(k, 5, "talking", "typing") == null, "and not again once a line has been said");

            // Ignored, a hint gives up.
            var n = Tyler(new ScriptedLlm());
            n.Onboard.Used("look"); n.Onboard.Used("move"); n.Onboard.Used("phone"); n.Onboard.Used("map"); n.Onboard.Used("hurry");
            Check(Hint(n, 31, "free", "street") == "menu", "left alone for half a minute, it mentions Esc");
            Check(Hint(n, 20, "free", "street") == null && n.Onboard.Open().Contains("menu") == false, "a hint that is never acted on stops being offered");
            Check(n.Onboard.Open().Count == 1 && n.Onboard.Open()[0] == "say", "leaving only what has not come up yet: " + string.Join(", ", n.Onboard.Open()));

            // Saved with the game.
            string path = Path.Combine(Path.GetTempPath(), "nf-onboard-" + Guid.NewGuid().ToString("N") + ".json");
            var s = Tyler(new ScriptedLlm(), path);
            s.Onboard.Used("look"); s.Onboard.Used("move");
            s.Save();
            var l = Tyler(new ScriptedLlm(), path);
            Check(l.TryLoadSave() && l.Onboard.Count("move") == 1 && Hint(l, 6, "free", "home", "unread") == "phone", "what the player has learned is saved with the game");
            File.Delete(path);

            // A bad file is refused.
            var bad = new OnboardingDef();
            bad.Hints.Add(new HintDef { Id = "x", Text = "X" });
            Check(bad.Problem() != null, "a hint with no when is refused, because it would always be on screen");
            bad.Hints[0].When.Add("free");
            bad.Hints.Add(new HintDef { Id = "x", Text = "Y", When = new List<string> { "free" } });
            Check(bad.Problem() != null, "two hints with one id are refused");
            var off = new Onboarding(g, null);
            Check(off.Pick(Moment("free"), 10) == null, "with no file there are no hints and nothing breaks");

            // What to do now: Tyler's own first steps, plainer the longer they are left.
            var w = Tyler(new ScriptedLlm());
            Check(w.Life.Guide.Count >= 4, "Tyler's file has his first steps");
            foreach (var step in w.Life.Guide)
                Check(step.Lines.Count >= 2 && step.Done.Count > 0 && step.Lines[1].After > step.Lines[0].After, "step '" + step.Id + "' can be finished and has a plainer second line");
            string[] room = { "free", "home", "unread", "shift_today" };
            Check(w.Onboard.Step(Moment(room), 1) == null, "nothing is said in the first second");
            string first = w.Onboard.Step(Moment(room), 3);
            Check(first != null && first.Contains("alarm") && w.Onboard.StepLevel == 0, "then he is told about the alarm: " + first);
            string plain = w.Onboard.Step(Moment(room), 20);
            Check(plain != first && plain.Contains("Silence it") && w.Onboard.StepLevel == 1, "left alone, it says exactly what to press: " + plain);
            Check(w.Onboard.Step(Moment("home", "list", "unread", "shift_today"), 60) == plain, "time in a list does not count against him, and the line stays to be followed");
            w.Story.Act("phone_alarm", "silence");
            string next = w.Onboard.Step(Moment(room), 4);
            Check(w.Onboard.StepId == "phone" && next.Contains("Tab"), "the alarm silenced, the phone is next: " + next);
            w.Onboard.Used("phone"); w.Onboard.Used("thread");
            w.Onboard.Step(Moment(room), 1);
            Check(w.Onboard.StepId == "work", "the texts read and Cody not yet up, it is work");
            w.Story.Set("alarm_done", "yes");
            Check(w.Onboard.Step(Moment(room), 4).Contains("Cody") && w.Onboard.StepId == "cody", "once Cody is up, him first");
            w.Onboard.Used("talk");
            string go = w.Onboard.Step(Moment(room), 4);
            Check(w.Onboard.StepId == "work" && go.Contains("Lamplight") && go.Contains("map"), "after Cody, where work is and how to find it: " + go);
            Check(w.Onboard.Step(Moment("free", "street", "moving", "shift_today"), 30).Contains("W A S D"), "still not there, how to walk to it");
            string clock = w.Onboard.Step(Moment("free", "work_place", "shift_today"), 2);
            Check(w.Onboard.StepId == "clock_in" && clock.Contains("Clock in"), "at the Lamplight, how to clock in: " + clock);
            Check(w.Onboard.Step(Moment("free", "work_place", "on_shift"), 30) == null && w.Onboard.StepId == null, "clocked in, there is nothing left to say");
            Check(w.Onboard.Step(Moment(room), 30) == null, "and the steps do not come back");

            var late = Tyler(new ScriptedLlm());
            string hurry = late.Onboard.Step(Moment("free", "home", "unread", "shift_today", "due_soon"), 4);
            Check(late.Onboard.StepId == "work", "with the shift half an hour off, work comes before the alarm and the phone: " + hurry);

            // Monday morning: people do the nudging.
            var a = Tyler(new ScriptedLlm());
            Go(a, 1, 5 * 60 + 10, a.Life.Home);
            Check(Told(a, "Tyler. Your phone."), "the alarm left ringing, Cody says so from the other bed");
            var b = Tyler(new ScriptedLlm());
            Check(b.Story.Act("phone_alarm", "silence"), "the alarm can be silenced");
            Go(b, 1, 5 * 60 + 50, b.Life.Home);
            Check(!Told(b, "Tyler. Your phone."), "silenced, nobody has to say anything");
            Check(Told(b, "Quarter to six"), "still at home at quarter to six, he is told how near the Lamplight is");
            int rick = b.Phone.Unread("rick");
            Go(b, 1, 6 * 60 + 15, b.Life.Home);
            Check(b.Phone.Unread("rick") == rick + 1 && Told(b, "its ten past"), "not there at ten past six, Rick texts");
            var c = Tyler(new ScriptedLlm());
            RunTo(c, 1, 6 * 60 + 30, true);
            Check(c.Economy.OnShift && !Told(c, "its ten past"), "at the fryer on time, he does not");
        }
    }
}
