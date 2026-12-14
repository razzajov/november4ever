using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace NovemberForever.Sim
{
    // ---- Definitions: read from data files, never changed at runtime. ----

    public class WorldDef
    {
        public string TownName = "town";
        public string Weather = "overcast";
        public ClockDef Clock = new ClockDef();
        public List<PlaceDef> Places = new List<PlaceDef>();
        public List<string> Locals = new List<string>();
        /// <summary>The life being played, by the name of its file under Data/lives. Empty for the placeholder player in player.json.</summary>
        public string Life = "";

        public PlaceDef Place(string id)
        {
            foreach (var p in Places) if (p.Id == id) return p;
            return null;
        }
    }

    public class ClockDef
    {
        /// <summary>
        /// How fast the clock runs inside a scene, while the player walks and talks: game minutes
        /// that pass in one real minute. Longer stretches are skipped, by sleeping or waiting.
        /// </summary>
        public double GameMinutesPerRealMinute;
        /// <summary>The old setting. Only read when the one above is missing from the file.</summary>
        public double? RealMinutesPerDay;
        public const double DefaultSceneRate = 5;

        public double SceneRate
        {
            get
            {
                if (GameMinutesPerRealMinute > 0) return GameMinutesPerRealMinute;
                if (RealMinutesPerDay.HasValue && RealMinutesPerDay.Value > 0) return 1440.0 / RealMinutesPerDay.Value;
                return DefaultSceneRate;
            }
        }
        /// <summary>How fast the world runs while the player is typing. 1 is normal.</summary>
        public double TypingTimeScale = 0.08;
        public int StartDay = 1;
        public string StartTime = "07:30";
        public string WakeTime = "07:00";
        public string GossipTime = "16:00";
    }

    public class PlaceDef
    {
        /// <summary>Also the name of the anchor in the town scene that marks this place.</summary>
        public string Id;
        public string Name;
        /// <summary>False for places the player cannot follow someone into, such as a home.</summary>
        public bool Visible = true;
        /// <summary>Somewhere the player can sit and let time pass: a bench, a shelter, a counter.</summary>
        public bool Wait;
        /// <summary>Somewhere two people could arrange to meet.</summary>
        public bool Public;
        /// <summary>
        /// For a place the town has no spot of its own for, such as a school in the next town or a
        /// moving bus: the id of the anchor people go to instead, and are last seen at.
        /// </summary>
        public string At;
    }

    public class PlayerDef
    {
        public string Name = "You";
        public int Age;
        public string About = "";
        /// <summary>How locals refer to the player in the third person, such as "they/them".</summary>
        public string Pronouns = "they/them";
        public string Home;
    }

    /// <summary>
    /// One dated beat of a local's own story. It resolves by itself as Default unless the player
    /// gets involved. Kept in the data now; the game starts using it in milestone 2.
    /// </summary>
    public class StoryBeat
    {
        public string Id;
        public int Day;
        public string Time;
        public string Title;
        public string Default;
        public string IfPlayer;
    }

    public class LocalDef
    {
        public string Id;
        public string Name;
        public string FullName;
        public int Age;
        /// <summary>Must agree with Age. Left out, it is worked out from Age.</summary>
        public bool? Adult;
        /// <summary>How this person is about attraction and romance, written to them. Adults only.</summary>
        public string Romance = "";
        /// <summary>What builds a bond with them beyond talk. Not used by the game until milestone 2.</summary>
        public List<string> BondsThrough = new List<string>();
        /// <summary>Their own dated story. Not used by the game until milestone 2.</summary>
        public List<StoryBeat> Story = new List<StoryBeat>();
        /// <summary>What they look like, for portraits, models and the prompt.</summary>
        public string Look = "";
        /// <summary>The one appealing thing about them. For the people making portraits and models; not in the prompt.</summary>
        public string Appeal = "";

        public bool IsAdult { get { return Age >= 18 && Adult != false; } }

        /// <summary>
        /// Written lines they say out loud outside a conversation, by trigger. Most triggers hold
        /// "low", "mid" and "high" lists, picked by warmth. The game decides when one is said.
        /// </summary>
        public JObject Barks;
        /// <summary>
        /// Changes to this record when the player is living a particular life, by life id. Any
        /// field of the record can be given again here, and it replaces the usual one: most often
        /// knows_player, start_warmth and start_trust, since these people already know the character.
        /// </summary>
        public JObject WhenPlayerIs;
        /// <summary>Something they always have with them, by the name of a prop under Resources/Props. Empty for nothing.</summary>
        public string Prop = "";
        public string Job;
        public string Backstory = "";
        /// <summary>Voice notes for the model: how this person talks.</summary>
        public string Voice = "";
        public List<string> Troubles = new List<string>();
        public List<RelationDef> People = new List<RelationDef>();
        public List<PrivateDef> Private = new List<PrivateDef>();
        /// <summary>What this local knows about the player character before play starts.</summary>
        public string KnowsPlayer = "";
        public int StartWarmth = 45;
        public int StartTrust = 35;
        public string StartMood = "neutral";
        public string Home;
        /// <summary>
        /// Places this local has keys to besides their home, by place id: where they work. Staff-only back doors
        /// (the town plan's back_doors) let them through, and the locals' routes may use them.
        /// </summary>
        public List<string> Keys = new List<string>();
        public List<BlockDef> Schedule = new List<BlockDef>();
        public List<string> FallbackLines = new List<string>();
        public List<string> Wants = new List<string>();
        public List<string> Fears = new List<string>();
        /// <summary>What makes this local like someone more, and less. Guides the feel tag.</summary>
        public List<string> WarmsTo = new List<string>();
        public List<string> CoolsTo = new List<string>();
        /// <summary>Lines in this local's voice, as examples of tone only.</summary>
        public List<string> SampleLines = new List<string>();
        /// <summary>
        /// What being handed a thing is worth to them in warmth, by item id from shop.json, where it
        /// differs from what their written day already shows: tea 2 and coffee 0 for someone who only drinks tea.
        /// </summary>
        public Dictionary<string, int> Gifts;
        /// <summary>Items they never take from anyone, by id: beer for someone who does not drink.</summary>
        public List<string> WontTake;
        /// <summary>RGB 0..1, the grey-box capsule and portrait tint.</summary>
        public float[] Color = { 0.6f, 0.6f, 0.6f };
    }

    public class RelationDef
    {
        /// <summary>A local's id when the person is one of the stateful locals, otherwise empty.</summary>
        public string Id;
        public string Name;
        public string Note;
        /// <summary>How close the two are before anything has happened, 0 to 100. Left out, it is guessed from the note.</summary>
        public int? Bond;
    }

    public class PrivateDef
    {
        public string Text;
        /// <summary>Trust at or above which the local would open up about this.</summary>
        public int Trust = 60;
    }

    public class BlockDef
    {
        public string From;
        public string To;
        public string Place;
        public string Activity;
        /// <summary>An obligation, such as a shift. Plans cannot pull the local away from it.</summary>
        public bool Fixed;
        /// <summary>Small things going on around the local during this block. One is picked per conversation to give them something to talk about.</summary>
        public List<string> Happening = new List<string>();
        /// <summary>What their body does here, said outright: "stand", "sit", "lie" or "lean". Left out, body_actions.json works it out from the activity.</summary>
        public string Body;
        /// <summary>What their hands do here, said outright: "smoke", "drink", "eat", "phone", "read", "carry" or "none". Left out, worked out the same way.</summary>
        public string Hands;
    }

    // ---- State: changes during play and is saved. ----

    public class LocalState
    {
        public string Id;
        public string Mood = "neutral";
        public string Posture = "none";
        /// <summary>0..100, how much they like the player.</summary>
        public int Warmth;
        /// <summary>0..100, how far they would rely on or confide in the player.</summary>
        public int Trust;
        /// <summary>Rolling summary of everything between them and the player.</summary>
        public string Summary = "";
        public List<Fact> Facts = new List<Fact>();
        public List<Commitment> Plans = new List<Commitment>();
        public int Conversations;
        public double LastTalkAbs = -1;
        /// <summary>The last thing they called out to the player outside a conversation, and when.</summary>
        public string LastBarkLine;
        public double LastBarkAbs = -1;
        /// <summary>The day they last said hello and got nothing back. 0 for never.</summary>
        public int GreetingIgnoredDay;
        /// <summary>What has happened lately in their own story, newest last. Shown to them in the prompt.</summary>
        public List<string> Lately = new List<string>();
        /// <summary>Times they are somewhere other than their routine, for part of one day.</summary>
        public List<AppointmentDef> Appointments = new List<AppointmentDef>();
        /// <summary>How far texts have moved their warmth today, so a long thread cannot run it up.</summary>
        public int TextFeelDay;
        public int TextFeelTotal;
        /// <summary>What they mean to do about the player because of what they thought. Kind "none" when nothing.</summary>
        public Intent Intent = new Intent();
        /// <summary>The day they last walked over to the player on purpose. 0 for never.</summary>
        public int SoughtDay;
        /// <summary>The day they last left somewhere to get away from the player. 0 for never.</summary>
        public int LeftDay;
        /// <summary>What they overheard lately that was not about the player, in their own words, newest last.</summary>
        public List<string> Overheard = new List<string>();
        /// <summary>How far overhearing the player has moved their warmth today, so eavesdropping cannot run it up.</summary>
        public int OverheardFeelDay;
        public int OverheardFeelTotal;
        /// <summary>What has gone on between them and other locals lately, in a line each, newest last. Shown to them in the prompt.</summary>
        public List<string> Around = new List<string>();
        /// <summary>The day a friend's word last moved what they think of the player. 0 for never.</summary>
        public int TownWordDay;
        /// <summary>Something the player handed them that they still have in their hand. Null for nothing.</summary>
        public Holding Holding;
        /// <summary>Things the player said they would bring them.</summary>
        public List<Offer> Offers = new List<Offer>();
        /// <summary>How many things the player has handed them today, so a run of coffees cannot buy them.</summary>
        public int GiftDay;
        public int GiftCount;
    }

    public class Fact
    {
        public int Day;
        public int Minute;
        public string Text;
        /// <summary>"direct", "gossip", "plan", "life", "overheard" or "gift".</summary>
        public string Kind = "direct";
        public bool Pinned;
    }

    public class Commitment
    {
        public string Id;
        public int Day;
        public int Minute;
        public string Place;
        public string Note;
        /// <summary>"pending", "kept" or "broken".</summary>
        public string Status = "pending";
    }

    public class SaveData
    {
        public int Version = 2;
        /// <summary>The life this save belongs to. A save from another life is not loaded.</summary>
        public string Life = "";
        public StoryState Story;
        public EconomyState Economy;
        public PhoneState Phone;
        public int Day;
        public double MinuteOfDay;
        public float PlayerX;
        public float PlayerZ;
        public bool HasPlayerPosition;
        public double LastGossipAbs = -1;
        public List<LocalState> Locals = new List<LocalState>();
        /// <summary>The locals' lives with each other. Missing in a save from before that existed.</summary>
        public TownLifeState Town;
        /// <summary>What the player is carrying. Missing in a save from before that existed.</summary>
        public CarryState Carry;
        /// <summary>Stark events and what has followed from them. Missing in a save from before they existed.</summary>
        public StarkState Stark;
        /// <summary>Leaving, housing, the body and the ending. Missing in a save from before they existed.</summary>
        public LeavingState Leaving;
        public HousingState Housing;
        public BodyState Body;
        public WorkState Work;
        public EndingState Ending;
    }

    public static class Tags
    {
        public static readonly string[] Moods = { "neutral", "guarded", "smirk", "irritated", "distracted", "sigh", "warm", "hurt" };
        public static readonly string[] Postures = { "none", "hands_in_pockets", "arms_crossed", "looking_at_phone", "rubbing_neck", "holding_coffee", "smoking", "leaning" };
        public static readonly string[] Moves = { "walk_with", "stop", "turn_away", "leave" };

        public static bool Has(string[] set, string value)
        {
            if (value == null) return false;
            for (int i = 0; i < set.Length; i++) if (set[i] == value) return true;
            return false;
        }
    }
}
