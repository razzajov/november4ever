using System.Collections.Generic;
using System.IO;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// The debug view. F3 shows, for the latest line a local said, the full system prompt,
    /// the raw model reply and what the checks changed. The same goes to a log file.
    /// </summary>
    public sealed partial class GameRoot
    {
        public bool DebugOpen;
        public string DebugLogPath { get; private set; }

        float debugScroll, debugHeight, debugWidthBuilt;
        Trace debugBuiltFor;
        int debugTownBuilt = -1, debugCallsBuilt = -1;
        readonly List<KeyValuePair<string, float>> debugLines = new List<KeyValuePair<string, float>>();
        GUIStyle debugStyle, debugHeadStyle;

        void StartDebugLog()
        {
            // Next to the game when built, in Logs/ when run from the editor. Started fresh each launch.
            string folder = Application.isEditor
                ? Path.Combine(Path.GetDirectoryName(Application.dataPath), "Logs")
                : Path.GetDirectoryName(Application.dataPath);
            DebugLogPath = Path.Combine(folder, "conversation-debug.log");
            try
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(DebugLogPath, "November Forever conversation debug log. Newest at the bottom.\n\n");
                Session.Conversation.TraceLogPath = DebugLogPath;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[debug log] " + e.Message);
                DebugLogPath = null;
            }
        }

        void UpdateDebugKeys(Keyboard keys)
        {
            if (keys.f3Key.wasPressedThisFrame) { DebugOpen = !DebugOpen; debugScroll = 0; }
            if (keys.f6Key.wasPressedThisFrame && dayNight != null && dayNight.enabled) Toast(dayNight.CyclePreview());
            if (keys.f7Key.wasPressedThisFrame)
            {
                var next = (NovemberForever.Town.TownPalette.DepthMode)(((int)NovemberForever.Town.TownPalette.Depth + 1) % 4);
                NovemberForever.Town.TownPalette.Depth = next;
                Toast(next == NovemberForever.Town.TownPalette.DepthMode.Off ? "Surface depth off: flat textures"
                    : next == NovemberForever.Town.TownPalette.DepthMode.Normals ? "Surface depth: normal maps only"
                    : next == NovemberForever.Town.TownPalette.DepthMode.Offset ? "Surface depth: normal maps and one-step parallax"
                    : "Surface depth: normal maps and parallax occlusion");
            }
            if (keys.f8Key.wasPressedThisFrame) ToggleObserver();
            UpdateThoughtsKeys(keys);
            if (!DebugOpen) return;
            float step = 0;
            if (keys.pageDownKey.isPressed) step += 1400f * Time.unscaledDeltaTime;
            if (keys.pageUpKey.isPressed) step -= 1400f * Time.unscaledDeltaTime;
            if (keys.homeKey.wasPressedThisFrame) debugScroll = 0;
            if (keys.endKey.wasPressedThisFrame) debugScroll = float.MaxValue;
            var mouse = Mouse.current;
            if (mouse != null) step -= mouse.scroll.ReadValue().y * 0.6f;
            debugScroll += step;
        }

        void DrawDebug(float W, float H)
        {
            if (debugStyle == null)
            {
                debugStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true, richText = false, alignment = TextAnchor.UpperLeft };
                debugStyle.normal.textColor = new Color(0.88f, 0.9f, 0.86f);
                debugStyle.padding = new RectOffset(0, 0, 0, 0);
                debugHeadStyle = new GUIStyle(debugStyle) { fontStyle = FontStyle.Bold };
                debugHeadStyle.normal.textColor = SubtitleYellow;
            }

            float width = Mathf.Min(1150f, W * 0.62f);
            var panel = new Rect(0, 0, width, H);
            Fill(panel, new Color(0.04f, 0.05f, 0.05f, 0.9f));
            float inner = width - 48f;

            var trace = Session.Conversation.LastTrace;
            int townSeen = Session.Town.State.Encounters + Session.Town.State.Log.Count, callsSeen = Session.Meter.Calls;
            if (trace != debugBuiltFor || !Mathf.Approximately(debugWidthBuilt, inner) || townSeen != debugTownBuilt || callsSeen != debugCallsBuilt)
            {
                debugTownBuilt = townSeen;
                debugCallsBuilt = callsSeen;
                debugBuiltFor = trace;
                debugWidthBuilt = inner;
                debugLines.Clear();
                debugHeight = 0;
                var text = new System.Text.StringBuilder();
                foreach (var problem in Session.Conversation.Templates.Problems) text.Append("---- prompt files ----\n").Append(problem).Append("\n");
                text.Append("---- model use ----\n").Append(Session.Meter.Summary()).Append("\n")
                    .Append("Bystander reactions today: ").Append(Session.Conversation.OverhearCallsToday).Append(" of ").Append(Session.Conversation.OverhearCallsPerDay).Append(". Locals among themselves never call the model.\n");
                if (Session.Fillers != null && Session.Fillers.Count > 0)
                    text.Append("---- the rest of the town ----\n").Append(Session.Fillers.Count).Append(" people, ").Append(Session.Fillers.Out(Session.Clock.AbsMinute))
                        .Append(" out and about, ").Append(FillerBodies.Count).Append(" of at most ").Append(Session.Fillers.Settings.MaxBodies).Append(" near enough to have a body. No model calls.\n");
                var townLog = Session.Town.State.Log;
                text.Append("---- the town lately (").Append(Session.Town.State.Encounters).Append(" meetings so far, no model) ----\n");
                for (int i = Mathf.Max(0, townLog.Count - 10); i < townLog.Count; i++)
                    text.Append("Day ").Append(townLog[i].Day).Append(" ").Append(TimeUtil.FormatHm(townLog[i].Minute)).Append("  ").Append(townLog[i].Text).Append("\n");
                text.Append(trace == null ? "Nothing has been said yet. Talk to someone and their latest line shows up here." : trace.ToText());
                // One label per line: a single label cannot hold a whole prompt.
                foreach (var line in text.ToString().Split('\n'))
                {
                    bool head = line.StartsWith("----") || line.StartsWith("====");
                    float h = line.Length == 0 ? 10f : (head ? debugHeadStyle : debugStyle).CalcHeight(new GUIContent(line), inner);
                    debugLines.Add(new KeyValuePair<string, float>(line, h + (head ? 8f : 0f)));
                    debugHeight += h + (head ? 8f : 0f);
                }
            }

            const float top = 58f;
            float view = H - top - 16f;
            debugScroll = Mathf.Clamp(debugScroll, 0, Mathf.Max(0, debugHeight - view));
            GUI.Label(new Rect(24, 12, inner, 22), "Debug view.  F3 closes it.  Page Up, Page Down, Home, End or the mouse wheel scroll.", debugHeadStyle);
            GUI.Label(new Rect(24, 32, inner, 22), DebugLogPath != null ? "Also written to " + DebugLogPath : "The log file could not be written.", debugStyle);

            GUI.BeginGroup(new Rect(24, top, inner, view));
            float y = -debugScroll;
            foreach (var line in debugLines)
            {
                if (y + line.Value > 0 && y < view && line.Key.Length > 0)
                {
                    bool head = line.Key.StartsWith("----") || line.Key.StartsWith("====");
                    GUI.Label(new Rect(0, y + (head ? 8f : 0f), inner, line.Value), line.Key, head ? debugHeadStyle : debugStyle);
                }
                y += line.Value;
            }
            GUI.EndGroup();

            if (debugHeight > view)
            {
                float bar = Mathf.Max(30f, view * view / debugHeight);
                float at = top + (view - bar) * (debugScroll / (debugHeight - view));
                Fill(new Rect(width - 10f, at, 5f, bar), new Color(1, 1, 1, 0.35f));
            }
        }
    }
}
