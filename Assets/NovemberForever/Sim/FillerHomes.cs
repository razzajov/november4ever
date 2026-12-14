using System;
using System.Collections.Generic;
using System.IO;

namespace NovemberForever.Sim
{
    /// <summary>A front door a filler lives behind: one house on one lot of the town's seeded streets.</summary>
    public class FillerHome
    {
        /// <summary>As written in fillers.json: a lot id, or a lot id and "/2" for the second door of a double.</summary>
        public string Id;
        public string Lot;
        /// <summary>What the town plan says of the household, for the debug view.</summary>
        public string Household;
        /// <summary>The door itself, on the house wall, in the town's metres.</summary>
        public float DoorX, DoorZ;
        /// <summary>The step in front of it, where someone coming home is last seen and someone leaving is first seen.</summary>
        public float StepX, StepZ;
        /// <summary>Degrees, the way the house front faces.</summary>
        public float Yaw;
    }

    /// <summary>
    /// The houses fillers can live in, read from the town's lots file. Only what is needed to find a front
    /// door: no meshes, no engine. The town builds the same doors from the same numbers.
    /// </summary>
    public class FillerHomes
    {
#pragma warning disable 0649   // filled in by the JSON reader
        class LotsFile { public List<LotRow> Lots = new List<LotRow>(); }
        class LotRow { public string Id; public bool Vacant; public string Household; public List<HouseRow> Buildings = new List<HouseRow>(); }
        class HouseRow { public float X, Z, Yaw, Width; public bool Vacant; public string Style; public List<float> Doors = new List<float>(); }
#pragma warning restore 0649

        /// <summary>How far in front of the door the step is.</summary>
        public const float StepOut = 1.1f;

        readonly Dictionary<string, FillerHome> homes = new Dictionary<string, FillerHome>();
        static readonly Dictionary<string, FillerHomes> read = new Dictionary<string, FillerHomes>();

        public int Count { get { return homes.Count; } }
        public IEnumerable<FillerHome> All { get { return homes.Values; } }
        public FillerHome Find(string id) { FillerHome h; return id != null && homes.TryGetValue(id, out h) ? h : null; }

        /// <summary>Whether a home is written as a house on a lot rather than as one of the town's named anchors.</summary>
        public static bool IsLot(string home) { return home != null && home.StartsWith("lot_", StringComparison.Ordinal); }

        /// <summary>Reads the lots file once per file and change. A missing file gives no houses, and anyone living in one is reported at load.</summary>
        public static FillerHomes Load(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return new FillerHomes();
            string key = path + "|" + File.GetLastWriteTimeUtc(path).Ticks;
            lock (read)
            {
                FillerHomes got;
                if (read.TryGetValue(key, out got)) return got;
                got = new FillerHomes();
                var file = Json.Parse<LotsFile>(File.ReadAllText(path));
                if (file != null && file.Lots != null)
                    foreach (var lot in file.Lots)
                    {
                        if (lot == null || lot.Vacant || lot.Buildings == null || string.IsNullOrEmpty(lot.Id)) continue;
                        int n = 0;
                        foreach (var b in lot.Buildings)
                        {
                            // People live in houses that are lived in. Shops, sheds and boarded-up fronts are nobody's address.
                            if (b == null || b.Vacant || (b.Style ?? "house") != "house") continue;
                            float reach = Math.Max(0f, b.Width * 0.5f - 1.2f);
                            var doors = b.Doors != null && b.Doors.Count > 0 ? b.Doors : new List<float> { 0f };
                            foreach (float raw in doors)
                            {
                                n++;
                                float door = Math.Max(-reach, Math.Min(reach, raw));
                                double yaw = b.Yaw * Math.PI / 180.0, cos = Math.Cos(yaw), sin = Math.Sin(yaw);
                                var home = new FillerHome
                                {
                                    Id = n == 1 ? lot.Id : lot.Id + "/" + n, Lot = lot.Id, Household = lot.Household ?? "", Yaw = b.Yaw,
                                    // The front wall is the house's own z = 0 and faces its +z, turned by yaw about the vertical.
                                    DoorX = (float)(b.X + door * cos), DoorZ = (float)(b.Z - door * sin),
                                    StepX = (float)(b.X + door * cos + StepOut * sin), StepZ = (float)(b.Z - door * sin + StepOut * cos),
                                };
                                got.homes[home.Id] = home;
                            }
                        }
                    }
                read[key] = got;
                return got;
            }
        }
    }
}
