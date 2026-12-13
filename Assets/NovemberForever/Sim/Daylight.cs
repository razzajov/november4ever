using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    /// <summary>
    /// How the light goes through a November day: flat grey from about nine to three, a short
    /// dusk before five, sodium street lamps and lit windows through the long night. Read from
    /// Data/daylight.json, sampled by minute of the day. No graphics here: the game turns a
    /// sample into fog, sky, sun and lamps, and the tests read the same numbers.
    /// </summary>
    public sealed class Daylight
    {
        public const string FileName = "daylight.json";

        /// <summary>One look at one time of day. Times between keys blend; after the last key it wraps to the first.</summary>
        public sealed class Key
        {
            public string At;
            public float[] Fog;
            public float[] Sky;
            public float[] Ambient;
            public float[] Sun;
            public float SunIntensity;
            public float FogDensity;
            /// <summary>0 to 1: how many windows glow and how warmly.</summary>
            public float Windows;
            /// <summary>0 to 1: how much the room lights inside count against the light outside.</summary>
            public float Rooms;
            [Newtonsoft.Json.JsonIgnore] public int Minute;
        }

        public sealed class LampDef
        {
            /// <summary>The street lamps' photocells switch on and off around these times.</summary>
            public string On = "16:45";
            public string Off = "07:20";
            /// <summary>Each lamp switches up to this many minutes after the first one.</summary>
            public float StaggerMinutes = 9f;
            /// <summary>Sodium lamps come on a dull red and take this long to reach full orange.</summary>
            public float WarmUpMinutes = 10f;
            public float[] Color = { 1.0f, 0.60f, 0.26f };
            public float[] ColdColor = { 0.95f, 0.28f, 0.22f };
            public float Intensity = 22f;
            public float Range = 15f;
            /// <summary>Only the nearest lamps cast real light on people and walls; the rest glow and pool.</summary>
            public int Nearest = 14;
            /// <summary>Where the lamp head is on the street light, from its foot, facing +Z.</summary>
            public float[] Head = { 0f, 7.36f, 2.35f };
        }

        public sealed class RoomDef
        {
            public float[] Color = { 1.0f, 0.93f, 0.80f };
            public float Intensity = 24f;
            public float Range = 11f;
            public float Height = 2.4f;
            /// <summary>Opening hours by place id, as "06:00-24:00". A place not listed keeps its lights on.</summary>
            public Dictionary<string, string> Hours = new Dictionary<string, string>();
            /// <summary>How each kind of room is lit, by interior template ("diner", "home"...). "default" covers the rest.</summary>
            public Dictionary<string, MoodDef> Moods = new Dictionary<string, MoodDef>();
            /// <summary>Rooms further than this from the camera keep their lights off; their windows still glow.</summary>
            public float LitWithin = 45f;
            /// <summary>Seconds the inside look takes to settle on stepping through a door.</summary>
            public float StepInSeconds = 0.6f;
        }

        /// <summary>
        /// The light of one kind of room, after real places: the even cool-white of a laundromat's
        /// fluorescent panels, a diner's warm glare that spills out on the pavement, a bar's low pools.
        /// </summary>
        public sealed class MoodDef
        {
            /// <summary>Colour of the fittings.</summary>
            public float[] Color = { 1.0f, 0.95f, 0.86f };
            /// <summary>Strength of one ceiling fitting. Pendants, lamps and strips are set against it.</summary>
            public float Fixture = 7f;
            /// <summary>A soft light from the middle of the room standing in for light bounced off floor and walls, lighting the ceiling.</summary>
            public float Fill = 2.5f;
            /// <summary>The ambient indoors while the lights are on, added to the share of the outside ambient below.</summary>
            public float[] Ambient = { 0.26f, 0.25f, 0.23f };
            /// <summary>How much of the outside ambient reaches in, 0 to 1.</summary>
            public float DaylightShare = 0.4f;
            /// <summary>Daylight falling in through each front window at noon.</summary>
            public float Window = 6f;
            /// <summary>The room's light spilling out of each window onto the pavement at night.</summary>
            public float Spill = 5f;
            /// <summary>Lights go on only when it gets dark, as at home; otherwise they follow opening hours.</summary>
            public bool DuskOnly;
            /// <summary>0 to 1: how much the tubes hum and flicker. A tired laundromat flickers; a home does not.</summary>
            public float Flicker;
        }

        public string Sunrise = "07:10";
        public string Sunset = "16:55";
        /// <summary>How high the light comes from at noon, in degrees. Under full cloud the light comes from high up even in November.</summary>
        public float NoonHeight = 52f;
        /// <summary>The sun is held at least this high so faces do not swing black near dusk.</summary>
        public float LowestHeight = 36f;
        public List<Key> Keys = new List<Key>();
        public LampDef Lamps = new LampDef();
        public RoomDef Rooms = new RoomDef();

        /// <summary>The look at one moment, already blended between keys.</summary>
        public struct Sample
        {
            public float[] Fog, Sky, Ambient, Sun;
            public float SunIntensity, FogDensity, Windows, Rooms;
            /// <summary>Degrees above the horizon and around from north (east is 90).</summary>
            public float SunHeight, SunHeading;
            /// <summary>0 at night, 1 in full day.</summary>
            public float Day;
        }

        public static Daylight Load(string dataDir)
        {
            string path = Path.Combine(dataDir, FileName);
            if (!File.Exists(path)) return null;
            var d = Json.Parse<Daylight>(File.ReadAllText(path));
            string problem = d == null ? "empty file" : d.Prepare();
            if (problem != null) throw new InvalidDataException(FileName + ": " + problem);
            return d;
        }

        /// <summary>Checks the data and sorts the keys. Returns what is wrong, or null.</summary>
        public string Prepare()
        {
            if (Keys == null || Keys.Count < 2) return "needs at least two keys";
            foreach (var k in Keys)
            {
                k.Minute = TimeUtil.ParseHm(k.At);
                if (k.Minute < 0 || k.Minute >= GameClock.MinutesPerDay) return "key time '" + k.At + "' is not a time of day";
                if (!Rgb(k.Fog) || !Rgb(k.Sky) || !Rgb(k.Ambient) || !Rgb(k.Sun)) return "key " + k.At + " needs fog, sky, ambient and sun as three numbers from 0 to 1";
                if (k.SunIntensity < 0 || k.FogDensity < 0 || k.Windows < 0 || k.Windows > 1 || k.Rooms < 0 || k.Rooms > 1) return "key " + k.At + " has a value out of range";
            }
            Keys.Sort((a, b) => a.Minute.CompareTo(b.Minute));
            for (int i = 1; i < Keys.Count; i++)
                if (Keys[i].Minute == Keys[i - 1].Minute) return "two keys at " + Keys[i].At;
            if (TimeUtil.ParseHm(Sunrise) < 0 || TimeUtil.ParseHm(Sunset) <= TimeUtil.ParseHm(Sunrise)) return "sunrise must come before sunset";
            if (Lamps == null) Lamps = new LampDef();
            if (TimeUtil.ParseHm(Lamps.On) < 0 || TimeUtil.ParseHm(Lamps.Off) < 0) return "lamps need on and off times";
            if (!Rgb(Lamps.Color) || !Rgb(Lamps.ColdColor) || Lamps.Head == null || Lamps.Head.Length != 3) return "lamps need a color, a cold color and a head position";
            if (Rooms == null) Rooms = new RoomDef();
            if (Rooms.Hours == null) Rooms.Hours = new Dictionary<string, string>();
            if (Rooms.Moods == null) Rooms.Moods = new Dictionary<string, MoodDef>();
            foreach (var m in Rooms.Moods)
            {
                var v = m.Value;
                if (v == null || !Rgb(v.Color) || !Rgb(v.Ambient)) return "rooms.moods." + m.Key + " needs color and ambient as three numbers from 0 to 1";
                if (v.Fixture < 0 || v.Fill < 0 || v.Window < 0 || v.Spill < 0 || v.DaylightShare < 0 || v.DaylightShare > 1 || v.Flicker < 0 || v.Flicker > 1)
                    return "rooms.moods." + m.Key + " has a value out of range";
            }
            foreach (var h in Rooms.Hours)
            {
                int open, close;
                if (!ParseHours(h.Value, out open, out close)) return "rooms.hours." + h.Key + " should look like \"06:00-24:00\"";
            }
            return null;
        }

        static bool Rgb(float[] c)
        {
            if (c == null || c.Length != 3) return false;
            foreach (var v in c) if (v < 0 || v > 1) return false;
            return true;
        }

        public Sample At(double minuteOfDay)
        {
            double m = Wrap(minuteOfDay);
            int next = 0;
            while (next < Keys.Count && Keys[next].Minute <= m) next++;
            var a = Keys[(next - 1 + Keys.Count) % Keys.Count];
            var b = Keys[next % Keys.Count];
            double span = Wrap(b.Minute - a.Minute);
            if (span == 0) span = GameClock.MinutesPerDay;
            float t = (float)(Wrap(m - a.Minute) / span);
            t = t * t * (3f - 2f * t);   // eased, so a key holds a moment before it turns

            var s = new Sample
            {
                Fog = Mix(a.Fog, b.Fog, t),
                Sky = Mix(a.Sky, b.Sky, t),
                Ambient = Mix(a.Ambient, b.Ambient, t),
                Sun = Mix(a.Sun, b.Sun, t),
                SunIntensity = Lerp(a.SunIntensity, b.SunIntensity, t),
                FogDensity = Lerp(a.FogDensity, b.FogDensity, t),
                Windows = Lerp(a.Windows, b.Windows, t),
                Rooms = Lerp(a.Rooms, b.Rooms, t),
            };

            // The sun crosses low from south-east to south-west. Under this much cloud it only decides
            // which side of a street is a shade lighter, so at night it rests high and does no harm.
            double rise = TimeUtil.ParseHm(Sunrise), set = TimeUtil.ParseHm(Sunset);
            double f = (m - rise) / (set - rise);
            if (f >= 0 && f <= 1)
            {
                s.SunHeight = Math.Max(LowestHeight, (float)(NoonHeight * Math.Sin(Math.PI * f)));
                s.SunHeading = (float)(120 + 120 * f);
                s.Day = (float)Math.Min(1, Math.Min(f, 1 - f) * 6);
            }
            else
            {
                s.SunHeight = 60f;
                s.SunHeading = 180f;
                s.Day = 0f;
            }
            return s;
        }

        /// <summary>
        /// How lit one street lamp is, 0 to 1. Lamps do not all switch together: each has its own
        /// delay from its seed, then warms up. Off in the morning is the same, in the same order.
        /// </summary>
        public float LampLevel(double minuteOfDay, int seed)
        {
            double m = Wrap(minuteOfDay);
            double delay = Lamps.StaggerMinutes * Jitter(seed);
            double on = TimeUtil.ParseHm(Lamps.On) + delay, off = TimeUtil.ParseHm(Lamps.Off) + delay;
            double sinceOn = Wrap(m - on);
            double nightLength = Wrap(off - on);
            if (sinceOn >= nightLength) return 0f;
            if (Lamps.WarmUpMinutes <= 0) return 1f;
            return (float)Math.Min(1, sinceOn / Lamps.WarmUpMinutes);
        }

        /// <summary>The lamp's colour at a level: dull red as it strikes, orange once warm.</summary>
        public float[] LampColor(float level)
        {
            return Mix(Lamps.ColdColor, Lamps.Color, level * level);
        }

        /// <summary>Whether a room's lights are on: always, unless its hours say it is shut.</summary>
        public bool RoomOpen(string placeId, double minuteOfDay)
        {
            string hours;
            if (placeId == null || Rooms.Hours == null || !Rooms.Hours.TryGetValue(placeId, out hours)) return true;
            int open, close;
            if (!ParseHours(hours, out open, out close)) return true;
            double m = Wrap(minuteOfDay);
            if (open == close) return true;
            return Wrap(m - open) < Wrap(close - open);
        }

        /// <summary>The light for a kind of room: its own mood, else "default", else the built-in one.</summary>
        public MoodDef Mood(string interior)
        {
            MoodDef m;
            if (Rooms.Moods != null && interior != null && Rooms.Moods.TryGetValue(interior, out m)) return m;
            if (Rooms.Moods != null && Rooms.Moods.TryGetValue("default", out m)) return m;
            return new MoodDef();
        }

        static bool ParseHours(string hours, out int open, out int close)
        {
            open = close = -1;
            if (string.IsNullOrEmpty(hours)) return false;
            var parts = hours.Split('-');
            if (parts.Length != 2) return false;
            open = TimeUtil.ParseHm(parts[0]);
            close = TimeUtil.ParseHm(parts[1]);
            if (close == GameClock.MinutesPerDay) close = 0;
            return open >= 0 && open < GameClock.MinutesPerDay && close >= 0;
        }

        /// <summary>A steady number from 0 to 1 for a seed, the same on every machine.</summary>
        public static double Jitter(int seed)
        {
            unchecked
            {
                uint h = (uint)seed * 2654435761u;
                h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
                return (h & 0xFFFF) / 65535.0;
            }
        }

        static double Wrap(double m)
        {
            m %= GameClock.MinutesPerDay;
            return m < 0 ? m + GameClock.MinutesPerDay : m;
        }

        static float Lerp(float a, float b, float t) { return a + (b - a) * t; }

        static float[] Mix(float[] a, float[] b, float t)
        {
            return new[] { Lerp(a[0], b[0], t), Lerp(a[1], b[1], t), Lerp(a[2], b[2], t) };
        }
    }
}
