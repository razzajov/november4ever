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

    static class Tests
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
            return GameSession.Load(Path.Combine(root, "Assets", "StreamingAssets", "Data"), null, save, llm);
        }

        public static async Task<int> Run()
        {
            Clock();
            Whereabouts();
            await Tagging();
            await Suggestions();
            await TemplatesAndTraces();
            await Thinking();
            ContentLines();
            await FailedCalls();
            await Plans();
            await MemoryAndGossip();
            await SaveRoundTrip();
            await PromptContents();
            Console.WriteLine(passed + " checks passed, " + failed + " failed.");
            return failed == 0 ? 0 : 1;
        }

        static void Clock()
        {
            var c = new GameClock(1, 0);
            c.RealSecondsPerDay = 24 * 60;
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
                var g = GameSession.Load(data, null, null, llm);
                g.Clock.Set(1, 10 * 60 + 5);
                string shipped = g.Conversation.BuildSystemPrompt("tyler");

                Directory.Delete(prompts, true);
                g = GameSession.Load(data, null, null, llm);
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
                try { GameSession.Load(data, null, null, new ScriptedLlm()); } catch (InvalidDataException) { mismatch = true; }
                Check(mismatch, "a local marked adult with a child's age does not load");
                File.WriteAllText(tylerFile, File.ReadAllText(tylerFile).Replace("\"adult\": true", "\"adult\": false"));
                var g2 = GameSession.Load(data, null, null, new ScriptedLlm());
                string child = g2.Conversation.BuildSystemPrompt("tyler");
                Check(!child.Contains("Attraction and romance"), "a child local never gets romance notes");
                Check(child.Contains("Nobody under 18") && child.Contains("You are 12, a child") && child.Contains("use move leave at once"), "a child local is told to leave, even when the prompt file has been rewritten");

                File.WriteAllText(tylerFile, File.ReadAllText(tylerFile).Replace("\"age\": 12", "\"age\": 0"));
                bool refused = false;
                try { GameSession.Load(data, null, null, new ScriptedLlm()); }
                catch (InvalidDataException e) { refused = e.Message.Contains("age"); }
                Check(refused, "a local with no age does not load");
            }
            finally { try { Directory.Delete(data, true); } catch (Exception) { } }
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
            Check(p.Length < 15000, "prompt stays small: " + p.Length);
            Check(!p.Contains("truck story"), "secrets far beyond current trust are not in the prompt");

            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("tyler");
            for (int i = 0; i < 20; i++) { llm.Replies.Enqueue(Ok); await g.Conversation.Say("line " + i); }
            var last = llm.Calls[llm.Calls.Count - 1];
            Check(last.Count <= ConversationEngine.MaxTurnsInPrompt + 1 && last[1].Role == "user", "history sent to the model is capped and starts on the player's turn");
        }
    }
}
