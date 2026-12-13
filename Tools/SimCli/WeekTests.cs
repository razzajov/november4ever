using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>
    /// Milestone 2, the whole fortnight: Tuesday to Sunday and the second week of Tyler's life.
    /// The two "done when" tests are here in full: Monday's choices visibly change Friday, and a
    /// save taken on any day of the fortnight loses nothing.
    /// </summary>
    static partial class Tests
    {
        static async Task Fortnight()
        {
            FortnightIsWritten();
            EveryDayHasSomethingInIt();
            MondayVisiblyChangesFriday();
            TheFirstWeekend();
            TheSecondMonday();
            TheTestInCorbinFalls();
            WaltOnTheStairs();
            TheHospital();
            TheDeposit();
            await SaveOnAnyDay();
        }

        // ---- Helpers ----

        static bool Settle(GameSession g, string choice, string option, string with)
        {
            string rejected;
            return g.Story.Settle(choice, option, with, out rejected) != null;
        }

        /// <summary>What the player was told on one day, oldest first.</summary>
        static List<string> ToldOn(GameSession g, int day)
        {
            var list = new List<string>();
            foreach (var e in g.Story.State.Journal) if (e.Day == day) list.Add(e.Text);
            return list;
        }

        static bool ToldOn(GameSession g, int day, string part)
        {
            return ToldOn(g, day).Exists(t => t.Contains(part));
        }

        /// <summary>Monday's three answers, given at once, and Cody's money handed over on time when asked for.</summary>
        static GameSession Monday(string thursday, string rent, string cody, bool payCody = true)
        {
            var g = Tyler(new ScriptedLlm());
            if (thursday != null) Settle(g, "thursday", thursday, "rick");
            if (rent != null) Settle(g, "rent", rent, "deb");
            if (cody != null) Settle(g, "cody_money", cody, "cody");
            if (payCody)
            {
                RunTo(g, 3, 5 * 60 + 20, true);
                g.Economy.Pay("cody_trip", 2500, true);
            }
            return g;
        }

        // ---- The file itself ----

        static void FortnightIsWritten()
        {
            var g = Tyler(new ScriptedLlm());
            var life = g.Life;
            var bad = new List<string>();

            var options = new Dictionary<string, List<string>>();
            foreach (var c in life.Choices) options[c.Id] = c.Options.Select(o => o.Id).ToList();

            Action<string, string> local = (where, id) =>
            {
                if (!string.IsNullOrEmpty(id) && !g.Residents.Defs.ContainsKey(id)) bad.Add(where + ": no local '" + id + "'");
            };
            Action<string, string> place = (where, id) =>
            {
                if (!string.IsNullOrEmpty(id) && g.World.Place(id) == null) bad.Add(where + ": no place '" + id + "'");
            };
            // A condition on a choice has to name one of its answers, or it can never hold.
            Action<string, List<string>> conditions = (where, list) =>
            {
                if (list == null) return;
                foreach (var raw in list)
                {
                    string c = raw.Trim();
                    int ne = c.IndexOf("!=", StringComparison.Ordinal), eq = c.IndexOf('=');
                    if (ne <= 0 && eq <= 0) continue;
                    string flag = (ne > 0 ? c.Substring(0, ne) : c.Substring(0, eq)).Trim();
                    string value = (ne > 0 ? c.Substring(ne + 2) : c.Substring(eq + 1)).Trim();
                    List<string> answers;
                    if (options.TryGetValue(flag, out answers) && !answers.Contains(value)) bad.Add(where + ": '" + value + "' is not an answer to '" + flag + "'");
                }
            };
            Action<string, List<EffectDef>> effects = null;
            effects = (where, list) =>
            {
                if (list == null) return;
                foreach (var e in list)
                {
                    conditions(where, e.If);
                    local(where, e.Local);
                    if (e.Text != null) local(where + " text", e.Text.From);
                    if (e.Appointment != null) { local(where + " appointment", e.Appointment.Local); place(where + " appointment", e.Appointment.Place); }
                    if (!string.IsNullOrEmpty(e.Fact) && string.IsNullOrEmpty(e.Local)) bad.Add(where + ": a fact with nobody to remember it");
                    // A local keeps a fact to 220 characters, so a longer one loses its ending.
                    if (!string.IsNullOrEmpty(e.Fact) && e.Fact.Length > 220) bad.Add(where + ": a fact of " + e.Fact.Length + " characters, which would be cut short");
                }
            };

            foreach (var ev in life.Calendar)
            {
                string where = "event " + ev.Id;
                conditions(where, ev.If);
                if (ev.At != null) foreach (var p in ev.At) place(where, p);
                effects(where, ev.Effects); effects(where, ev.IfThere); effects(where, ev.IfNotThere);
                if ((ev.IfThere.Count > 0 || ev.IfNotThere.Count > 0) && (ev.At == null || ev.At.Count == 0)) bad.Add(where + ": if_there with no place");
            }
            foreach (var t in life.Texts) { conditions("text " + t.Id, t.If); local("text " + t.Id, t.From); }
            foreach (var c in life.Choices)
            {
                conditions("choice " + c.Id, c.If);
                local("choice " + c.Id, c.With);
                foreach (var o in c.Options) effects("choice " + c.Id + "." + o.Id, o.Effects);
                if (c.ByDay > 0 && GameClock.Abs(c.OpensDay, TimeUtil.ParseHm(c.OpensTime)) >= GameClock.Abs(c.ByDay, TimeUtil.ParseHm(c.ByTime))) bad.Add("choice " + c.Id + " closes before it opens");
            }
            foreach (var d in life.Owed)
            {
                conditions("owed " + d.Id, d.If);
                local("owed " + d.Id, d.To);
                effects("owed " + d.Id, d.OnPaid); effects("owed " + d.Id, d.OnMissed);
            }
            foreach (var t in life.Things)
            {
                conditions("thing " + t.Id, t.If);
                place("thing " + t.Id, t.Place);
                foreach (var a in t.Actions) { conditions("thing " + t.Id + "." + a.Id, a.If); effects("thing " + t.Id + "." + a.Id, a.Effects); }
            }
            foreach (var a in life.Appointments) local("appointment", a.Local);
            foreach (var ch in life.Job.Changes) conditions("shift change day " + ch.Day, ch.If);
            foreach (var r in life.Replaces)
            {
                int dot = r.IndexOf('.');
                string who = dot < 0 ? r : r.Substring(0, dot), beat = dot < 0 ? "" : r.Substring(dot + 1);
                LocalDef def;
                if (!g.Residents.Defs.TryGetValue(who, out def) || !def.Story.Exists(b => b.Id == beat)) bad.Add("replaces '" + r + "', which is not a beat in any local's file");
            }
            foreach (var kv in life.InnerVoice) local("inner voice", kv.Key);

            Check(bad.Count == 0, "everything Tyler's file names exists: every local, place, answer and replaced beat" + (bad.Count == 0 ? "" : ": " + string.Join("; ", bad.Take(8))));

            var perDay = new int[15];
            foreach (var ev in life.Calendar) if (ev.Day >= 1 && ev.Day <= 14) perDay[ev.Day]++;
            var thin = new List<string>();
            for (int day = 2; day <= 14; day++) if (perDay[day] < 3) thin.Add("day " + day + " has " + perDay[day]);
            Check(thin.Count == 0, "every day from Tuesday to the second Sunday has at least three events written" + (thin.Count == 0 ? "" : ": " + string.Join(", ", thin)));
            Check(life.Calendar.Exists(e => e.Id == "bus_910" && e.Day == 10), "the Corbin Falls test is on day 10");
            Check(life.Calendar.Exists(e => e.Id == "walt_stairs" && e.Day == 12), "Walt on the stairs is on day 12");
            var deposit = life.Owed.Find(d => d.Id == "deposit");
            Check(deposit != null && deposit.Day == 14 && deposit.Amount == 300, "the 300 dollar deposit is due on day 14");
        }

        static void EveryDayHasSomethingInIt()
        {
            // The quietest fortnight there is: he works every shift, answers nobody and goes nowhere.
            var g = Tyler(new ScriptedLlm());
            var quiet = new List<string>();
            for (int day = 1; day <= 14; day++)
            {
                RunTo(g, day, 23 * 60 + 30, true);
                int told = ToldOn(g, day).Count;
                if (told < 2) quiet.Add("day " + day + ": " + told);
            }
            Check(quiet.Count == 0, "even saying nothing to anyone, every one of the fourteen days tells him something" + (quiet.Count == 0 ? "" : ": " + string.Join(", ", quiet)));
            Check(g.Story.Is("ged", "missed") && g.Story.Is("missed.deposit", "yes") && g.Story.Is("knows_ray", "text"), "that fortnight ends with the test not sat, the deposit gone, and the news about his father by text");
            Check(g.Economy.Shift(14) != null && g.Economy.Shift(14).Status == "worked" && g.Story.Flag("payday.12") != null, "the second week has its shifts and its payday");
            Check(g.Story.State.Fired.Count(f => f.StartsWith("event.")) == g.Life.Calendar.Count, "and every event on the calendar has had its turn");
        }

        // ---- Done when: Monday's choices visibly change Friday ----

        static void MondayVisiblyChangesFriday()
        {
            var yes = Monday("yes", "yes", "promise");
            var no = Monday("no", "no", "truth");
            var broke = Monday("yes", "yes", "promise", false);
            foreach (var g in new[] { yes, no, broke }) RunTo(g, 5, 23 * 60 + 30, true);

            Check(ToldOn(yes, 5, "Thursday's in there") && ToldOn(no, 5, "since you said no on Monday"), "on Friday the pay envelope comes across the pass differently for a yes and a no to Rick");
            Check(ToldOn(yes, 5, "has been Mum's since you said yes on Monday") && ToldOn(no, 5, "You told Mum no on Monday"), "Friday's pay is already spoken for if he promised Deb the rent on Monday");
            Check(ToldOn(yes, 5, "You said, and then you did") && ToldOn(no, 5, "You said you might not") && ToldOn(broke, 5, "It's fine"), "and Cody on Friday night is the promise kept, the truth told, or the promise broken");
            var onlyYes = ToldOn(yes, 5).Where(t => !ToldOn(no, 5).Contains(t)).ToList();
            var onlyNo = ToldOn(no, 5).Where(t => !ToldOn(yes, 5).Contains(t)).ToList();
            Check(onlyYes.Count >= 5 && onlyNo.Count >= 4, "the two Fridays read differently on the screen: " + onlyYes.Count + " lines only one sees, " + onlyNo.Count + " only the other");
            Check(yes.Economy.Cents != no.Economy.Cents && yes.Economy.DueAbs(yes.Economy.DueDef("deb_rent")) != no.Economy.DueAbs(no.Economy.DueDef("deb_rent")), "with different money in hand and the rent wanted on different days");
            Check(broke.Residents.States["cody"].Trust < yes.Residents.States["cody"].Trust - 25, "a promise to Cody broken on Wednesday is still there on Friday");

            // It keeps going: Monday reaches the second Thursday and the second Sunday.
            foreach (var g in new[] { yes, no }) RunTo(g, 11, 9 * 60, true);
            Check(!ToldOn(yes, 11, "no shift") && ToldOn(no, 11, "no shift"), "the second Thursday is a shift for the one who said yes and an empty flat for the one who said no");
        }

        // ---- The rest of week one ----

        static void TheFirstWeekend()
        {
            // The socket set on Tuesday decides whether the Corolla runs on Saturday.
            var with = Tyler(new ScriptedLlm());
            var without = Tyler(new ScriptedLlm());
            foreach (var g in new[] { with, without })
            {
                RunTo(g, 2, 11 * 60 + 35, true);
                if (g == with) Check(Settle(g, "socket_set", "taken", "walt") && g.Story.Is("has_sockets", "yes"), "on Tuesday Walt can give him the socket set");
                RunTo(g, 6, 9 * 60, true);
                Check(g.Story.ThingsAt("flats_tyler_door").Find(t => t.Id == "corolla") == null, "the Corolla is only a job once he has the switch");
                g.Story.Act("switch", "tab");
            }
            Check(with.Story.Act("corolla", "fit") && with.Story.Is("car", "runs") && Knows(with, "dale", "Jonah called it"), "with Walt's sockets the Corolla runs on Saturday, and Dale hears");
            Check(!without.Story.Act("corolla", "fit") && without.Story.Act("corolla", "try") && without.Story.Is("car", "stuck"), "without them the last bolt rounds");

            // Devon's thirtieth: making Marcus name a time.
            int trust = with.Residents.States["cody"].Trust;
            Go(with, 6, 19 * 60 + 5, "flats_marcus_door");
            Check(ToldOn(with, 6, "The duplex is loud") && Knows(with, "marcus", "brought Cody"), "going to Devon's thirtieth with Cody is noticed");
            Check(Settle(with, "engine", "named", "marcus") && with.Residents.WhereIs("cody", GameClock.Abs(7, 9 * 60 + 10)).Place == "rail_yard_gate", "pinning Marcus down puts Cody at the yard gate on Sunday at nine");
            RunTo(with, 7, 15 * 60 + 5, true);
            Check(Knows(with, "cody", "horn cord") && ToldOn(with, 7, "TWELVE YARDS") && with.Residents.States["cody"].Trust > trust + 8, "and he comes home with it in capital letters");
            RunTo(without, 7, 15 * 60 + 5, true);
            Check(without.Story.Is("engine", "soon") && Knows(without, "cody", "Soon is not a time") && !ToldOn(without, 7, "TWELVE YARDS"), "left alone, Marcus says soon, and there is no ride");

            // Sunday's drawer decides Monday's slip, and whether Rick can be told anything.
            Check(Settle(with, "till", "october", "rick"), "on Sunday afternoon he can tell Rick about October");
            foreach (var g in new[] { with, without }) RunTo(g, 8, 6 * 60 + 15, true);
            Check(ToldOn(with, 8, "Sorry, kid") && ToldOn(without, 8, "Nothing is said"), "the egg man's slip turns up on Monday, and Rick says sorry only to the one who spoke");
            Check(with.Story.OpenChoices("rick").Exists(c => c.Id == "course_rick") && !without.Story.OpenChoices("rick").Exists(c => c.Id == "course_rick"), "having said nothing about the drawer, he has nothing open with Rick about January");
        }

        static void TheSecondMonday()
        {
            var g = Tyler(new ScriptedLlm());
            var h = Tyler(new ScriptedLlm());
            RunTo(g, 8, 7 * 60 + 25, true);
            RunTo(h, 8, 7 * 60 + 25, true);
            Check(g.Story.ThingsAt("diner").Exists(t => t.Id == "candle"), "on Deb's birthday there are fries at the pass while she is at the counter");
            int warmth = g.Residents.States["deb"].Warmth;
            Check(g.Story.Act("candle", "take_out") && g.Story.Is("birthday", "remembered") && g.Residents.States["deb"].Warmth == warmth + 5, "taking them out with a candle in is the real laugh");
            foreach (var s in new[] { g, h }) RunTo(s, 8, 22 * 60 + 5, true);
            Check(!ToldOn(g, 8, "It was Mum's birthday") && ToldOn(h, 8, "It was Mum's birthday") && Knows(h, "deb", "Tyler forgot"), "forgetting it is ten at night and a card on the fridge");
            Check(!h.Story.ThingsAt("diner").Exists(t => t.Id == "candle"), "and the fries are gone with her");

            // Elena's interview, if he told her to go on the first Thursday.
            var went = Tyler(new ScriptedLlm());
            RunTo(went, 4, 14 * 60 + 30, true);
            Settle(went, "elena_job", "go", "elena");
            RunTo(went, 8, 14 * 60 + 30, true);
            Check(went.Residents.WhereIs("elena", GameClock.Abs(8, 11 * 60)).Place == "corbin_falls", "having said yes, Elena is away at the interview on the second Monday");
            Go(went, 8, 15 * 60 + 5, "flats_elena_door");
            Check(Knows(went, "walt", "sat with me without being asked") && ToldOn(went, 8, "cribbage board"), "and sitting with Walt that afternoon is what he remembers");
            Check(!Knows(went, "elena", "Tyler did not come on Monday"), "with no tutoring to miss");
        }

        // ---- Week two's fixed beats ----

        /// <summary>A fortnight up to the morning of the test. With practice, he was at the back table on the first Thursday.</summary>
        static GameSession ToTestMorning(bool practice, string wednesday, bool payCody)
        {
            var g = Tyler(new ScriptedLlm());
            if (payCody) { RunTo(g, 3, 5 * 60 + 20, true); g.Economy.Pay("cody_trip", 2500, true); }
            RunTo(g, 4, 14 * 60 + 30, true);
            if (practice) Go(g, 4, 15 * 60 + 5, "library_table");
            RunTo(g, 8, 6 * 60 + 30, true);
            if (wednesday != null) Settle(g, "wednesday", wednesday, "rick");
            RunTo(g, 10, 5 * 60 + 10, true);
            return g;
        }

        static void TheTestInCorbinFalls()
        {
            // Asked for the day, sat the practice test, paid for Cody's trip.
            var pass = ToTestMorning(true, "off", true);
            int f, t;
            Check(!pass.Economy.ShiftOn(10, out f, out t) && ToldOn(pass, 10, "Rick gave you the day"), "asking Rick for Wednesday takes the shift off the rota");
            Go(pass, 10, 9 * 60 + 15, "bus_stop");
            Check(pass.Story.Is("ged", "sitting") && ToldOn(pass, 10, "Good luck with whatever it is") && ToldOn(pass, 10, "pressed penny"), "he is on the 9:10 with Cody's penny in his pocket");
            Go(pass, 10, 16 * 60 + 30, "corbin_falls");
            Check(pass.Story.Is("ged", "passed") && ToldOn(pass, 10, "Congratulations") && Knows(pass, "elena", "passed the GED"), "having sat the practice test, he passes all five");
            Check(ToldOn(pass, 10, "does not slow down") && Knows(pass, "sam", "Ray Brandt was standing in the Corbin Falls shelter"), "on the way back Sam drives past a man at the shelter, and only Sam knows who");
            Check(pass.Story.Flag("knows_ray") == null, "Tyler still does not know where his father is");
            RunTo(pass, 10, 17 * 60 + 30, false);
            Check(LastFrom(pass, "elena") == "Well?" && pass.Story.Flag("shift.10") == null, "Elena asks, and no shift was missed");

            // Said yes to Rick on Monday, so no practice test; never asked for the day; went anyway.
            var maths = ToTestMorning(false, null, false);
            int trust = maths.Residents.States["rick"].Trust;
            Check(maths.Economy.ShiftOn(10, out f, out t) && ToldOn(maths, 10, "you cannot be at both"), "not having asked, Wednesday is a shift and a bus at once");
            Go(maths, 10, 9 * 60 + 15, "bus_stop");
            Check(!ToldOn(maths, 10, "pressed penny"), "there is no penny if the trip was never paid");
            Go(maths, 10, 16 * 60 + 30, "corbin_falls");
            Check(maths.Story.Is("ged", "maths") && ToldOn(maths, 10, "fourteenth of January"), "without the practice test he is two short on maths and has to retake it in January");
            Check(maths.Story.Is("shift.10", "missed") && maths.Residents.States["rick"].Trust == trust - 10, "and the shift he walked past is a no-show to Rick");

            // Stayed on the fryer.
            var stayed = ToTestMorning(true, null, true);
            RunTo(stayed, 10, 12 * 60 + 15, true);
            Check(stayed.Story.Is("ged", "missed") && ToldOn(stayed, 10, "pulls out without you") && LastFrom(stayed, "elena").Contains("You were not there"), "staying at work, the bus goes without him and Elena hears from the test centre");
            Check(stayed.Economy.Shift(10).Status == "working" && !ToldOn(stayed, 10, "does not slow down"), "he is still on the clock, and never sees the shelter");
        }

        static void WaltOnTheStairs()
        {
            // Nobody has told him. He carries the shopping up on Friday.
            var stairs = Tyler(new ScriptedLlm());
            RunTo(stairs, 12, 17 * 60, true);
            Check(LastFrom(stairs, "elena").Contains("carry Dad's shopping") && stairs.Residents.WhereIs("walt", GameClock.Abs(12, 17 * 60 + 30)).Place == "flats_elena_door", "Elena asks him to carry the shopping up, and Walt is waiting");
            Check(stairs.Story.OpenChoices("deb").Find(c => c.Id == "ask_deb") == null, "there is nothing to ask Deb about yet");
            int elena = stairs.Residents.States["elena"].Trust;
            Go(stairs, 12, 17 * 60 + 35, "flats_elena_door");
            Check(stairs.Story.Is("knows_ray", "stairs") && ToldOn(stairs, 12, "in the wrong order") && Knows(stairs, "walt", "I did it badly"), "on day 12 Walt tells him on the stairs, badly");
            Check(stairs.Residents.States["elena"].Trust == elena - 6 && Knows(stairs, "elena", "before I had"), "and it lands on Elena");
            Check(stairs.Story.OpenChoices("deb").Exists(c => c.Id == "ask_deb"), "now he can ask his mother");
            int deb = stairs.Residents.States["deb"].Trust;
            Check(Settle(stairs, "ask_deb", "trucks", "deb") && stairs.Residents.States["deb"].Trust == deb - 12 && Knows(stairs, "cody", "the word 'trucks'"), "the truck story one more time costs her, and Cody hears it through the wall");
            Go(stairs, 12, 21 * 60 + 5, "flats_marcus_door");
            Check(Knows(stairs, "marcus", "gave him coffee and the couch") && ToldOn(stairs, 12, "before you have knocked twice"), "and Marcus's door is where he goes");
            RunTo(stairs, 13, 12 * 60 + 5, false);
            Check(!LastFrom(stairs, "elena").Contains("doing it badly first"), "Elena does not also have to say it");

            // Elena told him herself, sitting down.
            var told = Tyler(new ScriptedLlm());
            RunTo(told, 6, 18 * 60, true);
            Check(!Settle(told, "ray_elena", "told", "elena"), "before the card comes there is nothing for Elena to tell");
            RunTo(told, 9, 15 * 60, true);
            Check(Settle(told, "ray_elena", "told", "elena") && told.Story.Is("knows_ray", "elena"), "after it comes, she can tell him gently");
            RunTo(told, 12, 17 * 60, true);
            Go(told, 12, 17 * 60 + 35, "flats_elena_door");
            Check(told.Story.Is("knows_ray", "elena") && !ToldOn(told, 12, "in the wrong order") && !Knows(told, "walt", "I did it badly"), "and then Walt has nothing to say on the stairs");

            // Never there: it still reaches him.
            var away = Tyler(new ScriptedLlm());
            RunTo(away, 13, 12 * 60 + 5, true);
            Check(away.Story.Is("knows_ray", "text") && LastFrom(away, "elena").Contains("Your father is in Corbin Falls"), "if he is never on those stairs, Elena says it by text on Saturday");
        }

        static void TheHospital()
        {
            // The notice went unmentioned: she cancels the hospital and faints on the round.
            var hidden = Tyler(new ScriptedLlm());
            RunTo(hidden, 5, 15 * 60 + 5, true);
            Check(hidden.Story.Is("saw_notice", "yes") && hidden.Story.OpenChoices("deb").Exists(c => c.Id == "notice"), "home at three on Friday, he sees the notice, and it is something he can raise with Deb");
            var told = Tyler(new ScriptedLlm());
            RunTo(told, 5, 15 * 60 + 5, true);
            Check(Settle(told, "notice", "told", "deb") && Knows(told, "deb", "keeping the hospital appointment"), "telling her he saw it is their first real conversation in a year");
            foreach (var g in new[] { hidden, told }) RunTo(g, 10, 8 * 60, true);
            Check(told.Residents.WhereIs("deb", GameClock.Abs(10, 11 * 60)).Place == "corbin_falls" && hidden.Residents.WhereIs("deb", GameClock.Abs(10, 11 * 60)).Place != "corbin_falls", "so she is in Corbin Falls on the Wednesday, and otherwise is not");
            foreach (var g in new[] { hidden, told }) RunTo(g, 13, 5 * 60 + 5, true);

            Check(hidden.Story.Is("notice", "hidden") && hidden.Story.Is("deb_hospital", "yes") && LastFrom(hidden, "dani").Contains("she fainted on the round"), "unmentioned, Deb cancels the hospital and Dani rings on Saturday at five");
            Check(told.Story.Flag("deb_hospital") == null && told.Phone.Thread("dani") == null, "told on Friday, she kept the appointment and nobody rings");
            Check(hidden.Residents.WhereIs("deb", GameClock.Abs(13, 9 * 60)).Place == "corbin_falls" && hidden.Residents.WhereIs("cody", GameClock.Abs(13, 9 * 60)).Place == "flats_elena_door", "on Saturday she is in the hospital and Cody is at Walt's");
            int trust = hidden.Residents.States["deb"].Trust;
            Go(hidden, 13, 7 * 60 + 35, "bus_stop");
            Check(hidden.Residents.States["deb"].Trust == trust + 8 && ToldOn(hidden, 13, "I was going to tell you"), "getting on the first bus is being there");
            RunTo(told, 13, 10 * 60 + 5, false);
            Check(told.Story.Is("knows_anaemia", "yes") && ToldOn(told, 13, "It has a name, and a bill"), "either way the tiredness has a name by Saturday");
        }

        /// <summary>The fortnight up to the last Sunday morning, with the first week played the way the arguments say.</summary>
        static GameSession ToLastSunday(string rent, bool payRent, bool tellDeb, string till, bool tellRick, bool tellCody)
        {
            var g = Tyler(new ScriptedLlm());
            if (rent != null) Settle(g, "rent", rent, "deb");
            if (tellDeb) Settle(g, "course_deb", "told", "deb");
            RunTo(g, 4, 15 * 60 + 15, true);
            if (tellCody) Settle(g, "course_cody", "told", "cody");
            RunTo(g, 7, 14 * 60 + 5, true);
            if (till != null) Settle(g, "till", till, "rick");
            RunTo(g, 8, 6 * 60 + 30, true);
            if (tellRick) Settle(g, "course_rick", "told", "rick");
            RunTo(g, 12, 18 * 60, true);
            if (payRent) g.Economy.Pay("deb_rent", 40000, true);
            RunTo(g, 14, 5 * 60 + 5, true);
            return g;
        }

        static void TheDeposit()
        {
            // Alone: nobody was told anything.
            var alone = ToLastSunday(null, false, false, null, false, false);
            RunTo(alone, 14, 17 * 60 + 5, true);
            Check(!alone.Story.ThingsAt("flats_tyler_door").Exists(t => t.Id == "deb_300" || t.Id == "mint_tin") && !alone.Story.ThingsAt("diner").Exists(t => t.Id == "rick_300"), "having let nobody in, nobody puts anything on a table");
            Check(ToldOn(alone, 14, "Kitchen manager from January") && alone.Story.OpenChoices("rick").Exists(c => c.Id == "manager"), "Rick offers him the kitchen instead");
            Check(alone.Story.Is("missed.deposit", "yes") && ToldOn(alone, 14, "brochure still in your jacket"), "and five o'clock passes with the brochure still in the jacket");

            // Deb: an honest no on Monday, the rent paid when it was due, and the course told to her.
            var deb = ToLastSunday("no", true, true, null, false, true);
            Check(deb.Story.Is("paid.deb_rent", "yes") && deb.Story.Is("tin", "there") && ToldOn(deb, 14, "Im 11 I can do mornings"), "Cody, who was told, leaves his mint tin and a note on the jacket");
            long before = deb.Economy.Cents;
            Check(deb.Story.Act("mint_tin", "back") && deb.Economy.Cents == before && Knows(deb, "cody", "Tyler kept the note"), "which can go back under his bed");
            RunTo(deb, 14, 14 * 60 + 30, true);
            Check(deb.Story.ThingsAt("flats_tyler_door").Exists(t => t.Id == "deb_300") && Knows(deb, "deb", "out of the January money"), "Deb, who was told and was not let down, puts 300 on the kitchen table");
            before = deb.Economy.Cents;
            Check(deb.Story.Act("deb_300", "take") && deb.Economy.Cents == before + 30000 && !deb.Story.Act("deb_300", "leave"), "he can take it, once");
            Check(deb.Economy.Pay("deposit", 30000, false) == null && deb.Story.Is("paid.deposit", "yes") && ToldOn(deb, 14, "calls you hon"), "and the deposit is paid before five");
            Check(Knows(deb, "cody", "glad and I feel sick") && Knows(deb, "elena", "so that's done"), "the people who knew hear that it is done");
            RunTo(deb, 14, 21 * 60 + 35, true);
            Check(deb.Story.Flag("missed.deposit") == null && ToldOn(deb, 14, "on the fridge now"), "the fortnight ends with the brochure on the fridge");

            // The same telling, but Monday's promise of the rent was broken on Friday.
            var brokeDeb = ToLastSunday("yes", false, true, null, false, false);
            RunTo(brokeDeb, 14, 14 * 60 + 30, true);
            Check(brokeDeb.Story.Is("missed.deb_rent", "yes") && !brokeDeb.Story.ThingsAt("flats_tyler_door").Exists(t => t.Id == "deb_300"), "a rent promise made on Monday and broken on Friday means there is no 300 from Deb on day 14");

            // Rick: October told on Sunday, the course told in the second week.
            var rick = ToLastSunday(null, false, false, "october", true, false);
            Check(rick.Story.Is("course_rick", "told"), "Rick was told about the course");
            RunTo(rick, 14, 10 * 60 + 5, true);
            Check(rick.Story.ThingsAt("diner").Exists(t => t.Id == "rick_300") && ToldOn(rick, 14, "Come back and fix my walk-in") && !ToldOn(rick, 14, "Kitchen manager"), "Rick, who was let in, puts 300 on the office desk instead of offering the kitchen");
            before = rick.Economy.Cents;
            Check(rick.Economy.Remaining("rick_advance") == 0 && rick.Story.Act("rick_300", "take") && rick.Economy.Cents == before + 30000 && rick.Economy.Remaining("rick_advance") == 30000, "taking it is an advance against wages, owed back");
            Check(rick.Story.OpenChoices("rick").Find(c => c.Id == "manager") == null, "and there is no kitchen manager question");

            // Rick again, but the test-day shift was a no-show.
            var noShow = ToLastSunday(null, false, false, "october", true, false);
            noShow.Story.Set("shift.10", "missed");
            RunTo(noShow, 14, 10 * 60 + 5, true);
            Check(!noShow.Story.ThingsAt("diner").Exists(t => t.Id == "rick_300"), "a no-show on the test day closes Rick's office");
        }

        // ---- Done when: saving and loading mid-week loses nothing ----

        /// <summary>One thing the player does at a set time. The same list is played through by a fresh game and by a loaded one.</summary>
        struct Step
        {
            public int Day, Minute;
            public Action<GameSession> Do;
            public Step(int day, int minute, Action<GameSession> act) { Day = day; Minute = minute; Do = act; }
        }

        /// <summary>A busy fortnight: most of the choices, things, payments and places in the file.</summary>
        static List<Step> BusyFortnight()
        {
            return new List<Step>
            {
                new Step(1, 5 * 60 + 10, g => { g.Story.Act("coffee_can", "take"); g.Story.Act("slip", "sign"); Settle(g, "cody_money", "promise", "cody"); Settle(g, "course_deb", "told", "deb"); }),
                new Step(1, 6 * 60 + 5, g => Settle(g, "thursday", "no", "rick")),
                new Step(1, 14 * 60 + 2, g => g.Story.Act("staff_meal", "carry")),
                new Step(1, 14 * 60 + 40, g => { Settle(g, "rent", "no", "deb"); Go(g, 1, 15 * 60 + 15, "library_table"); }),
                new Step(2, 11 * 60 + 40, g => { Settle(g, "socket_set", "taken", "walt"); Settle(g, "clinic", "ride", "walt"); }),
                new Step(2, 15 * 60, g => g.Story.Act("ten", "back")),
                new Step(3, 5 * 60 + 20, g => g.Economy.Pay("cody_trip", 2500, true)),
                new Step(3, 16 * 60, g => { Go(g, 3, 16 * 60 + 20, "hardware"); g.Story.Act("switch", "tab"); }),
                new Step(4, 12 * 60 + 45, g => { g.Economy.ClockOut(); Go(g, 4, 13 * 60 + 5, "bus_stop"); }),
                new Step(4, 14 * 60 + 50, g => { Go(g, 4, 15 * 60 + 5, "library_table"); Settle(g, "elena_job", "go", "elena"); Settle(g, "course_cody", "told", "cody"); }),
                new Step(5, 14 * 60 + 10, g => { Go(g, 5, 14 * 60 + 20, "bench"); Settle(g, "saturdays", "yes", "dale"); }),
                new Step(5, 15 * 60 + 10, g => { Settle(g, "notice", "told", "deb"); g.Economy.Pay("phone_bill", 3500, false); }),
                new Step(6, 7 * 60 + 55, g => Go(g, 6, 8 * 60 + 5, "dales_garage")),
                new Step(6, 13 * 60, g => g.Story.Act("corolla", "fit")),
                new Step(6, 18 * 60 + 55, g => { Go(g, 6, 19 * 60 + 5, "flats_marcus_door"); Settle(g, "engine", "named", "marcus"); }),
                new Step(7, 14 * 60 + 5, g => Settle(g, "till", "october", "rick")),
                new Step(8, 6 * 60 + 30, g => { Settle(g, "wednesday", "off", "rick"); Settle(g, "course_rick", "told", "rick"); }),
                new Step(8, 7 * 60 + 25, g => g.Story.Act("candle", "take_out")),
                new Step(8, 14 * 60 + 55, g => Go(g, 8, 15 * 60 + 5, "flats_elena_door")),
                new Step(9, 15 * 60 + 5, g => Go(g, 9, 15 * 60 + 15, "library_table")),
                new Step(9, 21 * 60 + 5, g => g.Story.Act("penny", "thanks")),
                new Step(10, 9 * 60 + 5, g => Go(g, 10, 16 * 60 + 30, "bus_stop")),
                new Step(12, 17 * 60 + 25, g => Go(g, 12, 17 * 60 + 35, "flats_elena_door")),
                new Step(12, 18 * 60, g => { Settle(g, "ask_deb", "truth", "deb"); g.Economy.Pay("deb_rent", 40000, true); }),
                new Step(12, 20 * 60 + 55, g => Go(g, 12, 21 * 60 + 5, "flats_marcus_door")),
                new Step(13, 7 * 60 + 55, g => Go(g, 13, 8 * 60 + 5, "dales_garage")),
                new Step(14, 5 * 60 + 10, g => g.Story.Act("mint_tin", "back")),
                new Step(14, 10 * 60 + 5, g => g.Story.Act("rick_300", "take")),
                new Step(14, 14 * 60 + 30, g => { g.Story.Act("deb_300", "leave"); g.Economy.Pay("deposit", 30000, false); }),
            };
        }

        /// <summary>Carry on from wherever the clock is: every step still ahead is done at its time.</summary>
        static void Play(GameSession g, List<Step> steps, int day, int minute)
        {
            double until = GameClock.Abs(day, minute);
            foreach (var step in steps)
            {
                double at = GameClock.Abs(step.Day, step.Minute);
                if (at < g.Clock.AbsMinute - 0.001 || at > until) continue;
                RunTo(g, step.Day, step.Minute, true);
                step.Do(g);
            }
            RunTo(g, day, minute, true);
        }

        /// <summary>Everything a save is meant to keep, written out so that two games can be compared line by line.</summary>
        static List<string> Everything(GameSession g)
        {
            var lines = new List<string>();
            lines.Add("clock " + g.Clock.Day + " " + g.Clock.MinuteOfDay.ToString("0.###"));
            lines.Add("money " + g.Economy.Cents + " unpaid " + g.Economy.State.UnpaidMinutes + " shifts through " + g.Economy.State.ShiftsResolvedThrough + " paid through " + g.Economy.State.PaidThroughDay);
            foreach (var l in g.Economy.State.Ledger) lines.Add("ledger " + l.Day + " " + l.Minute + " " + l.Cents + " " + l.Note);
            foreach (var d in g.Economy.State.Dues.OrderBy(d => d.Id)) lines.Add("due " + d.Id + " " + d.PaidCents + " " + d.Status);
            foreach (var s in g.Economy.State.Shifts) lines.Add("shift " + s.Day + " " + s.InMinute + " " + s.OutMinute + " " + s.Status);
            foreach (var kv in g.Story.State.Flags.OrderBy(kv => kv.Key, StringComparer.Ordinal)) lines.Add("flag " + kv.Key + "=" + kv.Value);
            foreach (var f in g.Story.State.Fired.OrderBy(f => f, StringComparer.Ordinal)) lines.Add("fired " + f);
            lines.Add("journal total " + g.Story.State.JournalTotal);
            foreach (var j in g.Story.State.Journal) lines.Add("journal " + j.Day + " " + j.Minute + " " + j.Kind + " " + j.Text);
            foreach (var t in g.Phone.State.Threads.OrderBy(t => t.With))
            {
                lines.Add("thread " + t.With + " remembered " + t.Remembered + " suggestions " + string.Join("|", t.Suggestions));
                foreach (var m in t.Messages) lines.Add("  " + t.With + " " + m.Day + " " + m.Minute + " " + (m.FromPlayer ? "me" : "them") + " " + m.Read + " " + m.Text);
            }
            foreach (var p in g.Phone.State.Pending) lines.Add("pending " + p.With + " " + p.DeliverAbs.ToString("0.###") + " " + p.Text);
            foreach (var id in g.Residents.States.Keys.OrderBy(k => k))
            {
                var s = g.Residents.States[id];
                var sb = new StringBuilder("local " + id + " warmth " + s.Warmth + " trust " + s.Trust + " mood " + s.Mood + " talks " + s.Conversations);
                foreach (var fact in s.Facts) sb.Append("\n  fact ").Append(fact.Day).Append(' ').Append(fact.Kind).Append(' ').Append(fact.Text);
                foreach (var a in s.Appointments.OrderBy(a => a.Day).ThenBy(a => a.From).ThenBy(a => a.Place)) sb.Append("\n  appointment ").Append(a.Day).Append(' ').Append(a.From).Append('-').Append(a.To).Append(' ').Append(a.Place);
                foreach (var l in s.Lately) sb.Append("\n  lately ").Append(l);
                foreach (var l in s.Around) sb.Append("\n  around ").Append(l);
                lines.Add(sb.ToString());
            }
            lines.Add("town seed " + g.Town.State.Seed + " meetings " + g.Town.State.Encounters);
            // The ways out, the home, the body, the job and any ending, as they would be written to a save.
            lines.Add("leaving " + Json.Write(g.Leaving.State));
            lines.Add("housing " + Json.Write(g.Housing.State));
            lines.Add("body " + Json.Write(g.Body.State));
            lines.Add("work " + Json.Write(g.Employment.State));
            lines.Add("ending " + (g.Ending == null ? "none" : Json.Write(g.Ending)));
            return lines;
        }

        static string FirstDifference(List<string> a, List<string> b)
        {
            for (int i = 0; i < Math.Max(a.Count, b.Count); i++)
            {
                string x = i < a.Count ? a[i] : "(nothing)", y = i < b.Count ? b[i] : "(nothing)";
                if (x != y) return "kept going: " + x + " / loaded: " + y;
            }
            return null;
        }

        static Task SaveOnAnyDay()
        {
            var steps = BusyFortnight();

            // The busy fortnight does what it is meant to, so the saves below have something in them.
            var whole = Tyler(new ScriptedLlm());
            Play(whole, steps, 14, 23 * 60 + 30);
            Check(whole.Story.Is("ged", "passed") && whole.Story.Is("car", "runs") && whole.Story.Is("knows_ray", "stairs") && whole.Story.Is("paid.deposit", "yes") && whole.Story.Is("clinic_kept", "yes"),
                "the busy fortnight passes the test, fixes the car, hears it on the stairs and pays the deposit");
            Check(whole.Story.Is("paid.deb_rent", "yes") && whole.Story.Is("deb_300", "left") && whole.Story.Is("rick_300", "taken") && whole.Economy.Remaining("rick_advance") == 30000, "on Rick's advance, with Deb's 300 left on the table");

            // Saved in the middle of each of these days, loaded into a new game, and carried on beside the game that was never interrupted.
            var days = new[] { 2, 3, 4, 5, 6, 8, 10, 12, 13, 14 };
            var lost = new List<string>();
            int compared = 0;
            foreach (int day in days)
            {
                string path = Path.Combine(Path.GetTempPath(), "nf-fortnight-" + Guid.NewGuid().ToString("N") + ".json");
                var g = Tyler(new ScriptedLlm(), path);
                Play(g, steps, day, 12 * 60 + 20);
                g.Save();
                var h = Tyler(new ScriptedLlm(), path);
                if (!h.TryLoadSave()) { lost.Add("day " + day + ": the save did not load"); File.Delete(path); continue; }
                string now = FirstDifference(Everything(g), Everything(h));
                if (now != null) lost.Add("day " + day + " at load: " + now);
                Play(g, steps, 14, 23 * 60 + 30);
                Play(h, steps, 14, 23 * 60 + 30);
                var a = Everything(g); var b = Everything(h);
                compared += a.Count;
                string later = FirstDifference(a, b);
                if (later != null) lost.Add("day " + day + " by the second Sunday: " + later);
                File.Delete(path);
            }
            Check(lost.Count == 0, "a save in the middle of any of ten days of the fortnight loads with nothing lost, and plays on to the same second Sunday" + (lost.Count == 0 ? " (" + compared + " lines compared)" : ": " + string.Join("; ", lost.Take(4))));
            return Task.CompletedTask;
        }
    }
}
