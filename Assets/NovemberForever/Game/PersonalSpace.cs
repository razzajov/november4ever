using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Game
{
    /// <summary>
    /// Keeps the player and everyone else out of each other. Bodies carry no colliders (the rays that find the floor and
    /// keep the camera off the walls would land on them), so it is done by distance: the player is stopped by people and slides round
    /// them, people walk round the player and step aside when walked into. Nobody can be shut in: after a moment of
    /// getting nowhere the one who is stuck squeezes past. One of these per body, for what it remembers.
    /// </summary>
    public sealed class PersonalSpace
    {
        /// <summary>Closest two bodies come, centre to centre, on the flat.</summary>
        public const float Gap = 0.6f;
        /// <summary>Further apart than this in height is another floor.</summary>
        const float Level = 1.4f;
        const float PartSpeed = 1.5f, AsideSpeed = 1.1f, NoticeAt = 1.2f;
        const float PlayerPatience = 1f, OtherPatience = 2.5f;

        /// <summary>Squeezing past: takes no notice of anybody, and nobody of them, until clear.</summary>
        public bool Passing { get; private set; }
        float blocked;

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        static bool SameFloor(Vector3 a, Vector3 b) { return Mathf.Abs(a.y - b.y) < Level; }

        public void Reset() { Passing = false; blocked = 0; }

        // ---- the player ----

        bool touching;

        /// <summary>The player's step over the ground this frame, cut short or turned aside by whoever is in the way.</summary>
        public Vector3 PlayerStep(GameRoot game, Vector3 at, Vector3 step, float dt)
        {
            touching = false;
            bool still = step.sqrMagnitude < 1e-8f, near = false;
            float most = step.magnitude + PartSpeed * dt;
            Vector3 to = at + step;
            // Twice, so that two people side by side do not hand the player from one into the other.
            for (int pass = 0; pass < 2; pass++)
            {
                foreach (var a in game.Locals)
                    if (a != null && a.Visible && !a.Space.Passing && a.BodyNow != BodyActions.Lie) to = Off(a.transform.position, at, to, still, ref near);
                foreach (var f in game.FillerBodies)
                    if (f != null && !f.Space.Passing) to = Off(f.transform.position, at, to, still, ref near);
            }
            if (Passing)
            {
                if (!near) Reset();
                return step;
            }
            Vector3 change = Flat(to - at - step);
            return step + Vector3.ClampMagnitude(change, most);
        }

        Vector3 Off(Vector3 person, Vector3 at, Vector3 to, bool still, ref bool near)
        {
            if (!SameFloor(person, at)) return to;
            Vector3 from = Flat(to - person);
            float d = from.magnitude;
            if (d >= Gap) return to;
            near = true;
            // Standing still, it is for the other one to move, unless they are right on top of each other.
            if (still && d > Gap * 0.75f) return to;
            touching = true;
            Vector3 dir = d > 0.02f ? from / d : Vector3.right;
            return new Vector3(person.x + dir.x * Gap, to.y, person.z + dir.z * Gap);
        }

        /// <summary>After the step: how far the player meant to go, and how far they got.</summary>
        public void PlayerMoved(float wanted, float got, float dt)
        {
            if (Passing || dt <= 0) return;
            if (touching && wanted > 0.3f * dt && got < wanted * 0.25f) { blocked += dt; if (blocked > PlayerPatience) { Passing = true; blocked = 0; } }
            else blocked = Mathf.Max(0, blocked - dt);
        }

        // ---- everyone else ----

        /// <summary>The player is standing where this one is going, and they are nearly there: near enough, wait beside them.</summary>
        public static bool Taken(PlayerController player, Vector3 target, Vector3 at)
        {
            return !player.Seated && SameFloor(player.transform.position, at)
                && Flat(target - player.transform.position).magnitude < Gap + 0.3f && Flat(target - at).magnitude < Gap * 2f + 0.3f;
        }

        /// <summary>Bend a way of walking round the player, when the player is close and ahead.</summary>
        public Vector3 Round(PlayerController player, Vector3 at, Vector3 heading)
        {
            if (Passing || player.Seated || !SameFloor(player.transform.position, at)) return heading;
            Vector3 to = Flat(player.transform.position - at);
            float d = to.magnitude;
            if (d > NoticeAt || d < 0.02f || Vector3.Dot(to / d, heading) < 0.1f) return heading;
            Vector3 side = new Vector3(heading.z, 0, -heading.x);
            if (Vector3.Dot(side, to) > 0.02f) side = -side;   // round the side they are already on; dead ahead, to the right
            float strength = 1.6f * (1f - d / NoticeAt) + 0.3f;
            for (int i = 0; i < 2; i++, side = -side)
            {
                Vector3 dir = (heading + side * strength).normalized;
                if (OnFloor(at + dir * 0.4f, 0.3f)) return dir;
            }
            return heading;
        }

        /// <summary>
        /// Where this one ends up this frame, having gone from before to now: never in the player, and out of the way when
        /// the player walks into them.
        /// </summary>
        public Vector3 Keep(PlayerController player, Vector3 before, Vector3 now, float speed, bool going, float dt)
        {
            Vector3 p = player.transform.position;
            if (dt <= 0 || player.Seated || player.Space.Passing || !SameFloor(p, now)) { if (player.Seated) Reset(); return now; }
            Vector3 from = Flat(now - p);
            float d = from.magnitude;
            if (Passing) { if (d >= Gap) Reset(); return now; }

            Vector3 want = now;
            bool held = d < Gap;
            if (held)
            {
                Vector3 dir = d > 0.02f ? from / d : Flat(player.transform.right).normalized;
                want += dir * Mathf.Min(Gap - d, (speed + PartSpeed) * dt);
            }
            if (player.IsWalking && d < Gap + 0.15f)
            {
                Vector3 push = Flat(player.Heading).normalized;
                if (push.sqrMagnitude > 0.5f && Vector3.Dot(from, push) > 0.3f * d)
                {
                    Vector3 side = new Vector3(push.z, 0, -push.x);
                    if (Vector3.Dot(side, from) < 0) side = -side;
                    Vector3 aside = want + side * AsideSpeed * dt;
                    if (OnFloor(aside, 0.15f)) want = aside;
                    else { aside = want - side * AsideSpeed * dt; if (OnFloor(aside, 0.15f)) want = aside; }
                }
            }
            // Not through a wall or over a counter to get clear. If there is nowhere to go, at least no closer than they were.
            if (want != now && !OnFloor(want, 0.15f)) want = Flat(before - p).magnitude > d ? before : now;

            if (going && held && Flat(want - before).magnitude < speed * dt * 0.25f) { blocked += dt; if (blocked > OtherPatience) { Passing = true; blocked = 0; } }
            else blocked = Mathf.Max(0, blocked - dt);
            return want;
        }

        /// <summary>For someone put down at once (a time skip): beside the player, not in them.</summary>
        public static Vector3 Beside(PlayerController player, Vector3 spot)
        {
            Vector3 p = player.transform.position;
            if (player.Seated || !SameFloor(p, spot)) return spot;
            Vector3 from = Flat(spot - p);
            if (from.magnitude >= Gap) return spot;
            Vector3 first = from.magnitude > 0.02f ? from.normalized : Vector3.right;
            for (int i = 0; i < 8; i++)
            {
                // Straight out first, then further and further round to either side.
                float turn = ((i + 1) / 2) * 45f * (i % 2 == 0 ? 1 : -1);
                Vector3 dir = Quaternion.Euler(0, turn, 0) * first, at = new Vector3(p.x, spot.y, p.z) + dir * (Gap + 0.1f);
                if (OnFloor(at, 0.15f)) return at;
            }
            return spot;
        }

        /// <summary>Walkable ground right here, measured on the flat: the navmesh can sit a little above or below the floor.</summary>
        static bool OnFloor(Vector3 at, float reach)
        {
            NavMeshHit hit;
            return NavMesh.SamplePosition(at, out hit, reach + 0.3f, NavMesh.AllAreas) && Flat(hit.position - at).magnitude < reach;
        }
    }
}
