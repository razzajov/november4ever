using System.Collections.Generic;
using System.Linq;
using NovemberForever.Sim;

namespace NovemberForever.SimCli
{
    static partial class Tests
    {
        /// <summary>What locals do with a quiet minute: mutters that fit what they are doing, idle small talk, who potters about. No graphics, no model.</summary>
        static void IdleChecks()
        {
            var g = Town(new ScriptedLlm(), 11);
            var idle = g.Idle;
            Check(idle != null && idle.Enabled, "idle.json loads clean and is on");
            if (idle == null || !idle.Enabled) return;
            var set = idle.Settings;
            Check(set.Problem() == null && set.Mutters.Count >= 8 && set.Any.Count >= 5 && set.SmallTalk.Count >= 10, "idle.json has mutters, weather and small talk: " + set.Mutters.Count + " rules, " + set.Any.Count + " weather, " + set.SmallTalk.Count + " small talk");

            // Lines fit the activity, and anything else still has something.
            var smoker = set.LinesFor("having a smoke outside the diner", "lean");
            Check(smoker.Any(l => l.Contains("quit")), "a smoker has a smoker's lines");
            Check(set.LinesFor("on the till", "stand").Any(l => l.Contains("busy")), "someone at the till has a till's lines");
            Check(set.LinesFor("something nobody wrote a rule for", "sit").Count > set.Any.Count, "an unknown activity still gets its body's lines as well as the weather");
            Check(set.LinesFor(null, null).Count == set.Any.Count, "no activity and no body gets the weather");

            // Same minute, same answer; nobody mutters in their sleep; it is not every minute.
            double abs = 3 * 1440 + 14 * 60;
            Check(set.Mutter("walt", "waiting at the bus shelter", "stand", abs) == set.Mutter("walt", "waiting at the bus shelter", "stand", abs + 1), "the same stretch of the day gives the same mutter");
            Check(set.Mutter("walt", "asleep at home", "lie", abs) == null && set.Mutter("walt", "asleep in the chair", "sit", abs) == null, "nobody mutters asleep");
            int said = 0, slots = 600;
            for (int i = 0; i < slots; i++) if (set.Mutter("walt", "waiting at the bus shelter", "stand", i * set.MutterMinutes + 3) != null) said++;
            Check(said > slots * set.MutterChance / 100 * 0.6 && said < slots * set.MutterChance / 100 * 1.4, "about " + set.MutterChance + "% of stretches have a mutter: " + said + " of " + slots);
            var heard = new HashSet<string>();
            for (int i = 0; i < slots; i++) { var m = set.Mutter("walt", "waiting at the bus shelter", "stand", i * set.MutterMinutes + 3); if (m != null) heard.Add(m); }
            Check(heard.Count >= 5, "a person does not say the same thing all day: " + heard.Count + " different lines");

            // Who potters is the same every run and is most of the town but not all of it.
            var ids = g.Residents.Defs.Keys.ToList();
            int potterers = ids.Count(i => idle.Potters(i));
            Check(potterers > ids.Count / 3 && potterers < ids.Count, "most locals take a turn about the place, not everyone: " + potterers + " of " + ids.Count);
            Check(ids.All(i => idle.Potters(i) == idle.Potters(i)), "who potters does not change between asks");

            // Through the town: whoever is awake and about gets something now and then, and it names no one absent.
            int mutters = 0;
            var awakeDay = 1440 * (g.Clock.Day - 1) + 9 * 60;
            var seenAnywhere = new HashSet<string>();
            foreach (var id in ids)
                for (int slot = 0; slot < 40; slot++)
                {
                    double at = awakeDay + slot * set.MutterMinutes;
                    var where = g.Residents.WhereIs(id, at);
                    var doing = g.Doings.For(where.Activity, where.Place, where.Body, where.Hands);
                    var line = set.Mutter(id, where.Activity, doing.Body, at);
                    if (line != null) { mutters++; seenAnywhere.Add(line); }
                }
            Check(mutters > 100 && seenAnywhere.Count >= 30, "a town's morning has plenty of muttering and a lot of different lines: " + mutters + " mutters, " + seenAnywhere.Count + " lines");
            var names = ids.Select(i => g.Residents.Defs[i].Name.Split(' ')[0]).ToList();
            var named = seenAnywhere.Concat(set.SmallTalk.SelectMany(p => new[] { p.Say, p.Reply })).Where(l => names.Any(n => BodyActionSettings.HasPhrase(l, n))).ToList();
            Check(named.Count == 0, "idle lines name nobody, so they never name someone who is not in this life: " + string.Join(" | ", named));

            // Small talk: two awake locals in one place, spaced out, once a pair, never when there is only one of them.
            var here = g.Residents.Defs.Values.Select(d => d.Id).Where(i => !g.Residents.IsAsleep(i, g.Clock.AbsMinute) && !g.Residents.IsAway(i)).Take(3).ToList();
            Check(idle.SmallTalk("diner", new List<string> { here[0] }) == null, "one person alone says nothing to nobody");
            var first = idle.SmallTalk("diner", here);
            Check(first != null && first.Generic && first.From != first.To && first.Line.Length > 0, "two or three people near each other pass a word");
            Check(idle.SmallTalk("diner", here) == null, "and not again straight away");
            g.Clock.AdvanceMinutes(set.SmallTalkGapMinutes + 1);
            var again = idle.SmallTalk("diner", here);
            Check(again == null || again.From != first.From || again.To != first.To, "a pair does not repeat itself a few minutes later");
        }
    }
}
