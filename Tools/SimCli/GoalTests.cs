using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>
    /// What the game puts on screen about the way down and the way out: the goal line and the
    /// notes behind it, the door of home, the answers a local is told before they are asked, the
    /// "asked" tag, and the times offered for leaving together. No model and no graphics.
    /// </summary>
    static partial class Tests
    {
        static async Task GoalChecks()
        {
            GoalsFromTheRent();
            AnswersBeforeAsking();
            LeavingTogetherOnScreen();
            GoalsFromStarkEvents();
            GoalsFromTheBody();
            await AskedInTheirOwnWords();
        }

        static GoalLine Goal(GameSession g, string kind) { return Goals.Now(g).FirstOrDefault(x => x.Kind == kind); }

        static void GoalsFromTheRent()
        {
            var g = Out();
            Check(Goals.Open(g).Count == 0, "a first morning with nothing overdue has no goal on the line");
            RunTo(g, 13, 12 * 60, true);
            var rent = Goal(g, "rent");
            Check(g.Housing.State.Status == "notice" && rent != null && !rent.Status && rent.ByAbs == g.Housing.State.LockoutAbs, "the final notice is a goal, due when the locks change");
            Check(rent != null && rent.Text.Contains("$") && Goals.Line(g, rent).Contains("by "), "it says how much, and by when: " + (rent == null ? "" : Goals.Line(g, rent)));
            string door = g.Housing.DoorLine(g.Life.Home);
            Check(door != null && door.Contains("locks change") && door.Contains("$"), "the notice can be read on the door: " + door);
            Check(g.Housing.DoorLine("diner") == null, "and nowhere else");
            Check(g.PlayerSelf("cody").Contains("final notice"), "the replies he is offered know about the notice");

            var h = Evicted();
            Check(Goal(h, "rent") == null && Goal(h, "roof") != null && Goals.Open(h)[0].Kind == "roof", "once the locks have changed, the goal is a roof for tonight");
            Check(h.Housing.LostHome == h.Life.Home && h.Housing.DoorLine(h.Life.Home).Contains("does not turn"), "and the key does not turn in the old door");
            Check(h.PlayerSelf("walt").Contains("nowhere to sleep tonight"), "the replies he is offered know he has nowhere to sleep");
            h.Housing.AskToStay("walt");
            var staying = Goal(h, "staying");
            Check(Goal(h, "roof") == null && staying != null && staying.Status && staying.Text.Contains("Walt") && staying.Place == h.Residents.Defs["walt"].Home, "on Walt's floor the goal goes, and the notes say whose floor: " + (staying == null ? "" : staying.Text));
            Check(!Goals.Open(h).Exists(x => x.Status), "how things stand never goes on the goal line");
        }

        static void AnswersBeforeAsking()
        {
            // The same question to two copies of the same night: one only asks what the answer would be.
            var a = Evicted();
            var b = Evicted();
            foreach (var id in new[] { "cody", "deb", "vic", "sunny", "walt", "marcus", "dani" })
            {
                var would = a.Housing.WouldHost(id);
                var asked = b.Housing.AskToStay(id);
                Check(would.Yes == asked.Yes && would.Why == asked.Why && would.Line == asked.Line, "the answer told in advance is the answer given, for " + id + ": " + would.Why + " / " + asked.Why);
                Check(a.Housing.Host == null && !Knows(a, id, "sleep at mine"), "and knowing it in advance changes nothing, for " + id);
            }
            var g = Out();
            Check(g.Leaving.WouldCome("cody").Why == "minor" && g.Leaving.WouldCome("deb").Why == "never" && g.Leaving.WouldCome("elena").Why == "not_yet", "who would come is decided by the same rules as asking");
            g.Story.Set("elena_job", "go");
            Check(g.Leaving.WouldCome("elena").Why == "feelings", "Elena needs to be close");
            Close(g, "elena");
            var yes = g.Leaving.WouldCome("elena");
            Check(yes.Yes && yes.Line.Contains("How, and when") && g.Leaving.State.Along == null, "close enough, she would come, and nothing is settled until a time is");
        }

        static void LeavingTogetherOnScreen()
        {
            var g = Out();
            g.Story.Set("elena_job", "go");
            Close(g, "elena");
            var slots = g.Leaving.Slots();
            Check(slots.Count > 0 && !slots.Exists(s => s.Way.Id == "freight") && !slots.Exists(s => s.Way.Id == "drive"), "the times offered are only by ways two can take, now: " + string.Join(", ", slots.Select(s => s.Way.Id + " d" + s.Day + " " + TimeUtil.FormatHm(s.Minute)).ToArray()));
            double now = g.Clock.AbsMinute;
            Check(slots.All(s => GameClock.Abs(s.Day, s.Minute) >= now + g.Leaving.Def.Along.NoticeMinutes), "none sooner than she could be ready");
            Check(slots.Where(s => s.Way.Id == "bus").All(s => s.Way.Departs.Contains(TimeUtil.FormatHm(s.Minute))) && slots.Exists(s => s.Way.Id == "bus"), "the bus is offered at its own times");
            // Every time offered is one the game accepts.
            foreach (var s in slots)
            {
                var copy = Out();
                copy.Story.Set("elena_job", "go");
                Close(copy, "elena");
                var a = copy.Leaving.AskAlong("elena", s.Way.Id, s.Day, s.Minute);
                Check(a.Yes, "offered and accepted: " + s.Way.Id + " day " + s.Day + " " + TimeUtil.FormatHm(s.Minute) + (a.Yes ? "" : " (" + a.Why + ")"));
            }

            var bus = slots.First(s => s.Way.Id == "bus");
            g.Leaving.AskAlong("elena", "bus", bus.Day, bus.Minute);
            var along = Goal(g, "along");
            Check(along != null && along.ByAbs == GameClock.Abs(bus.Day, bus.Minute) && along.Place == "bus_stop" && along.Text.Contains("Elena") && along.Text.Contains("the bus"), "the arrangement is a goal: where, with whom, by when: " + (along == null ? "" : Goals.Line(g, along)));
            Check(g.PlayerSelf("elena").Contains("leave town with you") && g.PlayerSelf("cody").Contains("Has told nobody else"), "and the replies he is offered know it");
            string said = g.Leaving.CallOff();
            Check(said != null && said.Contains("Elena") && g.Leaving.State.Along == null && Goal(g, "along") == null, "calling it off takes it away: " + said);
            Check(!g.Leaving.State.StoodUp.Contains("elena") && Knows(g, "elena", "called it off"), "it is remembered, but it is not standing her up");
            Check(!g.Residents.States["elena"].Appointments.Exists(a => a.Activity != null && a.Activity.Contains("one bag")), "and she will not be at the shelter with a bag");
        }

        static void GoalsFromStarkEvents()
        {
            var g = StarkTyler(5);
            RunTo(g, 16, 18 * 60, true);
            var e = Make(g, "ice_storm", null, null);
            var stark = e == null ? null : g.Stark.GoalFor(e.Id, "check_on");
            if (stark == null) { Check(false, "the storm sets a goal to put on screen"); return; }
            var line = Goal(g, "stark_check_on");
            Check(line != null && line.ByAbs == stark.ByAbs && line.Place == stark.Place && line.Who == stark.Target, "the storm's goal is on the line, with its place and deadline");
            Check(Goals.Line(g, line).EndsWith("by 07:00 tomorrow"), "and says by when: " + Goals.Line(g, line));
            Check(Goals.Urgent(g, line) == (line.ByAbs - g.Clock.AbsMinute <= Goals.UrgentMinutes), "it turns yellow only when the deadline is close");
            Check(g.PlayerSelf("cody").Contains("Has on their mind: Look in on"), "the replies he is offered know what is asked of him");
            Go(g, 16, 21 * 60, stark.Place);
            Check(stark.Status == "met" && Goal(g, "stark_check_on") == null, "once it is done it is off the line");
        }

        static void GoalsFromTheBody()
        {
            var g = Evicted();
            g.Body.State.Hunger = g.Body.Def.HungryAt + 1;
            var eat = Goal(g, "eat");
            Check(eat != null && eat.Status, "hungry is how things stand");
            g.Body.State.Hunger = g.Body.Def.WeakAt + 1;
            eat = Goal(g, "eat");
            Check(eat != null && !eat.Status && Goals.Urgent(g, eat), "too weak to stand, eating is the goal, and it is urgent");
            g.Body.Die("hunger", null);
            Check(g.Ending != null && Goals.Now(g).Count == 0, "after the end there is nothing on the line");
        }

        static string Asked(string say, string asked)
        {
            return "{\"think\":\"Fine.\",\"say\":\"" + say + "\",\"mood\":\"neutral\",\"posture\":\"hands_in_pockets\",\"move\":\"stop\",\"feel\":0,\"plan\":null" + (asked == null ? "" : ",\"asked\":\"" + asked + "\"") + ",\"replies\":[\"Thanks.\",\"I owe you.\",\"See you later.\"]}";
        }

        static async Task AskedInTheirOwnWords()
        {
            var llm = new ScriptedLlm();
            var g = Tyler(llm);
            g.Town.Reseed(7);
            RunTo(g, 20, 10 * 60 + 5, true);
            llm.Replies.Enqueue(Asked("Tyler.", null));
            await g.Conversation.Begin("walt");
            string prompt = llm.Calls.Last()[0].Content;
            Check(prompt.Contains("BIG ASKS") && prompt.Contains("(\"stay\"): you say yes"), "Walt is told before he is asked that he would have him");
            Check(prompt.Contains("(\"come\"): you ") && prompt.Contains("(\"leaving\")"), "and whether he would leave with him, and what to do if told he is going");
            Check(!g.Conversation.BuildSystemPrompt("deb").Contains("BIG ASKS"), "a prompt built for someone else, such as an overhearer, carries none of it");

            llm.Replies.Enqueue(Asked("The couch is yours. Mind the tank.", "stay"));
            var r = await g.Conversation.Say("Could I crash at yours for a bit?");
            Check(r.Asked == "stay" && r.AskedYes && g.Housing.Host == "walt" && Knows(g, "walt", "sleep at mine"), "his yes in his own words is the game's yes: " + r.AskedLine);

            llm.Replies.Enqueue(Asked("You already are.", "stay"));
            r = await g.Conversation.Say("So I can stay?");
            Check(r.Asked == null && r.Notes.Exists(n => n.Contains("not one of the asks offered")), "an ask that was not offered is ignored");

            llm.Replies.Enqueue(Asked("Where to?", "leaving"));
            r = await g.Conversation.Say("I'm getting out of here. For good.");
            Check(r.Asked == "leaving" && g.Leaving.State.Told.Contains("walt") && Knows(g, "walt", "leaving town"), "being told to his face is remembered for the ending");

            llm.Replies.Enqueue(Asked("No.", "come"));
            r = await g.Conversation.Say("Come with me.");
            Check(r.Asked == "come" && g.Leaving.State.Along == null, "the tag alone never settles a way or a time: " + r.AskedLine);

            llm.Replies.Enqueue(Asked("Fine.", "dance"));
            r = await g.Conversation.Say("Dance with me.");
            Check(r.Asked == null, "a word that is not an ask is ignored");

            // Saying it from the list: the line goes in with what was decided, in brackets.
            llm.Replies.Enqueue(Asked("Right.", null));
            string decided = g.Conversation.Decided("walt", false, "feelings", "");
            await g.Conversation.SayDecided("Would you leave with me?", decided);
            string sent = llm.Calls.Last().Last().Content;
            Check(sent.StartsWith("Would you leave with me?") && sent.Contains("[Tyler has just asked you that, and you have already decided: no.") && sent.Contains("trust them well enough"), "the decision goes in with the line: " + sent);
            llm.Replies.Enqueue(Asked("What?", null));
            await g.Conversation.SayDecided("[Walt says yes] Well?", "");
            sent = llm.Calls.Last().Last().Content;
            Check(sent.StartsWith("(Walt says yes) Well?"), "and the player cannot fake one by typing brackets: " + sent);
        }
    }
}
