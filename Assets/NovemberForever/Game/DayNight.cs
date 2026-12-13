using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Turns the clock into light. Fog, sky, ambient and the overcast sun follow daylight.json; at
    /// dusk the sodium street lamps strike one by one, windows glow, and rooms keep their lights on
    /// while they are open. Only the nearest lamps cast real light; every lamp gets a haze in the
    /// fog and a pool on the pavement, which costs next to nothing. All numbers come from the data.
    /// </summary>
    public sealed class DayNight : MonoBehaviour
    {
        /// <summary>Times F6 steps through, to look at the town at another hour without moving the clock.</summary>
        static readonly string[] PreviewTimes = { "07:15", "12:00", "16:50", "17:30", "20:00", "02:00" };

        System.Func<double> clock;
        Daylight daylight;
        Camera cam;
        Light sun;
        Material sky;
        int preview = -1;

        sealed class Lamp
        {
            public Vector3 Head;
            public int Seed;
            public float Level;
            public Renderer Haze, Core, Pool;
        }

        sealed class Room
        {
            public string Id;
            public Light Light;
            public float Level;
        }

        sealed class Glass
        {
            public Material Material;
            public Texture EmissionMap;
            public Color Emission;
            public bool HadEmission;
            public float Threshold;
            public bool Fitting;
        }

        readonly List<Lamp> lamps = new List<Lamp>();
        readonly List<Light> lampLights = new List<Light>();
        readonly List<Room> rooms = new List<Room>();
        readonly List<Glass> glass = new List<Glass>();
        readonly List<Decal> decals = new List<Decal>();

        sealed class Decal
        {
            public Material Material;
            public Color Day;
        }
        MaterialPropertyBlock block;
        Transform holder;
        InteriorLighting interiors;
        float nextPick;

        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        static readonly Color WindowWarm = new Color(1.0f, 0.74f, 0.45f);

        /// <summary>Lights the scene already loaded. <paramref name="minuteOfDay"/> is read every frame.</summary>
        public void Init(Daylight data, System.Func<double> minuteOfDay, Camera camera, Transform anchors)
        {
            clock = minuteOfDay;
            cam = camera;
            daylight = data;
            if (daylight == null) { Debug.Log("[light] No daylight.json: the town stays at its fixed overcast light."); enabled = false; return; }
            block = new MaterialPropertyBlock();
            holder = new GameObject("NightLights").transform;

            sun = RenderSettings.sun;
            if (sun == null)
            {
                foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                    if (l.type == LightType.Directional) { sun = l; break; }
            }
            if (sun == null)
            {
                sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.shadows = LightShadows.None;
                RenderSettings.sun = sun;
            }
            sky = RenderSettings.skybox;
            if (sky != null && !sky.HasProperty("_Horizon")) sky = null;

            BuildLamps();
            if (anchors != null) interiors = new InteriorLighting(daylight, anchors.root, holder);
            if (anchors != null) BuildRooms(anchors);
            FindGlass(anchors != null ? anchors.root : null);
            Debug.Log("[light] " + lamps.Count + " street lamps, " + (interiors != null ? interiors.RoomCount + " rooms with " + interiors.LightCount + " interior lights, " : "") + rooms.Count + " plain lit rooms, " + glass.Count + " window materials, " + decals.Count + " painted signs.");
            Apply(true);
        }

        /// <summary>Steps the preview to the next hour, or back to the clock. Returns what to tell the player.</summary>
        public string CyclePreview()
        {
            preview++;
            if (preview >= PreviewTimes.Length) { preview = -1; return "Light follows the clock again"; }
            return "Light preview: " + PreviewTimes[preview] + " (F6 for the next, the clock is not moved)";
        }

        double Minute()
        {
            if (preview >= 0) return TimeUtil.ParseHm(PreviewTimes[preview]);
            return clock != null ? clock() : 12 * 60;
        }

        void LateUpdate() { Apply(false); }

        /// <summary>Applies the light for a time at once, with no fades: for pictures taken from the editor.</summary>
        public void ApplyAt(double minuteOfDay)
        {
            var keep = clock;
            clock = () => minuteOfDay;
            int keepPreview = preview;
            preview = -1;
            Apply(true);
            clock = keep;
            preview = keepPreview;
        }

        /// <summary>False while the town has no power (the ice storm): no street lamps, no lit windows, no room lights.</summary>
        public bool PowerOn = true;
        float power = 1f;

        void Apply(bool first)
        {
            double minute = Minute();
            var s = daylight.At(minute);
            // The lights go at once and come back over a second or two, like the real thing.
            float wantPower = PowerOn ? 1f : 0f;
            power = first || wantPower < power ? wantPower : Mathf.MoveTowards(power, wantPower, Time.unscaledDeltaTime * 0.7f);
            if (interiors != null) interiors.PowerOn = PowerOn;

            Color fog = Rgb(s.Fog), skyTop = Rgb(s.Sky), ambient = Rgb(s.Ambient);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fog;
            RenderSettings.fogDensity = s.FogDensity;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            if (sky != null) { sky.SetColor("_Horizon", fog); sky.SetColor("_Zenith", skyTop); }
            if (cam != null) cam.backgroundColor = fog;

            if (interiors != null)
            {
                // Indoors the sky is not the ambient: the room's own light is, with a share of the day at the windows.
                interiors.Update(minute, s, cam != null ? cam.transform.position : Vector3.zero, first);
                float w = interiors.Inside;
                if (w > 0f)
                {
                    RenderSettings.ambientLight = Color.Lerp(ambient, interiors.InsideAmbient(ambient), w);
                    RenderSettings.fogDensity = s.FogDensity * Mathf.Lerp(1f, 0.15f, w);
                }
            }

            sun.color = Rgb(s.Sun);
            sun.intensity = s.SunIntensity;
            sun.shadows = LightShadows.None;
            sun.transform.rotation = Quaternion.Euler(s.SunHeight, s.SunHeading + 180f, 0f);

            UpdateLamps(minute, first);
            UpdateRooms(minute, s.Rooms * power, first);
            UpdateGlass(s.Windows * power, s.Rooms * power);
            UpdateDecals(ambient);
        }

        // ---- Street lamps --------------------------------------------------------------------

        void BuildLamps()
        {
            var markers = GameObject.Find("Streetlights");
            if (markers == null) return;
            var head = new Vector3(daylight.Lamps.Head[0], daylight.Lamps.Head[1], daylight.Lamps.Head[2]);
            var glowMat = Resources.Load<Material>("NightGlow");
            Material haze = GlowMaterial(glowMat, 2.6f, 1f, 0.65f);
            Material core = GlowMaterial(glowMat, 1.4f, 1f, 0.85f);
            Material pool = GlowMaterial(glowMat, 1.7f, 0f, 0f);

            foreach (Transform m in markers.transform)
            {
                var lamp = new Lamp { Head = m.TransformPoint(head) };
                lamp.Seed = Mathf.RoundToInt(lamp.Head.x * 13.1f) * 7919 + Mathf.RoundToInt(lamp.Head.z * 7.7f);
                lamp.Haze = Quad("Haze", haze, lamp.Head + Vector3.down * 0.25f, Quaternion.identity, 4.2f);
                lamp.Core = Quad("Core", core, lamp.Head + Vector3.down * 0.1f, Quaternion.identity, 0.9f);
                RaycastHit hit;
                float groundY = m.position.y;
                if (Physics.Raycast(lamp.Head + Vector3.down * 0.5f, Vector3.down, out hit, 12f, ~0, QueryTriggerInteraction.Ignore)) groundY = hit.point.y;
                lamp.Pool = Quad("Pool", pool, new Vector3(lamp.Head.x, groundY + 0.05f, lamp.Head.z), Quaternion.Euler(90f, 0f, 0f), 11f);
                lamps.Add(lamp);
            }

            for (int i = 0; i < Mathf.Max(0, daylight.Lamps.Nearest); i++)
            {
                var l = new GameObject("LampLight").AddComponent<Light>();
                l.transform.SetParent(holder, false);
                l.type = LightType.Point;
                l.shadows = LightShadows.None;
                l.range = daylight.Lamps.Range;
                l.enabled = false;
                lampLights.Add(l);
            }
        }

        static Material GlowMaterial(Material template, float falloff, float billboard, float fogKeep)
        {
            Material m;
            if (template != null) m = new Material(template);
            else
            {
                var shader = Shader.Find("NovemberForever/NightGlow");
                if (shader == null) return null;
                m = new Material(shader);
            }
            m.SetFloat("_Falloff", falloff);
            m.SetFloat("_Billboard", billboard);
            m.SetFloat("_FogKeep", fogKeep);
            m.hideFlags = HideFlags.DontSave;
            return m;
        }

        Renderer Quad(string name, Material material, Vector3 at, Quaternion rotation, float size)
        {
            if (material == null) return null;
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            DestroyImmediate(q.GetComponent<Collider>());
            q.name = name;
            q.transform.SetParent(holder, false);
            q.transform.position = at;
            q.transform.rotation = rotation;
            q.transform.localScale = Vector3.one * size;
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.enabled = false;
            return r;
        }

        void UpdateLamps(double minute, bool first)
        {
            if (lamps.Count == 0) return;
            foreach (var lamp in lamps)
            {
                float level = daylight.LampLevel(minute, lamp.Seed) * power;
                bool changed = first || Mathf.Abs(level - lamp.Level) > 0.002f;
                lamp.Level = level;
                if (!changed) continue;
                var c = Rgb(daylight.LampColor(level));
                SetGlow(lamp.Haze, c * (0.55f * level));
                SetGlow(lamp.Core, c * (1.6f * level));
                SetGlow(lamp.Pool, c * (0.32f * level));
            }

            // The nearest lit lamps get the real lights. Re-picked a few times a second, not every frame.
            if (!first && Time.unscaledTime < nextPick) { RefreshLampLights(); return; }
            nextPick = Time.unscaledTime + 0.3f;
            Vector3 from = cam != null ? cam.transform.position : Vector3.zero;
            lamps.Sort((a, b) => (a.Head - from).sqrMagnitude.CompareTo((b.Head - from).sqrMagnitude));
            for (int i = 0; i < lampLights.Count; i++)
            {
                var l = lampLights[i];
                if (i >= lamps.Count || lamps[i].Level <= 0f) { l.enabled = false; continue; }
                l.transform.position = lamps[i].Head + Vector3.down * 0.35f;
            }
            RefreshLampLights();
        }

        void RefreshLampLights()
        {
            for (int i = 0; i < lampLights.Count; i++)
            {
                var l = lampLights[i];
                if (i >= lamps.Count || lamps[i].Level <= 0f) { l.enabled = false; continue; }
                l.enabled = true;
                l.color = Rgb(daylight.LampColor(lamps[i].Level));
                l.intensity = daylight.Lamps.Intensity * lamps[i].Level;
            }
        }

        void SetGlow(Renderer r, Color c)
        {
            if (r == null) return;
            bool on = c.maxColorComponent > 0.001f;
            r.enabled = on;
            if (!on) return;
            block.SetColor(ColorId, c);
            r.SetPropertyBlock(block);
        }

        // ---- Rooms ---------------------------------------------------------------------------

        void BuildRooms(Transform anchors)
        {
            foreach (Transform a in anchors)
            {
                if (!a.name.EndsWith("_inside")) continue;
                string id = a.name.Substring(0, a.name.Length - "_inside".Length);
                if (interiors != null && interiors.Has(id)) continue;      // lit fitting by fitting instead
                var door = anchors.Find(id + "_door");
                // The inside anchor stands near the back wall and the door anchor on the pavement, so halfway is mid-room.
                Vector3 at = door != null ? Vector3.Lerp(a.position, new Vector3(door.position.x, a.position.y, door.position.z), 0.45f) : a.position;
                var l = new GameObject("RoomLight_" + id).AddComponent<Light>();
                l.transform.SetParent(holder, false);
                l.transform.position = at + Vector3.up * daylight.Rooms.Height;
                l.type = LightType.Point;
                l.shadows = LightShadows.None;
                l.range = daylight.Rooms.Range;
                l.color = Rgb(daylight.Rooms.Color);
                l.enabled = false;
                rooms.Add(new Room { Id = id, Light = l });
            }
        }

        void UpdateRooms(double minute, float strength, bool first)
        {
            float step = first ? 1f : Mathf.Clamp01(Time.unscaledDeltaTime * 3f);
            foreach (var r in rooms)
            {
                float target = daylight.RoomOpen(r.Id, minute) ? 1f : 0f;
                r.Level = Mathf.MoveTowards(r.Level, target, step);
                float intensity = daylight.Rooms.Intensity * strength * r.Level;
                r.Light.enabled = intensity > 0.01f;
                r.Light.intensity = intensity;
            }
        }

        // ---- Windows -------------------------------------------------------------------------

        /// <summary>
        /// Window and shop-front pictures, and the light fittings inside rooms. Each window picture is
        /// one shared material, so each gets its own point in the evening at which it lights: as the
        /// night goes on the town's windows go dark a few kinds at a time rather than all at once.
        /// </summary>
        void FindGlass(Transform town)
        {
            var seen = new HashSet<Material>();
            // The town built outside play mode is hidden from FindObjectsByType, so walk it directly too.
            var all = new List<Renderer>(FindObjectsByType<Renderer>(FindObjectsSortMode.None));
            if (town != null) all.AddRange(town.GetComponentsInChildren<Renderer>(true));
            foreach (var r in all)
            {
                if (r == null || r.transform.IsChildOf(holder)) continue;
                foreach (var m in r.sharedMaterials)
                {
                    if (m == null || !seen.Add(m)) continue;
                    string n = m.name;
                    // Unlit pictures that are not lights (faded painted ads, chain-link, the daylight through a home's
                    // window seen from inside) would glow in the dark:
                    // they are dimmed with the light instead. Shop signs and neon keep glowing like lit signs.
                    if (m.shader != null && m.shader.name == "Town/Decal" && (n.Contains("ghost_") || n.Contains("chainlink") || n.Contains("home_pane_")) && m.HasProperty(ColorId))
                    {
                        decals.Add(new Decal { Material = m, Day = m.GetColor(ColorId) });
                        continue;
                    }
                    if (!m.HasProperty(EmissionId)) continue;
                    bool fitting = n == "Town_light";
                    if (!fitting && n.IndexOf("win_", System.StringComparison.Ordinal) < 0 && n.IndexOf("shop_", System.StringComparison.Ordinal) < 0) continue;
                    // Empty shops and boarded windows stay dark.
                    if (n.Contains("vacant") || n.Contains("board") || n.Contains("plywood")) continue;
                    var kept = new Glass
                    {
                        HadEmission = m.IsKeywordEnabled("_EMISSION"),
                        Emission = m.GetColor(EmissionId),
                        EmissionMap = m.HasProperty("_EmissionMap") ? m.GetTexture("_EmissionMap") : null,
                    };
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                    if (m.HasProperty("_EmissionMap") && m.HasProperty("_BaseMap")) m.SetTexture("_EmissionMap", m.GetTexture("_BaseMap"));
                    if (m.HasProperty("_EmissionMap") && m.HasProperty("_BaseMap")) m.SetTextureScale("_EmissionMap", m.GetTextureScale("_BaseMap"));
                    m.SetColor(EmissionId, Color.black);
                    kept.Material = m;
                    kept.Fitting = fitting;
                    kept.Threshold = fitting ? 0f : 0.05f + 0.9f * (float)Daylight.Jitter(StableHash(n));
                    glass.Add(kept);
                }
            }
        }

        void UpdateGlass(float windows, float rooms)
        {
            foreach (var g in glass)
            {
                Color c;
                if (g.Fitting) c = Color.white * (1.15f * power);      // a lit tube reads blown-out white, day or night
                else
                {
                    // Lit once the evening passes this window's own point, with a short fade.
                    float on = Mathf.Clamp01((windows - g.Threshold) / 0.12f + 0.5f) * Mathf.Clamp01(windows * 4f);
                    c = WindowWarm * (0.6f * on);
                }
                g.Material.SetColor(EmissionId, c);
            }
        }

        /// <summary>Unlit wall pictures take the same share of the light as the ambient does, against full day.</summary>
        void UpdateDecals(Color ambient)
        {
            float dayAmbient = 0.61f;
            float k = Mathf.Clamp01((ambient.r + ambient.g + ambient.b) / 3f / dayAmbient);
            foreach (var d in decals)
            {
                var c = d.Day;
                d.Material.SetColor(ColorId, new Color(c.r * k, c.g * k, c.b * k, c.a));
            }
        }

        void OnEnable() { foreach (var g in glass) if (g.Material != null) g.Material.EnableKeyword("_EMISSION"); }

        void OnDisable() { RestoreGlass(); }

        /// <summary>
        /// Puts every shared material back as it was found. Some are saved assets, so the editor must
        /// call this before it exits or the night's colours would be written into them.
        /// </summary>
        public void RestoreGlass()
        {
            // Window materials are shared with the town: leave them as they were found.
            foreach (var g in glass)
            {
                if (g.Material == null) continue;
                g.Material.SetColor(EmissionId, g.Emission);
                if (g.Material.HasProperty("_EmissionMap")) g.Material.SetTexture("_EmissionMap", g.EmissionMap);
                if (!g.HadEmission) g.Material.DisableKeyword("_EMISSION");
            }
            foreach (var d in decals)
                if (d.Material != null) d.Material.SetColor(ColorId, d.Day);
        }

        /// <summary>The same number for the same name on every run, unlike string.GetHashCode.</summary>
        static int StableHash(string s)
        {
            unchecked
            {
                int h = (int)2166136261;
                foreach (char ch in s) h = (h ^ ch) * 16777619;
                return h;
            }
        }

        static Color Rgb(float[] c) { return new Color(c[0], c[1], c[2], 1f); }
    }
}
