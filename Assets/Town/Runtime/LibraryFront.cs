using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The public library's outside, after the Carnegie library in Oakmont, Pennsylvania (1901; Docs/LookPass/refs):
    /// red brick on a stone base, two steep front gables with stone coping (the left one stepped) holding big
    /// grouped windows, a lower block between them set back, with a round-arched stone doorway at the top of
    /// stone steps. The floor stands on a plinth (BuildingPlan.Plinth); this is drawn in the raised space, so
    /// y = 0 is the floor and the walk is at -Plinth.
    /// </summary>
    public static partial class BuildingBuilder
    {
        const float Recess = 0.7f;

        static void CarnegieFront(MeshBuilder mb, BuildingPlan p, float eave)
        {
            float hw = p.Width * 0.5f, d = p.Depth, pl = p.Plinth, door = p.Doors[0];
            float wing = Mathf.Clamp(p.Width * 0.31f, 4.6f, 6.2f), cx0 = -hw + wing, cx1 = hw - wing;
            float wrise = wing * 0.5f * 1.25f, crise = Mathf.Min(2.6f, (d - Recess) * 0.5f * 0.55f);
            string brick = p.Wall, stone = "stone";

            // Stone base course all round the front and sides, standing a little proud.
            mb.Box(stone, new Vector3(-hw - 0.05f, -pl - p.Curb, -0.3f), new Vector3(cx0, 0.75f, 0.05f));
            mb.Box(stone, new Vector3(cx1, -pl - p.Curb, -0.3f), new Vector3(hw + 0.05f, 0.75f, 0.05f));
            mb.Box(stone, new Vector3(-hw - 0.05f, -pl - p.Curb, -d), new Vector3(-hw + 0.2f, 0.75f, 0.05f));
            mb.Box(stone, new Vector3(hw - 0.2f, -pl - p.Curb, -d), new Vector3(hw + 0.05f, 0.75f, 0.05f));
            // The middle's base course stops either side of the doorway.
            mb.Box(stone, new Vector3(cx0, -pl - p.Curb, -Recess - 0.25f), new Vector3(door - 1.1f, 0.75f, -Recess + 0.05f));
            mb.Box(stone, new Vector3(door + 1.1f, -pl - p.Curb, -Recess - 0.25f), new Vector3(cx1, 0.75f, -Recess + 0.05f));
            mb.Box(stone, new Vector3(hw - 0.01f, 0.75f, -d), new Vector3(hw + 0.03f, 0.85f, 0.03f));
            mb.Box(stone, new Vector3(-hw - 0.03f, 0.75f, -d), new Vector3(-hw + 0.01f, 0.85f, 0.03f));

            // ---- The two gabled wings, flush with the walk ----
            for (int side = 0; side < 2; side++)
            {
                float x0 = side == 0 ? -hw : cx1, x1 = side == 0 ? cx0 : hw, mid = (x0 + x1) * 0.5f;
                float ww = side == 1 ? wing * 0.62f : wing * 0.7f;          // side 1 (x > 0) is the left one seen from the street
                float sill = 1.05f, top = Mathf.Min(eave - 0.55f, 3.5f);
                Bay(mb, brick, x0, x1, 0, eave, mid - ww * 0.5f, mid + ww * 0.5f, sill, top, Fill.OpenWindow, null);
                // Stone sill, lintel and a transom bar; the left window in three lights, the right in four.
                mb.Box(stone, new Vector3(mid - ww * 0.5f - 0.15f, sill - 0.14f, -0.02f), new Vector3(mid + ww * 0.5f + 0.15f, sill, 0.12f));
                mb.Box(stone, new Vector3(mid - ww * 0.5f - 0.2f, top, -0.02f), new Vector3(mid + ww * 0.5f + 0.2f, top + 0.3f, 0.08f));
                mb.Box(stone, new Vector3(mid - ww * 0.5f, top - 0.62f, -0.14f), new Vector3(mid + ww * 0.5f, top - 0.54f, -0.06f));
                int lights = side == 1 ? 3 : 4;
                for (int i = 1; i < lights; i++)
                {
                    float x = Mathf.Lerp(mid - ww * 0.5f, mid + ww * 0.5f, i / (float)lights);
                    mb.Box(stone, new Vector3(x - 0.07f, sill, -0.14f), new Vector3(x + 0.07f, top, -0.04f));
                }
                // The gable: brick triangle, a stone panel or a louvred vent, stone coping up both rakes.
                float yr = eave + wrise;
                mb.TriFacing(brick, new Vector3(x0, eave, 0), new Vector3(x1, eave, 0), new Vector3(mid, yr, 0), Vector3.forward);
                mb.TriFacing(brick, new Vector3(x0, eave, -d), new Vector3(x1, eave, -d), new Vector3(mid, yr, -d), Vector3.back);
                mb.Box(stone, new Vector3(x0 - 0.06f, eave - 0.3f, -0.02f), new Vector3(x1 + 0.06f, eave, 0.1f));
                if (side == 1)
                {
                    mb.Box(stone, new Vector3(mid - 0.95f, eave + 0.15f, -0.02f), new Vector3(mid + 0.95f, eave + 0.95f, 0.08f));
                    mb.Prism(stone, new Vector3(mid, eave + 0.95f, 0.03f), 0.45f, 0.35f, 8, 0.1f);
                    mb.Box("trim_dark", new Vector3(mid - 0.16f, eave + 1.6f, -0.02f), new Vector3(mid + 0.16f, eave + 2.3f, 0.04f));
                    // Stepped coping: blocks climbing each rake.
                    int steps = 6;
                    for (int s = 0; s < steps; s++)
                    {
                        float t0 = s / (float)steps, t1 = (s + 1) / (float)steps;
                        foreach (float dir in new[] { -1f, 1f })
                        {
                            float xa = mid + dir * (x1 - x0) * 0.5f * (1 - t0), xb = mid + dir * (x1 - x0) * 0.5f * (1 - t1);
                            float y0 = eave + wrise * t0 - 0.1f, y1 = eave + wrise * t1 + 0.22f;
                            mb.Box(stone, new Vector3(Mathf.Min(xa, xb) - 0.05f, y0, -0.35f), new Vector3(Mathf.Max(xa, xb) + 0.05f, y1, 0.12f));
                            mb.Box(brick, new Vector3(Mathf.Min(xa, xb), eave, -0.3f), new Vector3(Mathf.Max(xa, xb), y0, 0f));
                        }
                    }
                }
                else
                {
                    mb.Box("trim_dark", new Vector3(mid - 0.2f, eave + 1.3f, -0.02f), new Vector3(mid + 0.2f, eave + 2.2f, 0.04f));
                    foreach (float dir in new[] { -1f, 1f })
                        mb.Beam(stone, new Vector3(mid + dir * ((x1 - x0) * 0.5f + 0.08f), eave + 0.05f, -0.1f), new Vector3(mid, yr + 0.18f, -0.1f), 0.3f);
                    mb.Box(stone, new Vector3(mid - 0.22f, yr + 0.05f, -0.25f), new Vector3(mid + 0.22f, yr + 0.55f, 0.1f));
                }
                // The wing's roof runs back, steep.
                float o = 0.25f;
                foreach (float dir in new[] { -1f, 1f })
                {
                    float xe = mid + dir * ((x1 - x0) * 0.5f + o), ye = eave - o * wrise / ((x1 - x0) * 0.5f);
                    mb.QuadFacing("roof", new Vector3(xe, ye, -0.3f), new Vector3(mid, yr + 0.02f, -0.3f), new Vector3(mid, yr + 0.02f, -d - o), new Vector3(xe, ye, -d - o), new Vector3(dir, 1, 0));
                    mb.QuadFacing("trim_dark", new Vector3(xe, ye - 0.02f, -0.3f), new Vector3(mid, yr, -0.3f), new Vector3(mid, yr, -d - o), new Vector3(xe, ye - 0.02f, -d - o), new Vector3(-dir, -1, 0));
                    mb.Box("metal", new Vector3(xe - 0.08f, ye - 0.18f, -d - o), new Vector3(xe + 0.08f, ye - 0.04f, -0.3f));
                }
                mb.Beam("roof_patch", new Vector3(mid, yr + 0.06f, -0.3f), new Vector3(mid, yr + 0.06f, -d - o), 0.14f);
            }

            // ---- The middle block, set back, with the doorway ----
            var keep = mb.Matrix;
            mb.Matrix = keep * Matrix4x4.Translate(new Vector3(0, 0, -Recess));
            float dh = 2.65f;
            Bay(mb, brick, cx0, cx1, 0, eave, door - 0.75f, door + 0.75f, 0, dh, Fill.OpenDoor, "door_civic");
            mb.Matrix = keep;
            // Side walls of the recess.
            mb.Box(brick, new Vector3(cx0, 0, -Recess - 0.25f), new Vector3(cx0 + 0.25f, eave, 0));
            mb.Box(brick, new Vector3(cx1 - 0.25f, 0, -Recess - 0.25f), new Vector3(cx1, eave, 0));
            // Round stone arch over the door, with a fanlight, and the library's name across the frieze.
            float ac = dh, ar = 0.75f, z = -Recess + 0.02f;
            const int seg = 9;
            for (int i = 0; i < seg; i++)
            {
                float a0 = Mathf.PI * i / seg, a1 = Mathf.PI * (i + 1) / seg;
                var p0 = new Vector3(door + Mathf.Cos(a0) * ar, ac + Mathf.Sin(a0) * ar, z); var p1 = new Vector3(door + Mathf.Cos(a1) * ar, ac + Mathf.Sin(a1) * ar, z);
                var q0 = new Vector3(door + Mathf.Cos(a0) * (ar + 0.32f), ac + Mathf.Sin(a0) * (ar + 0.32f), z); var q1 = new Vector3(door + Mathf.Cos(a1) * (ar + 0.32f), ac + Mathf.Sin(a1) * (ar + 0.32f), z);
                mb.QuadFacing(stone, p0, q0, q1, p1, Vector3.forward);
                mb.QuadFacing(stone, p0 + Vector3.forward * 0.12f, q0 + Vector3.forward * 0.12f, q1 + Vector3.forward * 0.12f, p1 + Vector3.forward * 0.12f, Vector3.forward);
                mb.TriFacing("glass", new Vector3(door, ac, z - 0.03f), p0 - Vector3.forward * 0.03f, p1 - Vector3.forward * 0.03f, Vector3.forward);
            }
            mb.Box(stone, new Vector3(door - ar - 0.32f, 0, -Recess), new Vector3(door - ar, ac, -Recess + 0.14f));
            mb.Box(stone, new Vector3(door + ar, 0, -Recess), new Vector3(door + ar + 0.32f, ac, -Recess + 0.14f));
            mb.Box(brick, new Vector3(door - ar - 0.02f, dh, -Recess - 0.25f), new Vector3(door + ar + 0.02f, eave, -Recess));       // fills above the square opening
            mb.Box(stone, new Vector3(cx0 + 0.25f, eave - 0.32f, -Recess - 0.02f), new Vector3(cx1 - 0.25f, eave, -Recess + 0.1f));
            string sign = SignPicture(p.Sign);
            float sw = Mathf.Min(cx1 - cx0 - 0.9f, 2.6f), sy = ac + ar + 0.34f;
            if (sign != null) mb.PanelFront(sign, door - sw * 0.5f, door + sw * 0.5f, sy, Mathf.Min(sy + sw / 4f, eave - 0.34f), -Recess + 0.04f);
            // And the name again on a low board beside the steps, as at Oakmont, where it can be read from across the street.
            if (sign != null)
            {
                float bx = door + (p.Width > 16f ? 3.9f : 3.0f) * (door > 0 ? -1f : 1f), bz = 0.55f;
                mb.Box(stone, new Vector3(bx - 1.35f, -pl - p.Curb, bz - 0.2f), new Vector3(bx + 1.35f, -pl + 0.35f, bz + 0.2f));
                mb.Box("trim_dark", new Vector3(bx - 1.25f, -pl + 0.35f, bz - 0.06f), new Vector3(bx + 1.25f, -pl + 1.0f, bz + 0.02f));
                mb.PanelFront(sign, bx - 1.2f, bx + 1.2f, -pl + 0.375f, -pl + 0.975f, bz + 0.025f);
            }
            // Lamps either side of the arch.
            foreach (float dir in new[] { -1f, 1f })
            {
                mb.Box("metal_dark", new Vector3(door + dir * 1.45f - 0.1f, 2.1f, -Recess), new Vector3(door + dir * 1.45f + 0.1f, 2.5f, -Recess + 0.2f));
                mb.Box("light", new Vector3(door + dir * 1.45f - 0.07f, 2.15f, -Recess + 0.05f), new Vector3(door + dir * 1.45f + 0.07f, 2.42f, -Recess + 0.18f));
            }
            // Its roof: lower than the wings, ridge across, a skylight dormer and a chimney.
            float zc = (-Recess - d) * 0.5f, oy = 0.3f;
            mb.QuadFacing("roof", new Vector3(cx0 - 0.05f, eave - 0.1f, -Recess + oy), new Vector3(cx1 + 0.05f, eave - 0.1f, -Recess + oy), new Vector3(cx1 + 0.05f, eave + crise, zc), new Vector3(cx0 - 0.05f, eave + crise, zc), new Vector3(0, 1, 1));
            mb.QuadFacing("roof", new Vector3(cx0 - 0.05f, eave - 0.1f, -d - oy), new Vector3(cx1 + 0.05f, eave - 0.1f, -d - oy), new Vector3(cx1 + 0.05f, eave + crise, zc), new Vector3(cx0 - 0.05f, eave + crise, zc), new Vector3(0, 1, -1));
            mb.Box("metal", new Vector3(cx0, eave - 0.28f, -Recess + oy - 0.08f), new Vector3(cx1, eave - 0.12f, -Recess + oy + 0.08f));
            mb.Box("roof_flat", new Vector3(cx0 + 0.2f, eave - 0.4f, -d + 0.2f), new Vector3(cx1 - 0.2f, eave - 0.3f, -Recess - 0.2f));
            float dx0 = door - 0.9f, dx1 = door + 0.9f, dz = -Recess - 1.5f, dyb = eave + crise * 0.35f;
            mb.Box("trim_dark", new Vector3(dx0, dyb - 0.2f, dz - 0.6f), new Vector3(dx1, dyb + 0.55f, dz));
            mb.PanelFront("win_blind_1", dx0 + 0.1f, dx1 - 0.1f, dyb - 0.1f, dyb + 0.45f, dz + 0.01f);
            mb.QuadFacing("roof", new Vector3(dx0 - 0.15f, dyb + 0.55f, dz + 0.15f), new Vector3(dx1 + 0.15f, dyb + 0.55f, dz + 0.15f), new Vector3(dx1 + 0.15f, dyb + 0.8f, dz - 0.9f), new Vector3(dx0 - 0.15f, dyb + 0.8f, dz - 0.9f), new Vector3(0, 1, 0.2f));
            mb.Box("brick_brown", new Vector3(door + 0.3f, eave + crise - 0.6f, zc - 0.35f), new Vector3(door + 0.95f, eave + crise + 1.1f, zc + 0.3f));
            mb.Box(stone, new Vector3(door + 0.25f, eave + crise + 1.1f, zc - 0.4f), new Vector3(door + 1.0f, eave + crise + 1.22f, zc + 0.35f));

            // ---- Stone steps down to the walk, with cheek walls and iron rails ----
            int n = Mathf.Max(2, Mathf.RoundToInt(pl / 0.15f));
            float sw2 = 1.6f, run = 0.3f;
            for (int i = 0; i < n; i++)
            {
                float y = -pl + pl * (i + 1) / n, zt = (n - 1 - i) * run;
                mb.Box(stone, new Vector3(door - sw2, -pl - p.Curb, -Recess), new Vector3(door + sw2, y, zt + run));
            }
            foreach (float dir in new[] { -1f, 1f })
            {
                float xc = door + dir * (sw2 + 0.2f);
                mb.Box(stone, new Vector3(xc - 0.2f, -pl - p.Curb, -Recess), new Vector3(xc + 0.2f, 0.55f, n * run + 0.05f));
                mb.Box(stone, new Vector3(xc - 0.24f, 0.55f, -Recess), new Vector3(xc + 0.24f, 0.65f, n * run + 0.09f));
                float xr = door + dir * (sw2 - 0.15f);
                mb.Beam("metal_dark", new Vector3(xr, -pl + 0.9f, n * run), new Vector3(xr, 0.9f, -Recess + 0.2f), 0.04f);
                mb.Beam("metal_dark", new Vector3(xr, -pl, n * run), new Vector3(xr, -pl + 0.9f, n * run), 0.04f);
                mb.Beam("metal_dark", new Vector3(xr, 0, -Recess + 0.2f), new Vector3(xr, 0.9f, -Recess + 0.2f), 0.04f);
            }
            // Old grime up the base, and a few years of run-off under the window sills.
            mb.PanelFront("wear_base", -hw, cx0, -pl, 1.1f, 0.075f, wing / 3f);
            mb.PanelFront("wear_base", cx1, hw, -pl, 1.1f, 0.075f, wing / 3f);
        }
    }
}
