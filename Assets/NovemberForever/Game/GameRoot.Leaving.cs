using System;
using System.Collections;
using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// The way down and the way out, on screen. The rules are all in the simulation (Housing,
    /// WaysOut, Body, StarkEvents, Goals); this shows them where they happen. The notice is read
    /// on the door, a lost home's key does not turn, a floor is slept on at the host's door and a
    /// bench at the bench, each way out is offered where it starts, and the big asks are made to
    /// a person's face, from the Q list or in the player's own words.
    /// </summary>
    public sealed partial class GameRoot
    {
        // ---- Home, as it stands ----

        /// <summary>Where the player lives now: the life's home, a rented room, or nowhere.</summary>
        string HomeNow()
        {
            if (Session.Housing != null && Session.Housing.Active) return Session.Housing.HomePlace;
            return Session.Player.Home;
        }

        /// <summary>After a night or a skip the simulation may have put the player somewhere else: a host's, the hospital's door. Go there.</summary>
        void PutPlayerAtSimPlace()
        {
            string place = Session.PlayerPlace;
            if (string.IsNullOrEmpty(place) || !HasAnchor(place)) return;
            placeCheckedAt = -1f;
            if (Here() == place) return;
            Player.Teleport(AnchorPosition(place) + Vector3.up * 0.1f, Player.Yaw);
            placeCheckedAt = -1f;
        }

        // ---- Rows for the place menu ----

        /// <summary>Whether anything here belongs to the way down or the way out: a door, a floor, a bench to sleep on, food, a way out.</summary>
        bool HasLeavingRows(string place)
        {
            if (place == null || !HasLife) return false;
            var rows = new List<ListItem>();
            AddLeavingRows(rows, place, Session.World.Place(place));
            return rows.Count > 0;
        }

        void AddLeavingRows(List<ListItem> rows, string place, PlaceDef def)
        {
            if (!HasLife || def == null || Session.Ending != null) return;
            var housing = Session.Housing;
            var body = Session.Body;
            var economy = Session.Economy;

            // The door of home: the notice while it is up, the new lock once it has been changed.
            string door = housing == null ? null : housing.DoorLine(place);
            if (door != null)
            {
                bool locked = housing.LostHome == place;
                rows.Add(new ListItem { Label = locked ? "Try the key" : "Read the notice on the door", Do = () => Think(door) });
            }

            // A floor, a room or a bench.
            if (housing != null && housing.Active)
            {
                if (housing.Host != null && Session.Residents.Defs[housing.State.Host].Home == place)
                    rows.Add(new ListItem { Label = "Sleep at " + Session.Residents.Defs[housing.State.Host].Name + "'s until morning", Do = () => StartCoroutine(SleepRoutine()) });
                else if (!housing.Housed && housing.Host == null && (def.Wait || def.Public))
                    rows.Add(new ListItem { Label = "Sleep here, outside", Do = () => StartCoroutine(SleepRoutine()) });
                if (!housing.Housed)
                    foreach (var room in housing.RoomsToLet())
                    {
                        if (room.Place != place) continue;
                        var r = room;
                        long cost = Money.Cents(room.Deposit) + Money.Cents(room.Amount);
                        bool short_ = cost > economy.Cents;
                        rows.Add(new ListItem
                        {
                            Label = "Take " + room.Name + ": " + Money.Format(cost) + " now, then " + Money.Format(Money.Cents(room.Amount)) + " every " + room.EveryDays + " days" + (short_ ? "  (you do not have it)" : ""),
                            Dim = short_,
                            Do = () => { string problem = housing.RentRoom(r.Id); if (problem != null) Toast(problem); SaveNow(); },
                        });
                    }
            }

            // Something to eat, once the body is something to think about.
            if (body != null && body.Active && body.Hunger >= body.Def.EatAbove)
                foreach (var food in body.Foods())
                {
                    var f = food;
                    long price = Money.Cents(food.Price);
                    bool short_ = price > economy.Cents;
                    rows.Add(new ListItem
                    {
                        Label = "Eat: " + food.Name + ", " + Money.Format(price) + (short_ ? "  (you do not have it)" : ""),
                        Dim = short_,
                        Do = () => { string problem = body.Eat(f.Id); Toast(problem ?? "You eat. " + Capital(f.Name) + "."); SaveNow(); },
                    });
                }

            // The ways out that start here.
            var leaving = Session.Leaving;
            if (leaving == null || !leaving.Active) return;
            foreach (var way in leaving.Def.Ways)
            {
                bool here = way.From.Count > 0 ? way.From.Contains(place) : way.Meet == place;
                if (!here) continue;
                var w = way;
                if (!Session.Story.Holds(way.If))
                {
                    rows.Add(new ListItem { Label = way.Label + (string.IsNullOrEmpty(way.Unavailable) ? "" : "  (" + way.Unavailable.TrimEnd('.') + ")"), Dim = true });
                    continue;
                }
                string with = leaving.CompanionHere(way);
                string withText = with == null ? "" : ", with " + Session.Residents.Defs[with].Name;
                string fare = way.Fare > 0 ? ", " + Money.Format(Money.Cents(way.Fare)) : "";
                string problem = leaving.CannotLeave(way.Id);
                if (problem == null)
                {
                    rows.Add(new ListItem { Label = way.Label + withText + fare, Do = () => OpenLeaveConfirm(w) });
                    continue;
                }
                if (way.Departs.Count > 0 && problem.StartsWith("The next one", StringComparison.Ordinal))
                {
                    double next = leaving.NextDeparture(way, Session.Clock.AbsMinute);
                    double board = next - way.BoardMinutes + 1;
                    bool tomorrow = GameClock.DayOf(next) > Session.Clock.Day;
                    rows.Add(new ListItem
                    {
                        Label = way.Label + withText + fare + "  (next " + TimeUtil.FormatHm(GameClock.MinuteOf(next)) + (tomorrow ? " tomorrow" : "") + "; wait for it)",
                        Do = () => StartCoroutine(SkipRoutine(() => Session.WaitUntil(GameClock.DayOf(board), GameClock.MinuteOf(board), place))),
                    });
                    continue;
                }
                rows.Add(new ListItem { Label = way.Label + "  (" + problem.TrimEnd('.') + ")", Dim = true });
            }
        }

        static string Capital(string s) { return string.IsNullOrEmpty(s) ? "" : char.ToUpper(s[0]) + s.Substring(1); }

        void OpenList(string title, List<ListItem> items)
        {
            list = items;
            listTitle = title;
            listIndex = 0;
            while (listIndex < list.Count - 1 && list[listIndex].Dim) listIndex++;
        }

        // ---- Leaving town ----

        /// <summary>
        /// Before going: who knows and who does not, and anyone left standing somewhere. Nothing
        /// stops the player. This is only the last look back.
        /// </summary>
        void OpenLeaveConfirm(WayOutDef way)
        {
            var leaving = Session.Leaving;
            var rows = new List<ListItem>();
            var told = new List<string>();
            var untold = new List<KeyValuePair<int, string>>();
            foreach (var id in Session.Residents.Defs.Keys)
            {
                var s = Session.Residents.States[id];
                if (leaving.State.Told.Contains(id)) { told.Add(Session.Residents.Defs[id].Name); continue; }
                if (s.Warmth >= leaving.Def.Ending.KnownAbove) untold.Add(new KeyValuePair<int, string>(s.Warmth * 2 + s.Trust, Session.Residents.Defs[id].Name));
            }
            untold.Sort((a, b) => b.Key.CompareTo(a.Key));
            if (told.Count > 0) rows.Add(new ListItem { Label = "You told " + JoinNames(told) + ".", Dim = true });
            if (untold.Count > 0)
            {
                var names = new List<string>();
                for (int i = 0; i < untold.Count && i < 4; i++) names.Add(untold[i].Value);
                rows.Add(new ListItem { Label = JoinNames(names) + (names.Count == 1 ? " does" : " do") + " not know.", Dim = true });
            }
            var along = leaving.State.Along;
            string with = leaving.CompanionHere(way);
            if (along != null && along.Local != with && Session.Residents.Defs.ContainsKey(along.Local))
                rows.Add(new ListItem { Label = Session.Residents.Defs[along.Local].Name + " is expecting you at " + Session.Residents.PlaceName(along.Place) + ", " + Goals.By(Session, GameClock.Abs(along.Day, along.Minute)).Replace("by ", "") + ".", Dim = true });
            long owed = Session.Economy.TotalOwed();
            if (owed > 0) rows.Add(new ListItem { Label = Money.Format(owed) + " is still owed.", Dim = true });
            rows.Add(new ListItem { Label = "Go. You will not come back.", Do = () => StartCoroutine(LeaveRoutine(way)) });
            rows.Add(new ListItem { Label = "Not yet", Do = () => { } });
            OpenList(Capital(way.Label) + (with == null ? "" : ", with " + Session.Residents.Defs[with].Name), rows);
        }

        static string JoinNames(List<string> names)
        {
            if (names.Count == 0) return "";
            if (names.Count == 1) return names[0];
            return string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
        }

        IEnumerator LeaveRoutine(WayOutDef way)
        {
            if (Partner != null) EndConversation("goodbye");
            sleeping = true;
            fadeText = "";
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime * 1.2f) { fade = t; yield return null; }
            fade = 1f;
            var result = Session.Leaving.Leave(way.Id);
            ResettleFillers();
            foreach (var actor in Locals) actor.Warp();
            SaveNow();
            if (Session.Ending != null) { sleeping = false; yield break; }   // The ending takes the screen from here.
            PutPlayerAtSimPlace();
            fadeText = TimeUtil.FormatHm(Session.Clock.MinuteOfDay);
            yield return new WaitForSecondsRealtime(1.6f);
            for (float t = 1f; t > 0f; t -= Time.unscaledDeltaTime * 1.5f) { fade = t; yield return null; }
            fade = 0f;
            sleeping = false;
            if (result.Problem != null) Toast(result.Problem);
            // A try that went wrong is told by the journal: caught, or the hospital.
        }

        // ---- The big asks, to someone's face ----

        /// <summary>Whether Q has anything to offer in this conversation.</summary>
        bool CanAsk()
        {
            return HasLife && Partner != null && Session.Leaving != null && Session.Leaving.Active && Session.Ending == null;
        }

        void OpenAskList()
        {
            if (!CanAsk()) return;
            var who = Partner;
            string id = who.Id, name = who.Def.Name;
            var leaving = Session.Leaving;
            var housing = Session.Housing;
            var talk = leaving.Def.Talk;
            var convo = Session.Conversation;
            var rows = new List<ListItem>();

            if (!leaving.State.Told.Contains(id))
                rows.Add(new ListItem
                {
                    Label = "Tell " + name + " you are leaving town",
                    Do = () => { leaving.Tell(id); SaveNow(); SayDecidedLine(convo.TalkLine(id, talk.SayLeaving), convo.TalkLine(id, talk.DecidedTold)); },
                });

            var along = leaving.State.Along;
            if (along != null && along.Local == id)
                rows.Add(new ListItem
                {
                    Label = "Call off leaving together",
                    Do = () => { string said = leaving.CallOff(); if (said != null) Toast(said); SaveNow(); SayDecidedLine(convo.TalkLine(id, talk.SayCallOff), convo.TalkLine(id, talk.DecidedCallOff)); },
                });
            else
                rows.Add(new ListItem
                {
                    Label = "Ask " + name + " to leave town with you",
                    Do = () =>
                    {
                        var would = leaving.WouldCome(id);
                        if (would.Yes) OpenAlongPicker(who, true);
                        else { Toast(would.Line); SayDecidedLine(convo.TalkLine(id, talk.SayComeOpen), convo.Decided(id, false, would.Why, would.Line)); }
                    },
                });

            if (housing != null && housing.NeedsFloor && housing.Host != id)
                rows.Add(new ListItem
                {
                    Label = "Ask " + name + " if you can sleep at theirs",
                    Do = () =>
                    {
                        var answer = housing.AskToStay(id);
                        Toast(answer.Line);
                        SaveNow();
                        SayDecidedLine(convo.TalkLine(id, talk.SayStay), convo.Decided(id, answer.Yes, answer.Why, answer.Line, answer.Yes ? "A few nights, on the floor or the sofa." : ""));
                    },
                });
            if (housing != null && housing.Host == id)
            {
                long keep = Money.Cents(housing.Def.Hosts.NightValue) * 3;
                bool short_ = keep > Session.Economy.Cents;
                rows.Add(new ListItem
                {
                    Label = "Put " + Money.Format(keep) + " toward your keep" + (short_ ? "  (you do not have it)" : ""),
                    Dim = short_,
                    Do = () => { string problem = housing.ChipIn(keep); Toast(problem ?? "You put " + Money.Format(keep) + " on the side for " + name + "."); SaveNow(); },
                });
            }
            rows.Add(new ListItem { Label = "Never mind", Do = () => { } });
            OpenList("Ask " + name, rows);
        }

        /// <summary>How, and when. The times offered are the ones the game would accept.</summary>
        void OpenAlongPicker(LocalActor who, bool fromList)
        {
            if (who == null || Partner != who) return;
            var leaving = Session.Leaving;
            var talk = leaving.Def.Talk;
            var convo = Session.Conversation;
            string id = who.Id, name = who.Def.Name;
            var rows = new List<ListItem>();
            foreach (var slot in leaving.Slots())
            {
                var s = slot;
                string weekday = NovemberForever.Sim.Fill.Weekday(Session.Clock.Weekdays[(s.Day - 1) % Session.Clock.Weekdays.Length]);
                string when = s.Day == Session.Clock.Day ? "today" : s.Day == Session.Clock.Day + 1 ? "tomorrow" : weekday;
                rows.Add(new ListItem
                {
                    Label = Capital(WaysOut.ShortName(s.Way)) + ", " + when + " at " + TimeUtil.FormatHm(s.Minute) + ", from " + Session.Residents.PlaceName(s.Place),
                    Do = () =>
                    {
                        var answer = leaving.AskAlong(id, s.Way.Id, s.Day, s.Minute);
                        Toast(answer.Line);
                        SaveNow();
                        string what = Session.Residents.PlaceName(s.Place) + ", " + weekday + " at " + TimeUtil.FormatHm(s.Minute) + ". Bring one bag. Tell nobody.";
                        SayDecidedLine(convo.TalkLine(id, talk.SayCome, "way", Capital(WaysOut.ShortName(s.Way)), "weekday", weekday, "time", TimeUtil.FormatHm(s.Minute)),
                            convo.Decided(id, answer.Yes, answer.Why, answer.Line, what));
                    },
                });
            }
            if (rows.Count == 0) { Toast("There is no way out you could both take this week."); return; }
            rows.Add(new ListItem { Label = "Not now", Do = () => { } });
            OpenList("Leave with " + name + ": how, and when?", rows);
        }

        /// <summary>The player says a line and the local answers what the game has already decided.</summary>
        async void SayDecidedLine(string text, string decided)
        {
            if (Partner == null || Waiting) return;
            string line = ConversationEngine.CleanPlayerLine(text);
            if (line.Length == 0) return;
            var actor = Partner;
            ShowSubtitle(Session.Player.Name, line, true);
            Waiting = true;
            try
            {
                var reply = await Session.Conversation.SayDecided(line, decided);
                reply.Asked = null;   // Already decided and acted on, from the list.
                Hear(actor, reply);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Waiting = false;
            }
        }

        /// <summary>A big ask the player made in their own words, reported by the local and decided by the game.</summary>
        void HeardAsk(LocalActor actor, Reply reply)
        {
            if (reply == null || string.IsNullOrEmpty(reply.Asked)) return;
            SaveNow();
            if (reply.Asked == "come" && reply.AskedYes) { OpenAlongPicker(actor, false); return; }
            if (reply.Asked == "leaving") { Toast(actor.Def.Name + " has heard it from you."); return; }
            if (!string.IsNullOrEmpty(reply.AskedLine)) Toast(reply.AskedLine);
        }

        // ---- The goal line ----

        GoalLine goalShown;
        string goalText;
        float goalAlpha;
        float goalsCheckedAt = -10f;
        List<GoalLine> goalsNow = new List<GoalLine>();

        /// <summary>The goal on the line, for the tests that play the game by themselves.</summary>
        public string GoalOnScreen { get { return goalAlpha < 0.5f ? null : goalText; } }

        void UpdateGoals()
        {
            if (!HasLife) return;
            if (Time.unscaledTime - goalsCheckedAt > 0.5f)
            {
                goalsCheckedAt = Time.unscaledTime;
                goalsNow = Goals.Open(Session);
            }
            var first = goalsNow.Count > 0 ? goalsNow[0] : null;
            // The goal line steps aside for a conversation, the map, a fade, and the first moments' own line.
            bool quiet = first == null || Partner != null || Typing || MapOpen || menuOpen || sleeping || Observing || DebugOpen || ThoughtsOpen || (stepShown != null && stepAlpha > 0.01f) || Session.Ending != null;
            if (!quiet)
            {
                string text = Goals.Line(Session, first);
                if (goalsNow.Count > 1) text += "   (+" + (goalsNow.Count - 1) + " in your notes)";
                if (goalText != text && goalAlpha <= 0.01f) { goalText = text; goalShown = first; }
                else if (goalShown != null && goalShown.Kind == first.Kind && goalShown.Text == first.Text) goalText = text;
            }
            bool want = !quiet && goalShown != null && first.Kind == goalShown.Kind && first.Text == goalShown.Text;
            goalAlpha = Mathf.MoveTowards(goalAlpha, want ? 1f : 0f, Time.unscaledDeltaTime / 0.6f);
        }

        void DrawGoalLine(float W)
        {
            if (goalText == null || goalAlpha <= 0.01f) return;
            DrawStrip(W, goalText, Goals.Urgent(Session, goalShown), goalAlpha);
        }

        /// <summary>Where each goal is done, on the map: a floor, a door to knock on, a bench to meet at.</summary>
        void AddGoalMarkers(List<MapMarker> markers)
        {
            if (!HasLife) return;
            foreach (var goal in Goals.Now(Session))
            {
                if (string.IsNullOrEmpty(goal.Place) || !HasAnchor(goal.Place) || goal.Kind == "rent") continue;
                var c = goal.Status ? new Color(1, 1, 1, 0.7f) : SubtitleYellow;
                string letter = goal.Kind == "staying" ? "F" : "!";
                markers.Add(new MapMarker { At = AnchorPosition(goal.Place), Color = c, Letter = letter, Label = goal.Status ? goal.Text : Goals.Line(Session, goal) });
            }
        }

        // ---- Notes on the phone ----

        public const string NotesThread = "#notes";

        void DrawNotes(Rect box)
        {
            var head = new GUIStyle(smallStyle) { fontSize = 24, fontStyle = FontStyle.Bold };
            var line = new GUIStyle(smallStyle) { fontSize = 20, wordWrap = true };
            var faint = new GUIStyle(smallStyle) { fontSize = 16, wordWrap = true };
            float x = box.x + 20, w = box.width - 40, y = box.y + 14;
            GUI.Label(new Rect(x, y, w, 34), "Notes", head);
            y += 46;

            var all = Goals.Now(Session);
            if (all.Count == 0)
            {
                var was = GUI.color;
                GUI.color = new Color(1, 1, 1, 0.6f);
                GUI.Label(new Rect(x, y, w, 28), "Nothing pressing.", line);
                GUI.color = was;
                y += 34;
            }
            foreach (var goal in all)
            {
                string text = goal.Status ? goal.Text : Goals.Line(Session, goal);
                float h = line.CalcHeight(new GUIContent(text), w - 18);
                var old = GUI.color;
                GUI.color = goal.Status ? new Color(1, 1, 1, 0.65f) : Goals.Urgent(Session, goal) ? SubtitleYellow : Color.white;
                GUI.Label(new Rect(x, y, 14, 26), goal.Status ? "·" : "-", line);
                GUI.Label(new Rect(x + 18, y, w - 18, h + 4), text, line);
                GUI.color = old;
                y += h + 10;
            }

            // Who knows that the player is going.
            var told = Session.Leaving == null ? null : Session.Leaving.State.Told;
            if (told != null && told.Count > 0)
            {
                var names = new List<string>();
                foreach (var id in told) if (Session.Residents.Defs.ContainsKey(id)) names.Add(Session.Residents.Defs[id].Name);
                string text = "Told I'm going: " + JoinNames(names) + ".";
                GUI.Label(new Rect(x, y, w, faint.CalcHeight(new GUIContent(text), w) + 4), text, faint);
                y += faint.CalcHeight(new GUIContent(text), w) + 10;
            }

            // What has happened lately, newest first, as far as there is room.
            y += 8;
            Fill(new Rect(x, y, w, 1), new Color(1, 1, 1, 0.2f));
            y += 10;
            var journal = Session.Story.State.Journal;
            for (int i = journal.Count - 1; i >= 0 && y < box.yMax - 70; i--)
            {
                var e = journal[i];
                if (e.Kind == "text" || e.Kind == "thought") continue;
                string stamp = Session.Clock.Weekdays[(Math.Max(1, e.Day) - 1) % Session.Clock.Weekdays.Length] + " " + TimeUtil.FormatHm(e.Minute) + "  ";
                string text = stamp + e.Text;
                float h = faint.CalcHeight(new GUIContent(text), w);
                if (y + h > box.yMax - 44) break;
                GUI.Label(new Rect(x, y, w, h + 2), text, faint);
                y += h + 6;
            }
            GUI.Label(new Rect(x, box.yMax - 34, w, 26), "Esc   Back      Tab   Put it away", new GUIStyle(smallStyle) { fontSize = 16 });
        }

        string NotesPreview()
        {
            var open = Goals.Open(Session);
            if (open.Count > 0) return Goals.Line(Session, open[0]);
            var all = Goals.Now(Session);
            return all.Count > 0 ? all[0].Text : "Nothing pressing.";
        }

        // ---- The end ----

        float endingSince = -1f;
        int endingShown;
        float endingNextAt;

        /// <summary>True once every line of the ending is on the screen.</summary>
        public bool EndingFinished { get { return Session.Ending != null && endingSince >= 0f && endingShown >= Session.Ending.Lines.Count; } }

        void UpdateEnding(Keyboard keys)
        {
            if (endingSince < 0f)
            {
                endingSince = Time.unscaledTime;
                endingShown = 0;
                endingNextAt = Time.unscaledTime + 2.2f;
                if (Partner != null) EndConversation("goodbye");
                list = null;
                PhoneOpen = false;
                PhoneThread = null;
                WaitPlace = null;
                menuOpen = false;
                if (Typing) CloseInput();
            }
            Time.timeScale = 0f;
            Player.InputEnabled = false;
            if (GetComponent<Autoplay>() == null) Cursor.lockState = CursorLockMode.None;
            fade = 1f;
            var lines = Session.Ending.Lines;
            bool next = keys != null && (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame);
            if (endingShown < lines.Count)
            {
                if (Time.unscaledTime >= endingNextAt || next)
                {
                    endingShown++;
                    string shown = endingShown <= lines.Count && endingShown > 0 ? lines[endingShown - 1] : "";
                    endingNextAt = Time.unscaledTime + 2.4f + shown.Length * 0.035f;
                }
                return;
            }
            if (keys == null) return;
            if (next) NewGame();
            else if (keys.escapeKey.wasPressedThisFrame) Application.Quit();
        }

        void DrawEnding(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), Color.black);
            var end = Session.Ending;
            float since = Time.unscaledTime - endingSince;
            var title = new GUIStyle(bigStyle) { fontSize = 44, wordWrap = true };
            var body = new GUIStyle(smallStyle) { fontSize = 24, alignment = TextAnchor.UpperCenter, wordWrap = true };
            float width = Mathf.Min(1100f, W - 200f), x = (W - width) / 2f;

            // Lay out every line shown so far, then slide up so the newest stays on screen.
            var heights = new List<float>();
            float total = 0f;
            for (int i = 0; i < endingShown && i < end.Lines.Count; i++)
            {
                float h = body.CalcHeight(new GUIContent(end.Lines[i]), width) + 18f;
                heights.Add(h);
                total += h;
            }
            float top = 250f, room = H - top - 150f;
            float shift = Mathf.Max(0f, total - room);
            Outlined(new Rect(0, 110f - shift, W, 100f), end.Title, title, new Color(1, 1, 1, Mathf.Clamp01(since / 1.5f)));
            float y = top - shift;
            for (int i = 0; i < heights.Count; i++)
            {
                float alpha = i == heights.Count - 1 ? Mathf.Clamp01((Time.unscaledTime - (endingNextAt - 2.4f - end.Lines[i].Length * 0.035f)) / 1.2f) : 0.85f;
                if (y + heights[i] > 0f)
                {
                    var old = GUI.color;
                    GUI.color = new Color(0.9f, 0.9f, 0.86f, y < 60f ? alpha * Mathf.Clamp01(y / 60f) : alpha);
                    GUI.Label(new Rect(x, y, width, heights[i]), end.Lines[i], body);
                    GUI.color = old;
                }
                y += heights[i];
            }
            var foot = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 20 };
            string day = "Day " + end.Day + ", " + TimeUtil.FormatHm(end.Minute);
            Outlined(new Rect(0, H - 110f, W, 30f), day, foot, new Color(1, 1, 1, 0.4f));
            if (endingShown >= end.Lines.Count)
                Outlined(new Rect(0, H - 70f, W, 30f), "Enter   Start a new life        Esc   Quit", foot, new Color(1, 1, 1, 0.6f));
            else
                Outlined(new Rect(0, H - 70f, W, 30f), "Enter   Next", foot, new Color(1, 1, 1, 0.3f));
        }
    }
}
