using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// The interface for milestone 1: yellow subtitle bar as "Name: line", a plain text box,
    /// the portrait slot, the clock, and short notes. Drawn with immediate-mode GUI.
    /// </summary>
    public sealed partial class GameRoot
    {
        static readonly Color SubtitleYellow = new Color(0.96f, 0.84f, 0.12f);

        public Reply LastReply { get; private set; }

        string subtitleSpeaker, subtitleLine;
        bool subtitleFromPlayer;
        float subtitleUntil;

        string portraitShown, portraitPrevious, portraitLocal;
        float portraitChangedAt, portraitHold;
        readonly Portraits portraits = new Portraits();

        readonly List<KeyValuePair<float, string>> toasts = new List<KeyValuePair<float, string>>();
        float fade;
        string fadeText = "";

        GUIStyle subtitleStyle, smallStyle, inputStyle, clockStyle, bigStyle;
        Texture2D white;

        void Toast(string text)
        {
            toasts.Add(new KeyValuePair<float, string>(Time.unscaledTime + Mathf.Max(7f, 4f + text.Length * 0.07f), text));
            if (toasts.Count > 6) toasts.RemoveAt(0);
        }

        void ShowSubtitle(string speaker, string line, bool fromPlayer)
        {
            subtitleSpeaker = speaker;
            subtitleLine = line;
            subtitleFromPlayer = fromPlayer;
            subtitleUntil = Time.unscaledTime + Mathf.Max(4.5f, line.Length * 0.085f);
        }

        void ClearSubtitle() { subtitleLine = null; }

        void EnsureStyles()
        {
            if (subtitleStyle != null) return;
            white = Texture2D.whiteTexture;
            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerCenter, wordWrap = true, richText = false };
            smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.UpperLeft, wordWrap = true, richText = false };
            clockStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight, richText = false };
            bigStyle = new GUIStyle(GUI.skin.label) { fontSize = 54, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, richText = false };
            inputStyle = new GUIStyle(GUI.skin.textField) { fontSize = 28, alignment = TextAnchor.MiddleLeft, richText = false };
            inputStyle.padding = new RectOffset(14, 14, 8, 8);
            var clear = new Texture2D(1, 1);
            clear.SetPixel(0, 0, new Color(0, 0, 0, 0)); clear.Apply();
            inputStyle.normal.background = inputStyle.focused.background = inputStyle.hover.background = clear;
            inputStyle.normal.textColor = inputStyle.focused.textColor = inputStyle.hover.textColor = Color.white;
        }

        void Fill(Rect r, Color c)
        {
            var old = GUI.color; GUI.color = c; GUI.DrawTexture(r, white); GUI.color = old;
        }

        void Outlined(Rect r, string text, GUIStyle style, Color color)
        {
            var old = GUI.color;
            GUI.color = new Color(0, 0, 0, color.a);
            for (int dx = -2; dx <= 2; dx += 2)
                for (int dy = -2; dy <= 2; dy += 2)
                    if (dx != 0 || dy != 0) GUI.Label(new Rect(r.x + dx, r.y + dy, r.width, r.height), text, style);
            GUI.color = color;
            GUI.Label(r, text, style);
            GUI.color = old;
        }

        void OnGUI()
        {
            EnsureStyles();
            // Lay everything out on a 1080-high canvas, whatever the window size.
            float s = Screen.height / 1080f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
            float W = Screen.width / s, H = 1080f;

            if (startError != null)
            {
                Outlined(new Rect(100, 300, W - 200, 400), startError, subtitleStyle, Color.white);
                return;
            }
            if (!Ready) { Outlined(new Rect(0, 0, W, H), "November", bigStyle, Color.white); return; }
            if (Session.Ending != null && !sleeping && endingSince >= 0f) { DrawEnding(W, H); return; }

            // Typing: handle keys before the text field swallows them.
            if (Typing)
            {
                var e = Event.current;
                if (e.type == EventType.KeyDown)
                {
                    bool enter = e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter || e.character == '\n' || e.character == '\r';
                    if (enter)
                    {
                        e.Use();
                        if (Time.frameCount > typingOpenedFrame + 1 && Typed.Trim().Length > 0) SubmitInput();
                    }
                    else if (e.keyCode == KeyCode.Escape) { e.Use(); CloseInput(); }
                }
            }

            DrawClock(W);
            DrawToasts();
            DrawNames();

            float bottom = H - 70f;
            float textWidth = Mathf.Min(1200f, W - 520f);
            float textX = (W - textWidth) / 2f;

            // Text box.
            if (Typing)
            {
                var box = new Rect(textX, bottom - 64f, textWidth, 60f);
                Fill(box, new Color(0, 0, 0, 0.72f));
                Fill(new Rect(box.x, box.yMax - 3, box.width, 3), SubtitleYellow);
                GUI.SetNextControlName("say");
                Typed = GUI.TextField(box, Typed, ConversationEngine.MaxPlayerChars, inputStyle);
                GUI.FocusControl("say");
                Outlined(new Rect(box.x, box.yMax + 6, box.width, 30), "Enter to say it.  Esc to put it away.", smallStyle, new Color(1, 1, 1, 0.7f));
                bottom -= 80f;
            }

            // Things you could say, for when nothing comes to mind. Typing is always there too.
            bool offering = Partner != null && !Typing && !Waiting && LastReply != null && LastReply.Replies.Count > 0;
            if (offering)
            {
                var pick = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 23 };
                float y = H - 58f - LastReply.Replies.Count * 34f;
                for (int i = 0; i < LastReply.Replies.Count; i++)
                    Outlined(new Rect(textX - 100f, y + i * 34f, textWidth + 200f, 34f), (i + 1) + "   " + LastReply.Replies[i], pick, new Color(0.93f, 0.93f, 0.9f, 0.92f));
                bottom = y - 14f;
            }

            // Subtitle bar.
            string subtitle = null;
            Color subtitleColor = SubtitleYellow;
            if (Waiting && Partner != null && (subtitleLine == null || !subtitleFromPlayer || Time.unscaledTime > subtitleUntil - 2.5f))
            {
                int dots = 1 + (int)(Time.unscaledTime * 2.5f) % 3;
                subtitle = Partner.Def.Name + ": " + new string('.', dots);
                subtitleColor = new Color(SubtitleYellow.r, SubtitleYellow.g, SubtitleYellow.b, 0.75f);
            }
            else if (subtitleLine != null && (Time.unscaledTime < subtitleUntil || Partner != null && !subtitleFromPlayer))
            {
                subtitle = subtitleSpeaker + ": " + subtitleLine;
                if (subtitleFromPlayer) subtitleColor = new Color(0.93f, 0.93f, 0.9f);
            }
            // The E line sits above a subtitle rather than across it (a thought at a door runs to two lines).
            float hintY = H - 170f;
            if (subtitle != null) hintY = Mathf.Min(hintY, bottom - subtitleStyle.CalcHeight(new GUIContent(subtitle), textWidth) - 44f);
            if (subtitle != null && !Typing)
                Outlined(new Rect(textX, bottom - 300f, textWidth, 300f), subtitle, subtitleStyle, subtitleColor);
            else if (subtitle != null)
                Outlined(new Rect(textX, bottom - 300f, textWidth, 300f), subtitle, subtitleStyle, new Color(subtitleColor.r, subtitleColor.g, subtitleColor.b, 0.55f));

            DrawPortrait(textX - 230f, H - 290f);

            // What E would do.
            if (WaitPlace != null && !sleeping && !menuOpen)
            {
                bool tomorrow = GameClock.DayOf(WaitTarget) > Session.Clock.Day;
                var mid = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 30 };
                Outlined(new Rect(0, H - 220f, W, 44f), "Wait at " + WaitPlace.Name + " until " + TimeUtil.FormatHm(GameClock.MinuteOf(WaitTarget)) + (tomorrow ? " tomorrow" : ""), mid, new Color(0.96f, 0.84f, 0.25f));
                Outlined(new Rect(0, H - 170f, W, 34f), "Left Right   15 minutes        Up Down   An hour        Enter   Wait        Esc   Never mind", new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter }, new Color(1, 1, 1, 0.8f));
                Outlined(new Rect(0, H - 134f, W, 30f), "You stop waiting if someone turns up or it is nearly time to meet somebody.", new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter }, new Color(1, 1, 1, 0.55f));
            }
            else if (Partner == null && !Waiting && !sleeping && !menuOpen && !Observing)
            {
                string hint = null;
                var near = NearestLocal();
                string life = ListOpen || PhoneOpen ? "" : LifeHint(near);
                if (life != null) hint = life.Length == 0 ? null : life;
                else if (Greeter != null && !Typing) hint = "Enter   Answer " + Greeter.Def.Name + (near == Greeter ? "        E   Go over and talk" : "");
                else if (near != null) hint = "E   Talk to " + near.Def.Name;
                else if (NearHome()) hint = "E   Go up to your room and sleep";
                else if (Player.Seated) hint = (NearWaitSpot() != null ? "E   Wait here a while" : "E   Get up") + "        W A S D   Get up";
                else if (NearSeat() != null) hint = "E   Sit down";
                else if (NearWaitSpot() != null) hint = "E   Wait here a while";
                if (hint != null) Outlined(new Rect(0, hintY, W, 40f), hint, new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 24 }, Color.white);
                string work = ListOpen || PhoneOpen ? null : WorkHint();
                if (work != null) Outlined(new Rect(0, hintY - 42f, W, 40f), work, new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 24 }, SubtitleYellow);
            }
            else if (Partner != null && !Typing && !Waiting)
            {
                string give = OwedToPartner() != null && payDue == null ? "        G   Give money" : "";
                if (CanAsk() && !ListOpen) give += "        Q   Ask";
                Outlined(new Rect(0, H - 46f, W, 34f), (offering ? "1 2 3   Say one of these        Enter   Say something else        Esc   Leave it there" : "Enter   Say something        Esc   Leave it there") + give, new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter }, new Color(1, 1, 1, 0.6f));
            }

            DrawOnboarding(W, H);
            DrawGoalLine(W);
            DrawMinimap(W, H);
            DrawLife(W, H);
            DrawMap(W, H);

            if (fade > 0f)
            {
                Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, fade));
                if (fade > 0.95f) Outlined(new Rect(0, 0, W, H), fadeText, bigStyle, Color.white);
            }

            if (Observing && !MapOpen && !menuOpen) DrawObserver(W, H);
            if (ThoughtsOpen && !menuOpen) DrawThoughts(W, H);
            if (DebugOpen) DrawDebug(W, H);
            if (menuOpen) DrawMenu(W, H);
        }

        void DrawClock(float W)
        {
            var clock = Session.Clock;
            Outlined(new Rect(W - 520, 24, 496, 36), clock.Weekday + "  " + TimeUtil.FormatHm(clock.MinuteOfDay), clockStyle, Color.white);
            Outlined(new Rect(W - 520, 58, 496, 30), "Day " + clock.Day + " of November", new GUIStyle(clockStyle) { fontSize = 18, fontStyle = FontStyle.Normal }, new Color(1, 1, 1, 0.75f));

            float y = 92;
            DrawMoney(W, ref y);
            foreach (var kv in Session.Residents.States)
                foreach (var plan in kv.Value.Plans)
                {
                    if (plan.Status != "pending") continue;
                    string when = plan.Day == clock.Day ? "today" : (plan.Day == clock.Day + 1 ? "tomorrow" : "day " + plan.Day);
                    string text = Session.Residents.Defs[kv.Key].Name + ", " + Session.Residents.PlaceName(plan.Place) + ", " + when + " " + TimeUtil.FormatHm(plan.Minute);
                    Outlined(new Rect(W - 720, y, 696, 28), text, new GUIStyle(clockStyle) { fontSize = 18, fontStyle = FontStyle.Normal }, SubtitleYellow);
                    y += 26;
                }
            clockBottom = y;
        }

        /// <summary>Where the clock, money and plans in the top right end, so nothing is drawn over them.</summary>
        float clockBottom = 92f;

        void DrawToasts()
        {
            toasts.RemoveAll(t => t.Key < Time.unscaledTime);
            float y = 24;
            foreach (var t in toasts)
            {
                float alpha = Mathf.Clamp01(t.Key - Time.unscaledTime);
                Outlined(new Rect(24, y, 760, 60), t.Value, smallStyle, new Color(1, 1, 1, 0.85f * alpha));
                y += smallStyle.CalcHeight(new GUIContent(t.Value), 760) + 4;
            }
        }

        void DrawNames()
        {
            if (cam == null) return;
            float s = Screen.height / 1080f;
            var style = new GUIStyle(smallStyle) { alignment = TextAnchor.LowerCenter, fontSize = 18 };
            var moodStyle = new GUIStyle(style) { fontSize = 14, alignment = TextAnchor.UpperCenter };
            // Watching the town, names carry further and say how each person seems.
            float far = Observing ? 70f : 22f;
            foreach (var actor in Locals)
            {
                if (!actor.Visible) continue;
                bool followed = Observing && actor.Id == ObservedId;
                Vector3 screen;
                Color ink;
                if (!DrawName(actor.transform.position, actor.Def.Name, far, followed, style, out screen, out ink)) continue;
                if (Observing && screen.z < 35f)
                {
                    string mood;
                    var state = Session.Residents.States[actor.Id];
                    if (!Session.Town.Settings.MoodWords.TryGetValue(state.Mood, out mood)) mood = state.Mood;
                    Outlined(new Rect(screen.x / s - 150, (Screen.height - screen.y) / s, 300, 22), mood, moodStyle, new Color(ink.r, ink.g, ink.b, ink.a * 0.75f));
                }
            }
            // The rest of the town: only the ones the player knows. Everyone else is a face.
            foreach (var body in FillerBodies)
            {
                if (body == null || !Session.Fillers.KnowsPlayer(body.Index)) continue;
                Vector3 screen;
                Color ink;
                DrawName(body.transform.position, body.Def.Name, far, false, style, out screen, out ink);
            }
        }

        /// <summary>One name over one head. False when they are behind the camera or too far off to read.</summary>
        bool DrawName(Vector3 feet, string text, float far, bool followed, GUIStyle style, out Vector3 screen, out Color ink)
        {
            float s = Screen.height / 1080f;
            ink = Color.clear;
            screen = cam.WorldToScreenPoint(feet + Vector3.up * 2.05f);
            if (screen.z < 0.5f || screen.z > far) return false;
            float alpha = Mathf.Clamp01((far - screen.z) / 6f);
            ink = followed ? SubtitleYellow : new Color(1, 1, 1, 0.8f * alpha);
            Outlined(new Rect(screen.x / s - 150, (Screen.height - screen.y) / s - 40, 300, 40), text, style, ink);
            return true;
        }

        void DrawPortrait(float x, float y)
        {
            LocalActor who = Partner;
            if (who != null) portraitLocal = who.Id;
            else if (Time.unscaledTime > portraitHold) { portraitLocal = null; portraitShown = null; return; }
            if (portraitLocal == null) return;

            var state = Session.Residents.States[portraitLocal];
            var def = Session.Residents.Defs[portraitLocal];
            if (portraitShown != state.Mood)
            {
                portraitPrevious = portraitShown;
                portraitShown = state.Mood;
                portraitChangedAt = Time.unscaledTime;
            }

            var frame = new Rect(x - 40, y - 40, 240, 240);
            Fill(new Rect(frame.x - 4, frame.y - 4, frame.width + 8, frame.height + 8), new Color(0, 0, 0, 0.8f));
            float blend = Mathf.Clamp01((Time.unscaledTime - portraitChangedAt) / 0.35f);
            var old = GUI.color;
            if (portraitPrevious != null && blend < 1f)
                GUI.DrawTexture(frame, portraits.Get(def, portraitPrevious));
            GUI.color = new Color(1, 1, 1, portraitPrevious == null ? 1f : blend);
            GUI.DrawTexture(frame, portraits.Get(def, portraitShown));
            GUI.color = old;

            string posture = state.Posture == "none" ? "" : "   " + state.Posture.Replace('_', ' ');
            Outlined(new Rect(frame.x - 40, frame.yMax + 8, frame.width + 80, 28), state.Mood + posture, new GUIStyle(smallStyle) { alignment = TextAnchor.UpperCenter, fontSize = 17 }, new Color(1, 1, 1, 0.7f));
        }

        void DrawMenu(float W, float H)
        {
            Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.6f));
            var button = new GUIStyle(GUI.skin.button) { fontSize = 26 };
            float x = W / 2 - 180, y = 250;
            Outlined(new Rect(0, y - 110, W, 70), "November Forever", bigStyle, Color.white);
            DrawKeys(W, y + 270);
            if (GUI.Button(new Rect(x, y, 360, 60), "Keep going", button)) menuOpen = false;
            if (GUI.Button(new Rect(x, y + 80, 360, 60), "Start over", button)) { menuOpen = false; NewGame(); }
            if (GUI.Button(new Rect(x, y + 160, 360, 60), "Save and quit", button)) { SaveNow(); Application.Quit(); }
        }
    }
}
