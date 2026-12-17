using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Game
{
    /// <summary>
    /// What a local does with a quiet minute at the place their day has put them: takes a turn about it, looks round,
    /// says something to themselves, glances at whoever they are talking to. All of it is dressing on top of the
    /// schedule: the spot the simulation gives is still where they are, and they are always back on it. The settings are
    /// in Data/idle.json (Sim/IdleLife.cs).
    /// </summary>
    public sealed partial class LocalActor
    {
        bool fixedPost;
        bool hasPotter, potterTrip;
        Vector3 potterSpot;
        float potterYaw, potterUntil = -1f, nextPotter = -1f;
        string potterPlace;
        NavMeshPath potterPath;

        Vector3 lookAt;
        float lookUntil;

        double mutteredSlot = -1;
        float nextMutterCheck;
        /// <summary>The longest a local will go for a quiet turn about their place, in seconds, for how far the spot is.</summary>
        const float PotterGiveUp = 25f;
        float potterStarted;

        IdleSettings IdleSet { get { return game.Session.Idle != null ? game.Session.Idle.Settings : null; } }

        /// <summary>Turn to look at a point for a few seconds when they are otherwise just standing: the other half of a bit of small talk.</summary>
        public void LookAtFor(Vector3 point, float seconds)
        {
            lookAt = point;
            lookUntil = Time.time + seconds;
        }

        /// <summary>Forget any turn about the place: after being put somewhere at once.</summary>
        void ResetIdle()
        {
            hasPotter = potterTrip = false;
            potterUntil = -1f;
            nextPotter = Time.time + Random.Range(3f, 12f);
            lookUntil = 0f;
        }

        /// <summary>Whether this local is free to take a turn about their place right now: on their feet, not on a post, not waiting on the player.</summary>
        bool FreeToPotter(bool placeVisible)
        {
            var set = IdleSet;
            if (set == null || !set.Enabled || !placeVisible || !Visible) return false;
            if (Seated || seat != null || forPlan || fixedPost || Approaching || InConversation) return false;
            if (Stance == "avoid" || hasAwaySpot) return false;
            if (doing.Body == BodyActions.Lie || doing.Pace == "run") return false;
            if (doing.Body == BodyActions.Lean && hasWall && wallPlace == doingPlace) return false;   // they have a wall, and are on it
            return game.Session.Idle.Potters(Id);
        }

        /// <summary>
        /// Where they are headed: their spot, or, now and then, somewhere within a few steps of it that they walk to,
        /// stand at a while looking about, and walk back from.
        /// </summary>
        Vector3 Potter(Vector3 baseTarget, bool placeVisible)
        {
            if (!FreeToPotter(placeVisible)) { hasPotter = potterTrip = false; potterUntil = -1f; return baseTarget; }
            var set = IdleSet;
            if (potterPlace != doingPlace)
            {
                potterPlace = doingPlace;
                hasPotter = potterTrip = false;
                nextPotter = Time.time + Random.Range(set.WanderRest[0], set.WanderRest[1]);
            }

            if (hasPotter)
            {
                float left = Flat(potterSpot - transform.position).magnitude;
                if (left < 0.4f && potterUntil < 0f) potterUntil = Time.time + Random.Range(set.WanderPause[0], set.WanderPause[1]);
                // Done with it, or stuck on the way: back to the spot.
                if ((potterUntil >= 0f && Time.time >= potterUntil) || Time.time - potterStarted > PotterGiveUp)
                {
                    hasPotter = false;
                    potterUntil = -1f;
                    nextPotter = Time.time + Random.Range(set.WanderRest[0], set.WanderRest[1]);
                }
                else return potterSpot;
            }

            float home = Flat(baseTarget - transform.position).magnitude;
            if (home < 0.5f) potterTrip = false;
            if (!potterTrip && home < 0.6f && Time.time >= nextPotter)
            {
                if (PickPotterSpot(baseTarget)) { hasPotter = true; potterTrip = true; potterUntil = -1f; potterStarted = Time.time; return potterSpot; }
                nextPotter = Time.time + 4f;   // nowhere good this time: look again shortly
            }
            return baseTarget;
        }

        /// <summary>Somewhere a few steps off, on the same floor, reached by a short walk and not round a wall.</summary>
        bool PickPotterSpot(Vector3 baseTarget)
        {
            var set = IdleSet;
            float angle = Random.Range(0f, 360f), dist = Random.Range(Mathf.Min(1.2f, set.WanderRadius), set.WanderRadius);
            Vector3 want = baseTarget + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * dist;
            want.y = baseTarget.y;
            Vector3 floor;
            if (!FloorNear(want, out floor, 0.6f)) return false;
            if (Flat(floor - baseTarget).magnitude > set.WanderRadius + 0.7f) return false;
            Vector3 from;
            if (!FloorNear(transform.position, out from)) from = transform.position;
            NavMeshHit a, b;
            if (!NavMesh.SamplePosition(from, out a, 1f, NavMesh.AllAreas) || !NavMesh.SamplePosition(floor, out b, 1f, NavMesh.AllAreas)) return false;
            if (potterPath == null) potterPath = new NavMeshPath();
            if (!NavMesh.CalculatePath(a.position, b.position, AreaMask, potterPath) || potterPath.status != NavMeshPathStatus.PathComplete) return false;
            float length = 0f;
            var corners = potterPath.corners;
            for (int i = 1; i < corners.Length; i++) length += Vector3.Distance(corners[i - 1], corners[i]);
            if (length > dist * 2.2f + 1f) return false;   // round a corner or through a door: not a turn about the room
            potterSpot = floor;
            potterYaw = Random.Range(0f, 360f);
            return true;
        }

        /// <summary>Walking pace for a turn about the place: slower than going somewhere.</summary>
        bool Pottering { get { return potterTrip; } }
        float PotterPace { get { return WalkSpeed * MoodPace * IdleSet.WanderPace; } }

        /// <summary>At their spot with nothing to do: look where the idle moment says, instead of straight ahead. False when there is nothing to look at.</summary>
        bool IdleFace(float dt)
        {
            if (Time.time < lookUntil) { Face(lookAt - transform.position, dt); return true; }
            if (hasPotter && Flat(potterSpot - transform.position).magnitude < 0.5f)
            {
                Face(Quaternion.Euler(0f, potterYaw, 0f) * Vector3.forward, dt * 0.5f);
                return true;
            }
            return false;
        }

        /// <summary>Now and then, out loud and to nobody: whatever fits what they are doing. Never on their feet in motion, never over anyone else's line.</summary>
        void Mutter()
        {
            var idle = game.Session.Idle;
            if (idle == null || !idle.Enabled || Time.time < nextMutterCheck) return;
            nextMutterCheck = Time.time + 0.7f;
            if (!Visible || InConversation || Approaching || speedNow > 0.4f) return;
            if (!game.CanOverhear(transform.position)) return;
            double abs = game.Session.Clock.AbsMinute;
            double slot = System.Math.Floor(abs / System.Math.Max(2, idle.Settings.MutterMinutes));
            if (slot == mutteredSlot) return;
            string line = idle.Mutter(Id);
            if (line == null) { mutteredSlot = slot; return; }
            if (game.LocalMutters(this, line)) mutteredSlot = slot;
        }
    }
}
