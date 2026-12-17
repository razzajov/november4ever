using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    /// <summary>
    /// The whole simulation with no graphics: data, clock, residents, conversation, save.
    /// The Unity layer and the command-line harness both drive this.
    /// </summary>
    /// <summary>How a wait ended.</summary>
    public sealed class WaitResult
    {
        /// <summary>
        /// "time" when the wait ran its course, "local" when someone turned up, "plan" when a plan
        /// is nearly due, "text" when a text arrived, "event" when something on the calendar happened.
        /// </summary>
        public string Reason;
        /// <summary>What the player was told, for "text" and "event".</summary>
        public JournalEntry Entry;
        public string LocalId;
        public Commitment Plan;
        /// <summary>Game minutes that passed.</summary>
        public double Minutes;
    }

    public sealed class GameSession
    {
        public WorldDef World;
        public PlayerDef Player;
        public GameClock Clock;
        /// <summary>How the light goes through the day, from daylight.json. Null when the file is missing.</summary>
        public Daylight Daylight;
        public ResidentSim Residents;
        public ConversationEngine Conversation;
        public LlmSettings Llm;
        public string SavePath;
        public float PlayerX, PlayerZ;
        public bool HasPlayerPosition;

        /// <summary>The life being played, or null for the placeholder player.</summary>
        public LifeDef Life;
        /// <summary>The played character's own record as a local: their notes on people, their troubles. Null with no life.</summary>
        public LocalDef Self;
        public Story Story;
        public Economy Economy;
        public Phone Phone;
        /// <summary>Buying, carrying and handing things over. Never null once loaded.</summary>
        public Things Things;
        /// <summary>Why shop.json could not be used, or null.</summary>
        public string ShopProblem;
        /// <summary>The shift worked by hand: orders and chores. Never null once loaded; does nothing when the job has no work written.</summary>
        public ShiftWork Shift;
        /// <summary>The ways out of town, and who has been asked to come.</summary>
        public WaysOut Leaving;
        /// <summary>Whether the player has a home, and whose floor they are on if not.</summary>
        public Housing Housing;
        /// <summary>Hunger, cold and the hospital.</summary>
        public Body Body;
        /// <summary>Whether the player still has their job.</summary>
        public Employment Employment;
        /// <summary>The key hints of the first moments, and which the player no longer needs.</summary>
        public Onboarding Onboard;
        /// <summary>Set once the character has left town or died. Nothing happens after it.</summary>
        public EndingState Ending;
        /// <summary>The locals' lives with each other, by rules. Never null once loaded.</summary>
        public TownLife Town;
        /// <summary>The harsh things no calendar holds, decided from the town's seed. Never null once loaded.</summary>
        public StarkEvents Stark;
        /// <summary>The observer's feed: what the town does and how moods move, for watching. Reads only.</summary>
        public TownWatch Watch;
        /// <summary>How written activities become sitting, lying, leaning and things in the hand. Never null once loaded.</summary>
        public BodyActionSettings Doings = new BodyActionSettings();
        /// <summary>The rest of the population: named, on routines, never talked to. Never null once loaded; Count is 0 when there are none.</summary>
        public Fillers Fillers;
        /// <summary>What locals do with a quiet minute: potter about, mutter, pass a word. Never null once loaded.</summary>
        public IdleLife Idle;
        /// <summary>Counts every model call, for the debug view. Wraps whichever client is in use.</summary>
        public LlmMeter Meter;
        /// <summary>
        /// The place the player is at, by id, or null when they are between places. The game layer
        /// keeps it up to date; waiting and working set it themselves.
        /// </summary>
        public string PlayerPlace;
        /// <summary>Why body_actions.json could not be read, or null.</summary>
        public string BodyProblem;

        /// <summary>What a local's body is doing right now, from where their day has them and what they are doing there.</summary>
        public Doing DoingOf(string localId)
        {
            var where = Residents.WhereIs(localId);
            return Things.Held(localId, Doings.For(where.Activity, where.Place, where.Body, where.Hands));
        }

        /// <summary>The life name that means "no life: play the placeholder in player.json".</summary>
        public const string NoLife = "none";

        /// <summary>
        /// Loads every data file under dataDir. llm may be null to build the real client from llm.json.
        /// life names a file under Data/lives; null takes the one world.json names, and "none" plays the placeholder.
        /// </summary>
        public static GameSession Load(string dataDir, string envFilePath, string savePath, ILlmClient llm = null, string life = null)
        {
            var g = new GameSession();
            g.World = Json.Parse<WorldDef>(File.ReadAllText(Path.Combine(dataDir, "world.json")));
            g.Player = Json.Parse<PlayerDef>(File.ReadAllText(Path.Combine(dataDir, "player.json")));
            if (g.Player == null || g.Player.Age < 1 || g.Player.Age > 120) throw new InvalidDataException("player.json: needs an age (a whole number of years). The game has to know who is an adult");

            string lifeId = life ?? g.World.Life ?? "";
            if (lifeId == NoLife) lifeId = "";
            string absent = "";
            if (lifeId.Length > 0)
            {
                string lifePath = Path.Combine(dataDir, "lives", lifeId + ".json");
                if (!File.Exists(lifePath)) throw new InvalidDataException("lives/" + lifeId + ".json is missing. world.json names it as the life to play");
                g.Life = Json.Parse<LifeDef>(File.ReadAllText(lifePath));
                string lifeProblem = ValidateLife(g.Life, g.World);
                if (lifeProblem != null) throw new InvalidDataException("lives/" + lifeId + ".json: " + lifeProblem);
                g.Life.Id = lifeId;
                absent = string.IsNullOrEmpty(g.Life.Absent) ? "" : g.Life.Absent;
                g.Player = new PlayerDef { Name = g.Life.Name, Age = g.Life.Age, About = g.Life.About, Pronouns = g.Life.Pronouns, Home = g.Life.Home };
            }

            var locals = new List<LocalDef>();
            foreach (var id in g.World.Locals)
            {
                var def = ReadLocal(Path.Combine(dataDir, "locals", id + ".json"), lifeId);
                string problem = Validate(def, g.World);
                if (problem != null) throw new InvalidDataException("locals/" + id + ".json: " + problem);
                // Nobody meets themselves: the played local is kept aside as the player's own record.
                if (g.Life != null && id == g.Life.Local) { g.Self = def; continue; }
                locals.Add(def);
            }
            if (g.Life != null && g.Self == null && !string.IsNullOrEmpty(g.Life.Local))
            {
                string selfPath = Path.Combine(dataDir, "locals", g.Life.Local + ".json");
                if (File.Exists(selfPath)) g.Self = ReadLocal(selfPath, "");
            }

            bool lifeClock = g.Life != null;
            int startMinute = Math.Max(0, TimeUtil.ParseHm(lifeClock ? g.Life.StartTime : g.World.Clock.StartTime));
            g.Clock = new GameClock(lifeClock ? g.Life.StartDay : g.World.Clock.StartDay, startMinute);
            g.Clock.RealSecondsPerDay = GameClock.MinutesPerDay * 60.0 / g.World.Clock.SceneRate;
            g.Clock.AddDaily(g.World.Clock.GossipTime, "gossip");
            g.Daylight = Daylight.Load(dataDir);

            g.Residents = new ResidentSim(g.World, g.Player, locals, g.Clock);
            g.Residents.LifeId = lifeId;
            g.Residents.AbsentName = absent;
            g.Story = new Story(g);
            g.Economy = new Economy(g);
            g.Phone = new Phone(g);
            string shopProblem;
            g.Things = new Things(g, ShopSettings.Load(dataDir, g.World, out shopProblem));
            g.ShopProblem = shopProblem;
            g.Shift = new ShiftWork(g);
            if (g.Life != null && g.Life.Job != null && !string.IsNullOrEmpty(g.Life.Job.ShiftWork))
            {
                string workPath = Path.Combine(dataDir, "shiftwork", g.Life.Job.ShiftWork + ".json");
                if (!File.Exists(workPath)) throw new InvalidDataException("shiftwork/" + g.Life.Job.ShiftWork + ".json is missing. lives/" + lifeId + ".json names it as the job's work");
                g.Shift.Def = Json.Parse<ShiftWorkDef>(File.ReadAllText(workPath));
                g.Shift.DefId = g.Life.Job.ShiftWork;
                string workProblem = ShiftWork.Validate(g.Shift.Def);
                if (workProblem != null) throw new InvalidDataException("shiftwork/" + g.Life.Job.ShiftWork + ".json: " + workProblem);
            }
            g.Leaving = new WaysOut(g, WaysOutDef.Load(dataDir));
            g.Housing = new Housing(g, HousingDef.Load(dataDir));
            g.Body = new Body(g, BodyDef.Load(dataDir));
            g.Employment = new Employment(g, WorkDef.Load(dataDir));
            g.Onboard = new Onboarding(g, OnboardingDef.Load(dataDir));
            string townProblem;
            g.Town = new TownLife(g, TownLifeSettings.Load(dataDir, out townProblem));
            g.Town.Happened += e => g.Residents.NoteTown(e.Text);
            g.Watch = new TownWatch(g);
            g.Stark = new StarkEvents(g, StarkDef.Load(dataDir));
            string bodyProblem;
            g.Doings = BodyActionSettings.Load(dataDir, out bodyProblem);
            g.BodyProblem = bodyProblem;
            string idleProblem;
            g.Idle = new IdleLife(g, IdleSettings.Load(dataDir, out idleProblem));
            if (g.Life != null) g.StartLife();

            if (llm == null)
            {
                g.Llm = LlmSettings.Load(File.ReadAllText(Path.Combine(dataDir, "llm.json")), EnvFile.Read(envFilePath));
                llm = new OpenAiCompatClient(g.Llm);
            }
            g.Meter = new LlmMeter(llm);
            g.Conversation = new ConversationEngine(g.Residents, g.Meter, dataDir);
            g.Conversation.Game = g;
            g.Conversation.OverhearCallsPerDay = g.Town.Settings.OverhearCallsPerDay;
            if (townProblem != null) g.Conversation.Templates.Problems.Add(townProblem);
            if (shopProblem != null) g.Conversation.Templates.Problems.Add(shopProblem);
            string fillerProblem;
            g.Fillers = new Fillers(g, FillerSettings.Load(dataDir, out fillerProblem), fillerProblem);
            if (g.Fillers.Problem != null) g.Conversation.Templates.Problems.Add(g.Fillers.Problem);
            if (idleProblem != null) g.Conversation.Templates.Problems.Add(idleProblem);
            g.Conversation.SetIntent = (id, kind, reason) => g.Residents.SetIntent(id, kind, reason, "overheard");
            g.SavePath = savePath;
            g.Tick();
            return g;
        }

        /// <summary>Day 1 seeding: money, what is owed, phone threads, and where people are that first week.</summary>
        void StartLife()
        {
            Economy.State = new EconomyState { Cents = Money.Cents(Life.Money) };
            Story.State = new StoryState();
            Phone.State = new PhoneState();
            Phone.Seed(Life);
            foreach (var a in Life.Appointments) Residents.AddAppointment(a);
            PlayerPlace = string.IsNullOrEmpty(Life.StartPlace) ? Life.Home : Life.StartPlace;
        }

        /// <summary>
        /// Reads one local's file. When a life is being played, whatever the file gives under
        /// when_player_is for that life replaces the usual fields.
        /// </summary>
        public static LocalDef ReadLocal(string path, string lifeId)
        {
            var o = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(path));
            if (!string.IsNullOrEmpty(lifeId))
            {
                var all = o["when_player_is"] as Newtonsoft.Json.Linq.JObject;
                var mine = all == null ? null : all[lifeId] as Newtonsoft.Json.Linq.JObject;
                if (mine != null) foreach (var p in mine.Properties()) o[p.Name] = p.Value.DeepClone();
            }
            return Json.Parse<LocalDef>(o.ToString());
        }

        /// <summary>Returns what is wrong with a life file, or null when it is usable.</summary>
        public static string ValidateLife(LifeDef life, WorldDef world)
        {
            if (life == null || string.IsNullOrEmpty(life.Name)) return "needs a name";
            if (life.Age < 1 || life.Age > 120) return "needs an age (a whole number of years)";
            if (world.Place(life.Home ?? "") == null) return "home '" + life.Home + "' is not a place in world.json";
            if (!string.IsNullOrEmpty(life.StartPlace) && world.Place(life.StartPlace) == null) return "start_place '" + life.StartPlace + "' is not a place in world.json";
            if (TimeUtil.ParseHm(life.StartTime) < 0 || TimeUtil.ParseHm(life.WakeTime) < 0) return "start_time and wake_time must be times like 05:02";
            if (life.Job != null)
            {
                if (world.Place(life.Job.Place ?? "") == null) return "job place '" + life.Job.Place + "' is not a place in world.json";
                if (TimeUtil.ParseHm(life.Job.From) < 0 || TimeUtil.ParseHm(life.Job.To) <= TimeUtil.ParseHm(life.Job.From)) return "job hours " + life.Job.From + "-" + life.Job.To + " are not a valid time range";
            }
            var ids = new HashSet<string>();
            foreach (var d in life.Owed) { if (string.IsNullOrEmpty(d.Id) || !ids.Add("owed." + d.Id)) return "everything under owed needs its own id"; if (TimeUtil.ParseHm(d.Time) < 0) return "owed '" + d.Id + "' has a bad time"; }
            foreach (var e in life.Calendar) { if (string.IsNullOrEmpty(e.Id) || !ids.Add("event." + e.Id)) return "every calendar event needs its own id (" + e.Id + ")"; if (TimeUtil.ParseHm(e.Time) < 0 || e.Day < 1) return "calendar event '" + e.Id + "' needs a day and a time"; }
            foreach (var t in life.Texts) { if (string.IsNullOrEmpty(t.Id) || !ids.Add("text." + t.Id)) return "every text needs its own id (" + t.Id + ")"; if (TimeUtil.ParseHm(t.Time) < 0 || t.Day < 1) return "text '" + t.Id + "' needs a day and a time"; }
            foreach (var c in life.Choices)
            {
                if (string.IsNullOrEmpty(c.Id) || !ids.Add("choice." + c.Id)) return "every choice needs its own id (" + c.Id + ")";
                if (c.Options.Count < 2) return "choice '" + c.Id + "' needs at least two options";
                if (!string.IsNullOrEmpty(c.Default) && !c.Options.Exists(o => o.Id == c.Default)) return "choice '" + c.Id + "' has a default that is not one of its options";
            }
            foreach (var t in life.Things) if (string.IsNullOrEmpty(t.Id) || !ids.Add("thing." + t.Id)) return "every thing needs its own id (" + t.Id + ")";
            foreach (var a in life.Appointments) if (world.Place(a.Place ?? "") == null) return "appointment place '" + a.Place + "' is not a place in world.json";
            return null;
        }

        /// <summary>Returns what is wrong with a local's data, or null when it is usable.</summary>
        public static string Validate(LocalDef def, WorldDef world)
        {
            if (def == null || string.IsNullOrEmpty(def.Id) || string.IsNullOrEmpty(def.Name)) return "needs an id and a name";
            if (def.Age < 1 || def.Age > 120) return "needs an age (a whole number of years). The game has to know who is an adult";
            if (def.Adult == true && def.Age < 18) return "says adult is true but the age is " + def.Age + ". Anyone under 18 is not an adult";
            if (string.IsNullOrEmpty(def.FullName)) def.FullName = def.Name;
            if (world.Place(def.Home ?? "") == null) return "home '" + def.Home + "' is not a place in world.json";
            if (!Tags.Has(Tags.Moods, def.StartMood)) return "start_mood '" + def.StartMood + "' is not a mood";
            foreach (var b in def.Schedule)
            {
                if (world.Place(b.Place ?? "") == null) return "schedule place '" + b.Place + "' is not a place in world.json";
                int from = TimeUtil.ParseHm(b.From), to = TimeUtil.ParseHm(b.To);
                if (from < 0 || to < 0 || to <= from) return "schedule block " + b.From + "-" + b.To + " is not a valid time range";
            }
            return null;
        }

        /// <summary>Move time forward by real seconds, then let residents react.</summary>
        public void Advance(double realSeconds, double scale = 1.0)
        {
            Clock.Advance(realSeconds, scale);
            Tick();
        }

        readonly List<Pending> pending = new List<Pending>();
        double lifeTickedAt = -1;

        /// <summary>
        /// Call after the clock moves. Residents react, and everything that has come due since the
        /// last call happens in the order of its own time: calendar events, texts, replies, shift
        /// ends, payday, money owed, and the locals' own stories.
        /// </summary>
        public void Tick()
        {
            Residents.Tick();
            if (Story == null) { if (Watch != null) Watch.Poll(); return; }
            if (Ending != null) return;   // The game is over. November goes on, but not for this save.
            // Nothing on the calendar is finer than a minute, so there is no need to look every frame.
            double now = Clock.AbsMinute;
            if (lifeTickedAt >= 0 && Math.Floor(now) == Math.Floor(lifeTickedAt)) return;
            lifeTickedAt = now;
            Housing.EnsureDues(now);
            for (int pass = 0; pass < 6; pass++)
            {
                pending.Clear();
                Story.Collect(now, pending);
                Economy.Collect(now, pending);
                Phone.Collect(now, pending);
                Things.Collect(now, pending);
                if (pending.Count == 0) break;
                pending.Sort((a, b) => a.Abs.CompareTo(b.Abs));
                var run = pending.ToArray();
                foreach (var p in run) p.Run();
            }
            Shift.Advance(now);
            Employment.Advance(now);
            Housing.Advance(now);
            Leaving.Advance(now);
            Body.Advance(now);
            if (Town != null) Town.Advance(now);
            if (Stark != null) Stark.Advance(now);
            if (Watch != null) Watch.Poll();
            Body.FinishStay();
        }

        /// <summary>Makes the next Tick look at the calendar even within the same minute. For after state is replaced.</summary>
        void ForceTick() { lifeTickedAt = -1; Tick(); }

        /// <summary>Sleep until the wake time on the next morning.</summary>
        public void SleepUntilMorning()
        {
            int wake = Math.Max(0, TimeUtil.ParseHm(Life != null ? Life.WakeTime : World.Clock.WakeTime));
            // Off a night shift, the day is what gets slept through.
            int afterNight = Employment.WakeAfterNight();
            if (afterNight >= 0) wake = afterNight;
            int day = Clock.MinuteOfDay < wake ? Clock.Day : Clock.Day + 1;
            if (Ending != null) return;
            Things.PutDown();
            Employment.State.SleptAbs = Clock.AbsMinute;
            string bed = Housing.Bed();
            int collapses = Body.State.Collapses.Count;
            Clock.SkipTo(day, wake);
            Tick();
            // A night that ended in the hospital has no morning after of its own.
            if (Ending != null || Body.State.Collapses.Count != collapses) return;
            Housing.Morning(bed);
            ForceTick();
        }

        /// <summary>How long before a plan the player is pulled out of a wait, so they can still get there.</summary>
        public const int PlanWarningMinutes = 15;

        /// <summary>
        /// Let time pass at a place until the given time. Stops early when a local turns up there
        /// or a plan with the player is about to come due. Story calendar events will stop it too
        /// once they exist. Sleep is not interrupted; this is.
        /// </summary>
        public WaitResult WaitUntil(int day, int minute, string placeId, bool stopForLocals = true)
        {
            double start = Clock.AbsMinute, target = GameClock.Abs(day, minute);
            var result = new WaitResult { Reason = "time" };
            PlayerPlace = placeId;
            int interrupts = Story.Interrupts;
            var here = new HashSet<string>();
            foreach (var id in Residents.Defs.Keys) if (Residents.WhereIs(id).Place == placeId) here.Add(id);

            while (result.Reason == "time" && Clock.AbsMinute < target - 0.0001)
            {
                double before = Clock.AbsMinute;
                Clock.AdvanceMinutes(Math.Min(1.0, target - before));
                double now = Clock.AbsMinute;

                foreach (var kv in Residents.States)
                {
                    foreach (var p in kv.Value.Plans)
                    {
                        if (p.Status != "pending") continue;
                        double warn = GameClock.Abs(p.Day, p.Minute) - PlanWarningMinutes;
                        if (before < warn && now >= warn) { result.Reason = "plan"; result.LocalId = kv.Key; result.Plan = p; break; }
                    }
                    if (result.Reason != "time") break;
                }
                Tick();
                if (result.Reason != "time") break;
                if (Story.Interrupts != interrupts)
                {
                    result.Entry = Story.LastInterrupt;
                    result.Reason = result.Entry != null && result.Entry.Kind == "text" ? "text" : "event";
                    break;
                }

                foreach (var id in Residents.Defs.Keys)
                {
                    bool at = Residents.WhereIs(id).Place == placeId;
                    if (at && !here.Contains(id) && stopForLocals) { result.Reason = "local"; result.LocalId = id; break; }
                    if (!at) here.Remove(id);
                    else here.Add(id);
                }
            }
            result.Minutes = Clock.AbsMinute - start;
            return result;
        }

        /// <summary>
        /// Work the shift until the given time of day, or its end. Stops early for a text or
        /// something on the calendar. The player has to be clocked in. On a night shift a time
        /// before the shift's start means the next morning. The orders and chores of that stretch
        /// are done unseen, unless byHand: then it also stops when an order comes in, a basket is
        /// done or a chore is wanted, and leaves them for the player.
        /// </summary>
        public WaitResult Work(int untilMinute, bool byHand = false)
        {
            int from, to, day = Economy.WorkingDay;
            if (Life == null || Life.Job == null || day == 0 || !Economy.ShiftOn(day, out from, out to))
                return new WaitResult { Reason = "time" };
            if (to > GameClock.MinutesPerDay && untilMinute <= from) untilMinute += GameClock.MinutesPerDay;
            if (!byHand) Shift.Lower();
            try { return WaitUntil(day, Math.Min(untilMinute, to), Life.Job.Place, false); }
            finally { Shift.Raise(); }
        }

        /// <summary>
        /// Send a text. The local's answer is written now and arrives later, when they would have
        /// seen it. A failed call leaves the player's message on the thread with no answer.
        /// </summary>
        public async System.Threading.Tasks.Task<Reply> SendText(string with, string text, System.Threading.CancellationToken cancel = default(System.Threading.CancellationToken))
        {
            if (!Phone.CanText(with)) throw new InvalidOperationException("No number for " + with);
            string line = ConversationEngine.CleanPlayerLine(text);
            if (line.Length == 0) return null;
            Phone.CancelReachOut(with);   // The player got there first.
            Phone.AddFromPlayer(with, line);
            // A text to the dead, or to someone with no phone on them, goes on the thread and stays there. The model is not asked.
            if (Residents.Unreachable(with, Clock.AbsMinute)) return null;
            double deliver = Clock.AbsMinute + Phone.ReplyDelay(with);
            var reply = await Conversation.Text(with, Phone.Thread(with), deliver, cancel).ConfigureAwait(true);
            if (!reply.Failed) Phone.Queue(with, Math.Max(deliver, Clock.AbsMinute + 1), reply.Say, reply.Replies);
            return reply;
        }

        /// <summary>
        /// Fold the day's texts into each local's memory, so the thread itself can stay short.
        /// One model call per thread that moved. Meant for the end of the day.
        /// </summary>
        public async System.Threading.Tasks.Task RememberTexts(System.Threading.CancellationToken cancel = default(System.Threading.CancellationToken))
        {
            foreach (var thread in new List<PhoneThread>(Phone.State.Threads))
            {
                if (thread.Messages.Count <= thread.Remembered || !Residents.Defs.ContainsKey(thread.With)) continue;
                var fresh = thread.Messages.GetRange(thread.Remembered, thread.Messages.Count - thread.Remembered);
                bool playerSpoke = fresh.Exists(m => m.FromPlayer);
                thread.Remembered = thread.Messages.Count;
                if (playerSpoke) await Conversation.RememberTexts(thread.With, fresh, cancel).ConfigureAwait(true);
            }
        }

        /// <summary>
        /// What the played character has on their mind about this local, for writing the suggested
        /// replies in their voice. Empty with no life.
        /// </summary>
        public string PlayerSelf(string localId)
        {
            if (Life == null) return "";
            var sb = new System.Text.StringBuilder();
            if (!string.IsNullOrEmpty(Life.Voice)) sb.Append("How ").Append(Player.Name).Append(" talks: ").Append(Life.Voice).Append("\n");
            sb.Append("What ").Append(Player.Name).Append(" has on their mind:\n");
            if (Self != null)
                foreach (var p in Self.People)
                    if (p.Id == localId) sb.Append("- Their own note on you, written to them, so \"you\" in it means ").Append(Player.Name).Append(": ").Append(p.Note).Append("\n");
            string carrying = Things.InHandsWords();
            if (carrying.Length > 0) sb.Append("- Is holding ").Append(carrying).Append(".\n");
            sb.Append("- Has ").Append(Money.Format(Economy.Cents)).Append(".");
            foreach (var due in Life.Owed)
            {
                long left = Economy.Remaining(due.Id);
                if (left <= 0) continue;
                sb.Append(" Owes ").Append(Money.Format(left)).Append(" for ").Append(due.Label);
                int dueDay = GameClock.DayOf(Economy.DueAbs(due));
                sb.Append(dueDay >= Clock.Day ? (dueDay == Clock.Day ? ", due today" : ", due day " + dueDay) : ", overdue").Append(".");
            }
            sb.Append("\n");
            string standing = Standing(localId);
            if (standing.Length > 0) sb.Append(standing);
            int from, to;
            if (Economy.ShiftOn(Clock.Day, out from, out to))
                sb.Append("- Works ").Append(TimeUtil.FormatHm(from)).Append(" to ").Append(TimeUtil.FormatHm(to)).Append(" today at ").Append(Residents.PlaceName(Life.Job.Place)).Append(".\n");
            return sb.ToString().TrimEnd('\n');
        }

        /// <summary>
        /// Where the played character stands with a roof, the goals they are held to, and anyone
        /// they have arranged to leave with, for writing their suggested replies. So a player with
        /// nowhere to sleep is offered the words to ask for a floor.
        /// </summary>
        string Standing(string localId)
        {
            var sb = new System.Text.StringBuilder();
            if (Housing != null && Housing.Active)
            {
                if (Housing.Host != null)
                    sb.Append("- Is sleeping on ").Append(Housing.Host == localId ? "your" : Residents.Defs[Housing.Host].Name + "'s").Append(" floor, night ").Append(Housing.State.HostNights + 1).Append(".\n");
                else if (!Housing.Housed)
                    sb.Append("- Has lost their home. The locks were changed. Has nowhere to sleep tonight.\n");
                else if (Housing.State.Status == "notice" && Housing.State.LockoutAbs >= 0)
                    sb.Append("- A final notice is on the door: the locks change ").Append(Goals.By(this, Housing.State.LockoutAbs).Replace("by ", "")).Append(" unless the rent is paid.\n");
            }
            foreach (var goal in Goals.Open(this))
            {
                if (goal.Kind == "rent" || goal.Kind == "roof") continue;
                if (goal.Kind == "along")
                {
                    if (goal.Who == localId) sb.Append("- Has arranged to leave town with you, ").Append(Goals.By(this, goal.ByAbs).Replace("by ", "")).Append(", from ").Append(Residents.PlaceName(goal.Place)).Append(".\n");
                    else sb.Append("- Has arranged to leave town for good with ").Append(Residents.Defs[goal.Who].Name).Append(". Has told nobody else.\n");
                    continue;
                }
                sb.Append("- Has on their mind: ").Append(Goals.Line(this, goal)).Append(".\n");
            }
            return sb.ToString();
        }

        public void Save()
        {
            if (string.IsNullOrEmpty(SavePath)) return;
            var data = new SaveData();
            Residents.WriteTo(data);
            data.Life = Life == null ? "" : Life.Id;
            data.Story = Story.State;
            data.Economy = Economy.State;
            data.Phone = Phone.State;
            data.Town = Town.State;
            data.Carry = Things.Carry;
            data.Stark = Stark.State;
            data.Leaving = Leaving.State;
            data.Housing = Housing.State;
            data.Body = Body.State;
            data.Work = Employment.State;
            data.Ending = Ending;
            data.PlayerX = PlayerX; data.PlayerZ = PlayerZ; data.HasPlayerPosition = HasPlayerPosition;
            SaveSystem.Save(SavePath, data);
        }

        /// <summary>True when a save was found and restored.</summary>
        public bool TryLoadSave()
        {
            var data = SaveSystem.Load(SavePath);
            if (data == null) return false;
            if ((data.Life ?? "") != (Life == null ? "" : Life.Id)) return false;   // A save from another life.
            Residents.ReadFrom(data);
            Town.Restore(data.Town);
            Things.Carry = data.Carry ?? new CarryState();
            if (Things.Carry.Pocket == null) Things.Carry.Pocket = new List<HeldItem>();
            Stark.Restore(data.Stark);
            Watch.Resync();
            if (Life != null)
            {
                Story.State = data.Story ?? new StoryState();
                Economy.State = data.Economy ?? new EconomyState { Cents = Money.Cents(Life.Money) };
                Phone.State = data.Phone ?? new PhoneState();
                if (Story.State.Flags == null) Story.State.Flags = new Dictionary<string, string>();
                if (Story.State.Fired == null) Story.State.Fired = new List<string>();
                if (Story.State.Journal == null) Story.State.Journal = new List<JournalEntry>();
                Leaving.State = data.Leaving ?? new LeavingState();
                if (Leaving.State.Told == null) Leaving.State.Told = new List<string>();
                if (Leaving.State.StoodUp == null) Leaving.State.StoodUp = new List<string>();
                Housing.Restore(data.Housing);
                Body.Restore(data.Body);
                Employment.Restore(data.Work);
                Ending = data.Ending;
                lifeTickedAt = Clock.AbsMinute;
            }
            PlayerX = data.PlayerX; PlayerZ = data.PlayerZ; HasPlayerPosition = data.HasPlayerPosition;
            return true;
        }
    }
}
