using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>Milestone 2: one life. Tyler's week with no graphics and a scripted model.</summary>
    static partial class Tests
    {
        static string DataRoot()
        {
            string root = Path.GetDirectoryName(EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 6));
            return Path.Combine(root, "Assets", "StreamingAssets", "Data");
        }

        /// <summary>The life world.json names, which is Tyler's.</summary>
        static GameSession Tyler(ScriptedLlm llm, string save = null)
        {
            return GameSession.Load(DataRoot(), null, save, llm);
        }

        /// <summary>
        /// Let the week run to a time. With work on, Tyler walks to the diner and works every
        /// shift; otherwise he stays home. Texts and events interrupt and are simply carried on from.
        /// </summary>
        internal static void RunTo(GameSession g, int day, int minute, bool work)
        {
            double target = GameClock.Abs(day, minute);
            int guard = 0;
            while (g.Clock.AbsMinute < target - 0.001 && guard++ < 20000)
            {
                double now = g.Clock.AbsMinute;
                int today = g.Clock.Day, from, to;
                if (work && g.Economy.OnShift)
                {
                    // A night shift belongs to the day it started on.
                    int shiftDay = g.Economy.WorkingDay;
                    g.Economy.ShiftOn(shiftDay, out from, out to);
                    g.Work(target < GameClock.Abs(shiftDay, to) ? GameClock.MinuteOf(target) : to);
                    continue;
                }
                if (work && g.Economy.ShiftOn(today, out from, out to) && now >= GameClock.Abs(today, from) && now < GameClock.Abs(today, to) && g.Economy.Shift(today) == null)
                {
                    g.PlayerPlace = g.Life.Job.Place;
                    if (g.Economy.ClockIn() == null) continue;
                }
                double next = target;
                if (work)
                    for (int d = today; d <= today + 1; d++)
                    {
                        if (!g.Economy.ShiftOn(d, out from, out to)) continue;
                        double start = GameClock.Abs(d, from);
                        if (start > now + 0.001 && start < next) next = start;
                    }
                g.WaitUntil(GameClock.DayOf(next), GameClock.MinuteOf(next), g.Life.Home, false);
            }
        }

        /// <summary>Stand somewhere until a time, whatever arrives in between.</summary>
        static void Go(GameSession g, int day, int minute, string place)
        {
            int guard = 0;
            while (g.Clock.AbsMinute < GameClock.Abs(day, minute) - 0.001 && guard++ < 5000) g.WaitUntil(day, minute, place, false);
        }

        static string Reply(string say, string settled = null)
        {
            return "{\"say\":\"" + say + "\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":null"
                 + (settled == null ? "" : ",\"settled\":{" + settled + "}") + "}";
        }

        static bool Told(GameSession g, string part)
        {
            foreach (var e in g.Story.State.Journal) if (e.Text.Contains(part)) return true;
            return false;
        }

        static bool Knows(GameSession g, string local, string part)
        {
            foreach (var f in g.Residents.States[local].Facts) if (f.Text.Contains(part)) return true;
            return false;
        }

        static string LastFrom(GameSession g, string with)
        {
            var t = g.Phone.Thread(with);
            if (t == null) return "";
            for (int i = t.Messages.Count - 1; i >= 0; i--) if (!t.Messages[i].FromPlayer) return t.Messages[i].Text;
            return "";
        }

        static async Task Life()
        {
            WakingUpAsTyler();
            ThingsInTheFlat();
            await ChoicesAreSettledByTheGame();
            ShiftsAndPay();
            MoneyOwed();
            await Texting();
            await MondayChangesFriday();
            await SaveMidWeek();
            LocalsCarryOn();
            await Fortnight();
        }

        static void WakingUpAsTyler()
        {
            var g = Tyler(new ScriptedLlm());
            Check(g.Life != null && g.Life.Id == "tyler" && g.Player.Name == "Tyler" && g.Player.Age == 19, "world.json's life is loaded and the player is Tyler");
            Check(!g.Residents.Defs.ContainsKey("tyler") && g.Self != null && g.Self.Id == "tyler", "the played local is taken out of the town and kept as the player's own record");
            Check(g.Clock.Day == 1 && Math.Abs(g.Clock.MinuteOfDay - (5 * 60 + 2)) < 0.01 && g.Clock.Weekday == "Mon", "the week starts on Monday at 05:02");
            Check(g.Residents.Defs.ContainsKey("cody") && g.Residents.WhereIs("cody").Place == g.Life.Home, "Cody is a local and he is at home");
            Check(g.Residents.States["elena"].Warmth == 68 && g.Residents.States["elena"].Trust == 55, "Elena starts with her feelings about Tyler, not a stranger's");
            Check(g.Residents.States["deb"].Warmth > g.Residents.States["nadia"].Warmth, "his mother starts warmer than the bartender");
            Check(g.Residents.Defs["rick"].KnowsPlayer.Contains("your fryer"), "what Rick knows about the player is what he knows about Tyler");
            Check(g.Economy.Cents == 8440, "he wakes up with $84.40: " + Money.Format(g.Economy.Cents));
            Check(g.Economy.TotalOwed() > 60000, "and owes a lot more than that: " + Money.Format(g.Economy.TotalOwed()));
            Check(g.Phone.State.Threads.Count == 5 && g.Phone.UnreadTotal() == 7, "five threads with unread messages: " + g.Phone.UnreadTotal());
            Check(g.Phone.Thread("rick").Suggestions.Count == 3, "each thread offers answers in his voice");
            Check(Told(g, "05:02"), "the alarm is the first thing he is told");
            Check(g.PlayerPlace == "flats_tyler_door", "he is at home");

            string prompt = g.Conversation.BuildSystemPrompt("deb");
            Check(prompt.Contains("Tyler") && prompt.Contains("rent") && prompt.Contains("\"yes\""), "Deb's prompt carries the open question about the rent and its answers");
            Check(prompt.Contains("$84.40"), "and what Tyler has in his pocket, so suggested replies fit");
            Check(!g.Residents.Defs["deb"].KnowsPlayer.Contains("Riley"), "nothing she knows is about the placeholder");

            Check(g.Story.InnerVoice("cody") != null && g.Story.InnerVoice("cody") == null, "the inner voice speaks once on first sight of someone");

            var none = GameSession.Load(DataRoot(), null, null, new ScriptedLlm(), GameSession.NoLife);
            Check(none.Life == null && none.Player.Name == "Riley" && none.Residents.Defs.ContainsKey("tyler"), "with no life, the placeholder still plays and Tyler is a local");
        }

        static void ThingsInTheFlat()
        {
            var g = Tyler(new ScriptedLlm());
            var things = g.Story.ThingsAt("flats_tyler_door");
            Check(things.Exists(t => t.Id == "coffee_can") && things.Exists(t => t.Id == "workbook") && !things.Exists(t => t.Id == "ten"), "the flat has his things in it, and not yet Tuesday's ten dollars");
            Check(g.Story.Look("jacket").Contains("brochure"), "looking at the jacket gives his thought about the brochure");
            Check(g.Story.Act("coffee_can", "take") && g.Economy.Cents == 9840, "taking the coffee can money adds $14");
            Check(!g.Story.Act("coffee_can", "take") && g.Economy.Cents == 9840, "only once");
            Check(g.Story.Act("slip", "sign") && Knows(g, "cody", "signed the museum slip"), "signing the slip is something Cody knows");
            Check(!g.Story.ThingsAt("hardware").Exists(t => t.Id == "ten"), "things belong to places");

            g.Economy.Spend(6000, "test");
            var sw = g.Story.ThingsAt("hardware").Find(t => t.Id == "switch");
            Check(sw != null && !g.Story.Act("switch", "buy") && g.Economy.Cents == 3840, "he cannot buy a $46 switch with $38.40");
            Check(g.Economy.Remaining("kessler_switch") == 0, "the switch is not owed for until it goes on the tab");
            Check(g.Story.Act("switch", "tab") && g.Economy.Remaining("kessler_switch") == 4600 && g.Residents.States["jonah"].Trust == 40, "putting it on the tab is a new debt and Jonah thinks a little less of it");
            Check(g.Story.ActionsFor(sw).Count == 0, "and then it cannot also be bought");

            RunTo(g, 2, 8 * 60, false);
            Check(g.Story.ThingsAt("flats_tyler_door").Exists(t => t.Id == "ten"), "on Tuesday morning Deb's ten dollars is on the fridge");
            Check(Knows(g, "deb", "already signed"), "and she saw he had signed the slip");
            long before = g.Economy.Cents;
            Check(g.Story.Act("ten", "back") && g.Economy.Cents == before && g.Story.Is("deb_ten", "returned"), "putting it back costs nothing and she notices");
            Check(!g.Story.Act("ten", "keep"), "he cannot then also keep it");
        }

        static async Task ChoicesAreSettledByTheGame()
        {
            var llm = new ScriptedLlm();
            var g = Tyler(llm);
            g.WaitUntil(1, 6 * 60, "diner", false);
            Check(g.Story.OpenChoices("rick").Count == 1 && g.Story.OpenChoices("rick")[0].Id == "thursday", "Rick has one open question: Thursday");
            int trust = g.Residents.States["rick"].Trust;

            llm.Replies.Enqueue(Reply("Thursday. Yes or no.", "\"thursday\":\"maybe\",\"rent\":\"yes\""));
            var r = await g.Conversation.Begin("rick");
            Check(r.Settled.Count == 0 && g.Story.Flag("thursday") == null && g.Story.Flag("rent") == null, "an answer that is not on the list, or is someone else's question, changes nothing");

            llm.Replies.Enqueue(Reply("Good.", "\"thursday\":\"yes\""));
            r = await g.Conversation.Say("yeah, I can stay");
            Check(r.Settled.Count == 1 && g.Story.Is("thursday", "yes"), "the model says it is settled and the game accepts a listed answer");
            Check(g.Residents.States["rick"].Trust > trust && Knows(g, "rick", "said yes to staying"), "Rick's trust moves and he remembers it");
            int from, to;
            Check(g.Economy.ShiftOn(4, out from, out to) && to == 16 * 60, "Thursday's shift now runs until four");
            Check(g.Story.OpenChoices("rick").Count == 0, "and the question is closed");

            llm.Replies.Enqueue(Reply("I said good.", "\"thursday\":\"no\""));
            r = await g.Conversation.Say("actually no");
            Check(g.Story.Is("thursday", "yes"), "a settled question cannot be settled again");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");

            // Nothing said by the deadline: the default happens by itself.
            var h = Tyler(new ScriptedLlm());
            RunTo(h, 3, 15 * 60, true);
            Check(h.Story.Is("thursday", "silence") && Knows(h, "rick", "got neither"), "saying nothing to Rick by Wednesday is its own answer");
            Check(h.Story.Is("cody_money", "dodged"), "and so is never answering Cody");
        }

        static void ShiftsAndPay()
        {
            var g = Tyler(new ScriptedLlm());
            Check(g.Economy.CannotClockIn() != null, "he cannot clock in from home");
            g.WaitUntil(1, 5 * 60 + 58, "diner", false);
            Check(g.Economy.ClockIn() == null && g.Economy.OnShift, "at the diner at two minutes to six he clocks in");
            var w = g.Work(14 * 60);
            Check(w.Reason == "event" && w.Entry.Text.Contains("Thursday") && g.Clock.MinuteOfDay < 6 * 60 + 2, "the shift is interrupted by Rick's question at six: " + (w.Entry == null ? w.Reason : w.Entry.Text));
            int scenes = 1, guard = 0;
            while (g.Economy.OnShift && guard++ < 50)
            {
                w = g.Work(14 * 60);
                if (w.Reason == "event") scenes++;
            }
            Check(scenes >= 5, "a Monday shift is a handful of scenes with time skipping between them: " + scenes);
            Check(Told(g, "Mum and Dani") && Told(g, "Walt Marsh") && Told(g, "Sam is in"), "he sees his mother, Walt and Sam from the kitchen");
            Check(g.Economy.Shift(1).Status == "worked" && g.Economy.State.UnpaidMinutes == 480, "eight hours worked: " + g.Economy.State.UnpaidMinutes);
            Check(g.Story.ThingsAt("diner").Exists(t => t.Id == "staff_meal"), "and the staff meal is there at two");
            Check(g.Story.Act("staff_meal", "carry") && g.Residents.States["cody"].Warmth == 88, "carrying it home is for Cody");

            // Tuesday: twenty-five minutes late. Wednesday: never turns up.
            int trust = g.Residents.States["rick"].Trust;
            Go(g, 2, 6 * 60 + 25, "diner");
            Check(g.Economy.ClockIn() == null && g.Residents.States["rick"].Trust == trust - 2 && Knows(g, "rick", "25 minutes late"), "being late is noticed");
            g.Work(11 * 60);
            while (g.Clock.MinuteOfDay < 11 * 60 - 0.01) g.Work(11 * 60);
            trust = g.Residents.States["rick"].Trust;
            Check(g.Economy.ClockOut() == null && g.Economy.Shift(2).Status == "left_early" && g.Residents.States["rick"].Trust == trust - 4, "so is walking off at eleven");
            RunTo(g, 3, 14 * 60 + 5, false);
            Check(g.Economy.Shift(3).Status == "missed" && g.Story.Is("shift.3", "missed") && Knows(g, "rick", "did not show"), "a shift can be missed, and Rick remembers");
            Check(g.Residents.States["rick"].Mood == "irritated", "and is not pleased");

            RunTo(g, 5, 14 * 60 + 5, true);
            // Mon 8h, Tue 06:25 to 11:00, Wed none, Thu 8h, Fri 8h.
            long expected = (long)Math.Round((480 + 275 + 480 + 480) / 60.0 * 8.0 * 100);
            Check(g.Story.Flag("payday.5") == Money.Format(expected), "Friday's pay is for the hours actually worked: " + g.Story.Flag("payday.5"));
            Check(Told(g, "Payday"), "and he is told");

            var full = Tyler(new ScriptedLlm());
            RunTo(full, 5, 14 * 60 + 5, true);
            Check(full.Economy.Cents == 8440 + 32000, "a full week pays $320 on Friday at two: " + Money.Format(full.Economy.Cents));
            int f2, t2;
            Check(!full.Economy.ShiftOn(6, out f2, out t2) && full.Economy.ShiftOn(7, out f2, out t2), "Saturday is free and Sunday is a shift");
        }

        static void MoneyOwed()
        {
            var g = Tyler(new ScriptedLlm());
            Check(g.Economy.Pay("cody_trip", 2500, false) != null && g.Economy.Cents == 8440, "Cody's money has to be handed to Cody");
            Check(g.Economy.Pay("cody_trip", 1000, true) == null && g.Economy.Remaining("cody_trip") == 1500 && Knows(g, "cody", "still to come"), "part of it can be paid");
            int trust = g.Residents.States["cody"].Trust;
            Check(g.Economy.Pay("cody_trip", 5000, true) == null && g.Economy.Cents == 8440 - 2500 && g.Story.Is("paid.cody_trip", "yes"), "paying never takes more than is owed");
            Check(g.Residents.States["cody"].Trust == trust + 5, "and Cody's trust goes up");
            Check(g.Economy.Pay("deb_rent", 40000, true) != null, "he cannot pay $400 he does not have");
            RunTo(g, 3, 9 * 60, false);
            Check(g.Story.Flag("missed.cody_trip") == null, "a paid debt does not come due");

            // Promise it on Monday, do not have it on Wednesday.
            var h = Tyler(new ScriptedLlm());
            string rejected;
            Check(h.Story.Settle("cody_money", "promise", "cody", out rejected) != null, "promising Cody is an answer the game accepts");
            int warmth = h.Residents.States["cody"].Warmth; trust = h.Residents.States["cody"].Trust;
            RunTo(h, 3, 8 * 60 + 5, false);
            Check(h.Story.Is("missed.cody_trip", "yes") && h.Residents.States["cody"].Trust == trust - 25 && h.Residents.States["cody"].Warmth == warmth - 10, "a broken promise to Cody is the worst moment of the week");
            Check(Told(h, "Cody's railway museum trip was due"), "and he is told it came due");

            // No promise: it still hurts, but less.
            var k = Tyler(new ScriptedLlm());
            RunTo(k, 3, 7 * 60 + 50, false);
            trust = k.Residents.States["cody"].Trust;
            RunTo(k, 3, 8 * 60 + 5, false);
            Check(k.Residents.States["cody"].Trust == trust - 3 - 8, "with no promise made, letting him go without costs less: " + (k.Residents.States["cody"].Trust - trust));

            // Late, then paid.
            Check(h.Economy.Pay("cody_trip", 2500, true) == null && h.Story.Is("paid.cody_trip", "late"), "paying late is still paying");
        }

        static async Task Texting()
        {
            var llm = new ScriptedLlm();
            var g = Tyler(llm);
            Check(g.Phone.CanText("deb") && g.Phone.CanText("marcus") && !g.Phone.CanText("nadia"), "he has numbers for the people in his life, not the whole town");
            Check(g.Phone.Unread("cody") == 3, "three from Cody");
            g.Phone.MarkRead("cody");
            Check(g.Phone.Unread("cody") == 0 && g.Phone.UnreadTotal() == 4, "reading a thread clears it");

            llm.Replies.Enqueue("{\"say\":\"thank you baby. friday\",\"replies\":[\"ok\",\"go to sleep mum\",\"its fine\"],\"settled\":{\"rent\":\"yes\"}}");
            var r = await g.SendText("deb", "yeah. friday");
            Check(r != null && !r.Failed && g.Story.Is("rent", "yes"), "a text can settle a question: the rent is promised for Friday");
            var thread = g.Phone.Thread("deb");
            Check(thread.Messages[thread.Messages.Count - 1].FromPlayer && g.Phone.State.Pending.Count == 1, "his message is on the thread and her answer is on its way");
            string sent = llm.Calls[llm.Calls.Count - 1][0].Content;
            Check(sent.Contains("text") && sent.Contains("Birchwood"), "her prompt knows she is being texted at work");
            double due = g.Phone.State.Pending[0].DeliverAbs - g.Clock.AbsMinute;
            Check(due >= 18 && due <= 45, "she is on shift, so it takes a while: " + due);
            var w = g.WaitUntil(1, 7 * 60, "flats_tyler_door", false);
            while (w.Reason != "text" && g.Clock.MinuteOfDay < 7 * 60 - 0.01) w = g.WaitUntil(1, 7 * 60, "flats_tyler_door", false);
            Check(w.Reason == "text" && LastFrom(g, "deb") == "thank you baby. friday" && g.Phone.Unread("deb") == 1, "her answer arrives and stops the wait");
            Check(thread.Suggestions.Count == 3 && thread.Suggestions[1] == "go to sleep mum", "with new suggested answers");
            Check(g.Economy.DueAbs(g.Economy.DueDef("deb_rent")) == GameClock.Abs(5, 21 * 60), "and the rent is now wanted on Friday night, not next week");

            // A dead connection: the message is kept, nothing comes back.
            var sentBefore = g.Phone.Thread("rick").Messages.Count;
            r = await g.SendText("rick", "cant thursday");
            Check(r.Failed && g.Phone.Thread("rick").Messages.Count == sentBefore + 1 && g.Phone.State.Pending.Count == 0, "a failed call leaves the text sent and unanswered");

            // Scheduled texts arrive whatever he does.
            RunTo(g, 1, 16 * 60 + 1, true);
            Check(LastFrom(g, "rick").Contains("rota") && Told(g, "Rick: "), "at four Rick's rota arrives");

            // The day's texts become memory, not transcripts.
            llm.Replies.Enqueue("{\"summary\":\"Tyler texted about Thursday.\",\"facts\":[]}");
            llm.Replies.Enqueue("{\"summary\":\"Tyler said he can do the rent on Friday.\",\"facts\":[\"Tyler texted that the rent is fine for Friday.\"]}");
            await g.RememberTexts();
            Check(Knows(g, "deb", "rent is fine for Friday") && g.Phone.Thread("deb").Remembered == g.Phone.Thread("deb").Messages.Count, "the thread with Deb is folded into what she remembers");
        }

        static async Task MondayChangesFriday()
        {
            // Monday: yes to Rick, yes to Deb, a promise to Cody.
            var yes = Tyler(new ScriptedLlm());
            string rejected;
            yes.Story.Settle("thursday", "yes", "rick", out rejected);
            yes.Story.Settle("rent", "yes", "deb", out rejected);
            yes.Story.Settle("cody_money", "promise", "cody", out rejected);
            // Monday: no to Rick, no to Deb, the truth to Cody.
            var no = Tyler(new ScriptedLlm());
            no.Story.Settle("thursday", "no", "rick", out rejected);
            no.Story.Settle("rent", "no", "deb", out rejected);
            no.Story.Settle("cody_money", "truth", "cody", out rejected);

            foreach (var g in new[] { yes, no })
            {
                RunTo(g, 3, 7 * 60 + 30, true);
                g.Economy.Pay("cody_trip", 2500, true);
                RunTo(g, 5, 23 * 60 + 30, true);
            }

            Check(yes.Story.Is("practice", "missed") && no.Story.Is("practice", "missed"), "nobody went to the practice test in this run");
            Check(yes.Economy.Shift(4).OutMinute == 16 * 60 && no.Economy.Shift(4).OutMinute == 14 * 60, "yes to Rick on Monday means working until four on Thursday");
            Check(yes.Economy.Cents == no.Economy.Cents + 1600, "and two more hours in Friday's pay");
            Check(LastFrom(yes, "rick").Contains("thursday back") && LastFrom(no, "rick").Contains("rota stands"), "on Friday Rick gives the hours back to the one who said yes");
            int f, t;
            Check(yes.Economy.ShiftOn(11, out f, out t) && !no.Economy.ShiftOn(11, out f, out t), "so next Thursday is a shift for one and gone for the other");
            Check(yes.Residents.States["rick"].Trust > no.Residents.States["rick"].Trust, "and Rick trusts them differently");

            Check(yes.Story.Is("missed.deb_rent", "yes") && no.Story.Flag("missed.deb_rent") == null, "promising Deb the rent on Monday makes it due on Friday night");
            Check(LastFrom(yes, "deb").Contains("still ok for the rent") && !LastFrom(no, "deb").Contains("still ok"), "and she asks on Friday afternoon");
            Check(yes.Residents.States["deb"].Trust < no.Residents.States["deb"].Trust, "a promise not kept costs more than an honest no");
            Check(yes.Residents.States["cody"].Trust > no.Residents.States["cody"].Trust - 5, "a kept promise to Cody is worth as much as the truth");
            Check(yes.Story.Is("missed.dale_debt", "yes") && Told(yes, "Dale"), "Dale's 180 came due on payday for both");

            // Being there on Thursday at three.
            var there = Tyler(new ScriptedLlm());
            RunTo(there, 4, 14 * 60 + 30, true);
            there.WaitUntil(4, 15 * 60 + 5, "library_table", false);
            Check(there.Story.Is("practice", "taken") && Knows(there, "elena", "sat the practice test") && Knows(there, "cody", "timer"), "being at the back table at three on Thursday is the practice test, and Cody sees");

            // Telling Elena you know: the only thing that changes her answer.
            var llm = new ScriptedLlm();
            var e = Tyler(llm);
            RunTo(e, 4, 14 * 60 + 30, true);
            llm.Replies.Enqueue(Reply("Who told you that.", "\"elena_job\":\"go\""));
            await e.Conversation.Begin("elena");
            llm.Replies.Enqueue(Sum);
            await e.Conversation.End("goodbye");
            RunTo(e, 4, 17 * 60, false);
            RunTo(there, 4, 17 * 60, false);
            Check(e.Story.Is("elena_job", "go") && Knows(e, "elena", "wrote back yes"), "told, Elena says yes to the interview");
            Check(there.Story.Is("elena_job", "declined") && Knows(there, "elena", "declining"), "untold, at five to five she declines by default");
        }

        static async Task SaveMidWeek()
        {
            string path = Path.Combine(Path.GetTempPath(), "nf-life-" + Guid.NewGuid().ToString("N") + ".json");
            var llm = new ScriptedLlm();
            var g = Tyler(llm, path);
            string rejected;
            g.Story.Act("coffee_can", "take");
            g.Story.Settle("thursday", "yes", "rick", out rejected);
            llm.Replies.Enqueue("{\"say\":\"ok baby\",\"settled\":{\"rent\":\"yes\"}}");
            await g.SendText("deb", "yeah. friday");
            RunTo(g, 2, 13 * 60, true);
            g.Economy.Pay("cody_trip", 1000, true);
            g.Story.Settle("clinic", "ride", "walt", out rejected);
            llm.Replies.Enqueue("{\"say\":\"its 25. i told you\"}");
            await g.SendText("cody", "how much is it again");   // Cody is at school, so this is still on its way.
            Check(g.Economy.OnShift && g.Phone.State.Pending.Count == 1, "saving in the middle of Tuesday's shift, with a text on its way");
            g.Save();

            var h = Tyler(new ScriptedLlm(), path);
            Check(h.TryLoadSave(), "the mid-week save loads");
            Check(h.Clock.Day == 2 && Math.Abs(h.Clock.MinuteOfDay - g.Clock.MinuteOfDay) < 0.001, "same minute of Tuesday");
            Check(h.Economy.Cents == g.Economy.Cents && h.Economy.State.Ledger.Count == g.Economy.State.Ledger.Count, "same money and ledger");
            Check(h.Economy.Remaining("cody_trip") == 1500 && h.Economy.OnShift && h.Economy.State.UnpaidMinutes == g.Economy.State.UnpaidMinutes, "same debts, still on shift, same hours banked");
            Check(h.Story.State.Flags.Count == g.Story.State.Flags.Count && h.Story.Is("thursday", "yes") && h.Story.Is("rent", "yes") && h.Story.Is("can", "taken"), "every choice is remembered");
            Check(h.Story.State.Fired.Count == g.Story.State.Fired.Count && h.Story.State.Journal.Count == g.Story.State.Journal.Count, "nothing on the calendar will happen twice");
            Check(h.Phone.State.Threads.Count == g.Phone.State.Threads.Count && h.Phone.Thread("deb").Messages.Count == g.Phone.Thread("deb").Messages.Count && h.Phone.State.Pending.Count == 1, "same threads, and the text on its way is still on its way");
            Check(h.Residents.States["rick"].Trust == g.Residents.States["rick"].Trust && h.Residents.States["walt"].Appointments.Count == g.Residents.States["walt"].Appointments.Count, "same feelings and the same appointments");
            Check(h.Residents.States["rick"].Lately.Count == g.Residents.States["rick"].Lately.Count, "and the same news of the locals' own lives");

            // Both carry on to Friday night. Nothing was lost if they end up in the same place.
            foreach (var s in new[] { g, h }) RunTo(s, 5, 23 * 60 + 30, true);
            Check(h.Economy.Cents == g.Economy.Cents && h.Economy.Cents == 8440 + 1400 - 1000 + 33600, "the loaded week pays out the same on Friday: " + Money.Format(h.Economy.Cents));
            Check(h.Phone.Thread("cody").Messages.Exists(m => m.Text == "its 25. i told you") && g.Phone.Thread("cody").Messages.Count == h.Phone.Thread("cody").Messages.Count, "Cody's answer arrived in both");
            Check(h.Story.State.Fired.Count == g.Story.State.Fired.Count && h.Story.State.Flags.Count == g.Story.State.Flags.Count, "and the same things happened");
            Check(h.Residents.States["deb"].Trust == g.Residents.States["deb"].Trust && h.Residents.States["walt"].Trust == g.Residents.States["walt"].Trust, "to the same people");

            // A save from the placeholder life is not Tyler's.
            var other = GameSession.Load(DataRoot(), null, path, new ScriptedLlm(), GameSession.NoLife);
            Check(!other.TryLoadSave(), "a save from one life does not load into another");
            File.Delete(path);
        }

        static void LocalsCarryOn()
        {
            var g = Tyler(new ScriptedLlm());
            RunTo(g, 3, 12 * 60, true);
            var rick = g.Residents.States["rick"].Lately;
            Check(rick.Exists(l => l.Contains("Glen")), "Rick's own story moved on without the player: Glen rang");
            Check(!rick.Exists(l => l.Contains("rota")), "but beats the player's calendar plays are not also told as news");
            Check(g.Residents.States["elena"].Lately.Exists(l => l.Contains("bad night")), "Elena's bad night happened");
            Check(g.Residents.WhereIs("elena", GameClock.Abs(3, 8 * 60)).Place == "flats_elena_door", "so on Wednesday morning she is not on her bench");
            Check(g.Residents.WhereIs("elena", GameClock.Abs(2, 8 * 60)).Place == "bench", "as she was on Tuesday");
            Check(g.Story.Is("socket_set", "sold") && Knows(g, "walt", "ninety dollars"), "Walt sold the socket set because nobody stopped him");
            string prompt = g.Conversation.BuildSystemPrompt("rick");
            Check(prompt.Contains("Glen"), "what has happened lately reaches Rick's prompt");
        }
    }
}
