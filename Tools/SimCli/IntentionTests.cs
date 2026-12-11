using System;
using System.IO;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>Locals acting on what they thought: going to find the player, keeping away, texting first.</summary>
    static partial class Tests
    {
        static string Line(string after, string think = "I keep thinking about what they said.", string mood = "neutral", int feel = 0)
        {
            return "{\"think\":\"" + think + "\",\"say\":\"Right.\",\"mood\":\"" + mood + "\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":" + feel + ",\"plan\":null"
                + (after == null ? "" : ",\"after\":\"" + after + "\"") + ",\"replies\":[\"Okay then.\",\"I had a long day.\",\"See you around.\"]}";
        }

        /// <summary>A minute of day 1 when this local is out and only passing time: not working, not home, not asleep.</summary>
        static int LooseMinute(GameSession g, string id)
        {
            for (int m = 8 * 60; m < 22 * 60; m += 15)
            {
                g.Clock.Set(1, m);
                var w = g.Residents.WhereIs(id);
                string what;
                if (!w.Fixed && !w.ForPlan && w.Place != g.Residents.Defs[id].Home && !g.Residents.IsAsleep(id, g.Clock.AbsMinute)
                    && g.Residents.MinutesToObligation(id, out what) != 0) return m;
            }
            return -1;
        }

        static async Task Intentions()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            var sim = g.Residents;
            var s = sim.States["cody"];

            // The game decides which intents stand.
            s.Warmth = 20;
            Check(sim.SetIntent("cody", "seek", "x", "talk") != null, "someone who dislikes the player does not go looking for them");
            Check(sim.SetIntent("cody", "text", "x", "talk") != null, "or text them first");
            s.Warmth = 80; s.Mood = "neutral";
            Check(sim.SetIntent("cody", "avoid", "x", "talk") != null, "someone fond of the player does not keep away over nothing");
            s.Mood = "hurt";
            Check(sim.SetIntent("cody", "avoid", "They laughed at me.", "talk") == null, "hurt, even a friend keeps away");
            Check(sim.SetIntent("cody", "dance", "x", "talk") != null && sim.ActiveIntent("cody").Kind == "avoid", "a kind that does not exist is refused and changes nothing");
            Check(sim.SetIntent("nobody", "seek", "x", "talk") != null, "an unknown local is refused");
            Check(sim.Stance("cody") == "avoid", "keeping away shows in their stance");
            Check(sim.TryGreet("cody") == null, "someone keeping away does not call out a hello");
            g.Clock.Set(g.Clock.Day + 1, g.Clock.MinuteOfDay);
            Check(sim.ActiveIntent("cody") == null && sim.Stance("cody") == "warm", "keeping away wears off after a while");
            s.Warmth = 10;
            Check(sim.Stance("cody") == "cold", "with nothing meant, low warmth is cold");
            s.Warmth = 50;
            Check(sim.SetIntent("cody", "none", null, null) == null && sim.Stance("cody") == "neutral", "none clears it");

            // Going to find the player.
            string seeker = null; int loose = -1;
            foreach (var id in sim.Defs.Keys) { loose = LooseMinute(g, id); if (loose >= 0) { seeker = id; break; } }
            Check(seeker != null, "someone has free time to test with");
            if (seeker != null)
            {
                g.Clock.Set(1, loose);
                var ss = sim.States[seeker];
                ss.Warmth = 60;
                Check(!sim.WantsToApproach(seeker), "nobody walks over with nothing on their mind");
                sim.SetIntent(seeker, "seek", "I owe them an apology for this morning.", "talk");
                Check(sim.WantsToApproach(seeker), "with something on their mind and time to spare, they would walk over");
                sim.Approached(seeker);
                Check(!sim.WantsToApproach(seeker), "once a day at most");
                llm.Replies.Enqueue(Line(null));
                await g.Conversation.BeginSought(seeker);
                string opener = llm.Calls[llm.Calls.Count - 1][llm.Calls[llm.Calls.Count - 1].Count - 1].Content;
                Check(opener.Contains("walked over to them yourself") && opener.Contains("I owe them an apology"), "they open with what was on their mind");
                llm.Replies.Enqueue(Line(null));
                await g.Conversation.Say("Hey, no worries.");
                llm.Replies.Enqueue(Sum);
                await g.Conversation.End("goodbye");
                Check(sim.ActiveIntent(seeker) == null, "having talked, the seeking is done");

                // Keeping away: going home when the player turns up where they are only passing time.
                g.Clock.Set(1, loose);
                ss.Mood = "hurt"; ss.Warmth = 40; ss.LeftDay = 0;
                sim.States[seeker].Appointments.Clear();
                sim.SetIntent(seeker, "avoid", "Not today.", "talk");
                Check(sim.StepAwayFromPlayer(seeker) && sim.WhereIs(seeker).Place == sim.Defs[seeker].Home, "they go home to be out of the player's way");
                Check(!sim.StepAwayFromPlayer(seeker), "and only once a day");
            }

            // The "after" tag from a line is applied when the conversation ends, not before.
            g.Clock.Set(2, 15 * 60);
            var cs = sim.States["cody"];
            cs.Warmth = 45; cs.Mood = "neutral";
            sim.SetIntent("cody", "none", null, null);
            llm.Replies.Enqueue(Line(null));
            await g.Conversation.Begin("cody");
            llm.Replies.Enqueue(Line("avoid", "That stung. I don't want to see them for a bit.", "hurt", -2));
            var r = await g.Conversation.Say("You're kind of a loser, Cody.");
            Check(r.After == "avoid" && sim.ActiveIntent("cody") == null, "the intent waits for the conversation to end");
            Check(g.Conversation.Thoughts.Latest("cody").Means == "avoid", "the thoughts view sees what they mean to do");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("local_left");
            var held = sim.ActiveIntent("cody");
            Check(held != null && held.Kind == "avoid" && held.Reason.Contains("stung") && held.Source == "talk", "after the talk, they keep away, for the reason they thought");
            Check(g.Conversation.BuildSystemPrompt("cody").Contains("keeping out of Riley's way"), "next time, the prompt knows they have been keeping away");

            llm.Replies.Enqueue("{\"say\":\"Hm.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"after\":\"dance\"}");
            sim.SetIntent("cody", "none", null, null);
            await g.Conversation.Begin("cody");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
            Check(sim.ActiveIntent("cody") == null && g.Conversation.Thoughts.Latest("cody").Notes.Exists(n => n.Contains("dance")), "an after that is not a thing is noted and ignored");

            // A broken plan leaves them keeping away.
            var g2 = New(new ScriptedLlm());
            g2.Clock.Set(2, 13 * 60);
            g2.Residents.States["tyler"].Warmth = 60;
            var plan = g2.Residents.TryAcceptPlan("tyler", new PlanProposal { Place = "bench", Day = "today", Time = "14:30" });
            Check(plan.Accepted != null, "a plan to break: " + plan.RejectedBecause);
            g2.Clock.Set(2, 16 * 60);
            g2.Residents.Tick();
            Check(g2.Residents.Stance("tyler") == "avoid", "stood up, they keep away for a while");

            // The prompt template from before "after" still offers it.
            Check(g.Conversation.BuildSystemPrompt("cody").Contains("- after:"), "the prompt explains after");
            await ReachingOut();
        }

        /// <summary>In Tyler's life, where he has numbers: a local texts first, later, and meeting first cancels it.</summary>
        static async Task ReachingOut()
        {
            var llm = new ScriptedLlm();
            var g = Tyler(llm);
            g.Clock.Set(1, 15 * 60);
            var deb = g.Residents.States["deb"];
            deb.Warmth = 60;
            int warmth = deb.Warmth;
            llm.Replies.Enqueue(Line(null));
            await g.Conversation.Begin("deb");
            llm.Replies.Enqueue(Line("text", "I was short with him. I should say something.", "sigh", 0));
            await g.Conversation.Say("you okay?");
            llm.Replies.Enqueue(Sum);
            llm.Replies.Enqueue("{\"think\":\"Just say it.\",\"say\":\"sorry about earlier. long day\",\"mood\":\"sigh\",\"posture\":\"looking_at_phone\",\"move\":\"stop\",\"feel\":2,\"plan\":null,\"replies\":[\"no worries\",\"you good?\",\"see you tomorrow\"]}");
            await g.Conversation.End("goodbye");
            var queued = g.Phone.State.Pending.Find(p => p.With == "deb" && p.ReachOut);
            Check(queued != null && queued.Text.Contains("sorry about earlier"), "she writes a text to send first");
            string ask = llm.Calls[llm.Calls.Count - 1][llm.Calls[llm.Calls.Count - 1].Count - 1].Content;
            Check(ask.Contains("text them first") && ask.Contains("I was short with him"), "the text is written from what she thought");
            Check(queued != null && queued.DeliverAbs >= g.Clock.AbsMinute + Intents.ReachOutSoonest, "and it arrives a while later, not at once");
            Check(deb.Warmth == warmth, "reaching out does not move her own warmth");
            if (queued != null)
            {
                g.Clock.Set(GameClock.DayOf(queued.DeliverAbs), GameClock.MinuteOf(queued.DeliverAbs) + 1);
                g.Tick();
                var thread = g.Phone.Thread("deb");
                Check(thread != null && thread.Messages[thread.Messages.Count - 1].Text.Contains("sorry about earlier"), "it arrives on the phone");
                Check(g.Residents.ActiveIntent("deb") == null, "once sent, it is off her mind");
            }

            // Meeting before it arrives: the text is dropped.
            g.Clock.Set(2, 15 * 60);
            llm.Replies.Enqueue(Line(null));
            await g.Conversation.Begin("deb");
            llm.Replies.Enqueue(Line("text", "I should check on him tonight.", "warm", 0));
            await g.Conversation.Say("see you");
            llm.Replies.Enqueue(Sum);
            llm.Replies.Enqueue("{\"say\":\"you get home ok?\",\"mood\":\"warm\",\"posture\":\"looking_at_phone\",\"move\":\"stop\",\"feel\":0,\"plan\":null}");
            await g.Conversation.End("goodbye");
            Check(g.Phone.State.Pending.Exists(p => p.With == "deb" && p.ReachOut), "another text waits to go");
            llm.Replies.Enqueue(Line(null));
            await g.Conversation.Begin("deb");
            Check(!g.Phone.State.Pending.Exists(p => p.With == "deb" && p.ReachOut), "meeting in person drops it");
            Check(g.Conversation.BuildSystemPrompt("deb").Contains("meaning to text"), "and she can say it to his face instead");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");

            // Keeping away by text: slow to answer.
            g.Clock.Set(3, 15 * 60);
            double usual = g.Phone.ReplyDelay("deb");
            deb.Mood = "hurt";
            g.Residents.SetIntent("deb", "avoid", "Not now.", "text");
            Check(g.Phone.ReplyDelay("deb") >= usual + Intents.AvoidTextDelay - 0.01, "someone keeping away leaves texts on read for a while");

            // It is saved.
            string path = Path.Combine(Path.GetTempPath(), "nf-intent-" + Guid.NewGuid().ToString("N") + ".json");
            var a = Tyler(new ScriptedLlm(), path);
            a.Residents.States["deb"].Mood = "hurt";
            a.Residents.SetIntent("deb", "avoid", "He laughed.", "talk");
            a.Save();
            var b = Tyler(new ScriptedLlm(), path);
            b.TryLoadSave();
            var back = b.Residents.ActiveIntent("deb");
            Check(back != null && back.Kind == "avoid" && back.Reason == "He laughed.", "what they mean to do is saved");
            try { File.Delete(path); } catch (Exception) { }
        }
    }
}
