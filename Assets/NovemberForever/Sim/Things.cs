using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    // ---- Definitions: read from shop.json, never changed at runtime. ----

    /// <summary>Something that can be bought, carried and handed to someone.</summary>
    public class ItemDef
    {
        public string Id;
        /// <summary>With its article, as it reads in a sentence: "a coffee".</summary>
        public string Name;
        /// <summary>What the arms do with it, from BodyActions.HandsList: "drink", "eat" or "smoke".</summary>
        public string Hands = "drink";
        /// <summary>What it looks like in the hand, by the name of a hand prop: "mug", "bottle", "cigarette". Empty for nothing shown.</summary>
        public string Prop = "";
        /// <summary>Game minutes until it has gone cold. 0 for something that does not.</summary>
        public int CoolsAfter;
        /// <summary>Game minutes someone takes over it once it is theirs.</summary>
        public int Lasts = 15;
        /// <summary>Nobody younger is sold it, and nobody younger is handed it.</summary>
        public int MinAge;
        /// <summary>It goes in a pocket and leaves the hands free.</summary>
        public bool Pocket;
        /// <summary>How many times something can be handed out of it: 20 for a pack of cigarettes.</summary>
        public int Uses = 1;
        /// <summary>What is handed over out of it, by item id: one cigarette out of a pack. Empty when it is given whole.</summary>
        public string GivenAs = "";
        /// <summary>What being handed it is worth, in warmth, to someone with no strong view of it.</summary>
        public int Warmth = 1;
        /// <summary>Words in someone's own written day that show it is their kind of thing: "coffee", "thermos".</summary>
        public List<string> Words = new List<string>();
        /// <summary>Only someone it is their kind of thing takes it at all: a cigarette.</summary>
        public bool NeedsTaste;
        /// <summary>Nobody takes it while they are on a shift.</summary>
        public bool NotAtWork;
        /// <summary>How much hunger it takes off the player when they have it themselves, as in body.json. 0 for a drink.</summary>
        public int Feeds;
    }

    public class SellDef
    {
        public string Item;
        /// <summary>Dollars.</summary>
        public double Price;
        /// <summary>Only sold while these story flags hold.</summary>
        public List<string> If;
    }

    /// <summary>A counter that sells things, at one place in world.json.</summary>
    public class ShopDef
    {
        public string Place;
        public string Open = "06:00";
        /// <summary>Earlier than Open means it shuts after midnight.</summary>
        public string Close = "21:00";
        public List<SellDef> Sells = new List<SellDef>();
    }

    /// <summary>How handing things over moves people. Numbers only; the wording is with the prompts.</summary>
    public class GivingRules
    {
        /// <summary>Added when it is their kind of thing.</summary>
        public int TasteBonus = 1;
        /// <summary>Taken off when it has gone cold.</summary>
        public int ColdPenalty = 1;
        /// <summary>How many things handed to one person in a day move their warmth. The rest are only taken.</summary>
        public int CountedPerDay = 1;
        public int KeptWarmth = 2, KeptTrust = 5;
        public int BrokenWarmth = -3, BrokenTrust = -5;
        /// <summary>How long "soon" gives the player, in game minutes.</summary>
        public int SoonMinutes = 90;
        /// <summary>When "today" and "tomorrow" run out.</summary>
        public string DayEnd = "22:00";
        public int MaxOpenOffers = 2;
        public int PocketRoom = 4;
    }

    public sealed class ShopSettings
    {
        public const string FileName = "shop.json";

        public List<ItemDef> Items = new List<ItemDef>();
        public List<ShopDef> Shops = new List<ShopDef>();
        public GivingRules Giving = new GivingRules();

        public ItemDef Item(string id)
        {
            foreach (var i in Items) if (i.Id == id) return i;
            return null;
        }

        public ShopDef ShopAt(string place)
        {
            foreach (var s in Shops) if (s.Place == place) return s;
            return null;
        }

        /// <summary>Reads shop.json. A missing file means nothing is sold; a broken one is reported and nothing is sold.</summary>
        public static ShopSettings Load(string dataDir, WorldDef world, out string problem)
        {
            problem = null;
            if (string.IsNullOrEmpty(dataDir)) return new ShopSettings();
            string path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return new ShopSettings();
            try
            {
                var s = Json.Parse<ShopSettings>(File.ReadAllText(path)) ?? new ShopSettings();
                problem = s.Check(world);
                if (problem == null) return s;
            }
            catch (Exception e) { problem = e.Message; }
            problem = FileName + " could not be used, so nothing is for sale: " + problem;
            return new ShopSettings();
        }

        /// <summary>What is wrong with the file, or null.</summary>
        string Check(WorldDef world)
        {
            if (Items == null) Items = new List<ItemDef>();
            if (Shops == null) Shops = new List<ShopDef>();
            if (Giving == null) Giving = new GivingRules();
            var ids = new HashSet<string>();
            foreach (var i in Items)
            {
                if (i == null || string.IsNullOrEmpty(i.Id) || !ids.Add(i.Id)) return "every item needs its own id";
                if (string.IsNullOrEmpty(i.Name)) return "item '" + i.Id + "' needs a name";
                if (Array.IndexOf(BodyActions.HandsList, i.Hands) < 0) return "item '" + i.Id + "' has hands '" + i.Hands + "', which is not something hands do";
                if (i.Uses < 1) i.Uses = 1;
                if (i.Words == null) i.Words = new List<string>();
                if (i.GivenAs == null) i.GivenAs = "";
            }
            foreach (var i in Items)
                if (i.GivenAs.Length > 0 && (Item(i.GivenAs) == null || Item(i.GivenAs).GivenAs.Length > 0)) return "item '" + i.Id + "' is given as '" + i.GivenAs + "', which is not a plain item";
            foreach (var s in Shops)
            {
                if (s == null || world.Place(s.Place ?? "") == null) return "shop place '" + (s == null ? "" : s.Place) + "' is not a place in world.json";
                if (TimeUtil.ParseHm(s.Open) < 0 || TimeUtil.ParseHm(s.Close) < 0) return "the shop at '" + s.Place + "' needs open and close times like 06:00";
                if (s.Sells == null) s.Sells = new List<SellDef>();
                foreach (var sell in s.Sells)
                {
                    if (sell == null || Item(sell.Item ?? "") == null) return "the shop at '" + s.Place + "' sells '" + (sell == null ? "" : sell.Item) + "', which is not an item";
                    if (sell.Price <= 0) return "'" + sell.Item + "' at '" + s.Place + "' needs a price";
                }
            }
            if (TimeUtil.ParseHm(Giving.DayEnd) < 0) return "giving.day_end must be a time like 22:00";
            return null;
        }
    }

    // ---- State: changes during play and is saved. ----

    /// <summary>One thing the player has on them.</summary>
    public class HeldItem
    {
        public string Item;
        /// <summary>The place it was bought, by id.</summary>
        public string From = "";
        /// <summary>When it was bought, in minutes since the start of day 1.</summary>
        public double BoughtAbs;
        public int UsesLeft = 1;
    }

    /// <summary>What the player is carrying: one thing in each hand, and a few small things in a pocket.</summary>
    public class CarryState
    {
        public HeldItem Right, Left;
        public List<HeldItem> Pocket = new List<HeldItem>();
    }

    /// <summary>Something a local was handed and still has in their hand.</summary>
    public class Holding
    {
        public string Item;
        public double SinceAbs;
        public double UntilAbs;
    }

    /// <summary>Something the player said they would bring a local. Kept by handing it over in time, broken by not.</summary>
    public class Offer
    {
        public string Item;
        public double MadeAbs;
        public double ByAbs;
        /// <summary>"pending", "kept" or "broken".</summary>
        public string Status = "pending";
        /// <summary>The plan to meet that it belongs to, when it was part of one.</summary>
        public string PlanId = "";
    }

    /// <summary>What came of holding something out to a local.</summary>
    public sealed class GiveResult
    {
        /// <summary>Why nothing happened at all, in words for the player. Null when the thing was held out.</summary>
        public string Problem;
        /// <summary>True when they took it. False when they would not, and the player still has it.</summary>
        public bool Taken;
        /// <summary>What was held out, after "one out of the pack" is worked out.</summary>
        public ItemDef Item;
        public bool Cold;
        /// <summary>Whether it is their kind of thing.</summary>
        public bool Liked;
        /// <summary>How far it moved them. Already applied.</summary>
        public int Warmth, Trust;
        /// <summary>The offer this kept, or null.</summary>
        public Offer Kept;
        /// <summary>Why they would not take it, as they would put it to themselves. Empty when taken.</summary>
        public string Why = "";
        /// <summary>One plain line for the player.</summary>
        public string Line;
    }

    /// <summary>
    /// Buying, carrying and handing over. Prices and what each thing is come from shop.json; money
    /// moves through Economy; what a hand-over means to the person is decided here, by rule, from
    /// who they are. The model may propose an offer ("I'll bring you a coffee"); TryOffer decides.
    /// </summary>
    public sealed class Things
    {
        readonly GameSession g;
        public ShopSettings Settings = new ShopSettings();
        public CarryState Carry = new CarryState();

        public Things(GameSession session, ShopSettings settings)
        {
            g = session;
            Settings = settings ?? new ShopSettings();
        }

        GivingRules Rules { get { return Settings.Giving; } }
        ResidentSim Sim { get { return g.Residents; } }

        // ---- Buying ----

        public ShopDef ShopAt(string place) { return Settings.ShopAt(place ?? ""); }

        public bool IsOpen(ShopDef shop) { return shop != null && IsOpen(shop, GameClock.MinuteOf(g.Clock.AbsMinute)); }

        public static bool IsOpen(ShopDef shop, int minute)
        {
            int open = TimeUtil.ParseHm(shop.Open), close = TimeUtil.ParseHm(shop.Close);
            return close > open ? minute >= open && minute < close : minute >= open || minute < close;
        }

        /// <summary>What the counter at a place has on offer as the story stands, cheapest first as written.</summary>
        public List<SellDef> OnSale(string place)
        {
            var list = new List<SellDef>();
            var shop = ShopAt(place);
            if (shop == null) return list;
            foreach (var s in shop.Sells) if (g.Story == null || g.Story.Holds(s.If)) list.Add(s);
            return list;
        }

        /// <summary>Why the player cannot buy this here right now, or null when they can.</summary>
        public string CannotBuy(string place, string itemId)
        {
            var shop = ShopAt(place);
            if (shop == null) return "Nothing is sold here.";
            if (g.PlayerPlace != place) return "You have to be at " + Sim.PlaceName(place) + ".";
            SellDef sell = null;
            foreach (var s in OnSale(place)) if (s.Item == itemId) sell = s;
            var item = Settings.Item(itemId ?? "");
            if (sell == null || item == null) return "They do not sell that here.";
            if (!IsOpen(shop)) return Cap(Sim.PlaceName(place)) + " is shut until " + shop.Open + ".";
            if (g.Player.Age < item.MinAge) return "They will not sell you " + item.Name + ". You are " + g.Player.Age + ".";
            if (item.Pocket ? Carry.Pocket.Count >= Rules.PocketRoom : Carry.Right != null && Carry.Left != null)
                return item.Pocket ? "Your pockets are full." : "Your hands are full.";
            long cents = Money.Cents(sell.Price);
            if (cents > g.Economy.Cents) return "You do not have " + Money.Format(cents) + ".";
            return null;
        }

        /// <summary>Buy one. Returns what is wrong, or null when it is now in the player's hand and paid for.</summary>
        public string Buy(string place, string itemId)
        {
            string problem = CannotBuy(place, itemId);
            if (problem != null) return problem;
            var item = Settings.Item(itemId);
            long cents = 0;
            foreach (var s in OnSale(place)) if (s.Item == itemId) cents = Money.Cents(s.Price);
            if (!g.Economy.Spend(cents, Cap(item.Name) + ", " + Sim.PlaceName(place))) return "You do not have " + Money.Format(cents) + ".";
            var held = new HeldItem { Item = item.Id, From = place, BoughtAbs = g.Clock.AbsMinute, UsesLeft = item.Uses };
            if (item.Pocket) Carry.Pocket.Add(held);
            else if (Carry.Right == null) Carry.Right = held;
            else Carry.Left = held;
            return null;
        }

        // ---- Carrying ----

        /// <summary>Everything on the player: right hand, left hand, then the pocket.</summary>
        public List<HeldItem> All()
        {
            var list = new List<HeldItem>();
            if (Carry.Right != null) list.Add(Carry.Right);
            if (Carry.Left != null) list.Add(Carry.Left);
            list.AddRange(Carry.Pocket);
            return list;
        }

        /// <summary>The first thing on the player with this item id, or null.</summary>
        public HeldItem Find(string itemId)
        {
            foreach (var h in All()) if (h.Item == itemId) return h;
            return null;
        }

        public bool InHand(HeldItem held) { return held != null && (held == Carry.Right || held == Carry.Left); }

        /// <summary>Gone cold: only things that cool, once their time is up.</summary>
        public bool IsCold(HeldItem held)
        {
            var item = held == null ? null : Settings.Item(held.Item);
            return item != null && item.CoolsAfter > 0 && g.Clock.AbsMinute - held.BoughtAbs >= item.CoolsAfter;
        }

        /// <summary>"a coffee, gone cold" or "a pack of cigarettes, 19 left".</summary>
        public string Describe(HeldItem held)
        {
            var item = held == null ? null : Settings.Item(held.Item);
            if (item == null) return "";
            if (item.Uses > 1) return item.Name + ", " + held.UsesLeft + " left";
            return item.Name + (item.CoolsAfter > 0 ? (IsCold(held) ? ", gone cold" : ", still hot") : "");
        }

        void Remove(HeldItem held)
        {
            if (Carry.Right == held) Carry.Right = null;
            else if (Carry.Left == held) Carry.Left = null;
            else Carry.Pocket.Remove(held);
        }

        /// <summary>The player has it themselves: drinks it, eats it, smokes one. Returns the line told, or null when they do not have it.</summary>
        public string Use(HeldItem held)
        {
            var item = held == null ? null : Settings.Item(held.Item);
            if (item == null || !All().Contains(held)) return null;
            var one = item.GivenAs.Length > 0 ? Settings.Item(item.GivenAs) : item;
            if (g.Player.Age < one.MinAge) return null;
            bool cold = IsCold(held);
            if (--held.UsesLeft <= 0) Remove(held);
            if (one.Feeds > 0 && g.Body != null) g.Body.Feed(one.Feeds);
            string verb = one.Hands == "eat" ? "eat" : one.Hands == "smoke" ? "smoke" : "drink";
            return "You " + verb + " " + (item.GivenAs.Length > 0 ? one.Name : "the " + Bare(one)) + (cold ? ". It is cold." : ".");
        }

        /// <summary>Put it down and leave it. False when the player does not have it.</summary>
        public bool Drop(HeldItem held)
        {
            if (held == null || !All().Contains(held)) return false;
            Remove(held);
            return true;
        }

        /// <summary>Going to bed: whatever was in the hands is left on the side. Pockets keep what is in them.</summary>
        public void PutDown() { Carry.Right = Carry.Left = null; }

        /// <summary>What anyone looking at the player can see them holding, as "a coffee and a sandwich", or "".</summary>
        public string InHandsWords()
        {
            var parts = new List<string>();
            if (Carry.Right != null && Settings.Item(Carry.Right.Item) != null) parts.Add(Settings.Item(Carry.Right.Item).Name);
            if (Carry.Left != null && Settings.Item(Carry.Left.Item) != null) parts.Add(Settings.Item(Carry.Left.Item).Name);
            return string.Join(" and ", parts.ToArray());
        }

        // ---- Who likes what ----

        /// <summary>
        /// Whether this is the local's kind of thing. Their file can say so outright under "gifts";
        /// otherwise it is read from their own written day, by the item's words.
        /// </summary>
        public bool HasTaste(LocalDef def, ItemDef item)
        {
            int said;
            if (def.Gifts != null && def.Gifts.TryGetValue(item.Id, out said)) return said > item.Warmth;
            foreach (var block in def.Schedule)
                foreach (var word in item.Words)
                    if (BodyActionSettings.HasPhrase(block.Activity, word)) return true;
            return false;
        }

        /// <summary>What being handed this, fresh, is worth to them in warmth.</summary>
        public int WorthTo(LocalDef def, ItemDef item)
        {
            int said;
            if (def.Gifts != null && def.Gifts.TryGetValue(item.Id, out said)) return said;
            return item.Warmth + (HasTaste(def, item) ? Rules.TasteBonus : 0);
        }

        /// <summary>Why this local would never take this, whenever it was offered, in their own words. Null when they would.</summary>
        public string NeverTakes(LocalDef def, ItemDef item)
        {
            if (def.Age < item.MinAge) return "I am " + def.Age;
            if (def.WontTake != null && def.WontTake.Contains(item.Id)) return "I do not touch it";
            if (item.NeedsTaste && !HasTaste(def, item)) return "it is not something I do";
            return null;
        }

        // ---- Handing over ----

        /// <summary>
        /// Hold something out to a local. there is whether the two are within arm's reach, which is
        /// the game's to say. Everything that follows is decided here: whether they take it, what it
        /// is worth to them, what they remember, and whether it keeps something the player said.
        /// </summary>
        public GiveResult Give(string localId, HeldItem held, bool there = true)
        {
            var result = new GiveResult();
            LocalDef def;
            var source = held == null ? null : Settings.Item(held.Item);
            if (source == null || !All().Contains(held)) { result.Problem = "You are not carrying that."; return result; }
            if (localId == null || !Sim.Defs.TryGetValue(localId, out def)) { result.Problem = "There is nobody to give it to."; return result; }
            if (!there) { result.Problem = def.Name + " is not close enough."; return result; }
            if (Sim.IsAsleep(localId, g.Clock.AbsMinute)) { result.Problem = def.Name + " is asleep."; return result; }
            var item = source.GivenAs.Length > 0 ? Settings.Item(source.GivenAs) : source;
            result.Item = item;

            var state = Sim.States[localId];
            int day = g.Clock.Day, minute = GameClock.MinuteOf(g.Clock.AbsMinute);
            string name = g.Player.Name;

            // The player is never let hand drink or smokes to a child. Nothing is held out, nothing is remembered.
            if (def.Age < item.MinAge) { result.Problem = def.Name + " is " + def.Age + ". You keep it."; return result; }

            string why = NeverTakes(def, item);
            if (why == null && item.NotAtWork && Sim.WhereIs(localId).Fixed) why = "I am working";
            if (why == null && Sim.Stance(localId) == "avoid") why = "I do not want anything from " + name + " right now";
            if (why == null && HeldBy(localId) != null) why = "I have my hands full";
            if (why != null)
            {
                result.Why = why;
                result.Line = def.Name + " does not take it.";
                int said;
                if (def.Gifts != null && def.Gifts.TryGetValue(item.Id, out said) && said < 0) { Sim.Adjust(localId, said, 0, null); result.Warmth = said; }
                Sim.AddFact(localId, name + " held out " + item.Name + " to me on day " + day + ". I did not take it: " + why + ".", "gift", false, day, minute);
                return result;
            }

            result.Taken = true;
            result.Cold = source.GivenAs.Length == 0 && IsCold(held);
            result.Liked = HasTaste(def, item);
            // Cold is worth less, but a kindness gone cold is never held against them.
            int fresh = WorthTo(def, item);
            int worth = result.Cold ? Math.Max(Math.Min(fresh, 0), fresh - Rules.ColdPenalty) : fresh;

            // A day of coffees is still one kindness: only the first counts for warmth.
            if (state.GiftDay != day) { state.GiftDay = day; state.GiftCount = 0; }
            bool counted = state.GiftCount < Rules.CountedPerDay;
            state.GiftCount++;
            if (worth > 0 && !counted) worth = 0;

            Offer offer = null;
            foreach (var o in state.Offers) if (o.Status == "pending" && o.Item == item.Id) { offer = o; break; }
            if (offer != null)
            {
                offer.Status = "kept";
                result.Kept = offer;
                result.Warmth += Rules.KeptWarmth;
                result.Trust += Rules.KeptTrust;
            }
            result.Warmth += worth;
            Sim.Adjust(localId, result.Warmth, result.Trust, null);

            string from = string.IsNullOrEmpty(held.From) ? "" : " from " + Sim.PlaceName(held.From);
            string taste = result.Cold ? " It was cold by the time I got it." : result.Liked ? "" : worth <= 0 && counted ? " Not my kind of thing, but I took it." : "";
            if (offer != null)
                Sim.AddFact(localId, name + " said they would bring me " + item.Name + " and did, on day " + day + "." + taste, "gift", true, day, minute);
            else if (counted)
                Sim.AddFact(localId, name + " brought me " + item.Name + from + " on day " + day + "." + taste, "gift", false, day, minute);

            state.Holding = new Holding { Item = item.Id, SinceAbs = g.Clock.AbsMinute, UntilAbs = g.Clock.AbsMinute + Math.Max(1, item.Lasts) };
            if (--held.UsesLeft <= 0) Remove(held);
            result.Line = def.Name + " takes " + (source.GivenAs.Length > 0 ? item.Name : "the " + Bare(item)) + "." + (offer != null ? " You said you would, and you did." : "");
            return result;
        }

        // ---- What a local was handed ----

        /// <summary>What this local was handed and still has in their hand, or null.</summary>
        public Holding HeldBy(string localId)
        {
            LocalState s;
            if (!Sim.States.TryGetValue(localId ?? "", out s) || s.Holding == null) return null;
            return g.Clock.AbsMinute < s.Holding.UntilAbs && Settings.Item(s.Holding.Item ?? "") != null ? s.Holding : null;
        }

        /// <summary>
        /// Puts what they were handed into what their body is doing: they drink it, eat it or smoke it
        /// until it is gone, over whatever their day has their hands at. Nobody lying down holds anything.
        /// </summary>
        public Doing Held(string localId, Doing doing)
        {
            var holding = HeldBy(localId);
            if (holding == null || doing == null || doing.Body == BodyActions.Lie) return doing;
            var item = Settings.Item(holding.Item);
            doing.Hands = item.Hands;
            doing.Prop = item.Prop ?? "";
            return doing;
        }

        // ---- Offers: the model proposes, this decides ----

        /// <summary>The offers this local is still waiting on.</summary>
        public List<Offer> OpenOffers(string localId)
        {
            var list = new List<Offer>();
            LocalState s;
            if (Sim.States.TryGetValue(localId ?? "", out s))
                foreach (var o in s.Offers) if (o.Status == "pending") list.Add(o);
            return list;
        }

        /// <summary>
        /// The player has said they will bring this local something. when is "soon", "today" or
        /// "tomorrow"; with a plan, it is due when the plan is. Returns the offer now standing, or
        /// null with the reason it does not stand.
        /// </summary>
        public Offer TryOffer(string localId, string itemId, string when, Commitment plan, out string rejected)
        {
            rejected = null;
            LocalDef def;
            if (localId == null || !Sim.Defs.TryGetValue(localId, out def)) { rejected = "there is no local '" + localId + "'"; return null; }
            var item = Settings.Item((itemId ?? "").Trim().ToLowerInvariant());
            if (item == null) { rejected = "'" + itemId + "' is not something sold in town"; return null; }
            if (item.GivenAs.Length > 0) item = Settings.Item(item.GivenAs);
            string never = NeverTakes(def, item);
            if (never != null) { rejected = "they would not take " + item.Name + " (" + never + ")"; return null; }

            double now = g.Clock.AbsMinute, by;
            int end = TimeUtil.ParseHm(Rules.DayEnd);
            when = (when ?? "").Trim().ToLowerInvariant();
            if (plan != null) by = GameClock.Abs(plan.Day, plan.Minute) + ResidentSim.PlanWaitMinutes;
            else if (when == "soon") by = now + Rules.SoonMinutes;
            else if (when == "today") by = Math.Max(GameClock.Abs(g.Clock.Day, end), now + Rules.SoonMinutes);
            else if (when == "tomorrow") by = GameClock.Abs(g.Clock.Day + 1, end);
            else { rejected = "when must be soon, today or tomorrow"; return null; }

            var state = Sim.States[localId];
            int open = 0;
            foreach (var o in state.Offers)
            {
                if (o.Status != "pending") continue;
                open++;
                if (o.Item == item.Id) { rejected = "they are already expecting " + item.Name; return null; }
            }
            if (open >= Rules.MaxOpenOffers) { rejected = "they are already waiting on " + open + " things"; return null; }

            var offer = new Offer { Item = item.Id, MadeAbs = now, ByAbs = by, PlanId = plan == null ? "" : plan.Id };
            state.Offers.Add(offer);
            Sim.Remark(def.Name + " is expecting " + item.Name + " from you, " + ByWords(by) + ".");
            return offer;
        }

        /// <summary>"by 22:00 today", for the player and for the prompt.</summary>
        public string ByWords(double by)
        {
            int day = GameClock.DayOf(by);
            return "by " + TimeUtil.FormatHm(GameClock.MinuteOf(by)) + (day == g.Clock.Day ? " today" : day == g.Clock.Day + 1 ? " tomorrow" : " on day " + day);
        }

        // ---- The clock ----

        public void Collect(double now, List<Pending> into)
        {
            foreach (var kv in Sim.States)
            {
                var state = kv.Value;
                if (state.Holding != null && now >= state.Holding.UntilAbs) state.Holding = null;
                if (state.Offers.Count == 0) continue;
                foreach (var offer in state.Offers)
                {
                    if (offer.Status != "pending" || offer.ByAbs > now) continue;
                    string id = kv.Key; var o = offer;
                    into.Add(new Pending(o.ByAbs, () => Break(id, o)));
                }
                state.Offers.RemoveAll(x => x.Status != "pending" && now > x.ByAbs + 2 * GameClock.MinutesPerDay);
            }
        }

        void Break(string localId, Offer offer)
        {
            if (offer.Status != "pending") return;
            offer.Status = "broken";
            var item = Settings.Item(offer.Item);
            string what = item == null ? "something" : item.Name;
            int day = GameClock.DayOf(offer.ByAbs), minute = GameClock.MinuteOf(offer.ByAbs);
            Sim.Adjust(localId, Rules.BrokenWarmth, Rules.BrokenTrust, null);
            Sim.AddFact(localId, g.Player.Name + " said they would bring me " + what + " on day " + GameClock.DayOf(offer.MadeAbs) + " and never did.", "gift", true, day, minute);
            Sim.Remark(Sim.Defs[localId].Name + " never got the " + (item == null ? "thing" : Bare(item)) + " you said you would bring.");
        }

        // ---- Words ----

        /// <summary>"coffee" from "a coffee".</summary>
        public static string Bare(ItemDef item)
        {
            string n = item.Name ?? "";
            foreach (var article in new[] { "a ", "an ", "some " })
                if (n.StartsWith(article, StringComparison.OrdinalIgnoreCase)) return n.Substring(article.Length);
            return n;
        }

        static string Cap(string text) { return string.IsNullOrEmpty(text) ? "" : char.ToUpper(text[0]) + text.Substring(1); }
    }
}
