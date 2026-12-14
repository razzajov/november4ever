using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// What stands on each lot of the blocks the town plan has laid out: houses and what was built on to them,
    /// yards and the things in them, fences, alleys and trees. Written by Tools/Town/build_lots.py from the plan
    /// into Data/town/&lt;town id&gt;_lots.json, next to the layout. Inside these blocks the generator builds what
    /// is listed here and invents nothing. Metres, x east, z north; headings in degrees, 0 north, 90 east.
    /// </summary>
    public class TownLotsData
    {
        public List<LotBlockSpec> Blocks = new List<LotBlockSpec>();
        public List<AlleySpec> Alleys = new List<AlleySpec>();
        public List<LotSpec> Lots = new List<LotSpec>();
        public List<LotFenceSpec> Fences = new List<LotFenceSpec>();
        public List<LotTreeSpec> Trees = new List<LotTreeSpec>();
        /// <summary>What stands in the schoolyard and on the mill's forecourt, each placed in the world (TownGenerator.AreaDress).</summary>
        public List<AreaThingSpec> AreaDress = new List<AreaThingSpec>();
        /// <summary>The plan's area features, every area's, as the plan writes them (TownFeatures).</summary>
        public List<AreaFeatureSpec> AreaFeatures = new List<AreaFeatureSpec>();
        /// <summary>The town's ground and streets, drawn from the plan, when the layout says streets_from_lots.</summary>
        public StreetsData Streets;

        static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() },
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
        };

        public static TownLotsData Parse(string json)
        {
            return JsonConvert.DeserializeObject<TownLotsData>(json, Settings) ?? new TownLotsData();
        }

        /// <summary>The lots file that goes with a layout, or null when the town has none.</summary>
        public static TownLotsData Load(string townId)
        {
            if (string.IsNullOrEmpty(townId)) return null;
            string path = Path.Combine(Application.streamingAssetsPath, "Data/town/" + townId + "_lots.json");
            if (!File.Exists(path)) return null;
            try { return Parse(File.ReadAllText(path)); }
            catch (System.Exception e) { Debug.LogWarning("Town: could not read " + path + ". " + e.Message); return null; }
        }
    }

    public class LotBlockSpec
    {
        public string Id;
        /// <summary>x0, z0, x1, z1: the ground inside the sidewalks.</summary>
        public float[] Rect = { 0, 0, 0, 0 };
    }

    /// <summary>Ground, kerbs, street wear and street things for the whole town (Tools/Town/build_streets.py).</summary>
    public class StreetsData
    {
        public List<StreetGround> Ground = new List<StreetGround>();
        public List<StreetWall> Walls = new List<StreetWall>();
        public List<StreetGround> Paint = new List<StreetGround>();
        public List<StreetThing> Things = new List<StreetThing>();
        /// <summary>For areas that are not rectangles: a rectangle inside each, [x0, z0, x1, z1], for the code that dresses them.</summary>
        public Dictionary<string, float[]> AreaRects = new Dictionary<string, float[]>();
    }

    /// <summary>Flat ground of one material at one height above the terrain, as triangles: x, z, x, z, x, z, ...</summary>
    public class StreetGround
    {
        public string Mat;
        public float Y;
        public float[] Tris;
        public string Area;
        /// <summary>People walk on it: roads, sidewalks, alleys, walkable areas. Everything else is kept off the NavMesh.</summary>
        public bool Walk;
    }

    /// <summary>An upright face from a to b, between two heights: a kerb, or the drop to lower ground.</summary>
    public class StreetWall
    {
        public float[] A;
        public float[] B;
        public float Y0;
        public float Y1;
        public string Mat;
    }

    /// <summary>A thing that stands in the street: pole, streetlight, car, hydrant, sign post, bin and so on.</summary>
    public class StreetThing
    {
        public string Kind;
        public float X;
        public float Z;
        public float Y;
        public float Yaw;
        /// <summary>Poles with the same chain are strung together with wires, in order.</summary>
        public string Chain;
        public bool Collide;
    }

    public class AlleySpec
    {
        public string Id;
        public string Name;
        public List<float[]> Points = new List<float[]>();
        public float Width = 4;
        /// <summary>cinder, gravel, dirt, ash or patched_asphalt.</summary>
        public string Surface = "cinder";
        /// <summary>Who used it, and so how it looks: core, company, court, rail or ridge.</summary>
        public string District;
        /// <summary>Its own pole line: x, z and heading of each pole, in order. Null leaves the poles to the game.</summary>
        public List<float[]> Poles;
        /// <summary>What its district leaves along its edges: dumpsters, loading bays, drums, weed clumps.</summary>
        public List<LotItemSpec> Things = new List<LotItemSpec>();
        /// <summary>Where a garage stands out over the line and the way narrows round it.</summary>
        public List<AlleyPinch> Pinches;
    }

    public class AlleyPinch
    {
        public float U, By, Len;
        public int Side;
        public string Why;
    }

    /// <summary>A thing in a dressed open area: its kind, where it stands, which way and how big.</summary>
    /// <summary>One feature of a plan area: its kind, where it is (an outline, a line of points or a spot), what it is.</summary>
    public class AreaFeatureSpec
    {
        public string Area, Id, Kind, What;
        public List<float[]> Outline;
        public List<float[]> Points;
        public float[] At;
        public int Storeys;
    }

    public class AreaThingSpec
    {
        public string Area;
        public string Kind;
        public float X, Z, Yaw;
        public float W = 1, D = 1;
        /// <summary>A height where the thing needs one (the weir's head of water, a pond's level).</summary>
        public float H;
        /// <summary>A polygon or a line, [x, z] each, for things drawn as a shape (a pond, a path).</summary>
        public List<float[]> Pts;
        /// <summary>The ground a cover is laid in; a post's lean in degrees.</summary>
        public string Mat;
        public float Lean;
    }

    public class LotSpec
    {
        public string Id;
        /// <summary>For a lost house's lot: what took it (fire, cellar, flood, walk, teardown, foreclosure, never).</summary>
        public string Loss;
        public string Kind;
        public string Use;
        public string Fence;
        public float Upkeep = 0.5f;
        public bool Vacant;
        public string Household;
        public List<float[]> Outline = new List<float[]>();
        public List<LotBuildingSpec> Buildings = new List<LotBuildingSpec>();
        public List<LotWingSpec> Wings = new List<LotWingSpec>();
        public List<LotGroundSpec> Ground = new List<LotGroundSpec>();
        public List<LotItemSpec> Items = new List<LotItemSpec>();
        /// <summary>The front yard levelled behind a wall at the sidewalk, or null where the yard just follows the ground.</summary>
        public LotTerraceSpec Terrace;
        /// <summary>
        /// The way from a named place's back door across its yard to the alley, as points from the door outwards
        /// (Tools/Town/build_lots.py, from the plan's back_doors), or null. The generator lays a walkable path along it.
        /// </summary>
        public List<float[]> BackRoute;
    }

    /// <summary>
    /// A front yard the company levelled when it built the row: the yard as triangles, the run of wall along the sidewalk,
    /// the side lines where it meets the neighbours, and the walks with their steps cut into the wall.
    /// </summary>
    public class LotTerraceSpec
    {
        public float[] Tris;
        public string Mat;
        public string Wall;
        /// <summary>Points along the sidewalk edge, in order.</summary>
        public List<float[]> Front = new List<float[]>();
        /// <summary>Each side edge as two points.</summary>
        public List<float[]> Sides = new List<float[]>();
        public List<TerraceWalkSpec> Walks = new List<TerraceWalkSpec>();
        /// <summary>How far the yard stands above the ground at the house's front door.</summary>
        public float Lift = 0.15f;
    }

    public class TerraceWalkSpec
    {
        /// <summary>concrete, broken, worn, gravel or stones.</summary>
        public string Kind;
        /// <summary>From the porch steps to the sidewalk: start and end of its middle line.</summary>
        public float[] A, B;
        public float Width = 1f;
    }

    public class LotBuildingSpec
    {
        /// <summary>Middle of the front wall.</summary>
        public float X, Z;
        /// <summary>The way the front door looks.</summary>
        public float Yaw;
        public float Width = 8, Depth = 10, Height = 6;
        public int Storeys = 2;
        public string Style = "house";
        public string Wall;
        public string Kind;
        public string Sign;
        public bool Vacant;
        public float[] Doors;
        /// <summary>For a house: its porch, floor height and what stands on the porch, as "porch=0;floor=0.6;things=rocker,flag".</summary>
        public string Feature;
    }

    /// <summary>Something built on to a building, in that building's own space: x to its right, z out of its front, so the back is negative z.</summary>
    public class LotWingSpec
    {
        /// <summary>addition, bay, chimney, bulkhead, back_steps, outside_stair, fire_stair, roof_hut or roof_stack.</summary>
        public string Kind;
        /// <summary>Which of the lot's buildings it belongs to.</summary>
        public int Of;
        public float X0, X1, Z0, Z1, Height;
        public int Side;
        /// <summary>For an addition: shed, gable or flat.</summary>
        public string Roof;
        public string Wall;
        public string What;
    }

    public class LotGroundSpec
    {
        public string Kind;
        public string Mat;
        /// <summary>0 is the lot's own ground; higher lies on top.</summary>
        public int Layer;
        /// <summary>Triangles as x, z pairs, six numbers each.</summary>
        public float[] Tris;
    }

    public class LotItemSpec
    {
        public string Kind;
        public float X, Z;
        /// <summary>Short side and long side.</summary>
        public float W = 1, D = 1;
        /// <summary>Heading of the long side.</summary>
        public float Yaw;
        public string State;
        public string Door;
        public bool DoorSide;
        public string What;
        /// <summary>Height where the data sets one (a chimney stack, steps, a foundation lip); 0 for the thing's own.</summary>
        public float H;
        /// <summary>Steps: 1 with the pipe rail still in them, 0 without, -1 for the thing's own choice.</summary>
        public int Rail = -1;
        /// <summary>A post out of true, in degrees.</summary>
        public float Lean;
    }

    public class LotFenceSpec
    {
        /// <summary>board, broken_board, chain_link, chain_link_wire, picket, hedge, iron, stone_wall, brick_wall or gate.</summary>
        public string Kind;
        /// <summary>For a gate: the kind of fence it is in.</summary>
        public string Of;
        public float[] A = { 0, 0 };
        public float[] B = { 0, 0 };
        public float Height = 1.5f;
        public float Upkeep = 0.5f;
        public string Lot;
        /// <summary>For a gate: held open, because a back door's way to the alley runs through it.</summary>
        public bool Open;
    }

    public class LotTreeSpec
    {
        public float X, Z;
        public string Kind;
        /// <summary>scrub, small, big, wood, hedge or stump.</summary>
        public string Size;
        /// <summary>Degrees off plumb, and the heading it leans toward (0 is north). Zero lets the game pick a little.</summary>
        public float Lean, LeanTo;
        /// <summary>A tree of the woods round the town, not of a yard: drawn cheap, and solid only in the first row.</summary>
        public bool Woods;
        /// <summary>Years it has been growing, where the plan says (volunteers on a cleared lot). Zero: a tree of its size.</summary>
        public int Age;
    }
}
