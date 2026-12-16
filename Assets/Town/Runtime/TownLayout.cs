using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// A whole town, described as data: straight streets on a grid, the places along them, open areas,
    /// and the mix of filler buildings per district. The generator turns this into geometry, anchors
    /// and a NavMesh. Keys are snake_case in the file. Metres, x east, z north.
    /// </summary>
    public class TownLayout
    {
        public string Id = "town";
        public string Name;
        public int Seed = 1108;
        public float CurbHeight = 0.15f;
        /// <summary>How far a road visibly runs on past an exit, into the fog.</summary>
        public float Overrun = 120f;
        public float[] BoundsX = { -200, 200 };
        public float[] BoundsZ = { -100, 100 };
        public List<StreetSpec> Streets = new List<StreetSpec>();
        public List<DistrictSpec> Districts = new List<DistrictSpec>();
        public List<EdgeSpec> Edges = new List<EdgeSpec>();
        public List<PlaceSpec> Places = new List<PlaceSpec>();
        public List<AreaSpec> Areas = new List<AreaSpec>();
        /// <summary>Extra named points at world positions.</summary>
        public List<AnchorSpec> Anchors = new List<AnchorSpec>();
        public FillSpec Fill = new FillSpec();
        /// <summary>Hills and slopes. Left out, the town is flat.</summary>
        public TerrainSpec Terrain;
        /// <summary>The county bus and the loop it drives. Left out, no bus runs.</summary>
        public BusSpec Bus;
        /// <summary>Places that are not on the map: built far off in the fog, each on its own patch of ground.</summary>
        public List<PocketSpec> Pockets = new List<PocketSpec>();
        public AtmosphereSpec Atmosphere = new AtmosphereSpec();
        /// <summary>The ground, kerbs, street wear and street furniture come from the lots file, drawn from the town plan, not from the grid.</summary>
        public bool StreetsFromLots;
        /// <summary>Blocks laid out lot by lot, from the lots file beside the layout. Null when the town has none.</summary>
        [JsonIgnore] public TownLotsData Lots;

        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() },
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
        };

        public static TownLayout Parse(string json)
        {
            var layout = JsonConvert.DeserializeObject<TownLayout>(json, Settings) ?? new TownLayout();
            foreach (var p in layout.Places)
            {
                p.Frontage = Mathf.Max(3, p.Frontage);
                p.Depth = Mathf.Max(4, p.Depth);
                p.Storeys = Mathf.Max(1, p.Storeys);
            }
            return layout;
        }

        public PlaceSpec Place(string id)
        {
            foreach (var p in Places) if (p.Id == id) return p;
            return null;
        }

        /// <summary>Every anchor name the layout promises, for checking a built town against.</summary>
        public List<string> PromisedAnchors()
        {
            var list = new List<string>();
            foreach (var p in Places)
            {
                list.Add(p.Id);
                if (p.Kind != "spot") list.Add(p.Id + "_door");
                if (!string.IsNullOrEmpty(p.Anchor)) list.Add(p.Anchor);
                foreach (var d in p.Doors) if (!string.IsNullOrEmpty(d.Anchor)) list.Add(d.Anchor);
                foreach (var a in p.ExtraAnchors) list.Add(a);
                if (p.BackDoor != null && !string.IsNullOrEmpty(p.BackDoor.Id)) list.Add(p.BackDoor.Id);
            }
            foreach (var a in Areas) if (!string.IsNullOrEmpty(a.Anchor)) list.Add(a.Anchor);
            foreach (var a in Anchors) if (!string.IsNullOrEmpty(a.Id)) list.Add(a.Id);
            foreach (var p in Pockets) if (!string.IsNullOrEmpty(p.Id)) list.Add(p.Id);
            return list;
        }
    }

    public class StreetSpec
    {
        public string Id;
        public string Name;
        public string District;
        /// <summary>Centre line ends, [x, z]. Streets run east-west or north-south.</summary>
        public float[] Start = { 0, 0 };
        public float[] End = { 0, 0 };
        public float RoadWidth = 8;
        public float SidewalkWidth = 3;
        /// <summary>The centre line as the plan draws it, start to end, when the street bends or runs off the grid. Left out, start to end.</summary>
        public List<float[]> Points;

        /// <summary>The centre line as a list of points: Points when given, else start and end.</summary>
        public List<Vector2> Line()
        {
            var l = new List<Vector2>();
            if (Points != null && Points.Count >= 2) foreach (var p in Points) l.Add(new Vector2(p[0], p[1]));
            else { l.Add(new Vector2(Start[0], Start[1])); l.Add(new Vector2(End[0], End[1])); }
            return l;
        }
    }

    public class DistrictSpec
    {
        public string Id;
        public string Name;
        public List<float[]> Outline = new List<float[]>();
        /// <summary>Share of each filler kind: shops, vacant_shops, tenements, houses, warehouses, vacant_lots.</summary>
        public Dictionary<string, float> Filler = new Dictionary<string, float>();
    }

    public class EdgeSpec
    {
        public string Street;
        public float[] At;
        /// <summary>"exit" lets the road run on into the fog. Anything else is a closed end.</summary>
        public string Kind;
    }

    public class PlaceSpec
    {
        public string Id;
        public string Name;
        public string Street;
        /// <summary>World coordinate along the street: x on an east-west street, z on a north-south one.</summary>
        public float At;
        /// <summary>"north" or "south" of an east-west street, "east" or "west" of a north-south one.</summary>
        public string Side = "north";
        /// <summary>"building" or "spot" (a place on the sidewalk).</summary>
        public string Kind = "building";
        public float Frontage = 14;
        public float Depth = 10;
        public int Storeys = 2;
        /// <summary>Overrides the height worked out from the storeys.</summary>
        public float Height;
        public bool Enterable;
        public bool Public;
        /// <summary>Anchor name for the door, when it is not just id + "_door".</summary>
        public string Anchor;
        /// <summary>More named points inside an enterable place, such as a back room.</summary>
        public List<string> ExtraAnchors = new List<string>();

        // ---- Looks ----

        /// <summary>"shop" (flat roof, storefront), "house" (gable, siding), "civic" (flat roof, tall windows) or "warehouse".</summary>
        public string Style = "shop";
        /// <summary>Palette key for the walls, such as "brick_red". Empty picks one from the seed.</summary>
        public string Wall;
        /// <summary>Interior template for an enterable place: "diner", "library" or "empty".</summary>
        public string Interior = "empty";
        /// <summary>Sign text. Empty means no sign.</summary>
        public string Sign;
        public string Awning;
        public bool Vacant;
        /// <summary>"steeple" for a tower and spire, "bus" for a bus parked at the kerb outside.</summary>
        public string Feature;
        /// <summary>Door position from the centre, metres, east or north positive.</summary>
        public float DoorOffset;
        /// <summary>When set, only a room this size behind the door can be entered; the rest is a solid shell.</summary>
        public float RoomWidth;
        public float RoomDepth;
        /// <summary>For a spot: "bench", "bus_shelter", "crossing", "streetlight", "footbridge", or empty for just an anchor.</summary>
        public string Prop;
        /// <summary>More doors on the same front, each with its own anchor, such as a flat above a shop.</summary>
        public List<DoorSpec> Doors = new List<DoorSpec>();
        /// <summary>From the town plan's back_doors: a second door in the back wall, out to the yard and the alley.</summary>
        public BackDoorSpec BackDoor;
        /// <summary>From the town plan: the middle of the building or spot, its door on the street, and the way its front faces (out to the street).</summary>
        public float[] Center;
        public float[] Door;
        public float[] Facing;
        public List<float[]> Footprint;

        public float BuiltHeight { get { return Height > 0 ? Height : (Storeys <= 1 ? 4.0f : Storeys * 3.1f + 0.5f); } }
    }

    public class DoorSpec
    {
        /// <summary>Anchor name, used exactly as written.</summary>
        public string Anchor;
        public float Offset;
    }

    /// <summary>A door in a building's back wall (the plan's back_doors). Its anchor, named by Id, stands just outside it.</summary>
    public class BackDoorSpec
    {
        /// <summary>The plan's id, such as back_door_diner. Also the anchor outside the door, and the leg's name in the plan's trips.</summary>
        public string Id;
        /// <summary>Where it stands in the back wall: world x and z.</summary>
        public float[] At;
        /// <summary>"staff" (those who work there), "residents" (those who live there) or "anyone".</summary>
        public string Who = "anyone";
        /// <summary>Held open, such as the Wash-O-Mat's on its brick, while the place is open.</summary>
        public bool Propped;
        /// <summary>Where the plan's way out of it ends, on the alley or lane (world x and z), and how long that way is.</summary>
        public float[] To;
        public float ToMetres;
    }

    public class AreaSpec
    {
        public string Id;
        public string Name;
        /// <summary>park, cemetery, rail_yard, tracks, industrial, water, yard, overpass, landmark, lot, car_park, apron.</summary>
        public string Kind;
        public List<float[]> Outline = new List<float[]>();
        public bool Walkable;
        public List<float[]> Gates = new List<float[]>();
        public string Anchor;
        /// <summary>For tracks and the bypass: the centre line it follows, and how wide it is.</summary>
        public List<float[]> Line;
        /// <summary>Where a works' stack stands, [x, z], when the plan says (the mill's, on Mill Street's line).</summary>
        public float[] Stack;
        public float LineWidth;
        public int Tracks;
    }

    public class AnchorSpec
    {
        public string Id;
        public float X;
        public float Z;
        /// <summary>Height. Left out, the point sits at sidewalk level; 0 is the road.</summary>
        public float Y = -1;
        /// <summary>Heading in degrees, 0 faces +Z (north), 90 faces east.</summary>
        public float Facing;
    }

    /// <summary>Heights in metres above the river flats. See TownTerrain.</summary>
    public class TerrainSpec
    {
        /// <summary>The climb from south to north: [z, height] points, south first.</summary>
        public List<float[]> ProfileZ = new List<float[]>();
        /// <summary>West of the first x the ground stays on the flats; east of the second it has all of the profile's height.</summary>
        public float[] RiseX;
        public TiltSpec TiltEast;
        public List<HillSpec> Hills = new List<HillSpec>();
        /// <summary>Gentle unevenness, metres either way.</summary>
        public float Ripple;
        /// <summary>Ground that climbs away from a line on one side: the hills that close the town in. Not faded at the
        /// map's edge, so the town sits in a pocket instead of on a plain.</summary>
        public List<RiseSpec> Rises = new List<RiseSpec>();
        /// <summary>Raised beds along a line: a railway embankment.</summary>
        public List<BankSpec> Banks = new List<BankSpec>();
    }

    public class RiseSpec
    {
        /// <summary>[x, z] points.</summary>
        public List<float[]> Line = new List<float[]>();
        /// <summary>+1: the ground climbs on the left of the line, walking it from first point to last; -1: on the right.</summary>
        public float Side = 1f;
        /// <summary>Metres out from the line before the climb starts.</summary>
        public float Offset;
        /// <summary>The climb where it starts, metres up per metre out; it eases off towards Max.</summary>
        public float RisePerM = 0.2f;
        public float Max = 30f;
        /// <summary>If above zero, how far out the rise reaches before the ground eases back down over 80 m.</summary>
        public float Reach;
        public string Why;
    }

    public class BankSpec
    {
        public List<float[]> Line = new List<float[]>();
        public float Height = 4f;
        /// <summary>Half the width of the flat top.</summary>
        public float Top = 2f;
        /// <summary>How far the side runs out from the top's edge down to the ground.</summary>
        public float Slope = 8f;
        public string Why;
    }

    public class TiltSpec { public float From; public float To; public float Drop; }

    public class HillSpec { public float X; public float Z; public float Radius; public float Height; }

    public class BusSpec
    {
        /// <summary>Corners of the loop along street centre lines, [x, z], in driving order. The bus closes the loop itself.</summary>
        public List<float[]> Route = new List<float[]>();
        /// <summary>Ids of the sidewalk spots it stops at.</summary>
        public List<string> Stops = new List<string>();
        /// <summary>Metres a second on a straight.</summary>
        public float Speed = 9f;
        public float StopSeconds = 18f;
        /// <summary>How far right of the centre line it drives.</summary>
        public float Lane = 1.7f;
    }

    public class PocketSpec
    {
        public string Id;
        /// <summary>"care_home" or "bus_room".</summary>
        public string Kind;
        public float X;
        public float Z;
        public string Sign;
    }

    public class FillSpec
    {
        /// <summary>Fill empty frontage with seeded facade buildings.</summary>
        public bool Enabled = true;
        public bool Poles = true;
        public bool Streetlights = true;
        /// <summary>Parked cars per 100 m of curb.</summary>
        public float Cars = 4;
        public bool Clutter = true;
    }

    public class AtmosphereSpec
    {
        public float[] Fog = { 0.70f, 0.72f, 0.71f };
        public float[] Sky = { 0.80f, 0.81f, 0.80f };
        public float[] Ambient = { 0.60f, 0.61f, 0.62f };
        public float FogDensity = 0.011f;
        public float SunIntensity = 0.55f;

        public static Color ToColor(float[] c, Color fallback)
        {
            return c != null && c.Length >= 3 ? new Color(c[0], c[1], c[2], 1f) : fallback;
        }
    }
}
