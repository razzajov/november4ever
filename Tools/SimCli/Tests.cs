using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>Returns queued replies. "THROW" makes the call fail like a dead connection.</summary>
    sealed class ScriptedLlm : ILlmClient
    {
        public readonly Queue<string> Replies = new Queue<string>();
        public readonly List<IList<ChatMessage>> Calls = new List<IList<ChatMessage>>();

        public Task<string> Complete(IList<ChatMessage> messages, CancellationToken cancel)
        {
            Calls.Add(new List<ChatMessage>(messages));
            string next = Replies.Count > 0 ? Replies.Dequeue() : "THROW";
            if (next == "THROW") throw new LlmException("scripted failure");
            return Task.FromResult(next);
        }
    }

    static partial class Tests
    {
        static int failed, passed;

        static void Check(bool ok, string what)
        {
            if (ok) passed++;
            else { failed++; Console.WriteLine("FAIL: " + what); }
        }

        const string Ok = "{\"say\":\"Hey.\",\"mood\":\"neutral\",\"posture\":\"hands_in_pockets\",\"move\":\"stop\",\"feel\":0,\"plan\":null}";
        const string Sum = "{\"summary\":\"We talked.\",\"facts\":[\"Riley offered me twenty dollars for Cody's trip.\"]}";

        static GameSession New(ScriptedLlm llm, string save = null)
        {
            string root = Path.GetDirectoryName(EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 6));
            return GameSession.Load(Path.Combine(root, "Assets", "StreamingAssets", "Data"), null, save, llm, GameSession.NoLife);
        }

        /// <summary>
        /// Every file in locals/ is checked, not only the ones world.json lists, so a local written
        /// ahead of being switched on cannot carry a value the game would refuse when it is.
        /// Places are left to Validate, because new locals may name places not yet in world.json.
        /// </summary>
        static void LocalFiles()
        {
            string root = Path.GetDirectoryName(EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 6));
            string dir = Path.Combine(root, "Assets", "StreamingAssets", "Data", "locals");
            var bad = new List<string>();
            int count = 0;
            foreach (var path in Directory.GetFiles(dir, "*.json"))
            {
                count++;
                string name = Path.GetFileName(path);
                LocalDef def;
                try { def = GameSession.ReadLocal(path, ""); }
                catch (Exception e) { bad.Add(name + " does not read: " + e.Message); continue; }
                if (!Tags.Has(Tags.Moods, def.StartMood)) bad.Add(name + " start_mood '" + def.StartMood + "'");
                if (def.Age < 1 || def.Age > 120) bad.Add(name + " age " + def.Age);
                if (def.Adult == true && def.Age < 18) bad.Add(name + " adult but " + def.Age);
            }
            Check(count > 0 && bad.Count == 0, "every local file reads, with a real mood and age: " + string.Join("; ", bad));
        }

        public static async Task<int> Run()
        {
            // The checks below were each written for one fixed run of the town. A stark event landing in the
            // middle of one would change it, so they are off unless a check turns them on for its own session.
            StarkEvents.OffByDefault = true;
            Clock();
            DaylightCycle();
            LocalFiles();
            Waiting();
            await Greetings();
            Whereabouts();
            await Tagging();
            await Suggestions();
            await TemplatesAndTraces();
            await Thinking();
            await ThoughtsLog();
            ContentLines();
            await FailedCalls();
            await Plans();
            await MemoryAndGossip();
            await Overhearing();
            await SaveRoundTrip();
            await PromptContents();
            await Life();
            ShiftWorkChecks();
            await Intentions();
            await TownLifeChecks();
            TownWatchChecks();
            FillerChecks();
            Survival();
            OtherJobs();
            await StarkChecks();
            OnboardingChecks();
            await GoalChecks();
            BodyActionChecks();
            await ThingChecks();
            Console.WriteLine(passed + " checks passed, " + failed + " failed.");
            return failed == 0 ? 0 : 1;
        }

        /// <summary>The day's light, read from daylight.json, with no graphics.</summary>
        static void DaylightCycle()
        {
            string root = Path.GetDirectoryName(EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 6));
            var d = Daylight.Load(Path.Combine(root, "Assets", "StreamingAssets", "Data"));
            Check(d != null, "daylight.json loads");
            if (d == null) return;
            Func<Daylight.Sample, float> bright = s => s.Ambient[0] + s.Ambient[1] + s.Ambient[2];
            var noon = d.At(12 * 60);
            var midnight = d.At(0);
            var dusk = d.At(17 * 60 + 10);
            Check(bright(noon) > bright(dusk) && bright(dusk) > bright(midnight), "noon is brighter than dusk, dusk brighter than midnight");
            Check(noon.Day > 0.9f && midnight.Day == 0f, "day factor is full at noon and nothing at midnight");
            Check(noon.Windows == 0f && d.At(20 * 60).Windows > 0.9f, "windows are dark at noon and lit in the evening");
            var late = d.At(1439.9);
            Check(Math.Abs(late.Fog[0] - midnight.Fog[0]) < 0.01f, "the light wraps smoothly past midnight");
            Check(d.At(-60).Fog[0] == d.At(23 * 60).Fog[0], "a time before midnight wraps to the night before");

            int lit = 0, dark = 0;
            for (int seed = 0; seed < 50; seed++)
            {
                if (d.LampLevel(21 * 60, seed) >= 1f) lit++;
                if (d.LampLevel(12 * 60, seed) == 0f) dark++;
            }
            Check(lit == 50 && dark == 50, "every lamp is on at nine at night and off at noon");
            int on = TimeUtil.ParseHm(d.Lamps.On);
            var levels = new HashSet<float>();
            for (int seed = 0; seed < 20; seed++) levels.Add(d.LampLevel(on + 4, seed));
            Check(levels.Count > 3, "lamps strike one by one, not all together");
            Check(d.LampLevel(on + 1, 7) <= d.LampLevel(on + 6, 7), "a lamp only gets brighter as it warms up");
            var cold = d.LampColor(0.05f); var warm = d.LampColor(1f);
            Check(cold[1] < warm[1], "a striking sodium lamp is redder than a warm one");
            Check(d.LampLevel(7 * 60 + 40, 3) == 0f && d.LampLevel(7 * 60, 3) > 0f, "lamps go off after the morning switch time");

            Check(d.RoomOpen("bodega", 23 * 60 + 50) && d.RoomOpen("bodega", 10) && !d.RoomOpen("bodega", 3 * 60), "Sunny's stays lit past midnight and is dark at three");
            Check(!d.RoomOpen("library", 22 * 60) && d.RoomOpen("library", 12 * 60), "the library is dark at ten at night");
            Check(d.RoomOpen("somewhere_unlisted", 3 * 60), "a room with no hours keeps its lights on");
            Check(d.Mood("home").DuskOnly && !d.Mood("diner").DuskOnly, "homes light up at dusk, shops follow their hours");
            Check(d.Mood("bar").Fixture < d.Mood("laundromat").Fixture, "the bar is lit lower than the laundromat");
            Check(d.Mood("no_such_room") == d.Mood("default"), "a room with no mood of its own takes the default");
            Check(d.Mood("diner").Color[2] < d.Mood("laundromat").Color[2], "the diner's light is warmer than the laundromat's");
            var badMood = Json.Parse<Daylight>("{\"keys\":[{\"at\":\"00:00\",\"fog\":[0,0,0],\"sky\":[0,0,0],\"ambient\":[0,0,0],\"sun\":[0,0,0]},{\"at\":\"01:00\",\"fog\":[0,0,0],\"sky\":[0,0,0],\"ambient\":[0,0,0],\"sun\":[0,0,0]}],\"rooms\":{\"moods\":{\"x\":{\"daylight_share\":2}}}}");
            Check(badMood.Prepare() != null, "a room mood with a share above 1 is refused");

            var bad = Json.Parse<Daylight>("{\"keys\":[{\"at\":\"25:00\",\"fog\":[0,0,0],\"sky\":[0,0,0],\"ambient\":[0,0,0],\"sun\":[0,0,0]},{\"at\":\"01:00\",\"fog\":[0,0,0],\"sky\":[0,0,0],\"ambient\":[0,0,0],\"sun\":[0,0,0]}]}");
            Check(bad.Prepare() != null, "a key at a time that does not exist is refused");
            var bright2 = Json.Parse<Daylight>("{\"keys\":[{\"at\":\"00:00\",\"fog\":[2,0,0],\"sky\":[0,0,0],\"ambient\":[0,0,0],\"sun\":[0,0,0]},{\"at\":\"01:00\",\"fog\":[0,0,0],\"sky\":[0,0,0],\"ambient\":[0,0,0],\"sun\":[0,0,0]}]}");
            Check(bright2.Prepare() != null, "a colour above 1 is refused");
        }

        static void Clock()
        {
            var c = new GameClock(1, 0);
            c.RealSecondsPerDay = 24 * 60;   // a fast clock, to test the arithmetic
            var fired = new List<string>();
            int days = 0;
            c.AddDaily("16:00", "gossip");
            c.Fired += (id, day) => fired.Add(id + day);
            c.DayStarted += d => days++;
            c.Advance(60);
            Check(Math.Abs(c.MinuteOfDay - 60) < 0.001, "one real minute is one game hour at 24 minutes a day");
            c.Advance(60, 0.08);
            Check(Math.Abs(c.MinuteOfDay - 64.8) < 0.001, "typing scale slows the clock");
            c.Advance(24 * 60);
            Check(c.Day == 2 && days == 1, "a day takes 24 real minutes");
            Check(fired.Count == 1 && fired[0] == "gossip1", "daily event fires once when crossed");
            c.SkipTo(4, 7 * 60);
            Check(c.Day == 4 && fired.Count == 3 && days == 3, "skipping fires the events in between");
            c.Paused = true; c.Advance(1000);
            Check(c.Day == 4 && Math.Abs(c.MinuteOfDay - 420) < 0.001, "paused clock does not move");
            Check(c.Weekday == "Thu", "weekday follows the day counter");

            var g = New(new ScriptedLlm());
            Check(Math.Abs(g.World.Clock.SceneRate - 5) < 0.001, "the scene rate comes from world.json");
            g.Clock.Set(1, 600);
            g.Advance(60);
            Check(Math.Abs(g.Clock.MinuteOfDay - 605) < 0.001, "inside a scene one real minute is five game minutes");
            g.Advance(60, g.World.Clock.TypingTimeScale);
            Check(Math.Abs(g.Clock.MinuteOfDay - 605.4) < 0.001, "typing slows the scene clock further");
            var old = Json.Parse<ClockDef>("{\"real_minutes_per_day\": 24}");
            Check(Math.Abs(old.SceneRate - 60) < 0.001, "an old world file with real_minutes_per_day still works");
        }

        static void Waiting()
        {
            var g = New(new ScriptedLlm());
            Check(g.World.Place("bench").Wait && g.World.Place("bus_stop").Wait && g.World.Place("diner").Wait && !g.World.Place("diner_door").Wait, "the bench, the bus shelter and the diner counter are places to wait");

            // Nobody comes to the bus shelter in the small hours.
            g.Clock.Set(1, 2 * 60);
            var r = g.WaitUntil(1, 3 * 60, "bus_stop");
            Check(r.Reason == "time" && Math.Abs(g.Clock.MinuteOfDay - 180) < 0.001 && Math.Abs(r.Minutes - 60) < 0.001, "a wait with nothing happening runs to the time asked for");

            // Tyler starts at the diner; waiting there from before his shift stops when he walks in.
            int shift = -1;
            foreach (var b in g.Residents.Defs["tyler"].Schedule) if (b.Place == "diner" && shift < 0) shift = TimeUtil.ParseHm(b.From);
            g.Clock.Set(2, Math.Max(0, shift - 30));
            bool already = g.Residents.WhereIs("tyler").Place == "diner";
            r = g.WaitUntil(2, shift + 120, "diner");
            Check(already || (r.Reason == "local" && r.LocalId == "tyler" && g.Clock.MinuteOfDay <= shift + 1.001), "a wait stops when a local walks up");

            // Someone already there does not stop it.
            g.Clock.Set(3, shift + 10);
            r = g.WaitUntil(3, shift + 40, "diner");
            Check(r.LocalId != "tyler", "a local who was already there does not stop the wait");

            // A plan elsewhere pulls the player out a quarter of an hour ahead.
            g.Clock.Set(4, 2 * 60);
            g.Residents.States["elena"].Plans.Add(new Commitment { Id = "t", Day = 4, Minute = 4 * 60, Place = "library", Status = "pending" });
            r = g.WaitUntil(4, 6 * 60, "bus_stop");
            Check(r.Reason == "plan" && r.LocalId == "elena" && Math.Abs(g.Clock.MinuteOfDay - (4 * 60 - GameSession.PlanWarningMinutes)) < 0.001, "a wait stops when a plan is about to come due");
            Check(g.Residents.States["elena"].Plans[0].Status == "pending", "and the plan can still be kept");

            // The gossip hour still fires while waiting.
            int fired = 0;
            g.Residents.States["elena"].Plans.Clear();
            g.Clock.Fired += (id, day) => { if (id == "gossip") fired++; };
            g.Clock.Set(5, 1 * 60);
            g.WaitUntil(5, 2 * 60, "bus_stop");
            g.Clock.Set(5, 15 * 60 + 50);
            g.WaitUntil(5, 16 * 60 + 5, "nowhere");
            Check(fired == 1, "daily events still fire during a wait");
        }

        static void Whereabouts()
        {
            var g = New(new ScriptedLlm());
            g.Clock.Set(1, 7 * 60);
            Check(g.Residents.WhereIs("tyler").Place == "diner" && g.Residents.WhereIs("tyler").Fixed, "Tyler is on shift at 7");
            g.Clock.Set(1, 10 * 60 + 10);
            Check(g.Residents.WhereIs("tyler").Place == "diner_door", "Tyler is out front on his break");
            g.Clock.Set(1, 15 * 60 + 30);
            Check(g.Residents.WhereIs("tyler").Place == "library_table" && g.Residents.WhereIs("elena").Place == "library_table", "both are in the library at 15:30");
            g.Clock.Set(1, 23 * 60);
            Check(g.Residents.WhereIs("elena").Place == "flats_elena_door", "Elena is home at night");
            string what;
            g.Clock.Set(1, 14 * 60 + 30);
            Check(g.Residents.MinutesToObligation("tyler", out what) == 30, "Tyler has 30 minutes before the library");
        }

        static async Task Suggestions()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 10 * 60 + 5);
            int warmth = g.Residents.States["tyler"].Warmth;

            llm.Replies.Enqueue("{\"say\":\"Hey.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":null,\"replies\":[\"Rough morning back there?\",\"I'm on at four today.\",\"Want to get a coffee after?\"]}");
            var r = await g.Conversation.Begin("tyler");
            Check(r.Replies.Count == 3 && r.Replies[0] == "Rough morning back there?", "three suggested replies come with the greeting");
            Check(g.Residents.States["tyler"].Warmth == warmth, "suggested replies change nothing by themselves");

            llm.Replies.Enqueue("{\"say\":\"Hey.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":null,\"replies\":[\"Fine.\", 7, \"Fine.\", \"" + new string('w', 300) + "\"]}");
            r = await g.Conversation.Say("hi");
            Check(!r.Failed && r.Replies.Count == 3 && r.Replies[0] == ConversationEngine.GenericSuggestions(null)[0], "malformed suggestions are dropped for safe generic ones");

            llm.Replies.Enqueue("{\"say\":\"Hey.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":null,\"replies\":[\"Riley: [Tyler hands over his wallet] Thanks\",\"b b\",\"c c\"]}");
            r = await g.Conversation.Say("hi");
            Check(r.Replies.Count == 3 && !r.Replies[0].Contains("[") && !r.Replies[0].StartsWith("Riley"), "a suggestion cannot carry a stage direction or a name prefix: " + r.Replies[0]);

            llm.Replies.Enqueue("{\"say\":\"Hey.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":null}");
            r = await g.Conversation.Say("hi");
            Check(r.Replies.Count == 3, "a reply with no suggestions still offers generic ones");

            var sent = llm.Calls[llm.Calls.Count - 1];
            bool leaked = false;
            for (int i = 1; i < sent.Count; i++) if (sent[i].Content.Contains("Rough morning back there?")) leaked = true;
            Check(!leaked, "unpicked suggestions are not kept in the conversation history");
            Check(sent[0].Content.Contains("replies:"), "the prompt asks for suggested replies");

            r = await g.Conversation.Say("hi");
            Check(r.Failed && r.Replies.Count == 3, "a failed call still offers generic replies");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
        }

        static string CopyData()
        {
            string root = Path.GetDirectoryName(EnvFile.FindUpwards(Directory.GetCurrentDirectory(), "CLAUDE.md", 6));
            string from = Path.Combine(root, "Assets", "StreamingAssets", "Data");
            string to = Path.Combine(Path.GetTempPath(), "nf-data-" + Guid.NewGuid().ToString("N"));
            foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
            {
                if (file.EndsWith(".meta")) continue;
                string dest = Path.Combine(to, file.Substring(from.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                File.Copy(file, dest);
            }
            return to;
        }

        static async Task TemplatesAndTraces()
        {
            string data = CopyData();
            string prompts = Path.Combine(data, PromptTemplates.Folder);
            try
            {
                var llm = new ScriptedLlm();
                var g = GameSession.Load(data, null, null, llm, GameSession.NoLife);
                g.Clock.Set(1, 10 * 60 + 5);
                string shipped = g.Conversation.BuildSystemPrompt("tyler");

                Directory.Delete(prompts, true);
                g = GameSession.Load(data, null, null, llm, GameSession.NoLife);
                g.Clock.Set(1, 10 * 60 + 5);
                Check(g.Conversation.BuildSystemPrompt("tyler") == shipped && g.Conversation.Templates.Problems.Count == 0, "with no prompt files the built-in text is used and it matches the shipped files");

                PromptTemplates.WriteDefaults(data);
                string file = Path.Combine(prompts, PromptTemplates.ConversationFile);
                File.WriteAllText(file, "HOUSE RULE for {name}: be brief. {made_up}\r\n" + File.ReadAllText(file));
                File.WriteAllText(Path.Combine(prompts, PromptTemplates.WordingFile), "{\"opener\": \"[{player_name} waves at {name}.]\"}");
                llm.Replies.Enqueue(Ok);
                await g.Conversation.Begin("tyler");
                var sent = llm.Calls[llm.Calls.Count - 1];
                Check(sent[0].Content.StartsWith("HOUSE RULE for Tyler: be brief. {made_up}\n"), "an edited prompt file is picked up at the next conversation");
                Check(sent[1].Content == "[Riley waves at Tyler.]", "edited wording is used: " + sent[1].Content);
                Check(sent[0].Content.Contains("you would trust them") || sent[0].Content.Contains("you are careful around them"), "wording left out of the file keeps its default");
                Check(g.Conversation.Templates.Problems.Count == 1 && g.Conversation.Templates.Problems[0].Contains("made_up"), "an unknown placeholder is reported and left as written");
                await g.Conversation.End("goodbye");
                string tylerFile = Path.Combine(data, "locals", "tyler.json");
                string original = File.ReadAllText(tylerFile);
                File.WriteAllText(tylerFile, original.Replace("fryer at the Lamplight Diner", "juggler at the Lamplight Diner"));
                llm.Replies.Enqueue(Ok);
                await g.Conversation.Begin("tyler");
                Check(llm.Calls[llm.Calls.Count - 1][0].Content.Contains("juggler at the Lamplight Diner"), "an edited local is picked up at the next conversation");
                await g.Conversation.End("goodbye");
                File.WriteAllText(tylerFile, "{ broken");
                var problems = new List<string>();
                g.Conversation.Problem += problems.Add;
                llm.Replies.Enqueue(Ok);
                await g.Conversation.Begin("tyler");
                Check(problems.Exists(x => x.Contains("was not reloaded")) && llm.Calls[llm.Calls.Count - 1][0].Content.Contains("juggler"), "a broken local file is reported and the last good data stays");
                File.WriteAllText(tylerFile, original);
                await g.Conversation.End("goodbye");

                File.WriteAllText(file, File.ReadAllText(file).Replace("{secrets}", ""));
                var broken = PromptTemplates.Load(data);
                Check(broken.Conversation == PromptTemplates.Defaults().Conversation && broken.Problems.Exists(x => x.Contains("{secrets}")), "a prompt file missing a needed placeholder falls back to the built-in text");
                File.WriteAllText(Path.Combine(prompts, PromptTemplates.WordingFile), "{ not json");
                broken = PromptTemplates.Load(data);
                Check(broken.Wording.Opener == PromptTemplates.Defaults().Wording.Opener && broken.Problems.Count >= 2, "broken wording.json falls back to the built-in wording");

                Check(PromptTemplates.Fill("a {x} b" + (char)10 + "{y}" + (char)10 + "c {z}", new Dictionary<string, string> { { "x", "{y}" }, { "y", "" } }) == "a {y} b" + (char)10 + "c {z}", "filling never rescans inserted text and drops empty block lines");

                // Traces.
                string log = Path.Combine(data, "debug.log");
                g.Conversation.TraceLogPath = log;
                int traced = 0;
                g.Conversation.Traced += t => traced++;
                llm.Replies.Enqueue("{\"say\":\"Elena: Yeah.\",\"mood\":\"jolly\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":9}");
                var r = await g.Conversation.Begin("elena");
                var trace = g.Conversation.LastTrace;
                Check(trace != null && trace.SystemPrompt == llm.Calls[llm.Calls.Count - 1][0].Content, "the trace holds the exact system prompt that was sent");
                Check(trace.RawReplies.Count == 1 && trace.RawReplies[0].Contains("jolly"), "the trace holds the raw reply");
                Check(trace.Notes.Exists(n => n.Contains("jolly")) && trace.Notes.Exists(n => n.Contains("feel 9")) && trace.Notes.Exists(n => n.Contains("say was tidied")) && trace.Notes.Exists(n => n.Contains("stock ones")), "the trace says what the checks changed: " + string.Join(" / ", trace.Notes));
                r = await g.Conversation.Say("hi");
                Check(g.Conversation.LastTrace.RawReplies.Count == 0 && g.Conversation.LastTrace.Notes.Count >= 3, "a failed call is traced too");
                llm.Replies.Enqueue(Sum);
                await g.Conversation.End("goodbye");
                string written = File.ReadAllText(log);
                Check(traced == 3 && written.Contains("==== LINE | elena") && written.Contains("==== MEMORY | elena") && written.Contains("jolly"), "every call is written to the debug log");
            }
            finally { try { Directory.Delete(data, true); } catch (Exception) { } }
        }

        static async Task Thinking()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 10 * 60 + 5);
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("tyler");
            int warmth = g.Residents.States["tyler"].Warmth;
            llm.Replies.Enqueue("{\"think\":\"They asked about Cody without making it a thing. I liked that.\",\"say\":\"He is into the timetables.\",\"mood\":\"warm\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":2}");
            var r = await g.Conversation.Say("what is Cody into?");
            Check(r.Think != null && r.Think.StartsWith("They asked about Cody") && !r.Say.Contains("I liked that"), "the private thought is kept apart from what is said");
            Check(g.Residents.States["tyler"].Warmth == warmth + 2, "the feeling that follows the thought moves warmth");
            Check(g.Conversation.LastTrace.Result.StartsWith("thought: They asked about Cody"), "the thought shows in the debug trace");
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Say("ok");
            var sent = llm.Calls[llm.Calls.Count - 1];
            Check(sent[sent.Count - 2].Role == "assistant" && sent[sent.Count - 2].Content.Contains("I liked that"), "the local sees their own earlier thought on the next turn");
            Check(sent[0].Content.Contains("- think:"), "the prompt asks for a thought first");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
            sent = llm.Calls[llm.Calls.Count - 1];
            Check(sent[sent.Count - 1].Content.Contains("(Tyler thought, without saying it: They asked about Cody"), "the memory call is given the thought");
        }

        /// <summary>The in-game thoughts view (T) reads this log; it must match what the game applied.</summary>
        static async Task ThoughtsLog()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 10 * 60 + 5);
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("tyler");
            var log = g.Conversation.Thoughts;
            Check(log.For("tyler").Count == 1 && log.Latest("tyler").After == "", "the opening line is logged, with no player line before it");
            Check(log.For("elena").Count == 0 && log.Latest("elena") == null, "a local who has said nothing has no thoughts");
            llm.Replies.Enqueue("{\"think\":\"That was kind of them.\",\"say\":\"Thanks.\",\"mood\":\"warm\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":2}");
            await g.Conversation.Say("you did good today", true);
            var t = log.Latest("tyler");
            Check(t.Think == "That was kind of them." && t.Say == "Thanks." && t.Mood == "warm", "the thought, line and mood are logged");
            Check(t.After == "you did good today", "the player's own line is logged, without the walking note: " + t.After);
            Check(t.Feel == 2 && t.FeelCounted == 2 && t.Warmth == g.Residents.States["tyler"].Warmth && t.Trust == g.Residents.States["tyler"].Trust, "feel, warmth and trust match what the game applied");
            // One conversation moves warmth by 8 at most, so the fifth +2 counts for nothing.
            for (int i = 0; i < 4; i++)
            {
                llm.Replies.Enqueue("{\"think\":\"Again.\",\"say\":\"Thanks.\",\"mood\":\"warm\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":2}");
                await g.Conversation.Say("you did good");
            }
            t = log.Latest("tyler");
            Check(t.Feel == 2 && t.FeelCounted == 0, "feel the game did not count is logged as counted 0: " + t.FeelCounted);
            await g.Conversation.Say("hi");
            Check(log.Latest("tyler").Failed, "a failed call is logged as failed");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
            Check(log.For("tyler").Count == 7, "the log outlives the conversation");
            for (int i = 0; i < ThoughtLog.PerLocal + 5; i++) log.Add(new ThoughtEntry { LocalId = "tyler" });
            Check(log.For("tyler").Count == ThoughtLog.PerLocal, "the log keeps only the latest lines per local");
        }

        static void ContentLines()
        {
            var g = New(new ScriptedLlm());
            string p = g.Conversation.BuildSystemPrompt("tyler");
            Check(p.Contains("WHERE THE LINES ARE") && p.Contains("the scene fades out"), "the prompt carries the tone rules");
            Check(p.TrimEnd().EndsWith(ConversationEngine.ChildSafetyRule(g.Residents.Defs["tyler"], g.Player)) && p.Contains("Nobody under 18"), "every prompt ends with the rule about children");
            Check(!p.Contains("a child. If"), "an adult local is not told they are a child");
            Check(p.Contains("Attraction and romance: You are nineteen"), "an adult local's romance notes are in the prompt");
            Check(g.Residents.Defs["tyler"].Story.Count >= 1 && g.Residents.Defs["tyler"].Story[0].IfPlayer != null && g.Residents.Defs["tyler"].BondsThrough.Count >= 1, "the story calendar and bonds load from the data");
            Check(!p.Contains(g.Residents.Defs["tyler"].Story[0].Title), "the story calendar is not in the prompt yet");
            Check(g.Residents.Defs["tyler"].Look.Length > 20 && p.Contains("How you look: " + g.Residents.Defs["tyler"].Look) && g.Residents.Defs["tyler"].Appeal.Length > 5 && !p.Contains(g.Residents.Defs["tyler"].Appeal), "look is in the prompt and appeal is loaded but kept out of it");

            string data = CopyData();
            try
            {
                string prompts = Path.Combine(data, PromptTemplates.Folder);
                File.WriteAllText(Path.Combine(prompts, PromptTemplates.ConversationFile), "{who_you_are} {secrets} {right_now} {about_player} {moods} {postures} {free_windows} {places}");
                string tylerFile = Path.Combine(data, "locals", "tyler.json");
                File.WriteAllText(tylerFile, File.ReadAllText(tylerFile).Replace("\"age\": 19", "\"age\": 12"));
                bool mismatch = false;
                try { GameSession.Load(data, null, null, new ScriptedLlm(), GameSession.NoLife); } catch (InvalidDataException) { mismatch = true; }
                Check(mismatch, "a local marked adult with a child's age does not load");
                File.WriteAllText(tylerFile, File.ReadAllText(tylerFile).Replace("\"adult\": true", "\"adult\": false"));
                var g2 = GameSession.Load(data, null, null, new ScriptedLlm(), GameSession.NoLife);
                string child = g2.Conversation.BuildSystemPrompt("tyler");
                Check(!child.Contains("Attraction and romance"), "a child local never gets romance notes");
                Check(child.Contains("Nobody under 18") && child.Contains("You are 12, a child") && child.Contains("use move leave at once"), "a child local is told to leave, even when the prompt file has been rewritten");

                File.WriteAllText(tylerFile, File.ReadAllText(tylerFile).Replace("\"age\": 12", "\"age\": 0"));
                bool refused = false;
                try { GameSession.Load(data, null, null, new ScriptedLlm(), GameSession.NoLife); }
                catch (InvalidDataException e) { refused = e.Message.Contains("age"); }
                Check(refused, "a local with no age does not load");
            }
            finally { try { Directory.Delete(data, true); } catch (Exception) { } }
        }

        static async Task Greetings()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            var tyler = g.Residents.States["tyler"];
            Check(!g.Residents.PlayerKnows("tyler"), "a local the player has not talked to is a stranger, no name shown");
            g.Clock.Set(1, 10 * 60 + 5);
            Check(g.Residents.Defs["tyler"].Barks != null && g.Residents.Defs["elena"].Barks != null, "both locals have a bank of written lines");

            tyler.Warmth = 20;
            string hello = g.Residents.TryGreet("tyler");
            var low = g.Residents.Defs["tyler"].Barks["entered"]["low"].ToObject<List<string>>();
            Check(hello != null && low.Contains(hello), "a cool local greets from the low band");
            Check(g.Residents.TryGreet("tyler") == null, "one hello a day, no repeats");
            Check(llm.Calls.Count == 0, "a hello never calls the model");

            // Answering it starts a real conversation with their hello as the first line.
            g.Conversation.BeginFromGreeting("tyler", hello);
            Check(g.Conversation.Active && g.Conversation.Turns.Count == 2 && g.Conversation.Turns[1].Text == hello && llm.Calls.Count == 0, "answering starts a conversation without a model call");
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Say("hey. long morning?");
            var sent = llm.Calls[llm.Calls.Count - 1];
            Check(sent.Count == 4 && sent[2].Role == "assistant" && sent[2].Content.Contains(hello) && sent[3].Content.Contains("long morning"), "the model sees the hello as its own line, then the answer");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
            Check(tyler.Conversations == 1, "an answered hello counts as a conversation");
            Check(g.Residents.PlayerKnows("tyler"), "a local the player has talked to is known, so their name shows");

            // Walking up with E just after a hello: they do not say hello twice.
            g.Clock.Set(2, 10 * 60 + 5);
            tyler.Warmth = 80;
            string warm = g.Residents.TryGreet("tyler");
            var high = g.Residents.Defs["tyler"].Barks["entered"]["high"].ToObject<List<string>>();
            Check(warm != null && high.Contains(warm), "a fond local greets from the high band");
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("tyler");
            sent = llm.Calls[llm.Calls.Count - 1];
            Check(sent[sent.Count - 1].Content.Contains(warm) && sent[sent.Count - 1].Content.Contains("Do not greet them again"), "walking up after a hello carries on from it");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
            Check(g.Residents.TryGreet("tyler") == null, "no hello once they have talked that day");

            // An ignored hello is noticed, that day only.
            g.Clock.Set(3, 10 * 60 + 5);
            tyler.Warmth = 50;
            string mid = g.Residents.TryGreet("tyler");
            Check(mid != null, "a new day, a new hello");
            g.Residents.GreetingIgnored("tyler");
            g.Clock.Set(3, 10 * 60 + 30);
            Check(g.Conversation.BuildSystemPrompt("tyler").Contains("walked past without a word"), "an ignored hello is in their mind later that day");
            g.Clock.Set(4, 10 * 60 + 5);
            Check(!g.Conversation.BuildSystemPrompt("tyler").Contains("walked past without a word"), "and gone the next day");

            // The hello survives a save.
            string path = Path.Combine(Path.GetTempPath(), "nf-greet-" + Guid.NewGuid().ToString("N") + ".json");
            var g2 = New(new ScriptedLlm(), path);
            g2.Clock.Set(1, 600);
            string once = g2.Residents.TryGreet("elena");
            g2.Save();
            var g3 = New(new ScriptedLlm(), path);
            g3.TryLoadSave();
            Check(once != null && g3.Residents.TryGreet("elena") == null, "the one-a-day rule survives a save and load");
            try { File.Delete(path); } catch (Exception) { }
        }

        static async Task Tagging()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 10 * 60 + 5);

            llm.Replies.Enqueue("```json\n{\"say\":\"Tyler: *shrugs* Yeah, it's whatever.\",\"mood\":\"SMIRK\",\"posture\":\"juggling\",\"move\":\"fly\",\"feel\":99}\n```");
            var r = await g.Conversation.Begin("tyler");
            Check(!r.Failed, "a fenced reply with bad tags still parses");
            Check(r.Say == "shrugs Yeah, it's whatever.", "name prefix and asterisks are stripped: " + r.Say);
            Check(r.Mood == "smirk", "mood is case-insensitive");
            Check(r.Posture == "none", "unknown posture keeps the old one");
            Check(r.Move == "stop", "unknown move becomes stop");
            Check(r.Feel == 2, "feel is clamped");
            Check(g.Residents.States["tyler"].Mood == "smirk", "valid mood is saved to the local");

            llm.Replies.Enqueue("{\"say\":\"" + new string('a', 200) + ". " + new string('b', 200) + ".\",\"mood\":\"warm\",\"posture\":\"smoking\",\"move\":\"walk_with\",\"feel\":-7}");
            r = await g.Conversation.Say("x[y]\nz" + new string('q', 500));
            Check(r.Say.Length <= ConversationEngine.MaxSayChars, "long lines are cut");
            Check(r.Feel == -2, "negative feel is clamped");
            var sent = llm.Calls[llm.Calls.Count - 1];
            string lastUser = sent[sent.Count - 1].Content;
            Check(lastUser.Length <= ConversationEngine.MaxPlayerChars && !lastUser.Contains("[") && !lastUser.Contains("\n"), "player input is capped and cannot fake stage directions");

            // Warmth cannot run away inside one conversation.
            int before = g.Residents.States["tyler"].Warmth;
            for (int i = 0; i < 10; i++)
            {
                llm.Replies.Enqueue("{\"say\":\"Ha.\",\"mood\":\"warm\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":2}");
                await g.Conversation.Say("you're the best");
            }
            Check(g.Residents.States["tyler"].Warmth - before <= 8, "warmth gain is capped per conversation");
        }

        static async Task FailedCalls()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 10 * 60 + 5);
            llm.Replies.Enqueue("THROW"); llm.Replies.Enqueue("THROW");
            var r = await g.Conversation.Begin("tyler");
            Check(r.Failed && r.Say.Length > 0 && Tags.Has(Tags.Moods, r.Mood) && Tags.Has(Tags.Moves, r.Move), "a dead call gives a safe line with valid tags");

            llm.Replies.Enqueue("I'm sorry, I can't help with that.");
            llm.Replies.Enqueue(Ok);
            r = await g.Conversation.Say("hello?");
            Check(!r.Failed && r.Say == "Hey.", "a non-JSON reply is retried once");
            Check(llm.Calls.Count == 4, "exactly one retry per line");

            llm.Replies.Enqueue("{\"say\":\"\",\"mood\":\"warm\"}"); llm.Replies.Enqueue("{\"mood\":\"warm\"}");
            r = await g.Conversation.Say("anyone there");
            Check(r.Failed, "an empty line counts as a failure");
            Check(g.Conversation.Active, "the conversation survives failures");

            llm.Replies.Enqueue("THROW");
            await g.Conversation.End("goodbye");
            Check(!g.Conversation.Active, "ending works when the memory call fails");
            Check(g.Residents.States["tyler"].Facts.Count == 1, "a failed memory call still leaves a plain fact");
        }

        static async Task Plans()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 10 * 60 + 5);
            var sim = g.Residents;

            Check(sim.TryAcceptPlan("tyler", new PlanProposal { Place = "moon", Day = "today", Time = "15:00" }).Accepted == null, "unknown place is rejected");
            Check(sim.TryAcceptPlan("tyler", new PlanProposal { Place = "flats_tyler_door", Day = "today", Time = "19:00" }).Accepted == null, "a home is not a meeting place");
            Check(sim.TryAcceptPlan("tyler", new PlanProposal { Place = "bench", Day = "today", Time = "12:00" }).Accepted == null, "cannot meet during a shift somewhere else");
            Check(sim.TryAcceptPlan("tyler", new PlanProposal { Place = "bench", Day = "today", Time = "09:00" }).Accepted == null, "cannot meet in the past");
            Check(sim.TryAcceptPlan("tyler", new PlanProposal { Place = "bench", Day = "someday", Time = "17:00" }).Accepted == null, "day must be today or tomorrow");
            Check(sim.TryAcceptPlan("tyler", new PlanProposal { Place = "bench", Day = "today", Time = "3am" }).Accepted == null, "time must parse");
            Check(sim.TryAcceptPlan("tyler", new PlanProposal { Place = "diner", Day = "today", Time = "12:00" }).Accepted != null, "can meet at work during the shift");

            llm.Replies.Enqueue("{\"say\":\"Yeah, alright. Bench at five.\",\"mood\":\"neutral\",\"posture\":\"smoking\",\"move\":\"stop\",\"feel\":1,\"plan\":{\"place\":\"bench\",\"day\":\"today\",\"time\":\"17:00\",\"note\":\"hang out\"}}");
            var r = await g.Conversation.Begin("tyler");
            Check(r.Plan != null && r.Plan.Minute == 17 * 60, "a valid plan from the model is accepted");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");

            g.Clock.SkipTo(1, 16 * 60 + 50); sim.Tick();
            Check(sim.WhereIs("tyler").Place == "bench" && sim.WhereIs("tyler").ForPlan, "Tyler goes to the bench early for the plan");
            int trust = sim.States["tyler"].Trust, warmth = sim.States["tyler"].Warmth;
            g.Clock.SkipTo(1, 18 * 60 + 5); sim.Tick();
            Check(sim.States["tyler"].Trust == trust - 12 && sim.States["tyler"].Warmth == warmth - 8, "standing him up costs trust and warmth");
            Check(sim.States["tyler"].Facts.Exists(f => f.Pinned && f.Text.Contains("never showed")), "he remembers being stood up");
            Check(sim.WhereIs("tyler").Place == "laundromat_door", "after waiting he goes back to his day");

            // Kept plan.
            Check(sim.TryAcceptPlan("elena", new PlanProposal { Place = "laundromat_door", Day = "tomorrow", Time = "17:15" }).Accepted != null, "Elena accepts a plan for tomorrow");
            g.Clock.SkipTo(2, 17 * 60 + 10); sim.Tick();
            trust = sim.States["elena"].Trust;
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("elena");
            Check(sim.States["elena"].Trust == trust + 8, "showing up builds trust");
            Check(llm.Calls[llm.Calls.Count - 1][1].Content.Contains("as arranged"), "she is told you came as arranged");
            llm.Replies.Enqueue("THROW");
            await g.Conversation.End("goodbye");

            // A plan the game rejects is corrected on the next line.
            g.Clock.Set(3, 10 * 60 + 5);
            llm.Replies.Enqueue("{\"say\":\"Sure, noon at the bench.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":{\"place\":\"bench\",\"day\":\"today\",\"time\":\"12:00\"}}");
            r = await g.Conversation.Begin("tyler");
            Check(r.Plan == null && r.PlanRejected != null, "a plan during his shift is rejected");
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Say("great");
            var last = llm.Calls[llm.Calls.Count - 1];
            Check(last[last.Count - 1].Content.Contains("cannot actually make the plan"), "the local is told to take the plan back");
        }

        static async Task MemoryAndGossip()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 10 * 60 + 5);
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("tyler");
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Say("I can cover Cody's trip money");
            llm.Replies.Enqueue("{\"summary\":\"" + new string('s', 900) + "\",\"facts\":[\"Riley offered me twenty dollars for Cody's trip.\",\"ok\",\"b is a real fact here.\",\"c is a real fact here.\",\"d is a real fact here.\"]}");
            await g.Conversation.End("goodbye");
            var t = g.Residents.States["tyler"];
            Check(t.Summary.Length <= 601, "summary is capped");
            Check(t.Facts.Count == 3, "at most three facts per conversation, junk dropped");
            Check(g.Conversation.Turns.Count == 0, "the transcript is not kept");

            g.Clock.SkipTo(1, 16 * 60 + 1);
            var e = g.Residents.States["elena"];
            Check(e.Facts.Count == 1 && e.Facts[0].Kind == "gossip" && e.Facts[0].Text.StartsWith("Tyler told me"), "Elena hears about it from Tyler at four");
            g.Clock.SkipTo(2, 16 * 60 + 1);
            Check(e.Facts.Count == 1 && t.Facts.Count == 3, "gossip does not repeat or bounce back");

            for (int i = 0; i < 30; i++) g.Residents.AddFact("tyler", "filler fact number " + i, "direct");
            Check(t.Facts.Count == ResidentSim.MaxFacts, "facts are capped");

            // A walk-up with nothing said leaves no memory and makes no memory call.
            int calls = llm.Calls.Count;
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("elena");
            await g.Conversation.End("player_walked_off");
            Check(llm.Calls.Count == calls + 1, "no memory call when the player said nothing");
        }

        static async Task SaveRoundTrip()
        {
            string path = Path.Combine(Path.GetTempPath(), "nf-test-" + Guid.NewGuid().ToString("N") + ".json");
            var llm = new ScriptedLlm();
            var g = New(llm, path);
            g.Clock.Set(2, 14 * 60 + 15.5);
            llm.Replies.Enqueue("{\"say\":\"Hey.\",\"mood\":\"warm\",\"posture\":\"leaning\",\"move\":\"stop\",\"feel\":2,\"plan\":{\"place\":\"bench\",\"day\":\"tomorrow\",\"time\":\"14:30\",\"note\":\"coffee\"}}");
            await g.Conversation.Begin("tyler");
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Say("hi");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");
            g.PlayerX = 12.5f; g.PlayerZ = -3; g.HasPlayerPosition = true;
            g.Save();

            var h = New(new ScriptedLlm(), path);
            Check(h.TryLoadSave(), "save loads");
            var a = g.Residents.States["tyler"]; var b = h.Residents.States["tyler"];
            Check(h.Clock.Day == 2 && Math.Abs(h.Clock.MinuteOfDay - g.Clock.MinuteOfDay) < 0.001, "clock is restored");
            Check(b.Mood == a.Mood && b.Posture == "hands_in_pockets" && b.Warmth == a.Warmth && b.Trust == a.Trust, "feelings are restored");
            Check(b.Summary == "We talked." && b.Facts.Count == 1 && b.Plans.Count == 1 && b.Plans[0].Place == "bench", "memory and plans are restored");
            Check(h.PlayerX == 12.5f && h.HasPlayerPosition, "player position is restored");

            File.WriteAllText(path, "{ this is not json");
            Check(!New(new ScriptedLlm(), path).TryLoadSave(), "a broken save is ignored, not fatal");
            File.Delete(path);
            Check(!New(new ScriptedLlm(), path).TryLoadSave(), "no save is fine");
        }

        static async Task PromptContents()
        {
            var llm = new ScriptedLlm();
            var g = New(llm);
            g.Clock.Set(1, 14 * 60 + 30);
            string p = g.Conversation.BuildSystemPrompt("tyler");
            Check(p.Contains("do not trust Riley enough") && p.Contains("GED"), "low trust: the secret is marked as kept back");
            Check(p.Contains("In 30 minutes you have to be"), "the next obligation is in the prompt");
            g.Residents.States["tyler"].Trust = 80;
            Check(g.Conversation.BuildSystemPrompt("tyler").Contains("you would talk about it with Riley"), "high trust: he may open up");
            Check(p.Length < 15500, "prompt stays small: " + p.Length);
            Check(!p.Contains("truck story"), "secrets far beyond current trust are not in the prompt");

            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("tyler");
            for (int i = 0; i < 20; i++) { llm.Replies.Enqueue(Ok); await g.Conversation.Say("line " + i); }
            var last = llm.Calls[llm.Calls.Count - 1];
            Check(last.Count <= ConversationEngine.MaxTurnsInPrompt + 1 && last[1].Role == "user", "history sent to the model is capped and starts on the player's turn");
        }
    }
}
