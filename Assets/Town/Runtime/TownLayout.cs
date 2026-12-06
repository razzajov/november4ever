using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// One street, described as data. The generator turns this into geometry, anchors and a NavMesh.
    /// Keys are snake_case in the file. Street runs along X (west is negative), north side is +Z.
    /// </summary>
    public class TownLayout
    {
        public string Id = "street";
        public int Seed = 1108;
        public StreetSpec Street = new StreetSpec();
        public List<PlaceSpec> Places = new List<PlaceSpec>();
        public List<PropSpec> Props = new List<PropSpec>();
        public FillSpec Fill = new FillSpec();
        public AtmosphereSpec Atmosphere = new AtmosphereSpec();
        /// <summary>Extra named points. A place id plus an offset, or a raw position.</summary>
        public List<AnchorSpec> Anchors = new List<AnchorSpec>();

        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() },
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
        };

        public static TownLayout Parse(string json)
        {
            var layout = JsonConvert.DeserializeObject<TownLayout>(json, Settings) ?? new TownLayout();
            layout.Normalise();
            return layout;
        }

        /// <summary>
        /// Lays the simulation's world file over this layout. Its street size and any place with a
        /// matching id win, so positions have one source of truth, while looks stay in the town file.
        /// </summary>
        public void OverlayWorld(string worldJson)
        {
            if (string.IsNullOrWhiteSpace(worldJson)) return;
            var world = JObject.Parse(worldJson);
            var street = world["street"] as JObject;
            if (street != null) JsonConvert.PopulateObject(street.ToString(), Street, Settings);
            var places = world["places"] as JArray;
            if (places != null)
            {
                foreach (var token in places)
                {
                    var obj = token as JObject;
                    var id = obj == null ? null : (string)obj["id"];
                    if (string.IsNullOrEmpty(id)) continue;
                    var place = Place(id);
                    if (place == null) { place = new PlaceSpec { Id = id }; Places.Add(place); }
                    JsonConvert.PopulateObject(obj.ToString(), place, Settings);
                }
            }
            Normalise();
        }

        void Normalise()
        {
            Street.Length = Mathf.Max(20, Street.Length);
            foreach (var p in Places)
            {
                p.Side = p.Side == "south" ? "south" : "north";
                p.Width = Mathf.Max(3, p.Width);
                p.Depth = Mathf.Max(4, p.Depth);
                p.Height = Mathf.Max(3, p.Height);
            }
        }

        public PlaceSpec Place(string id)
        {
            foreach (var p in Places) if (p.Id == id) return p;
            return null;
        }

        // ---- Geometry every consumer agrees on. No scene needed. ----

        public float HalfLength { get { return Street.Length * 0.5f; } }
        public float SideSign(string side) { return side == "south" ? -1f : 1f; }
        /// <summary>Z of the back edge of the sidewalk, where building fronts stand.</summary>
        public float FrontZ(string side) { return SideSign(side) * (Street.RoadHalfWidth + Street.SidewalkWidth); }
        /// <summary>Z of the walking lane on a sidewalk, kept clear of street furniture.</summary>
        public float LaneZ(string side) { return SideSign(side) * (Street.RoadHalfWidth + Street.SidewalkWidth * 0.62f); }
        public float CurbZ(string side) { return SideSign(side) * (Street.RoadHalfWidth + 0.5f); }

        /// <summary>World X of a place's door.</summary>
        public float DoorX(PlaceSpec p) { return p.X + Mathf.Clamp(p.DoorOffset, -p.Width * 0.5f + 1.2f, p.Width * 0.5f - 1.2f); }

        /// <summary>The spot on the sidewalk outside a place's door, or the spot itself for a sidewalk place.</summary>
        public Vector3 DoorPoint(PlaceSpec p)
        {
            if (p.Kind == "spot") return new Vector3(p.X, Street.CurbHeight, LaneZ(p.Side));
            return new Vector3(DoorX(p), Street.CurbHeight, FrontZ(p.Side) - SideSign(p.Side) * 1.0f);
        }
    }

    public class StreetSpec
    {
        /// <summary>Walkable length in metres, centred on x = 0.</summary>
        public float Length = 200;
        public float RoadHalfWidth = 4;
        public float SidewalkWidth = 3.5f;
        public float CurbHeight = 0.15f;
        /// <summary>How far the street visibly continues past each end, into the fog.</summary>
        public float Overrun = 160;
        /// <summary>Invisible walls and barricades at both ends of the walkable length.</summary>
        public bool ClosedEnds = true;
    }

    public class PlaceSpec
    {
        public string Id;
        public string Name;
        /// <summary>Centre along the street, metres. West is negative.</summary>
        public float X;
        public string Side = "north";
        /// <summary>"building" or "spot" (a place on the sidewalk).</summary>
        public string Kind = "building";
        public float Width = 14;
        public float Depth = 10;
        public float Height = 6;
        public bool Enterable;
        public bool Public;

        // ---- Looks. Only the town file sets these. ----

        /// <summary>"shop" (flat roof, storefront), "house" (gable, siding) or "civic" (flat roof, tall windows).</summary>
        public string Style = "shop";
        /// <summary>Palette key for the walls, such as "brick_red". Empty picks one from the seed.</summary>
        public string Wall;
        /// <summary>Interior template for an enterable place: "diner", "library" or "empty".</summary>
        public string Interior = "empty";
        /// <summary>Sign text. Empty means no sign. "auto" uses the name.</summary>
        public string Sign;
        public string Awning;
        /// <summary>Door position from the centre, metres, east positive.</summary>
        public float DoorOffset;
        /// <summary>For a spot: "bench", "bus_shelter" or empty for just an anchor.</summary>
        public string Prop;
        /// <summary>More doors on the same front, each with its own anchor, such as a flat above a shop.</summary>
        public List<DoorSpec> Doors = new List<DoorSpec>();
    }

    public class DoorSpec
    {
        /// <summary>Anchor name, used exactly as written.</summary>
        public string Anchor;
        public float Offset;
    }

    public class PropSpec
    {
        /// <summary>"car", "bench", "bin", "hydrant", "mailbox", "sign_post", "tree", "bus_shelter".</summary>
        public string Kind;
        public float X;
        public string Side = "north";
        public string Color;
    }

    public class AnchorSpec
    {
        public string Id;
        /// <summary>Optional place this anchor belongs to. The position starts at that place's door point.</summary>
        public string Place;
        public float X;
        public float Z;
        /// <summary>Heading in degrees, 0 faces +Z (north), 90 faces east.</summary>
        public float Facing;
    }

    public class FillSpec
    {
        /// <summary>Fill empty frontage with seeded facade buildings.</summary>
        public bool Enabled = true;
        public float MinLot = 7;
        public float MaxLot = 13;
        /// <summary>Share of lots that are houses rather than shops, inside the walkable length.</summary>
        public float HouseShare = 0.35f;
        public float AlleyChance = 0.14f;
        public float VacantChance = 0.07f;
        public bool Poles = true;
        public bool Streetlights = true;
        /// <summary>Parked cars per 100 m of curb.</summary>
        public float Cars = 5;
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
