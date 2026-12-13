using System.Collections.Generic;
using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEngine;

namespace NovemberForever.Game
{
    /// <summary>
    /// Lights the rooms people walk into, from the fittings the town recorded in each InteriorRoom.
    /// After real rooms: a laundromat's grid of fluorescent panels lights it evenly and leaves the ceiling
    /// grey, not black; a lit diner at night glares out of its windows onto the pavement (Hopper's
    /// Nighthawks); a bar is low pools of warm light. Per room:
    ///   each fitting is a light of its own kind (a downward cone for panels and pendants, a soft round
    ///   glow for lamps); one soft fill from mid-room stands in for the light bounced off floor and walls;
    ///   each front window lets grey daylight in by day and spills the room's light out at night.
    /// Stepping inside swaps the outdoor ambient for the room's own, so the shaded side of things goes
    /// warm and dim instead of blue-black. No shadows (the 2008 look: flat light, blob shadows), and only
    /// rooms near the camera are lit. Every number comes from daylight.json's rooms.moods.
    /// Other kinds of room only need to record fittings (BuildingBuilder.Fixture or Room.Light).
    /// </summary>
    public sealed class InteriorLighting
    {
        sealed class Fitting
        {
            public LocalLight F;
            public Light Light;
            public float Strength;
            public Color Color;
            public int Seed;
            public bool Flickers;
            public Vector3 Inside, Outside;
            public Quaternion InsideAim, OutsideAim;
        }

        sealed class Lit
        {
            public InteriorRoom Room;
            public Daylight.MoodDef Mood;
            public float Level;
            public bool Near;
            public Vector3 Center;
            public float Radius;
            public Light Fill;
            public readonly List<Fitting> Fittings = new List<Fitting>();
        }

        readonly Daylight daylight;
        readonly List<Lit> rooms = new List<Lit>();
        readonly HashSet<string> ids = new HashSet<string>();
        Lit current;
        float inside;
        float nextNear;

        public int RoomCount { get { return rooms.Count; } }
        public int LightCount { get; private set; }

        /// <summary>0 outdoors, 1 once the camera is well inside a room.</summary>
        public float Inside { get { return inside; } }

        public InteriorLighting(Daylight data, Transform town, Transform holder)
        {
            daylight = data;
            if (town == null) return;
            foreach (var room in town.GetComponentsInChildren<InteriorRoom>(true))
            {
                if (room == null || string.IsNullOrEmpty(room.Id)) continue;
                rooms.Add(Build(room, holder));
                ids.Add(room.Id);
            }
        }

        /// <summary>Whether a place's room is lit here, so the old single room light can stand aside.</summary>
        public bool Has(string placeId) { return placeId != null && ids.Contains(placeId); }

        Lit Build(InteriorRoom room, Transform holder)
        {
            var mood = daylight.Mood(room.Mood);
            var lit = new Lit { Room = room, Mood = mood, Center = room.Center };
            Vector3 size = room.Max - room.Min;
            lit.Radius = 0.5f * new Vector2(size.x, size.z).magnitude;
            var color = Rgb(mood.Color);
            float ceil = room.Ceiling;

            // Fill: low in the middle of the room, so the ceiling and the upper walls pick up the bounce.
            lit.Fill = NewLight(holder, "RoomFill_" + room.Id, LightType.Point);
            lit.Fill.transform.position = room.Center + Vector3.down * (ceil * 0.05f);
            lit.Fill.range = Mathf.Max(size.x, size.z) * 0.8f + 2f;
            lit.Fill.color = Color.Lerp(color, Color.white, 0.3f);

            foreach (var f in room.Fixtures)
            {
                var k = new Fitting { F = f, Seed = Hash(room.Id) ^ (Mathf.RoundToInt(f.Position.x * 31f) * 7919 + Mathf.RoundToInt(f.Position.z * 17f)) };
                var at = room.Point(f);
                var facing = room.Facing(f);
                Light l;
                switch (f.Kind)
                {
                    case "pendant":
                        l = Spot(holder, room.Id, at, Quaternion.LookRotation(Vector3.down, facing), 115f, 55f, 4.2f);
                        k.Strength = mood.Fixture * 0.9f;
                        k.Color = Warm(color, 0.12f);
                        break;
                    case "lamp":
                        l = NewLight(holder, "Lamp_" + room.Id, LightType.Point);
                        l.transform.position = at;
                        l.range = 3.4f;
                        k.Strength = mood.Fixture * 0.3f;
                        k.Color = Warm(color, 0.3f);
                        break;
                    case "strip":
                        l = Spot(holder, room.Id, at, Quaternion.LookRotation(Vector3.down, facing), 125f, 70f, 1.8f);
                        k.Strength = mood.Fixture * 0.25f;
                        k.Color = color;
                        break;
                    case "tv":
                        l = Spot(holder, room.Id, at, Quaternion.LookRotation(facing), 120f, 40f, 4.5f);
                        k.Strength = mood.Fixture * 0.3f;
                        k.Color = new Color(0.62f, 0.72f, 1f);
                        k.Flickers = true;
                        break;
                    case "window":
                        l = Spot(holder, room.Id, at, Quaternion.identity, 120f, 50f, 9f);
                        k.Inside = at;
                        // Daylight comes in high and falls across the floor; at night the room's light leaves
                        // through the glass and lands on the pavement just outside.
                        k.InsideAim = Quaternion.LookRotation(facing + Vector3.down * 0.8f);
                        k.Outside = at - facing * 0.55f + Vector3.down * 0.2f;
                        k.OutsideAim = Quaternion.LookRotation(-facing * 0.5f + Vector3.down);
                        k.Color = color;
                        break;
                    default:      // "ceiling": a panel or tube shining down
                        l = Spot(holder, room.Id, at, Quaternion.LookRotation(Vector3.down, facing), 150f, 85f, ceil + 1.6f);
                        k.Strength = mood.Fixture;
                        k.Color = color;
                        k.Flickers = mood.Flicker > 0f && (k.Seed & 7) == 0;    // one tube in eight is tired
                        break;
                }
                k.Light = l;
                lit.Fittings.Add(k);
            }
            LightCount += lit.Fittings.Count + 1;
            return lit;
        }

