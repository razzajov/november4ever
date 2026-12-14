using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    // ---- Hunger, cold and the hospital: read from Data/body.json. ----

    /// <summary>Something to eat that costs money, and where and when it can be had.</summary>
    public class FoodDef
    {
        public string Id;
        public string Name;
        public List<string> Places = new List<string>();
        public double Price;
        /// <summary>How much hunger it takes away, out of 100.</summary>
        public int Feeds;
        /// <summary>Meals it puts in the cupboard at home. Needs a home to put them in.</summary>
        public int Stock;
        public string From;
        public string To;
        /// <summary>Weekdays it cannot be had, as the clock names them.</summary>
        public List<string> Closed = new List<string>();
        public List<string> If;
    }

    public class ColdDef
    {
        /// <summary>What a night outside adds, out of 100, and what particular places add instead.</summary>
        public int RoughNight = 28;
        public Dictionary<string, int> Places = new Dictionary<string, int>();
        /// <summary>What a night in a bed takes away.</summary>
        public int BedRecovers = 20;
        public int SickAt = 60;
        /// <summary>Where a night outside is spent when the player is nowhere in particular.</summary>
        public string DefaultPlace = "bus_stop";
    }

    /// <summary>The county nurse: cheap, and only there some afternoons. What makes illness "untreated" is not going.</summary>
    public class ClinicDef
    {
        public string Place;
        public List<string> Days = new List<string>();
        public string From = "13:00";
        public string To = "16:30";
        public double Price;
        public int Heals = 45;
        public string Seen = "The county nurse listens to your chest and gives you a paper bag of tablets.";
    }

    public class HospitalDef
    {
        public string Name = "County General in Corbin Falls";
        /// <summary>Where the player is put down afterwards.</summary>
        public string Discharge = "bus_stop";
        /// <summary>Hours kept in, and dollars billed, by cause: "hunger", "cold" or "injury".</summary>
        public Dictionary<string, int> StayHours = new Dictionary<string, int>();
        public Dictionary<string, double> Bill = new Dictionary<string, double>();
        public int BillDueDays = 14;
        public string BillLabel = "the bill from County General";
        /// <summary>Warmth at which someone comes and sits by the bed, and at which someone is at least told.</summary>
        public int VisitAbove = 72;
        public int ToldAbove = 50;
        public int MaxVisitors = 2;
        /// <summary>This many collapses inside the window, and the last one is not woken up from.</summary>
        public int FatalCount = 3;
        public int WindowDays = 21;
        public int HungerAfter = 20;
        public int ColdAfter = 30;
    }

    public class LifeBody
    {
        /// <summary>Someone at home cooks: meals there cost the player nothing while they have that home.</summary>
        public bool HomeMeals;
        /// <summary>The job feeds whoever works a shift.</summary>
        public bool ShiftMeal;
        /// <summary>Meals in the cupboard on the first morning, for a life that buys its own.</summary>
        public int Stock = 6;
    }

    public class BodyWording
    {
        public string Hungry = "You have not eaten properly since yesterday. It is getting hard to think about anything else.";
        public string Weak = "Your hands are not steady. You have to eat something.";
        public string Sick = "The cough has moved into your chest. It is not going by itself.";
        public string CupboardEmpty = "That was the last of what was in the cupboard.";
        public Dictionary<string, string> Collapse = new Dictionary<string, string>();
        public string Woke = "You wake up in {hospital}, {days} later. {visitors} The bill is {amount}, due on day {due}.";
        public string Visitor = "{name} is in the chair.";
        public string NoVisitor = "Nobody is in the chair.";
        public string VisitorFact = "{me} collapsed on day {day} and was taken to {hospital}. I sat with them until they woke up.";
        public string ToldFact = "{me} collapsed on day {day} and was taken to {hospital}.";
        public Dictionary<string, string> Died = new Dictionary<string, string>();
        public string Ate = "{food}.";
        /// <summary>The goal line once hunger is felt.</summary>
        public string GoalEat = "Eat something";
    }

    public class BodyDef
    {
        public bool Enabled = true;
        /// <summary>Hunger gained per game hour, out of 100. At 100 the player collapses.</summary>
        public double HungerPerHour = 1.4;
        /// <summary>With a kitchen to eat in, a meal happens by itself once hunger passes this.</summary>
        public int EatAbove = 30;
        public int MealFeeds = 45;
        public int HungryAt = 55;
        public int WeakAt = 80;
        public List<FoodDef> Foods = new List<FoodDef>();
        public ColdDef Cold = new ColdDef();
        public ClinicDef Clinic;
        public HospitalDef Hospital = new HospitalDef();
        public Dictionary<string, LifeBody> Lives = new Dictionary<string, LifeBody>();
        public BodyWording Wording = new BodyWording();

        public const string FileName = "body.json";

        public static BodyDef Load(string dataDir)
        {
            var def = DataFile.Read<BodyDef>(dataDir, FileName);
            if (def == null) return new BodyDef { Enabled = false };
            if (def.Cold == null) def.Cold = new ColdDef();
            if (def.Hospital == null) def.Hospital = new HospitalDef();
            if (def.Wording == null) def.Wording = new BodyWording();
            return def;
        }
    }

    // ---- State ----

    public class HospitalBill
    {
        public string Id;
        public int Day;
        public double Amount;
    }

    public class BodyState
    {
        /// <summary>0 fed, 100 collapse.</summary>
        public double Hunger;
        /// <summary>0 well, 100 collapse. Nights outside raise it, nights in a bed and the nurse lower it.</summary>
        public double Cold;
        /// <summary>How far hunger has been worked out, as an absolute minute.</summary>
        public double LastAbs = -1;
        public int Stock;
        public int ShiftMealDay;
        public bool HungryTold;
        public bool WeakTold;
        public bool SickTold;
        /// <summary>The day of every collapse so far.</summary>
        public List<int> Collapses = new List<int>();
        public List<HospitalBill> Bills = new List<HospitalBill>();
    }

    /// <summary>
    /// The body. While the character has a kitchen to eat in, meals look after themselves and
    /// none of this is felt. It starts to matter when the home, the job or the money goes.
    /// Collapse is the hospital and a bill, not death; death is collapsing again and again.
    /// </summary>
    public sealed class Body
    {
        readonly GameSession g;
        public readonly BodyDef Def;
        public BodyState State = new BodyState();
        double skipTo = -1;

        public Body(GameSession session, BodyDef def)
        {
            g = session;
            Def = def ?? new BodyDef { Enabled = false };
            State.LastAbs = g.Clock.AbsMinute;
            var life = LifeRules;
            State.Stock = life == null ? new LifeBody().Stock : life.Stock;
        }

        public bool Active { get { return Def.Enabled && g.Life != null; } }
        public LifeBody LifeRules
        {
            get
            {
                LifeBody rules;
                return g.Life != null && Def.Lives.TryGetValue(g.Life.Id ?? "", out rules) ? rules : null;
            }
        }
        public int Hunger { get { return (int)Math.Round(State.Hunger); } }
        public int Cold { get { return (int)Math.Round(State.Cold); } }

        // ---- Eating ----

        /// <summary>A meal that needs no decision: at home, at a host's table, or the one the job gives. False when there is none.</summary>
        bool RoutineMeal(double at)
        {
            var life = LifeRules ?? new LifeBody();
            int day = GameClock.DayOf(at);
            if (g.Employment.ShiftMeal(life.ShiftMeal) && State.ShiftMealDay != day)
            {
                var shift = g.Economy.Shift(day);
                if (shift != null && shift.InMinute >= 0 && shift.Status != "excused" && GameClock.Abs(day, shift.InMinute) <= at) { State.ShiftMealDay = day; return true; }
            }
            if (g.Housing.Host != null && g.Housing.HostFeeds) return true;
            if (!g.Housing.Housed) return false;
            if (life.HomeMeals && g.Housing.State.Tenancy == "life") return true;
            if (State.Stock <= 0) return false;
            State.Stock--;
            if (State.Stock == 0) g.Story.Tell("event", Def.Wording.CupboardEmpty, false, day, GameClock.MinuteOf(at));
            return true;
        }

        /// <summary>Food that could be bought where the player is standing, right now.</summary>
        public List<FoodDef> Foods()
        {
            var list = new List<FoodDef>();
            if (!Active) return list;
            int minute = GameClock.MinuteOf(g.Clock.AbsMinute);
            foreach (var f in Def.Foods)
            {
                if (f.Places.Count > 0 && !f.Places.Contains(g.PlayerPlace ?? "")) continue;
                if (!g.Story.Holds(f.If) || f.Closed.Contains(g.Clock.Weekday)) continue;
                int from = TimeUtil.ParseHm(f.From), to = TimeUtil.ParseHm(f.To);
                if (from >= 0 && minute < from) continue;
                if (to >= 0 && minute >= to) continue;
                if (f.Stock > 0 && !g.Housing.Housed) continue;
                list.Add(f);
            }
            return list;
        }

        /// <summary>Buy and eat something. Returns what is wrong, or null.</summary>
        public string Eat(string foodId)
        {
            if (!Active || g.Ending != null) return "There is nothing to eat.";
            FoodDef food = null;
            foreach (var f in Foods()) if (f.Id == foodId) food = f;
            if (food == null) return "You cannot get that here, now.";
            long price = Money.Cents(food.Price);
            if (price > g.Economy.Cents) return "You do not have " + Money.Format(price) + ".";
            if (price > 0) g.Economy.Add(-price, food.Name);
            Feed(food.Feeds);
            State.Stock += Math.Max(0, food.Stock);
            return null;
        }

        /// <summary>Something eaten, however it was come by: bought, handed over, or put in front of the player.</summary>
        public void Feed(int amount)
        {
            State.Hunger = Math.Max(0, State.Hunger - Math.Max(0, amount));
            if (State.Hunger < Def.HungryAt) State.HungryTold = false;
            if (State.Hunger < Def.WeakAt) State.WeakTold = false;
        }

        // ---- Cold ----

        public void NightOutside(string placeId)
        {
            if (!Active) return;
            int add;
            if (!Def.Cold.Places.TryGetValue(placeId ?? "", out add)) add = Def.Cold.RoughNight;
            State.Cold = Math.Min(100, State.Cold + add);
        }

        public void NightInBed()
        {
            if (!Active) return;
            State.Cold = Math.Max(0, State.Cold - Def.Cold.BedRecovers);
            if (State.Cold < Def.Cold.SickAt) State.SickTold = false;
        }

        /// <summary>Null when the nurse could see the player right now; otherwise why not.</summary>
        public string CannotSeeNurse()
        {
            var c = Def.Clinic;
            if (!Active || c == null || string.IsNullOrEmpty(c.Place)) return "There is no clinic.";
            if (g.PlayerPlace != c.Place) return "You have to be at " + g.Residents.PlaceName(c.Place) + ".";
            int minute = GameClock.MinuteOf(g.Clock.AbsMinute);
            if ((c.Days.Count > 0 && !c.Days.Contains(g.Clock.Weekday)) || minute < TimeUtil.ParseHm(c.From) || minute >= TimeUtil.ParseHm(c.To)) return "The nurse is not in.";
            if (Money.Cents(c.Price) > g.Economy.Cents) return "You do not have " + Money.Format(Money.Cents(c.Price)) + ".";
            return null;
        }

        public string SeeNurse()
        {
            string problem = CannotSeeNurse();
            if (problem != null) return problem;
            var c = Def.Clinic;
            if (c.Price > 0) g.Economy.Add(-Money.Cents(c.Price), "The county nurse");
            State.Cold = Math.Max(0, State.Cold - c.Heals);
            if (State.Cold < Def.Cold.SickAt) State.SickTold = false;
            g.Story.Tell("event", c.Seen);
            return null;
        }

        // ---- The clock ----

        /// <summary>Call after the clock moves. Hunger is worked out an hour at a time, so a long skip plays the same as a slow day.</summary>
        public void Advance(double now)
        {
            if (!Active || g.Ending != null) { State.LastAbs = now; return; }
            if (State.LastAbs < 0 || State.LastAbs > now) State.LastAbs = now;
            int guard = 0;
            while (State.LastAbs < now - 0.0001 && guard++ < 100000)
            {
                double step = Math.Min(60, now - State.LastAbs);
                State.LastAbs += step;
                double at = State.LastAbs;
                State.Hunger += Def.HungerPerHour * step / 60.0;
                if (State.Hunger >= Def.EatAbove && RoutineMeal(at)) Feed(Def.MealFeeds);
                if (Felt(at)) return;
            }
            // A night outside changes things without the clock moving, so look once more.
            Felt(now);
        }

        /// <summary>Tells the player what their body is telling them, and collapses when it has had enough. True when the game ended.</summary>
        bool Felt(double at)
        {
            int day = GameClock.DayOf(at), minute = GameClock.MinuteOf(at);
            if (State.Hunger >= Def.HungryAt && !State.HungryTold) { State.HungryTold = true; g.Story.Tell("event", Def.Wording.Hungry, false, day, minute); }
            if (State.Hunger >= Def.WeakAt && !State.WeakTold) { State.WeakTold = true; g.Story.Tell("event", Def.Wording.Weak, false, day, minute); }
            if (State.Cold >= Def.Cold.SickAt && !State.SickTold) { State.SickTold = true; g.Story.Tell("event", Def.Wording.Sick, false, day, minute); }
            if (State.Hunger >= 100) Collapse("hunger", at, null);
            else if (State.Cold >= 100) Collapse("cold", at, null);
            return g.Ending != null;
        }

        /// <summary>After a tick: if the player was taken to hospital, the clock goes to when they are let out.</summary>
        public void FinishStay()
        {
            if (skipTo < 0) return;
            double to = skipTo;
            skipTo = -1;
            if (g.Ending != null || to <= g.Clock.AbsMinute) return;
            g.Clock.SkipTo(GameClock.DayOf(to), GameClock.MinuteOf(to));
            g.Tick();
        }

        // ---- Collapse, the hospital, death ----

        /// <summary>Hurt badly enough for the hospital, by something that happened, not by neglect.</summary>
        public void Injure(string note)
        {
            if (!Active) { g.Story.Tell("event", note, true); return; }
            Collapse("injury", g.Clock.AbsMinute, note);
            FinishStay();
        }

        void Collapse(string cause, double at, string note)
        {
            var h = Def.Hospital;
            int day = GameClock.DayOf(at), minute = GameClock.MinuteOf(at);
            State.Collapses.Add(day);
            int recent = 0;
            foreach (int d in State.Collapses) if (d > day - h.WindowDays) recent++;
            string line = note;
            if (string.IsNullOrWhiteSpace(line)) Def.Wording.Collapse.TryGetValue(cause, out line);
            if (h.FatalCount > 0 && recent >= h.FatalCount && cause != "injury") { Die(cause, null); return; }
            g.Story.Tell("event", line, true, day, minute);

            int hours;
            if (!h.StayHours.TryGetValue(cause, out hours)) hours = 36;
            double amount;
            if (!h.Bill.TryGetValue(cause, out amount)) amount = 900;
            double end = at + hours * 60.0;
            int outDay = GameClock.DayOf(end), outMinute = GameClock.MinuteOf(end);

            // Shifts that fall inside the stay are not no-shows.
            for (int d = day; d <= outDay; d++)
            {
                int from, to;
                if (!g.Economy.ShiftOn(d, out from, out to)) continue;
                if (GameClock.Abs(d, to) <= at || GameClock.Abs(d, from) >= end) continue;
                var shift = g.Economy.Shift(d, true);
                if (shift.InMinute >= 0) continue;
                shift.InMinute = shift.OutMinute = from;
                shift.Status = "excused";
                g.Story.Set("shift." + d, "excused");
            }

            var bill = new HospitalBill { Id = "hospital." + (State.Bills.Count + 1), Day = outDay + h.BillDueDays, Amount = amount };
            State.Bills.Add(bill);
            RuntimeDues.Ensure(g, DueFor(bill));

            // Who comes, and who is only told. This is where the relationships show.
            var order = new List<string>(g.Residents.Defs.Keys);
            order.Sort((a, b) => g.Residents.States[b].Warmth.CompareTo(g.Residents.States[a].Warmth));
            var visitors = new List<string>();
            foreach (var id in order)
            {
                if (g.Residents.IsAway(id, at)) continue;
                var s = g.Residents.States[id];
                if (s.Warmth >= h.VisitAbove && visitors.Count < h.MaxVisitors)
                {
                    visitors.Add(Fill.In(Def.Wording.Visitor, "name", g.Residents.Defs[id].Name));
                    g.Residents.AddFact(id, Fill.In(Def.Wording.VisitorFact, "me", g.Player.Name, "day", day.ToString(), "hospital", h.Name), "life", true, outDay, outMinute);
                }
                else if (s.Warmth >= h.ToldAbove)
                    g.Residents.AddFact(id, Fill.In(Def.Wording.ToldFact, "me", g.Player.Name, "day", day.ToString(), "hospital", h.Name), "life", false, outDay, outMinute);
            }
            string boss = g.Life.Job == null ? null : g.Life.Job.Boss;
            if (!string.IsNullOrEmpty(boss) && g.Residents.States.ContainsKey(boss))
                g.Residents.AddFact(boss, Fill.In(Def.Wording.ToldFact, "me", g.Player.Name, "day", day.ToString(), "hospital", h.Name), "life", true, outDay, outMinute);

            State.Hunger = Math.Min(State.Hunger, h.HungerAfter);
            State.Cold = Math.Min(State.Cold, h.ColdAfter);
            State.HungryTold = State.WeakTold = State.SickTold = false;
            State.LastAbs = Math.Max(State.LastAbs, end);
            g.Story.Set("hospital", State.Collapses.Count.ToString());
            g.PlayerPlace = h.Discharge;
            int nights = Math.Max(1, outDay - day);
            g.Story.Tell("event", Fill.In(Def.Wording.Woke, "hospital", h.Name, "days", nights == 1 ? "a day" : nights + " days",
                "visitors", visitors.Count == 0 ? Def.Wording.NoVisitor : string.Join(" ", visitors), "amount", Money.Format(Money.Cents(amount)), "due", bill.Day.ToString()), true, outDay, outMinute);
            if (end > skipTo) skipTo = end;
        }

        DueDef DueFor(HospitalBill bill)
        {
            return new DueDef { Id = bill.Id, Label = Def.Hospital.BillLabel, Amount = bill.Amount, Day = bill.Day, Time = "17:00" };
        }

        /// <summary>The character dies. cause picks the wording; note, when given, is how it happened.</summary>
        public void Die(string cause, string note)
        {
            if (g.Ending != null) return;
            var opening = new List<string>();
            if (!string.IsNullOrWhiteSpace(note)) opening.Add(note);
            string line;
            if (Def.Wording.Died.TryGetValue(cause ?? "", out line) && !string.IsNullOrWhiteSpace(line))
                opening.Add(Fill.In(line, "me", g.Player.Name, "hospital", Def.Hospital.Name));
            g.Ending = Endings.Build(g, g.Leaving.Def.Ending, "died", cause, null, opening, g.Leaving.State.Told, null);
            g.Story.Set("ending", "died");
            g.Story.Tell("event", g.Ending.Title, true);
        }

        // ---- Save and load ----

        public void Restore(BodyState saved)
        {
            if (saved == null) { State.LastAbs = g.Clock.AbsMinute; return; }
            State = saved;
            if (State.Collapses == null) State.Collapses = new List<int>();
            if (State.Bills == null) State.Bills = new List<HospitalBill>();
            foreach (var bill in State.Bills) RuntimeDues.Ensure(g, DueFor(bill));
        }
    }
}
