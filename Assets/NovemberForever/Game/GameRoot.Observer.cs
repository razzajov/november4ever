using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// Observer mode, on F8: watch the locals live their own lives. The camera comes loose from the
    /// player and flies over the town, or follows one local around. A feed on the right shows what
    /// the town does as it happens (meetups, rows, making up, being stood up, moods turning) from
    /// Session.Watch, and time can be sped up. The player's body stays where it was and nobody comes
    /// over to it. Like the thoughts view, it only reads the simulation; the one thing it changes is
    /// that locals near the camera, not the player, are the ones who say things to each other out loud.
    /// </summary>
    public sealed partial class GameRoot
    {
        public bool Observing { get; private set; }
        /// <summary>The local the camera follows in observer mode, or null when flying free.</summary>
        public string ObservedId { get; private set; }

        static readonly float[] ObserverSpeeds = { 1f, 2f, 4f, 8f };
        int observerSpeed;
        public float ObserverSpeed { get { return Observing ? ObserverSpeeds[observerSpeed] : 1f; } }

        FollowCamera followCamera;
        ObserverCamera observerCamera;
        bool feedWholeTown, feedSmallTalk;
        GUIStyle feedText, feedFaint, feedHead;

        static readonly Color FeedWarm = new Color(0.62f, 0.85f, 0.6f);
        static readonly Color FeedSour = new Color(1f, 0.55f, 0.5f);
        static readonly Color FeedPlan = new Color(0.62f, 0.8f, 1f);
        static readonly Color FeedDim = new Color(1, 1, 1, 0.55f);
        static readonly Color FeedBody = new Color(0.9f, 0.9f, 0.87f);

        /// <summary>Where the town's life is being looked at from: the camera's subject in observer mode, else the player.</summary>
        Vector3 ListenPoint
        {
            get
            {
                if (!Observing) return Player.transform.position;
                var followed = ObservedId != null ? Find(ObservedId) : null;
                return followed != null ? followed.transform.position : observerCamera != null ? observerCamera.Focus : cam.transform.position;
            }
        }

        bool CanObserve()
        {
            return Ready && cam != null && Partner == null && !Waiting && !Typing && !sleeping && !menuOpen && WaitPlace == null
                && !ListOpen && !PhoneOpen && !MapOpen && payDue == null && fade <= 0f;
        }

        void ToggleObserver()
        {
            if (Observing) { StopObserving(); return; }
            if (!CanObserve()) { Toast("Finish what you are doing first, then F8 to watch the town."); return; }
            if (followCamera == null) followCamera = cam.GetComponent<FollowCamera>();
            if (observerCamera == null) observerCamera = cam.gameObject.AddComponent<ObserverCamera>();
            observerCamera.Begin(this);
            if (followCamera != null) followCamera.enabled = false;
            observerCamera.enabled = true;
            Observing = true;
            ObservedId = null;
            if (Approacher != null) { Approacher.Approaching = false; Approacher = null; }
        }

        void StopObserving()
        {
            Observing = false;
            ObservedId = null;
            observerSpeed = 0;
            if (observerCamera != null) observerCamera.enabled = false;
            if (followCamera != null) followCamera.enabled = true;
        }

        void UpdateObserver(Keyboard keys)
        {
            if (keys.escapeKey.wasPressedThisFrame) { StopObserving(); return; }
            if (keys.mKey.wasPressedThisFrame) { OpenMap(); return; }
            if (keys.minusKey.wasPressedThisFrame || keys.numpadMinusKey.wasPressedThisFrame) observerSpeed = Mathf.Max(0, observerSpeed - 1);
            if (keys.equalsKey.wasPressedThisFrame || keys.numpadPlusKey.wasPressedThisFrame) observerSpeed = Mathf.Min(ObserverSpeeds.Length - 1, observerSpeed + 1);
            if (keys.eKey.wasPressedThisFrame) FollowNext(1);
            if (keys.qKey.wasPressedThisFrame) FollowNext(-1);
            if (keys.fKey.wasPressedThisFrame)
            {
                if (ObservedId != null) ObservedId = null;
                else { var seen = LookedAt(); if (seen != null) Follow(seen); else Toast("Nobody in view to follow. Q and E go through everyone."); }
            }
            if (keys.gKey.wasPressedThisFrame) feedWholeTown = !feedWholeTown;
            if (keys.vKey.wasPressedThisFrame) feedSmallTalk = !feedSmallTalk;
            // Flying off on your own lets go of whoever you were following.
            if (ObservedId != null && (keys.wKey.isPressed || keys.aKey.isPressed || keys.sKey.isPressed || keys.dKey.isPressed)) ObservedId = null;
        }

        void Follow(LocalActor actor)
        {
            ObservedId = actor.Id;
            if (observerCamera != null) observerCamera.StartFollowing();
        }

        /// <summary>Everyone in turn, by name; out of sight too, since what they do indoors still counts.</summary>
        void FollowNext(int step)
        {
            if (Locals.Count == 0) return;
            var order = new List<LocalActor>(Locals);
            order.Sort((a, b) => string.CompareOrdinal(a.Def.Name, b.Def.Name));
            int at = order.FindIndex(a => a.Id == ObservedId);
            int next = at < 0 ? (step > 0 ? 0 : order.Count - 1) : (at + step + order.Count) % order.Count;
            Follow(order[next]);
        }

        /// <summary>The visible local nearest the middle of the screen, within sight.</summary>
        LocalActor LookedAt()
        {
            LocalActor best = null;
            float bestScore = 0.9f;
            Vector3 eye = cam.transform.position, forward = cam.transform.forward;
            foreach (var actor in Locals)
            {
                if (!actor.Visible) continue;
                Vector3 to = actor.transform.position + Vector3.up * 1.2f - eye;
                if (to.magnitude > 90f) continue;
                float score = Vector3.Dot(forward, to.normalized);
                if (score > bestScore) { bestScore = score; best = actor; }
            }
            return best;
        }

        // ---- Drawing ----

        void EnsureFeedStyles()
        {
            if (feedText != null) return;
            feedText = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true, richText = false, alignment = TextAnchor.UpperLeft };
            feedText.padding = new RectOffset(0, 0, 0, 0);
            feedText.normal.textColor = Color.white;
            feedFaint = new GUIStyle(feedText) { fontSize = 14 };
            feedHead = new GUIStyle(feedText) { fontSize = 21, fontStyle = FontStyle.Bold };
        }

        static Color FeedColor(string kind)
        {
            switch (kind)
            {
                case "warm": case "meetup": case "made_up": case "comfort": case "good_word": return FeedWarm;
                case "friction": case "friction_player": case "stood_up": case "complaint": return FeedSour;
                case "plan": return FeedPlan;
                case "said": return SubtitleYellow;
                case "mood": return new Color(0.85f, 0.8f, 0.95f);
                default: return FeedBody;
            }
        }

        void DrawObserver(float W, float H)
        {
            EnsureFeedStyles();
            var sim = Session.Residents;
            LocalActor followed = ObservedId != null ? Find(ObservedId) : null;

            // Top middle: what mode this is, who, how fast.
            string title = "Watching the town" + (followed != null ? ", following " + followed.Def.Name : "") + "      " + ObserverSpeeds[observerSpeed] + "x";
            var mid = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 26, fontStyle = FontStyle.Bold };
            Outlined(new Rect(0, 22, W, 36), title, mid, SubtitleYellow);
            var keysStyle = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 17 };
            Outlined(new Rect(0, H - 44f, W, 30), "WASD fly   Space C up, down   Shift faster   Q E previous, next person   F follow who is in the middle   - = speed   G whole town   V small talk   T thoughts   M map   F8 back",
                keysStyle, new Color(1, 1, 1, 0.6f));

            // Right side: the person followed, then the feed.
            float width = Mathf.Min(560f, W * 0.32f);
            float top = Mathf.Max(110f, clockBottom + 14f);
            var panel = new Rect(W - width - 24f, top, width, H - top - 200f);
            Fill(panel, new Color(0.03f, 0.04f, 0.05f, 0.82f));
            Fill(new Rect(panel.x, panel.y, 3f, panel.height), SubtitleYellow);
            float x = panel.x + 18f, inner = panel.width - 36f, y = panel.y + 12f;

            if (followed != null)
            {
                var state = sim.States[followed.Id];
                var where = sim.WhereIs(followed.Id);
                bool asleep = sim.IsAsleep(followed.Id, Session.Clock.AbsMinute);
                FeedLine(ref y, x, inner, followed.Def.FullName != null && followed.Def.FullName.Length > 0 ? followed.Def.FullName : followed.Def.Name, feedHead, Color.white);
                string doing = asleep ? "asleep" : where.Activity;
                FeedLine(ref y, x, inner, sim.PlaceName(where.Place) + (string.IsNullOrEmpty(doing) ? "" : ": " + doing) + (followed.Visible ? "" : "  (out of sight)"), feedText, FeedBody);
                string mood;
                if (!Session.Town.Settings.MoodWords.TryGetValue(state.Mood, out mood)) mood = state.Mood;
                FeedLine(ref y, x, inner, "Seems " + mood + ".   Toward " + sim.Player.Name + ": " + StanceWords(sim.Stance(followed.Id)), feedText, FeedDim);
                string close = PeopleByFeel(followed.Id, true), cold = PeopleByFeel(followed.Id, false);
                if (close.Length > 0) FeedLine(ref y, x, inner, "Closest to " + close, feedText, FeedWarm);
                if (cold.Length > 0) FeedLine(ref y, x, inner, "Coolest toward " + cold, feedText, FeedSour);
                y += 10f;
                Fill(new Rect(x, y, inner, 1f), new Color(1, 1, 1, 0.2f));
                y += 10f;
            }

            bool onlyThem = followed != null && !feedWholeTown;
            FeedLine(ref y, x, inner, onlyThem ? "What " + followed.Def.Name + " has been part of" : "The town lately", feedHead, SubtitleYellow);
            FeedLine(ref y, x, inner, (onlyThem ? "G for the whole town" : followed != null ? "G for " + followed.Def.Name + " alone" : "Q or E to follow someone")
                + (feedSmallTalk ? ".   V hides small talk" : ".   V shows small talk"), feedFaint, FeedDim);
            y += 6f;

            var entries = Session.Watch.Latest(40, onlyThem ? followed.Id : null, feedSmallTalk);
            if (entries.Count == 0)
                FeedLine(ref y, x, inner, "Nothing yet. Speed time up with = and it comes.", feedText, FeedDim);
            float bottom = panel.yMax - 12f;
            foreach (var e in entries)
            {
                string when = (e.Day != Session.Clock.Day ? "Day " + e.Day + " " : "") + TimeUtil.FormatHm(e.Minute);
                float hText = feedText.CalcHeight(new GUIContent(e.Text), inner - 64f);
                float hDetail = e.Detail.Length > 0 ? feedFaint.CalcHeight(new GUIContent(e.Detail), inner - 64f) : 0f;
                if (y + hText + hDetail > bottom) break;
                var keep = GUI.color;
                GUI.color = FeedDim;
                GUI.Label(new Rect(x, y + 2f, 60f, 20f), when, feedFaint);
                GUI.color = FeedColor(e.Kind);
                GUI.Label(new Rect(x + 64f, y, inner - 64f, hText), e.Text, feedText);
                if (hDetail > 0f) { GUI.color = FeedDim; GUI.Label(new Rect(x + 64f, y + hText, inner - 64f, hDetail), e.Detail, feedFaint); }
                GUI.color = keep;
                y += hText + hDetail + 7f;
            }
        }

        void FeedLine(ref float y, float x, float width, string text, GUIStyle style, Color color)
        {
            float h = style.CalcHeight(new GUIContent(text), width);
            var keep = GUI.color;
            GUI.color = color;
            GUI.Label(new Rect(x, y, width, h), text, style);
            GUI.color = keep;
            y += h + 3f;
        }

        /// <summary>The two people this local feels most for, or least for, with the number: "Deb 78, Tyler 70".</summary>
        string PeopleByFeel(string id, bool closest)
        {
            var known = new List<KeyValuePair<string, int>>();
            foreach (var other in Session.Residents.Defs.Keys)
                if (other != id && Session.Town.Know(id, other)) known.Add(new KeyValuePair<string, int>(other, Session.Town.Feel(id, other)));
            if (known.Count == 0) return "";
            known.Sort((a, b) => closest ? b.Value.CompareTo(a.Value) : a.Value.CompareTo(b.Value));
            var parts = new List<string>();
            for (int i = 0; i < known.Count && parts.Count < 2; i++)
            {
                // The coolest list is only for people they are actually cool toward.
                if (!closest && known[i].Value >= Session.Town.Settings.StartBond) break;
                parts.Add(Session.Residents.Defs[known[i].Key].Name + " " + known[i].Value);
            }
            return string.Join(", ", parts.ToArray());
        }
    }

    /// <summary>
    /// The camera in observer mode: flies free over the town, or swings round behind the local being
    /// followed. Runs after everyone has moved, so following does not shake.
    /// </summary>
    public sealed class ObserverCamera : MonoBehaviour
    {
        public float FlySpeed = 14f;
        public float MouseSensitivity = 0.12f;
        public float Distance = 7f;
        /// <summary>The point in the world the camera is looking at, for who is in earshot.</summary>
        public Vector3 Focus { get; private set; }

        GameRoot game;
        float yaw, pitch;
        bool smoothIn;

        public void Begin(GameRoot root)
        {
            game = root;
            var e = transform.eulerAngles;
            yaw = e.y;
            pitch = e.x > 180f ? e.x - 360f : e.x;
            // Start a little above where the player's camera was, so the town opens out.
            transform.position += Vector3.up * 6f - transform.forward * 4f;
            pitch = Mathf.Clamp(pitch + 15f, -80f, 85f);
            Focus = transform.position + transform.forward * 10f;
        }

        public void StartFollowing() { smoothIn = true; }

        void LateUpdate()
        {
            if (game == null || !game.Observing) return;
            float dt = Time.unscaledDeltaTime;
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 d = mouse.delta.ReadValue();
                yaw += d.x * MouseSensitivity;
                pitch = Mathf.Clamp(pitch - d.y * MouseSensitivity, -80f, 85f);
            }
            float wheel = mouse != null ? mouse.scroll.ReadValue().y : 0f;
            var look = Quaternion.Euler(pitch, yaw, 0);

            LocalActor followed = null;
            if (game.ObservedId != null)
                foreach (var a in game.Locals) if (a.Id == game.ObservedId) { followed = a; break; }

            if (followed != null && !game.MapOpen)
            {
                if (Mathf.Abs(wheel) > 0.01f) Distance = Mathf.Clamp(Distance * (wheel > 0 ? 1f / 1.15f : 1.15f), 2.5f, 40f);
                Vector3 pivot = followed.transform.position + Vector3.up * 1.6f;
                Vector3 wanted = pivot + Quaternion.Euler(Mathf.Clamp(pitch, -5f, 80f), yaw, 0) * new Vector3(0, 0, -Distance);
                Vector3 dir = wanted - pivot;
                RaycastHit hit;
                if (Physics.SphereCast(pivot, 0.25f, dir.normalized, out hit, dir.magnitude, ~0, QueryTriggerInteraction.Ignore)
                    && hit.collider.GetComponentInParent<LocalActor>() == null && hit.collider.GetComponentInParent<PlayerController>() == null)
                    wanted = pivot + dir.normalized * Mathf.Max(0.8f, hit.distance - 0.1f);
                // Glide over to someone new; after that, stay locked on.
                if (smoothIn)
                {
                    transform.position = Vector3.Lerp(transform.position, wanted, 1f - Mathf.Exp(-4f * dt));
                    if ((transform.position - wanted).sqrMagnitude < 0.05f) smoothIn = false;
                }
                else transform.position = wanted;
                transform.rotation = Quaternion.LookRotation(pivot - transform.position, Vector3.up);
                Focus = followed.transform.position;
                return;
            }

            if (Mathf.Abs(wheel) > 0.01f) FlySpeed = Mathf.Clamp(FlySpeed * (wheel > 0 ? 1.2f : 1f / 1.2f), 3f, 80f);
            Vector3 move = Vector3.zero;
            if (keys != null && !game.MapOpen)
            {
                var flat = Quaternion.Euler(0, yaw, 0);
                if (keys.wKey.isPressed || keys.upArrowKey.isPressed) move += look * Vector3.forward;
                if (keys.sKey.isPressed || keys.downArrowKey.isPressed) move -= look * Vector3.forward;
                if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) move += flat * Vector3.right;
                if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) move -= flat * Vector3.right;
                if (keys.spaceKey.isPressed) move += Vector3.up;
                if (keys.cKey.isPressed || keys.leftCtrlKey.isPressed) move -= Vector3.up;
                if (keys.leftShiftKey.isPressed) move *= 3f;
            }
            Vector3 pos = transform.position + move * FlySpeed * dt;
            // Never under the ground.
            RaycastHit ground;
            if (Physics.Raycast(pos + Vector3.up * 2f, Vector3.down, out ground, 2.6f, ~0, QueryTriggerInteraction.Ignore) && pos.y < ground.point.y + 0.6f)
                pos.y = ground.point.y + 0.6f;
            transform.position = pos;
            transform.rotation = look;
            RaycastHit seen;
            Focus = Physics.Raycast(pos, look * Vector3.forward, out seen, 60f, ~0, QueryTriggerInteraction.Ignore) ? seen.point : pos + look * Vector3.forward * 12f;
        }
    }
}
