using System.Collections.Generic;
using System.Linq;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    static partial class Tests
    {
        /// <summary>What locals do with their bodies, from the written activities: sitting, lying down, leaning, and what is in the hand.</summary>
        static void BodyActionChecks()
        {
            var g = Town(new ScriptedLlm(), 11);
            var body = g.Doings;
            Check(g.BodyProblem == null && body.Rules.Count > 5, "body_actions.json loads: " + (g.BodyProblem ?? body.Rules.Count + " rules"));
            Check(new BodyActionSettings().Seats, "with nothing said, the town's seats are in use");

            Check(body.For("coffee at the Lamplight counter, same stool as always", "diner").ToString() == "sit + drink (mug)", "a coffee at the counter is sitting with a mug");
            Check(body.For("working the fryer through lunch", "diner").ToString() == "stand", "working through lunch is not eating lunch");
            Check(body.For("having a smoke outside the diner before the shift", "diner_door").ToString() == "lean + smoke (cigarette)", "a smoke out front is leaning with a cigarette");
            Check(body.For("asleep on the cot in the back room of the garage", "dales_garage").Body == "lie", "asleep is lying down");
            Check(body.For("moving her washing to the dryer, half-asleep", "laundromat_door").Body == "stand", "half-asleep is still on her feet");
            Check(body.For("lunch and a sleep in the chair in room 9", "care_home").Body == "sit", "asleep in a chair is sitting");
            Check(body.For("on her stool at the Millrace at four sharp: a quarter in the jukebox, the same Patsy Cline song, one drink", "bar").ToString() == "sit + drink (glass)", "a stool and one drink");
            Check(body.For("walking down Depot Road to the night shift with his lunch box and his thermos", "bus_stop").ToString() == "stand + carry (bag)", "a lunch box is carried, not eaten");
            Check(body.For("waiting for Riley", "bench").ToString() == "stand", "anything the rules do not know is standing");
            Check(body.For(null, null).ToString() == "stand", "no activity is standing");

            Check(body.For("working the fryer through lunch", "diner", "sit", "smoke").ToString() == "sit + smoke (cigarette)", "what a block says outright wins over the rules");
            Check(body.For("coffee at the Lamplight counter", "diner", "juggle", "fly").ToString() == "sit + drink (mug)", "an action nobody knows is ignored");
            Check(body.For("asleep at home", "bar", null, "smoke").Hands == "none", "nobody smokes lying down");

            Check(body.For("running down Mill Street to the old mill gates", "mill_gate").Pace == "run" && body.For("running lunch and counting the drawer at two", "diner").Pace == "walk", "someone out running runs; running lunch is not that");
            Check(BodyActionSettings.HasPhrase("a pot of steam", "tea") == false && BodyActionSettings.HasPhrase("Tea, then bed", "tea"), "rules match whole words, any case");
            Check(BodyActions.BodyIndex("sit") == 1 && BodyActions.BodyIndex("nonsense") == 0 && BodyActions.HandsIndex("smoke") == 1, "actions keep their numbers for the animator");

            // Every action the data asks for is one the game knows, and the whole town is covered without an error.
            Check(body.Rules.All(r => (r.Body == null || BodyActions.Bodies.Contains(r.Body)) && (r.Hands == null || BodyActions.HandsList.Contains(r.Hands))), "every rule names a known action");
            var counts = new SortedDictionary<string, int>();
            int blocks = 0;
            foreach (var def in g.Residents.Defs.Values)
                foreach (var block in def.Schedule)
                {
                    var doing = body.For(block.Activity, block.Place, block.Body, block.Hands);
                    int n; counts.TryGetValue(doing.Body, out n); counts[doing.Body] = n + 1;
                    blocks++;
                }
            Check(counts.ContainsKey("sit") && counts.ContainsKey("lie") && counts.ContainsKey("lean") && counts["sit"] * 5 > blocks, "the town sits, sleeps and leans: " + string.Join(", ", counts.Select(c => c.Key + " " + c.Value)));

            // Tyler at 05:30 is out front with a cigarette; at 03:00 he is asleep.
            if (g.Residents.Defs.ContainsKey("tyler"))
            {
                g.Clock.Set(g.Clock.Day, 5 * 60 + 30);
                Check(g.DoingOf("tyler").ToString() == "lean + smoke (cigarette)", "Tyler before his shift: " + g.DoingOf("tyler"));
                g.Clock.Set(g.Clock.Day + 1, 3 * 60);
                Check(g.DoingOf("tyler").Body == "lie", "Tyler at three in the morning: " + g.DoingOf("tyler"));
            }
        }
    }
}
