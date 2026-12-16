using System;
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

            // "seats" is true, false or a list of seat kinds; a list opens only those kinds.
            var listed = Json.Parse<BodyActionSettings>("{ \"seats\": [\"seat:stool\", \"bar_stool\"] }");
            var off = Json.Parse<BodyActionSettings>("{ \"seats\": false }");
            var on = Json.Parse<BodyActionSettings>("{ \"seats\": true }");
            Check(listed.Seats && listed.SeatKindOpen("seat:stool") && listed.SeatKindOpen("bar_stool") && !listed.SeatKindOpen("bench") && !listed.SeatKindOpen("seat:booth_right"),
                "a list of seat kinds opens those and no others");
            Check(!off.Seats && !off.SeatKindOpen("bar_stool") && on.Seats && on.SeatKindOpen("bench") && on.SeatKinds == null, "seats true opens every kind, false none");
            Check(body.SeatKinds != null && body.SeatKinds.Count > 0 && body.SeatKinds.All(k => k == "seat:stool" || k == "bar_stool"),
                "the data opens only the counter and bar stools for the sitting pilot: " + (body.SeatKinds == null ? "all or none" : string.Join(", ", body.SeatKinds)));
            Check(Json.Parse<BodyActionSettings>(Json.Write(listed)).SeatKindOpen("bar_stool") && !Json.Parse<BodyActionSettings>(Json.Write(off)).Seats, "the seats setting survives being written and read back");

            // How each local sits at a counter comes from their id, so neighbours differ with nothing written; "sitters" wins.
            var sitters = g.Residents.Defs.Keys.Select(id => body.SitterFor(id)).ToList();
            int bothArms = sitters.Count(x => x.Arms == Sitter.BothArms), oneArm = sitters.Count(x => x.Arms == Sitter.OneArm);
            int ringRight = sitters.Count(x => x.Ring == "right"), ringLeft = sitters.Count(x => x.Ring == "left");
            int turns = sitters.Select(x => (int)Math.Round(x.Turn ?? 0f)).Distinct().Count();
            Check(sitters.Count >= 40 && bothArms >= sitters.Count / 4 && oneArm >= sitters.Count / 4 && ringRight >= sitters.Count / 4 && ringLeft >= sitters.Count / 4 && turns >= 8,
                "the " + sitters.Count + " locals sit both ways at a counter: both forearms " + bothArms + ", one " + oneArm + "; ring foot right " + ringRight + ", left " + ringLeft + "; " + turns + " different turns");
            Check(g.Residents.Defs.Keys.All(id => body.SitterFor(id).ToString() == body.SitterFor(id).ToString()), "a local sits the same way every time");
            Check(sitters.All(x => Math.Abs(x.Turn ?? 0f) <= 25f) && sitters.Where(x => x.Arms == Sitter.OneArm).All(x => Math.Abs(x.Turn ?? 0f) >= 15f), "one forearm down turns the body about 20 degrees; both down, a few");
            var told = Json.Parse<BodyActionSettings>("{ \"sitters\": { \"tyler\": { \"arms\": \"one\", \"arm\": \"left\", \"ring\": \"left\", \"turn\": -12 }, \"elena\": { \"ring\": \"right\" } } }");
            var t = told.SitterFor("tyler");
            Check(t.Arms == Sitter.OneArm && t.Arm == "left" && t.Ring == "left" && Math.Abs((t.Turn ?? 0f) + 12f) < 0.01f, "what the data says for a local wins: " + t);
            var e = told.SitterFor("elena"); var e0 = new BodyActionSettings().SitterFor("elena");
            Check(e.Ring == "right" && e.Arms == e0.Arms && e.Turn == e0.Turn, "a sitter override changes only the fields it names");
            // A full row: whoever sits down next never holds the pose of either neighbour, in any order of arriving.
            var row = g.Residents.Defs.Keys.ToList();
            bool alike = false;
            for (int start = 0; start < row.Count; start++)
            {
                var poses = new string[7];
                foreach (int at in new[] { 0, 2, 4, 6, 1, 3, 5 })
                {
                    var beside = new List<string>();
                    if (at > 0 && poses[at - 1] != null) beside.Add(poses[at - 1]);
                    if (at < 6 && poses[at + 1] != null) beside.Add(poses[at + 1]);
                    poses[at] = body.SitterBeside(row[(start + at) % row.Count], beside).Pose;
                    if (beside.Contains(poses[at])) alike = true;
                }
            }
            Check(!alike, "no two neighbours along a counter sit alike, whoever they are");
            Check(told.SitterBeside("tyler", new[] { "one left" }).Pose == "one left", "a neighbour does not change what the data says for a local");
            Check(BodyActions.BodyIndex(BodyActions.Perch) == 4 && BodyActions.BodyIndex("lean") == 3, "perch is added after the other bodies, keeping their numbers");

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
