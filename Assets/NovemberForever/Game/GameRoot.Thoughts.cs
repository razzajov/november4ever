using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// The thoughts view. T shows what a local is privately thinking, the way the Brain Editor's
    /// test panel does: their thought behind each line, the feel it earned, warmth and trust,
    /// what they remember about the player, their plans, and which secrets they would share.
    /// It follows whoever you are talking or texting with, otherwise whoever you are looking at.
    /// It only reads the simulation; nothing here changes any state.
    /// </summary>
    public sealed partial class GameRoot
    {
        public bool ThoughtsOpen;
        /// <summary>The local the view is showing, kept when they walk out of sight.</summary>
        public string ThoughtsOf { get; private set; }

        const float ThoughtsLookRange = 25f, ThoughtsNearRange = 12f;
        float thoughtsScroll, thoughtsHeight;
        const float ThoughtsWheelSpeed = 2.5f; // pixels per raw scroll unit (was 0.6)
        GUIStyle thoughtsHead, thoughtsText, thoughtsThink, thoughtsFaint, thoughtsPill;

        struct ThoughtsBlock
        {
            public string Text;
            public GUIStyle Style;
            public Color Color;
            public float Gap;
        }
        readonly List<ThoughtsBlock> thoughtsBlocks = new List<ThoughtsBlock>();

        void UpdateThoughtsKeys(Keyboard keys)
        {
            if (keys.tKey.wasPressedThisFrame && !Typing) { ThoughtsOpen = !ThoughtsOpen; thoughtsScroll = 0; }
            if (!ThoughtsOpen || DebugOpen) return;
            var mouse = Mouse.current;
            if (mouse != null) thoughtsScroll -= mouse.scroll.ReadValue().y * ThoughtsWheelSpeed;
            // Keyboard: the wheel alone is slow on long readouts.
            float page = Mathf.Max(100f, Screen.height * 0.5f);
            if (keys.pageDownKey.wasPressedThisFrame) thoughtsScroll += page;
            if (keys.pageUpKey.wasPressedThisFrame) thoughtsScroll -= page;
            if (keys.homeKey.wasPressedThisFrame) thoughtsScroll = 0;
            if (keys.endKey.wasPressedThisFrame) thoughtsScroll = float.MaxValue; // clamped when drawn
        }

        /// <summary>Who to read: the person you are texting or talking with, then whoever you are looking at.</summary>
        string PickThoughtsTarget()
        {
            var defs = Session.Residents.Defs;
            if (PhoneOpen && PhoneThread != null && defs.ContainsKey(PhoneThread)) return PhoneThread;
            if (Partner != null) return Partner.Id;
            if (Greeter != null) return Greeter.Id;
            if (Observing)
            {
                if (ObservedId != null) return ObservedId;
                var seen = LookedAt();
                if (seen != null) return seen.Id;
                return ThoughtsOf != null && defs.ContainsKey(ThoughtsOf) ? ThoughtsOf : null;
            }
            if (cam != null && Player != null)
            {
                LocalActor best = null;
                float bestScore = 0f;
                Vector3 eye = cam.transform.position, forward = cam.transform.forward;
                foreach (var actor in Locals)
                {
                    if (!actor.Visible) continue;
                    Vector3 to = actor.transform.position + Vector3.up * 1.4f - eye;
                    float gap = Vector3.Distance(Player.transform.position, actor.transform.position);
                    if (gap > ThoughtsLookRange) continue;
                    float facing = Vector3.Dot(forward, to.normalized);
                    // Squarely in view counts most; standing right beside you counts too.
                    float score = (facing > 0.94f ? facing * 2f : 0f) + (gap < ThoughtsNearRange ? 1f - gap / ThoughtsNearRange : 0f);
                    if (score > bestScore) { bestScore = score; best = actor; }
                }
                if (best != null) return best.Id;
            }
            return ThoughtsOf != null && defs.ContainsKey(ThoughtsOf) ? ThoughtsOf : null;
        }

        void EnsureThoughtsStyles()
        {
            if (thoughtsHead != null) return;
            thoughtsText = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true, richText = false, alignment = TextAnchor.UpperLeft };
            thoughtsText.padding = new RectOffset(0, 0, 0, 0);
            thoughtsText.normal.textColor = Color.white;
            thoughtsHead = new GUIStyle(thoughtsText) { fontSize = 22, fontStyle = FontStyle.Bold };
            thoughtsThink = new GUIStyle(thoughtsText) { fontSize = 19, fontStyle = FontStyle.Italic };
            thoughtsFaint = new GUIStyle(thoughtsText) { fontSize = 15 };
            thoughtsPill = new GUIStyle(thoughtsText) { fontSize = 15, fontStyle = FontStyle.Bold };
        }

        void ThoughtsLine(string text, GUIStyle style, Color color, float gap = 2f)
        {
            if (string.IsNullOrEmpty(text)) return;
            thoughtsBlocks.Add(new ThoughtsBlock { Text = text, Style = style, Color = color, Gap = gap });
        }

        static readonly Color ThoughtsBlue = new Color(0.62f, 0.8f, 1f);
        static readonly Color ThoughtsGreen = new Color(0.62f, 0.85f, 0.6f);
        static readonly Color ThoughtsRed = new Color(1f, 0.55f, 0.5f);
        static readonly Color ThoughtsDim = new Color(1, 1, 1, 0.55f);
        static readonly Color ThoughtsBody = new Color(0.9f, 0.9f, 0.87f);

        static string ThoughtsSigned(int n) { return (n > 0 ? "+" : "") + n; }

        void BuildThoughts(string id)
        {
            thoughtsBlocks.Clear();
            var sim = Session.Residents;
            var def = sim.Defs[id];
            var state = sim.States[id];
            var where = sim.WhereIs(id);

            string doing = sim.IsAsleep(id, Session.Clock.AbsMinute) ? "asleep" : where.Activity;
            ThoughtsLine(sim.PlaceName(where.Place) + (string.IsNullOrEmpty(doing) ? "" : ": " + doing), thoughtsFaint, ThoughtsDim, 0f);
            ThoughtsLine("Mood " + state.Mood + (state.Posture != "none" ? ", " + state.Posture.Replace('_', ' ') : "") + "      Warmth " + state.Warmth + "      Trust " + state.Trust
                + (state.Conversations > 0 ? "      Talks " + state.Conversations : ""), thoughtsPill, SubtitleYellow, 4f);
            var intent = sim.ActiveIntent(id);
            if (intent != null)
                ThoughtsLine("Means to " + IntentWords(intent.Kind) + " (until day " + GameClock.DayOf(intent.UntilAbs) + " " + TimeUtil.FormatHm(GameClock.MinuteOf(intent.UntilAbs)) + ")"
                    + (intent.Reason.Length > 0 ? ": " + intent.Reason : ""), thoughtsText, intent.Kind == Intents.Avoid ? ThoughtsRed : ThoughtsGreen, 6f);
            ThoughtsLine("Toward you: " + StanceWords(sim.Stance(id)), thoughtsFaint, ThoughtsDim, 2f);

            // Their thoughts, newest first: the line, the private thought behind it, what it did.
            var log = Session.Conversation.Thoughts.For(id);
            ThoughtsLine("Thinking", thoughtsHead, SubtitleYellow, 14f);
            if (log.Count == 0)
                ThoughtsLine("Nothing yet. Their thought behind each line turns up here once they say something to you, in person or by text.", thoughtsText, ThoughtsDim);
            int shown = 0;
            for (int i = log.Count - 1; i >= 0 && shown < 8; i--, shown++)
            {
                var t = log[i];
                ThoughtsLine(t.When + (t.ByText ? ", by text" + (t.Arrives != null ? " (reaches you " + t.Arrives + ")" : "") : ""), thoughtsFaint, ThoughtsDim, shown == 0 ? 4f : 12f);
                if (t.Overheard != null)
                {
                    // Not said to the player: something they caught while others talked.
                    ThoughtsLine("Overheard " + t.Overheard + ", last heard:", thoughtsFaint, ThoughtsDim, 2f);
                    ThoughtsLine(t.After, thoughtsText, new Color(0.93f, 0.93f, 0.9f, 0.8f));
                    if (t.Failed) { ThoughtsLine("(The model's reply could not be used, so they made nothing of it.)", thoughtsText, ThoughtsRed); continue; }
                    ThoughtsLine("thinks: " + t.Think, thoughtsThink, ThoughtsBlue);
                    if (t.Say.Length > 0) ThoughtsLine(def.Name + " (under their breath): " + t.Say, thoughtsText, SubtitleYellow);
                    ThoughtsLine("mood " + t.Mood + (t.FeelCounted != 0 ? "      feel " + ThoughtsSigned(t.FeelCounted) : "") + "      warmth " + t.Warmth + ", trust " + t.Trust,
                        thoughtsPill, t.FeelCounted > 0 ? ThoughtsGreen : t.FeelCounted < 0 ? ThoughtsRed : ThoughtsDim);
                    continue;
                }
                if (!string.IsNullOrEmpty(t.After)) ThoughtsLine("You: " + t.After, thoughtsText, new Color(0.93f, 0.93f, 0.9f, 0.8f));
                if (t.Failed) { ThoughtsLine("(The model's reply could not be used, so a stock line was said and nothing changed.)", thoughtsText, ThoughtsRed); continue; }
                ThoughtsLine(t.Think.Length > 0 ? "thinks: " + t.Think : "thinks: (no thought came back)", thoughtsThink, ThoughtsBlue);
                ThoughtsLine(def.Name + ": " + t.Say, thoughtsText, SubtitleYellow);
                string feel = "feel " + ThoughtsSigned(t.Feel) + (t.FeelCounted != t.Feel ? " (counted " + ThoughtsSigned(t.FeelCounted) + ")" : "");
                int dw = t.Warmth - t.WarmthBefore;
                ThoughtsLine("mood " + t.Mood + "      " + feel + "      warmth " + t.Warmth + (dw != 0 ? " (" + ThoughtsSigned(dw) + ")" : "") + ", trust " + t.Trust,
                    thoughtsPill, t.FeelCounted > 0 ? ThoughtsGreen : t.FeelCounted < 0 ? ThoughtsRed : ThoughtsDim);
                if (t.Plan != null) ThoughtsLine("Plan made: " + t.Plan, thoughtsText, ThoughtsGreen);
                if (t.Means != null) ThoughtsLine("Afterwards means to " + IntentWords(t.Means), thoughtsText, t.Means == Intents.Avoid ? ThoughtsRed : ThoughtsGreen);
            }
            if (log.Count > shown) ThoughtsLine((log.Count - shown) + " older lines not shown.", thoughtsFaint, ThoughtsDim, 6f);

            // What they keep about the player.
            ThoughtsLine("What " + def.Name + " remembers about " + sim.Player.Name, thoughtsHead, SubtitleYellow, 16f);
            ThoughtsLine(state.Summary.Length > 0 ? state.Summary : "(Nothing yet. The memory is written when a conversation ends.)", thoughtsText, ThoughtsBody);
            int from = Mathf.Max(0, state.Facts.Count - 6);
            for (int i = state.Facts.Count - 1; i >= from; i--)
            {
                var f = state.Facts[i];
                ThoughtsLine("- " + f.Text + (f.Kind != "direct" ? " (" + f.Kind + ")" : ""), thoughtsText, ThoughtsBody, 1f);
            }
            if (state.Facts.Count > 6) ThoughtsLine((state.Facts.Count - 6) + " older facts.", thoughtsFaint, ThoughtsDim, 1f);
            foreach (var p in state.Plans)
                if (p.Status == "pending")
                    ThoughtsLine("Plan: " + sim.PlaceName(p.Place) + ", day " + p.Day + " at " + TimeUtil.FormatHm(p.Minute) + (string.IsNullOrEmpty(p.Note) ? "" : " (" + p.Note + ")"), thoughtsText, ThoughtsGreen, 4f);

            if (state.Lately.Count > 0)
            {
                ThoughtsLine("Lately in " + def.Name + "'s life", thoughtsHead, SubtitleYellow, 16f);
                for (int i = state.Lately.Count - 1; i >= Mathf.Max(0, state.Lately.Count - 3); i--)
                    ThoughtsLine("- " + state.Lately[i], thoughtsText, ThoughtsBody, 1f);
            }
            if (state.Overheard.Count > 0)
            {
                ThoughtsLine("What " + def.Name + " overheard lately", thoughtsHead, SubtitleYellow, 16f);
                for (int i = state.Overheard.Count - 1; i >= 0; i--)
                    ThoughtsLine("- " + state.Overheard[i], thoughtsText, ThoughtsBody, 1f);
            }

            if (def.Private.Count > 0)
            {
                ThoughtsLine("Secrets", thoughtsHead, SubtitleYellow, 16f);
                foreach (var p in def.Private)
                {
                    bool inPrompt = p.Trust <= state.Trust + ConversationEngine.PrivateHorizon;
                    bool share = state.Trust >= p.Trust;
                    string tag = !inPrompt ? "not on their mind" : share ? "would share" : "guarded";
                    ThoughtsLine("[" + tag + ", trust " + p.Trust + "]  " + p.Text, thoughtsText, !inPrompt ? ThoughtsDim : share ? ThoughtsGreen : new Color(0.96f, 0.7f, 0.35f), 4f);
                }
            }
        }

        void DrawThoughts(float W, float H)
        {
            EnsureThoughtsStyles();
            string id = PickThoughtsTarget();
            if (id != ThoughtsOf) { ThoughtsOf = id; thoughtsScroll = 0; }

            float width = Mathf.Min(620f, W * 0.36f);
            // Left edge, clear of the clock and plans (top right), the phone (bottom right),
            // the subtitles and portrait (bottom middle) and the corner map (bottom left).
            var panel = new Rect(24f, 110f, width, H - 110f - 400f);
            Fill(panel, new Color(0.03f, 0.04f, 0.05f, 0.82f));
            Fill(new Rect(panel.x, panel.y, 3f, panel.height), ThoughtsBlue);
            float x = panel.x + 20f, inner = panel.width - 40f;

            if (id == null)
            {
                GUI.Label(new Rect(x, panel.y + 14f, inner, 30f), "Thoughts", thoughtsHead);
                var r = new Rect(x, panel.y + 50f, inner, 120f);
                var old = GUI.color; GUI.color = ThoughtsDim;
                GUI.Label(r, "Look at someone, or talk or text with them, to read what they are thinking.\n\nT hides this.", thoughtsText);
                GUI.color = old;
                return;
            }

            var def = Session.Residents.Defs[id];
            var head = new Rect(x, panel.y + 12f, inner, 30f);
            GUI.Label(head, def.FullName != null && def.FullName.Length > 0 ? def.FullName : def.Name, thoughtsHead);
            var keys = new GUIStyle(thoughtsFaint) { alignment = TextAnchor.UpperRight };
            var o = GUI.color; GUI.color = ThoughtsDim;
            GUI.Label(new Rect(x, panel.y + 16f, inner, 24f), "T hides", keys);
            GUI.color = o;

            BuildThoughts(id);
            const float top = 48f;
            float view = panel.height - top - 12f;
            thoughtsHeight = 0;
            var heights = new float[thoughtsBlocks.Count];
            for (int i = 0; i < thoughtsBlocks.Count; i++)
            {
                heights[i] = thoughtsBlocks[i].Style.CalcHeight(new GUIContent(thoughtsBlocks[i].Text), inner);
                thoughtsHeight += heights[i] + thoughtsBlocks[i].Gap;
            }
            thoughtsScroll = Mathf.Clamp(thoughtsScroll, 0, Mathf.Max(0, thoughtsHeight - view));

            GUI.BeginGroup(new Rect(x, panel.y + top, inner, view));
            float y = -thoughtsScroll;
            var keep = GUI.color;
            for (int i = 0; i < thoughtsBlocks.Count; i++)
            {
                var b = thoughtsBlocks[i];
                y += b.Gap;
                if (y + heights[i] > 0 && y < view)
                {
                    GUI.color = b.Color;
                    GUI.Label(new Rect(0, y, inner, heights[i]), b.Text, b.Style);
                }
                y += heights[i];
            }
            GUI.color = keep;
            GUI.EndGroup();

            if (thoughtsHeight > view)
            {
                float bar = Mathf.Max(30f, view * view / thoughtsHeight);
                float at = panel.y + top + (view - bar) * (thoughtsScroll / (thoughtsHeight - view));
                Fill(new Rect(panel.xMax - 9f, at, 4f, bar), new Color(1, 1, 1, 0.35f));
            }
        }
    }
}
