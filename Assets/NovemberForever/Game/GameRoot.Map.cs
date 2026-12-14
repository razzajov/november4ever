using System;
using System.Collections.Generic;
using System.IO;
using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// Finding your way: a small round map in the bottom-left corner that turns with the camera,
    /// and the whole town on M. Both are drawn from the town layout data, never from the 3D scene.
    /// They mark you, home, work and any plans you have made with someone. Nobody else is shown:
    /// finding a person is still up to you. Observer mode (F8) is the exception: it marks everyone in sight.
    /// </summary>
    public sealed partial class GameRoot
    {
        TownMap townMap;
        Texture2D miniTexture, arrowTexture, discTexture, ringTexture, bezelTexture;
        Color32[] miniPixels, arrowPixels;
        float arrowDrawnAt = float.NaN;

        public bool MapOpen { get; private set; }
        Vector2 mapCenter;
        float mapZoom = 2f;   // canvas pixels per metre
        float mapOpenedAt;

        const int MiniSize = 256;          // texture pixels across
        const float MiniRadius = 122f;     // canvas pixels
        const float MiniMetres = 80f;      // metres from the centre to the rim
        const int ArrowSize = 64;

        static readonly Color HomeColor = new Color(0.55f, 0.74f, 0.90f);
        static readonly Color WorkColor = new Color(0.92f, 0.58f, 0.40f);
        static readonly Color MapInk = new Color(0.93f, 0.92f, 0.88f);

        struct MapMarker
        {
            public Vector3 At;
            public Color Color;
            public string Letter;
            public string Label;
        }

        void BuildTownMap()
        {
            try
            {
                var layout = TownRoot.Current != null ? TownRoot.Current.Layout : null;
                if (layout == null)
                {
                    string path = Path.Combine(Application.streamingAssetsPath, "Data/town/harlan_mills.json");
                    if (File.Exists(path)) layout = TownLayout.Parse(File.ReadAllText(path));
                }
                if (layout == null || layout.Streets.Count == 0) return;
                var watch = System.Diagnostics.Stopwatch.StartNew();
                townMap = new TownMap(layout);
                Debug.Log("[map] Painted the town map in " + watch.ElapsedMilliseconds + " ms.");
                miniTexture = NewTexture(MiniSize, "Minimap");
                miniPixels = new Color32[MiniSize * MiniSize];
                arrowTexture = NewTexture(ArrowSize, "MapArrow");
                arrowPixels = new Color32[ArrowSize * ArrowSize];
                discTexture = Round(64, 0f, "MapDisc");
                ringTexture = Round(64, 0.72f, "MapRing");
                bezelTexture = Bezel(MiniSize + 32);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[map] Could not draw the town map: " + e.Message);
                townMap = null;
            }
        }

        static Texture2D NewTexture(int size, string name)
        {
            return new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = name };
        }

        /// <summary>A soft-edged white disc, or a ring when hole is above zero (inner radius over outer).</summary>
        static Texture2D Round(int size, float hole, string name)
        {
            var t = NewTexture(size, name);
            var px = new Color32[size * size];
            float half = size * 0.5f;
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    float r = Mathf.Sqrt((i + 0.5f - half) * (i + 0.5f - half) + (j + 0.5f - half) * (j + 0.5f - half)) / half;
                    float a = Mathf.Clamp01((1f - r) * half * 0.9f);
                    if (hole > 0f) a *= Mathf.Clamp01((r - hole) * half * 0.9f);
                    px[j * size + i] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px);
            t.Apply(false, false);
            return t;
        }

        /// <summary>The minimap's frame: a dark rim, lit from the top left, with a thin pale inner line.</summary>
        static Texture2D Bezel(int size)
        {
            var t = NewTexture(size, "MapBezel");
            var px = new Color32[size * size];
            float half = size * 0.5f, inner = half - 16f;
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    float dx = i + 0.5f - half, dy = j + 0.5f - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    Color c = new Color(0, 0, 0, 0);
                    if (r <= half && r >= inner - 1f)
                    {
                        float light = 0.5f + 0.5f * ((-dx + dy) / (r + 0.001f)) * 0.7071f;   // top left is lit
                        float v = Mathf.Lerp(0.07f, 0.24f, light);
                        float a = Mathf.Clamp01(half - r) * Mathf.Clamp01(r - inner + 1f);
                        c = new Color(v, v, v * 1.04f, 0.95f * a);
                        if (r < inner + 1.6f) c = new Color(0.78f, 0.77f, 0.72f, 0.75f * Mathf.Clamp01(r - inner + 1f));
                    }
                    px[j * size + i] = c;
                }
            t.SetPixels32(px);
            t.Apply(false, false);
            return t;
        }

        // ---- Keys ----

        public void OpenMap()
        {
            if (townMap == null || Partner != null || sleeping) return;
            MapOpen = true;
            mapOpenedAt = Time.unscaledTime;
            Vector3 from = Observing ? ListenPoint : Player.transform.position;
            mapCenter = new Vector2(from.x, from.z);
            mapZoom = 2f;
        }

        public void CloseMap() { MapOpen = false; }

        void UpdateMap(Keyboard keys)
        {
            if (keys.mKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame) { CloseMap(); return; }
            float dt = Time.unscaledDeltaTime;
            Vector2 pan = Vector2.zero;
            if (keys.wKey.isPressed || keys.upArrowKey.isPressed) pan.y += 1;
            if (keys.sKey.isPressed || keys.downArrowKey.isPressed) pan.y -= 1;
            if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) pan.x += 1;
            if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) pan.x -= 1;
            mapCenter += pan * (520f / mapZoom) * dt;

            float zoom = 0f;
            if (keys.equalsKey.isPressed || keys.numpadPlusKey.isPressed || keys.eKey.isPressed) zoom += 1;
            if (keys.minusKey.isPressed || keys.numpadMinusKey.isPressed || keys.qKey.isPressed) zoom -= 1;
            var mouse = Mouse.current;
            if (mouse != null)
            {
                float wheel = mouse.scroll.ReadValue().y;
                // One notch is 1 or 120 depending on the platform and settings; either way, one step.
                if (Mathf.Abs(wheel) > 0.01f) mapZoom *= wheel > 0 ? 1.2f : 1f / 1.2f;
                if (mouse.leftButton.isPressed) mapCenter -= mouse.delta.ReadValue() / (mapZoom * Screen.height / 1080f);
            }
            mapZoom *= Mathf.Pow(2.2f, zoom * dt);
            mapZoom = Mathf.Clamp(mapZoom, 0.6f, 6f);
            if (keys.spaceKey.wasPressedThisFrame || keys.cKey.wasPressedThisFrame)
                mapCenter = new Vector2(Player.transform.position.x, Player.transform.position.z);
            var w = townMap.World;
            mapCenter = new Vector2(Mathf.Clamp(mapCenter.x, w.xMin, w.xMax), Mathf.Clamp(mapCenter.y, w.yMin, w.yMax));
        }

        // ---- What is marked ----

        List<MapMarker> MapMarkers()
        {
            var list = new List<MapMarker>();
            string home = Session.Player != null ? HomeNow() : null;
            if (!string.IsNullOrEmpty(home) && HasAnchor(home))
                list.Add(new MapMarker { At = AnchorPosition(home), Color = HomeColor, Letter = "H", Label = "Home" });
            AddGoalMarkers(list);
            var job = HasLife ? Session.Life.Job : null;
            if (job != null && !string.IsNullOrEmpty(job.Place) && HasAnchor(job.Place))
                list.Add(new MapMarker { At = AnchorPosition(job.Place), Color = WorkColor, Letter = "W", Label = string.IsNullOrEmpty(job.Title) ? "Work" : "Work, " + job.Title });

            var clock = Session.Clock;
            foreach (var kv in Session.Residents.States)
                foreach (var plan in kv.Value.Plans)
                {
                    if (plan.Status != "pending" || string.IsNullOrEmpty(plan.Place) || !HasAnchor(plan.Place)) continue;
                    string name = Session.Residents.Defs.ContainsKey(kv.Key) ? Session.Residents.Defs[kv.Key].Name : kv.Key;
                    string when = plan.Day == clock.Day ? "today" : (plan.Day == clock.Day + 1 ? "tomorrow" : "day " + plan.Day);
                    var c = SubtitleYellow;
                    if (plan.Day != clock.Day) c.a = 0.6f;
                    list.Add(new MapMarker
                    {
                        At = AnchorPosition(plan.Place), Color = c, Letter = string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1),
                        Label = name + ", " + when + " " + TimeUtil.FormatHm(plan.Minute),
                    });
                }
            // Watching the town, everyone in sight is marked, and where the player's body was left.
            if (Observing)
            {
                foreach (var actor in Locals)
                {
                    if (!actor.Visible) continue;
                    bool followed = actor.Id == ObservedId;
                    list.Add(new MapMarker
                    {
                        At = actor.transform.position, Color = followed ? SubtitleYellow : new Color(0.85f, 0.85f, 0.82f, 0.85f),
                        Letter = string.IsNullOrEmpty(actor.Def.Name) ? "?" : actor.Def.Name.Substring(0, 1), Label = actor.Def.Name,
                    });
                }
                list.Add(new MapMarker { At = Player.transform.position, Color = HomeColor, Letter = "Y", Label = "You" });
            }
            // Places that are not in the town at all (the care home, the inside of the bus) stay off the map.
            list.RemoveAll(m => !townMap.World.Contains(new Vector2(m.At.x, m.At.z)));
            return list;
        }

        // ---- Corner map ----

        bool MinimapShown()
        {
            return townMap != null && Player != null && !MapOpen && !menuOpen && !sleeping && fade <= 0f
                && !ListOpen && Partner == null && portraitLocal == null;
        }

        void DrawMinimap(float W, float H)
        {
            if (!MinimapShown()) return;
            var center = new Vector2(44f + MiniRadius, H - 84f - MiniRadius);
            // Watching the town, the map is centred on what the camera is on and turns with the camera.
            float yaw = (Observing ? cam.transform.eulerAngles.y : Player.Yaw) * Mathf.Deg2Rad;
            var forward = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
            var right = new Vector2(Mathf.Cos(yaw), -Mathf.Sin(yaw));
            Vector3 middle = Observing ? ListenPoint : Player.transform.position;
            var here = new Vector2(middle.x, middle.z);

            // Drop shadow, map, frame.
            Tinted(new Rect(center.x - MiniRadius - 14, center.y - MiniRadius - 8, MiniRadius * 2 + 32, MiniRadius * 2 + 32), discTexture, new Color(0, 0, 0, 0.45f));
            if (Event.current.type == EventType.Repaint) PaintMinimap(here, forward, right);
            GUI.DrawTexture(new Rect(center.x - MiniRadius, center.y - MiniRadius, MiniRadius * 2f, MiniRadius * 2f), miniTexture);
            float bezel = MiniRadius * (MiniSize + 32f) / MiniSize;
            GUI.DrawTexture(new Rect(center.x - bezel, center.y - bezel, bezel * 2f, bezel * 2f), bezelTexture);

            // Compass letters ride the rim and turn with the view.
            var compass = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold };
            var minorPoint = new GUIStyle(compass) { fontSize = 12 };
            string[] points = { "N", "E", "S", "W" };
            for (int i = 0; i < 4; i++)
            {
                float a = yaw - i * Mathf.PI * 0.5f;
                var p = center + new Vector2(-Mathf.Sin(a), -Mathf.Cos(a)) * (bezel - 8f);
                if (i == 0) Tinted(new Rect(p.x - 12, p.y - 12, 24, 24), discTexture, new Color(0.1f, 0.1f, 0.1f, 0.95f));
                Outlined(new Rect(p.x - 20, p.y - 14, 40, 28), points[i], i == 0 ? compass : minorPoint, i == 0 ? SubtitleYellow : new Color(1, 1, 1, 0.55f));
            }

            float scale = MiniRadius / MiniMetres;
            var letter = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold };
            var distance = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold, wordWrap = false };
            foreach (var m in MapMarkers())
            {
                var o = new Vector2(m.At.x, m.At.z) - here;
                var p = new Vector2(Vector2.Dot(o, right), -Vector2.Dot(o, forward)) * scale;
                // Off the map: pinned to the rim, pointing the way, with how far.
                float rim = MiniRadius - 14f;
                bool off = p.magnitude > rim;
                if (off) p = p.normalized * rim;
                Pin(center + p, m, letter, off ? 20f : 22f);
                if (off)
                {
                    var at = center + p.normalized * (rim - 24f);
                    Outlined(new Rect(at.x - 40, at.y - 10, 80, 20), Metres(o.magnitude), distance, new Color(m.Color.r, m.Color.g, m.Color.b, 0.9f * m.Color.a));
                }
            }

            // You, in the middle, facing the way your body faces.
            Tinted(new Rect(center.x - 15, center.y - 15, 30, 30), discTexture, new Color(0, 0, 0, 0.35f));
            DrawArrow(center, Observing ? 0f : Player.transform.eulerAngles.y - Player.Yaw, 30f);

            // The street you are on, on a small plate under the map.
            string street = townMap.StreetAt(middle);
            var plate = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 18, fontStyle = FontStyle.Bold, wordWrap = false };
            float y = center.y + bezel + 8f;
            if (street != null)
            {
                float w = plate.CalcSize(new GUIContent(street)).x + 28f;
                var r = new Rect(center.x - w * 0.5f, y, w, 28f);
                Fill(r, new Color(0.06f, 0.07f, 0.08f, 0.82f));
                Fill(new Rect(r.x, r.yMax - 2, r.width, 2), new Color(SubtitleYellow.r, SubtitleYellow.g, SubtitleYellow.b, 0.8f));
                GUI.Label(r, street, plate);
            }
            Outlined(new Rect(center.x + bezel - 30, center.y + bezel - 22, 60, 22), "M", new GUIStyle(compass) { fontSize = 14 }, new Color(1, 1, 1, 0.45f));
        }

        static string Metres(float m) { return m < 1000f ? (Mathf.Round(m / 10f) * 10f) + " m" : (m / 1000f).ToString("0.0") + " km"; }

        void PaintMinimap(Vector2 here, Vector2 forward, Vector2 right)
        {
            float half = MiniSize * 0.5f;
            float metresPerPixel = MiniMetres / half;
            var clear = new Color32(0, 0, 0, 0);
            var glow = new Color(0.9f, 0.88f, 0.75f);
            for (int j = 0; j < MiniSize; j++)
            {
                float dy = j + 0.5f - half;           // texture rows run bottom to top
                for (int i = 0; i < MiniSize; i++)
                {
                    float dx = i + 0.5f - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    int k = j * MiniSize + i;
                    if (r > half) { miniPixels[k] = clear; continue; }
                    float mx = dx * metresPerPixel, my = dy * metresPerPixel;
                    Color c = townMap.Sample(here.x + right.x * mx + forward.x * my, here.y + right.y * mx + forward.y * my);
                    // Darker toward the rim, and a faint wedge of light where you are looking.
                    float edge = 1f - 0.45f * Mathf.SmoothStep(0.55f, 1f, r / half);
                    float look = dy > 0 && r < half * 0.8f ? Mathf.Clamp01(1f - Mathf.Abs(dx) / (dy * 0.62f + 0.001f)) * (1f - r / (half * 0.8f)) : 0f;
                    c = c * edge + glow * (0.16f * look);
                    c.a = Mathf.Clamp01(half - r);
                    miniPixels[k] = c;
                }
            }
            miniTexture.SetPixels32(miniPixels);
            miniTexture.Apply(false, false);
        }

        // ---- The whole town ----

        void DrawMap(float W, float H)
        {
            if (!MapOpen || townMap == null) return;
            float shown = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Time.unscaledTime - mapOpenedAt) / 0.18f));
            Fill(new Rect(0, 0, W, H), new Color(0.03f, 0.035f, 0.04f, 0.9f * shown));
            var panel = new Rect(70, 96, W - 140, H - 176);

            Func<Vector3, Vector2> toPanel = world => new Vector2(
                panel.width * 0.5f + (world.x - mapCenter.x) * mapZoom,
                panel.height * 0.5f - (world.z - mapCenter.y) * mapZoom);

            // Frame: a shadow, a dark mount and a thin pale line, like a print under glass.
            Fill(new Rect(panel.x - 10, panel.y - 4, panel.width + 26, panel.height + 26), new Color(0, 0, 0, 0.5f));
            Fill(new Rect(panel.x - 8, panel.y - 8, panel.width + 16, panel.height + 16), new Color(0.11f, 0.115f, 0.12f, 1f));
            Fill(new Rect(panel.x - 2, panel.y - 2, panel.width + 4, panel.height + 4), new Color(0.72f, 0.71f, 0.66f, 0.85f));

            var w = townMap.World;
            var topLeft = toPanel(new Vector3(w.xMin, 0, w.yMax));
            var bottomRight = toPanel(new Vector3(w.xMax, 0, w.yMin));

            GUI.BeginGroup(panel);
            Fill(new Rect(0, 0, panel.width, panel.height), new Color(0.10f, 0.11f, 0.12f, 1f));
            GUI.DrawTexture(Rect.MinMaxRect(topLeft.x, topLeft.y, bottomRight.x, bottomRight.y), townMap.Texture);

            var streetStyle = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold, wordWrap = false };
            var areaStyle = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 17, fontStyle = FontStyle.Italic };
            var placeStyle = new GUIStyle(smallStyle) { alignment = TextAnchor.UpperCenter, fontSize = 14 };
            foreach (var label in townMap.Labels)
            {
                var p = toPanel(new Vector3(label.At.x, 0, label.At.y));
                if (p.x < -200 || p.y < -50 || p.x > panel.width + 200 || p.y > panel.height + 50) continue;
                if (label.Kind == 0) Outlined(new Rect(p.x - 150, p.y - 12, 300, 24), label.Text.ToUpperInvariant(), streetStyle, new Color(0.95f, 0.94f, 0.9f, 0.85f));
                else if (label.Kind == 1) Outlined(new Rect(p.x - 120, p.y - 30, 240, 60), label.Text, areaStyle, new Color(0.80f, 0.86f, 0.78f, 0.8f));
                else if (mapZoom >= 1.8f) Outlined(new Rect(p.x - 90, p.y - 8, 180, 40), label.Text, placeStyle, new Color(0.97f, 0.88f, 0.68f, 0.95f));
            }

            var letter = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold };
            var tag = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleLeft, fontSize = 16, fontStyle = FontStyle.Bold, wordWrap = false };
            foreach (var m in MapMarkers())
            {
                var p = toPanel(m.At);
                float tw = tag.CalcSize(new GUIContent(m.Label)).x;
                var plate = new Rect(p.x + 12, p.y - 13, tw + 22, 26);
                Fill(plate, new Color(0.05f, 0.055f, 0.06f, 0.85f * m.Color.a));
                Fill(new Rect(plate.x, plate.y, 3, plate.height), m.Color);
                GUI.Label(new Rect(plate.x + 12, plate.y, tw + 10, plate.height), m.Label, tag);
                Pin(p, m, letter, 26f);
            }
            var you = toPanel(Player.transform.position);
            GUI.EndGroup();

            // You, with a slow pulse. Drawn outside the group, so it sits on the frame when you are off the edge.
            var at = new Vector2(Mathf.Clamp(you.x, 14, panel.width - 14), Mathf.Clamp(you.y, 14, panel.height - 14)) + panel.position;
            float pulse = Mathf.Repeat(Time.unscaledTime * 0.8f, 1f);
            float ring = 24f + 40f * pulse;
            Tinted(new Rect(at.x - ring * 0.5f, at.y - ring * 0.5f, ring, ring), ringTexture, new Color(1, 1, 1, 0.6f * (1f - pulse)));
            Tinted(new Rect(at.x - 18, at.y - 18, 36, 36), discTexture, new Color(0, 0, 0, 0.4f));
            DrawArrow(at, Player.transform.eulerAngles.y, 36f);

            // Title and the time.
            var title = new GUIStyle(smallStyle) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerLeft, wordWrap = false };
            string name = (string.IsNullOrEmpty(townMap.Layout.Name) ? "Map" : townMap.Layout.Name).ToUpperInvariant();
            Outlined(new Rect(panel.x - 4, 20, 800, 52), name, title, MapInk);
            float nameW = title.CalcSize(new GUIContent(name)).x;
            Outlined(new Rect(panel.x + nameW + 14, 30, 600, 38), Session.Clock.Weekday + "  " + TimeUtil.FormatHm(Session.Clock.MinuteOfDay) + "    Day " + Session.Clock.Day + " of November",
                new GUIStyle(smallStyle) { fontSize = 19, alignment = TextAnchor.LowerLeft, wordWrap = false }, new Color(1, 1, 1, 0.6f));

            // Key.
            var legend = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleLeft, fontSize = 17, wordWrap = false };
            float lx = panel.xMax - 560f, ly = 46f;
            LegendItem(ref lx, ly, "You", Color.white, null, legend, true);
            LegendItem(ref lx, ly, "Home", HomeColor, "H", legend, false);
            LegendItem(ref lx, ly, "Work", WorkColor, "W", legend, false);
            LegendItem(ref lx, ly, "Plans", SubtitleYellow, "", legend, false);
            LegendItem(ref lx, ly, "Open to all", new Color(0.62f, 0.52f, 0.38f), null, legend, false);

            // Scale bar, bottom left inside the frame, and north, top right.
            float bar = 100f * mapZoom;
            var barAt = new Vector2(panel.x + 24, panel.yMax - 28);
            Fill(new Rect(barAt.x - 1, barAt.y - 1, bar + 2, 8), new Color(0, 0, 0, 0.7f));
            Fill(new Rect(barAt.x, barAt.y, bar * 0.5f, 6), MapInk);
            Fill(new Rect(barAt.x + bar * 0.5f, barAt.y, bar * 0.5f, 6), new Color(0.35f, 0.35f, 0.35f));
            Outlined(new Rect(barAt.x, barAt.y - 26, 300, 22), "100 m, about a minute on foot", new GUIStyle(smallStyle) { fontSize = 15 }, new Color(1, 1, 1, 0.8f));
            var north = new Vector2(panel.xMax - 40, panel.y + 44);
            Tinted(new Rect(north.x - 22, north.y - 22, 44, 44), discTexture, new Color(0.06f, 0.065f, 0.07f, 0.85f));
            Outlined(new Rect(north.x - 20, north.y - 16, 40, 32), "N", new GUIStyle(smallStyle) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }, SubtitleYellow);

            Outlined(new Rect(panel.x, panel.yMax + 22, panel.width, 30),
                "WASD or drag   Move        Wheel or Q E   Zoom        Space   Back to you        M or Esc   Close",
                new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 18 }, new Color(1, 1, 1, 0.6f));
        }

        void LegendItem(ref float x, float y, string text, Color color, string letter, GUIStyle style, bool arrow)
        {
            if (arrow) Pin(new Vector2(x + 11, y), new MapMarker { Color = color, Letter = "" }, style, 16f);
            else if (letter == null) { Fill(new Rect(x + 2, y - 9, 18, 18), new Color(0, 0, 0, 0.8f)); Fill(new Rect(x + 4, y - 7, 14, 14), color); }
            else Pin(new Vector2(x + 11, y), new MapMarker { Color = color, Letter = letter }, new GUIStyle(style) { alignment = TextAnchor.MiddleCenter, fontSize = 12, fontStyle = FontStyle.Bold }, 20f);
            Outlined(new Rect(x + 28, y - 13, 200, 26), text, style, new Color(1, 1, 1, 0.8f));
            x += 34f + style.CalcSize(new GUIContent(text)).x + 18f;
        }

        // ---- Pieces ----

        void Tinted(Rect r, Texture t, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, t);
            GUI.color = old;
        }

        /// <summary>A round mark with a letter, a dark ring and a soft shadow.</summary>
        void Pin(Vector2 p, MapMarker m, GUIStyle letter, float size)
        {
            Tinted(new Rect(p.x - size * 0.5f + 2, p.y - size * 0.5f + 3, size, size), discTexture, new Color(0, 0, 0, 0.5f * m.Color.a));
            Tinted(new Rect(p.x - size * 0.5f - 2, p.y - size * 0.5f - 2, size + 4, size + 4), discTexture, new Color(0.06f, 0.06f, 0.06f, 0.95f * m.Color.a));
            Tinted(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), discTexture, m.Color);
            if (string.IsNullOrEmpty(m.Letter)) return;
            var old = GUI.color;
            GUI.color = new Color(0.08f, 0.08f, 0.08f, m.Color.a);
            GUI.Label(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), m.Letter, letter);
            GUI.color = old;
        }

        /// <summary>An arrowhead pointing at a heading on screen, 0 up, clockwise in degrees.</summary>
        void DrawArrow(Vector2 at, float degrees, float size)
        {
            if (Event.current.type == EventType.Repaint && !Mathf.Approximately(arrowDrawnAt, degrees))
            {
                arrowDrawnAt = degrees;
                float a = degrees * Mathf.Deg2Rad, cos = Mathf.Cos(a), sin = Mathf.Sin(a);
                float half = ArrowSize * 0.5f;
                // Tip, right back corner, notch, left back corner, in arrow space (y up).
                var shape = new[] { new Vector2(0, 0.92f), new Vector2(0.62f, -0.7f), new Vector2(0, -0.35f), new Vector2(-0.62f, -0.7f) };
                const int samples = 3;   // a few samples a pixel, for smooth edges
                for (int j = 0; j < ArrowSize; j++)
                    for (int i = 0; i < ArrowSize; i++)
                    {
                        float body = 0f, outline = 0f, lit = 0f;
                        for (int sy = 0; sy < samples; sy++)
                            for (int sx = 0; sx < samples; sx++)
                            {
                                // Turn the sample back into arrow space.
                                float x = (i + (sx + 0.5f) / samples - half) / half, y = (j + (sy + 0.5f) / samples - half) / half;
                                var q = new Vector2(x * cos - y * sin, x * sin + y * cos);
                                if (InArrow(q, shape, 1f)) { body += 1f; if (q.x < 0) lit += 1f; }
                                else if (InArrow(q, shape, 1.3f)) outline += 1f;
                            }
                        float n = samples * samples;
                        // The left half a shade brighter than the right, so the arrow has a ridge.
                        float shade = body > 0 ? Mathf.Lerp(0.82f, 1f, lit / body) : 0f;
                        var c = Color.Lerp(new Color(0.05f, 0.05f, 0.05f), new Color(shade, shade, shade * 0.97f), body / Mathf.Max(0.001f, body + outline));
                        c.a = (body + outline * 0.9f) / n;
                        arrowPixels[j * ArrowSize + i] = c;
                    }
                arrowTexture.SetPixels32(arrowPixels);
                arrowTexture.Apply(false, false);
            }
            GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), arrowTexture);
        }

        /// <summary>Inside the arrow, scaled about its middle. The arrow is two triangles either side of the spine.</summary>
        static bool InArrow(Vector2 q, Vector2[] s, float grow)
        {
            q /= grow * 0.74f;
            return InTriangle(q, s[0], s[1], s[2]) || InTriangle(q, s[0], s[2], s[3]);
        }

        static bool InTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Cross(p, a, b), d2 = Cross(p, b, c), d3 = Cross(p, c, a);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        static float Cross(Vector2 p, Vector2 a, Vector2 b) { return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x); }
    }
}