        /// <summary>
        /// Sets every room's lights for the moment. <paramref name="snap"/> skips the fades, for pictures.
        /// Call before reading Inside and InsideAmbient.
        /// </summary>
        /// <summary>False while the town has no power: every room goes dark, open or not.</summary>
        public bool PowerOn = true;

        public void Update(double minute, Daylight.Sample s, Vector3 camera, bool snap)
        {
            float dt = snap ? 1f : Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.1f);
            Color outside = Rgb(s.Ambient);
            // How much grey daylight there is to come in at the windows: none at night, all by mid-morning.
            float day = Mathf.Clamp01((Grey(outside) - 0.16f) / 0.4f);
            float dark = 1f - day;
            float t = Time.unscaledTime;

            bool pick = snap || t >= nextNear;
            if (pick) nextNear = t + 0.25f;
            Lit inRoom = null;
            foreach (var r in rooms)
            {
                if (r.Room == null) continue;
                if (pick) r.Near = (r.Center - camera).sqrMagnitude < Sq(daylight.Rooms.LitWithin + r.Radius);
                bool open = PowerOn && daylight.RoomOpen(r.Room.Id, minute) && (!r.Mood.DuskOnly || dark > 0.35f);
                r.Level = snap ? (open ? 1f : 0f) : Mathf.MoveTowards(r.Level, open ? 1f : 0f, dt * 1.5f);
                if (inRoom == null && r.Room.Contains(camera, 0.05f)) inRoom = r;

                if (!r.Near) { Off(r); continue; }
                Set(r.Fill, Rgb(r.Mood.Color), r.Mood.Fill * r.Level);
                foreach (var k in r.Fittings)
                {
                    if (k.F.Kind == "window")
                    {
                        float inDay = r.Mood.Window * day;
                        float spill = r.Mood.Spill * r.Level * dark;
                        bool daytime = inDay >= spill;
                        k.Light.transform.SetPositionAndRotation(daytime ? k.Inside : k.Outside, daytime ? k.InsideAim : k.OutsideAim);
                        k.Light.range = daytime ? 9f : 6f;
                        Set(k.Light, daytime ? Color.Lerp(Rgb(s.Fog), Rgb(s.Sky), 0.5f) : k.Color, daytime ? inDay : spill);
                        continue;
                    }
                    float flick = 1f;
                    if (k.Flickers)
                    {
                        float n = Mathf.PerlinNoise(t * (k.F.Kind == "tv" ? 3f : 7f), (k.Seed & 1023) * 0.37f);
                        flick = k.F.Kind == "tv" ? 0.55f + 0.6f * n : 1f - r.Mood.Flicker * Mathf.Clamp01((n - 0.78f) * 6f);
                    }
                    Set(k.Light, k.Color, k.Strength * r.Level * flick);
                }
            }

            // Stepping through a door: the room's own ambient takes over.
            if (inRoom != null) current = inRoom;
            float target = inRoom != null ? 1f : 0f;
            float rate = daylight.Rooms.StepInSeconds > 0.01f ? dt / daylight.Rooms.StepInSeconds : 1f;
            inside = snap ? target : Mathf.MoveTowards(inside, target, rate);
        }

        /// <summary>The ambient inside the room the camera is in (or last was), against the ambient outdoors.</summary>
        public Color InsideAmbient(Color outside)
        {
            if (current == null) return outside;
            var m = current.Mood;
            var a = Rgb(m.Ambient) * current.Level;
            return new Color(outside.r * m.DaylightShare + a.r, outside.g * m.DaylightShare + a.g, outside.b * m.DaylightShare + a.b, 1f);
        }

        static void Off(Lit r)
        {
            if (r.Fill != null) r.Fill.enabled = false;
            foreach (var k in r.Fittings) if (k.Light != null) k.Light.enabled = false;
        }

        static void Set(Light l, Color c, float intensity)
        {
            if (l == null) return;
            bool on = intensity > 0.02f;
            l.enabled = on;
            if (!on) return;
            l.color = c;
            l.intensity = intensity;
        }

        static Light Spot(Transform holder, string id, Vector3 at, Quaternion aim, float angle, float inner, float range)
        {
            var l = NewLight(holder, "Fitting_" + id, LightType.Spot);
            l.transform.SetPositionAndRotation(at, aim);
            l.spotAngle = angle;
            l.innerSpotAngle = inner;
            l.range = range;
            return l;
        }

        static Light NewLight(Transform holder, string name, LightType type)
        {
            var go = new GameObject(name);
            go.transform.SetParent(holder, false);
            var l = go.AddComponent<Light>();
            l.type = type;
            l.shadows = LightShadows.None;
            l.enabled = false;
            return l;
        }

        /// <summary>Towards tungsten: less blue, a little less green.</summary>
        static Color Warm(Color c, float k) { return new Color(c.r, c.g * (1f - k * 0.45f), c.b * (1f - k), 1f); }

        static float Grey(Color c) { return (c.r + c.g + c.b) / 3f; }
        static float Sq(float v) { return v * v; }
        static Color Rgb(float[] c) { return new Color(c[0], c[1], c[2], 1f); }

        static int Hash(string s)
        {
            unchecked
            {
                int h = (int)2166136261;
                foreach (char ch in s) h = (h ^ ch) * 16777619;
                return h;
            }
        }
    }
}
