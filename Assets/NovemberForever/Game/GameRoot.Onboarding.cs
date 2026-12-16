using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// The first moments. No tutorial: one quiet key hint under the usual one, only when it fits
    /// what the player is doing, and gone for good once they have used the key. Which hint, and
    /// when it is retired, is decided in the simulation from Data/onboarding.json. This only says
    /// what is true of the moment, notices what the player does, and draws the line.
    /// </summary>
    public sealed partial class GameRoot
    {
        readonly HashSet<string> moment = new HashSet<string>();
        /// <summary>Words other parts of the game add to this frame's moment, for hints of their own.</summary>
        readonly HashSet<string> momentNoted = new HashSet<string>();

        string stepShown;
        int stepLevel;
        float stepAlpha;
        HintDef hintShown;
        float hintAlpha;
        float lookedDegrees, walkedMetres, hurriedSeconds;
        float lastYaw;
        Vector3 lastSpot;
        bool onboardingStarted;
        bool wasPhoneOpen, wasThreadOpen, wasMapOpen, wasMenuOpen, wasListOpen, wasTalking, wasWaiting, wasTyping, wasOnShift;

        /// <summary>The hint on screen, for the tests that play the game by themselves.</summary>
        public string OnboardingHint { get { return hintShown == null || hintAlpha < 0.5f ? null : hintShown.Id; } }

        /// <summary>The "what to do now" line on screen, for the tests that play the game by themselves.</summary>
        public string OnboardingStep { get { return stepAlpha < 0.5f ? null : stepShown; } }

        /// <summary>Another part of the game says something is true of this frame: "station", "seat".</summary>
        public void NoteMoment(string word) { if (!string.IsNullOrEmpty(word)) momentNoted.Add(word); }

        /// <summary>Another part of the game says the player has done something a hint was teaching.</summary>
        public void Learned(string action) { if (Session != null && Session.Onboard != null) Session.Onboard.Used(action); }

        void UpdateOnboarding()
        {
            var onboard = Session.Onboard;
            if (onboard == null || !onboard.Def.Enabled) { hintShown = null; return; }

            if (!onboardingStarted)
            {
                onboardingStarted = true;
                lastYaw = Player.Yaw;
                lastSpot = Player.transform.position;
                wasPhoneOpen = PhoneOpen; wasThreadOpen = PhoneThread != null; wasMapOpen = MapOpen; wasMenuOpen = menuOpen;
                wasListOpen = ListOpen; wasTalking = Partner != null; wasWaiting = Waiting; wasTyping = Typing;
                wasOnShift = HasLife && Session.Economy.OnShift;
            }

            NoticeWhatThePlayerDid(onboard);

            bool free = Player.InputEnabled && Partner == null && !Waiting && fade <= 0f;
            string place = HasLife ? Here() : null;
            moment.Clear();
            foreach (var word in momentNoted) moment.Add(word);
            momentNoted.Clear();
            if (free) moment.Add("free");
            if (Player.IsWalking) moment.Add("moving");
            if (place == null) moment.Add("street");
            else if (place == Session.Player.Home) moment.Add("home");
            if (HasLife && !PhoneOpen && Session.Phone.UnreadTotal() > 0) moment.Add("unread");
            if (PhoneOpen) moment.Add("phone");
            if (PhoneThread != null) moment.Add("thread");
            if (Partner != null) moment.Add("talking");
            if (Greeter != null) moment.Add("greeted");
            if (Typing) moment.Add("typing");
            if (MapOpen) moment.Add("map");
            if (ListOpen) moment.Add("list");
            if (HasLife && Session.Economy.OnShift) moment.Add("on_shift");
            if (HasLife && Session.Life.Job != null && place != null && place == Session.Life.Job.Place) moment.Add("work_place");
            if (ShiftToday()) moment.Add("shift_today");
            if (DueSoon()) moment.Add("due_soon");

            // Nothing is taught over a menu, a fade, the town watcher or somebody asleep.
            bool quiet = menuOpen || sleeping || Observing || DebugOpen || ThoughtsOpen || WaitPlace != null;

            // What to do now. It stays up while a list or the phone is open, so the player can follow it,
            // and steps aside for a conversation.
            string step = quiet ? null : onboard.Step(moment, Time.unscaledDeltaTime);
            if (Partner != null || Typing || MapOpen) step = null;
            if (step != null) { stepShown = step; stepLevel = onboard.StepLevel; }
            stepAlpha = Mathf.MoveTowards(stepAlpha, step != null && step == stepShown ? 1f : 0f, Time.unscaledDeltaTime / 0.5f);

            // A key hint would only repeat the step, so it waits until the steps are done with.
            var pick = quiet || step != null ? null : onboard.Pick(moment, Time.unscaledDeltaTime);

            if (pick != null && pick != hintShown && hintAlpha <= 0.01f) hintShown = pick;
            float target = pick != null && pick == hintShown ? 1f : 0f;
            hintAlpha = Mathf.MoveTowards(hintAlpha, target, Time.unscaledDeltaTime / (target > hintAlpha ? 0.6f : 0.9f));
            if (hintAlpha <= 0.01f && pick == null) hintShown = null;
        }

        /// <summary>A shift today that has not ended and that the player has not yet clocked in for.</summary>
        bool ShiftToday()
        {
            if (!HasLife || Session.Life.Job == null) return false;
            int from, to, day = Session.Clock.Day;
            if (!Session.Economy.ShiftOn(day, out from, out to)) return false;
            var shift = Session.Economy.Shift(day);
            if (shift != null && shift.InMinute >= 0) return false;
            return Session.Clock.MinuteOfDay < to;
        }

        /// <summary>A shift today that the player is not yet clocked in for, starting within the half hour or already started.</summary>
        bool DueSoon()
        {
            if (!HasLife || Session.Life.Job == null) return false;
            int from, to, day = Session.Clock.Day;
            if (!Session.Economy.ShiftOn(day, out from, out to)) return false;
            var shift = Session.Economy.Shift(day);
            if (shift != null && shift.InMinute >= 0) return false;
            double now = Session.Clock.MinuteOfDay;
            return now >= from - 30 && now < to;
        }

        void NoticeWhatThePlayerDid(Onboarding onboard)
        {
            if (Player.InputEnabled)
            {
                lookedDegrees += Mathf.Abs(Mathf.DeltaAngle(lastYaw, Player.Yaw));
                if (lookedDegrees > 50f) { onboard.Used("look"); lookedDegrees = 0f; }

                Vector3 step = Player.transform.position - lastSpot;
                step.y = 0;
                // A step, not being put somewhere: coming out of a door moves the player metres in a frame.
                if (Player.IsWalking && step.magnitude < 1f) walkedMetres += step.magnitude;
                if (walkedMetres > 2.5f) { onboard.Used("move"); walkedMetres = 0f; }

                var keys = Keyboard.current;
                if (Player.IsWalking && keys != null && keys.leftShiftKey.isPressed) hurriedSeconds += Time.unscaledDeltaTime;
                if (hurriedSeconds > 1f) { onboard.Used("hurry"); hurriedSeconds = 0f; }
            }
            lastYaw = Player.Yaw;
            lastSpot = Player.transform.position;

            bool thread = PhoneThread != null, talking = Partner != null, onShift = HasLife && Session.Economy.OnShift;
            if (PhoneOpen && !wasPhoneOpen) onboard.Used("phone");
            if (thread && !wasThreadOpen) onboard.Used("thread");
            if (MapOpen && !wasMapOpen) onboard.Used("map");
            if (menuOpen && !wasMenuOpen) onboard.Used("menu");
            if (ListOpen && !wasListOpen) onboard.Used("use");
            if (talking && !wasTalking) onboard.Used("talk");
            if (onShift && !wasOnShift) onboard.Used("clock_in");
            // A line typed and sent, out loud or as a text.
            if (wasTyping && !Typing && (Waiting && !wasWaiting || PhoneSending)) onboard.Used("say");

            wasPhoneOpen = PhoneOpen; wasThreadOpen = thread; wasMapOpen = MapOpen; wasMenuOpen = menuOpen;
            wasListOpen = ListOpen; wasTalking = talking; wasWaiting = Waiting; wasTyping = Typing; wasOnShift = onShift;
        }

        void DrawOnboarding(float W, float H)
        {
            if (stepShown != null && stepAlpha > 0.01f) DrawStrip(W, stepShown, stepLevel > 0, stepAlpha);
            if (hintShown == null || hintAlpha <= 0.01f) return;
            // Under the usual hint out in the world; under the text box while typing.
            float y = Typing ? H - 36f : H - 128f;
            var text = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleLeft, fontSize = 22, wordWrap = false };
            var key = new GUIStyle(text) { fontStyle = FontStyle.Bold };
            float keyW = hintShown.Keys.Length == 0 ? 0f : key.CalcSize(new GUIContent(hintShown.Keys)).x + 22f;
            float textW = text.CalcSize(new GUIContent(hintShown.Text)).x;
            float x = (W - keyW - textW) / 2f;
            if (keyW > 0f) Outlined(new Rect(x, y, keyW, 32f), hintShown.Keys, key, new Color(SubtitleYellow.r, SubtitleYellow.g, SubtitleYellow.b, 0.9f * hintAlpha));
            Outlined(new Rect(x + keyW, y, textW + 8f, 32f), hintShown.Text, text, new Color(1, 1, 1, 0.82f * hintAlpha));
        }

        /// <summary>
        /// Plain words on a dark strip at the top, between the notes on the left and the clock on the
        /// right, clear of the list and the phone. The first moments' steps use it, and after them the
        /// goal line. yellow is for the plainer line someone stuck needs, or a deadline close at hand.
        /// </summary>
        void DrawStrip(float W, string text, bool yellow, float alpha)
        {
            var line = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 24, fontStyle = FontStyle.Bold, wordWrap = true };
            float width = Mathf.Max(420f, W - 1340f);
            float height = line.CalcHeight(new GUIContent(text), width - 40f) + 18f;
            var strip = new Rect(W - 540f - width, 24f, width, height);
            Fill(strip, new Color(0, 0, 0, 0.55f * alpha));
            Fill(new Rect(strip.x, strip.y, 4, strip.height), new Color(SubtitleYellow.r, SubtitleYellow.g, SubtitleYellow.b, alpha));
            Color ink = yellow ? SubtitleYellow : Color.white;
            ink.a = alpha;
            Outlined(new Rect(strip.x + 20f, strip.y, strip.width - 40f, strip.height), text, line, ink);
        }

        /// <summary>The keys, on the pause menu: the player's on the left, ours for looking under the game on the right.</summary>
        void DrawKeys(float W, float top)
        {
            var onboard = Session.Onboard;
            if (onboard == null) return;
            var key = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleRight, fontSize = 19, fontStyle = FontStyle.Bold, wordWrap = false };
            var text = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleLeft, fontSize = 19, wordWrap = false };
            float row = 28f, left = W / 2f - 620f, right = W / 2f + 120f;
            for (int i = 0; i < onboard.Def.Keys.Count; i++)
            {
                Outlined(new Rect(left, top + i * row, 130f, row), onboard.Def.Keys[i].Keys, key, new Color(SubtitleYellow.r, SubtitleYellow.g, SubtitleYellow.b, 0.9f));
                Outlined(new Rect(left + 148f, top + i * row, 560f, row), onboard.Def.Keys[i].Text, text, new Color(1, 1, 1, 0.8f));
            }
            if (onboard.Def.Tools.Count == 0) return;
            Outlined(new Rect(right + 148f, top, 400f, row), "For looking under the game", text, new Color(1, 1, 1, 0.45f));
            for (int i = 0; i < onboard.Def.Tools.Count; i++)
            {
                Outlined(new Rect(right, top + (i + 1) * row, 130f, row), onboard.Def.Tools[i].Keys, key, new Color(1, 1, 1, 0.6f));
                Outlined(new Rect(right + 148f, top + (i + 1) * row, 420f, row), onboard.Def.Tools[i].Text, text, new Color(1, 1, 1, 0.55f));
            }
        }
    }
}
