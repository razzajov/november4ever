using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    /// <summary>Buying, carrying and handing things over, with no graphics and a scripted model.</summary>
    static partial class Tests
    {
        static string OfferLine(string extra, string plan = "null")
        {
            return "{\"think\":\"That would be kind of them.\",\"say\":\"Sure. Thanks.\",\"mood\":\"neutral\",\"posture\":\"none\",\"move\":\"stop\",\"feel\":0,\"plan\":" + plan
                + (extra == null ? "" : "," + extra) + ",\"replies\":[\"Okay then.\",\"I had a long day.\",\"See you around.\"]}";
        }

        /// <summary>Puts the player at a counter at a time of day 1 and buys one thing. Returns what went wrong, or null.</summary>
        static string BuyAt(GameSession g, string place, string item)
        {
            g.PlayerPlace = place;
            return g.Things.Buy(place, item);
        }

        static async Task ThingChecks()
        {
            var llm = new ScriptedLlm();
            var g = Tyler(llm);
            var things = g.Things;
            var sim = g.Residents;
            Check(g.ShopProblem == null && things.Settings.Shops.Count == 3 && things.Settings.Item("coffee") != null, "shop.json loads: " + (g.ShopProblem ?? things.Settings.Shops.Count + " counters"));
            Check(things.Settings.Shops.All(s => g.World.Place(s.Place) != null && s.Sells.All(x => things.Settings.Item(x.Item) != null && x.Price > 0)), "every counter is a real place selling real things at a price");

            // ---- Buying ----
            g.Clock.Set(1, 10 * 60);
            long before = g.Economy.Cents;
            g.PlayerPlace = "library";
            Check(things.Buy("diner", "coffee") != null && g.Economy.Cents == before, "nothing is bought from across town");
            Check(BuyAt(g, "library", "coffee") != null, "nothing is sold where there is no counter");
            Check(BuyAt(g, "diner", "beer") != null, "the diner does not sell beer");
            Check(BuyAt(g, "bar", "soda") != null && g.Economy.Cents == before, "the bar is shut at ten in the morning");
            string beer = BuyAt(g, "bodega", "beer");
            Check(beer != null && beer.Contains("19") && g.Economy.Cents == before, "nobody sells a beer to a nineteen-year-old: " + beer);

            Check(BuyAt(g, "diner", "coffee") == null, "a coffee at the diner");
            Check(g.Economy.Cents == before - 125, "it costs what the price file says: " + Money.Format(before - g.Economy.Cents));
            Check(g.Economy.State.Ledger.Last().Cents == -125 && g.Economy.State.Ledger.Last().Note.Contains("coffee"), "and it is on the ledger: " + g.Economy.State.Ledger.Last().Note);
            Check(things.Carry.Right != null && things.Carry.Right.Item == "coffee" && things.Carry.Left == null, "it is in the right hand");
            Check(BuyAt(g, "diner", "sandwich") == null && things.Carry.Left != null && things.Carry.Left.Item == "sandwich", "a second thing goes in the left");
            string full = BuyAt(g, "diner", "tea");
            Check(full != null && full.Contains("hands") && things.All().Count == 2, "a third thing has nowhere to go: " + full);
            Check(BuyAt(g, "bodega", "cigarettes") == null && things.Carry.Pocket.Count == 1 && things.Find("cigarettes").UsesLeft == 20, "a pack of cigarettes goes in a pocket, hands full or not");
            Check(things.InHandsWords() == "a coffee and a sandwich", "what anyone can see: " + things.InHandsWords());

            // ---- Carrying ----
            var coffee = things.Find("coffee");
            Check(!things.IsCold(coffee) && things.Describe(coffee) == "a coffee, still hot", "a fresh coffee is hot");
            g.Clock.Set(1, 10 * 60 + 25); g.Tick();
            Check(things.IsCold(coffee) && things.Describe(coffee) == "a coffee, gone cold", "twenty-five minutes on, it has gone cold");
            Check(!things.IsCold(things.Find("sandwich")), "a sandwich does not go cold");
            string drank = things.Use(coffee);
            Check(drank != null && drank.Contains("cold") && things.Find("coffee") == null && things.Carry.Right == null, "drinking it empties the hand: " + drank);
            Check(things.Use(things.Find("cigarettes")) == "You smoke a cigarette." && things.Find("cigarettes").UsesLeft == 19, "smoking one leaves nineteen");
            long mid = g.Economy.Cents;
            g.Economy.State.Cents = 50;
            Check(BuyAt(g, "diner", "coffee") != null && g.Economy.Cents == 50 && things.Carry.Right == null, "with fifty cents there is no coffee");
            g.Economy.State.Cents = mid;

            // ---- Handing over: the game decides what it means ----
            var elena = sim.States["elena"];
            Check(!sim.IsAsleep("elena", g.Clock.AbsMinute) && sim.Stance("elena") != "avoid", "Elena is up and not keeping away");
            Check(BuyAt(g, "diner", "tea") == null, "a tea for Elena");
            var tea = things.Find("tea");
            Check(things.Give("elena", tea, false).Problem != null && things.Find("tea") != null, "she has to be within reach");
            int warmth = elena.Warmth, trust = elena.Trust;
            var gave = things.Give("elena", tea);
            Check(gave.Problem == null && gave.Taken && gave.Liked && !gave.Cold && things.Find("tea") == null, "Elena takes the tea");
            Check(elena.Warmth == warmth + 2 && elena.Trust == trust && gave.Warmth == 2, "tea is her kind of thing: warmth " + warmth + " to " + elena.Warmth);
            Check(elena.Facts.Any(f => f.Kind == "gift" && f.Text.Contains("brought me a tea from the Lamplight Diner")), "and she remembers who brought it, from where");
            Check(g.DoingOf("elena").Hands == "drink" && g.DoingOf("elena").Prop == "mug", "she has it in her hand and drinks it: " + g.DoingOf("elena"));
            Check(things.Give("elena", things.Find("sandwich")).Taken == false && things.Find("sandwich") != null, "with her hands full she does not take a sandwich too");
            g.Clock.Set(1, 11 * 60); g.Tick();
            Check(things.HeldBy("elena") == null && elena.Holding == null && g.DoingOf("elena").Prop != "mug", "half an hour on, the tea is finished");
            warmth = elena.Warmth;
            int facts = elena.Facts.Count;
            Check(things.Give("elena", things.Find("sandwich")).Taken && elena.Warmth == warmth && elena.Facts.Count == facts, "a second thing the same day is taken, and buys nothing");
            Check(g.DoingOf("elena").Hands == "eat", "she eats the sandwich");

            // Coffee for someone who only drinks tea, the next day.
            g.Clock.Set(2, 10 * 60); g.Tick();
            Check(things.Carry.Left == null, "her hands and ours are empty the next morning");
            BuyAt(g, "diner", "coffee");
            warmth = elena.Warmth;
            gave = things.Give("elena", things.Find("coffee"));
            Check(gave.Taken && !gave.Liked && elena.Warmth == warmth && elena.Facts.Any(f => f.Text.Contains("Not my kind of thing")), "Elena takes a coffee to be polite, and it moves nothing");

            // Cold coffee for someone who lives on it.
            g.Clock.Set(2, 12 * 60); g.Tick();
            var jo = sim.States["jo"];
            Check(things.HasTaste(sim.Defs["jo"], things.Settings.Item("coffee")) && things.WorthTo(sim.Defs["jo"], things.Settings.Item("coffee")) == 2, "Jo's own day says coffee is her kind of thing");
            BuyAt(g, "bodega", "coffee");
            g.Clock.Set(2, 12 * 60 + 30); g.Tick();
            warmth = jo.Warmth;
            gave = things.Give("jo", things.Find("coffee"));
            Check(gave.Taken && gave.Cold && jo.Warmth == warmth + 1 && jo.Facts.Any(f => f.Text.Contains("cold by the time")), "cold, it is worth less, and she remembers it was cold");

            // Cigarettes: one out of the pack, only to someone who smokes, never to a child.
            var pack = things.Find("cigarettes");
            var kid = things.Give("cody", pack);
            Check(kid.Problem != null && pack.UsesLeft == 19 && !sim.States["cody"].Facts.Any(f => f.Kind == "gift"), "nobody hands an eleven-year-old a cigarette: " + kid.Problem);
            var sunny = things.Give("sunny", pack);
            Check(sunny.Problem == null && !sunny.Taken && pack.UsesLeft == 19 && sim.States["sunny"].Facts.Any(f => f.Text.Contains("did not take it")), "Sunny does not smoke, says no, and remembers being asked");
            Check(things.Give("elena", pack).Taken == false, "nor does Elena");
            warmth = sim.States["marcus"].Warmth;
            g.Clock.Set(2, 15 * 60); g.Tick();
            var smoke = things.Give("marcus", pack);
            Check(smoke.Taken && smoke.Item.Id == "cigarette" && pack.UsesLeft == 18 && sim.States["marcus"].Warmth == warmth + 2, "Marcus takes one out of the pack");
            Check(g.DoingOf("marcus").Hands == "smoke" && g.DoingOf("marcus").Prop == "cigarette", "and smokes it: " + g.DoingOf("marcus"));

            // Asleep.
            g.Clock.Set(3, 3 * 60); g.Tick();
            g.Economy.State.Cents = 5000;
            Check(BuyAt(g, "bodega", "soda") != null, "Sunny's is shut at three in the morning");
            g.Clock.Set(3, 23 * 60 + 30); g.Tick();
            Check(BuyAt(g, "bodega", "soda") == null, "and open at half past eleven at night");
            string sleeper = sim.Defs.Keys.FirstOrDefault(id => sim.IsAsleep(id, g.Clock.AbsMinute));
            Check(sleeper != null && things.Give(sleeper, things.Find("soda")).Problem != null && things.Find("soda") != null, "nobody asleep is handed anything");
            g.SleepUntilMorning();
            Check(things.Carry.Right == null && things.Carry.Left == null && things.Find("cigarettes") != null, "going to bed, the hands are emptied and the pockets are not");

            // ---- Offers: the model proposes, the game decides ----
            string no;
            Check(things.TryOffer("elena", "caviar", "today", null, out no) == null && no.Contains("not something sold"), "nobody can be promised what the town does not sell");
            Check(things.TryOffer("elena", "cigarettes", "today", null, out no) == null && no.Contains("would not take"), "or what they would never take: " + no);
            Check(things.TryOffer("cody", "beer", "today", null, out no) == null, "or a beer, to a child");
            Check(things.TryOffer("elena", "tea", "next week", null, out no) == null, "the when has to be one the game knows");
            var deb = sim.States["deb"];
            g.Clock.Set(g.Clock.Day, 10 * 60); g.Tick();
            int day = g.Clock.Day;

            // Proposed by the model in a line, kept by handing it over.
            llm.Replies.Enqueue(OfferLine("\"offer\":{\"item\":\"tea\",\"when\":\"today\"}"));
            var reply = await g.Conversation.Begin("elena");
            Check(reply.Offer != null && reply.Offer.Item == "tea" && things.OpenOffers("elena").Count == 1 && GameClock.MinuteOf(reply.Offer.ByAbs) == 22 * 60, "an offer in a line is recorded, due by ten tonight");
            string prompt = g.Conversation.BuildSystemPrompt("elena");
            Check(prompt.Contains("said they would bring you a tea, by 22:00 today"), "she knows she is expecting it");
            Check(prompt.Contains("- offer:") && prompt.Contains("Items: coffee, tea"), "the prompt explains the offer tag and what can be brought");
            llm.Replies.Enqueue(OfferLine("\"offer\":{\"item\":\"tea\",\"when\":\"soon\"}"));
            reply = await g.Conversation.Say("I'll get you that tea.");
            Check(reply.Offer == null && reply.Notes.Any(n => n.Contains("already expecting")) && things.OpenOffers("elena").Count == 1, "the same offer twice is one offer");
            llm.Replies.Enqueue(OfferLine("\"offer\":{\"item\":\"a pony\",\"when\":\"soon\"}"));
            reply = await g.Conversation.Say("And a pony.");
            Check(reply.Offer == null && reply.Notes.Any(n => n.Contains("offer ignored")), "an offer of something that does not exist is thrown out and noted");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");

            BuyAt(g, "diner", "tea");
            Check(g.Conversation.BuildSystemPrompt("elena").Contains(g.Player.Name + " is holding a tea."), "she can see what is in the player's hands");
            warmth = elena.Warmth; trust = elena.Trust;
            var tea2 = things.Find("tea");
            gave = things.Give("elena", tea2);
            Check(gave.Kept != null && gave.Kept.Status == "kept" && things.OpenOffers("elena").Count == 0, "handing it over keeps the offer");
            Check(elena.Trust == trust + 5 && elena.Warmth == warmth + 2 + 2, "kept: trust " + trust + " to " + elena.Trust + ", warmth " + warmth + " to " + elena.Warmth);
            Check(elena.Facts.Any(f => f.Pinned && f.Text.Contains("said they would bring me a tea and did")), "and it is a thing she will not forget");

            // The moment itself goes to the model as something that happened, not as speech.
            string words = g.Conversation.HandOverWords("elena", gave, tea2.From);
            Check(words.StartsWith("[") && words.Contains("hands you a tea from the Lamplight Diner") && words.Contains("said they would bring you one") && words.Contains("your kind of thing"), "the hand-over is written to her: " + words);
            g.Conversation.HappensFirst(words);
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Begin("elena");
            var sent = llm.Calls[llm.Calls.Count - 1];
            Check(sent[sent.Count - 1].Content.Contains("hands you a tea") && sent[0].Content.Contains("You have a tea in your hand"), "walking up and handing it over opens the conversation with it");
            llm.Replies.Enqueue(Ok);
            await g.Conversation.Happens("Tyler shrugs.");
            sent = llm.Calls[llm.Calls.Count - 1];
            Check(sent[sent.Count - 1].Content == "[Tyler shrugs.]", "something that happens mid-conversation is a stage line");
            llm.Replies.Enqueue(Sum);
            await g.Conversation.End("goodbye");

            // Broken: said, and never brought.
            warmth = deb.Warmth; trust = deb.Trust;
            var offer = things.TryOffer("deb", "coffee", "soon", null, out no);
            Check(offer != null && offer.ByAbs == g.Clock.AbsMinute + 90, "soon is an hour and a half");
            g.WaitUntil(day, 11 * 60 + 15, "bench", false);
            Check(offer.Status == "pending" && deb.Trust == trust, "inside the time, nothing has happened");
            int guard = 0;
            while (g.Clock.AbsMinute < GameClock.Abs(day, 12 * 60) - 0.01 && guard++ < 50) g.WaitUntil(day, 12 * 60, "bench", false);
            Check(offer.Status == "broken" && deb.Trust <= trust - 5 + 0 && deb.Warmth <= warmth - 3 + 0, "past it, the offer is broken: trust " + trust + " to " + deb.Trust + ", warmth " + warmth + " to " + deb.Warmth);
            Check(deb.Facts.Any(f => f.Pinned && f.Kind == "gift" && f.Text.Contains("never did")), "and she remembers that too");
            BuyAt(g, "diner", "coffee");
            if (!sim.IsAsleep("deb", g.Clock.AbsMinute))
            {
                trust = deb.Trust;
                Check(things.Give("deb", things.Find("coffee")).Kept == null && deb.Trust == trust, "a coffee after the fact does not mend the broken offer");
            }
            else things.Drop(things.Find("coffee"));

            // Something to bring along to a plan is due when the plan is.
            reply = null;
            int hour = 8;
            for (; hour <= 21 && (reply == null || reply.Plan == null); hour++)
                reply = g.Conversation.ParseReply("elena", OfferLine(null, "{\"place\":\"bench\",\"day\":\"tomorrow\",\"time\":\"" + hour.ToString("00") + ":00\",\"note\":\"tea on the bench\",\"bring\":\"tea\"}"), out no);
            hour--;
            Check(reply != null && reply.Plan != null && reply.Offer != null && reply.Offer.PlanId == reply.Plan.Id
                && reply.Offer.ByAbs == GameClock.Abs(day + 1, hour * 60) + ResidentSim.PlanWaitMinutes, "a plan to bring a tea makes an offer due when the plan is");
            string badPlan = "{\"place\":\"the moon\",\"day\":\"tomorrow\",\"time\":\"15:00\",\"note\":\"x\",\"bring\":\"soda\"}";
            reply = g.Conversation.ParseReply("elena", OfferLine(null, badPlan), out no);
            Check(reply != null && reply.Plan == null && reply.Offer == null, "no plan, nothing to bring to it");

            // ---- Save and load ----
            string path = Path.Combine(Path.GetTempPath(), "nf-things-" + Guid.NewGuid().ToString("N") + ".json");
            g.SavePath = path;
            BuyAt(g, "diner", "sandwich");
            BuyAt(g, "diner", "coffee");
            things.Give("marcus", things.Find("cigarettes"));
            g.Save();
            var h = Tyler(new ScriptedLlm(), path);
            Check(h.TryLoadSave(), "a save with things in it loads");
            Check(h.Things.Carry.Right != null && h.Things.Carry.Right.Item == things.Carry.Right.Item && h.Things.Find("cigarettes").UsesLeft == things.Find("cigarettes").UsesLeft, "what was carried is still carried");
            Check(h.Things.OpenOffers("elena").Count == 1 && h.Residents.States["deb"].Offers.Any(o => o.Status == "broken"), "offers are saved with the people they were made to");
            Check((h.Residents.States["marcus"].Holding != null) == (sim.States["marcus"].Holding != null), "and what was in a local's hand");
            File.Delete(path);

            // ---- An older player, for the bar ----
            var r = New(new ScriptedLlm());
            r.Economy.State.Cents = 2000;
            r.Clock.Set(1, 17 * 60); r.Tick();
            Check(BuyAt(r, "bar", "beer") == null && r.Economy.Cents == 2000 - 250, "at twenty-four, a beer at the Millrace is $2.50");
            var nadia = r.Things.Give("nadia", r.Things.Find("beer"));
            Check(!nadia.Taken && nadia.Problem == null && r.Things.Find("beer") != null, "Nadia does not take a beer from anyone");
            string worker = r.Residents.Defs.Keys.FirstOrDefault(id => r.Residents.WhereIs(id).Fixed && r.Residents.Defs[id].Age >= 21 && id != "nadia" && id != "hank" && id != "sunny" && !r.Residents.IsAsleep(id, r.Clock.AbsMinute));
            var atWork = worker == null ? null : r.Things.Give(worker, r.Things.Find("beer"));
            Check(atWork != null && !atWork.Taken && atWork.Why.Contains("working"), "nobody takes a beer on shift: " + worker);
            string minor = r.Residents.Defs.Keys.First(id => r.Residents.Defs[id].Age < 21 && !r.Residents.IsAsleep(id, r.Clock.AbsMinute));
            Check(r.Things.Give(minor, r.Things.Find("beer")).Problem != null, "and nobody under twenty-one is handed one");

            // A broken price file sells nothing and says why.
            string problem;
            string dir = Path.Combine(Path.GetTempPath(), "nf-shop-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, ShopSettings.FileName), "{\"items\":[{\"id\":\"coffee\",\"name\":\"a coffee\"}],\"shops\":[{\"place\":\"nowhere\",\"sells\":[{\"item\":\"coffee\",\"price\":1}]}]}");
            var broken = ShopSettings.Load(dir, g.World, out problem);
            Check(problem != null && problem.Contains("nowhere") && broken.Shops.Count == 0, "a price file with a place that does not exist is refused: " + problem);
            Directory.Delete(dir, true);
        }
    }
}
