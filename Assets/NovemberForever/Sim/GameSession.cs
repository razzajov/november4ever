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
        /// <summary>"time" when the wait ran its course, "local" when someone turned up, "plan" when a plan is nearly due.</summary>
        public string Reason;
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
        public ResidentSim Residents;
        public ConversationEngine Conversation;
        public LlmSettings Llm;
        public string SavePath;
        public float PlayerX, PlayerZ;
        public bool HasPlayerPosition;

        /// <summary>Loads every data file under dataDir. llm may be null to build the real client from llm.json.</summary>
        public static GameSession Load(string dataDir, string envFilePath, string savePath, ILlmClient llm = null)
        {
            var g = new GameSession();
            g.World = Json.Parse<WorldDef>(File.ReadAllText(Path.Combine(dataDir, "world.json")));
            g.Player = Json.Parse<PlayerDef>(File.ReadAllText(Path.Combine(dataDir, "player.json")));

            if (g.Player == null || g.Player.Age < 1 || g.Player.Age > 120) throw new InvalidDataException("player.json: needs an age (a whole number of years). The game has to know who is an adult");
            var locals = new List<LocalDef>();
            foreach (var id in g.World.Locals)
            {
                var def = Json.Parse<LocalDef>(File.ReadAllText(Path.Combine(dataDir, "locals", id + ".json")));
                string problem = Validate(def, g.World);
                if (problem != null) throw new InvalidDataException("locals/" + id + ".json: " + problem);
                locals.Add(def);
            }

            int startMinute = Math.Max(0, TimeUtil.ParseHm(g.World.Clock.StartTime));
            g.Clock = new GameClock(g.World.Clock.StartDay, startMinute);
            g.Clock.RealSecondsPerDay = GameClock.MinutesPerDay * 60.0 / g.World.Clock.SceneRate;
            g.Clock.AddDaily(g.World.Clock.GossipTime, "gossip");

            g.Residents = new ResidentSim(g.World, g.Player, locals, g.Clock);

            if (llm == null)
            {
                g.Llm = LlmSettings.Load(File.ReadAllText(Path.Combine(dataDir, "llm.json")), EnvFile.Read(envFilePath));
                llm = new OpenAiCompatClient(g.Llm);
            }
            g.Conversation = new ConversationEngine(g.Residents, llm, dataDir);
            g.SavePath = savePath;
            return g;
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
            Residents.Tick();
        }

        /// <summary>Sleep until the wake time on the next morning.</summary>
        public void SleepUntilMorning()
        {
            int wake = Math.Max(0, TimeUtil.ParseHm(World.Clock.WakeTime));
            int day = Clock.MinuteOfDay < wake ? Clock.Day : Clock.Day + 1;
            Clock.SkipTo(day, wake);
            Residents.Tick();
        }

        /// <summary>How long before a plan the player is pulled out of a wait, so they can still get there.</summary>
        public const int PlanWarningMinutes = 15;

        /// <summary>
        /// Let time pass at a place until the given time. Stops early when a local turns up there
        /// or a plan with the player is about to come due. Story calendar events will stop it too
        /// once they exist. Sleep is not interrupted; this is.
        /// </summary>
        public WaitResult WaitUntil(int day, int minute, string placeId)
        {
            double start = Clock.AbsMinute, target = GameClock.Abs(day, minute);
            var result = new WaitResult { Reason = "time" };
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
                Residents.Tick();
                if (result.Reason != "time") break;

                foreach (var id in Residents.Defs.Keys)
                {
                    bool at = Residents.WhereIs(id).Place == placeId;
                    if (at && !here.Contains(id)) { result.Reason = "local"; result.LocalId = id; break; }
                    if (!at) here.Remove(id);
                }
            }
            result.Minutes = Clock.AbsMinute - start;
            return result;
        }

        public void Save()
        {
            if (string.IsNullOrEmpty(SavePath)) return;
            var data = new SaveData();
            Residents.WriteTo(data);
            data.PlayerX = PlayerX; data.PlayerZ = PlayerZ; data.HasPlayerPosition = HasPlayerPosition;
            SaveSystem.Save(SavePath, data);
        }

        /// <summary>True when a save was found and restored.</summary>
        public bool TryLoadSave()
        {
            var data = SaveSystem.Load(SavePath);
            if (data == null) return false;
            Residents.ReadFrom(data);
            PlayerX = data.PlayerX; PlayerZ = data.PlayerZ; HasPlayerPosition = data.HasPlayerPosition;
            return true;
        }
    }
}
