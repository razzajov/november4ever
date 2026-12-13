using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>
    /// Stark events: that the seed alone decides them, how rare they are, who they can never
    /// touch, and that each one is a chain the town lives through. No model and no graphics.
    /// </summary>
    static partial class Tests
    {
        /// <summary>The town with nobody playing, the seed set, and stark events on.</summary>
        static GameSession StarkTown(int seed, ScriptedLlm llm = null)
        {
            var g = New(llm ?? new ScriptedLlm());
            g.Town.Reseed(seed);
            g.Stark.Enabled = true;
            return g;
        }

        /// <summary>Tyler's life with the seed set and stark events on.</summary>
        static GameSession StarkTyler(int seed, ScriptedLlm llm = null, string save = null)
        {
            var g = Tyler(llm ?? new ScriptedLlm(), save);
            g.Town.Reseed(seed);
            g.Stark.Enabled = true;
            return g;
        }

        /// <summary>Only the clock and what hangs off it, an hour at a time. For reading chance over many days quickly.</summary>
        static void Quick(GameSession g, int day, int minute = 0)
        {
            double target = GameClock.Abs(day, minute);
            while (g.Clock.AbsMinute < target - 0.001)
            {
                g.Clock.AdvanceMinutes(Math.Min(60, target - g.Clock.AbsMinute));
                g.Tick();
            }
        }

        static StarkEvent Make(GameSession g, string kind, string who, string outcome)
        {
            string why;
            var e = g.Stark.Force(kind, who, outcome, out why);
            if (e == null) Console.WriteLine("  (" + kind + " did not happen to " + who + ": " + why + ")");
            return e;
        }

        static bool Mind(GameSession g, string local, string part)
        {
            return g.Stark.LinesFor(local).Exists(l => l.Contains(part));
        }

        static string EventLog(GameSession g)
        {
            return string.Join("; ", g.Stark.State.Events.Select(e => e.Day + " " + e.Minute + " " + e.Kind + "/" + e.Outcome + " " + e.Subject + " knows " + e.Knows.Count + " brought " + e.Brought.Count + " blamed " + e.Blamed));
        }

        /// <summary>Only the stark checks, for working on them without the other six hundred.</summary>
        public static async Task<int> RunStark()
        {
            StarkEvents.OffByDefault = true;
            await StarkChecks();
            Console.WriteLine(passed + " checks passed, " + failed + " failed.");
            return failed == 0 ? 0 : 1;
        }

        static async Task StarkChecks()
        {
            TheFile();
            OffUnlessAsked();
            TheSeedDecides();
            HowRare();
            WhoIsNeverTouched();
            TheWrittenFortnightIsLeftAlone();
            ADeathAndItsFuneral();
            HalStillDiesOnDayNine();
            AwayAndBack();
            LaidOffAndBurnedOut();
            await TextsToTheGone();
            ThePlayerHearsAndIsExpected();
            TheStormAndTheDoor();
            await TheUnexplainedDeath();
            StarkSaves();
            WhatIsLeftToSee();
            await NoModelCalls();
        }

        static void TheFile()
        {
            var g = StarkTown(7);
            var def = g.Stark.Def;
            Check(def.Kinds.Count >= 9, "stark.json holds the kinds of event: " + def.Kinds.Count);
            // Tyler is played, so he is not among the town's locals here, but the file may still name him.
            var locals = new HashSet<string>(g.World.Locals);
            string problem = def.Problem(g.World, locals);
            Check(problem == null, "every kind, place, local and line in stark.json holds up: " + problem);
            Check(def.Never.Contains("hal"), "Hal's end is written, so chance never touches him");
            foreach (var want in new[] { "yard_accident", "layoff", "house_fire", "arrest", "overdose", "car_crash", "sudden_death", "shutoff", "ice_storm", "unexplained_death" })
                Check(def.Kind(want) != null && def.Kind(want).Weight > 0, "there is a kind called " + want);
            Check(def.Kinds.Where(k => k.Weight > 0).All(k => k.Outcomes.Sum(o => o.Weight) > 0), "every kind that chance can pick has an outcome it can pick");
        }

        static void OffUnlessAsked()
        {
            var g = New(new ScriptedLlm());
            g.Town.Reseed(7);
            Check(!g.Stark.Enabled, "the other checks run with stark events off");
            Quick(g, 40);
            Check(g.Stark.State.Events.Count == 0 && !g.Residents.IsDead("hal"), "and then nothing stark ever happens, written or not");

            string dir = Path.Combine(Path.GetTempPath(), "nf-stark-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            Check(StarkDef.Load(dir) == null, "with no stark.json there are no stark events at all");
            Directory.Delete(dir, true);
        }

        static void TheSeedDecides()
        {
            var a = StarkTown(7); var b = StarkTown(7); var c = StarkTown(8);
            TownTo(a, 50, 0); TownTo(b, 50, 0); TownTo(c, 50, 0);
            Check(a.Stark.State.Events.Count > 0, "something happens inside seven weeks: " + EventLog(a));
            Check(EventLog(a) == EventLog(b), "the same seed gives the same events, to the same people, at the same minute, with the same aftermath");
            Check(Json.Write(a.Stark.State) == Json.Write(b.Stark.State), "and the whole of what followed is the same");
            Check(EventLog(a) != EventLog(c), "another seed gives another town");

            // Nothing about a day is fixed until it comes: the plan is the seed's, worked out fresh each time.
            var d = StarkTown(7);
            var plans = new List<string>();
            for (int day = 1; day <= 60; day++) { var p = d.Stark.PlanFor(day); if (p != null) plans.Add(day + "@" + p.Minute + ":" + p.Order[0]); }
            var again = StarkTown(7);
            var plans2 = new List<string>();
            for (int day = 1; day <= 60; day++) { var p = again.Stark.PlanFor(day); if (p != null) plans2.Add(day + "@" + p.Minute + ":" + p.Order[0]); }
            Check(plans.Count > 0 && plans.SequenceEqual(plans2), "what chance holds for each day comes from the seed alone");
            Check(d.Stark.PlanFor(1) == null && d.Stark.PlanFor(2) == null, "and nothing by chance on the first two days");
        }

        static void HowRare()
        {
            int seeds = 40, days = 112, events = 0, deaths = 0, tooClose = 0, children = 0, hal = 0, early = 0, crowded = 0;
            var kinds = new SortedDictionary<string, int>();
            var days1 = new HashSet<int>();
            for (int seed = 1; seed <= seeds; seed++)
            {
                var g = StarkTown(seed);
                g.Town.Settings.Enabled = false;   // No meetings: chance does not need them, and forty towns go by in a moment.
                Quick(g, days + 1);
                int lastDeath = -1000, last = -1000;
                foreach (var e in g.Stark.State.Events)
                {
                    if (e.Written) continue;
                    events++;
                    int n; kinds.TryGetValue(e.Kind, out n); kinds[e.Kind] = n + 1;
                    days1.Add(e.Day);
                    if (e.Day < g.Stark.Def.FirstDay) early++;
                    if (e.Day - last <= g.Stark.Def.QuietDays) crowded++;
                    last = e.Day;
                    if (e.Subject != "" && !g.Residents.Defs[e.Subject].IsAdult) children++;
                    if (e.Subject == "hal") hal++;
                    if (!e.Grave) continue;
                    deaths++;
                    if (e.Day - lastDeath < g.Stark.Def.GraveQuietDays) tooClose++;
                    lastDeath = e.Day;
                }
            }
            double perFortnight = events / (double)seeds / (days / 14.0);
            Check(perFortnight >= 0.6 && perFortnight <= 1.2, "about one stark event a fortnight across the town: " + perFortnight.ToString("0.00") + " over " + seeds + " seeds");
            double deathsPerMonth = deaths / (double)seeds / (days / 28.0);
            Check(deaths > 0 && deathsPerMonth <= 0.5, "a death by chance is rarer than one every two months: " + deathsPerMonth.ToString("0.00") + " a month");
            Check(tooClose == 0, "and never two inside four weeks");
            Check(crowded == 0 && early == 0, "events keep their distance from each other and from the first days");
            Check(children == 0, "nothing stark is ever aimed at a child");
            Check(hal == 0, "or at Hal");
            Check(kinds.Count >= 8, "over forty towns nearly every kind turns up: " + string.Join(", ", kinds.Select(k => k.Key + " " + k.Value)));
            Check(days1.Count >= 60, "and they are not on fixed days: " + days1.Count + " different days across the seeds");
        }

        static void WhoIsNeverTouched()
        {
            var g = StarkTown(7);
            TownTo(g, 16, 12 * 60);
            string why;
            foreach (var kind in g.Stark.Def.Kinds)
            {
                if (kind.Scope == "town") continue;
                foreach (var o in kind.Outcomes)
                    Check(g.Stark.Force(kind.Id, "cody", o.Id, out why) == null && why == "a child", kind.Id + "/" + o.Id + " cannot happen to Cody");
            }
            Check(g.Stark.Force("sudden_death", "hal", "dies", out why) == null, "chance cannot take Hal: " + why);
            Check(g.Stark.Force("car_crash", "rick", "dies", out why) == null && why == "kept", "Rick can crash but not die: the job hangs off him");
            Check(g.Stark.Force("car_crash", "rick", "shaken", out why) != null, "he can still put the car in the barrier");
            Check(g.Stark.State.Dead.Keys.All(id => id == "hal") && !g.Residents.IsAway("cody"), "and none of the refusals did anything");

            // Before a local's own written days are over, nothing by chance kills them.
            var early = StarkTown(7);
            TownTo(early, 4, 12 * 60);
            Check(early.Stark.CannotDie("dot", 4) != null, "on day 4 Dot's own story still has days to run, so she cannot die: " + early.Stark.CannotDie("dot", 4));
            Check(early.Stark.CannotDie("dot", 16) == null, "by day 16 she can");
        }

        static void TheWrittenFortnightIsLeftAlone()
        {
            int moved = 0, events = 0, ended = 0;
            var cast = new[] { "cody", "deb", "rick", "elena", "walt", "dale", "marcus", "sam", "dani", "jonah" };
            for (int seed = 1; seed <= 30; seed++)
            {
                var g = StarkTyler(seed);
                g.Town.Settings.Enabled = false;
                Quick(g, 15);
                if (g.Ending != null) ended++;
                foreach (var e in g.Stark.State.Events)
                {
                    events++;
                    StarkKindDef kind = g.Stark.Def.Kind(e.Kind);
                    var o = kind.Outcome(e.Outcome);
                    if (o.Moves && cast.Contains(e.Subject)) moved++;
                    if (o.Displaced) foreach (var id in e.Household) if (cast.Contains(id)) moved++;
                }
                foreach (var id in cast) if (g.Residents.IsAway(id) || g.Residents.OutOfWork.ContainsKey(id) || g.Residents.Displaced.ContainsKey(id)) moved++;
            }
            Check(events > 10, "over thirty of Tyler's fortnights, stark events do happen: " + events);
            Check(moved == 0, "and none of them takes anyone his written days lean on out of their place");
            Check(ended == 0, "and none of them ends his life for him");
            var one = StarkTyler(3);
            Check(one.Stark.CastSafe("walt", 14) && !one.Stark.CastSafe("walt", 15), "the people in Tyler's file are held in place until day 15, and not after");
            Check(!one.Stark.CastSafe("howard", 5) || one.Stark.CastSafe("howard", 5) == one.Life.Calendar.Exists(c => (c.Note ?? "").Contains("Howard")), "someone his file never mentions is not");
        }

        static void ADeathAndItsFuneral()
        {
            var llm = new ScriptedLlm();
            var g = StarkTown(7, llm);
            TownTo(g, 16, 9 * 60);
            int nadiaFeelsElena = g.Town.Feel("nadia", "elena");
            var e = Make(g, "sudden_death", "ruth", "dies");
            Check(e != null && e.Grave && g.Residents.IsDead("ruth"), "Ruth dies");
            if (e == null) return;
            Check(e.Kin == "nadia" && e.Near.Contains("nadia"), "her niece, who lives with her, is the closest: " + e.Kin);
            Check(e.Knows.ContainsKey("nadia") && e.Knows.Count < g.Residents.Defs.Count - 5, "the people nearest know at once, and most of the town does not yet: " + e.Knows.Count);
            Check(g.Residents.States["nadia"].Mood == "hurt", "and it shows on them");
            Check(g.Residents.WhereIs("ruth").Place == "churchyard", "she is not anywhere in town");
            Check(Mind(g, "nadia", "Ruth Okafor died") && Mind(g, "nadia", "funeral is"), "Nadia's prompt carries the death, and the funeral to come");
            Check(g.Stark.LinesFor("ruth").Count == 0, "the dead are told nothing");
            string prompt = g.Conversation.BuildSystemPrompt("nadia");
            Check(prompt.Contains(g.Stark.Def.NewsHeading) && prompt.Contains("Ruth Okafor died"), "and the model reads it there, under its own heading");
            string stranger = g.Residents.Defs.Keys.First(id => !e.Knows.ContainsKey(id) && id != "ruth");
            Check(!g.Conversation.BuildSystemPrompt(stranger).Contains("Ruth Okafor died"), "someone who has not heard has nothing about it in theirs");

            int meetings = 0;
            g.Town.Happened += x => { if ((x.A == "ruth" || x.B == "ruth") && x.Kind != "stark" && x.Kind != "stark_word") meetings++; };
            int knewDayOne = e.Knows.Count;
            TownTo(g, 17, 9 * 60);
            Check(e.Knows.Count > knewDayOne, "a day on, word has travelled through ordinary meetings: " + knewDayOne + " then " + e.Knows.Count);
            TownTo(g, 17, 20 * 60);
            Check(e.Brought.Count >= 1 && e.Brought.All(b => b.EndsWith(">nadia")), "people bring food round to Nadia: " + string.Join(", ", e.Brought));
            string bringer = e.Brought[0].Substring(e.Brought[0].IndexOf(':') + 1).Split('>')[0];
            Check(Mind(g, bringer, "took food round to Nadia") && Mind(g, "nadia", "brought food"), "the one who brought it and the one who got it both remember");
            if (bringer == "elena") Check(g.Town.Feel("nadia", "elena") > nadiaFeelsElena, "and Nadia thinks more of her for it");

            TownTo(g, 19, 9 * 60);
            Check(e.Knows.Count >= g.Residents.Defs.Count - 3, "three days on, everyone in town has heard: " + e.Knows.Count);
            Check(e.Gather != null && e.Gather.Day == 19 && e.Gather.Called && e.Gather.Asked.Count >= 4, "the funeral is called for the third day, and people mean to come: " + (e.Gather == null ? 0 : e.Gather.Asked.Count));
            TownTo(g, 19, 10 * 60 + 40);
            int there = e.Gather.Asked.Count(id => g.Residents.WhereIs(id).Place == "church");
            Check(there == e.Gather.Asked.Count && g.Residents.WhereIs("nadia").Activity.Contains("funeral"), "at twenty to eleven every one of them is really at St. Brigid's: " + there);
            Check(e.Gather.Asked.Contains("manny"), "Father Manny among them");
            TownTo(g, 19, 13 * 60);
            Check(e.Gather.Closed && e.Gather.Came.Count >= 4, "afterwards, who came is on record: " + e.Gather.Came.Count);
            Check(Mind(g, "nadia", "You were at Ruth's funeral"), "and they remember being there");
            TownTo(g, 30, 9 * 60);
            Check(meetings == 0, "nobody meets Ruth again");
            Check(g.Town.Standings("nadia").All(l => !l.StartsWith("Ruth")), "and where Nadia stands with her is no longer a living thing");
            Check(llm.Calls.Count == 0, "none of this asked the model anything");
        }

        static void HalStillDiesOnDayNine()
        {
            var g = StarkTown(7);
            TownTo(g, 9, 5 * 60);
            Check(!g.Residents.IsDead("hal") && g.Stark.State.Events.All(e => e.Subject != "hal"), "at five on day 9 Hal is alive");
            TownTo(g, 9, 6 * 60);
            var e = g.Stark.State.Events.FirstOrDefault(x => x.Subject == "hal");
            Check(e != null && e.Written && e.Day == 9 && e.Minute == 5 * 60 + 20 && g.Residents.IsDead("hal"), "at twenty past he dies, on his day, as written");
            Check(g.Stark.State.LastGraveDay < 0 && g.Stark.State.LastEventDay < 9, "and chance is not charged for it");
            TownTo(g, 14, 0);
            Check(e != null && e.Gather != null && e.Gather.Closed && e.Gather.Day == 13 && e.Gather.Came.Count >= 3, "the town holds his funeral on day 13");
            Check(e != null && e.Kin == "gene" && Mind(g, "gene", "Hal Pruitt died"), "and his son carries it");
        }

        static void AwayAndBack()
        {
            var g = StarkTown(7);
            TownTo(g, 16, 15 * 60);
            var e = Make(g, "car_crash", "brandon", "hurt");
            Check(e != null && g.Residents.IsAway("brandon") && !g.Residents.IsDead("brandon"), "Brandon crashes and is taken to hospital");
            if (e == null) return;
            Check(g.Residents.WhereIs("brandon").Place == "county_general" && g.Residents.WhereIs("brandon").Activity.Contains("County General"), "he is at County General, out of town");
            var plan = g.Residents.TryAcceptPlan("brandon", new PlanProposal { Place = "diner", Day = "tomorrow", Time = "12:00" });
            Check(plan.Accepted == null && plan.RejectedBecause.Contains("not be in town"), "no plan can be made with someone who is not in town");
            Check(Mind(g, "brandon", "They cut you out"), "what he has in mind is his own account of it");
            int backDay = GameClock.DayOf(e.Until);
            Check(backDay >= 20 && backDay <= 27, "he is kept four to ten days: back on day " + backDay);
            TownTo(g, backDay, 9 * 60);
            Check(g.Residents.IsAway("brandon"), "the morning he is due out, he is still there at nine");
            TownTo(g, backDay, 11 * 60);
            Check(!g.Residents.IsAway("brandon") && g.Residents.WhereIs("brandon").Place != "county_general" && e.BackDay == backDay, "by eleven he is home");
            Check(g.Town.State.Log.Exists(x => x.Kind == "stark" && x.Text.Contains("home from County General")) || g.Watch.Entries.Exists(x => x.Text.Contains("home from County General")), "and the feed says so");
            string friend = g.Residents.Defs.Keys.FirstOrDefault(id => id != "brandon" && e.Knows.ContainsKey(id));
            Check(friend != null && Mind(g, friend, "came home from County General"), "people who knew know he is back");
        }

        static void LaidOffAndBurnedOut()
        {
            var g = StarkTown(7);
            TownTo(g, 16, 10 * 60);
            Check(g.Residents.WhereIs("kyle").Place == "rail_yard" && g.Residents.WhereIs("kyle").Fixed, "at ten Kyle is on the yard");
            var e = Make(g, "layoff", "kyle", null);
            Check(e != null && g.Residents.WhereIs("kyle").Place == "novak_house_door" && !g.Residents.WhereIs("kyle").Fixed, "laid off, he is at home in the middle of the day");
            string what;
            Check(g.Residents.MinutesToObligation("kyle", out what) < 0, "with nowhere he has to be");
            TownTo(g, 17, 19 * 60 + 30);
            Check(g.Residents.WhereIs("kyle").Place == "bar", "the rest of his day is as it was: the Millrace at half past seven");
            TownTo(g, 18, 10 * 60);
            Check(g.Residents.WhereIs("kyle").Place == "novak_house_door", "and the next morning he is at home again");
            string why;
            Check(g.Stark.Force("layoff", "dale", null, out why) == null || !g.Stark.Candidates(g.Stark.Def.Kind("layoff"), g.Clock.AbsMinute).Contains("dale"), "Dale owns his garage: nobody can lay him off");

            var f = StarkTown(7);
            TownTo(f, 16, 2 * 60);
            var fire = Make(f, "house_fire", "sunny", null);
            Check(fire != null && fire.Host != "" && fire.Household.Contains("priya"), "a fire at the Gills' takes Priya's home too: staying with " + (fire == null ? "" : fire.Host));
            if (fire == null) return;
            Check(f.Residents.WhereIs("sunny").Place == fire.HostPlace && f.Residents.WhereIs("priya").Place == fire.HostPlace, "father and daughter are both under the host's roof that night");
            Check(f.Residents.WhereIs("sunny").Activity.Contains("since the fire"), "and it is the fire that put them there");
            Check(f.Residents.Defs[fire.Host].Home != "gill_home_door" && f.Residents.Defs[fire.Host].IsAdult, "the host is an adult with a door of their own");
            Check(Mind(f, "priya", "There was a fire at home"), "Priya remembers it as her own fire, not as news");
            TownTo(f, 16, 12 * 60);
            Check(f.Residents.WhereIs("sunny").Place == "bodega", "Sunny still opens the shop");
            int home = GameClock.DayOf(fire.Until);
            TownTo(f, home, 23 * 60);
            Check(f.Residents.WhereIs("priya").Place == "gill_home_door" && !f.Residents.Displaced.ContainsKey("sunny") && fire.BackDay == home, "weeks later they are back in their own flat: day " + home);
        }

        static async Task TextsToTheGone()
        {
            var llm = new ScriptedLlm();
            var g = StarkTyler(5, llm);
            RunTo(g, 16, 15 * 60, true);
            Check(g.Ending == null, "Tyler is still in town on day 16");
            var e = Make(g, "sudden_death", "dale", "dies");
            Check(e != null && g.Residents.IsDead("dale"), "after the fortnight, even someone in Tyler's phone can die");
            if (e == null) return;
            int calls = llm.Calls.Count;
            var r = await g.SendText("dale", "are you ok");
            Check(r == null && llm.Calls.Count == calls, "a text to the dead is never answered, and the model is not asked");
            Check(g.Phone.Thread("dale").Messages.Last().FromPlayer, "it stays on the thread, the last thing there");
            Check(g.Housing.AskToStay("dale").Yes == false, "and nobody can stay on a dead man's floor");
        }

        static void ThePlayerHearsAndIsExpected()
        {
            // He is close to Walt: someone texts.
            var g = StarkTyler(5);
            RunTo(g, 16, 15 * 60, true);
            int journal = g.Story.State.JournalTotal;
            var e = Make(g, "sudden_death", "walt", "dies");
            if (e == null) { Check(false, "Walt dies"); return; }
            Check(!e.PlayerKnows, "Tyler was not there, and does not know yet");
            Go(g, 16, 17 * 60 + 30, g.Life.Home);
            var fresh = g.Story.Unseen(journal);
            Check(e.PlayerKnows && fresh.Exists(x => x.Kind == "text" && x.Text.Contains("Walt died")), "within a couple of hours someone who knows texts him");
            Check(fresh.Exists(x => x.Text.Contains("Walt's funeral is")), "and he is told when the funeral is");
            var goal = g.Stark.GoalFor(e.Id, "attend");
            Check(goal != null && goal.Status == "open" && g.Stark.OpenGoals().Contains(goal), "being there is asked of him");
            string kin = e.Kin;
            int warmth = g.Residents.States[kin].Warmth, trust = g.Residents.States[kin].Trust;
            Go(g, e.Gather.Day, 10 * 60 + 30, "church");
            Go(g, e.Gather.Day, 12 * 60, "bench");
            Check(e.Gather.PlayerCame && goal.Status == "met", "he goes, and it counts");
            Check(g.Residents.States[kin].Trust > trust && Knows(g, kin, "came to Walt's funeral"), "the family remembers that he came: " + kin);

            // The same, and he stays away.
            var h = StarkTyler(5);
            RunTo(h, 16, 15 * 60, true);
            var e2 = Make(h, "sudden_death", "walt", "dies");
            if (e2 == null) return;
            Go(h, 16, 17 * 60 + 30, h.Life.Home);
            int trust2 = h.Residents.States[e2.Kin].Trust;
            Go(h, e2.Gather.Day, 12 * 60, h.Life.Home);
            Check(!e2.Gather.PlayerCame && h.Stark.GoalFor(e2.Id, "attend").Status == "failed", "he does not go");
            Check(h.Residents.States[e2.Kin].Trust < trust2 && Knows(h, e2.Kin, "was not at Walt's funeral"), "and that is remembered too");

            // Someone he hardly knows: he hears it from whoever is standing next to him.
            var k = StarkTyler(5);
            RunTo(k, 16, 14 * 60 + 30, true);
            var crash = Make(k, "car_crash", "howard", "hurt");
            if (crash == null) { Check(false, "Howard crashes"); return; }
            Check(!crash.PlayerKnows, "a crash on the ramp is not something Tyler sees from the flat");
            int seen = k.Story.State.JournalTotal;
            string teller = k.Residents.Defs.Keys.First(id => id != "howard" && crash.Knows.ContainsKey(id) && k.Residents.Defs[id].IsAdult && !k.Residents.IsAway(id) && !k.Residents.IsAsleep(id, k.Clock.AbsMinute));
            k.PlayerPlace = k.Residents.WhereIs(teller).Place;
            k.Clock.AdvanceMinutes(2); k.Tick();
            Check(crash.PlayerKnows && k.Story.Unseen(seen).Exists(x => x.Text.Contains("tells you") && x.Text.Contains("Howard")), "standing where " + teller + " is, he is told");

            // And when he is there himself.
            var w = StarkTyler(5);
            RunTo(w, 16, 9 * 60, true);
            w.PlayerPlace = "rail_yard";
            int before = w.Story.State.JournalTotal;
            var yard = Make(w, "yard_accident", "kyle", "hurt");
            Check(yard != null && yard.PlayerSaw && w.Story.Unseen(before).Exists(x => x.Text.Contains("yard horn")), "at the yard when it happens, he sees it");
        }

        static void TheStormAndTheDoor()
        {
            var g = StarkTyler(5);
            RunTo(g, 16, 18 * 60, true);
            int journal = g.Story.State.JournalTotal;
            var e = Make(g, "ice_storm", null, null);
            Check(e != null && g.Story.Is("power", "out"), "the lines come down and the power is out");
            if (e == null) return;
            Check(e.Knows.Count >= g.Residents.Defs.Count - 2 && e.PlayerKnows, "nobody needs telling");
            var goal = g.Stark.GoalFor(e.Id, "check_on");
            Check(goal != null && goal.Status == "open" && g.Residents.Defs[goal.Target].Age >= 60, "someone old who thinks well of him is alone in it: " + (goal == null ? "nobody" : goal.Target));
            if (goal == null) return;
            Check(g.Story.Unseen(journal).Exists(x => x.Text.Contains(g.Residents.Defs[goal.Target].Name) && x.Text.Contains("before seven")), "and he is told it falls to him, before seven");
            int trust = g.Residents.States[goal.Target].Trust;
            Go(g, 16, 21 * 60, goal.Place);
            Check(goal.Status == "met" && g.Residents.States[goal.Target].Trust > trust && Knows(g, goal.Target, "walked through the ice"), "he goes to the door that night, and it is remembered");
            Go(g, 19, 12 * 60, g.Life.Home);
            Check(g.Story.Is("power", "on") && !g.Residents.IsAway(goal.Target), "the power comes back, and they are fine");
            Check(e.Brought.Count >= 1, "other people looked in on the old the morning after: " + string.Join(", ", e.Brought));

            var h = StarkTyler(5);
            RunTo(h, 16, 18 * 60, true);
            var e2 = Make(h, "ice_storm", null, null);
            var goal2 = e2 == null ? null : h.Stark.GoalFor(e2.Id, "check_on");
            if (goal2 == null) { Check(false, "the storm asks the same of him the second time"); return; }
            int trust2 = h.Residents.States[goal2.Target].Trust;
            Go(h, 17, 8 * 60, h.Life.Home);
            Check(goal2.Status == "failed" && h.Residents.States[goal2.Target].Trust < trust2, "he stays in, and by morning it is too late to have gone");
            Check(h.Residents.IsAway(goal2.Target) && h.Residents.WhereIs(goal2.Target).Place == "county_general", "they were found too cold to stand, and are in County General");
            Check(Told(h, "Nobody went"), "and he is told so");
            var cold = h.Stark.State.Events.Last();
            Check(cold.Kind == "exposure" && cold.Written && h.Stark.State.LastEventDay == 16, "that follows from the storm; it is not chance striking twice");
        }

        static async Task TheUnexplainedDeath()
        {
            // Nobody comes forward: the wrong one is taken.
            var g = StarkTyler(5);
            RunTo(g, 16, 22 * 60, true);
            var e = Make(g, "unexplained_death", null, null);
            Check(e != null && e.Mystery != null && e.Grave, "someone is found dead by the mill gates and nobody can say how");
            if (e == null || e.Mystery == null) return;
            var m = e.Mystery;
            var cast = new List<string> { e.Subject, m.Culprit, m.Scapegoat, m.Deputy };
            cast.AddRange(m.Witnesses);
            Check(cast.Distinct().Count() == cast.Count && m.Witnesses.Count == 2, "the dead, the one who did it, the one the town blames, the deputy and two witnesses are six different people");
            Check(cast.All(id => g.Residents.Defs[id].IsAdult), "none of them a child");
            Check(m.DeadlineDay == 23, "the deputy charges someone in a week");
            Check(Mind(g, m.Culprit, "You were with") && Mind(g, m.Culprit, "never say this"), "the one who did it knows, and is told never to say");
            Check(!g.Stark.LinesFor(m.Scapegoat).Exists(l => l.Contains("You were with")) && Mind(g, m.Scapegoat, "People are saying you"), "the one the town blames knows only that they are being blamed");
            Check(Mind(g, m.Deputy, "closed by day 23"), "the deputy has a deadline");
            Check(Mind(g, m.Witnesses[0], "do not trust Tyler enough") || g.Residents.States[m.Witnesses[0]].Trust >= 45, "a witness who does not trust Tyler keeps it back");
            foreach (var id in g.Residents.Defs.Keys)
                if (id != m.Culprit && !m.Witnesses.Contains(id))
                    Check(!g.Stark.LinesFor(id).Exists(l => l.Contains(g.Residents.Defs[m.Culprit].Name + "'s car") || l.Contains("You were with")), id + " has nothing in mind that gives it away");
            Go(g, 17, 12 * 60, "diner");
            Check(e.PlayerKnows && g.Stark.GoalFor(e.Id, "tell") != null && Told(g, "wants") && Told(g, "two of them"), "once Tyler hears, he is told what is at stake and by when");
            Go(g, 23, 10 * 60, g.Life.Home);
            Check(m.Result == "wrong" && g.Residents.IsAway(m.Scapegoat) && g.Residents.WhereIs(m.Scapegoat).Place == "county_lockup", "a week on, the deputy has charged the one the town named");
            Check(!g.Residents.IsAway(m.Culprit) && Mind(g, m.Culprit, "You let them"), "the one who did it is still in town, and knows it");
            Check(g.Stark.GoalFor(e.Id, "tell").Status == "failed" && Told(g, "still in town"), "Tyler is told how it came out");

            // He earns what the witnesses saw, and takes it to the deputy.
            var llm = new ScriptedLlm();
            var h = StarkTyler(5, llm);
            RunTo(h, 16, 22 * 60, true);
            var e2 = Make(h, "unexplained_death", null, null);
            if (e2 == null || e2.Mystery == null) { Check(false, "the same death the second time"); return; }
            var m2 = e2.Mystery;
            Check(m2.Culprit == m.Culprit && m2.Scapegoat == m.Scapegoat && m2.Witnesses.SequenceEqual(m.Witnesses) && e2.Subject == e.Subject, "the same seed casts the same people");
            Go(h, 17, 12 * 60, "diner");
            string w1 = m2.Witnesses[0], w2 = m2.Witnesses[1];
            h.Residents.States[w1].Trust = 40; h.Residents.States[w2].Trust = 40;
            h.Residents.States[w1].LastTalkAbs = h.Clock.AbsMinute;
            h.Clock.AdvanceMinutes(1); h.Tick();
            Check(m2.Held.Count == 0 && m2.Hinted.Contains(w1) && Told(h, "Not yet"), "talking to a witness who does not trust him gets a look and nothing else");
            Check(h.Story.OpenChoices(m2.Deputy).Count == 0, "and he has nothing to take to the deputy");

            h.Residents.States[w1].Trust = 50;
            Check(Mind(h, w1, "you tell Tyler what you saw"), "with enough trust, the witness's prompt has them tell him");
            llm.Replies.Enqueue(Reply("I saw a car. I should not be saying this."));
            await h.Conversation.Begin(w1);
            h.Clock.AdvanceMinutes(1); h.Tick();
            llm.Replies.Enqueue(Sum);
            await h.Conversation.End("goodbye");
            Check(m2.Held.Contains(w1) && Told(h, h.Residents.Defs[m2.Culprit].Name + "'s car was pulled up by the mill gates"), "after they talk, the game writes down for Tyler what the witness saw");
            Check(Mind(h, w1, "You have told Tyler"), "and the witness knows they have said it");
            var open = h.Story.OpenChoices(m2.Deputy);
            Check(open.Count == 1 && open[0].About.Contains("mill gates"), "now there is something open between Tyler and the deputy");
            string choice = open.Count == 1 ? open[0].Id : "";
            Check(h.Conversation.BuildSystemPrompt(m2.Deputy).Contains(choice), "and her prompt carries it, with its answers");

            llm.Replies.Enqueue(Reply("Go on.", "\"" + choice + "\":\"told\""));
            var r = await h.Conversation.Begin(m2.Deputy);
            llm.Replies.Enqueue(Sum);
            await h.Conversation.End("goodbye");
            h.Clock.AdvanceMinutes(1); h.Tick();
            Check(r.Settled.Count == 1 && m2.ToldCount == 1, "he tells her, in a real conversation, and the game counts one witness's word");
            Check(Mind(h, m2.Deputy, "what 1 of the witnesses saw"), "she knows what she has, and that it is not enough");

            h.Residents.States[w2].Trust = 60;
            h.Residents.States[w2].LastTalkAbs = h.Clock.AbsMinute;
            h.Clock.AdvanceMinutes(1); h.Tick();
            Check(m2.Held.Count == 2 && h.Story.OpenChoices(m2.Deputy).Count == 1, "the second witness tells him, and the question with the deputy is open again");
            string rejected;
            string choice2 = h.Story.OpenChoices(m2.Deputy)[0].Id;
            Check(h.Story.Settle(choice2, "told", m2.Deputy, out rejected) != null, "he tells her the rest");
            h.Clock.AdvanceMinutes(1); h.Tick();
            Check(m2.ToldCount == 2, "two witnesses' word");

            string near = h.Residents.Defs.Keys.FirstOrDefault(id => h.Stark.Tie(id, m2.Culprit) >= h.Stark.Def.NearAbove && id != m2.Deputy);
            int nearWarmth = near == null ? 0 : h.Residents.States[near].Warmth;
            int scapeTrust = h.Residents.States[m2.Scapegoat].Trust;
            Go(h, 23, 10 * 60, h.Life.Home);
            Check(m2.Result == "right" && h.Residents.IsAway(m2.Culprit) && !h.Residents.IsAway(m2.Scapegoat), "on the day, it is the one who did it that the county car comes for");
            Check(h.Stark.GoalFor(e2.Id, "tell").Status == "met", "the goal is met");
            Check(h.Residents.States[m2.Scapegoat].Trust > scapeTrust && Knows(h, m2.Scapegoat, "went to the deputy"), "the one the town had blamed knows who did that for them");
            if (near != null) Check(h.Residents.States[near].Warmth < nearWarmth && Knows(h, near, "went to the deputy"), "and it is not free: " + near + ", who loved the one taken, knows too");
            Check(h.Story.OpenChoices(m2.Deputy).Count == 0, "nothing is left open with the deputy");
        }

        static void StarkSaves()
        {
            string path = Path.Combine(Path.GetTempPath(), "nf-stark-" + Guid.NewGuid().ToString("N") + ".json");
            var a = StarkTyler(9, null, path);
            RunTo(a, 16, 22 * 60, true);
            Make(a, "unexplained_death", null, null);
            Go(a, 17, 9 * 60, a.Life.Home);
            Make(a, "car_crash", "howard", "hurt");
            Make(a, "layoff", "kyle", null);
            Go(a, 18, 9 * 60, a.Life.Home);
            a.Save();

            var b = StarkTyler(1234, null, path);
            Check(b.TryLoadSave(), "a save taken in the middle of three chains loads");
            b.Stark.Enabled = true;
            Check(b.Town.State.Seed == a.Town.State.Seed, "the seed comes back with it");
            foreach (var id in a.Residents.Defs.Keys)
                if (a.Residents.WhereIs(id).Place != b.Residents.WhereIs(id).Place) { Check(false, id + " is somewhere else after loading: " + b.Residents.WhereIs(id).Place); break; }
            Check(a.Residents.Away.Count == b.Residents.Away.Count && a.Residents.OutOfWork.Count == b.Residents.OutOfWork.Count && b.Residents.Away.Count >= 2,
                "the dead, the hurt and the laid off are where they were: " + b.Residents.Away.Count + " away, " + b.Residents.OutOfWork.Count + " out of work");
            Go(a, 26, 12 * 60, a.Life.Home);
            Go(b, 26, 12 * 60, b.Life.Home);
            Check(Json.Write(a.Stark.State) == Json.Write(b.Stark.State), "played on a week, the loaded game and the unbroken one agree on every stark event and what followed");
            Check(Json.Write(a.Town.State.Feels) == Json.Write(b.Town.State.Feels), "and on what everyone feels about everyone");
            Check(a.Stark.State.Events.Exists(e => e.Mystery != null && e.Mystery.Result == "wrong"), "the unexplained death came to its verdict in both");
            File.Delete(path);

            // A save from before stark events existed picks up from today.
            var old = StarkTown(7);
            TownTo(old, 30, 0);
            old.Stark.Restore(null);
            Check(old.Stark.State.Events.Count == 0 && old.Stark.State.ResolvedDay == 30 && old.Residents.Away.Count == 0, "an old save starts clean on the day it is loaded: nothing is made to have happened already");
        }

        /// <summary>The aftermath the 3D town draws: what is where, and until when, with no graphics loaded.</summary>
        static void WhatIsLeftToSee()
        {
            // A fire: boards on the door for as long as the household is out of it.
            var f = StarkTown(7);
            TownTo(f, 16, 2 * 60);
            Check(f.Stark.Marks().Count == 0 || f.Stark.Marks().All(m => m.Event == 1), "before anything by chance, nothing is left in the town but Hal's");
            var fire = Make(f, "house_fire", "sunny", null);
            if (fire == null) { Check(false, "the Gills' fire"); return; }
            var boards = f.Stark.Marks().FirstOrDefault(m => m.Event == fire.Id);
            Check(boards != null && boards.Prop == "boarded_door" && boards.Place == "gill_home_door", "the Gills' door is boarded");
            int home = GameClock.DayOf(fire.Until);
            TownTo(f, home - 1, 12 * 60);
            Check(f.Stark.Marks().Exists(m => m.Event == fire.Id && m.Prop == "boarded_door"), "and stays boarded for the weeks they are away");
            TownTo(f, home, 23 * 60);
            Check(!f.Stark.Marks().Exists(m => m.Event == fire.Id), "the boards come down the day they move back");

            // A death: flowers on the step for a week, a wreath at the church on the day.
            var g = StarkTown(7);
            TownTo(g, 16, 9 * 60);
            var e = Make(g, "sudden_death", "ruth", "dies");
            if (e == null) { Check(false, "Ruth dies"); return; }
            string ruthHome = g.Residents.Defs["ruth"].Home;
            Check(g.Stark.Marks().Exists(m => m.Event == e.Id && m.Prop == "flowers" && m.Place == ruthHome), "flowers at Ruth's door the same day");
            Check(!g.Stark.Marks().Exists(m => m.Event == e.Id && m.Prop == "wreath"), "no wreath before there is a funeral to hang it for");
            TownTo(g, e.Day + 2, 0);
            TownTo(g, e.Gather == null ? e.Day + 6 : e.Gather.Day, 11 * 60);
            Check(e.Gather != null && g.Stark.Marks().Exists(m => m.Event == e.Id && m.Prop == "wreath" && m.Place == e.Gather.Place), "on the day there is a wreath where the funeral is");
            if (e.Gather == null) return;
            TownTo(g, e.Gather.Day + 1, 60);
            Check(!g.Stark.Marks().Exists(m => m.Event == e.Id && m.Prop == "wreath"), "and it is gone the morning after");
            TownTo(g, e.Day + 7, 12 * 60);
            Check(!g.Stark.Marks().Exists(m => m.Event == e.Id), "a week on the flowers have gone too");

            // The ice storm: the whole town dark until the power is back.
            var s = StarkTown(7);
            TownTo(s, 16, 18 * 60);
            Check(!s.Stark.PowerOut(s.Clock.AbsMinute), "an ordinary evening has its lights");
            var storm = Make(s, "ice_storm", null, null);
            if (storm == null) { Check(false, "the storm"); return; }
            Check(s.Stark.PowerOut(s.Clock.AbsMinute) && s.Stark.Marks().Exists(m => m.Prop == "power_out" && m.Place == ""), "with the lines down the town is dark");
            TownTo(s, GameClock.DayOf(storm.Until) + 1, 0);
            Check(!s.Stark.PowerOut(s.Clock.AbsMinute), "and lit again when the power is back");

            // The player walks up to it: told once what they are looking at.
            var t = StarkTyler(5);
            RunTo(t, 16, 14 * 60 + 30, true);
            var crash = Make(t, "car_crash", "howard", "hurt");
            if (crash == null) { Check(false, "Howard crashes"); return; }
            int seen = t.Story.State.JournalTotal;
            t.PlayerPlace = crash.Place;
            t.Clock.AdvanceMinutes(2); t.Tick();
            Check(t.Story.Unseen(seen).Count(x => x.Text.Contains("Glass in the gutter")) == 1, "standing on the ramp, Tyler sees the glass and the scrape");
            t.Clock.AdvanceMinutes(30); t.Tick();
            Check(t.Story.Unseen(seen).Count(x => x.Text.Contains("Glass in the gutter")) == 1, "and is not told twice");
            Check(!crash.PlayerKnows || t.Story.Unseen(seen).Exists(x => x.Text.Contains("Howard")), "seeing glass is not the same as knowing whose it was, unless somebody says");
        }

        static async Task NoModelCalls()
        {
            var llm = new ScriptedLlm();
            var g = StarkTown(11, llm);
            TownTo(g, 60, 0);
            Check(g.Stark.State.Events.Count >= 3 && llm.Calls.Count == 0, "two months of stark events and their aftermath, and the model was never asked: " + g.Stark.State.Events.Count + " events");
            // The only place the model meets a stark event is a prompt, when the player talks to someone who knows.
            var e = Make(g, "car_crash", "howard", "shaken");
            if (e == null) { Check(false, "Howard puts the car in the barrier"); return; }
            string knower = e.Knows.Keys.First(id => id != "howard" && !g.Residents.IsAway(id) && g.Stark.LinesFor(id).Count > 0);
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin(knower);
            Check(llm.Calls.Count == 1 && llm.Calls[0].Any(msg => msg.Content.Contains(g.Stark.Def.NewsHeading)), "talking to someone who knows is where it reaches the model, as facts to voice");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
        }
    }
}
