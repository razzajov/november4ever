using System;
using System.Collections.Generic;
using System.IO;
using NovemberForever.Town;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>
    /// Finding your way: a small round map in the bottom-left corner that turns with the camera,
    /// and the whole town on M. Both are drawn from the town layout data, never from the 3D scene.
    /// They mark you, home, work and any plans you have made with someone. Nobody else is shown:
    /// finding a person is still up to you.
    /// </summary>
    public sealed partial class GameRoot
    {
        TownMap townMap;
        Texture2D miniTexture, arrowTexture;
        Color32[] miniPixels, arrowPixels;
        float arrowDrawnAt = float.NaN;

        public bool MapOpen { get; private set; }
        Vector2 mapCenter;
        float mapZoom = 2f;   // canvas pixels per metre

        const int MiniSize = 256;          // texture pixels across
        const float MiniRadius = 118f;     // canvas pixels
        const float MiniMetres = 80f;      // metres from the centre to the rim
        const int ArrowSize = 48;

        static readonly Color HomeColor = new Color(0.62f, 0.80f, 0.95f);
        static readonly Color WorkColor = new Color(0.95f, 0.62f, 0.45f);
        static readonly Color PlayerColor = Color.white;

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
                townMap = new TownMap(layout);
                miniTexture = new Texture2D(MiniSize, MiniSize, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "Minimap" };
                miniPixels = new Color32[MiniSize * MiniSize];
                arrowTexture = new Texture2D(ArrowSize, ArrowSize, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "MapArrow" };
                arrowPixels = new Color32[ArrowSize * ArrowSize];
            }
            catch (Exception e)
            {
                Debug.LogWarning("[map] Could not draw the town map: " + e.Message);
                townMap = null;
            }
        }

        // ---- Keys ----

        public void OpenMap()
        {
            if (townMap == null || Partner != null || sleeping) return;
            MapOpen = true;
            mapCenter = new Vector2(Player.transform.position.x, Player.transform.position.z);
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
                if (mouse.leftButton.isPressed) mapCenter += new Vector2(-mouse.delta.ReadValue().x, -mouse.delta.ReadValue().y) / (mapZoom * Screen.height / 1080f);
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
            if (Session.Player != null && !string.IsNullOrEmpty(Session.Player.Home) && HasAnchor(Session.Player.Home))
                list.Add(new MapMarker { At = AnchorPosition(Session.Player.Home), Color = HomeColor, Letter = "H", Label = "Home" });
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
                    if (plan.Day != clock.Day) c.a = 0.55f;
                    list.Add(new MapMarker
                    {
                        At = AnchorPosition(plan.Place), Color = c, Letter = string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1),
                        Label = name + ", " + when + " " + TimeUtil.FormatHm(plan.Minute),
                    });
                }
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
            var center = new Vector2(40f + MiniRadius, H - 70f - MiniRadius);
            float yaw = Player.Yaw * Mathf.Deg2Rad;
            var forward = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
            var right = new Vector2(Mathf.Cos(yaw), -Mathf.Sin(yaw));
            var here = new Vector2(Player.transform.position.x, Player.transform.position.z);

            if (Event.current.type == EventType.Repaint) PaintMinimap(here, forward, right);
            GUI.DrawTexture(new Rect(center.x - MiniRadius, center.y - MiniRadius, MiniRadius * 2f, MiniRadius * 2f), miniTexture);

            float scale = MiniRadius / MiniMetres;
            var letter = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 14, fontStyle = FontStyle.Bold };
            foreach (var m in MapMarkers())
            {
                var o = new Vector2(m.At.x, m.At.z) - here;
                var p = new Vector2(Vector2.Dot(o, right), -Vector2.Dot(o, forward)) * scale;
                // Off the map: pinned to the rim, pointing the way.
                float rim = MiniRadius - 11f;
                if (p.magnitude > rim) p = p.normalized * rim;
                DrawMarker(center + p, m, letter, 18f);
            }

            // North on the rim.
            var north = new Vector2(-Mathf.Sin(yaw), -Mathf.Cos(yaw)) * (MiniRadius - 1f) + center;
            Outlined(new Rect(north.x - 20, north.y - 14, 40, 28), "N", new GUIStyle(letter) { fontSize = 17 }, new Color(1, 1, 1, 0.85f));

            // You, in the middle, facing the way your body faces.
            DrawArrow(center, Player.transform.eulerAngles.y - Player.Yaw, 30f);

            var under = new GUIStyle(smallStyle) { alignment = TextAnchor.UpperCenter, fontSize = 19 };
            string street = townMap.StreetAt(Player.transform.position);
            float y = center.y + MiniRadius + 6f;
            if (street != null) Outlined(new Rect(center.x - 160, y, 320, 26), street, under, new Color(1, 1, 1, 0.85f));
            Outlined(new Rect(center.x - 160, y + 24, 320, 24), "M   Map", new GUIStyle(under) { fontSize = 16 }, new Color(1, 1, 1, 0.5f));
        }

        void PaintMinimap(Vector2 here, Vector2 forward, Vector2 right)
        {
            float half = MiniSize * 0.5f;
            float metresPerPixel = MiniMetres / half;
            var clear = new Color32(0, 0, 0, 0);
            var rimColor = new Color32(12, 12, 12, 230);
            for (int j = 0; j < MiniSize; j++)
            {
                float dy = j + 0.5f - half;           // texture rows run bottom to top
                for (int i = 0; i < MiniSize; i++)
                {
                    float dx = i + 0.5f - half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    int k = j * MiniSize + i;
                    if (r > half) { miniPixels[k] = clear; continue; }
                    if (r > half - 4f) { miniPixels[k] = rimColor; continue; }
                    float mx = dx * metresPerPixel, my = dy * metresPerPixel;
                    var c = townMap.Sample(here.x + right.x * mx + forward.x * my, here.y + right.y * mx + forward.y * my);
                    c.a = 225;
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
            Fill(new Rect(0, 0, W, H), new Color(0.04f, 0.04f, 0.045f, 0.92f));
            var panel = new Rect(60, 70, W - 120, H - 170);
            Fill(new Rect(panel.x - 3, panel.y - 3, panel.width + 6, panel.height + 6), new Color(0, 0, 0, 0.9f));

            Func<Vector3, Vector2> toPanel = world => new Vector2(
                panel.width * 0.5f + (world.x - mapCenter.x) * mapZoom,
                panel.height * 0.5f - (world.z - mapCenter.y) * mapZoom);

            var w = townMap.World;
            var topLeft = toPanel(new Vector3(w.xMin, 0, w.yMax));
            var bottomRight = toPanel(new Vector3(w.xMax, 0, w.yMin));

            GUI.BeginGroup(panel);
            GUI.DrawTexture(Rect.MinMaxRect(topLeft.x, topLeft.y, bottomRight.x, bottomRight.y), townMap.Texture);

            var streetStyle = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 17, fontStyle = FontStyle.Bold, wordWrap = false };
            var areaStyle = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 16, fontStyle = FontStyle.Italic };
            var placeStyle = new GUIStyle(smallStyle) { alignment = TextAnchor.UpperCenter, fontSize = 15 };
            foreach (var label in townMap.Labels)
            {
                var p = toPanel(new Vector3(label.At.x, 0, label.At.y));
                if (p.x < -200 || p.y < -50 || p.x > panel.width + 200 || p.y > panel.height + 50) continue;
                if (label.Kind == 0) Outlined(new Rect(p.x - 150, p.y - 13, 300, 26), label.Text, streetStyle, new Color(1, 1, 1, 0.9f));
                else if (label.Kind == 1) Outlined(new Rect(p.x - 110, p.y - 30, 220, 60), label.Text, areaStyle, new Color(0.82f, 0.86f, 0.8f, 0.8f));
                else if (mapZoom >= 1.8f) Outlined(new Rect(p.x - 90, p.y - 9, 180, 44), label.Text, placeStyle, new Color(0.95f, 0.88f, 0.72f, 0.9f));
            }

            var letter = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold };
            var markLabel = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleLeft, fontSize = 17, fontStyle = FontStyle.Bold, wordWrap = false };
            foreach (var m in MapMarkers())
            {
                var p = toPanel(m.At);
                DrawMarker(p, m, letter, 22f);
                Outlined(new Rect(p.x + 16, p.y - 13, 360, 26), m.Label, markLabel, m.Color);
            }
            var you = toPanel(Player.transform.position);
            GUI.EndGroup();

            // You. Drawn outside the group, so it sits on the frame when you are off the edge.
            var at = new Vector2(Mathf.Clamp(you.x, 12, panel.width - 12), Mathf.Clamp(you.y, 12, panel.height - 12)) + panel.position;
            DrawArrow(at, Player.transform.eulerAngles.y, 34f);

            var title = new GUIStyle(smallStyle) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            Outlined(new Rect(panel.x, 18, 800, 44), string.IsNullOrEmpty(townMap.Layout.Name) ? "Map" : townMap.Layout.Name, title, Color.white);
            Outlined(new Rect(panel.x, panel.yMax + 18, panel.width, 30),
                "WASD or drag   Move      Mouse wheel or Q E   Zoom      Space   Back to you      M or Esc   Close",
                new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter }, new Color(1, 1, 1, 0.7f));
            var legend = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleRight, fontSize = 18 };
            Outlined(new Rect(W - 860, 18, 800, 44), "H  Home      W  Work      Yellow  Plans you have made", legend, new Color(1, 1, 1, 0.75f));
        }

        // ---- Pieces ----

        void DrawMarker(Vector2 p, MapMarker m, GUIStyle letter, float size)
        {
            var box = new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size);
            Fill(new Rect(box.x - 2, box.y - 2, box.width + 4, box.height + 4), new Color(0, 0, 0, 0.85f * m.Color.a));
            Fill(box, m.Color);
            var old = GUI.color;
            GUI.color = new Color(0.08f, 0.08f, 0.08f, m.Color.a);
            GUI.Label(box, m.Letter, letter);
            GUI.color = old;
        }

        /// <summary>An arrowhead pointing at a heading on screen, 0 up, clockwise in degrees.</summary>
        void DrawArrow(Vector2 at, float degrees, float size)
        {
            if (Event.current.type == EventType.Repaint && !Mathf.Approximately(arrowDrawnAt, degrees))
            {
                arrowDrawnAt = degrees;
                float a = degrees * Mathf.Deg2Rad;
                float half = ArrowSize * 0.5f;
                // Tip, right back corner, notch, left back corner, in arrow space (y up).
                var shape = new[] { new Vector2(0, 0.92f), new Vector2(0.62f, -0.7f), new Vector2(0, -0.35f), new Vector2(-0.62f, -0.7f) };
                for (int j = 0; j < ArrowSize; j++)
                    for (int i = 0; i < ArrowSize; i++)
                    {
                        // Turn the pixel back into arrow space.
                        float x = (i + 0.5f - half) / half, y = (j + 0.5f - half) / half;
                        float ax = x * Mathf.Cos(a) - y * Mathf.Sin(a);
                        float ay = x * Mathf.Sin(a) + y * Mathf.Cos(a);
                        var q = new Vector2(ax, ay);
                        byte alpha = 0;
                        Color32 c = PlayerColor;
                        if (Inside(q, shape, 1f)) alpha = 255;
                        else if (Inside(q, shape, 1.28f)) { c = new Color32(0, 0, 0, 255); alpha = 230; }
                        c.a = alpha;
                        arrowPixels[j * ArrowSize + i] = c;
                    }
                arrowTexture.SetPixels32(arrowPixels);
                arrowTexture.Apply(false, false);
            }
            GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), arrowTexture);
        }

        /// <summary>Inside the arrow, scaled about its middle. The arrow is two triangles either side of the spine.</summary>
        static bool Inside(Vector2 q, Vector2[] s, float grow)
        {
            q /= grow * 0.78f;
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
