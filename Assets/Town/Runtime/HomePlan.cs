using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// One local's home, read from StreamingAssets/Data/town/homes/&lt;place&gt;.json. A home is laid out by hand, room by
    /// room, from a reference photograph, and filled with the things that say who lives there. Writing one is a
    /// writing task: see Docs/Homes.md for the format and the furniture kit's sizes (homes/_kit.json).
    ///
    /// Distances are metres inside the building: x from the inside face of the left wall (as you look at the
    /// building from the street), z from the inside face of the front wall going back. Levels: 0 the ground floor,
    /// 1 the first floor up, -1 a basement.
    /// </summary>
    public sealed class HomePlan
    {
        public string Place;
        public List<string> Who = new List<string>();
        /// <summary>Reference photographs the home was laid out from (project files home-refs/).</summary>
        public List<string> Refs = new List<string>();
        public string Note;
        /// <summary>For a home over a shop: the anchor of the side door its stair goes up from (rick_home_door).
        /// Its ground floor rooms (the stair) are taken out of one end of the shop.</summary>
        public string Entry;
        public List<HomeRoom> Rooms = new List<HomeRoom>();
        public List<HomeOpening> Openings = new List<HomeOpening>();
        public List<HomeThing> Things = new List<HomeThing>();
        public List<HomePanel> Panels = new List<HomePanel>();
        /// <summary>For a detached house: its porch and where its windows are. Ignored for flats.</summary>
        public HomeHouseSpec House = new HomeHouseSpec();
        /// <summary>Where each person who lives here stands when they are at home: anchors named home_&lt;local&gt;.</summary>
        public Dictionary<string, HomeSpot> Spots = new Dictionary<string, HomeSpot>();

        public HomeRoom Room(string id)
        {
            foreach (var r in Rooms) if (r.Id == id) return r;
            return null;
        }

        // ---- loading ----

        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy { ProcessDictionaryKeys = false } },
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
        };

        static readonly Dictionary<string, HomePlan> Cache = new Dictionary<string, HomePlan>();
        static Dictionary<string, float[]> _kit;

        /// <summary>Folder the homes are read from. The preview tool and tests can point it elsewhere.</summary>
        public static string Folder { get { return _folder ?? Path.Combine(Application.streamingAssetsPath, "Data/town/homes"); } set { _folder = value; Forget(); } }
        static string _folder;

        /// <summary>Drops what was read, so edited files are read again.</summary>
        public static void Forget() { Cache.Clear(); _kit = null; }

        /// <summary>The home laid out for a place, or null when it has none yet.</summary>
        public static HomePlan For(string place)
        {
            if (string.IsNullOrEmpty(place)) return null;
            HomePlan plan;
            if (Cache.TryGetValue(place, out plan)) return plan;
            string path = Path.Combine(Folder, place + ".json");
            plan = null;
            if (File.Exists(path))
            {
                try { plan = Parse(File.ReadAllText(path)); }
                catch (System.Exception e) { Debug.LogError("Homes: could not read " + path + ": " + e.Message); }
            }
            Cache[place] = plan;
            return plan;
        }

        public static HomePlan Parse(string json)
        {
            var plan = JsonConvert.DeserializeObject<HomePlan>(json, Settings) ?? new HomePlan();
            foreach (var r in plan.Rooms)
            {
                if (r.X == null || r.X.Length < 2) r.X = new[] { 0f, 3f };
                if (r.Z == null || r.Z.Length < 2) r.Z = new[] { 0f, 3f };
            }
            return plan;
        }

        /// <summary>Footprints of the furniture kit, width (side to side) and depth (front to back), from homes/_kit.json.</summary>
        public static bool Footprint(string kind, out float width, out float depth)
        {
            if (_kit == null)
            {
                _kit = new Dictionary<string, float[]>();
                string path = Path.Combine(Folder, "_kit.json");
                if (File.Exists(path))
                {
                    try { _kit = JsonConvert.DeserializeObject<Dictionary<string, float[]>>(File.ReadAllText(path)) ?? _kit; }
                    catch (System.Exception e) { Debug.LogError("Homes: could not read " + path + ": " + e.Message); }
                }
            }
            float[] size;
            if (kind != null && (_kit.TryGetValue(kind, out size) || _kit.TryGetValue(BaseKind(kind), out size)) && size.Length >= 2)
            {
                width = size[0]; depth = size[1];
                return true;
            }
            width = depth = 0.5f;
            return false;
        }

        /// <summary>couch_2 → couch: names ending in _N are variants of one piece.</summary>
        public static string BaseKind(string kind)
        {
            int u = kind.LastIndexOf('_');
            if (u > 0 && u < kind.Length - 1 && int.TryParse(kind.Substring(u + 1), out _)) return kind.Substring(0, u);
            return kind;
        }
    }

    /// <summary>
    /// The shell of a detached house that is someone's home. The house's look (siding, roof, lean, sag) still comes
    /// from the town; these fix what the rooms inside depend on. Inside, the house is its width less 0.4 m, and its
    /// depth less the porch and 0.4 m; the ground floor is 0.5 m above the walk.
    /// </summary>
    public sealed class HomeHouseSpec
    {
        /// <summary>full (across the front), part (round the door) or stoop (steps, no porch).</summary>
        public string Porch = "full";
        /// <summary>How deep the porch is, metres, taken off the front of the lot.</summary>
        public float PorchDepth = 2.4f;
        /// <summary>Windows. Left out, a sensible even set front and sides on every floor.</summary>
        public List<HomeWindow> Windows;
    }

    public sealed class HomeWindow
    {
        /// <summary>front, left or right (as you face the house from the street).</summary>
        public string Side = "front";
        /// <summary>Middle of the window: x from the left wall on the front, z back from the front wall on a side.</summary>
        public float Along;
        public int Level;
        public float W = 0.9f;
        /// <summary>Sill height above the floor, and the glass's height.</summary>
        public float Sill = 0.85f, H = 1.35f;
    }

    public sealed class HomeRoom
    {
        public string Id;
        public int Level;
        /// <summary>From and to, metres from the left wall.</summary>
        public float[] X;
        /// <summary>From and to, metres back from the front wall.</summary>
        public float[] Z;
        public string Floor = "floorboards";
        public string Wall = "wall_cream";
        /// <summary>Height of the ceiling above this room's floor. 0: as high as the storey allows.</summary>
        public float Ceiling;
        /// <summary>Sides with no wall at all: front, back, left, right. A landing is open toward its stair.</summary>
        public List<string> Open = new List<string>();
        /// <summary>Stairs in this room, climbing to another level.</summary>
        public HomeStair Stair;
        /// <summary>Light fittings. Left out, the room gets one ceiling light in the middle.</summary>
        public List<HomeLight> Lights;
        /// <summary>The picture in the front windows, seen from inside: home_pane_1 to home_pane_5. Left out, picked.</summary>
        public string Window;
        /// <summary>Skirting board colour. Empty for none.</summary>
        public string Skirting = "trim";
    }

    public sealed class HomeStair
    {
        /// <summary>The level the stair climbs to.</summary>
        public int To = 1;
        /// <summary>The side of the room the stair climbs toward: front, back, left or right.</summary>
        public string Toward = "back";
        /// <summary>The carpet up the middle of the treads; empty for bare treads.</summary>
        public string Runner = "stair_runner";
        public string Treads = "boards_dark";
        /// <summary>Which side the handrail is on: left, right (as you climb) or none.</summary>
        public string Rail = "right";
    }

    public sealed class HomeOpening
    {
        /// <summary>The two rooms the doorway joins. They must be on the same level and touch along one side.</summary>
        public List<string> Between = new List<string>();
        /// <summary>Metres from the start of the shared side to the middle of the doorway. Left out: the middle.</summary>
        public float Along = -1;
        /// <summary>1.4 clear, or locals cannot path through. Narrower only where nobody walks.</summary>
        public float Width = 1.4f;
        public float Height = 2.2f;
        /// <summary>The door hung in it: door_flat, door_house_1, door_house_2, or none for an open archway.</summary>
        public string Door = "door_flat";
    }

    public sealed class HomeThing
    {
        /// <summary>A furniture kit piece (homes/_kit.json) or any town prop. A variant by name: couch_3.</summary>
        public string Kind;
        public string Room;
        /// <summary>Back it against this side of the room (front, back, left, right), facing in.</summary>
        public string Wall;
        /// <summary>Along that wall, metres from its start (the left or front end) to the piece's middle. Negative: from the other end.</summary>
        public float Along;
        /// <summary>Gap between the piece and the wall.</summary>
        public float Off = 0.04f;
        /// <summary>Extra turn, degrees, after backing it against the wall.</summary>
        public float Turn;
        /// <summary>Or stand it here instead: metres from the room's left side and front side, to its middle.</summary>
        public float[] At;
        /// <summary>With at: which way its front faces. 0 toward the street, 180 the back, 90 right, -90 left.</summary>
        public float Yaw;
        /// <summary>Height above the floor, for something stood on something else.</summary>
        public float Y;
        /// <summary>Set it exactly; otherwise it is knocked a little off square the way things are in a lived-in room.</summary>
        public bool Exact;
    }

    public sealed class HomePanel
    {
        /// <summary>A picture: home_*, poster_*, door_flat and the like.</summary>
        public string Pic;
        public string Room;
        /// <summary>front, back, left, right, or floor for a rug.</summary>
        public string Wall;
        /// <summary>On a wall: metres along it to the picture's middle. Negative: from the other end.</summary>
        public float Along;
        /// <summary>On a wall: height of its bottom edge above the floor.</summary>
        public float Y = 1.3f;
        public float W = 0.4f, H = 0.5f;
        /// <summary>On the floor: middle, from the room's left and front sides. Turn 90 lays it across.</summary>
        public float[] At;
        public float Turn;
    }

    public sealed class HomeSpot
    {
        public string Room;
        /// <summary>Metres from the room's left side and front side.</summary>
        public float[] At;
        /// <summary>Which way they face. 0 toward the street.</summary>
        public float Yaw;
    }

    public sealed class HomeLight
    {
        /// <summary>ceiling (a glass dome), pendant (a shade on a flex), bare (a bulb on a flex), strip (under a cupboard).</summary>
        public string Kind = "ceiling";
        public float[] At;
        /// <summary>Height of the bulb above the floor. 0: just under the ceiling.</summary>
        public float Y;
    }
}
