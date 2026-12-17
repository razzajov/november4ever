using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    public class Whereabouts
    {
        public string Place;
        public string Activity;
        public bool Fixed;
        /// <summary>True when the local is here because of a plan with the player.</summary>
        public bool ForPlan;
        public List<string> Happening;
        /// <summary>What the schedule block says outright about the body and the hands, when it does. See BodyActions.</summary>
        public string Body, Hands;
    }

    public class PlanProposal
    {
        public string Place;
        /// <summary>"today" or "tomorrow".</summary>
        public string Day;
        public string Time;
        public string Note;
    }

    public class PlanResult
    {
        public Commitment Accepted;
        public string RejectedBecause;
    }

    /// <summary>
    /// Every local's record: where they are, how they feel about the player, what they remember,
    /// and what they have arranged. The only place local state changes.
    /// </summary>
    public sealed partial class ResidentSim
    {
        public const int MaxFacts = 14;
        public const int PlanEarlyMinutes = 20;
        public const int PlanWaitMinutes = 60;

        public readonly WorldDef World;
        public readonly PlayerDef Player;
        public readonly GameClock Clock;
        public readonly Dictionary<string, LocalDef> Defs = new Dictionary<string, LocalDef>();
        public readonly Dictionary<string, LocalState> States = new Dictionary<string, LocalState>();
        public double LastGossipAbs = -1;
        /// <summary>The id of the life being played, or empty. Decides which when_player_is entry applies.</summary>
        public string LifeId = "";
        /// <summary>A name the written lines may use for someone who is not in this life. Lines that use it are not said.</summary>
        public string AbsentName = "";

        /// <summary>Plain-language notes for the on-screen log and for tests.</summary>
        public event Action<string> Noted;

        public ResidentSim(WorldDef world, PlayerDef player, IEnumerable<LocalDef> locals, GameClock clock)
        {
            World = world; Player = player; Clock = clock;
            foreach (var d in locals)
            {
                Defs[d.Id] = d;
                States[d.Id] = new LocalState { Id = d.Id, Mood = d.StartMood, Warmth = d.StartWarmth, Trust = d.StartTrust };
            }
            clock.Fired += OnClockEvent;
        }

        void OnClockEvent(string id, int day) { if (id == "gossip") Gossip(); }

        void Note(string text) { if (Noted != null) Noted(text); }

        /// <summary>Something between two locals, for whoever keeps a log of the town. Never shown to the player as a notice.</summary>
        public event Action<string> TownNoted;
        public void NoteTown(string text) { if (TownNoted != null) TownNoted(text); }

        // ---- Whereabouts ----

        public Whereabouts WhereIs(string localId) { return WhereIs(localId, Clock.AbsMinute); }

        public Whereabouts WhereIs(string localId, double abs)
        {
            var def = Defs[localId];
            // In a hospital bed, in the lockup, or dead: not anywhere in town, whatever their routine or their plans say.
            Absence gone;
            if (Away.TryGetValue(localId, out gone) && (gone.Dead || abs < gone.Until))
                return new Whereabouts { Place = gone.Place, Activity = gone.Activity ?? "", Fixed = true };
            var plan = ActivePlan(localId, abs);
            if (plan != null)
                return new Whereabouts { Place = plan.Place, Activity = "waiting for " + Player.Name + (string.IsNullOrEmpty(plan.Note) ? "" : " (" + plan.Note + ")"), ForPlan = true };

            int day = GameClock.DayOf(abs), minuteNow = GameClock.MinuteOf(abs);
            foreach (var a in States[localId].Appointments)
            {
                if (a.Day != day) continue;
                int from = TimeUtil.ParseHm(a.From), to = TimeUtil.ParseHm(a.To);
                if (from >= 0 && to >= 0 && minuteNow >= from && minuteNow < to)
                    return new Whereabouts { Place = a.Place, Activity = a.Activity ?? "", Happening = a.Happening };
            }

            var block = BlockAt(def, GameClock.MinuteOf(abs));
            string staying, since = null;
            bool moved = Rehomed.TryGetValue(localId, out staying) && World.Place(staying) != null;
            Staying burnt;
            if (!moved && Displaced.TryGetValue(localId, out burnt) && abs < burnt.Until && World.Place(burnt.Place ?? "") != null)
            {
                moved = true; staying = burnt.Place; since = burnt.Activity;
            }
            // Laid off: the hours a shift used to fill are spent at home.
            Staying idle;
            if (block != null && block.Fixed && block.Place != def.Home && Idle(localId, abs, out idle))
                return new Whereabouts { Place = moved ? staying : def.Home, Activity = string.IsNullOrEmpty(idle.Activity) ? "at home, out of work" : idle.Activity };
            if (block != null)
            {
                if (moved && block.Place == def.Home) return new Whereabouts { Place = staying, Activity = StayingAt(staying, block.Activity, since) };
                return new Whereabouts { Place = block.Place, Activity = block.Activity, Fixed = block.Fixed, Happening = block.Happening, Body = block.Body, Hands = block.Hands };
            }
            return moved ? new Whereabouts { Place = staying, Activity = StayingAt(staying, "", since) } : new Whereabouts { Place = def.Home, Activity = "at home" };
        }

        /// <summary>
        /// Locals who have lost their home, and the place they are staying instead. Whenever their
        /// routine would have them at home, they are there. Housing keeps this and saves it.
        /// </summary>
        public readonly Dictionary<string, string> Rehomed = new Dictionary<string, string>();

        string StayingAt(string place, string usual, string since = null)
        {
            bool asleep = (usual ?? "").IndexOf("asleep", StringComparison.OrdinalIgnoreCase) >= 0;
            return (asleep ? "asleep at " : "staying at ") + PlaceName(place) + ", " + (string.IsNullOrEmpty(since) ? "since losing the flat" : since);
        }

        /// <summary>Asleep people do not answer texts or come to the door.</summary>
        public bool IsAsleep(string localId, double abs)
        {
            string activity = WhereIs(localId, abs).Activity ?? "";
            return activity.IndexOf("asleep", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>Put a local somewhere for part of one day, over their routine.</summary>
        public void AddAppointment(AppointmentDef a)
        {
            if (a == null || !States.ContainsKey(a.Local ?? "") || World.Place(a.Place ?? "") == null) return;
            if (TimeUtil.ParseHm(a.From) < 0 || TimeUtil.ParseHm(a.To) <= TimeUtil.ParseHm(a.From)) return;
            var list = States[a.Local].Appointments;
            list.RemoveAll(x => x.Day == a.Day && x.From == a.From);
            list.Add(a);
        }

        static BlockDef BlockAt(LocalDef def, int minute)
        {
            foreach (var b in def.Schedule)
            {
                int from = TimeUtil.ParseHm(b.From), to = TimeUtil.ParseHm(b.To);
                if (from >= 0 && to >= 0 && minute >= from && minute < to) return b;
            }
            return null;
        }

        Commitment ActivePlan(string localId, double abs)
        {
            foreach (var p in States[localId].Plans)
            {
                if (p.Status != "pending") continue;
                double at = GameClock.Abs(p.Day, p.Minute);
                if (abs >= at - PlanEarlyMinutes && abs <= at + PlanWaitMinutes) return p;
            }
            return null;
        }

        /// <summary>Minutes until this local next has to be somewhere, or -1. 0 means they are on the clock now.</summary>
        public int MinutesToObligation(string localId, out string what)
        {
            var def = Defs[localId];
            int now = GameClock.MinuteOf(Clock.AbsMinute);
            what = null;
            int best = -1;
            Staying idle;
            if (IsAway(localId) || Idle(localId, Clock.AbsMinute, out idle)) return -1;
            foreach (var b in def.Schedule)
            {
                if (!b.Fixed) continue;
                int from = TimeUtil.ParseHm(b.From), to = TimeUtil.ParseHm(b.To);
                if (now >= from && now < to) { what = b.Activity; return 0; }
                if (from > now && (best < 0 || from - now < best)) { best = from - now; what = b.Activity; }
            }
            return best;
        }

        /// <summary>When this local is free on a given day, for the prompt.</summary>
        public string FreeWindows(string localId)
        {
            var def = Defs[localId];
            var parts = new List<string>();
            foreach (var b in def.Schedule)
                if (b.Fixed) parts.Add(b.From + "-" + b.To + " (" + b.Activity + ")");
            return parts.Count == 0 ? "nothing fixed" : string.Join(", ", parts.ToArray());
        }

        // ---- Plans: the model proposes, this decides. ----

        public PlanResult TryAcceptPlan(string localId, PlanProposal p)
        {
            var result = new PlanResult();
            if (p == null) { result.RejectedBecause = "no plan"; return result; }
            var place = World.Place(p.Place ?? "");
            if (place == null || !place.Public) { result.RejectedBecause = "not a place people can meet"; return result; }

            int minute = TimeUtil.ParseHm(p.Time);
            if (minute < 0 || minute >= GameClock.MinutesPerDay) { result.RejectedBecause = "not a time"; return result; }
            if (minute < 6 * 60 || minute > 22 * 60) { result.RejectedBecause = "nobody is out at that hour"; return result; }

            int day;
            if (p.Day == "today") day = Clock.Day;
            else if (p.Day == "tomorrow") day = Clock.Day + 1;
            else { result.RejectedBecause = "day must be today or tomorrow"; return result; }

            double at = GameClock.Abs(day, minute);
            if (at < Clock.AbsMinute + 5) { result.RejectedBecause = "that time has passed"; return result; }
            if (IsAway(localId, at)) { result.RejectedBecause = "they will not be in town"; return result; }

            var block = BlockAt(Defs[localId], minute);
            if (block != null && block.Fixed && block.Place != place.Id) { result.RejectedBecause = "they are busy then: " + block.Activity; return result; }

            var state = States[localId];
            int pending = 0;
            foreach (var existing in state.Plans)
            {
                if (existing.Status != "pending") continue;
                pending++;
                if (Math.Abs(GameClock.Abs(existing.Day, existing.Minute) - at) < 90)
                {
                    result.RejectedBecause = "they already have a plan around then";
                    return result;
                }
            }
            if (pending >= 2) { result.RejectedBecause = "they already have two plans pending"; return result; }

            var c = new Commitment
            {
                Id = localId + "-" + day + "-" + minute,
                Day = day, Minute = minute, Place = place.Id,
                Note = Clip(p.Note, 80),
            };
            state.Plans.Add(c);
            result.Accepted = c;
            Note(Defs[localId].Name + " will be at " + place.Name + " at " + TimeUtil.FormatHm(minute) + (day == Clock.Day ? " today" : " tomorrow") + ".");
            return result;
        }

        /// <summary>The player is talking with this local now. Keeps any plan whose window is open.</summary>
        public void NotePlayerWith(string localId)
        {
            var state = States[localId];
            var plan = ActivePlan(localId, Clock.AbsMinute);
            if (plan != null)
            {
                plan.Status = "kept";
                state.Trust = Clamp(state.Trust + 8);
                state.Warmth = Clamp(state.Warmth + 3);
                AddFact(localId, Player.Name + " showed up at " + PlaceName(plan.Place) + " when they said they would.", "plan", true);
                Note(Defs[localId].Name + " noticed you kept your word.");
            }
        }

        /// <summary>Call after the clock moves. Resolves plans nobody showed up for.</summary>
        public void Tick()
        {
            double now = Clock.AbsMinute;
            foreach (var kv in States)
            {
                foreach (var p in kv.Value.Plans)
                {
                    if (p.Status != "pending") continue;
                    if (now <= GameClock.Abs(p.Day, p.Minute) + PlanWaitMinutes) continue;
                    p.Status = "broken";
                    kv.Value.Trust = Clamp(kv.Value.Trust - 12);
                    kv.Value.Warmth = Clamp(kv.Value.Warmth - 8);
                    kv.Value.Mood = "hurt";
                    AddFactAt(kv.Key, p.Day, p.Minute, Player.Name + " said they would meet me at " + PlaceName(p.Place) + " at " + TimeUtil.FormatHm(p.Minute) + " on day " + p.Day + ". I waited an hour and they never showed.", "plan", true);
                    Note(Defs[kv.Key].Name + " waited at " + PlaceName(p.Place) + " and you did not come.");
                    // Stood up and sore about it: they keep out of the player's way for a while. The game decides this one.
                    SetIntent(kv.Key, Intents.Avoid, "I waited at " + PlaceName(p.Place) + " and " + Player.Name + " never came.", "plan");
                }
                kv.Value.Plans.RemoveAll(x => x.Status != "pending" && now > GameClock.Abs(x.Day, x.Minute) + 2 * GameClock.MinutesPerDay);
                if (kv.Value.Appointments.Count > 0) kv.Value.Appointments.RemoveAll(x => x.Day < Clock.Day - 1);
            }
        }

        // ---- Talking out loud, outside a conversation ----

        public const int BarkLowBelow = 35, BarkHighAbove = 65;
        /// <summary>How long after calling out a conversation still counts as answering it, in game minutes.</summary>
        public const double BarkFreshMinutes = 3;
        readonly Random barkRandom = new Random();

        public static string BarkBand(int warmth) { return warmth < BarkLowBelow ? "low" : warmth > BarkHighAbove ? "high" : "mid"; }

        /// <summary>
        /// The game says the player has just come near this local. Returns the line they call out,
        /// or null when they say nothing: one hello a day at most, and none once the two have talked.
        /// </summary>
        public string TryGreet(string localId)
        {
            LocalState state;
            if (!States.TryGetValue(localId, out state)) return null;
            if (state.LastBarkAbs >= 0 && GameClock.DayOf(state.LastBarkAbs) == Clock.Day) return null;
            if (state.LastTalkAbs >= 0 && GameClock.DayOf(state.LastTalkAbs) == Clock.Day) return null;
            if (Stance(localId) == "avoid") return null;   // Keeping away: they act as if they did not see the player.

            var barks = Defs[localId].Barks;
            var entered = barks == null ? null : barks["entered"] as Newtonsoft.Json.Linq.JObject;
            if (entered == null) return null;
            string band = BarkBand(state.Warmth);
            List<string> lines = null;
            // The right band first, then whichever band next to it has anything written.
            foreach (var b in band == "low" ? new[] { "low", "mid" } : band == "high" ? new[] { "high", "mid" } : new[] { "mid", "low", "high" })
            {
                lines = BarkLines(entered[b]);
                if (lines.Count > 0) break;
            }
            // A line written for somebody who is not in this life is not said.
            if (lines != null && !string.IsNullOrEmpty(AbsentName))
                lines.RemoveAll(l => l.IndexOf(AbsentName, StringComparison.OrdinalIgnoreCase) >= 0);
            if (lines == null || lines.Count == 0) return null;
            if (lines.Count > 1) lines.Remove(state.LastBarkLine);

            string line = lines[barkRandom.Next(lines.Count)];
            state.LastBarkLine = line;
            state.LastBarkAbs = Clock.AbsMinute;
            return line;
        }

        internal static List<string> BarkLines(Newtonsoft.Json.Linq.JToken token)
        {
            var list = new List<string>();
            var array = token as Newtonsoft.Json.Linq.JArray;
            if (array == null) return list;
            foreach (var item in array)
            {
                // An entry written as {"line", "needs"} waits on something the player has to know first. Not said yet.
                if (item.Type != Newtonsoft.Json.Linq.JTokenType.String) continue;
                string s = Clip(((string)item ?? "").Trim(), 160);
                if (s.Length > 0) list.Add(s);
            }
            return list;
        }

        /// <summary>What they called out a moment ago, if it is still fresh enough to be answered. Otherwise null.</summary>
        public string FreshGreeting(string localId)
        {
            var state = States[localId];
            if (state.LastBarkAbs < 0 || string.IsNullOrEmpty(state.LastBarkLine)) return null;
            double ago = Clock.AbsMinute - state.LastBarkAbs;
            return ago >= 0 && ago <= BarkFreshMinutes ? state.LastBarkLine : null;
        }

        /// <summary>The player walked past a hello without a word. They notice; nothing else moves yet.</summary>
        public void GreetingIgnored(string localId)
        {
            LocalState state;
            if (States.TryGetValue(localId, out state)) state.GreetingIgnoredDay = Clock.Day;
        }

        // ---- Feelings and memory ----

        public void ApplyFeel(string localId, int delta)
        {
            var s = States[localId];
            s.Warmth = Clamp(s.Warmth + Math.Max(-3, Math.Min(3, delta)));
        }

        public void AdjustTrust(string localId, int delta)
        {
            var s = States[localId];
            s.Trust = Clamp(s.Trust + delta);
        }

        public void AddFact(string localId, string text, string kind, bool pinned = false)
        {
            AddFactAt(localId, Clock.Day, GameClock.MinuteOf(Clock.AbsMinute), text, kind, pinned);
        }

        /// <summary>A fact dated when it happened, for things that resolve while time is skipped.</summary>
        public void AddFact(string localId, string text, string kind, bool pinned, int day, int minute)
        {
            AddFactAt(localId, day, minute, text, kind, pinned);
        }

        /// <summary>Move a local's feelings by a set amount. For things that happen, not things that are said.</summary>
        public void Adjust(string localId, int warmth, int trust, string mood)
        {
            LocalState s;
            if (!States.TryGetValue(localId, out s)) return;
            s.Warmth = Clamp(s.Warmth + warmth);
            s.Trust = Clamp(s.Trust + trust);
            if (Tags.Has(Tags.Moods, mood)) s.Mood = mood;
        }

        /// <summary>True once the player has talked with this local, so the game may show their name. Strangers stay unnamed.</summary>
        public bool PlayerKnows(string localId)
        {
            LocalState s;
            return States.TryGetValue(localId, out s) && (s.Conversations > 0 || s.LastTalkAbs >= 0);
        }

        void AddFactAt(string localId, int day, int minute, string text, string kind, bool pinned)
        {
            text = Clip(text, 220);
            if (string.IsNullOrEmpty(text)) return;
            var facts = States[localId].Facts;
            foreach (var f in facts) if (f.Text == text) return;
            facts.Add(new Fact { Day = day, Minute = minute, Text = text, Kind = kind, Pinned = pinned });
            while (facts.Count > MaxFacts)
            {
                int drop = facts.FindIndex(f => !f.Pinned);
                if (drop < 0) drop = 0;
                facts.RemoveAt(drop);
            }
        }

        /// <summary>
        /// Locals who know each other pass on the newest thing each learned about the player
        /// since they last talked. This is how word gets around.
        /// </summary>
        public void Gossip()
        {
            double since = LastGossipAbs;
            var pending = new List<KeyValuePair<string, string>>();
            foreach (var def in Defs.Values)
            {
                if (IsAway(def.Id)) continue;
                Fact newest = null;
                foreach (var f in States[def.Id].Facts)
                {
                    if (f.Kind == "gossip" || f.Kind == "life") continue;   // Life facts are written in their own words, to themselves.
                    if (GameClock.Abs(f.Day, f.Minute) <= since) continue;
                    newest = f;
                }
                if (newest == null) continue;
                foreach (var rel in def.People)
                    if (!string.IsNullOrEmpty(rel.Id) && Defs.ContainsKey(rel.Id) && !IsAway(rel.Id))
                        pending.Add(new KeyValuePair<string, string>(rel.Id, def.Name + " told me this about " + Player.Name + ": " + newest.Text));
            }
            foreach (var kv in pending)
            {
                AddFact(kv.Key, kv.Value, "gossip");
                Note(Defs[kv.Key].Name + " heard something about you.");
            }
            LastGossipAbs = Clock.AbsMinute;
        }

        public string PlaceName(string id)
        {
            var p = World.Place(id);
            return p == null ? id : p.Name;
        }

        // ---- Save and load ----

        public void WriteTo(SaveData save)
        {
            save.Day = Clock.Day;
            save.MinuteOfDay = Clock.MinuteOfDay;
            save.LastGossipAbs = LastGossipAbs;
            save.Locals = new List<LocalState>(States.Values);
        }

        public void ReadFrom(SaveData save)
        {
            Clock.Set(save.Day, save.MinuteOfDay);
            LastGossipAbs = save.LastGossipAbs;
            foreach (var s in save.Locals)
            {
                if (s == null || s.Id == null || !Defs.ContainsKey(s.Id)) continue;
                if (!Tags.Has(Tags.Moods, s.Mood)) s.Mood = Defs[s.Id].StartMood;
                if (!Tags.Has(Tags.Postures, s.Posture)) s.Posture = "none";
                s.Warmth = Clamp(s.Warmth);
                s.Trust = Clamp(s.Trust);
                if (s.Facts == null) s.Facts = new List<Fact>();
                if (s.Plans == null) s.Plans = new List<Commitment>();
                if (s.Summary == null) s.Summary = "";
                if (s.Lately == null) s.Lately = new List<string>();
                if (s.Overheard == null) s.Overheard = new List<string>();
                if (s.Around == null) s.Around = new List<string>();
                if (s.Appointments == null) s.Appointments = new List<AppointmentDef>();
                if (s.Offers == null) s.Offers = new List<Offer>();
                if (s.Intent == null || !Tags.Has(Intents.Kinds, s.Intent.Kind)) s.Intent = new Intent();
                States[s.Id] = s;
            }
        }

        static int Clamp(int v) { return Math.Max(0, Math.Min(100, v)); }

        public static string Clip(string text, int max)
        {
            if (text == null) return "";
            text = text.Trim();
            return text.Length <= max ? text : text.Substring(0, max).TrimEnd() + "…";
        }
    }
}
