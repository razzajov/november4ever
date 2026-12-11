using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    static partial class Tests
    {
        static string Heard(string think, string mood = "guarded", int feel = 0, string remember = null, string aside = null, string intent = "none")
        {
            var o = new Newtonsoft.Json.Linq.JObject();
            o["think"] = think; o["mood"] = mood; o["feel"] = feel;
            o["remember"] = remember; o["aside"] = aside; o["intent"] = intent;
            return o.ToString(Newtonsoft.Json.Formatting.None);
        }

        static async Task Overhearing()
        {
            string path = Path.Combine(Path.GetTempPath(), "nf-overhear-" + Guid.NewGuid().ToString("N") + ".json");
            var llm = new ScriptedLlm();
            var g = New(llm, path);
            g.Clock.Set(1, 10 * 60 + 5);

            // A conversation with the player hands its lines to whoever is listening for the end of it.
            List<Turn> finished = null;
            string finishedWith = null;
            g.Conversation.Finished += (id, turns, reason) => { finishedWith = id; finished = turns; };
            llm.Replies.Enqueue("{\"think\":\"He wants something.\",\"say\":\"Morning.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":null}");
            await g.Conversation.Begin("tyler");
            llm.Replies.Enqueue("{\"think\":\"Twenty bucks is twenty bucks.\",\"say\":\"Yeah, I could use it.\",\"mood\":\"warm\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":1,\"plan\":null}");
            await g.Conversation.Say("I can cover Cody's trip money");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
            Check(finishedWith == "tyler" && finished != null && finished.Count == 4, "the end of a conversation hands over what was said");
            var heard = g.Conversation.HeardFrom("tyler", finished);
            Check(heard.Count == 3 && heard[0].Speaker == "Tyler" && heard[1].Speaker == g.Player.Name && heard[1].Text.Contains("Cody"),
                "a bystander hears the spoken lines only, not the game's stage directions");
            Check(!heard.Exists(h => h.Text.Contains("Twenty bucks")), "nobody overhears a private thought");

            // Elena overhears it.
            var e = g.Residents.States["elena"];
            int warmth = e.Warmth, facts = e.Facts.Count;
            llm.Replies.Enqueue(Heard("Riley is paying Tyler's way again. Kind, or a bit much.", "smirk", 3, "Riley offered Tyler money for Cody's trip.", "Of course he said yes."));
            var r = await g.Conversation.Overhear("elena", "diner", heard, true, new[] { "tyler" });
            var call = llm.Calls[llm.Calls.Count - 1];
            Check(call[0].Content.Contains("Riley: I can cover Cody's trip money") && call[0].Content.Contains("Riley talking with Tyler"), "the overheard lines and who said them are in her prompt");
            Check(call[0].Content.Contains("ONE RULE THAT NEVER BENDS"), "the child safety rule is on the overhearing prompt too");
            Check(!call[0].Content.Contains("Twenty bucks"), "Tyler's thought is not in her prompt");
            Check(!r.Failed && r.Mood == "smirk" && e.Mood == "smirk", "her face changes");
            Check(r.Feel == 1 && e.Warmth == warmth + 1, "feel is held to -1..1 when you only overheard");
            Check(e.Facts.Count == facts + 1 && e.Facts[e.Facts.Count - 1].Kind == "overheard" && e.Facts[e.Facts.Count - 1].Text.Contains("money for Cody"), "what she learned about the player becomes a fact");
            Check(r.Aside == "Of course he said yes.", "a short mutter is kept for the game to show");
            var logged = g.Conversation.Thoughts.Latest("elena");
            Check(logged != null && logged.Overheard != null && logged.Overheard.Contains("Tyler") && logged.Think.Contains("Kind"), "the thoughts view gets the overheard thought");

            llm.Replies.Enqueue(Heard("Again.", "neutral", 1));
            await g.Conversation.Overhear("elena", "diner", heard, true, new[] { "tyler" });
            llm.Replies.Enqueue(Heard("And again.", "neutral", 1));
            var capped = await g.Conversation.Overhear("elena", "diner", heard, true, new[] { "tyler" });
            Check(e.Warmth == warmth + 2 && capped.FeelCounted == 0, "overhearing moves warmth at most two points a day");

            // Junk is thrown out, and nothing breaks.
            llm.Replies.Enqueue(Heard("Hm.", "furious", 0, "ok", "This is a very long thing to mutter under your breath while other people are talking nearby, really.", "kidnap"));
            var junk = await g.Conversation.Overhear("elena", "diner", heard, true, new[] { "tyler" });
            Check(junk.Mood == e.Mood && Tags.Has(Tags.Moods, junk.Mood) && junk.Notes.Exists(n => n.Contains("furious")), "a mood that is not a mood is ignored");
            Check(junk.Aside == null && junk.Remember == null && junk.Intent == "none", "a long mutter, a junk memory and an unknown intent are dropped");

            // Wanting to do something about it goes to whoever owns intentions, when anyone does.
            var wired = g.Conversation.SetIntent;
            Check(wired != null, "the session wires overheard intents to the residents");
            if (wired != null)
            {
                e.Warmth = Math.Max(e.Warmth, 50);
                Check(wired("elena", "seek", "I should talk to Riley.") == null && g.Residents.ActiveIntent("elena").Source == "overheard", "an overheard intent reaches the residents, marked overheard");
                g.Residents.SetIntent("elena", "none", null, null);
            }
            g.Conversation.SetIntent = null;
            llm.Replies.Enqueue(Heard("I should talk to Riley.", "neutral", 0, null, null, "seek"));
            var noHook = await g.Conversation.Overhear("elena", "diner", heard, true, new[] { "tyler" });
            Check(noHook.Intent == "seek" && noHook.Notes.Exists(n => n.Contains("nothing acts on that yet")), "with nothing to act on it, the intent is only noted");
            string asked = null;
            g.Conversation.SetIntent = (id, kind, reason) => { asked = id + " " + kind; return null; };
            llm.Replies.Enqueue(Heard("I should talk to Riley.", "neutral", 0, null, null, "seek"));
            await g.Conversation.Overhear("elena", "diner", heard, true, new[] { "tyler" });
            Check(asked == "elena seek", "the intent is passed on to be decided");

            // Two locals talking, not the player: no model call at all. What was said is noted by rule, as it was said.
            asked = null;
            warmth = e.Warmth;
            facts = e.Facts.Count;
            int callsBefore = llm.Calls.Count;
            for (int i = 0; i < 5; i++)
            {
                var local = new List<HeardLine> { new HeardLine { Speaker = "Tyler", Text = "Rick, I can't lose Thursday " + i + "." } };
                var quiet = await g.Conversation.Overhear("elena", "diner", local, false, new[] { "tyler", "rick" });
                Check(quiet.Failed && quiet.Notes.Exists(n => n.Contains("no model call")), "two locals talking costs no model call (" + i + ")");
            }
            Check(llm.Calls.Count == callsBefore, "the model was not asked what she made of two locals talking");
            Check(e.Warmth == warmth && e.Facts.Count == facts && asked == null, "overhearing two locals does not move how she feels about the player");
            Check(e.Overheard.Count == ConversationEngine.MaxOverheardLately && e.Overheard[e.Overheard.Count - 1].Contains("Thursday 4"), "what she overheard is kept, newest last, and capped");
            Check(g.Conversation.BuildSystemPrompt("elena").Contains("Things you overheard lately:") && g.Conversation.BuildSystemPrompt("elena").Contains("Thursday 4"), "and it reaches her prompt");

            // A failed call changes nothing.
            warmth = e.Warmth;
            string mood = e.Mood;
            llm.Replies.Enqueue("THROW"); llm.Replies.Enqueue("not json");
            var failedCall = await g.Conversation.Overhear("elena", "diner", heard, true, new[] { "tyler" });
            Check(failedCall.Failed && e.Warmth == warmth && e.Mood == mood, "a failed overhearing call changes nothing");

            // Who is in earshot, with no 3D world: the others at the same place.
            bool found = false;
            for (int m = 6 * 60; m < 22 * 60 && !found; m += 15)
            {
                g.Clock.Set(2, m);
                string place = g.Residents.WhereIs("tyler").Place;
                var near = g.Conversation.InEarshot(place, "tyler");
                if (near.Count == 0) continue;
                found = true;
                Check(!near.Contains("tyler") && near.TrueForAll(id => g.Residents.WhereIs(id).Place == place), "earshot is everyone else at the same place");
            }
            Check(found, "somebody shares a place with Tyler some time in the day");

            // Locals say their written lines to each other: each pair once a day, with a gap between any two.
            g.Clock.Set(3, 9 * 60);
            var ex = g.Conversation.TryLocalExchange("diner", new[] { "tyler", "elena" });
            Check(ex != null && (ex.From == "tyler" || ex.From == "elena") && ex.Line.Length > 0, "two locals with lines for each other say one");
            Check(ex != null && ex.Heard(g.Residents).Count >= 1, "and it can be overheard");
            g.Clock.Set(3, 9 * 60 + 5);
            Check(g.Conversation.TryLocalExchange("diner", new[] { "tyler", "rick" }) == null, "not two exchanges back to back");
            g.Clock.Set(3, 11 * 60);
            Check(g.Conversation.TryLocalExchange("diner", new[] { "tyler", "elena" }) == null, "the same two do not repeat themselves the same day");
            Check(g.Conversation.TryLocalExchange("diner", new[] { "tyler" }) == null, "nobody to talk to, nothing said");
            g.Clock.Set(4, 9 * 60);
            Check(g.Conversation.TryLocalExchange("diner", new[] { "tyler", "elena" }) != null, "the next day they talk again");

            // What she overheard survives a save.
            g.Save();
            var saved = g.Residents.States["elena"].Overheard.Count;
            var h = New(new ScriptedLlm(), path);
            Check(h.TryLoadSave() && h.Residents.States["elena"].Overheard.Count == saved, "what a local overheard is saved and loaded");
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
