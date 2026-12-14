using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The works: every shed, freight house and garage along the tracks and the river (style "warehouse").
    /// Story line: "Built for the rail and the mill between 1890 and 1950, brick first and tin after, every one cut about
    /// since by whoever rented it: arches bricked up, a roll door sawn into the old wall, a block office stuck on the
    /// front, sheets patched in a different colour." Reading: Docs/Architecture/works/reading.md.
    ///
    /// A family, drawn from the building's own seed. What the seed changes: the top (gable to the street, gable with a
    /// clerestory monitor, sawtooth, barrel, mono-pitch false front, or a flat roof behind a stepped brick parapet); the big
    /// doors (roll door, sliding door on a track, timber doors, an arch bricked up or boarded); the windows (glass, wired
    /// glass, boarded, bricked up); a block office on the front corner with the shed set back behind a concrete apron;
    /// and the age marks (patched sheets, rust streaks, a ghost sign, bollards). What never changes: the doors and the
    /// ground it covers (the town's contract), a base course or kick wall, something against the sky, and a blank back.
    /// </summary>
    public static partial class BuildingBuilder
    {
        /// <summary>How far the last works' shed stands back from the lot's front line, for WorksFront's dock.</summary>
        public static float LastWorksSetback;
        /// <summary>The x range of the last works' front office, x greater than y when it has none.</summary>
        public static Vector2 LastWorksOffice = new Vector2(1, 0);

        enum WorksTop { Gable, Monitor, Sawtooth, Barrel, Mono, Parapet }

        struct WorksHole
        {
            public float X0, X1, Y0, Y1;
            /// <summary>0 a door to walk through, 1 a big door, 2 a window, 3 left open for a room built in it.</summary>
            public int Kind;
            public WorksHole(float x0, float x1, float y0, float y1, int kind) { X0 = x0; X1 = x1; Y0 = y0; Y1 = y1; Kind = kind; }
        }

        /// <summary>A works building for the town, with its anchors. Replaces the plain shed (Warehouse, kept as the "before").</summary>
        static void Works(MeshBuilder mb, BuildingPlan p, System.Random rng, List<LocalAnchor> anchors, List<SignLabel> signs)
        {
            float hw = p.Width * 0.5f, h = p.Height;
            float dx = Mathf.Clamp(p.Doors[0], -hw + 1f, hw - 1f);
            p.Doors[0] = dx;
            // The plain shed this replaced took its turns at the town's dice; take them still, so nothing after it moves.
            int docks = Mathf.Max(1, Mathf.RoundToInt(p.Width / 9f));
            for (int i = 0; i < docks; i++)
            {
                float cx = -hw + (i + 0.5f) * p.Width / docks;
                if (Mathf.Abs(cx - dx) >= 2.6f && h > 5.6f) rng.NextDouble();
            }
            WorksBody(mb, p, signs, float.NaN, 0f, 0f, 0f);
            for (int k = 0; k < p.Doors.Count; k++)
            {
                string name = k < p.DoorAnchors.Count ? p.DoorAnchors[k] : null;
                if (!string.IsNullOrEmpty(name)) anchors.Add(new LocalAnchor(name, new Vector3(p.Doors[k], 0, 1.0f), 0));
            }
            if (!string.IsNullOrEmpty(p.Id)) anchors.Add(new LocalAnchor(p.Id, new Vector3(dx, 0, 1.0f), 0));
            foreach (var extra in p.ExtraAnchors) anchors.Add(new LocalAnchor(extra, new Vector3(dx, 0, 1.0f), 0));
        }

        /// <summary>
        /// The shell of a works with one small room you can walk into (Tri-County Freight's break room): the whole works,
        /// less a notch at the front from x0 to x1, nd deep and nh high, where the room is built. No doors, anchors or sign
        /// of its own: the room has the door, and the generator hangs the sign.
        /// </summary>
        public static void WorksShell(MeshBuilder mb, BuildingPlan p, float x0, float x1, float nd, float nh)
        {
            WorksBody(mb, p, null, x0, x1, nd, nh);
        }

        /// <summary>A fixed 0..1 from two numbers, for age marks that must not take the seed's draws.</summary>
        static float WorksH(float a, float b)
        {
            float v = Mathf.Sin(a * 12.9898f + b * 78.233f) * 43758.5453f;
            return v - Mathf.Floor(v);
        }

        static int WorksHash(string s)
        {
            int v = 17;
            if (s != null) foreach (char c in s) v = v * 31 + c;
            return v;
        }

        static void WorksBody(MeshBuilder mb, BuildingPlan p, List<SignLabel> signs, float nx0, float nx1, float nd, float nh)
        {
            float hw = p.Width * 0.5f, d = p.Depth, h = p.Height, yb = -p.Curb - Footing;
            bool notch = !float.IsNaN(nx0);
            float dx = p.Doors.Count > 0 ? p.Doors[0] : 0f;
            int seed = Mathf.RoundToInt(p.Width * 131f) * 7919 + Mathf.RoundToInt(p.Depth * 97f) * 104729 + Mathf.RoundToInt(p.Height * 53f) * 31
                + Mathf.RoundToInt(dx * 17f) + WorksHash(p.Id);
            var k = new Look { R = new System.Random(seed) };

            string wall = string.IsNullOrEmpty(p.Wall) ? "corrugated_grey" : p.Wall;
            bool brick = wall.StartsWith("brick") || wall == "stone" || wall == "stucco";
            string patch = wall == "corrugated_rust" ? "corrugated_grey" : "corrugated_rust";
            string infill = wall == "brick_red" ? "brick_tan" : (k.Chance(0.5f) ? "brick_red" : "brick_grey");
            string header = wall == "brick_red" ? "brick_brown" : "brick_red";

            // ---- What kind of top ----
            WorksTop top;
            float r = k.F(0f, 1f);
            if (brick) top = r < 0.34f ? WorksTop.Parapet : r < 0.58f ? WorksTop.Gable : (r < 0.8f && p.Width >= 12f) ? WorksTop.Monitor : (p.Width >= 13f && d >= 16f) ? WorksTop.Sawtooth : WorksTop.Gable;
            else top = r < 0.38f ? WorksTop.Gable : (r < 0.56f && p.Width >= 11f) ? WorksTop.Monitor : (r < 0.74f && p.Width <= 20f) ? WorksTop.Barrel : r < 0.9f ? WorksTop.Mono : (p.Width >= 13f ? WorksTop.Sawtooth : WorksTop.Gable);
            if (h < 4.5f && (top == WorksTop.Monitor || top == WorksTop.Sawtooth)) top = WorksTop.Gable;
            string roof = brick ? (k.Chance(0.5f) ? "tarpaper" : "corrugated_grey") : (k.Chance(0.6f) ? "corrugated_rust" : "corrugated_grey");

            // ---- An office on the front corner, the shed set back behind an apron ----
            float zf = 0f, ox0 = 1f, ox1 = 0f;
            if (!notch && p.Width >= 10f && d >= 16f && k.Chance(0.45f))
            {
                zf = -k.F(3.2f, 5f);
                float ow = k.F(3.4f, 5.2f);
                if (dx < 0f) { ox0 = -hw; ox1 = Mathf.Max(-hw + ow, dx + 1.3f); }
                else { ox1 = hw; ox0 = Mathf.Min(hw - ow, dx - 1.3f); }
                if (ox1 - ox0 > p.Width * 0.55f) { zf = 0f; ox0 = 1f; ox1 = 0f; }
            }
            bool office = ox1 > ox0;
            LastWorksSetback = -zf;
            LastWorksOffice = new Vector2(ox0, ox1);

            // Heights of the top, for the sign and the roof things.
            float rise = 0f;
            switch (top)
            {
                case WorksTop.Gable: case WorksTop.Monitor: rise = Mathf.Clamp(hw * (brick ? k.F(0.42f, 0.58f) : k.F(0.22f, 0.36f)), 0.8f, 4.5f); break;
                case WorksTop.Barrel: rise = Mathf.Clamp(p.Width * k.F(0.12f, 0.18f), 0.8f, 3.5f); break;
                case WorksTop.Mono: rise = Mathf.Clamp((d + zf) * k.F(0.06f, 0.1f), 0.8f, 2.5f); break;
                case WorksTop.Sawtooth: rise = Mathf.Clamp(p.Width / Mathf.Max(2, Mathf.RoundToInt(p.Width / 4.8f)) * 0.45f, 1.4f, 2.4f); break;
            }
            float pc1 = k.F(0.8f, 1.4f), pc2 = pc1 * k.F(0.45f, 0.65f);     // the stepped parapet's centre and shoulders

            // ---- The front's openings ----
            var holes = new List<WorksHole>();
            System.Func<float, float, bool> clear = (a, b) =>
            {
                if (a < -hw + 0.45f || b > hw - 0.45f) return false;
                if (office && b > ox0 - 0.4f && a < ox1 + 0.4f) return false;
                if (notch && b > nx0 - 0.6f && a < nx1 + 0.6f) return false;
                foreach (var o in holes) if (b > o.X0 - 0.45f && a < o.X1 + 0.45f) return false;
                return true;
            };
            if (notch) holes.Add(new WorksHole(nx0, nx1, yb, nh, 3));
            var officeDoors = new List<float>();
            for (int j = 0; j < p.Doors.Count && !notch; j++)
            {
                float x = j == 0 ? dx : Mathf.Clamp(p.Doors[j], -hw + 1f, hw - 1f);
                if (office && x > ox0 && x < ox1) { officeDoors.Add(x); continue; }
                holes.Add(new WorksHole(x - 0.5f, x + 0.5f, 0f, 2.2f, 0));
            }
            float bigTop = 2.4f;
            float bh = Mathf.Min(brick ? k.F(3.4f, 4.2f) : k.F(3.6f, 4.6f), h - 1.3f);
            if (bh < 2.6f) bh = h - 0.9f;
            if (bh >= 2.4f)
            {
                float bw = brick ? k.F(3.0f, 3.6f) : k.F(3.4f, 4.4f);
                int n = Mathf.Max(1, Mathf.RoundToInt(p.Width / k.F(7.5f, 10f)));
                for (int i = 0; i < n; i++)
                {
                    float cx = -hw + (i + 0.5f) * p.Width / n + k.F(-0.6f, 0.6f);
                    if (!clear(cx - bw * 0.5f, cx + bw * 0.5f))
                    {
                        // Slide it along until it fits, or give up on this one.
                        bool fit = false;
                        for (float s = 0.5f; s < 3.1f && !fit; s += 0.5f)
                        {
                            if (clear(cx + s - bw * 0.5f, cx + s + bw * 0.5f)) { cx += s; fit = true; }
                            else if (clear(cx - s - bw * 0.5f, cx - s + bw * 0.5f)) { cx -= s; fit = true; }
                        }
                        if (!fit) continue;
                    }
                    holes.Add(new WorksHole(cx - bw * 0.5f, cx + bw * 0.5f, 0f, bh, 1));
                    bigTop = Mathf.Max(bigTop, bh);
                }
            }

            // ---- The sign's place, worked out before the windows so none goes behind it ----
            float sx = office ? (dx < 0f ? (ox1 + hw) * 0.5f : (-hw + ox0) * 0.5f) : 0f;
            string text = p.Sign;
            float sw = string.IsNullOrEmpty(text) ? 0f : Mathf.Min(p.Width * 0.8f, Mathf.Max(3f, text.Length * 0.42f + 1.2f));
            float sy = Mathf.Max(bigTop + 0.45f, Mathf.Min(h - 1.0f, 3.7f));
            float room = TopAt(top, sx, hw, h, rise, pc1, pc2) - 0.25f;
            if (sy + 0.75f > room) sy = Mathf.Max(bigTop + 0.2f, room - 0.75f);
            if (notch && !string.IsNullOrEmpty(text)) { sx = 0f; sy = h - 1.95f; sw = Mathf.Min(p.Width - 2f, text.Length * 0.6f + 2f); }

            // ---- Windows in what is left ----
            float wy0, wy1, ww, pitch;
            if (brick) { wy0 = h < 4.8f ? 1.2f : 1.0f; wy1 = h < 4.8f ? h - 0.9f : Mathf.Min(h - 1.1f, k.F(3.4f, 4.2f)); ww = k.F(1.1f, 1.4f); pitch = k.F(2.2f, 2.8f); }
            else { wy0 = h < 4.4f ? 1.2f : h - 2.0f; wy1 = h < 4.4f ? 2.2f : h - 0.9f; ww = k.F(1.6f, 2.4f); pitch = ww + k.F(1.2f, 2.4f); }
            if (h - 2.0f < 2.4f) wy0 = Mathf.Min(wy0, 1.2f);
            for (float x = -hw + 0.9f + ww * 0.5f; x < hw - 0.9f - ww * 0.5f; x += pitch)
            {
                if (!clear(x - ww * 0.5f, x + ww * 0.5f)) continue;
                if (sw > 0f && Mathf.Abs(x - sx) < sw * 0.5f + ww * 0.5f + 0.2f && wy1 > sy - 0.2f && wy0 < sy + 0.95f) continue;
                holes.Add(new WorksHole(x - ww * 0.5f, x + ww * 0.5f, wy0, wy1, 2));
            }
            // High windows over the office, where the shed's wall shows above it.
            float oh = office ? Mathf.Min(h - 0.6f, k.F(3.0f, 3.6f)) : 0f;
            if (office && !brick && h - 2.0f > oh + 0.5f)
            {
                float x = (ox0 + ox1) * 0.5f;
                holes.Add(new WorksHole(x - ww * 0.5f, x + ww * 0.5f, h - 2.0f, h - 0.9f, 2));
            }
            holes.Sort((a, b) => a.X0.CompareTo(b.X0));

            // ---- The body ----
            float zw = zf - Wall;
            if (!notch) mb.Box(wall, new Vector3(-hw, yb, -d), new Vector3(hw, h, zw));
            else
            {
                mb.Box(wall, new Vector3(-hw, yb, -d), new Vector3(nx0, h, zw));
                mb.Box(wall, new Vector3(nx1, yb, -d), new Vector3(hw, h, zw));
                mb.Box(wall, new Vector3(nx0, yb, -d), new Vector3(nx1, h, -nd));
                mb.Box(wall, new Vector3(nx0, nh, -nd), new Vector3(nx1, h, zw));
            }
            float yt = top == WorksTop.Mono ? h + rise + 0.6f : h;
            WorksSlab(mb, wall, -hw, hw, zf, Wall, yb, yt, holes);
            foreach (var o in holes) WorksFill(mb, k, o, zf, brick, wall, patch, infill, header, p.Vacant);

            // Base course (brick) or kick wall (tin) along the foot of the front, not across a door.
            float cur = -hw;
            for (int i = 0; i <= holes.Count; i++)
            {
                float stop = i < holes.Count ? holes[i].X0 : hw;
                if (i < holes.Count && holes[i].Y0 > 0.5f) continue;
                if (stop - cur > 0.05f)
                {
                    mb.Box("concrete", new Vector3(cur, -0.4f, zf - 0.02f), new Vector3(stop, brick ? 0.5f : 0.6f, zf + (brick ? 0.07f : 0.05f)));
                    if (stop - cur > 0.8f) mb.PanelFront("wear_base", cur, stop, brick ? 0.5f : 0.6f, brick ? 1.5f : 1.7f, zf + 0.012f, (stop - cur) / 3f);
                }
                if (i < holes.Count) cur = holes[i].X1;
            }

            // Age that the seed's draws do not decide (so the rest of the look stays as it was): rust run down the wall
            // from the steel head of each big opening, and dirty run-off from the eaves.
            foreach (var o in holes)
            {
                if (o.Y1 > h - 0.5f || o.X1 - o.X0 < 1.6f) continue;
                foreach (float x in new[] { o.X0 - 0.62f, o.X1 + 0.12f })
                    if (WorksH(x, o.Y1 + p.Width) < 0.7f && Solid(holes, x, x + 0.5f, o.Y1 - 1.6f, o.Y1 + 0.3f))
                        mb.PanelFront("wear_rust", x, x + 0.5f, o.Y1 - WorksH(o.Y1, x) * 1.4f - 0.6f, o.Y1 + 0.25f, zf + 0.014f);
            }
            for (float x = -hw + 0.6f; x < hw - 1.4f; x += 2.2f + WorksH(x, h) * 2.4f)
                if (Solid(holes, x, x + 1.0f, h - 2.6f, h)) mb.PanelFront(brick ? "wear_streak" : "wear_rust", x, x + 1.0f, h - 1.2f - WorksH(h, x) * 1.8f, h - 0.15f, zf + 0.013f);

            // Brick: piers between the openings, a corbelled band at the eaves. Tin: corner trims, streaks, a patched sheet.
            if (brick)
            {
                float pierTop = top == WorksTop.Parapet ? h - 0.55f : h - 0.1f;
                var piers = new List<float> { -hw + 0.28f, hw - 0.28f };
                for (int i = 0; i + 1 < holes.Count; i++)
                    if (holes[i].Kind == 1 || holes[i + 1].Kind == 1) { float g0 = holes[i].X1, g1 = holes[i + 1].X0; if (g1 - g0 > 0.9f) piers.Add((g0 + g1) * 0.5f); }
                foreach (float x in piers) mb.Box(wall, new Vector3(x - 0.27f, 0.5f, zf), new Vector3(x + 0.27f, pierTop, zf + 0.12f));
                mb.Box(wall, new Vector3(-hw, h - 0.55f, zf), new Vector3(hw, h - 0.35f, zf + 0.14f));
                mb.Box(wall, new Vector3(-hw, h - 0.35f, zf), new Vector3(hw, h - 0.2f, zf + 0.2f));
            }
            else
            {
                mb.Box("metal_dark", new Vector3(-hw - 0.04f, 0.6f, zf - 0.12f), new Vector3(-hw + 0.1f, yt, zf + 0.04f));
                mb.Box("metal_dark", new Vector3(hw - 0.1f, 0.6f, zf - 0.12f), new Vector3(hw + 0.04f, yt, zf + 0.04f));
                int streaks = 2 + k.Int(3);
                for (int i = 0; i < streaks; i++)
                {
                    float x = k.F(-hw + 0.4f, hw - 1.3f);
                    if (!Solid(holes, x, x + 0.9f, h - 3f, h)) continue;
                    mb.PanelFront("wear_rust", x, x + 0.9f, h - k.F(1.6f, 3.0f), h - 0.15f, zf + 0.012f);
                }
                if (k.Chance(0.6f))
                {
                    float x = k.F(-hw + 0.5f, hw - 1.6f), y = k.F(0.6f, 1.2f), tall = k.F(1.5f, 2.6f);
                    if (Solid(holes, x, x + 1.1f, y, y + tall)) mb.Box(patch, new Vector3(x, y, zf), new Vector3(x + 1.1f, Mathf.Min(y + tall, yt - 0.1f), zf + 0.025f));
                }
            }

            // ---- The top ----
            float ov = brick ? 0.15f : 0.35f, fo = brick ? 0.12f : 0.3f;
            float ez0 = -d - fo, ez1 = zf + fo;
            float ridge = h + rise;
            switch (top)
            {
                case WorksTop.Gable:
                case WorksTop.Monitor:
                {
                    float s = rise / hw;
                    mb.TriFacing(wall, new Vector3(-hw, h, zf), new Vector3(hw, h, zf), new Vector3(0, ridge, zf), Vector3.forward);
                    mb.TriFacing(wall, new Vector3(-hw, h, -d), new Vector3(hw, h, -d), new Vector3(0, ridge, -d), Vector3.back);
                    float ey = h - ov * s;
                    WorksRoof(mb, roof, new Vector3(-hw - ov, ey, ez0), new Vector3(-hw - ov, ey, ez1), new Vector3(0, ridge, ez1), new Vector3(0, ridge, ez0), new Vector3(-rise, hw, 0));
                    WorksRoof(mb, roof, new Vector3(hw + ov, ey, ez0), new Vector3(hw + ov, ey, ez1), new Vector3(0, ridge, ez1), new Vector3(0, ridge, ez0), new Vector3(rise, hw, 0));
                    string edge = brick ? "concrete" : "metal_dark";
                    foreach (float sg in new[] { -1f, 1f })
                    {
                        mb.Beam(edge, new Vector3(sg * (hw + ov), ey, ez1 + 0.04f), new Vector3(0, ridge + 0.05f, ez1 + 0.04f), brick ? 0.2f : 0.1f);
                        mb.Beam("metal_dark", new Vector3(sg * (hw + ov), ey, ez0 - 0.04f), new Vector3(0, ridge + 0.05f, ez0 - 0.04f), 0.1f);
                        // Gutter and a downpipe at the front corner.
                        mb.Box("metal_dark", new Vector3(sg * (hw + ov) - 0.07f, ey - 0.16f, ez0), new Vector3(sg * (hw + ov) + 0.07f, ey, ez1));
                        float px = sg * (hw + 0.07f);
                        mb.Beam("metal_dark", new Vector3(px, ey - 0.12f, zf - 0.35f), new Vector3(px, 0.15f, zf - 0.35f), 0.1f);
                    }
                    // A louvred vent high in the gable.
                    if (rise > 1.4f)
                    {
                        float ly = h + rise * 0.3f, lw = Mathf.Min(1.2f, rise * 0.5f);
                        mb.Box(brick ? "concrete" : "metal_dark", new Vector3(-lw * 0.5f - 0.06f, ly - 0.06f, zf - 0.02f), new Vector3(lw * 0.5f + 0.06f, ly + lw * 0.7f + 0.06f, zf + 0.05f));
                        for (float y = ly + 0.06f; y < ly + lw * 0.7f; y += 0.14f)
                            mb.Box("metal_dark", new Vector3(-lw * 0.5f, y, zf + 0.05f), new Vector3(lw * 0.5f, y + 0.05f, zf + 0.09f));
                    }
                    if (top == WorksTop.Monitor)
                    {
                        float mh = Mathf.Clamp(p.Width * 0.15f, 1.2f, 3f), mz0 = -d + 0.8f, mz1 = zf - 0.8f;
                        float mb0 = ridge - mh * s - 0.05f, mt = ridge + k.F(0.9f, 1.3f), mr = mh * 0.35f;
                        string mwall = brick ? "corrugated_grey" : wall;
                        mb.Box(mwall, new Vector3(-mh, mb0, mz0), new Vector3(mh, mt, mz1));
                        mb.PanelSide("glass_blind", mh + 0.01f, mz0 + 0.4f, mz1 - 0.4f, mt - 0.75f, mt - 0.15f, true, (mz1 - mz0) / 1.4f);
                        mb.PanelSide("glass_blind", -mh - 0.01f, mz0 + 0.4f, mz1 - 0.4f, mt - 0.75f, mt - 0.15f, false, (mz1 - mz0) / 1.4f);
                        float ms = mr / mh;
                        WorksRoof(mb, roof, new Vector3(-mh - 0.25f, mt - 0.25f * ms, mz0 - 0.25f), new Vector3(-mh - 0.25f, mt - 0.25f * ms, mz1 + 0.25f), new Vector3(0, mt + mr, mz1 + 0.25f), new Vector3(0, mt + mr, mz0 - 0.25f), new Vector3(-mr, mh, 0));
                        WorksRoof(mb, roof, new Vector3(mh + 0.25f, mt - 0.25f * ms, mz0 - 0.25f), new Vector3(mh + 0.25f, mt - 0.25f * ms, mz1 + 0.25f), new Vector3(0, mt + mr, mz1 + 0.25f), new Vector3(0, mt + mr, mz0 - 0.25f), new Vector3(mr, mh, 0));
                        mb.TriFacing(mwall, new Vector3(-mh, mt, mz1), new Vector3(mh, mt, mz1), new Vector3(0, mt + mr, mz1), Vector3.forward);
                        mb.TriFacing(mwall, new Vector3(-mh, mt, mz0), new Vector3(mh, mt, mz0), new Vector3(0, mt + mr, mz0), Vector3.back);
                        ridge = mt + mr;
                    }
                    break;
                }
                case WorksTop.Sawtooth:
                {
                    int n = Mathf.Max(2, Mathf.RoundToInt(p.Width / 4.8f));
                    float pw = p.Width / n, t = rise;
                    for (int i = 0; i < n; i++)
                    {
                        float a = -hw + i * pw, b = a + pw;
                        WorksRoof(mb, roof, new Vector3(a, h, -d - 0.1f), new Vector3(a, h, zf + 0.1f), new Vector3(b, h + t, zf + 0.1f), new Vector3(b, h + t, -d - 0.1f), new Vector3(-t, pw, 0), false);
                        mb.PanelSide("glass_blind", b + 0.005f, -d + 0.3f, zf - 0.3f, h + 0.15f, h + t - 0.1f, true, (d + zf) / 1.6f);
                        mb.TriFacing(wall, new Vector3(a, h, zf), new Vector3(b, h, zf), new Vector3(b, h + t, zf), Vector3.forward);
                        mb.TriFacing(wall, new Vector3(a, h, -d), new Vector3(b, h, -d), new Vector3(b, h + t, -d), Vector3.back);
                        mb.Beam("concrete", new Vector3(a, h, zf + 0.05f), new Vector3(b, h + t, zf + 0.05f), 0.16f);
                        mb.Box("metal_dark", new Vector3(b - 0.06f, h, zf - 0.02f), new Vector3(b + 0.06f, h + t + 0.05f, zf + 0.12f));
                    }
                    ridge = h + t;
                    break;
                }
                case WorksTop.Barrel:
                {
                    const int seg = 8;
                    float span = p.Width + ov * 2f;
                    var pts = new Vector2[seg + 1];
                    for (int i = 0; i <= seg; i++)
                    {
                        float x = -hw - ov + i * span / seg;
                        pts[i] = new Vector2(x, h + rise * (1f - (x / hw) * (x / hw)));
                    }
                    for (int i = 0; i < seg; i++)
                    {
                        Vector2 a = pts[i], b = pts[i + 1];
                        var nrm = new Vector3(-(b.y - a.y), b.x - a.x, 0);
                        WorksRoof(mb, roof, new Vector3(a.x, a.y, ez0), new Vector3(a.x, a.y, ez1), new Vector3(b.x, b.y, ez1), new Vector3(b.x, b.y, ez0), nrm);
                        mb.Beam("metal_dark", new Vector3(a.x, a.y, ez1 + 0.03f), new Vector3(b.x, b.y, ez1 + 0.03f), 0.08f);
                        // The end walls, in upright strips under the curve.
                        float x0 = Mathf.Clamp(a.x, -hw, hw), x1 = Mathf.Clamp(b.x, -hw, hw);
                        if (x1 - x0 < 0.01f) continue;
                        float y0 = h + rise * (1f - (x0 / hw) * (x0 / hw)), y1 = h + rise * (1f - (x1 / hw) * (x1 / hw));
                        mb.QuadFacing(wall, new Vector3(x0, h, zf), new Vector3(x1, h, zf), new Vector3(x1, y1, zf), new Vector3(x0, y0, zf), Vector3.forward);
                        mb.QuadFacing(wall, new Vector3(x0, h, -d), new Vector3(x1, h, -d), new Vector3(x1, y1, -d), new Vector3(x0, y0, -d), Vector3.back);
                    }
                    break;
                }
                case WorksTop.Mono:
                {
                    // The front stands up past the roof as a false front; the roof falls away to the back.
                    float back = h - fo * rise / (d + zf);
                    WorksRoof(mb, roof, new Vector3(-hw - ov, h + rise, zw), new Vector3(hw + ov, h + rise, zw), new Vector3(hw + ov, back, ez0), new Vector3(-hw - ov, back, ez0), new Vector3(0, d + zf, -rise));
                    mb.TriFacing(wall, new Vector3(-hw, h, -d), new Vector3(-hw, h, zw), new Vector3(-hw, h + rise, zw), Vector3.left);
                    mb.TriFacing(wall, new Vector3(hw, h, -d), new Vector3(hw, h, zw), new Vector3(hw, h + rise, zw), Vector3.right);
                    mb.Box(brick ? "concrete" : "metal_dark", new Vector3(-hw - 0.05f, yt, zf - Wall - 0.05f), new Vector3(hw + 0.05f, yt + 0.1f, zf + 0.06f));
                    ridge = yt;
                    break;
                }
                case WorksTop.Parapet:
                {
                    float pt = 0.4f;
                    mb.Box(wall, new Vector3(-hw, h, -d), new Vector3(-hw + 0.3f, h + pt, zw));
                    mb.Box(wall, new Vector3(hw - 0.3f, h, -d), new Vector3(hw, h + pt, zw));
                    mb.Box(wall, new Vector3(-hw + 0.3f, h, -d), new Vector3(hw - 0.3f, h + pt, -d + 0.3f));
                    mb.Box("concrete", new Vector3(-hw - 0.04f, h + pt, -d - 0.04f), new Vector3(-hw + 0.34f, h + pt + 0.08f, zw));
                    mb.Box("concrete", new Vector3(hw - 0.34f, h + pt, -d - 0.04f), new Vector3(hw + 0.04f, h + pt + 0.08f, zw));
                    // The front parapet steps up to the middle.
                    float[] xs = { -hw, -hw * 0.62f, -hw * 0.28f, hw * 0.28f, hw * 0.62f, hw };
                    float[] ys = { pt, pc2, pc1, pc2, pt };
                    for (int i = 0; i < 5; i++)
                    {
                        mb.Box(wall, new Vector3(xs[i], h, zw), new Vector3(xs[i + 1], h + ys[i], zf));
                        mb.Box("concrete", new Vector3(xs[i] - 0.04f, h + ys[i], zw - 0.04f), new Vector3(xs[i + 1] + 0.04f, h + ys[i] + 0.1f, zf + 0.07f));
                    }
                    // A scupper and its downpipe on one side.
                    float sxp = k.Chance(0.5f) ? -hw - 0.06f : hw + 0.06f;
                    mb.Beam("metal_dark", new Vector3(sxp, h - 0.1f, zf - 1.2f), new Vector3(sxp, 0.15f, zf - 1.2f), 0.1f);
                    ridge = h + pc1 + 0.1f;
                    break;
                }
            }

            // ---- The sides: never the front's dress ----
            bool ghostLeft = brick && h > 4.5f && k.Chance(0.5f);
            foreach (float sg in new[] { -1f, 1f })
            {
                float x = sg * hw;
                bool plusX = sg > 0f;
                bool ghost = ghostLeft && sg < 0f;
                int bays = Mathf.Max(1, Mathf.FloorToInt((d + zf - 1f) / 4.5f));
                float bay = (d + zf - 1f) / bays;
                for (int i = 0; i < bays; i++)
                {
                    float z0 = zf - 0.5f - (i + 1) * bay, z1 = z0 + bay;
                    if (brick && !ghost) mb.Box(wall, new Vector3(plusX ? x : x - 0.1f, 0.5f, z1 - 0.25f), new Vector3(plusX ? x + 0.1f : x, h - 0.1f, z1 + 0.25f));
                    if (ghost && z1 > zf - 10f) continue;
                    float roll = k.F(0f, 1f);
                    if (roll < 0.45f) continue;                         // the sides are mostly blank
                    float wz0 = z0 + bay * 0.5f - 0.7f, wz1 = z0 + bay * 0.5f + 0.7f, sy0 = brick ? Mathf.Min(2.4f, h - 2.4f) : h - 1.9f, sy1 = h - 0.9f;
                    if (sy1 - sy0 < 0.7f) continue;
                    string fill = roll < 0.6f ? (brick ? infill : "plywood_old") : "glass_blind";
                    float o = plusX ? 0.01f : -0.01f;
                    if (fill == infill) mb.Box(infill, new Vector3(plusX ? x : x - 0.03f, sy0, wz0), new Vector3(plusX ? x + 0.03f : x, sy1, wz1));
                    else mb.PanelSide(fill, x + o, wz0, wz1, sy0, sy1, plusX);
                    mb.Box(brick ? "concrete" : "metal_dark", new Vector3(plusX ? x : x - 0.07f, sy0 - 0.08f, wz0 - 0.08f), new Vector3(plusX ? x + 0.07f : x, sy0, wz1 + 0.08f));
                    mb.Box(brick ? header : "metal_dark", new Vector3(plusX ? x : x - 0.05f, sy1, wz0 - 0.1f), new Vector3(plusX ? x + 0.05f : x, sy1 + 0.2f, wz1 + 0.1f));
                }
                if (ghost)
                {
                    float len = Mathf.Min(d + zf - 2f, 9f), tall = len * 0.5f, gt = Mathf.Min(h - 0.3f, 1.2f + tall);
                    mb.PanelSide("ghost_" + (1 + k.Int(6)), x - 0.02f, zf - 1f - len, zf - 1f, gt - tall, gt, false);
                }
                if (!brick && k.Chance(0.5f))
                {
                    float z = k.F(-d + 1f, zf - 2.5f), y = k.F(0.6f, 1.4f);
                    mb.Box(patch, new Vector3(plusX ? x : x - 0.025f, y, z), new Vector3(plusX ? x + 0.025f : x, y + k.F(1.6f, 2.6f), z + 1.1f));
                }
            }

            // ---- The back: a shut steel door, perhaps a roll door, nothing else ----
            {
                float bx = k.F(-hw + 1.2f, hw - 1.2f);
                mb.Box("trim_dark", new Vector3(bx - 0.55f, 0f, -d - 0.06f), new Vector3(bx + 0.55f, 2.2f, -d));
                mb.PanelBack("door_steel", bx - 0.48f, bx + 0.48f, 0f, 2.15f, -d - 0.065f);
                if (p.Width >= 10f && h > 4.2f && k.Chance(0.6f))
                {
                    float rx = bx > 0f ? bx - 4f : bx + 4f, rw = 1.7f, rh = Mathf.Min(3.6f, h - 1f);
                    if (rx - rw > -hw + 0.4f && rx + rw < hw - 0.4f)
                    {
                        mb.Box("metal_dark", new Vector3(rx - rw - 0.12f, rh, -d - 0.32f), new Vector3(rx + rw + 0.12f, rh + 0.4f, -d));
                        mb.PanelBack("rollup", rx - rw, rx + rw, 0f, rh, -d - 0.03f);
                    }
                }
            }

            // ---- Things on the roof ----
            float vy = TopAt(top, 0f, hw, h, rise, pc1, pc2);
            if (top == WorksTop.Parapet || top == WorksTop.Sawtooth) vy = h + (top == WorksTop.Sawtooth ? rise * 0.5f : 0f);
            int vents = top == WorksTop.Monitor ? 0 : k.Int(3);
            for (int i = 0; i < vents; i++)
            {
                float z = Mathf.Lerp(-d + 2f, zf - 2f, (i + 0.5f) / vents) + k.F(-1f, 1f);
                float vx = top == WorksTop.Gable || top == WorksTop.Barrel ? 0f : k.F(-hw + 1f, hw - 1f);
                float vb = top == WorksTop.Mono ? h + rise * Mathf.InverseLerp(-d, zw, z) : vy;
                mb.Prism("metal", new Vector3(vx, vb - 0.1f, z), 0.22f, 0.65f, 6);
                mb.Prism("metal_dark", new Vector3(vx, vb + 0.55f, z), 0.38f, 0.1f, 6, 0.1f);
            }
            if (k.Chance(0.55f))
            {
                // A stove's flue through the roof near the back, or a brick chimney for an old boiler.
                float fx = k.F(-hw * 0.6f, hw * 0.6f), fz = -d + k.F(1.5f, 4f), fy = TopAt(top, fx, hw, h, rise, pc1, pc2);
                if (top == WorksTop.Mono) fy = h + 0.2f;
                if (top == WorksTop.Sawtooth || top == WorksTop.Parapet) fy = h + (top == WorksTop.Sawtooth ? rise : pc1);
                if (brick && k.Chance(0.5f)) mb.Box(wall, new Vector3(fx - 0.45f, h - 0.5f, fz - 0.45f), new Vector3(fx + 0.45f, fy + 1.8f, fz + 0.45f));
                else mb.Prism("metal_dark", new Vector3(fx, fy - 0.3f, fz), 0.1f, 2.2f, 6);
            }

            // ---- The office, its apron, and the light over the door ----
            if (office)
            {
                mb.Box("concrete", new Vector3(-hw, -p.Curb - 0.3f, zf), new Vector3(hw, 0.01f, 0f));
                string om = brick ? (k.Chance(0.5f) ? "block" : "siding_cream") : (k.Chance(0.5f) ? "block" : "brick_tan");
                const float ot = 0.2f;
                mb.Box(om, new Vector3(ox0, yb, zf), new Vector3(ox1, oh, -ot));
                var oholes = new List<WorksHole>();
                foreach (float x in officeDoors) oholes.Add(new WorksHole(x - 0.48f, x + 0.48f, 0f, 2.15f, 0));
                float g0 = ox0 + 0.4f, g1 = ox1 - 0.4f;
                foreach (var o in oholes) { if (o.X0 - g0 > g1 - o.X1) g1 = o.X0 - 0.35f; else g0 = o.X1 + 0.35f; }
                if (g1 - g0 > 1.3f)
                {
                    float wc = (g0 + g1) * 0.5f, owd = Mathf.Min(1.8f, g1 - g0 - 0.2f);
                    oholes.Add(new WorksHole(wc - owd * 0.5f, wc + owd * 0.5f, 1.0f, 2.1f, 2));
                }
                oholes.Sort((a, b) => a.X0.CompareTo(b.X0));
                WorksSlab(mb, om, ox0, ox1, 0f, ot, yb, oh, oholes);
                foreach (var o in oholes) WorksFill(mb, k, o, 0f, false, om, patch, infill, header, false);
                mb.Box("tarpaper", new Vector3(ox0 - 0.05f, oh, zf), new Vector3(ox1 + 0.05f, oh + 0.12f, 0.06f));
                mb.Box("metal_dark", new Vector3(ox0 - 0.07f, oh - 0.06f, 0f), new Vector3(ox1 + 0.07f, oh + 0.16f, 0.09f));
                // The office's own side, seen across the apron: a small window.
                float sideX = dx < 0f ? ox1 : ox0;
                bool sidePlus = dx < 0f;
                mb.PanelSide("glass_blind", sideX + (sidePlus ? 0.01f : -0.01f), zf * 0.5f - 0.5f, zf * 0.5f + 0.5f, 1.1f, 2.0f, sidePlus);
                foreach (float x in officeDoors) WorksLight(mb, x, 2.6f, 0f);
            }
            foreach (var o in holes) if (o.Kind == 0) WorksLight(mb, (o.X0 + o.X1) * 0.5f, o.Y1 + 0.4f, zf);

            // ---- The sign ----
            if (signs != null && !string.IsNullOrEmpty(text))
            {
                string picture = SignPicture(text);
                string shaped = SignPicture(text, "signcut_");
                if (shaped != null)
                {
                    float wide = Mathf.Min(p.Width - 0.8f, 4.6f), tall = wide * 0.5f;
                    mb.PanelFront(shaped, sx - wide * 0.5f, sx + wide * 0.5f, sy - 0.3f, sy - 0.3f + tall, zf + 0.14f);
                }
                else if (picture != null)
                {
                    float wide = Mathf.Min(p.Width - 0.8f, 4.4f), tall = wide / 4f;
                    mb.Box("trim_dark", new Vector3(sx - wide * 0.5f - 0.05f, sy - 0.05f, zf), new Vector3(sx + wide * 0.5f + 0.05f, sy + tall + 0.05f, zf + 0.1f));
                    mb.PanelFront(picture, sx - wide * 0.5f, sx + wide * 0.5f, sy, sy + tall, zf + 0.105f);
                }
                else
                {
                    // Painted on a board bolted to the wall, or straight on the brick.
                    bool board = !brick || k.Chance(0.5f);
                    if (board) mb.Box(p.SignMat, new Vector3(sx - sw * 0.5f, sy, zf), new Vector3(sx + sw * 0.5f, sy + 0.7f, zf + 0.12f));
                    bool light = !board || p.SignMat == "sign_white";
                    signs.Add(new SignLabel { Text = text, Position = new Vector3(sx, sy + 0.35f, zf + (board ? 0.135f : 0.03f)), Height = 0.42f, MaxWidth = sw - 0.5f, Color = light && board ? new Color(0.16f, 0.15f, 0.15f) : new Color(0.84f, 0.82f, 0.74f) });
                }
            }
        }

        /// <summary>The height of a works' top at x along its front, for what has to fit under it.</summary>
        static float TopAt(WorksTop top, float x, float hw, float h, float rise, float pc1, float pc2)
        {
            switch (top)
            {
                case WorksTop.Gable: case WorksTop.Monitor: return h + rise * (1f - Mathf.Abs(x) / hw);
                case WorksTop.Barrel: return h + rise * (1f - (x / hw) * (x / hw));
                case WorksTop.Mono: return h + rise + 0.6f;
                case WorksTop.Parapet: return h + (Mathf.Abs(x) < hw * 0.28f ? pc1 : Mathf.Abs(x) < hw * 0.62f ? pc2 : 0.4f);
                default: return h;
            }
        }

        /// <summary>True when nothing is cut out of the front between x0 and x1, y0 and y1.</summary>
        static bool Solid(List<WorksHole> holes, float x0, float x1, float y0, float y1)
        {
            foreach (var o in holes) if (x1 > o.X0 - 0.1f && x0 < o.X1 + 0.1f && y1 > o.Y0 - 0.1f && y0 < o.Y1 + 0.1f) return false;
            return true;
        }

        /// <summary>A roof sheet with its underside, so it is there from below as well.</summary>
        static void WorksRoof(MeshBuilder mb, string mat, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward, bool under = true)
        {
            mb.QuadFacing(mat, a, b, c, d, outward);
            if (under) mb.QuadFacing("metal_dark", a, b, c, d, -outward);
        }

        /// <summary>
        /// A front wall from x0 to x1 with its outside face at z and the given thickness, from y0 to y1, built round the
        /// openings (sorted, none overlapping) so each one has real reveals.
        /// </summary>
        static void WorksSlab(MeshBuilder mb, string mat, float x0, float x1, float z, float thick, float y0, float y1, List<WorksHole> holes)
        {
            float cur = x0, zi = z - thick;
            foreach (var o in holes)
            {
                if (o.X0 > cur) mb.Box(mat, new Vector3(cur, y0, zi), new Vector3(o.X0, y1, z));
                mb.Box(mat, new Vector3(o.X0, y0, zi), new Vector3(o.X1, o.Y0, z));
                mb.Box(mat, new Vector3(o.X0, o.Y1, zi), new Vector3(o.X1, y1, z));
                cur = Mathf.Max(cur, o.X1);
            }
            if (x1 > cur) mb.Box(mat, new Vector3(cur, y0, zi), new Vector3(x1, y1, z));
        }

        /// <summary>What fills one opening, set back in its reveal, with what stands forward of it.</summary>
        static void WorksFill(MeshBuilder mb, Look k, WorksHole o, float z, bool brick, string wall, string patch, string infill, string header, bool vacant)
        {
            float x0 = o.X0, x1 = o.X1, y0 = o.Y0, y1 = o.Y1, xm = (x0 + x1) * 0.5f;
            switch (o.Kind)
            {
                case 0:
                    mb.Box("trim_dark", new Vector3(x0 - 0.07f, 0f, z - 0.02f), new Vector3(x0, y1, z + 0.035f));
                    mb.Box("trim_dark", new Vector3(x1, 0f, z - 0.02f), new Vector3(x1 + 0.07f, y1, z + 0.035f));
                    mb.PanelFront("door_steel", x0, x1, 0f, y1, z - 0.12f);
                    mb.Box(brick ? "concrete" : "metal_dark", new Vector3(x0 - 0.15f, y1, z - 0.02f), new Vector3(x1 + 0.15f, y1 + 0.2f, z + 0.05f));
                    if (!brick) mb.Box("metal_dark", new Vector3(x0 - 0.35f, y1 + 0.3f, z), new Vector3(x1 + 0.35f, y1 + 0.37f, z + 0.65f));
                    break;
                case 1:
                {
                    float v = k.F(0f, 1f);
                    if (brick)
                    {
                        // The old opening's arch, whatever is in it now.
                        WorksArch(mb, header, x0, x1, y1, z, 0.32f);
                        if (v < 0.25f)
                        {
                            mb.Box(infill, new Vector3(x0, y0, z - Wall), new Vector3(x1, y1, z - 0.06f));
                            if (k.Chance(0.5f)) { mb.Box("trim_dark", new Vector3(xm - 0.5f, 0f, z - 0.07f), new Vector3(xm + 0.5f, 2.1f, z - 0.04f)); mb.PanelFront("door_steel", xm - 0.45f, xm + 0.45f, 0f, 2.05f, z - 0.035f); }
                        }
                        else if (v < 0.65f)
                        {
                            mb.PanelFront("rollup", x0, x1, 0f, y1, z - 0.16f);
                            mb.Box("metal_dark", new Vector3(x0 - 0.25f, y1 - 0.25f, z - 0.02f), new Vector3(x1 + 0.25f, y1, z + 0.06f));
                            WorksBollards(mb, x0, x1, z);
                        }
                        else
                        {
                            mb.Box("wood_grey", new Vector3(x0, 0.02f, z - 0.17f), new Vector3(xm - 0.01f, y1, z - 0.1f));
                            mb.Box("wood_grey", new Vector3(xm + 0.01f, 0.02f, z - 0.17f), new Vector3(x1, y1, z - 0.1f));
                            foreach (float hy in new[] { 0.5f, y1 - 0.6f })
                            {
                                mb.Box("metal_dark", new Vector3(x0 + 0.05f, hy, z - 0.1f), new Vector3(x0 + 0.9f, hy + 0.08f, z - 0.08f));
                                mb.Box("metal_dark", new Vector3(x1 - 0.9f, hy, z - 0.1f), new Vector3(x1 - 0.05f, hy + 0.08f, z - 0.08f));
                            }
                        }
                    }
                    else
                    {
                        if (v < 0.55f)
                        {
                            mb.Box("metal_dark", new Vector3(x0 - 0.15f, y1, z), new Vector3(x1 + 0.15f, y1 + 0.45f, z + 0.35f));
                            mb.Box("metal_dark", new Vector3(x0 - 0.1f, 0f, z), new Vector3(x0, y1, z + 0.12f));
                            mb.Box("metal_dark", new Vector3(x1, 0f, z), new Vector3(x1 + 0.1f, y1, z + 0.12f));
                            mb.PanelFront("rollup", x0, x1, 0f, y1, z - 0.14f);
                            if (k.Chance(0.5f)) WorksBollards(mb, x0, x1, z);
                        }
                        else if (v < 0.85f)
                        {
                            // A sliding door hung on a track; the track runs on to one side for it to open along.
                            bool left = k.Chance(0.5f);
                            float w = x1 - x0;
                            mb.PanelFront("plain_dark", x0, x1, 0f, y1, z - 0.2f);
                            mb.Box(patch, new Vector3(x0 - 0.1f, 0.05f, z + 0.06f), new Vector3(x1 + 0.1f, y1 + 0.15f, z + 0.12f));
                            mb.Box("metal_dark", new Vector3(left ? x0 - w * 0.6f : x0 - 0.3f, y1 + 0.2f, z), new Vector3(left ? x1 + 0.3f : x1 + w * 0.6f, y1 + 0.32f, z + 0.18f));
                            mb.Box("metal_dark", new Vector3(xm - 0.04f, 0.9f, z + 0.12f), new Vector3(xm + 0.04f, 1.4f, z + 0.16f));
                        }
                        else
                        {
                            // Boarded where the roll door was; its hood is still up there.
                            mb.Box("metal_dark", new Vector3(x0 - 0.15f, y1, z), new Vector3(x1 + 0.15f, y1 + 0.45f, z + 0.35f));
                            mb.PanelFront("plywood_old", x0, x1, 0f, y1, z - 0.08f, (x1 - x0) / 1.22f, y1 / 2.44f);
                        }
                    }
                    break;
                }
                case 2:
                {
                    float v = k.F(0f, 1f), shut = brick ? 0.18f + (vacant ? 0.2f : 0f) : 0.1f, boarded = 0.15f + (vacant ? 0.2f : 0f);
                    if (brick) WorksArch(mb, header, x0, x1, y1, z, 0.16f);
                    else mb.Box("metal_dark", new Vector3(x0 - 0.06f, y1, z), new Vector3(x1 + 0.06f, y1 + 0.06f, z + 0.06f));
                    mb.Box(brick ? "concrete" : "metal_dark", new Vector3(x0 - 0.08f, y0 - 0.08f, z - 0.02f), new Vector3(x1 + 0.08f, y0, z + 0.06f));
                    if (brick && v < shut) mb.Box(infill, new Vector3(x0, y0, z - Wall), new Vector3(x1, y1, z - 0.05f));
                    else if (v < shut + boarded) mb.PanelFront("plywood_old", x0, x1, y0, y1, z - 0.12f);
                    else
                    {
                        mb.PanelFront(k.Chance(0.6f) ? "glass_blind" : "glass", x0, x1, y0, y1, z - 0.17f);
                        mb.Box("trim_dark", new Vector3(xm - 0.03f, y0, z - 0.17f), new Vector3(xm + 0.03f, y1, z - 0.13f));
                        mb.Box("trim_dark", new Vector3(x0, (y0 + y1) * 0.5f - 0.03f, z - 0.17f), new Vector3(x1, (y0 + y1) * 0.5f + 0.03f, z - 0.13f));
                        if (k.Chance(0.25f)) mb.PanelFront("plywood_old", x0, xm, y0, (y0 + y1) * 0.5f, z - 0.125f);    // one pane out, boarded
                    }
                    break;
                }
            }
        }

        /// <summary>A shallow brick arch over an opening, in steps, standing a little proud of the wall.</summary>
        static void WorksArch(MeshBuilder mb, string mat, float x0, float x1, float y, float z, float rise)
        {
            const int steps = 5;
            float w = (x1 - x0 + 0.5f) / steps, a = x0 - 0.25f;
            for (int i = 0; i < steps; i++)
            {
                float c = (i + 0.5f) / steps * 2f - 1f;
                float lift = rise * (1f - c * c);
                mb.Box(mat, new Vector3(a + i * w, y, z - 0.01f), new Vector3(a + (i + 1) * w, y + 0.28f + lift, z + 0.04f));
            }
        }

        static void WorksBollards(MeshBuilder mb, float x0, float x1, float z)
        {
            mb.Prism("paint_yellow", new Vector3(x0 - 0.3f, 0f, z + 0.35f), 0.11f, 1.0f, 6);
            mb.Prism("paint_yellow", new Vector3(x1 + 0.3f, 0f, z + 0.35f), 0.11f, 1.0f, 6);
        }

        /// <summary>A caged wall light over a door.</summary>
        static void WorksLight(MeshBuilder mb, float x, float y, float z)
        {
            mb.Box("metal_dark", new Vector3(x - 0.11f, y + 0.12f, z), new Vector3(x + 0.11f, y + 0.16f, z + 0.2f));
            mb.Box("light", new Vector3(x - 0.07f, y, z + 0.05f), new Vector3(x + 0.07f, y + 0.12f, z + 0.17f));
        }
    }
}
