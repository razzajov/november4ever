using System;
using System.Collections.Generic;

namespace NovemberForever.Sim
{
    /// <summary>
    /// Where the carriageways are, so nobody is stood in one. Plain numbers and no graphics: the
    /// game hands over each street's centre line and road width, and asks whether a spot is in
    /// the road and where the nearest kerb is. Streets run east-west or north-south.
    /// </summary>
    public sealed class Roads
    {
        struct Road { public double X0, Z0, X1, Z1, Half; }
        readonly List<Road> roads = new List<Road>();

        public int Count { get { return roads.Count; } }

        public void Add(double startX, double startZ, double endX, double endZ, double roadWidth)
        {
            if (roadWidth <= 0) return;
            roads.Add(new Road
            {
                X0 = Math.Min(startX, endX), X1 = Math.Max(startX, endX),
                Z0 = Math.Min(startZ, endZ), Z1 = Math.Max(startZ, endZ),
                Half = roadWidth * 0.5,
            });
        }

        /// <summary>The rectangle of tarmac: the centre line widened by half the road, and run on by the same at each end so junctions are covered.</summary>
        static bool Inside(Road r, double x, double z, double slack)
        {
            double h = r.Half + slack;
            return x > r.X0 - h && x < r.X1 + h && z > r.Z0 - h && z < r.Z1 + h;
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
                    bool eastWest = r.X1 - r.X0 >= r.Z1 - r.Z0;
                    double h = r.Half + margin;
                    if (eastWest)
                    {
                        double mid = (r.Z0 + r.Z1) * 0.5;
                        z = z >= mid ? mid + h : mid - h;
                    }
                    else
                    {
                        double mid = (r.X0 + r.X1) * 0.5;
                        x = x >= mid ? mid + h : mid - h;
                    }
                }
                if (!any) break;
            }
            return moved;
        }
    }
}
