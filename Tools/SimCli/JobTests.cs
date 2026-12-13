using System;
using System.IO;
using System.Linq;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>
    /// Other work: three jobs that each belong to a person and have to be asked for. Who says
    /// yes, whose word helps, cash by the day, a yard with no rota, and nights. No model, no graphics.
    /// </summary>
    static partial class Tests
    {
        /// <summary>Only these checks: dotnet run -- test jobs</summary>
        internal static int RunOtherJobs()
        {
            OtherJobs();
            Console.WriteLine(passed + " checks passed, " + failed + " failed.");
            return failed == 0 ? 0 : 1;
        }

        static void OtherJobs()
        {
            AskingDale();
            TheYard();
            Nights();
        }

        static void Feel(GameSession g, string local, int warmth, int trust)
        {
            g.Residents.States[local].Warmth = warmth;
            g.Residents.States[local].Trust = trust;
        }

        static void AskingDale()
        {
            var g = Out();
            Check(g.Employment.Offers().Select(o => o.Id).SequenceEqual(new[] { "garage", "salvage", "freight" }), "three other jobs, each one a person to ask");
            Check(g.Employment.AskFor("salvage").Why == "employed", "nobody is asked while he still has the Lamplight");
            Check(g.Employment.Quit() == null && g.Story.Is("job", "quit"), "so he hangs up the apron");

            Feel(g, "dale", 58, 22);
            var early = g.Employment.AskFor("garage");
            Check(!early.Yes && early.Why == "not_yet" && early.Line.Contains("Square up the 180 first"), "Dale will not talk wages while the 180 is owed: " + early.Line);
            g.Economy.Add(20000, "test");
            Check(g.Economy.Pay("dale_debt", 18000, true) == null && g.Story.Flag("paid.dale_debt") != null, "the 180 is paid");

            Feel(g, "dale", 58, 26);
            var no = g.Employment.AskFor("garage");
            Check(!no.Yes && no.Why == "feelings" && no.Line.Contains("It adds up to no"), "he likes Tyler and does not trust him enough yet: " + no.Line);
            g.Employment.AskFor("garage");
            Check(g.Residents.States["dale"].Facts.Count(f => f.Text.Contains("talked my way round to no")) == 1, "Dale remembers being asked, once for the day");
            Check(g.Employment.Employed == false && g.Life.Job.Place == "diner", "a no changes nothing");

            Check(g.Employment.AskWord("garage", "hana").Why == "not_theirs", "Hana has no say with Dale");
            Feel(g, "marcus", 66, 40);
            Check(g.Employment.AskWord("garage", "marcus").Why == "trust", "Marcus will not put his name to it unless he trusts Tyler");
            Feel(g, "marcus", 66, 50);
            var word = g.Employment.AskWord("garage", "marcus");
            Check(word.Yes && word.Line.Contains("across Depot Road") && Knows(g, "marcus", "I told Dale to give Tyler his Saturdays"), "at 50 he will: " + word.Line);
            Check(g.Employment.AskWord("garage", "rick").Why == "already" && g.Employment.WordFor("garage") == "marcus", "one word per job");

            var yes = g.Employment.AskFor("garage");
            Check(yes.Yes && yes.Line.Contains("fifty dollars cash") && yes.Line.EndsWith("Marcus put a word in."), "with Marcus's word, Dale says yes: " + yes.Line);
            Check(g.Life.Job.Place == "dales_garage" && g.Life.Job.Boss == "dale" && g.Employment.Held.Id == "garage" && g.Employment.Employed, "the life's job is now the garage");
            Check(g.Story.Is("works_at", "garage") && g.Story.Is("job", "quit"), "the story knows where he works, and still knows how the Lamplight ended");
            Check(Knows(g, "dale", "took Tyler on for Saturdays") && Knows(g, "cody", "Saturday was the day that had him in it"), "Dale remembers, and Cody knows what it costs him");
            Check(!g.Employment.ShiftMeal(true), "nobody feeds him at Dale's");
            int from, to;
            Check(!g.Economy.ShiftOn(2, out from, out to) && g.Economy.ShiftOn(6, out from, out to) && from == 8 * 60 && to == 16 * 60, "the only shift is Saturday, eight to four");

            // The first Saturday, worked.
            RunTo(g, 6, 7 * 60 + 55, false);
            long cents = g.Economy.Cents;
            Check(!Told(g, "Payday"), "Friday came and went with no payday: this is not that kind of job");
            RunTo(g, 6, 17 * 60, true);
            Check(g.Economy.Cents == cents + 5000 && Told(g, "Dale counts $50.00 out of the till"), "eight hours at Dale's is fifty dollars, in cash, at four");
            Check(g.Economy.State.UnpaidMinutes == 0 && g.Story.Is("shift.6", "worked"), "and nothing is owed on any payday");
            Check(g.Residents.States["dale"].Trust == 28, "turning up is what Dale trusts: 26 to " + g.Residents.States["dale"].Trust);

            // The second and third, missed.
            int marcus = g.Residents.States["marcus"].Trust;
            RunTo(g, 13, 17 * 60, false);
            Check(g.Story.Is("job.garage", "warned") && LastFrom(g, "dale").Contains("missed you saturday bud"), "one Saturday with no call and Dale says so, gently");
            RunTo(g, 20, 17 * 60, false);
            Check(!g.Employment.Employed && g.Story.Is("job.garage", "lost") && Told(g, "The bay door at Dale's is all the way down"), "a second and he stops expecting Tyler");
            Check(g.Residents.States["marcus"].Trust == marcus - 8 && Knows(g, "marcus", "Tyler stopped turning up"), "it was Marcus's word, and it costs him");
            Check(g.Story.Is("job", "quit"), "none of it touches the Lamplight's own story");

            // Back to the Lamplight.
            Feel(g, "rick", 62, 58);
            var back = g.Employment.AskFor("own");
            int day = g.Clock.Day;
            Check(back.Yes && g.Life.Job.Place == "diner" && g.Employment.Held == null && g.Story.Is("job", "back") && g.Story.Flag("works_at") == null, "Rick takes him back at the fryer, once: " + back.Line);
            Check(!g.Economy.ShiftOn(day, out from, out to) && g.Economy.ShiftOn(day + 1, out from, out to) && from == 6 * 60, "six tomorrow");
            Check(g.Employment.ShiftMeal(true), "and the staff meal comes with it");
        }

        static void TheYard()
        {
            var g = Out();
            RunTo(g, 1, 10 * 60, true);
            Check(g.Employment.Quit() == null && g.Economy.State.UnpaidMinutes == 240, "four hours on the fryer, then he walks out");
            Feel(g, "gene", 45, 22);
            Check(g.Employment.AskFor("salvage").Why == "feelings", "Gene does not know him well enough");
            Feel(g, "wes", 50, 30);
            Check(g.Employment.AskWord("salvage", "wes").Why == "trust", "and Wes has too few words with Gene to spend one on a maybe");
            Feel(g, "wes", 50, 36);
            Check(g.Employment.AskWord("salvage", "wes").Yes, "once Wes trusts him, he will say that Tyler works");
            long cents = g.Economy.Cents;
            var yes = g.Employment.AskFor("salvage");
            Check(yes.Yes && yes.Line.Contains("He does not say what it pays") && g.Life.Job.Place == "salvage_gate", "Gene says nine o'clock, if he wants it: " + yes.Line);
            Check(g.Economy.Cents == cents + 3200 && Told(g, "The last of what the Lamplight Diner owed you: $32.00") && g.Economy.State.UnpaidMinutes == 0, "the Lamplight's four hours are paid out at the Lamplight's rate");
            Check(Knows(g, "wes", "not really enough work for one"), "Wes knows what he has shared");

            // A day he does not go down.
            int trust = g.Residents.States["gene"].Trust;
            RunTo(g, 2, 20 * 60, false);
            Check(g.Economy.Shift(2) == null && g.Story.Flag("shift.2") == null && !Told(g, "You missed your shift at the gate"), "with no rota, a day not worked is not a missed shift");
            Check(g.Residents.States["gene"].Trust == trust && g.Story.Flag("job.salvage") == null, "and Gene holds nothing against him");

            // A day he turns up late and stays to the end.
            Go(g, 3, 10 * 60 + 45, "salvage_gate");
            Check(g.Economy.ClockIn() == null && g.Story.Flag("late.3") == null && g.Residents.States["gene"].Trust == trust, "he starts at a quarter to eleven and nobody calls it late");
            long full = g.Employment.DayPay();
            Check(full == 4200, "at 45 warmth Gene feels like forty-two dollars for a full day: " + Money.Format(full));
            cents = g.Economy.Cents;
            g.Work(16 * 60);
            RunTo(g, 3, 16 * 60 + 5, false);
            Check(g.Economy.Cents == cents + 3200 && Told(g, "Gene takes a roll out of his shirt pocket and counts off $32.00"), "five and a quarter hours of seven is thirty-two, in cash: " + Money.Format(g.Economy.Cents - cents));

            Check(g.Residents.States["gene"].Trust == trust + 1, "a day worked is a little more of Gene's trust");
            Go(g, 4, 14 * 60, "salvage_gate");
            g.Economy.ClockIn();
            g.Work(16 * 60);
            RunTo(g, 4, 16 * 60 + 5, false);
            Check(g.Residents.States["gene"].Trust == trust + 1 && Told(g, "counts off $12.00"), "two hours at the end of the day is twelve dollars and proves nothing");

            // What Gene feels like.
            Feel(g, "gene", 80, 40);
            Check(g.Employment.DayPay() == 5400, "the same day is worth fifty-four once Gene likes him: " + Money.Format(g.Employment.DayPay()));
            Feel(g, "gene", 10, 40);
            Check(g.Employment.DayPay() == 3100, "and thirty-one when he does not");

            // A fortnight of not going.
            RunTo(g, 17, 12 * 60, false);
            Check(g.Employment.Employed && !Told(g, "Payday") && g.Story.Flag("job.salvage") == null, "he can stay away two weeks: no payday, no warning, and the gate is still open");
            Check(g.Employment.Quit() == null && g.Story.Is("job.salvage", "quit") && Told(g, "writes a weight on a ticket"), "and he can say he is done");
        }

        static void Nights()
        {
            string path = Path.Combine(Path.GetTempPath(), "nf-nights-" + Guid.NewGuid().ToString("N") + ".json");
            var g = Out(path);
            g.Employment.Quit();
            Feel(g, "ken", 50, 30);
            Check(g.Employment.AskFor("freight").Why == "feelings" && Knows(g, "ken", "I told him the agency decides"), "Ken likes him and will not ask the agency for him yet");
            Feel(g, "hana", 46, 24);
            var hanaNo = g.Employment.AskWord("freight", "hana");
            Check(hanaNo.Why == "trust" && hanaNo.Line.Contains("I am not adding one"), "Hana wants that floor herself: " + hanaNo.Line);
            Feel(g, "hana", 55, 45);
            Check(g.Employment.AskWord("freight", "hana").Yes && Knows(g, "hana", "against my interest"), "if she trusts him she says it anyway, against her own interest");
            int cody = g.Residents.States["cody"].Warmth;
            var yes = g.Employment.AskFor("freight");
            Check(yes.Yes && yes.Line.EndsWith("Hana put a word in.") && g.Life.Job.Place == "breakroom", "Ken asks the agency for him by name: " + yes.Line);
            Check(g.Residents.States["hana"].Trust == 42 && g.Residents.States["cody"].Warmth == cody - 2 && Knows(g, "cody", "asleep when I go to school") && Knows(g, "elena", "asleep while the library is open"), "Hana, Cody and Elena each feel it");

            int from, to;
            Check(!g.Economy.ShiftOn(1, out from, out to) && g.Economy.ShiftOn(2, out from, out to) && from == 22 * 60 && to == 30 * 60, "the first night is tomorrow's: ten at night to six the next morning");
            Check(!g.Economy.ShiftOn(5, out from, out to) && !g.Economy.ShiftOn(6, out from, out to) && g.Economy.ShiftOn(7, out from, out to), "no Friday or Saturday night; Sunday night is on");

            // The first night.
            Go(g, 2, 20 * 60, "breakroom");
            Check(g.Economy.CannotClockIn() == "Your shift is not until 22:00.", "too early is too early");
            Go(g, 2, 22 * 60, "breakroom");
            Check(g.Economy.ClockIn() == null && g.Economy.OnShift, "he clocks in at ten");
            g.Work(3 * 60);
            Check(g.Clock.Day == 3 && (int)g.Clock.MinuteOfDay == 180 && g.Economy.OnShift && g.Economy.WorkingDay == 2, "at three in the morning he is still on Tuesday's shift");
            g.PlayerX = 1; g.PlayerZ = 2; g.HasPlayerPosition = true;
            g.Save();
            var r = Out(path);
            Check(r.TryLoadSave() && r.Life.Job.Place == "breakroom" && r.Employment.Held.Id == "freight" && r.Economy.OnShift && r.Economy.WorkingDay == 2, "saved and loaded in the middle of the night, he is still on the floor");
            File.Delete(path);
            g.Work(6 * 60);
            RunTo(g, 3, 6 * 60 + 10, false);
            Check(!g.Economy.OnShift && g.Story.Is("shift.2", "worked") && g.Economy.State.UnpaidMinutes == 480, "the shift ends at six with eight hours on the sheet");

            // The day is what gets slept through.
            g.SleepUntilMorning();
            Check(g.Clock.Day == 3 && (int)g.Clock.MinuteOfDay == 15 * 60, "going to bed off a night shift, he wakes at three in the afternoon: " + g.Clock.Label);
            Check(g.Residents.WhereIs("cody").Place == "library" && g.Residents.WhereIs("elena").Place == "library_table", "Cody's morning and Elena's lunch on the bench have already happened without him");

            // The second night, arriving after midnight.
            Go(g, 4, 0 * 60 + 40, "breakroom");
            int trust = g.Residents.States["ken"].Trust;
            Check(g.Economy.ClockIn() == null && g.Economy.WorkingDay == 3 && g.Story.Is("late.3", "160") && g.Residents.States["ken"].Trust < trust, "twenty to one is still Wednesday's shift, and it is two hours forty late");
            g.Work(6 * 60);
            RunTo(g, 4, 6 * 60 + 10, false);
            Check(g.Story.Is("shift.3", "late") && g.Economy.State.UnpaidMinutes == 480 + 320, "he is paid from when he got there");

            // No sleep, no shift.
            Go(g, 4, 22 * 60, "breakroom");
            string awake = g.Economy.CannotClockIn();
            Check(awake != null && awake.Contains("Ken looks at your hands") && g.Economy.ClockIn() != null, "he has not been to bed since, and Ken will not have him on the floor: " + awake);
            g.SleepUntilMorning();
            Check(g.Clock.Day == 5 && (int)g.Clock.MinuteOfDay == 5 * 60 + 2, "a night in bed is an ordinary night: " + g.Clock.Label);
            RunTo(g, 5, 6 * 60 + 10, false);
            Check(g.Story.Is("shift.4", "missed") && g.Story.Is("job.freight", "warned") && LastFrom(g, "ken").Contains("The agency counts these"), "the missed night is counted, and Ken says so");

            // Friday pays what the two nights came to.
            long cents = g.Economy.Cents;
            RunTo(g, 5, 14 * 60 + 5, false);
            Check(g.Economy.Cents == cents + 12333 && Told(g, "Payday. $123.33 for 13.3 hours."), "thirteen hours twenty at 9.25: better by the hour than the Lamplight, and less by the week: " + Money.Format(g.Economy.Cents - cents));

            // The second no-show is the last, and it was Hana's word.
            int hana = g.Residents.States["hana"].Trust;
            RunTo(g, 8, 6 * 60 + 10, false);
            Check(!g.Employment.Employed && g.Story.Is("job.freight", "lost") && Told(g, "Your assignment at Tri-County Freight has ended"), "Sunday night missed, and the agency ends it");
            Check(g.Residents.States["hana"].Trust == hana - 8 && Knows(g, "hana", "the agency took him off the sheet"), "Hana recommended him, and she counts it");
            Check(Knows(g, "ken", "The agency took Tyler off my sheet on day 8"), "Ken remembers the morning it ended");
            Check(g.Employment.AskFor("freight").Why == "trust", "asking for the same job again is asking for it back, and Ken's trust is gone");
            Check(g.Employment.AskFor("salvage").Why != "employed", "but he is free to ask somebody else");
        }
    }
}
