using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Game
{
    /// <summary>
    /// What a local does with their body once they are where their day puts them: take a seat, lie
    /// down, lean on a wall, smoke, drink, eat, read, carry something. What they do comes from the
    /// simulation (GameSession.DoingOf, from the written schedule); this finds them a seat or a
    /// wall, walks them to it and holds them there until their day moves on or the player pulls
    /// them out of it. Anything their model has no clip for is skipped and they stand as before.
    /// </summary>
    public sealed partial class LocalActor
    {
        /// <summary>How far from a place's spot a local will go for a seat.</summary>
        const float SeatRange = 9f;
        /// <summary>How far they will go for a wall to lean on.</summary>
        const float WallRange = 3.5f;
        public float RunSpeed = 4.0f;
        /// <summary>A child runs when there is this far to go. Adults run only when their day says so, or to keep a plan.</summary>
        const float ChildRunsBeyond = 10f, LateRunsBeyond = 25f;

        Doing doing = new Doing();
        string doingPlace;
        float doingAge = 99f;
        bool forPlan;

        TownSeats.Seat seat;
        string seatPlace;
        float seatRetryAt;
        BodyHold hold;

        bool hasWall, leaning;
        string wallPlace;
        Vector3 wallSpot, wallFacing;

        /// <summary>On a seat or a bed right now.</summary>
        public bool Seated { get; private set; }
        /// <summary>What their body is doing right now, for the debug view: "stand", "sit", "lie" or "lean".</summary>
        public string BodyNow { get { return Seated && seat != null ? BodyAnimation.BodyOn(animator, seat) : leaning ? BodyActions.Lean : BodyActions.Stand; } }

        Vector3 riseFrom, riseTo;
        /// <summary>Getting up off a counter stool: not walking yet, sliding to the get-on point as the clip has them rise.</summary>
        public bool GettingUp { get { return hold != null && hold.Rising; } }
        /// <summary>The counter contacts as last solved, for checks. Null off a counter stool.</summary>
        public BodyHold.ContactReport ContactsNow { get { return hold != null && Seated && seat != null && seat.AtCounter ? hold.Report : null; } }

        /// <summary>The seat or bed they are on, or null. For checks and the debug view.</summary>
        public TownSeats.Seat SeatNow { get { return Seated ? seat : null; } }
        /// <summary>What their arms are doing this frame and what is in the hand, as the Animator is told.</summary>
        public string HandsNow { get; private set; } = BodyActions.NoHands;
        public string PropNow { get; private set; } = "";
        /// <summary>What the simulation says they are doing.</summary>
        public Doing DoingNow { get { return doing; } }
        /// <summary>The place they were last seen doing something at, for checks.</summary>
        public string DoingPlaceForChecks { get { return doingPlace; } }
        /// <summary>Running right now.</summary>
        public bool RunningNow { get { return running; } }

        void InitActions()
        {
            hold = new BodyHold(animator);
        }

        /// <summary>Ask the simulation what they are doing, a couple of times a second.</summary>
        void RefreshDoing(bool now = false)
        {
            doingAge += Time.unscaledDeltaTime;
            if (!now && doingAge < 0.5f) return;
            doingAge = 0f;
            var where = game.Session.Residents.WhereIs(Id);
            doingPlace = where.Place;
            forPlan = where.ForPlan;
            doing = game.Session.Things.Held(Id, game.Session.Doings.For(where.Activity, where.Place, where.Body, where.Hands));
        }

        bool heldForCheck;
        /// <summary>For the scripted check only: put them on this seat and keep them there, whatever their day says, or let them go with null.</summary>
        public void SeatForCheck(TownSeats.Seat where)
        {
            heldForCheck = false;
            Seated = false;
            if (hold != null) hold.Drop();
            DropSeat();
            if (where == null) return;
            seat = where;
            seat.Occupant = this;
            Seated = heldForCheck = true;
            SetVisible(true);
            transform.position = seat.Position;
            transform.rotation = seat.Rotation;
            hold.Style = game.StyleOn(Id, seat);
            hold.SettleOn(seat);
        }

        /// <summary>
        /// Seated people stay where they are. False when they are on their feet, or have just got up:
        /// because the player wants them to walk, because they are going over to the player, or
        /// because their day has moved on.
        /// </summary>
        bool UpdateSeated(float dt)
        {
            if (!Seated) return false;
            RefreshDoing();
            bool getUp = seat == null || !heldForCheck && (Approaching
                      || (InConversation && (MoveTag == "walk_with" || MoveTag == "leave"))
                      || (!InConversation && (doingPlace != seatPlace || doing.Body != seat.Pose)));
            if (getUp) { StandUp(); return false; }
            SetVisible(true);
            // Onto a counter stool at the pace the sit-down clip lowers the body; onto anything else briskly.
            transform.position = Vector3.MoveTowards(transform.position, seat.Position, (seat.AtCounter ? 0.6f : 2.5f) * dt);
            transform.rotation = Quaternion.Slerp(transform.rotation, seat.Rotation, 1f - Mathf.Exp(-10f * dt));
            return true;
        }

        /// <summary>
        /// Where they are really headed at their place: the seat they have taken, or the wall they
        /// lean on, instead of the place's standing spot. Also lets go of a seat they no longer want.
        /// </summary>
        Vector3 ActionTarget(Vector3 target, bool placeVisible)
        {
            RefreshDoing();
            leaning = false;
            bool keepingAway = Stance == "avoid" && hasAwaySpot;
            if (!placeVisible || keepingAway) { DropSeat(); return target; }

            bool wantsSeat = game.SeatsOpen && (doing.Body == BodyActions.Sit || doing.Body == BodyActions.Lie) && BodyAnimation.Can(animator, doing.Body);
            if (!wantsSeat) DropSeat();
            else
            {
                if (seat != null && (seatPlace != doingPlace || seat.Pose != doing.Body)) DropSeat();
                var seats = TownSeats.Current;
                if (seat == null && seats != null && Time.time >= seatRetryAt)
                {
                    Vector3 spot;
                    if (game.StandSpot(doingPlace, out spot)) seat = seats.Claim(spot, SeatRange, doing.Body, this, game.SeatOpen);
                    seatPlace = doingPlace;
                    if (seat == null) seatRetryAt = Time.time + 5f;   // all taken, or nowhere to sit here: stand, and look again shortly
                }
                if (seat != null) return seat.Approach;
            }

            if (doing.Body == BodyActions.Lean && BodyAnimation.Can(animator, BodyActions.Lean) && FindWall(target)) return wallSpot;
            return target;
        }

        /// <summary>At the spot. Sit down, or put their back to the wall. False when there is nothing to do but stand.</summary>
        bool ArriveAction(float dt)
        {
            if (seat != null) { if (seat.AtCounter && hold != null) hold.Style = game.StyleOn(Id, seat); Seated = true; return true; }
            if (doing.Body == BodyActions.Lean && hasWall && wallPlace == doingPlace)
            {
                leaning = true;
                Face(wallFacing, dt);
                return true;
            }
            return false;
        }

        void StandUp()
        {
            if (seat != null && Seated)
            {
                Vector3 at;
                if (!FloorNear(seat.Approach, out at, 3f)) { at = seat.Approach; Debug.Log("[seats] " + Id + ": no floor by the get-on point of " + seat.Kind + " at " + seat.Approach); }
                else if (Flat(at - seat.Approach).magnitude > 0.4f) Debug.Log("[seats] " + Id + ": floor for " + seat.Kind + " found " + Flat(at - seat.Approach).magnitude.ToString("0.0") + " m from its get-on point");
                pathAge = 99f;
                if (hold != null) hold.Release();
                riseFrom = transform.position;
                riseTo = at;
                if (hold == null || !hold.Rising) transform.position = at;   // off a counter stool they slide there as they rise (Update)
            }
            Seated = false;
            if (hold != null && !hold.Rising) hold.Release();
            DropSeat();
        }

        /// <summary>
        /// Walkable floor by a point, on the same level: the nearest navmesh point can be the top of a booth table or a
        /// counter, which bakes as walkable, and a body put there is stuck on it. Looks outward in rings for floor within a
        /// hand's height of the point's own.
        /// </summary>
        static bool FloorNear(Vector3 at, out Vector3 floor, float reach = 1.5f)
        {
            floor = at;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(at, out hit, 0.25f, NavMesh.AllAreas) && Mathf.Abs(hit.position.y - at.y) < 0.25f) { floor = new Vector3(hit.position.x, at.y, hit.position.z); return true; }
            for (float r = 0.3f; r <= reach; r += 0.3f)
                for (int i = 0; i < 12; i++)
                {
                    Vector3 p = at + Quaternion.Euler(0, i * 30f, 0) * Vector3.forward * r;
                    if (NavMesh.SamplePosition(p, out hit, 0.2f, NavMesh.AllAreas) && Mathf.Abs(hit.position.y - at.y) < 0.25f) { floor = new Vector3(hit.position.x, at.y, hit.position.z); return true; }
                }
            return false;
        }

        /// <summary>Straight at a point a short way off, on the ground, at this speed: for keeping beside the player.</summary>
        void StepToward(Vector3 target, float speed, float dt)
        {
            Vector3 d = Flat(target - transform.position);
            float dist = d.magnitude;
            if (dist < 1e-4f) return;
            Vector3 pos = transform.position + d / dist * Mathf.Min(dist, speed * dt);
            pos.y = Mathf.MoveTowards(pos.y, target.y, Mathf.Max(1f, speed) * dt);
            transform.position = pos;
        }

        void DropSeat()
        {
            if (seat == null) return;
            // Let go of a seat they are sitting on: they get up onto the floor beside it, not where the seat is (in the bench).
            if (Seated) { StandUp(); return; }
            var seats = TownSeats.Current;
            if (seats != null) seats.Release(seat, this);
            else seat.Occupant = null;
            seat = null;
            if (Seated) { Seated = false; if (hold != null) hold.Release(); }
        }

        /// <summary>After being put somewhere at once (a load, a sleep, a long wait): already in their seat, not walking to it.</summary>
        void SettleAction(bool placeVisible)
        {
            Seated = false;
            if (hold != null) hold.Drop();
            DropSeat();
            hasWall = false;
            seatRetryAt = 0f;
            RefreshDoing(true);
            if (!placeVisible || animator == null) return;
            Vector3 target = ActionTarget(transform.position, true);
            if (seat != null)
            {
                Seated = true;
                transform.position = seat.Position;
                transform.rotation = seat.Rotation;
                if (hold != null) { hold.Style = game.StyleOn(Id, seat); hold.SettleOn(seat); }
            }
            else if (doing.Body == BodyActions.Lean && hasWall)
            {
                transform.position = target;
                transform.rotation = Quaternion.LookRotation(wallFacing);
            }
        }

        /// <summary>
        /// The nearest wall to lean on by the place's spot: look outward all round at chest height, and
        /// stand a forearm off the closest upright face, back to it. Looked for once per place.
        /// </summary>
        bool FindWall(Vector3 spot)
        {
            if (wallPlace == doingPlace) return hasWall;
            wallPlace = doingPlace;
            hasWall = false;
            Vector3 from = spot + Vector3.up * 1.2f;
            float best = WallRange;
            for (int i = 0; i < 16; i++)
            {
                Vector3 dir = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward;
                RaycastHit hit;
                if (!Physics.Raycast(from, dir, out hit, best, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (Mathf.Abs(hit.normal.y) > 0.3f) continue;                                  // a slope or a roof, not a wall
                if (hit.collider.GetComponentInParent<PlayerController>() != null) continue;
                Vector3 normal = Flat(hit.normal).normalized;
                Vector3 stand = hit.point + normal * 0.3f;
                NavMeshHit ground;
                if (!NavMesh.SamplePosition(new Vector3(stand.x, spot.y, stand.z), out ground, 0.8f, NavMesh.AllAreas)) continue;
                best = hit.distance;
                wallSpot = new Vector3(stand.x, spot.y, stand.z);
                wallFacing = normal;
                hasWall = true;
            }
            return hasWall;
        }

        /// <summary>How fast they cover the ground to where they are going: a walk at their mood's pace, or a run.</summary>
        float PaceTo(float gap)
        {
            bool run = doing.Pace == "run"
                    || (Def.Age > 0 && Def.Age < 13 && gap > ChildRunsBeyond)
                    || (forPlan && gap > LateRunsBeyond);                                      // late to meet the player: they hurry
            // Holding on to the run until nearly there, so a child does not flicker between the two at the line.
            if (!run && running && gap > 3f && Def.Age > 0 && Def.Age < 13) run = true;
            running = run;
            return run ? RunSpeed : WalkSpeed * MoodPace;
        }
        bool running;

        /// <summary>The names the Animator is given this frame, and what is in the hand.</summary>
        void DriveBody(float speed)
        {
            string body = BodyNow;
            // Arms follow what they are doing once they are at it. A thing carried is carried on the way too.
            bool atIt = Seated || leaning || speed < BodyAnimation.StandingSpeed;
            string hands = BodyActions.NoHands, prop = "";
            if (Visible && (atIt || doing.Hands == "carry")) { hands = doing.Hands; prop = doing.Prop; }
            // In a conversation the posture the local chose shows, when it is one the body can do.
            if (InConversation && game != null)
            {
                LocalState state;
                if (game.Session.Residents.States.TryGetValue(Id, out state))
                {
                    if (state.Posture == "smoking") { hands = "smoke"; prop = "cigarette"; }
                    else if (state.Posture == "holding_coffee") { hands = "drink"; prop = "mug"; }
                    else if (state.Posture == "looking_at_phone") { hands = "phone"; prop = "phone"; }
                }
                if (speed >= BodyAnimation.StandingSpeed && hands != "carry") { hands = BodyActions.NoHands; prop = ""; }
            }
            if (body == BodyActions.Lie) { hands = BodyActions.NoHands; prop = ""; }
            BodyAnimation.Drive(animator, speed, InConversation, body, hands);
            HandsNow = BodyAnimation.CanHands(animator, hands) ? hands : BodyActions.NoHands;
            PropNow = HandsNow != BodyActions.NoHands ? prop : "";
            if (hold != null) hold.Hold(BodyAnimation.CanHands(animator, hands) ? prop : "", Visible);
        }

        void LateUpdate()
        {
            if (hold == null) return;

            if (Seated && seat != null) hold.Seat(seat);
            hold.Late();
        }

        void OnDestroy() { DropSeat(); }
    }
}
