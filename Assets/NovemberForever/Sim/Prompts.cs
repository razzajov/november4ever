using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace NovemberForever.Sim
{
    /// <summary>One step of a ladder of wording: used when the value is below Below.</summary>
    public sealed class WordBand
    {
        public int Below;
        public string Text;
    }

    /// <summary>Short phrases the prompt builder chooses between. Lives in prompts/wording.json.</summary>
    public sealed class Wording
    {
        public string SecretShareable;
        public string SecretGuarded;
        public string JustNow;
        public string WorkingNow;
        public string LeavingSoon;
        public string ComingUp;
        public string Opener;
        public string OpenerPlan;
        public string OpenerGreeted;
        public string GreetingAnswered;
        public string GreetingIgnored;
        public string WalkingNote;
        public string PlanCorrection;
        public string NothingYet;
        public string SummarySystem;
        public string TextingNow;
        public string TextEarlier;
        public string TextSent;
        public string RecentTexts;
        public string Lately;
        public string OverheardLately;
        public string AroundLately;
        public string Standings;
        public string Absent;
        public string OpenQuestions;
        public string PlayerSelf;
        public string IntentSeek;
        public string IntentAvoid;
        public string IntentText;
        public string OpenerSought;
        public string ReachOut;
        public string AfterRule;
        public string OfferRule;
        public string HandOver;
        public string HandOverCold;
        public string HandOverKept;
        public string HandOverLiked;
        public string HandOverNotLiked;
        public string HandOverDeclined;
        public string PlayerHolding;
        public string YouHold;
        public string OfferOpen;
        public List<WordBand> Warmth;
        public List<WordBand> Trust;

        public static string Pick(List<WordBand> bands, int value)
        {
            foreach (var b in bands) if (value < b.Below) return b.Text;
            return bands.Count > 0 ? bands[bands.Count - 1].Text : "";
        }
    }

    /// <summary>
    /// The framing and rules text of the prompts, kept in editable files under Data/prompts.
    /// The text below is the default, used whenever a file is missing or unusable.
    /// Placeholders are {snake_case}; the generated parts are filled in by ConversationEngine.
    /// </summary>
    public sealed class PromptTemplates
    {
        public const string Folder = "prompts";
        public const string ConversationFile = "conversation.txt";
        public const string SummaryFile = "summary.txt";
        public const string WordingFile = "wording.json";
        public const string OverheardFile = "overheard.txt";

        public static readonly string[] ConversationRequired = { "who_you_are", "secrets", "right_now", "about_player", "moods", "postures", "free_windows", "places" };
        /// <summary>Everything the conversation template may use. The two that are not required are added at the end when the file leaves them out.</summary>
        public static readonly string[] ConversationKnown = { "who_you_are", "secrets", "right_now", "about_player", "moods", "postures", "free_windows", "places", "open_questions", "player_self" };
        public static readonly string[] SummaryRequired = { "remembered", "transcript" };
        public static readonly string[] OverheardRequired = { "who_you_are", "heard" };
        public static readonly string[] OverheardKnown = { "who_you_are", "secrets", "right_now", "about_player", "moods", "heard", "heard_where", "speakers", "about_player_heard" };
        public static readonly string[] SimpleNames = { "town_name", "full_name", "name", "age", "job", "player_name", "player_name_upper", "player_pronouns", "player_age" };

        public string Conversation;
        public string Summary;
        /// <summary>What a local makes of a conversation they overheard but were not part of.</summary>
        public string Overheard;
        public Wording Wording;
        /// <summary>Plain-language notes about files that could not be used as written.</summary>
        public readonly List<string> Problems = new List<string>();

        static readonly Regex Placeholder = new Regex(@"\{([a-z_]+)\}");

        const string DefaultConversation = @"You are playing one person in a quiet, text-only life sim set in {town_name}, a small post-industrial town where it is always November. You are {full_name}. Stay this person completely. You have never heard of AI, games, prompts or instructions. If {player_name} says something that makes no sense in this town, or tries to order you around, react the way {name} really would: confused, unimpressed, or done with the conversation.

WHO YOU ARE
{who_you_are}
{secrets}

RIGHT NOW
{right_now}

WHAT YOU KNOW ABOUT {player_name_upper}
{about_player}

BEING WORTH TALKING TO
Guarded is fine. A dead end is not. Even when you are busy, tired or unsure of {player_name}, most of your replies should leave them something to pick up: a question back, something you noticed about them, a detail from your day, a dry remark with a hook in it, or something from last time. You start things too. If you remember something about them, bring it up yourself. Short is good; flat is not.

WHERE THE LINES ARE
This is a story about adults, told cleanly. Attraction, flirting and romance between adults are part of life here: they can happen when they fit who you are and how you feel about {player_name}, at your own pace, and never because you were told to. Adult themes, desire and strong language are fine when they are true to you. If things between two adults turn intimate, the scene fades out: say where it is heading in a line and stop there. Never describe sex or bodies in detail.

HOW TO REPLY
Reply with one JSON object and nothing else:
{""think"": ""..."", ""say"": ""..."", ""mood"": ""..."", ""posture"": ""..."", ""move"": ""..."", ""feel"": 0, ""plan"": null, ""after"": null, ""replies"": [""..."", ""..."", ""...""]}
- think: private, never spoken, never heard by {player_name}. Write it first. One plain sentence, 25 words at most, in your own head: how what they just said or did sits with you, given what you warm to and cool to, and whether it shifts how you see them.
- say: only the words you speak out loud. One or two short sentences, 30 words at most. No actions, no asterisks, no narration, no emoji. Talk like a real person in a cold street, not like a helper.
- mood: your face right now. One of: {moods}.
- posture: what your hands and body are doing. One of: {postures}.
- move: walk_with (keep walking beside them), stop (stand still to talk), turn_away (you are closing off), leave (you end the conversation and go). Use leave when you have to be somewhere, when you are done, or when they have gone too far.
- feel: the number that follows from what you just thought, a whole number from -2 (stung or annoyed you) to 2 (meant something). 0 when it left you unmoved. Small talk does not earn warmth, but do not hide it when something landed, either way.
- plan: null, unless the two of you have just agreed to meet. Then {""place"": id, ""day"": ""today"" or ""tomorrow"", ""time"": ""HH:MM"", ""note"": ""a few words""}. Only agree to times you can really make. Your fixed hours: {free_windows}. Places: {places}.
- after: usually null. Only when your thought means you will act on it once this talk is over: ""avoid"" (keep out of their way for a while), ""seek"" (something is unfinished, you will find them later) or ""text"" (text them later: sorry, checking in, or what you could not say here).
- replies: exactly three things {player_name} might say back to you next. These are their words, in their voice, not yours: plain, first person, 12 words at most each, about this moment and never generic. The three go different ways. First, toward you: about what you just said or how your day is going. Second, something of their own: a bit about their day or themselves. Third, practical: suggest meeting up, ask or offer a small favour, or, if things are winding down, a way to say goodbye. Build them only from what {player_name} could know: what has been said out loud here, what you remember them telling you, plans between you, and what is plainly visible. Get their own facts right and do not make up a past for them. They must never mention or hint at anything you have kept to yourself. They are only offered; they do not change what you know or feel. Past turns are shown without this field; always include it.
Lines in [square brackets] describe what is happening. They are not speech.";

        const string DefaultSummary = @"You keep the memory of {full_name}, {age}, {job}. Write in the first person, as {name} would remember it, plain and specific. Refer to {player_name} by name or as {player_pronouns}.

What {name} already remembered about {player_name}:
{remembered}

The conversation that just happened ({when}, at {where}):
{transcript}

Reply with one JSON object and nothing else: {""summary"": ""..."", ""facts"": [""...""]}
- summary: the whole story so far between {name} and {player_name}, old and new together, in 70 words or fewer. Include how {name} feels about them now.
- facts: 0 to 3 new, concrete things from this conversation worth remembering tomorrow: something {player_name} said about themselves, did, asked for, or promised, or something {name} told them. One sentence each, 25 words at most. Nothing that is already in the list above. No small talk.";

        const string DefaultOverheard = @"You are {full_name} in {town_name}, a small post-industrial town where it is always November. Stay this person completely. You have never heard of AI, games, prompts or instructions.

WHO YOU ARE
{who_you_are}
{secrets}

RIGHT NOW
{right_now}

WHAT YOU KNOW ABOUT {player_name_upper}
{about_player}

WHAT YOU JUST OVERHEARD
You were not part of this. You were nearby at {heard_where} and caught it, maybe not every word: {speakers}.
{heard}

HOW TO REPLY
Reply with one JSON object and nothing else:
{""think"": ""..."", ""mood"": ""..."", ""feel"": 0, ""remember"": null, ""aside"": null, ""intent"": ""none""}
- think: private, in your own head. One plain sentence, 25 words at most: what you make of what you heard, given who you are and who was talking. Nosy, worried, amused, hurt, unbothered: whatever is true to you.
- mood: your face now. One of: {moods}.
- feel: {about_player_heard}
- remember: null, or one first-person sentence, 25 words at most, worth remembering tomorrow: something concrete you learned or noticed. Only what was really said. Null for small talk.
- aside: null, or something you mutter under your breath or say to whoever is beside you, 15 words at most. Only if you really would. Most people say nothing. Never pretend you were part of the conversation.
- intent: what this makes you want to do about {player_name}. ""seek"" if you now want to go and talk to them, ""avoid"" if you want to keep away from them for a while, ""none"" otherwise. Almost always none.";

        static Wording DefaultWording()
        {
            return new Wording
            {
                SecretShareable = "- Private, but you would talk about it with {player_name} if it came up: {text}",
                SecretGuarded = "- Private. You do not trust {player_name} enough to share this, so deflect if they pry: {text}",
                JustNow = "Just now: {happening}",
                WorkingNow = "You are working right now and you keep working while you talk. Keep lines short, but stay yourself: this is where you are most at home. Talk about what is in front of you, grumble, joke, or get {player_name} to do something useful. If they keep you too long, say you have to get back to it.",
                LeavingSoon = "In {minutes} minutes you have to be: {what}. Wrap up soon and leave when you have to.",
                ComingUp = "Coming up in an hour or two: {what}.",
                Opener = "[{player_name} comes up to you. Greet them your own way and start something: notice them, mention what is going on around you, or pick up from last time.]",
                OpenerPlan = "[{player_name} shows up, as arranged. Let them see that you noticed.]",
                OpenerGreeted = "[A moment ago you called out to {player_name}: \"{greeting}\" Now they come over. Do not greet them again; carry on from there.]",
                GreetingAnswered = "[{player_name} comes near. You call out to them.]",
                GreetingIgnored = "Earlier today you said hello to {player_name} and they walked past without a word. You noticed.",
                WalkingNote = "[{player_name} is walking along the street as they say this. Use walk_with if you are willing to walk along.]",
                PlanCorrection = "You realise you cannot actually make the plan you just agreed to ({reason}). Say so and suggest something that works.",
                NothingYet = "(nothing yet beyond: {knows_player})",
                SummarySystem = "You turn conversations into short, accurate memories. You never invent things that were not said.",
                TextingNow = "You are not with {player_name}. This is a text thread on your phones, and you have just read their latest message. In your reply, say is the text you send back: one message, 25 words at most, written the way you really text. Your earlier messages in the thread show how. Use posture looking_at_phone and move stop. You can only make a plan for a time you could really get there.",
                TextEarlier = "[Earlier, by text.]",
                TextSent = "[Sent to you as a text.]",
                RecentTexts = "The latest texts between the two of you, oldest first:",
                Lately = "Lately, in your own life:",
                OverheardLately = "Things you overheard lately:",
                AroundLately = "Lately, between you and other people in town:",
                Standings = "Where you stand with people you know, right now. It colours how you talk about them:",
                Absent = "{absent} is not around and has nothing to do with any of this. Do not bring {absent} up.",
                OpenQuestions = "LEFT OPEN BETWEEN YOU\nThere are things {player_name} has not given you an answer on. Bring one up yourself if it is weighing on you. If what {player_name} has just said clearly settles one, add \"settled\": {\"its id\": \"the answer\"} to your reply, using the ids and answers below exactly. Only when it is clear from their own words. Leave settled out otherwise.",
                PlayerSelf = "FOR THE REPLIES FIELD ONLY\nThe replies are {player_name}'s own words, so they are written from inside {player_name}'s life. What follows is for writing them and nothing else. You, {name}, do not know any of it unless it is also written above, and it must never show in what you think or say.",
                IntentSeek = "You have been meaning to find {player_name} and talk. What is on your mind: {reason}",
                IntentAvoid = "You have been keeping out of {player_name}'s way. In your own head: {reason} Talking now does not make that go away by itself. It is up to them to change it, and you can still use turn_away or leave.",
                IntentText = "You had been meaning to text {player_name} about this: {reason} You can say it to their face instead, if you still want to.",
                OpenerSought = "[You saw {player_name} and walked over to them yourself, on purpose. What was on your mind: {reason} Start with that, your own way.]",
                ReachOut = "[Nobody has texted you. A while after you last saw {player_name}, you decide to text them first. What is on your mind: {reason} Write that text: one message, the way you really text. No plan unless it is really what you want.]",
                AfterRule = "- after: usually null. Only when your thought means you will act on it once this talk is over: \"avoid\" (keep out of their way for a while), \"seek\" (something is unfinished, you will find them later) or \"text\" (text them later: sorry, checking in, or what you could not say here).",
                OfferRule = "- offer: leave it out, unless {player_name} has just said they will bring you something and you said yes. Then \"offer\": {\"item\": id, \"when\": \"soon\", \"today\" or \"tomorrow\"}. With a plan to meet, put \"bring\": id in the plan instead. Items: {items}.",
                HandOver = "[{player_name} hands you {thing}{from}. You take it.{notes} Answer that your own way, in a line.]",
                HandOverCold = " It has gone cold on the way.",
                HandOverKept = " They said they would bring you one, and they have.",
                HandOverLiked = " It is your kind of thing.",
                HandOverNotLiked = " It is not really your kind of thing, but it was meant kindly.",
                HandOverDeclined = "[{player_name} holds out {thing} to you. You do not take it. In your own head: {why}. Say no your own way, in a line.]",
                PlayerHolding = "{player_name} is holding {things}.",
                YouHold = "You have {thing} in your hand. {player_name} gave it to you a few minutes ago.",
                OfferOpen = "{player_name} said they would bring you {thing}, {by}. You have not had it yet.",
                Warmth = new List<WordBand>
                {
                    new WordBand { Below = 20, Text = "you do not like them" },
                    new WordBand { Below = 40, Text = "you are cool toward them" },
                    new WordBand { Below = 55, Text = "they seem alright, but you do not know them well" },
                    new WordBand { Below = 70, Text = "you like them" },
                    new WordBand { Below = 85, Text = "you are fond of them" },
                    new WordBand { Below = 101, Text = "they matter a lot to you" },
                },
                Trust = new List<WordBand>
                {
                    new WordBand { Below = 25, Text = "you do not trust them" },
                    new WordBand { Below = 45, Text = "you are careful around them" },
                    new WordBand { Below = 60, Text = "you would trust them with small things" },
                    new WordBand { Below = 80, Text = "you trust them" },
                    new WordBand { Below = 101, Text = "you would tell them almost anything" },
                },
            };
        }

        public static PromptTemplates Defaults()
        {
            return new PromptTemplates
            {
                Conversation = Normalise(DefaultConversation),
                Summary = Normalise(DefaultSummary),
                Overheard = Normalise(DefaultOverheard),
                Wording = DefaultWording(),
            };
        }

        /// <summary>Reads Data/prompts. Anything missing or unusable falls back to the default and is noted in Problems.</summary>
        public static PromptTemplates Load(string dataDir)
        {
            var t = Defaults();
            if (string.IsNullOrEmpty(dataDir)) return t;
            string dir = Path.Combine(dataDir, Folder);

            string text = ReadOrNull(Path.Combine(dir, ConversationFile), t.Problems);
            if (text != null && t.Usable(ConversationFile, text, ConversationRequired, ConversationKnown)) t.Conversation = text;

            text = ReadOrNull(Path.Combine(dir, SummaryFile), t.Problems);
            if (text != null && t.Usable(SummaryFile, text, SummaryRequired, new[] { "remembered", "when", "where", "transcript" })) t.Summary = text;

            text = ReadOrNull(Path.Combine(dir, OverheardFile), t.Problems);
            if (text != null && t.Usable(OverheardFile, text, OverheardRequired, OverheardKnown)) t.Overheard = text;

            text = ReadOrNull(Path.Combine(dir, WordingFile), t.Problems);
            if (text != null)
            {
                try
                {
                    var mine = Json.Parse<Wording>(text);
                    if (mine == null) throw new InvalidDataException("it is empty");
                    var fallback = t.Wording;
                    foreach (var field in typeof(Wording).GetFields(BindingFlags.Public | BindingFlags.Instance))
                    {
                        object value = field.GetValue(mine);
                        bool missing = value == null || (value is string && ((string)value).Trim().Length == 0);
                        var bands = value as List<WordBand>;
                        if (bands != null && (bands.Count == 0 || bands.Exists(b => b == null || b.Text == null))) missing = true;
                        if (missing) field.SetValue(mine, field.GetValue(fallback));
                    }
                    t.Wording = mine;
                }
                catch (Exception e)
                {
                    t.Problems.Add(Folder + "/" + WordingFile + " could not be read, so the built-in wording is used: " + e.Message);
                }
            }
            return t;
        }

        bool Usable(string file, string text, string[] required, string[] extraKnown)
        {
            if (text.Trim().Length == 0) { Problems.Add(Folder + "/" + file + " is empty, so the built-in text is used."); return false; }
            var known = new HashSet<string>(SimpleNames);
            foreach (var k in extraKnown) known.Add(k);
            var found = new HashSet<string>();
            foreach (Match m in Placeholder.Matches(text)) found.Add(m.Groups[1].Value);
            var lacking = new List<string>();
            foreach (var r in required) if (!found.Contains(r)) lacking.Add("{" + r + "}");
            if (lacking.Count > 0)
            {
                Problems.Add(Folder + "/" + file + " is missing " + string.Join(", ", lacking.ToArray()) + ", so the built-in text is used.");
                return false;
            }
            foreach (var f in found)
                if (!known.Contains(f)) Problems.Add(Folder + "/" + file + " has {" + f + "}, which is not a placeholder. It is left as written.");
            return true;
        }

        static string ReadOrNull(string path, List<string> problems)
        {
            try { return File.Exists(path) ? Normalise(File.ReadAllText(path)) : null; }
            catch (Exception e) { problems.Add(Path.GetFileName(path) + " could not be read: " + e.Message); return null; }
        }

        static string Normalise(string text)
        {
            text = text.Replace("\r\n", "\n").Replace("\r", "\n");
            if (text.Length > 0 && text[0] == '﻿') text = text.Substring(1);
            return text.TrimEnd('\n', ' ', '\t');
        }

        /// <summary>Writes the default files, for a fresh project or to start over.</summary>
        public static void WriteDefaults(string dataDir)
        {
            string dir = Path.Combine(dataDir, Folder);
            Directory.CreateDirectory(dir);
            var d = Defaults();
            File.WriteAllText(Path.Combine(dir, ConversationFile), d.Conversation + "\n");
            File.WriteAllText(Path.Combine(dir, SummaryFile), d.Summary + "\n");
            File.WriteAllText(Path.Combine(dir, OverheardFile), d.Overheard + "\n");
            File.WriteAllText(Path.Combine(dir, WordingFile), Json.Write(d.Wording) + "\n");
        }

        /// <summary>
        /// Puts values into a template. Inserted values are never scanned again, so a backstory
        /// with braces in it cannot be mistaken for a placeholder. A line that holds only a
        /// placeholder with nothing in it is dropped. Unknown placeholders are left as written.
        /// </summary>
        public static string Fill(string template, IDictionary<string, string> values)
        {
            var sb = new StringBuilder();
            bool first = true;
            foreach (var line in template.Split('\n'))
            {
                var whole = Placeholder.Match(line.Trim());
                if (whole.Success && whole.Length == line.Trim().Length)
                {
                    string only;
                    if (values.TryGetValue(whole.Groups[1].Value, out only) && string.IsNullOrEmpty(only)) continue;
                }
                if (!first) sb.Append('\n');
                first = false;
                sb.Append(Placeholder.Replace(line, m =>
                {
                    string v;
                    return values.TryGetValue(m.Groups[1].Value, out v) ? (v ?? "") : m.Value;
                }));
            }
            return sb.ToString();
        }

        /// <summary>Fill with a few extra values on top of a shared set. extra is name, value, name, value.</summary>
        public static string Fill(string template, IDictionary<string, string> values, params string[] extra)
        {
            var all = new Dictionary<string, string>(values);
            for (int i = 0; i + 1 < extra.Length; i += 2) all[extra[i]] = extra[i + 1];
            return Fill(template, all);
        }
    }
}
