using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    /// <summary>
    /// Where the carriageways are, so nobody is stood in one. Plain numbers and no graphics: the
    /// game hands over each street's centre line and road width, and asks whether a spot is in
    /// the road and where the nearest kerb is. A street may run in any direction.
    /// </summary>
    public sealed class Roads
    {
        struct Road { public double AX, AZ, DX, DZ, L, Half; }
        readonly List<Road> roads = new List<Road>();

        public int Count { get { return roads.Count; } }

        /// <summary>One straight piece of carriageway. Streets the plan bends are handed over a piece at a time, in any direction.</summary>
        public void Add(double startX, double startZ, double endX, double endZ, double roadWidth)
        {
            if (roadWidth <= 0) return;
            double dx = endX - startX, dz = endZ - startZ, l = Math.Sqrt(dx * dx + dz * dz);
            if (l < 1e-6) { dx = 1; dz = 0; } else { dx /= l; dz /= l; }
            roads.Add(new Road { AX = startX, AZ = startZ, DX = dx, DZ = dz, L = l, Half = roadWidth * 0.5 });
        }

        /// <summary>Along the piece and out from its centre line, for a point.</summary>
        static void Frame(Road r, double x, double z, out double along, out double across)
        {
            double px = x - r.AX, pz = z - r.AZ;
            along = px * r.DX + pz * r.DZ;
            across = -px * r.DZ + pz * r.DX;
        }

        /// <summary>The strip of tarmac: the centre line widened by half the road, and run on by the same at each end so junctions are covered.</summary>
        static bool Inside(Road r, double x, double z, double slack)
        {
            double h = r.Half + slack, along, across;
            Frame(r, x, z, out along, out across);
            return along > -h && along < r.L + h && Math.Abs(across) < h;
        }

        public bool OnRoad(double x, double z, double slack = 0)
        {
            foreach (var r in roads) if (Inside(r, x, z, slack)) return true;
            return false;
        }

        /// <summary>
        /// The nearest spot that is clear of every road by the margin. A spot in one street is moved
        /// to its nearer kerb; in a junction it ends up on the corner. True when it had to move.
        /// </summary>
        public bool OffRoad(ref double x, ref double z, double margin = 0.9)
        {
            bool moved = false;
            for (int pass = 0; pass < 6; pass++)
            {
                bool any = false;
                foreach (var r in roads)
                {
                    if (!Inside(r, x, z, margin - 0.01)) continue;
                    any = moved = true;
                    double h = r.Half + margin, along, across;
                    Frame(r, x, z, out along, out across);
                    double to = across >= 0 ? h : -h;          // out to the nearer kerb, square to the street
                    x += -r.DZ * (to - across);
                    z += r.DX * (to - across);
                }
                if (!any) break;
            }
            return moved;
        }
    }
}
