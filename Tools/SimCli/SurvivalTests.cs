using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>
    /// The two ways the game ends, and what leads to them: leaving town, losing the home, whose
    /// floor, hunger, cold, the hospital. All of it with no model and no graphics.
    /// </summary>
    static partial class Tests
    {
        /// <summary>Tyler, with the town's chances fixed so the same things happen every run.</summary>
        static GameSession Out(string save = null, int seed = 7)
        {
            var g = Tyler(new ScriptedLlm(), save);
            g.Town.Reseed(seed);
            return g;
        }

        static bool EndSays(GameSession g, string part)
        {
            return g.Ending != null && g.Ending.Lines.Exists(l => l.Contains(part));
        }

        /// <summary>Someone as close to Tyler as a person gets, whatever the week has done so far.</summary>
        static void Close(GameSession g, string local)
        {
            g.Residents.States[local].Warmth = 84;
            g.Residents.States[local].Trust = 78;
        }

        static void Nights(GameSession g, int nights)
        {
            for (int i = 0; i < nights && g.Ending == null; i++) g.SleepUntilMorning();
        }

        /// <summary>Tyler never pays the rent and never works, up to just after the locks are changed.</summary>
        static GameSession Evicted(string save = null)
        {
            var g = Out(save);
            RunTo(g, 20, 10 * 60 + 5, true);
            return g;
        }

        static void Survival()
        {
            LeavingByBus();
            LeavingOnFoot();
            AskingSomeoneAlong();
            TheFreight();
            OtherWaysOut();
            RentNoticeAndLockout();
            WhoseFloor();
            SleepingRough();
            HungerAndTheHospital();
            ARentedRoom();
            LosingTheJob();
            SavingAllOfIt();
            AnOrdinaryWeekIsUntouched();
        }

        static void LeavingByBus()
        {
            var g = Out();
            var open = g.Leaving.Open().Select(w => w.Id).ToList();
            Check(open.Contains("bus") && open.Contains("walk") && open.Contains("hitch") && open.Contains("freight"), "four ways out are open on the first morning");
            Check(!open.Contains("drive") && g.Leaving.CannotLeave("drive").Contains("Corolla"), "driving is not, because the car does not start");
            Check(g.Leaving.CannotLeave("bus").Contains("bus shelter"), "the bus leaves from the shelter, not from the flat");
            Go(g, 1, 6 * 60, "bus_stop");
            Check(g.Leaving.CannotLeave("bus").Contains("07:30"), "at six the next bus out is the 07:30");
            Go(g, 1, 7 * 60 + 20, "bus_stop");
            Check(g.Leaving.CannotLeave("bus") == null, "ten minutes before it goes, the player can be on it");

            long before = g.Economy.Cents;
            var r = g.Leaving.Leave("bus");
            Check(r.Problem == null && r.Outcome == "left" && g.Ending != null && g.Ending.Kind == "left" && g.Ending.Way == "bus", "getting on ends the game as left, by bus");
            Check(g.Economy.Cents == before - 250, "the fare is two-fifty and nothing else gates it");
            Check(g.Ending.Day == 1 && g.Ending.Minute == 8 * 60 + 10, "the ending is timed forty minutes down the road: " + TimeUtil.FormatHm(g.Ending.Minute));
            Check(g.Ending.Title.Contains("Harlan Mills") && EndSays(g, "Sam takes the two-fifty"), "it opens with the bus");
            Check(EndSays(g, "Cody finds out at the library") && EndSays(g, "Deb finds the key on the nail"), "the people closest are named, and they were not told");
            Check(EndSays(g, "You still owed $25.00 for Cody's railway museum trip"), "what was owed to a person is said beside their name");
            Check(EndSays(g, "Dale keeps the Corolla's alternator") && EndSays(g, "$180.00"), "someone owed money is named even when they are not close");
            Check(EndSays(g, "stays behind, unpaid") && g.Ending.Lines[g.Ending.Lines.Count - 1] == "November goes on.", "it closes on the debts and the last line");
            Check(!EndSays(g, "Vic ") && !EndSays(g, "Evelyn"), "people who barely know Tyler are not in it");

            int journal = g.Story.State.JournalTotal;
            g.Clock.AdvanceMinutes(600); g.Tick();
            Check(g.Story.State.JournalTotal == journal, "nothing happens after the ending");
            Check(g.Leaving.CannotLeave("walk") == "It is over." && g.Leaving.Leave("walk").Problem != null, "and there is no leaving twice");
        }

        static void LeavingOnFoot()
        {
            var g = Out();
            g.Leaving.Tell("cody");
            g.Leaving.Tell("deb");
            Check(Knows(g, "cody", "leaving town"), "telling someone to their face is something they remember");
            Go(g, 1, 9 * 60, "library_door");
            long before = g.Economy.Cents;
            var r = g.Leaving.Leave("walk");
            Check(r.Outcome == "left" && g.Ending.Way == "walk" && g.Economy.Cents == before, "walking out Corbin Road costs nothing and starts from anywhere");
            Check(g.Ending.Minute == 10 * 60, "it takes an hour to reach the town line");
            Check(EndSays(g, "Cody asked if there are trains") && EndSays(g, "Deb said go"), "the people who were told get the other line");
            Check(EndSays(g, "Elena has chapter 7 out"), "and the ones who were not, do not");
            Check(EndSays(g, "The sign is green"), "it opens with the town line sign");
        }

        static void AskingSomeoneAlong()
        {
            var g = Out();
            Check(g.Leaving.AskAlong("cody", "bus", 2, 7 * 60 + 30).Why == "minor", "a child cannot be taken along");
            var deb = g.Leaving.AskAlong("deb", "bus", 2, 7 * 60 + 30);
            Check(!deb.Yes && deb.Why == "never" && deb.Line.Contains("she is not coming"), "Deb will never go, and says why");
            Check(g.Leaving.AskAlong("elena", "bus", 2, 7 * 60 + 30).Why == "not_yet", "Elena will not consider it before she has decided about the city");
            g.Story.Set("elena_job", "go");
            Check(g.Leaving.AskAlong("elena", "bus", 2, 7 * 60 + 30).Why == "feelings", "and then only if she is close enough");
            Close(g, "elena");
            Check(g.Leaving.AskAlong("elena", "freight", 1, 23 * 60 + 30).Why == "way", "nobody is asked onto a freight");
            Check(g.Leaving.AskAlong("elena", "bus", 2, 8 * 60).Why == "time", "there has to be a bus at that time");
            var yes = g.Leaving.AskAlong("elena", "bus", 2, 7 * 60 + 30);
            Check(yes.Yes && yes.Line.Contains("Tuesday at 07:30"), "close enough, she says yes to Tuesday's first bus");
            Check(g.Residents.WhereIs("elena", GameClock.Abs(2, 7 * 60 + 20)).Place == "bus_stop", "and she is at the shelter before it goes");
            Check(Knows(g, "elena", "leave town with"), "she remembers agreeing");

            // Going with her.
            Go(g, 2, 7 * 60 + 25, "bus_stop");
            var r = g.Leaving.Leave("bus");
            Check(r.Outcome == "left" && g.Ending.With == "elena", "leaving with her at the shelter takes her too");
            Check(EndSays(g, "Elena gets down first") && EndSays(g, "Elena has the workbook in her bag"), "the ending is the one for two");
            Check(EndSays(g, "Walt hears it on Sam's bus"), "her father is among the people left");

            // Standing her up.
            var h = Out();
            h.Story.Set("elena_job", "go");
            Close(h, "elena");
            h.Leaving.AskAlong("elena", "bus", 2, 7 * 60 + 30);
            Go(h, 2, 8 * 60 + 10, h.Life.Home);
            int trust = h.Residents.States["elena"].Trust;
            Go(h, 2, 8 * 60 + 20, h.Life.Home);
            Check(h.Residents.States["elena"].Trust == trust - 25 && Knows(h, "elena", "They never came"), "left standing at the shelter, she does not forget it");
            Check(Told(h, "Elena waited at the bus shelter with a bag"), "the player is told she waited");
            Check(h.Leaving.AskAlong("elena", "bus", 3, 7 * 60 + 30).Why == "stood_up", "and she will not agree a second time");

            // Leaving another way while she waits.
            var k = Out();
            k.Story.Set("elena_job", "go");
            Close(k, "elena");
            k.Leaving.AskAlong("elena", "bus", 2, 7 * 60 + 30);
            Go(k, 2, 6 * 60, "library_door");
            k.Leaving.Leave("walk");
            Check(k.Ending != null && k.Ending.With == "" && EndSays(k, "Elena is at the bus shelter at 07:30 on Tuesday, with a bag. Nobody comes."), "walking out without her leaves her at the shelter in the ending");
        }

        static void TheFreight()
        {
            var seen = new Dictionary<string, int>();
            for (int seed = 1; seed <= 120; seed++)
            {
                var g = Out(null, seed);
                Go(g, 1, 11 * 60 + 10, "rail_yard_gate");
                double before = g.Clock.AbsMinute;
                var r = g.Leaving.Leave("freight");
                if (seen.ContainsKey(r.Outcome)) { seen[r.Outcome]++; continue; }
                seen[r.Outcome] = 1;
                if (r.Outcome == "left")
                    Check(g.Ending.Kind == "left" && EndSays(g, "grain car"), "a freight that goes right is a way out");
                else if (r.Outcome == "caught")
                {
                    Check(g.Ending == null && Knows(g, "ed", "moving car") && Knows(g, "marcus", "Ed caught Tyler"), "caught: still in town, and the yard knows");
                    var again = Out(null, seed);
                    Go(again, 1, 11 * 60 + 10, "rail_yard_gate");
                    Check(again.Leaving.Leave("freight").Outcome == "caught", "the same game plays the same way");
                }
                else if (r.Outcome == "hurt")
                {
                    Check(g.Ending == null && g.Clock.AbsMinute >= before + 72 * 60 - 1 && g.PlayerPlace == "bus_stop", "hurt: three days in County General, and back at the shelter");
                    Check(g.Economy.Remaining("hospital.1") == 235000 && Told(g, "You wake up in County General"), "with a bill of $2,350");
                    Check(g.Story.Is("shift.2", "excused") && !Told(g, "You missed your shift"), "shifts missed from a hospital bed are not no-shows");
                }
                else if (r.Outcome == "dead")
                    Check(g.Ending != null && g.Ending.Kind == "died" && EndSays(g, "The train takes the rest") && EndSays(g, "Cody is told in the kitchen"), "dead: the game ends, and the people are told");
            }
            Check(seen.ContainsKey("left") && seen.ContainsKey("caught") && seen.ContainsKey("hurt") && seen.ContainsKey("dead"),
                "over many games the freight goes every way it can: " + string.Join(", ", seen.Select(k => k.Key + " " + k.Value)));
            Check(seen["left"] > seen["caught"] && seen["caught"] > seen["dead"], "mostly it works, sometimes Ed is there, rarely it kills");
        }

        static void OtherWaysOut()
        {
            var g = Out();
            Check(g.Leaving.CannotLeave("hitch").Contains("overpass"), "hitching is from the Route 9 on-ramp");
            string outcome = null;
            for (int tries = 0; tries < 12 && g.Ending == null; tries++)
            {
                g.PlayerPlace = "overpass";
                double before = g.Clock.AbsMinute;
                var r = g.Leaving.Leave("hitch");
                if (r.Outcome == "caught") { outcome = "waited"; Check(g.Clock.AbsMinute >= before + 75 - 0.01, "a lift that never comes costs an hour and a quarter"); }
            }
            Check(g.Ending != null && g.Ending.Way == "hitch", "sooner or later someone stops" + (outcome == null ? "" : ", after a wait"));

            var d = Out();
            d.PlayerPlace = d.Life.Home;
            d.Story.Set("car", "runs");
            Check(d.Leaving.CannotLeave("drive") == null && d.Leaving.Leave("drive").Outcome == "left" && EndSays(d, "Corolla starts"), "with the car running, driving past the sign is leaving");
        }

        static void RentNoticeAndLockout()
        {
            var g = Out();
            Check(g.Housing.Housed && g.Housing.State.Status == "home" && g.Housing.HomePlace == "flats_tyler_door", "Tyler starts with a home");
            RunTo(g, 12, 22 * 60, true);
            Check(g.Housing.State.Status == "home" && g.Economy.Due("deb_rent").Status == "late", "the rent is missed on day 12 and nothing has happened yet");
            RunTo(g, 13, 9 * 60 + 30, true);
            Check(g.Housing.State.Status == "notice" && g.Story.Is("housing", "notice") && Told(g, "Final. $400.00 short") && Told(g, "day 20"), "next morning a final notice is on the door, with a date");
            Check(Knows(g, "deb", "final notice"), "and Deb knows it");
            Check(g.Economy.DueDef("rent.life.1") != null && g.Economy.DueDef("rent.life.1").Day == 40 && g.Economy.DueDef("rent.life.1").To == "deb", "the next month's rent is already on the list, for day 40");

            // Paying it lifts the notice.
            g.Economy.Add(40000, "test");
            int trust = g.Residents.States["deb"].Trust;
            Check(g.Economy.Pay("deb_rent", 40000, true) == null, "the rent can still be paid late");
            g.Clock.AdvanceMinutes(2); g.Tick();
            Check(g.Housing.State.Status == "home" && Told(g, "takes both sheets off the door") && g.Residents.States["deb"].Trust > trust, "paid up, the notice comes off and Deb thinks better of him");
            RunTo(g, 22, 12 * 60, true);
            Check(g.Housing.Housed, "and the locks are never changed");

            // Not paying it.
            var h = Out();
            RunTo(h, 20, 9 * 60 + 55, true);
            Check(h.Housing.Housed, "five minutes before the locksmith, it is still home");
            int debTrust = h.Residents.States["deb"].Trust;
            RunTo(h, 20, 10 * 60 + 5, true);
            Check(!h.Housing.Housed && h.Story.Is("housing", "evicted") && Told(h, "Brooke Darrow is on the landing"), "on day 20 the key does not turn");
            Check(h.Residents.States["deb"].Trust == debTrust - 15 && Knows(h, "cody", "do not live at home any more"), "Deb and Cody carry it");
            Check(h.Residents.WhereIs("deb", GameClock.Abs(21, 19 * 60)).Place == "flats_dani_door" && h.Residents.WhereIs("cody", GameClock.Abs(21, 20 * 60)).Place == "flats_dani_door", "and they are at Dani's when they would have been at home");
            Check(h.Residents.WhereIs("cody", GameClock.Abs(21, 10 * 60)).Place == "school" && h.Residents.WhereIs("deb", GameClock.Abs(21, 3 * 60)).Place == "care_home", "school and the night shift go on");
            Check(h.Residents.IsAsleep("deb", GameClock.Abs(21, 10 * 60)), "Deb still sleeps through the morning, on someone else's floor");
            Check(h.Economy.Remaining("deb_rent") == 40000, "the rent that was missed is still owed");
            h.Clock.AdvanceMinutes(60 * 24 * 30); h.Housing.EnsureDues(h.Clock.AbsMinute);
            Check(h.Economy.DueDef("rent.life.2") == null, "no more rent comes due on a home that is gone");

            // Saying yes to Mum and then missing Friday: the story's own notice already gives until day 19.
            var k = Out();
            string rejected;
            k.Story.Settle("rent", "yes", "deb", out rejected);
            RunTo(k, 6, 12 * 60, true);
            Check(k.Housing.State.Status == "notice" && Told(k, "day 19"), "missing the Friday he promised brings the final notice on Saturday, for day 19");
            RunTo(k, 19, 10 * 60 + 5, true);
            Check(!k.Housing.Housed, "and the locks change on day 19, not before");
        }

        static void WhoseFloor()
        {
            var g = Evicted();
            Check(g.Housing.AskToStay("cody").Why == "minor", "a child cannot take anyone in");
            var deb = g.Housing.AskToStay("deb");
            Check(deb.Why == "household" && deb.Line.Contains("lost the same roof"), "Deb has lost the same roof");
            Check(g.Housing.AskToStay("vic").Why == "never" && g.Housing.AskToStay("vic").Line.Contains("changed the locks"), "the landlord is not an option");
            Check(g.Housing.AskToStay("sunny").Why == "feelings", "someone who likes Tyler but would not rely on him says no");
            var walt = g.Housing.AskToStay("walt");
            Check(walt.Yes && g.Housing.Host == "walt" && Knows(g, "walt", "sleep at mine"), "Walt will have him: " + walt.Line);

            int warmth = g.Residents.States["walt"].Warmth;
            Nights(g, 3);
            Check(g.PlayerPlace == "flats_elena_door" && g.Residents.States["walt"].Warmth == warmth, "three nights on Walt's floor cost nothing");
            Check(g.Body.Hunger < 55 && g.Body.Cold == 0, "and he is fed and warm there");
            Nights(g, 2);
            Check(g.Residents.States["walt"].Warmth == warmth - 4, "after that every night wears on the host");
            Check(g.Housing.ChipIn(g.Economy.Cents + 1) != null, "money he does not have cannot be put toward his keep");
            g.Economy.Add(2400, "test");
            Check(g.Housing.ChipIn(2400) == null && Knows(g, "walt", "toward their keep"), "twenty-four dollars toward the bills is noticed");
            int paid = g.Residents.States["walt"].Warmth;
            Nights(g, 2);
            Check(g.Residents.States["walt"].Warmth == paid, "and covers two nights");
            Nights(g, 3);
            Check(g.Housing.Host == null && Told(g, "it is time you found somewhere else") && Knows(g, "walt", "had to ask them to go"), "on the tenth night Walt asks him to go");
            Check(g.Housing.AskToStay("walt").Why == "worn_out", "and will not have him back that soon");
            g.Residents.States["elena"].Warmth = 70; g.Residents.States["elena"].Trust = 60;
            Check(g.Housing.AskToStay("elena").Yes, "Elena, in the same flat, is a different person to ask");
            g.Housing.LeaveHost();
            Check(g.Housing.Host == null && g.Residents.States["elena"].Warmth == 70 && g.Housing.AskToStay("elena").Yes, "leaving by choice costs nothing, and she would have him back");

            // Dani has Deb and Cody already. She will have Tyler too, briefly, only because of that.
            var early = Out();
            Check(early.Housing.AskToStay("dani").Why == "not_yet", "Dani would not have Tyler while he has a home");
            Check(early.Housing.AskToStay("marcus").Yes, "Marcus would, even now: staying away from home is allowed");
            early.SleepUntilMorning();
            Check(early.PlayerPlace == "flats_marcus_door", "and that is where the night is spent");
        }

        static void SleepingRough()
        {
            var g = Evicted();
            g.PlayerPlace = "diner";
            g.SleepUntilMorning();
            Check(g.PlayerPlace == "diner" && Told(g, "You sleep at the Lamplight Diner. It is not sleep."), "with nowhere to go, the night is spent where he stands");
            Check(g.Body.Cold == 28 && g.Housing.State.RoughNights == 1, "a night outside gets into the chest");
            Check(Knows(g, "marcus", "in yesterday's clothes") && Knows(g, "rick", "nowhere to go"), "whoever is there in the morning sees it");
            Check(!Knows(g, "walt", "in yesterday's clothes"), "and nobody else does, yet");

            g.PlayerPlace = "bus_stop";
            g.Body.Feed(100);
            g.SleepUntilMorning();
            Check(g.Body.Cold == 52, "the shelter is a little better than nothing");
            g.Body.Feed(100);
            g.PlayerPlace = "bus_stop";
            g.SleepUntilMorning();
            Check(g.Body.Cold == 76 && Told(g, "The cough has moved down into your chest"), "a third night and it is an illness");

            // The county nurse, Tuesday and Thursday afternoons.
            Check(g.Body.CannotSeeNurse().Contains("Annex"), "the nurse is at the Annex");
            int day = g.Clock.Day;
            while (g.Clock.Weekdays[(day - 1) % 7] != "Tue" && g.Clock.Weekdays[(day - 1) % 7] != "Thu") day++;
            g.Body.State.Hunger = 0;
            g.Clock.SkipTo(day, 12 * 60); g.PlayerPlace = "annex"; g.Body.State.LastAbs = g.Clock.AbsMinute; g.Tick();
            Check(g.Body.CannotSeeNurse() == "The nurse is not in.", "not before one o'clock");
            g.Clock.SkipTo(day, 14 * 60); g.Body.State.LastAbs = g.Clock.AbsMinute; g.Tick();
            long cents = g.Economy.Cents;
            Check(g.Body.SeeNurse() == null && g.Body.Cold == 31 && g.Economy.Cents == cents - 1000 && Told(g, "May Vang listens"), "ten dollars and a bag of tablets takes most of it away");

            // Untreated, it is the hospital.
            var h = Evicted();
            h.Body.State.Cold = 80;
            h.Body.State.Hunger = 0;
            h.PlayerPlace = "bus_stop";
            double before = h.Clock.AbsMinute;
            h.SleepUntilMorning();
            Check(Told(h, "You cannot stop shaking") && Told(h, "You wake up in County General") && h.Economy.Remaining("hospital.1") == 98000, "one more night outside on a bad chest ends in County General, $980");
            Check(h.Clock.AbsMinute > before + 48 * 60 && h.Body.Cold == 30 && h.PlayerPlace == "bus_stop", "two days later he is put down at the shelter, mended enough");
        }

        static void HungerAndTheHospital()
        {
            var g = Evicted();
            Check(g.Body.Hunger < 55 && !Told(g, "have not eaten properly"), "housed and working, Tyler was never hungry");
            g.Body.State.Hunger = 30;
            Go(g, 21, 12 * 60, "park");
            Check(Told(g, "have not eaten properly"), "a day with no home, no host and no shift, and he is hungry");

            // Buying food.
            g.PlayerPlace = "bodega";
            var foods = g.Body.Foods().Select(f => f.Id).ToList();
            Check(foods.Contains("bodega_noodles") && foods.Contains("bodega_sandwich") && !foods.Contains("groceries") && !foods.Contains("diner_plate"), "Sunny's sells what Sunny's sells, and groceries need a kitchen");
            int hunger = g.Body.Hunger;
            long cents = g.Economy.Cents;
            Check(g.Body.Eat("bodega_noodles") == null && g.Body.Hunger == hunger - 15 && g.Economy.Cents == cents - 99, "the cheapest thing in the shop is ninety-nine cents and not much");
            Check(g.Body.Eat("diner_plate") != null, "a plate at the Lamplight cannot be had at Sunny's");
            g.Economy.State.Cents = 50;
            Check(g.Body.Eat("bodega_sandwich").Contains("do not have"), "and nothing can be had without the money");
            g.Clock.SkipTo(22, 8 * 60); g.PlayerPlace = "diner"; g.Body.State.LastAbs = g.Clock.AbsMinute; g.Tick();
            Check(g.Clock.Weekday == "Mon" && g.Body.Foods().Count == 0, "the Lamplight is shut on Mondays");

            // Not eating.
            var h = Evicted();
            h.Economy.State.Cents = 0;
            int collapseDay = 0;
            for (int day = 21; day <= 26 && collapseDay == 0; day++)
            {
                Go(h, day, 23 * 60, "park");
                if (h.Body.State.Collapses.Count > 0) collapseDay = h.Body.State.Collapses[0];
            }
            Check(collapseDay >= 22 && collapseDay <= 24 && Told(h, "Your hands are not steady") && Told(h, "The pavement comes up"), "two or three days of nothing and the pavement comes up: day " + collapseDay);
            Check(Told(h, "You wake up in County General in Corbin Falls, a day later") || Told(h, "You wake up in County General in Corbin Falls, 2 days later"), "he wakes up in the hospital");
            Check(Told(h, "Cody is in the chair. Deb is in the chair.") || Told(h, "Deb is in the chair. Cody is in the chair."), "the two people closest are in the chair");
            Check(Knows(h, "deb", "sat with them until they woke up") && Knows(h, "walt", "collapsed on day") && Knows(h, "rick", "collapsed on day"), "others are told, the boss among them");
            Check(h.Economy.Remaining("hospital.1") == 64000 && h.Economy.DueDef("hospital.1").Day == GameClock.DayOf(h.Body.State.LastAbs) + 14, "the bill is $640, due in two weeks");
            Check(h.Body.Hunger <= 21 && h.PlayerPlace == "bus_stop" && h.Story.Is("hospital", "1"), "fed, discharged, and back at the shelter");
            Check(h.Ending == null, "the first collapse is not death");

            // A hospital stay with nobody close.
            var alone = Evicted();
            foreach (var s in alone.Residents.States.Values) s.Warmth = Math.Min(s.Warmth, 40);
            alone.Body.State.Hunger = 99.9;
            Go(alone, 20, 14 * 60, "park");
            Check(Told(alone, "Nobody is in the chair."), "with nobody close, nobody comes");

            // The third collapse in three weeks is the last.
            int count = 0;
            for (int guard = 0; guard < 12 && h.Ending == null; guard++)
            {
                h.Body.State.Hunger = 99.9;
                Go(h, h.Clock.Day, Math.Min(23 * 60 + 59, (int)h.Clock.MinuteOfDay + 90), "park");
                count = h.Body.State.Collapses.Count;
            }
            Check(h.Ending != null && h.Ending.Kind == "died" && h.Ending.Way == "hunger" && count == 3, "the third time in three weeks, he dies");
            Check(EndSays(h, "nobody is close enough to say your name") && EndSays(h, "Deb gets the call at Birchwood House") && h.Ending.Title == "Tyler died in Harlan Mills.", "and the ending is about who is told");
            Check(EndSays(h, "stays behind, unpaid") && !EndSays(h, "You go with"), "the debts stay, and there is no money to go with");
        }

        static void ARentedRoom()
        {
            var g = Evicted();
            Check(g.Housing.RoomsToLet().Exists(r => r.Id == "wash_o_mat_room"), "there is a room to let above the Wash-O-Mat");
            g.Economy.State.Cents = 10000;
            Check(g.Housing.RentRoom("wash_o_mat_room").Contains("$170.00"), "it needs the deposit and a week up front");
            g.Economy.State.Cents = 30000;
            int day = g.Clock.Day;
            Check(g.Housing.RentRoom("wash_o_mat_room") == null && g.Economy.Cents == 13000, "with the money, it is his");
            Check(g.Housing.Housed && g.Housing.HomePlace == "player_home_door" && g.Story.Is("housing", "home") && Told(g, "The dryers come up through the floor"), "a home again, above the dryers");
            Check(g.Housing.RentRoom("wash_o_mat_room") != null, "it cannot be taken twice");
            string rent1 = "rent.wash_o_mat_room@" + day + ".1";
            Check(g.Economy.DueDef(rent1) != null && g.Economy.DueDef(rent1).Day == day + 7 && g.Economy.Remaining(rent1) == 8500, "the next week's $85 is owed in seven days");
            g.SleepUntilMorning();
            Check(g.PlayerPlace == "player_home_door" && g.Body.Cold == 0, "he sleeps there");
            Check(g.Residents.WhereIs("deb", GameClock.Abs(g.Clock.Day, 19 * 60)).Place == "flats_dani_door", "Deb and Cody are still at Dani's");

            // His own cupboard now, and it starts empty.
            g.Body.State.Hunger = 40;
            g.Clock.AdvanceMinutes(60); g.Tick();
            Check(g.Body.Hunger > 40, "nobody cooks for him there");
            g.PlayerPlace = "bodega";
            g.Clock.SkipTo(g.Clock.Day, 9 * 60); g.Tick();
            Check(g.Body.Foods().Exists(f => f.Id == "groceries") && g.Body.Eat("groceries") == null && g.Body.State.Stock == 7, "a bag of groceries is seven meals in the cupboard");
            int hunger = g.Body.Hunger;
            g.Clock.AdvanceMinutes(60); g.Tick();
            Check(g.Body.Hunger < hunger && g.Body.State.Stock == 6, "and one of them is eaten without being asked");

            // Two weeks unpaid and the room goes the same way the flat did.
            g.Economy.State.Cents = 0;
            g.Body.State.Stock = 200;
            Go(g, day + 8, 9 * 60 + 30, "player_home_door");
            Check(g.Housing.State.Status == "notice" && Told(g, "A notice to quit is taped to the door. $85.00"), "a week's rent missed is a notice");
            Go(g, day + 15, 10 * 60 + 5, "player_home_door");
            Check(!g.Housing.Housed && Told(g, "The locks have been changed at the room above the laundromat"), "a second week missed and the locks change at once");
        }

        static void LosingTheJob()
        {
            var g = Out();
            Check(g.Employment.Employed, "Tyler starts with the job");
            RunTo(g, 1, 15 * 60, false);
            Check(g.Story.Flag("job") == null, "one no-show is a no-show");
            int interrupts = g.Story.Interrupts;
            RunTo(g, 2, 14 * 60 + 5, false);
            Check(g.Story.Is("job", "warned") && LastFrom(g, "rick").Contains("a third and i put the card in the window"), "two with no call, and Rick texts a warning");
            RunTo(g, 3, 13 * 60 + 55, false);
            Check(g.Employment.Employed, "until the third shift ends he still has it");
            int trust = g.Residents.States["rick"].Trust;
            RunTo(g, 3, 14 * 60 + 5, false);
            Check(!g.Employment.Employed && g.Story.Is("job", "lost") && Told(g, "HELP WANTED, FRYER, MORNINGS"), "three inside two weeks and the card goes in the window");
            Check(g.Residents.States["rick"].Trust <= trust - 10 - 8, "Rick thinks less of him: " + trust + " to " + g.Residents.States["rick"].Trust);
            Check(Knows(g, "rick", "off the rota on day 3"), "Rick remembers");
            Check(Knows(g, "deb", "lost the job at the Lamplight"), "Deb knows");
            Check(LastFrom(g, "rick").Contains("last cheque"), "and Rick says so in a text");
            int from, to;
            Check(!g.Economy.ShiftOn(4, out from, out to) && g.Economy.ShiftOn(3, out from, out to), "there is no shift on Thursday; there was one on Wednesday");
            Go(g, 4, 6 * 60, "diner");
            Check(g.Economy.CannotClockIn() == "You do not work here any more." && g.Economy.ClockIn() != null, "he cannot clock in");
            RunTo(g, 8, 12 * 60, false);
            Check(g.Story.State.Journal.Count(e => e.Text.StartsWith("You missed your shift")) == 3 && !Told(g, "Payday"), "no more shifts are missed, and with no hours owed there is no payday");
            Check(g.Body.Hunger < 55 && g.Body.State.Collapses.Count == 0, "at home he still eats");

            // Asking for it back.
            var no = g.Employment.AskBack();
            Check(!no.Yes && no.Why == "trust" && no.Line.Contains("cannot run a kitchen on maybe"), "Rick will not have him back while he trusts him this little");
            g.Residents.States["rick"].Trust = 45;
            var yes = g.Employment.AskBack();
            int day = g.Clock.Day;
            Check(yes.Yes && g.Story.Is("job", "back") && g.Employment.Employed && Knows(g, "rick", "no third time"), "with enough trust left, he will, once: " + yes.Line);
            Check(!g.Economy.ShiftOn(day, out from, out to) && g.Economy.ShiftOn(day + 1, out from, out to), "the fryer is his again from tomorrow");
            RunTo(g, day + 1, 15 * 60, false);
            Check(!g.Employment.Employed && g.Story.Is("job", "lost"), "and the next no-show is the last");
            g.Residents.States["rick"].Trust = 90;
            Check(g.Employment.AskBack().Why == "once", "there is no third time");

            // The last cheque.
            var h = Out();
            RunTo(h, 1, 15 * 60, true);
            RunTo(h, 4, 15 * 60, false);
            Check(!h.Employment.Employed, "worked Monday, then three no-shows: gone by Thursday");
            long cents = h.Economy.Cents;
            RunTo(h, 5, 15 * 60, false);
            Check(h.Economy.Cents == cents + 6400 && Told(h, "Payday. $64.00 for 8 hours."), "Friday still pays the eight hours he worked");
            RunTo(h, 12, 15 * 60, false);
            Check(h.Story.State.Journal.Count(e => e.Text.StartsWith("Payday")) == 1, "and that is the last payday");

            // Walking out.
            string path = Path.Combine(Path.GetTempPath(), "nf-job-" + Guid.NewGuid().ToString("N") + ".json");
            var q = Out(path);
            RunTo(q, 1, 9 * 60, true);
            Check(q.Economy.OnShift && q.Employment.Quit() == null && !q.Economy.OnShift, "he can hang up the apron in the middle of a shift");
            Check(q.Story.Is("job", "quit") && !q.Employment.Employed && Told(q, "The door is not locked") == false && Told(q, "the door is not locked") && Knows(q, "rick", "said he was done"), "Rick remembers how it went");
            Check(q.Employment.Quit() != null, "there is no quitting twice");
            q.Save();
            var r = Out(path);
            Check(r.TryLoadSave() && !r.Employment.Employed && r.Story.Is("job", "quit") && !r.Economy.ShiftOn(2, out from, out to), "the lost job is saved");
            Check(r.Employment.AskBack().Yes && r.Economy.ShiftOn(2, out from, out to), "having quit on good terms, Rick takes him back");
            File.Delete(path);

            // In the ending.
            g.PlayerPlace = "library_door";
            g.Residents.States["rick"].Warmth = 95;
            g.Leaving.Leave("walk");
            Check(EndSays(g, "Rick hears it at the register. He takes the card out of the window"), "leaving after the sack, Rick's line is the one about the card");
        }

        static void SavingAllOfIt()
        {
            string path = Path.Combine(Path.GetTempPath(), "nf-out-" + Guid.NewGuid().ToString("N") + ".json");
            var g = Evicted(path);
            g.Body.State.Hunger = 99.9;
            Go(g, g.Clock.Day, (int)g.Clock.MinuteOfDay + 90, "park");
            g.Housing.AskToStay("walt");
            Nights(g, 4);
            g.Story.Set("elena_job", "go");
            Close(g, "elena");
            int day = g.Clock.Day + 1;
            Check(g.Leaving.AskAlong("elena", "bus", day, 16 * 60 + 15).Yes, "before saving: evicted, at Walt's, a hospital bill, and Elena coming on tomorrow's 16:15");
            g.Leaving.Tell("cody");
            g.Save();

            var h = Out(path);
            Check(h.TryLoadSave(), "the save loads");
            Check(!h.Housing.Housed && h.Housing.Host == "walt" && h.Housing.State.HostNights == g.Housing.State.HostNights, "still without a home and still at Walt's");
            Check(h.Residents.WhereIs("deb", GameClock.Abs(day, 19 * 60)).Place == "flats_dani_door", "Deb and Cody are still at Dani's");
            Check(h.Economy.Remaining("hospital.1") == 64000 && h.Economy.Remaining("deb_rent") == 40000 && h.Economy.TotalOwed() == g.Economy.TotalOwed(), "the hospital bill and the old rent are still owed");
            Check(h.Body.Hunger == g.Body.Hunger && h.Body.State.Collapses.Count == 1, "the body is as it was");
            Check(h.Leaving.State.Along != null && h.Leaving.State.Along.Local == "elena" && h.Leaving.State.Told.Contains("cody"), "Elena is still coming, and Cody has still been told");
            Check(h.Residents.WhereIs("elena", GameClock.Abs(day, 16 * 60 + 10)).Place == "bus_stop", "and she will be at the shelter");

            foreach (var s in new[] { g, h })
            {
                Go(s, day, 16 * 60 + 5, "bus_stop");
                s.Leaving.Leave("bus");
            }
            Check(g.Ending != null && h.Ending != null && h.Ending.With == "elena" && string.Join("|", g.Ending.Lines) == string.Join("|", h.Ending.Lines), "both play on to the same ending, line for line");
            Check(EndSays(h, "Cody asked if there are trains") && EndSays(h, "You still owed $400.00 for the rent, to Mum"), "told, and still owed");

            h.Save();
            var k = Out(path);
            Check(k.TryLoadSave() && k.Ending != null && k.Ending.Kind == "left" && k.Ending.Lines.Count == h.Ending.Lines.Count && k.Leaving.CannotLeave("walk") == "It is over.", "a finished game loads as finished");
            File.Delete(path);

            // A save from before any of this existed.
            string old = Path.Combine(Path.GetTempPath(), "nf-old-" + Guid.NewGuid().ToString("N") + ".json");
            var a = Out(old);
            RunTo(a, 2, 12 * 60, true);
            a.Save();
            var json = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(old));
            foreach (var key in new[] { "leaving", "housing", "body", "ending" }) json.Remove(key);
            File.WriteAllText(old, json.ToString());
            var b = Out(old);
            Check(b.TryLoadSave() && b.Housing.Housed && b.Body.Hunger < 55 && b.Ending == null, "an older save, with none of this in it, loads as housed and fed");
            RunTo(b, 3, 12 * 60, true);
            Check(b.Body.Hunger < 55 && b.Body.State.Collapses.Count == 0, "and plays on");
            File.Delete(old);

            // The placeholder player has no rent, no hunger and no way out yet.
            var none = New(new ScriptedLlm());
            none.SleepUntilMorning(); none.SleepUntilMorning(); none.SleepUntilMorning(); none.SleepUntilMorning();
            Check(!none.Body.Active && !none.Housing.Active && none.Leaving.Open().Count == 0 && none.Ending == null, "with no life loaded none of this runs");
        }

        static void AnOrdinaryWeekIsUntouched()
        {
            var g = Out();
            RunTo(g, 7, 23 * 60 + 30, true);
            Check(g.Body.State.Collapses.Count == 0 && g.Body.Hunger < 55 && g.Body.Cold == 0, "a week of turning up to work: fed and well, without a thought");
            Check(g.Housing.State.Status == "home" && g.Ending == null && g.Leaving.State.Along == null, "housed, and still in town");
            Check(g.Employment.Employed && g.Story.Flag("job") == null, "and still on Rick's rota");
            Check(!Told(g, "eaten") && !Told(g, "notice to quit") && g.Economy.DueDef("hospital.1") == null, "and nothing new in the journal");
        }
    }
}
