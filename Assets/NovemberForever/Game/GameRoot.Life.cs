using System;
using System.Collections;
using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// Milestone 2, one life: what the player is told, the place menu (things to look at, people
    /// at home, clocking in, sleeping), the phone, and handing over money. All of the rules are
    /// in the simulation; this only shows them and passes on what the player picks.
    /// </summary>
    public sealed partial class GameRoot
    {
        bool HasLife { get { return Session != null && Session.Life != null; } }

        // ---- Where the player is, and what they are told ----

        const float PlaceRange = 6f, NoticeRange = 9f;
        int journalSeen;
        float placeCheckedAt = -1f;
        string here;

        /// <summary>The place the player is standing at, or null out on the street.</summary>
        public string Here()
        {
            if (Time.unscaledTime - placeCheckedAt < 0.2f) return here;
            placeCheckedAt = Time.unscaledTime;
            here = null;
            if (NearHome()) { here = HomeNow(); return here; }
            float best = PlaceRange;
            foreach (var place in Session.World.Places)
            {
                if (!HasAnchor(place.Id)) continue;
                float gap = Vector3.Distance(Player.transform.position, AnchorPosition(place.Id));
                // A place with a kitchen is its kitchen too.
                if (HasAnchor(place.Id + "_kitchen")) gap = Mathf.Min(gap, Vector3.Distance(Player.transform.position, AnchorPosition(place.Id + "_kitchen")));
                if (gap < best) { best = gap; here = place.Id; }
            }
            return here;
        }

        void StartLife(bool loaded)
        {
            journalSeen = loaded && HasLife ? Session.Story.State.JournalTotal : 0;
        }

        void UpdateLife()
        {
            if (!HasLife) return;
            if (!sleeping) { placeCheckedAt = -1f; Session.PlayerPlace = Here() ?? ""; }

            foreach (var entry in Session.Story.Unseen(journalSeen))
            {
                if (entry.Kind == "text") { Toast("Text. " + entry.Text); phoneBuzzUntil = Time.unscaledTime + 6f; }
                else Toast(entry.Text);
            }
            journalSeen = Session.Story.State.JournalTotal;

            // The first sight of someone gets one line in the character's head.
            if (Partner == null && !sleeping && !ListOpen && !PhoneOpen)
                foreach (var actor in Locals)
                {
                    if (!actor.Visible || Vector3.Distance(Player.transform.position, actor.transform.position) > NoticeRange) continue;
                    Think(Session.Story.InnerVoice(actor.Id));
                }
        }

        /// <summary>A line in the character's own head, shown where speech is shown.</summary>
        void Think(string line)
        {
            if (string.IsNullOrEmpty(line)) return;
            ShowSubtitle("(" + Session.Player.Name + ")", line, true);
        }

        // ---- A plain list to pick from ----

        sealed class ListItem
        {
            public string Label;
            public Action Do;
            public bool Dim;
            public bool Keep;   // The list stays open, rebuilt, after this is picked.
        }

        List<ListItem> list;
        string listTitle;
        int listIndex;
        public bool ListOpen { get { return list != null; } }

        public List<string> ListLabels()
        {
            var labels = new List<string>();
            if (list != null) foreach (var item in list) labels.Add(item.Label);
            return labels;
        }

        public void CloseList() { list = null; }

        public void PickList(int index)
        {
            if (list == null || index < 0 || index >= list.Count || list[index].Dim) return;
            var item = list[index];
            if (!item.Keep) list = null;
            if (item.Do != null) item.Do();
            if (item.Keep && list != null) { BuildPlaceMenu(); listIndex = Mathf.Clamp(index, 0, list.Count - 1); }
        }

        void UpdateList(Keyboard keys)
        {
            if (keys.escapeKey.wasPressedThisFrame) { CloseList(); return; }
            if (keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame) listIndex = (listIndex + 1) % list.Count;
            if (keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame) listIndex = (listIndex + list.Count - 1) % list.Count;
            if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.eKey.wasPressedThisFrame) PickList(listIndex);
        }

        // ---- The place menu ----

        /// <summary>Whether E has anything to offer at the place the player is standing.</summary>
        public bool HasPlaceMenu()
        {
            if (!HasLife) return false;
            string place = Here();
            if (place == null) return false;
            if (place == HomeNow()) return true;
            if (Session.Story.ThingsAt(place).Count > 0 && place != Session.Housing.LostHome) return true;
            if (HasCounter(place) || HasLeavingRows(place)) return true;
            var job = Session.Life.Job;
            return job != null && place == job.Place && (Session.Economy.OnShift || Session.Economy.CannotClockIn() == null);
        }

        public void OpenPlaceMenu()
        {
            list = new List<ListItem>();
            listIndex = 0;
            BuildPlaceMenu();
        }

        void BuildPlaceMenu()
        {
            string place = Here();
            var def = Session.World.Place(place ?? "");
            list.Clear();
            if (def == null) { list = null; return; }
            listTitle = char.ToUpper(def.Name[0]) + def.Name.Substring(1);
            bool home = place == HomeNow();
            var economy = Session.Economy;
            var story = Session.Story;

            // People who are in a place the player cannot walk around in, such as home.
            if (!def.Visible)
                foreach (var actor in Locals)
                {
                    if (Session.Residents.WhereIs(actor.Id).Place != place) continue;
                    var who = actor;
                    if (Session.Residents.IsAsleep(actor.Id, Session.Clock.AbsMinute))
                        list.Add(new ListItem { Label = actor.Def.Name + " is asleep", Dim = true });
                    else
                        list.Add(new ListItem { Label = "Talk to " + actor.Def.Name, Do = () => { Think(story.InnerVoice(who.Id)); BeginConversation(who); } });
                }

            var job = Session.Life.Job;
            if (job != null && place == job.Place)
            {
                int from, to;
                economy.ShiftOn(Session.Clock.Day, out from, out to);
                // At work E opens this menu even with people in reach, so they are offered here.
                if (def.Visible && AtWork())
                    foreach (var actor in Locals)
                    {
                        if (!actor.Visible || Vector3.Distance(Player.transform.position, actor.transform.position) > TalkRange) continue;
                        var who = actor;
                        list.Add(new ListItem { Label = "Talk to " + actor.Def.Name, Do = () => BeginConversation(who) });
                    }
                if (economy.OnShift)
                {
                    AddShiftRows(list, to);
                    list.Add(new ListItem { Label = Session.Clock.MinuteOfDay < to - job.Grace ? "Walk off shift early" : "Clock out", Do = () => { string p = economy.ClockOut(); Toast(p ?? "You clock out."); SaveNow(); } });
                }
                else if (economy.CannotClockIn() == null)
                    list.Add(new ListItem { Label = "Clock in", Do = () => { string p = economy.ClockIn(); Toast(p ?? "You clock in. " + TimeUtil.FormatHm(from) + " to " + TimeUtil.FormatHm(to) + "."); SaveNow(); } });
            }

            AddCounterRows(place);

            // Behind a changed lock, what is inside is out of reach.
            foreach (var thing in place == Session.Housing.LostHome ? new List<ThingDef>() : story.ThingsAt(place))
            {
                var t = thing;
                list.Add(new ListItem { Label = "Look at " + t.Name, Keep = true, Do = () => Think(story.Look(t.Id)) });
                // What can be done with it shows once it has been looked at.
                if (story.Flag("looked." + t.Id) == null) continue;
                foreach (var action in story.ActionsFor(t))
                {
                    var a = action;
                    bool short_ = story.Cost(a) > economy.Cents;
                    list.Add(new ListItem { Label = "    " + a.Label + (short_ ? "  (you do not have it)" : ""), Dim = short_, Keep = true, Do = () => { story.Act(t.Id, a.Id); SaveNow(); } });
                }
            }

            AddLeavingRows(list, place, def);

            // Where E opens this menu it cannot also sit the player down, so a seat in reach is a row here. Not on the clock.
            if (def.Visible && !AtWork())
            {
                if (Player.Seated) list.Add(new ListItem { Label = "Get up", Do = () => Player.StandUp() });
                else if (NearSeat() != null) list.Add(new ListItem { Label = "Sit down", Do = () => { SitDown(); } });
            }

            if (home) list.Add(new ListItem { Label = "Sleep until " + Session.Life.WakeTime, Do = () => StartCoroutine(SleepRoutine()) });
            if (home || def.Wait) list.Add(new ListItem { Label = "Wait here a while", Do = () => OpenWait(def) });
            list.Add(new ListItem { Label = "Never mind", Do = () => { } });
        }

        /// <summary>A time skip behind a fade: waiting or working. Whatever stopped it is told as it comes back.</summary>
        IEnumerator SkipRoutine(Func<WaitResult> skip)
        {
            sleeping = true;
            fadeText = "";
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime * 2f) { fade = t; yield return null; }
            fade = 1f;
            var result = skip();
            ResettleFillers();
            foreach (var actor in Locals) actor.Warp();
            SaveNow();
            if (Session.Ending != null) { sleeping = false; yield break; }   // The ending takes the screen from here.
            PutPlayerAtSimPlace();
            fadeText = TimeUtil.FormatHm(Session.Clock.MinuteOfDay);
            yield return new WaitForSecondsRealtime(1.2f);
            for (float t = 1f; t > 0f; t -= Time.unscaledDeltaTime * 2f) { fade = t; yield return null; }
            fade = 0f;
            sleeping = false;
            Toast(DescribeWait(result));
        }

        /// <summary>Work with no fade. Used by the scripted play-through.</summary>
        public WaitResult WorkNow()
        {
            int from, to;
            Session.Economy.ShiftOn(Session.Clock.Day, out from, out to);
            var result = Session.Work(to);
            ResettleFillers();
            foreach (var actor in Locals) actor.Warp();
            SaveNow();
            return result;
        }

        // ---- Handing over money ----

        DueDef payDue;
        long payCents;
        const long PayStep = 500;

        /// <summary>Something the player owes to the person they are talking to, and has anything toward.</summary>
        public DueDef OwedToPartner()
        {
            if (!HasLife || Partner == null || Session.Economy.Cents <= 0) return null;
            foreach (var due in Session.Life.Owed)
                if (due.To == Partner.Id && Session.Economy.Remaining(due.Id) > 0) return due;
            return null;
        }

        void OpenPay(DueDef due)
        {
            payDue = due;
            payCents = Math.Min(Session.Economy.Remaining(due.Id), Session.Economy.Cents);
        }

        void UpdatePay(Keyboard keys)
        {
            long most = Math.Min(Session.Economy.Remaining(payDue.Id), Session.Economy.Cents);
            if (Partner == null || most <= 0 || keys.escapeKey.wasPressedThisFrame) { payDue = null; return; }
            if (keys.rightArrowKey.wasPressedThisFrame || keys.dKey.wasPressedThisFrame) payCents += PayStep;
            if (keys.leftArrowKey.wasPressedThisFrame || keys.aKey.wasPressedThisFrame) payCents -= PayStep;
            payCents = Math.Max(Math.Min(PayStep, most), Math.Min(most, payCents));
            if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame) GiveMoney(payDue.Id, payCents);
        }

        /// <summary>Hand money to the person in the conversation, and say so.</summary>
        public void GiveMoney(string dueId, long cents)
        {
            payDue = null;
            if (Partner == null) return;
            string problem = Session.Economy.Pay(dueId, cents, true);
            if (problem != null) { Toast(problem); return; }
            Toast("You hand " + Partner.Def.Name + " " + Money.Format(cents) + ".");
            SaveNow();
            SayLine("Here. " + Money.Format(cents) + ".", false);
        }

        // ---- The phone ----

        public bool PhoneOpen { get; private set; }
        public bool PhoneSending { get; private set; }
        /// <summary>The thread on screen, or null for the list of threads.</summary>
        public string PhoneThread { get; private set; }
        int phoneIndex;
        float phoneBuzzUntil;

        sealed class PhoneRow { public string With; public DueDef Bill; }

        List<PhoneRow> PhoneRows()
        {
            var rows = new List<PhoneRow>();
            foreach (var thread in Session.Phone.State.Threads) rows.Add(new PhoneRow { With = thread.With });
            foreach (var contact in Session.Life.Contacts)
                if (Session.Phone.Thread(contact) == null && Session.Phone.CanText(contact)) rows.Add(new PhoneRow { With = contact });
            foreach (var due in Session.Life.Owed)
                if (string.IsNullOrEmpty(due.To) && !due.InPerson && Session.Economy.Remaining(due.Id) > 0 && due.Day <= Session.Clock.Day + 7) rows.Add(new PhoneRow { Bill = due });
            rows.Add(new PhoneRow { With = NotesThread });
            return rows;
        }

        public void OpenPhone()
        {
            if (!HasLife || Partner != null || Waiting || sleeping) return;
            PhoneOpen = true;
            PhoneThread = null;
            phoneIndex = 0;
        }

        public void ClosePhone() { PhoneOpen = false; PhoneThread = null; if (Typing) CloseInput(); }

        public void OpenThread(string with)
        {
            PhoneThread = with;
            if (with != NotesThread) Session.Phone.MarkRead(with);
        }

        void UpdatePhone(Keyboard keys)
        {
            if (Typing) return;   // The text box has the keys.
            if (keys.tabKey.wasPressedThisFrame) { ClosePhone(); return; }
            if (PhoneThread == null)
            {
                var rows = PhoneRows();
                if (keys.escapeKey.wasPressedThisFrame) { ClosePhone(); return; }
                if (rows.Count == 0) return;
                if (keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame) phoneIndex = (phoneIndex + 1) % rows.Count;
                if (keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame) phoneIndex = (phoneIndex + rows.Count - 1) % rows.Count;
                phoneIndex = Mathf.Clamp(phoneIndex, 0, rows.Count - 1);
                if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.eKey.wasPressedThisFrame)
                {
                    var row = rows[phoneIndex];
                    if (row.Bill != null)
                    {
                        string problem = Session.Economy.Pay(row.Bill.Id, Session.Economy.Remaining(row.Bill.Id), false);
                        Toast(problem ?? "Paid " + row.Bill.Label + ".");
                        SaveNow();
                    }
                    else OpenThread(row.With);
                }
                return;
            }

            if (keys.escapeKey.wasPressedThisFrame) { PhoneThread = null; return; }
            if (PhoneThread == NotesThread) return;
            Session.Phone.MarkRead(PhoneThread);
            if (PhoneSending) return;
            var thread = Session.Phone.Thread(PhoneThread);
            if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame) { OpenInput(); return; }
            if (thread == null) return;
            int pick = keys.digit1Key.wasPressedThisFrame || keys.numpad1Key.wasPressedThisFrame ? 0
                     : keys.digit2Key.wasPressedThisFrame || keys.numpad2Key.wasPressedThisFrame ? 1
                     : keys.digit3Key.wasPressedThisFrame || keys.numpad3Key.wasPressedThisFrame ? 2 : -1;
            if (pick >= 0 && pick < thread.Suggestions.Count) SendTextNow(PhoneThread, thread.Suggestions[pick]);
        }

        /// <summary>Send a text. The answer is written now and turns up when they would have seen it.</summary>
        public async void SendTextNow(string with, string text)
        {
            if (PhoneSending || !Session.Phone.CanText(with)) return;
            PhoneSending = true;
            try
            {
                var reply = await Session.SendText(with, text);
                if (reply != null && reply.Failed) Toast("(Sent. No answer is coming: " + reply.FailReason + ")");
            }
            catch (Exception e) { Debug.LogException(e); }
            PhoneSending = false;
            SaveNow();
        }

        // ---- Drawing ----

        void DrawMoney(float W, ref float y)
        {
            if (!HasLife) return;
            var economy = Session.Economy;
            var small = new GUIStyle(clockStyle) { fontSize = 18, fontStyle = FontStyle.Normal };
            Outlined(new Rect(W - 520, y, 496, 34), Money.Format(economy.Cents), clockStyle, new Color(0.93f, 0.93f, 0.9f));
            y += 34;

            int from, to;
            if (economy.OnShift && economy.ShiftOn(Session.Clock.Day, out from, out to))
            { Outlined(new Rect(W - 720, y, 696, 28), "On the clock until " + TimeUtil.FormatHm(to), small, SubtitleYellow); y += 26; DrawRail(W, ref y, small); }
            else if (economy.ShiftOn(Session.Clock.Day, out from, out to) && economy.Shift(Session.Clock.Day) == null && Session.Clock.MinuteOfDay < to)
            { Outlined(new Rect(W - 720, y, 696, 28), "Shift " + TimeUtil.FormatHm(from) + " to " + TimeUtil.FormatHm(to), small, Session.Clock.MinuteOfDay > from ? new Color(1f, 0.55f, 0.4f) : new Color(1, 1, 1, 0.75f)); y += 26; }

            // The next thing somebody is waiting for.
            DueDef next = null;
            double nextAt = double.MaxValue;
            foreach (var due in Session.Life.Owed)
            {
                if (economy.Remaining(due.Id) <= 0 || economy.Due(due.Id).Status != "open") continue;
                double at = economy.DueAbs(due);
                if (at < nextAt) { nextAt = at; next = due; }
            }
            if (next != null && GameClock.DayOf(nextAt) <= Session.Clock.Day + 4)
            {
                int day = GameClock.DayOf(nextAt);
                string when = day == Session.Clock.Day ? "today" : day == Session.Clock.Day + 1 ? "tomorrow" : Session.Clock.Weekdays[(day - 1) % Session.Clock.Weekdays.Length];
                string label = char.ToUpper(next.Label[0]) + next.Label.Substring(1);
                Outlined(new Rect(W - 820, y, 796, 28), label + ", " + Money.Format(economy.Remaining(next.Id)) + ", " + when + " " + TimeUtil.FormatHm(GameClock.MinuteOf(nextAt)), small, new Color(1, 1, 1, 0.75f));
                y += 26;
            }
            DrawHands(W, ref y);
        }

        /// <summary>What E, Tab or G would do right now, beyond talking and waiting.</summary>
        string LifeHint(LocalActor near)
        {
            if (!HasLife) return null;
            if ((near == null || AtWork()) && HasPlaceMenu())
            {
                string place = Here();
                if (place == HomeNow()) return "E   Home";
                var job = Session.Life.Job;
                if (job != null && place == job.Place) return Session.Economy.OnShift ? "E   The kitchen" : "E   Clock in";
                if (HasCounter(place)) return "E   The counter";
                // Somewhere a way out of town starts, or a lost home: name it, so it does not read as one more shop.
                var def = Session.World.Place(place ?? "");
                if (def != null && Session.Story.ThingsAt(place).Count == 0 && HasLeavingRows(place)) return "E   " + Capital(def.Name);
                return "E   Look around";
            }
            return null;
        }

        void DrawLife(float W, float H)
        {
            if (!HasLife) return;
            var center = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter };

            // The phone, bottom right. It is always there; the number is what has not been read.
            if (!PhoneOpen)
            {
                int unread = Session.Phone.UnreadTotal();
                bool buzz = Time.unscaledTime < phoneBuzzUntil && (int)(Time.unscaledTime * 6f) % 2 == 0;
                var body = new Rect(W - 86 + (buzz ? 3 : 0), H - 128, 40, 68);
                Fill(body, new Color(0.08f, 0.08f, 0.09f, 0.92f));
                Fill(new Rect(body.x + 4, body.y + 6, 32, 30), unread > 0 ? new Color(0.62f, 0.78f, 0.66f, 0.95f) : new Color(0.25f, 0.3f, 0.28f, 0.9f));
                for (int i = 0; i < 6; i++) Fill(new Rect(body.x + 6 + (i % 3) * 10, body.y + 42 + (i / 3) * 10, 8, 7), new Color(0.3f, 0.3f, 0.32f, 0.9f));
                if (unread > 0) Outlined(new Rect(body.x - 30, body.y - 30, 100, 28), unread.ToString(), new GUIStyle(center) { fontSize = 24, fontStyle = FontStyle.Bold }, SubtitleYellow);
                Outlined(new Rect(body.x - 30, body.yMax + 2, 100, 24), "Tab", new GUIStyle(center) { fontSize = 16 }, new Color(1, 1, 1, 0.5f));
            }
            else DrawPhone(W, H);

            if (ListOpen)
            {
                float rowH = 38f, width = 760f;
                // A long row (a way out with its fare and the next departure) widens the box rather than wrapping out of its row.
                var rowStyle = new GUIStyle(smallStyle) { fontSize = 23, wordWrap = false };
                foreach (var item in list) width = Mathf.Max(width, rowStyle.CalcSize(new GUIContent(item.Label)).x + 60f);
                width = Mathf.Min(width, W - 120f);
                float height = 70f + list.Count * rowH + 46f;
                var box = new Rect(60, Mathf.Max(120f, H - 200f - height), width, height);
                Fill(box, new Color(0, 0, 0, 0.78f));
                Fill(new Rect(box.x, box.y, 4, box.height), SubtitleYellow);
                GUI.Label(new Rect(box.x + 24, box.y + 14, width - 48, 40), listTitle, new GUIStyle(smallStyle) { fontSize = 28, fontStyle = FontStyle.Bold });
                for (int i = 0; i < list.Count; i++)
                {
                    var row = new Rect(box.x + 12, box.y + 64 + i * rowH, width - 24, rowH);
                    if (i == listIndex) Fill(row, new Color(1, 1, 1, 0.12f));
                    var old = GUI.color;
                    GUI.color = list[i].Dim ? new Color(1, 1, 1, 0.4f) : (i == listIndex ? SubtitleYellow : Color.white);
                    GUI.Label(new Rect(row.x + 14, row.y + 4, row.width - 20, rowH), list[i].Label, rowStyle);
                    GUI.color = old;
                }
                GUI.Label(new Rect(box.x + 24, box.yMax - 40, width - 48, 30), "Up Down   Choose        Enter   Do it        Esc   Close", new GUIStyle(smallStyle) { fontSize = 17 });
            }

            if (payDue != null)
            {
                var mid = new GUIStyle(center) { fontSize = 30 };
                long left = Session.Economy.Remaining(payDue.Id);
                Outlined(new Rect(0, H - 420f, W, 44f), "Give " + Partner.Def.Name + " " + Money.Format(payCents) + (payCents < left ? " of the " + Money.Format(left) : ""), mid, new Color(0.96f, 0.84f, 0.25f));
                Outlined(new Rect(0, H - 372f, W, 34f), "Left Right   Less or more        Enter   Hand it over        Esc   Keep it", center, new Color(1, 1, 1, 0.8f));
            }
        }

        void DrawPhone(float W, float H)
        {
            var box = new Rect(W - 600, H - 800, 560, 730);
            Fill(new Rect(box.x - 6, box.y - 6, box.width + 12, box.height + 12), new Color(0.05f, 0.05f, 0.06f, 0.96f));
            Fill(box, new Color(0.13f, 0.16f, 0.15f, 0.97f));
            var head = new GUIStyle(smallStyle) { fontSize = 24, fontStyle = FontStyle.Bold };
            var line = new GUIStyle(smallStyle) { fontSize = 20, wordWrap = true };
            var faint = new GUIStyle(smallStyle) { fontSize = 16 };
            float x = box.x + 20, w = box.width - 40, y = box.y + 14;

            if (PhoneThread == null)
            {
                GUI.Label(new Rect(x, y, w, 34), "Messages", head);
                GUI.Label(new Rect(x, y, w, 34), Session.Clock.Weekday + " " + TimeUtil.FormatHm(Session.Clock.MinuteOfDay), new GUIStyle(faint) { alignment = TextAnchor.UpperRight });
                y += 46;
                var rows = PhoneRows();
                for (int i = 0; i < rows.Count; i++)
                {
                    var row = new Rect(box.x + 8, y, box.width - 16, 62);
                    if (i == phoneIndex) Fill(row, new Color(1, 1, 1, 0.1f));
                    if (rows[i].Bill != null)
                    {
                        GUI.Label(new Rect(x, y + 6, w, 28), "Pay " + rows[i].Bill.Label + ", " + Money.Format(Session.Economy.Remaining(rows[i].Bill.Id)), new GUIStyle(line) { fontStyle = FontStyle.Bold });
                        GUI.Label(new Rect(x, y + 32, w, 26), "You have " + Money.Format(Session.Economy.Cents), faint);
                    }
                    else if (rows[i].With == NotesThread)
                    {
                        GUI.Label(new Rect(x, y + 6, w, 28), "Notes", new GUIStyle(line) { fontStyle = FontStyle.Bold });
                        GUI.Label(new Rect(x, y + 32, w, 26), NotesPreview(), new GUIStyle(faint) { wordWrap = false, clipping = TextClipping.Clip });
                    }
                    else
                    {
                        int unread = Session.Phone.Unread(rows[i].With);
                        var thread = Session.Phone.Thread(rows[i].With);
                        var old = GUI.color;
                        if (unread > 0) GUI.color = SubtitleYellow;
                        GUI.Label(new Rect(x, y + 6, w, 28), Session.Phone.NameOf(rows[i].With) + (unread > 0 ? "   (" + unread + ")" : ""), new GUIStyle(line) { fontStyle = FontStyle.Bold });
                        GUI.color = old;
                        string last = thread == null || thread.Messages.Count == 0 ? "" : (thread.Messages[thread.Messages.Count - 1].FromPlayer ? "You: " : "") + thread.Messages[thread.Messages.Count - 1].Text;
                        if (last.Length > 52) last = last.Substring(0, 50) + "...";
                        GUI.Label(new Rect(x, y + 32, w, 26), last, new GUIStyle(faint) { wordWrap = false, clipping = TextClipping.Clip });
                    }
                    y += 64;
                }
                GUI.Label(new Rect(x, box.yMax - 34, w, 26), "Up Down   Choose      Enter   Open      Tab   Put it away", faint);
                return;
            }

            if (PhoneThread == NotesThread) { DrawNotes(box); return; }
            GUI.Label(new Rect(x, y, w, 34), Session.Phone.NameOf(PhoneThread), head);
            y = box.yMax - 44;
            var t = Session.Phone.Thread(PhoneThread);
            GUI.Label(new Rect(x, y + 10, w, 26), PhoneSending ? "Sending..." : "Enter   Write      Esc   Back      Tab   Put it away", faint);

            // Suggested answers, then the messages above them, newest at the bottom.
            if (t != null && !PhoneSending && !Typing)
                for (int i = t.Suggestions.Count - 1; i >= 0; i--)
                {
                    y -= 32;
                    GUI.Label(new Rect(x, y, w, 30), (i + 1) + "   " + t.Suggestions[i], new GUIStyle(line) { fontSize = 19 });
                }
            y -= 10;
            Fill(new Rect(x, y, w, 1), new Color(1, 1, 1, 0.2f));
            y -= 8;
            if (t == null) return;
            for (int i = t.Messages.Count - 1; i >= 0 && y > box.y + 70; i--)
            {
                var m = t.Messages[i];
                float bubbleW = w * 0.78f;
                float textH = line.CalcHeight(new GUIContent(m.Text), bubbleW - 20);
                string stamp = !string.IsNullOrEmpty(m.When) ? m.When : Session.Clock.Weekdays[(Math.Max(1, m.Day) - 1) % Session.Clock.Weekdays.Length] + " " + TimeUtil.FormatHm(m.Minute);
                if (m.FromPlayer && i == t.Messages.Count - 1) stamp += m.Read ? "   Read" : "   Sent";
                y -= textH + 34;
                if (y < box.y + 56) break;
                float bx = m.FromPlayer ? x + w - bubbleW : x;
                Fill(new Rect(bx, y, bubbleW, textH + 12), m.FromPlayer ? new Color(0.24f, 0.33f, 0.3f, 0.95f) : new Color(0.22f, 0.22f, 0.24f, 0.95f));
                GUI.Label(new Rect(bx + 10, y + 5, bubbleW - 20, textH + 4), m.Text, line);
                GUI.Label(new Rect(bx + 4, y + textH + 12, bubbleW - 8, 20), stamp, new GUIStyle(faint) { fontSize = 14, alignment = m.FromPlayer ? TextAnchor.UpperRight : TextAnchor.UpperLeft });
            }
        }
    }
}
