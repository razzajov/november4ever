using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Game
{
    /// <summary>
    /// The rest of the town in the world. Sim.Fillers knows where all of them are at every minute; this
    /// gives a body to the few who are near the camera and takes it away when they are not, so sixty
    /// people cost a handful of walkers. They are not locals: the player cannot start a conversation
    /// with one, the map and the observer do not list them, and no model is ever called for them.
    /// </summary>
    public sealed partial class GameRoot
    {
        public readonly List<FillerActor> FillerBodies = new List<FillerActor>();
        FillerActor[] fillerBody;
        readonly Dictionary<string, bool> fillerSpotKnown = new Dictionary<string, bool>();
        readonly Dictionary<string, Vector3> fillerSpots = new Dictionary<string, Vector3>();
        readonly Dictionary<string, Quaternion> fillerFacings = new Dictionary<string, Quaternion>();
        float fillersCheckedAt = -10f, fillerSpokeAt = -10f;
        double fillersClock = -1;

        /// <summary>How close the camera must be, in metres, before someone already in view may simply appear. Nearer than this they wait until nobody is looking.</summary>
        const float FillerPopRange = 22f;
        const float FillerEarshot = 9f, FillerLineGap = 3.5f;

        /// <summary>Raised for every line a filler says where it can be heard: their name and the line.</summary>
        public event System.Action<string, string> FillerSpoke;

        /// <summary>
        /// Sits a body down where its step says to sit and the town has the seat itself; everyone else stands. The seat is the
        /// one in TownSeats, claimed for them, so a filler never shares a stool with a local or the player: when one of those
        /// has it, the filler stands behind it. settled: they are there already, not walking up.
        /// </summary>
        void SeatFiller(FillerActor body, FillerStep step, bool settled = false)
        {
            FillerVenueDef venue;
            body.Seated = step.Sit && step.Spot != null && step.Spot.Contains("_stool_") && HasAnchor(step.Spot)
                && Session.Fillers.Settings.Venues.TryGetValue(step.Place ?? "", out venue) && venue.Seats.Contains(step.Spot);
            body.SeatLift = body.Seated ? Mathf.Max(0f, Session.Fillers.Settings.Venues[step.Place].SeatHeight - 0.45f) : 0f;

            var seat = step.Spot != null && step.Rank == 0 && step.Spot.Contains("_stool_") && HasAnchor(step.Spot) ? StoolAt(AnchorPosition(step.Spot)) : null;
            if (seat == null || !SeatOpen(seat)) { body.LeaveStool(); return; }
            if (body.Seated)
            {
                body.Seated = false;      // the registry's seat from here on, not the plain lift
                if (body.TakeStool(seat, settled)) return;
                Quaternion facing = seat.Rotation;
                body.Target = ClearOfStools(seat.Position + facing * new Vector3(((body.Index * 31) % 9 - 4) * 0.11f, 0, -1f), body.Index);
                return;
            }
            body.LeaveStool();
            body.Target = seat.Approach;      // up to the stool, not into it
        }

        /// <summary>The town's counter stool on this spot, or null.</summary>
        static NovemberForever.Town.TownSeats.Seat StoolAt(Vector3 spot)
        {
            var seats = NovemberForever.Town.TownSeats.Current;
            if (seats == null) return null;
            foreach (var seat in seats.Seats)
                if (seat.AtCounter && FlatGap(seat.Position - spot) < 0.2f && Mathf.Abs(seat.Position.y - spot.y) < 1f) return seat;
            return null;
        }

        /// <summary>Whether the town has this anchor, for the scripted check.</summary>
        public bool HasFillerSpot(string id) { Vector3 spot; return FillerSpot(id, out spot); }
        /// <summary>Where a filler's spot is in the town, for the scripted check.</summary>
        public bool FillerSpotAt(string id, out Vector3 spot) { return FillerSpot(id, out spot); }
        /// <summary>The body a filler has just now, or null while they are out of sight.</summary>
        public FillerActor FillerBody(int i) { return fillerBody != null && i >= 0 && i < fillerBody.Length ? fillerBody[i] : null; }

        void StartFillers()
        {
            var fillers = Session.Fillers;
            if (fillers == null || fillers.Count == 0) return;
            fillerBody = new FillerActor[fillers.Count];
            // Walks take as long as the town is wide.
            fillers.Distance = (a, b) =>
            {
                Vector3 pa, pb;
                return FillerSpot(a, out pa) && FillerSpot(b, out pb) ? Vector3.Distance(pa, pb) : -1;
            };
            fillers.Forget();
        }

        /// <summary>Where an anchor is, for fillers. An anchor the town does not have is reported once and then nobody is sent there.</summary>
        bool FillerSpot(string id, out Vector3 spot)
        {
            spot = Vector3.zero;
            bool known;
            if (id == null) return false;
            if (fillerSpotKnown.TryGetValue(id, out known)) { if (known) spot = fillerSpots[id]; return known; }
            var house = Session.Fillers != null ? Session.Fillers.House(id) : null;
            if (house != null)
            {
                // A front door on one of the seeded streets: the step in front of it, at the height of the nearest ground a person can walk on.
                spot = new Vector3(house.StepX, 0, house.StepZ);
                NavMeshHit near;
                RaycastHit ground;
                if (NavMesh.SamplePosition(spot, out near, 12f, NavMesh.AllAreas)) spot.y = near.position.y;
                if (Physics.Raycast(spot + Vector3.up * 1.6f, Vector3.down, out ground, 4f, ~0, QueryTriggerInteraction.Ignore)) spot.y = ground.point.y;
                fillerSpotKnown[id] = true;
                fillerSpots[id] = spot;
                // Facing the door they are about to go in by.
                fillerFacings[id] = Quaternion.Euler(0, house.Yaw + 180f, 0);
                return true;
            }
            known = HasAnchor(id);
            if (!known && id.Contains("_stool_"))
            {
                // A seat the town turned out not to build: they stand at that place's counter instead.
                Vector3 counter;
                string instead = id.Substring(0, id.IndexOf("_stool_")) + "_counter";
                if (FillerSpot(instead, out counter))
                {
                    spot = counter;
                    fillerSpotKnown[id] = true; fillerSpots[id] = spot;
                    Quaternion way;
                    if (fillerFacings.TryGetValue(instead, out way)) fillerFacings[id] = way;
                    return true;
                }
            }
            if (!known && Session.World.Place(id) != null) known = StandSpot(id, out spot);
            else if (known) spot = AnchorPosition(id);
            fillerSpotKnown[id] = known;
            if (!known) { Debug.LogWarning("[fillers] The town has no anchor called '" + id + "'. Fillers due there stay out of sight."); return false; }
            fillerSpots[id] = spot;
            var anchor = townAnchors != null ? townAnchors.Find(id) : null;
            if (anchor != null) fillerFacings[id] = anchor.rotation;
            return true;
        }

        /// <summary>
        /// Where the people sharing a spot stand. The first is on it. The rest line up to either side of it,
        /// square to the way the spot faces (along a counter, along a kerb), then a second row behind. Each is
        /// put on ground a person can stand on; where there is none to the side, they close up in a ring.
        /// </summary>
        Vector3 FillerPlace(string spotId, Vector3 spot, int rank, int index)
        {
            Vector3 place = FillerPlaceRaw(spotId, spot, rank, index);
            if (Session.Fillers.House(spotId) != null) return place;
            if (!(rank == 0 && spotId.Contains("_stool_") && HasAnchor(spotId))) place = ClearOfStools(place, index);
            if (Player == null) return place;
            // Never on top of the player: whoever is due where the player stands takes the nearest clear ground beside it.
            Vector3 gap = place - Player.transform.position; gap.y = 0;
            if (gap.magnitude >= 0.9f) return place;
            for (int k = 0; k < 8; k++)
            {
                float turn = (k * 45f + index * 67f) * Mathf.Deg2Rad;
                Vector3 want = Player.transform.position + new Vector3(Mathf.Cos(turn), 0, Mathf.Sin(turn)) * 1.2f;
                NavMeshHit clear;
                if (!NavMesh.SamplePosition(want, out clear, 0.4f, NavMesh.AllAreas)) continue;
                Vector3 off = clear.position - Player.transform.position; off.y = 0;
                if (off.magnitude >= 0.9f) return clear.position;
            }
            return place;
        }

        List<Transform> stoolAnchors;

        /// <summary>Nobody stands where a stool is. Someone placed on one steps back behind it, a little to one side.</summary>
        Vector3 ClearOfStools(Vector3 place, int index)
        {
            if (stoolAnchors == null)
            {
                stoolAnchors = new List<Transform>();
                if (townAnchors != null) foreach (Transform child in townAnchors) if (child.name.Contains("_stool_")) stoolAnchors.Add(child);
            }
            foreach (var stool in stoolAnchors)
            {
                Vector3 gap = place - stool.position; gap.y = 0;
                if (gap.magnitude >= 0.5f) continue;
                Vector3 back = stool.position + stool.rotation * new Vector3(((index * 31) % 5 - 2) * 0.12f, 0, -(0.85f + (index % 3) * 0.2f));
                NavMeshHit hit;
                return NavMesh.SamplePosition(back, out hit, 0.6f, NavMesh.AllAreas) ? hit.position : back;
            }
            return place;
        }

        Vector3 FillerPlaceRaw(string spotId, Vector3 spot, int rank, int index)
        {
            NavMeshHit hit;
            // A doorstep is where it is, path or no path: they walk the last of it across their own yard.
            if (Session.Fillers.House(spotId) != null) return spot;
            bool stool = spotId.Contains("_stool_") && HasAnchor(spotId);
            // The one whose stool it is sits on it, exactly.
            if (stool && rank == 0) return spot;
            if (rank > 0)
            {
                Quaternion facing;
                if (stool && fillerFacings.TryGetValue(spotId, out facing))
                {
                    // Somebody has the stool: stand behind them, off to one side, the way people do at a full counter.
                    Vector3 behind = spot + facing * new Vector3(((index * 31) % 9 - 4) * 0.11f, 0, -(0.95f + (index % 4) * 0.22f + (rank - 1) * 0.5f));
                    if (NavMesh.SamplePosition(behind, out hit, 0.6f, NavMesh.AllAreas)) return hit.position;
                }
                if (fillerFacings.TryGetValue(spotId, out facing))
                {
                    int place = (rank - 1) % 6, row = (rank - 1) / 6;
                    float side = (place / 2 + 1) * 0.85f * (place % 2 == 0 ? 1f : -1f);
                    // Not a parade: nobody is quite level with the next, or quite the same distance along.
                    float along = ((index * 31) % 7 - 3) * 0.07f, back = ((index * 17) % 5) * 0.11f;
                    Vector3 want = spot + facing * new Vector3(side + row * 0.4f + along, 0, -row * 0.95f - back);
                    if (NavMesh.SamplePosition(want, out hit, 0.45f, NavMesh.AllAreas)) return hit.position;
                }
                float turn = (rank * 137.5f + index * 23f) * Mathf.Deg2Rad, reach = 0.7f + 0.3f * (rank % 4);
                Vector3 ring = spot + new Vector3(Mathf.Cos(turn) * reach, 0, Mathf.Sin(turn) * reach);
                if (NavMesh.SamplePosition(ring, out hit, 1.0f, NavMesh.AllAreas)) return hit.position;
            }
            return NavMesh.SamplePosition(spot, out hit, 2f, NavMesh.AllAreas) ? hit.position : spot;
        }

        void UpdateFillers()
        {
            var fillers = Session.Fillers;
            if (fillerBody == null || cam == null) return;
            if (Time.unscaledTime - fillersCheckedAt < 0.25f) return;
            fillersCheckedAt = Time.unscaledTime;
            float timed = Time.realtimeSinceStartup;
            UpdateFillersNow(fillers);
            float took = (Time.realtimeSinceStartup - timed) * 1000f;
            FillerUpdateWorstMs = Mathf.Max(FillerUpdateWorstMs, took);
            FillerUpdateTotalMs += took; FillerUpdateCount++;
        }

        /// <summary>What working out who has a body costs, four times a second: for the scripted check, which resets these per view.</summary>
        public float FillerUpdateWorstMs, FillerUpdateTotalMs;
        public int FillerUpdateCount;

        void UpdateFillersNow(Fillers fillers)
        {

            double now = Session.Clock.AbsMinute;
            // After a sleep or a long wait everyone is somewhere else: start again, with nobody caught walking through a wall.
            bool jumped = fillersClock < 0 || System.Math.Abs(now - fillersClock) > 10;
            fillersClock = now;
            if (jumped) ClearFillers();

            Vector3 eye = cam.transform.position;
            float show = fillers.Settings.ShowWithin, hide = fillers.Settings.HideBeyond;
            for (int i = 0; i < fillerBody.Length; i++)
            {
                var step = fillers.At(i, now);
                var body = fillerBody[i];
                Vector3 spot;
                if (step == null || !FillerSpot(step.Spot, out spot)) { if (body != null) RemoveFiller(i); continue; }

                if (body != null)
                {
                    if (body.Step != step)
                    {
                        body.Step = step;
                        body.Target = step.Visible ? FillerPlace(step.Spot, spot, step.Rank, i) : spot;
                        body.HasFacing = step.Kind != "walk" && fillerFacings.TryGetValue(step.Spot, out body.Facing);
                        SeatFiller(body, step);
                    }
                    bool far = (body.transform.position - eye).sqrMagnitude > hide * hide;
                    // Home, through the gate, onto the bus: gone once they have got there.
                    // Anyone who should have been indoors a while ago and is somehow not there goes as soon as nobody is looking.
                    bool overdue = !step.Visible && now - step.From > 8 && !InView(body.transform.position, eye);
                    if (far || overdue || (!step.Visible && body.Arrived)) RemoveFiller(i);
                    continue;
                }

                if (!step.Visible || FillerBodies.Count >= fillers.Settings.MaxBodies) continue;
                Vector3 at = FillerPlace(step.Spot, spot, step.Rank, i);
                if (step.Kind == "walk")
                {
                    // Part of the way there already.
                    Vector3 from;
                    if (!FillerSpot(step.FromSpot, out from)) from = spot;
                    float done = step.To > step.From ? Mathf.Clamp01((float)((now - step.From) / (step.To - step.From))) : 1f;
                    NavMeshHit hit;
                    // Just out of their own front door: that is where they are, seen or not.
                    if (now - step.From < 2 && fillers.House(step.FromSpot) != null)
                    {
                        if ((from - eye).sqrMagnitude <= show * show) AddFiller(i, step, from, at);
                        continue;
                    }
                    Vector3 along = Vector3.Lerp(from, at, done);
                    if (!NavMesh.SamplePosition(along, out hit, 6f, NavMesh.AllAreas)) continue;
                    along = hit.position;
                    if ((along - eye).sqrMagnitude > show * show) continue;
                    if (!jumped && InView(along, eye)) continue;
                    AddFiller(i, step, along, at);
                }
                else
                {
                    if ((at - eye).sqrMagnitude > show * show) continue;
                    // Someone who has just come out of a door may appear at it. Anyone else waits until nobody is looking.
                    bool justOut = now - step.From < 2;
                    if (!jumped && !justOut && InView(at, eye)) continue;
                    AddFiller(i, step, at, at);
                }
            }
        }

        /// <summary>Close enough and on screen, so that appearing there would be seen.</summary>
        bool InView(Vector3 point, Vector3 eye)
        {
            if ((point - eye).sqrMagnitude > FillerPopRange * FillerPopRange) return false;
            Vector3 v = cam.WorldToViewportPoint(point + Vector3.up);
            return v.z > 0 && v.x > -0.05f && v.x < 1.05f && v.y > -0.05f && v.y < 1.05f;
        }

        void AddFiller(int i, FillerStep step, Vector3 at, Vector3 target)
        {
            var fillers = Session.Fillers;
            var actor = new GameObject().AddComponent<FillerActor>();
            actor.Init(this, i, fillers.Def(i), at);
            actor.Step = step;
            actor.Target = target;
            actor.HasFacing = step.Kind != "walk" && fillerFacings.TryGetValue(step.Spot, out actor.Facing);
            SeatFiller(actor, step, true);
            if (actor.HasFacing && step.Kind != "walk") actor.transform.rotation = actor.Facing;
            // Nobody walks at quite the same pace.
            actor.Pace = (float)fillers.Settings.Pace * (0.9f + 0.05f * (i % 6));
            fillerBody[i] = actor;
            FillerBodies.Add(actor);
        }

        void RemoveFiller(int i)
        {
            var actor = fillerBody[i];
            if (actor == null) return;
            fillerBody[i] = null;
            FillerBodies.Remove(actor);
            actor.LeaveStool();
            Destroy(actor.gameObject);
        }

        /// <summary>The clock has jumped and everyone is being put where they belong: the locals take their seats first, and the fillers come back to what is left.</summary>
        public void ResettleFillers() { ClearFillers(); fillersClock = -1; }

        void ClearFillers()
        {
            if (fillerBody == null) return;
            for (int i = 0; i < fillerBody.Length; i++) RemoveFiller(i);
        }

        /// <summary>The nearest filler body within the player's reach, or null.</summary>
        public FillerActor NearestFiller()
        {
            FillerActor best = null;
            float bestGap = TalkRange;
            foreach (var actor in FillerBodies)
            {
                Vector3 to = actor.transform.position - Player.transform.position;
                float gap = to.magnitude;
                if (gap >= bestGap) continue;
                // Not through a wall: someone on the other side of one is not someone you are talking to.
                if (Physics.Linecast(Player.transform.position + Vector3.up * 1.4f, actor.transform.position + Vector3.up * 1.4f, out RaycastHit wall, ~0, QueryTriggerInteraction.Ignore)
                    && wall.collider.GetComponentInParent<FillerActor>() == null && wall.collider.GetComponentInParent<PlayerController>() == null
                    && wall.distance < gap - 0.6f) continue;
                bestGap = gap; best = actor;
            }
            return best;
        }

        /// <summary>
        /// The player tried to talk to one of them. They turn, say their one line, and that is the whole of it:
        /// no text box opens and nothing is remembered.
        /// </summary>
        public void SpeakToFiller(FillerActor actor)
        {
            actor.LookAt(Player.transform.position, 2.5f);
            string line = Session.Fillers.BrushOff(actor.Index, Session.Clock.AbsMinute);
            ShowSubtitle(actor.Def.Name, line, false);
            fillerSpokeAt = Time.unscaledTime;
            if (FillerSpoke != null) FillerSpoke(actor.Def.Name, line);
        }

        /// <summary>A filler says something out loud. It is only put on screen when it is in earshot and nobody with more to say is talking.</summary>
        public void FillerSays(FillerActor actor, string line)
        {
            if (string.IsNullOrEmpty(line) || sleeping) return;
            if (Partner != null || Greeter != null || Typing || Waiting) return;
            if (Time.unscaledTime - fillerSpokeAt < FillerLineGap) return;
            if (subtitleLine != null && Time.unscaledTime < subtitleUntil) return;
            if (Vector3.Distance(ListenPoint, actor.transform.position) > FillerEarshot) return;
            fillerSpokeAt = Time.unscaledTime;
            ShowSubtitle(actor.Def.Name, line, false);
            if (FillerSpoke != null) FillerSpoke(actor.Def.Name, line);
        }

        /// <summary>
        /// Who a filler is passing: the player, a local in view or another filler, whichever is nearest within range.
        /// id is what the filler's "knows" list goes by ("player", a local's id, a filler's id); called is their first name.
        /// </summary>
        public bool NearestPerson(FillerActor self, float range, out string id, out string called, out Vector3 where)
        {
            id = called = null;
            where = Vector3.zero;
            float best = range * range;
            Vector3 me = self.transform.position;
            if (!Observing && Player != null)
            {
                float d = (Player.transform.position - me).sqrMagnitude;
                if (d < best) { best = d; id = "player"; called = Session.Player != null ? Session.Player.Name : null; where = Player.transform.position; }
            }
            foreach (var local in Locals)
            {
                if (!local.Visible) continue;
                float d = (local.transform.position - me).sqrMagnitude;
                if (d < best) { best = d; id = local.Id; called = local.Def.Name; where = local.transform.position; }
            }
            foreach (var other in FillerBodies)
            {
                if (other == self) continue;
                float d = (other.transform.position - me).sqrMagnitude;
                if (d < best) { best = d; id = other.Def.Id; called = other.Def.Name; where = other.transform.position; }
            }
            return id != null;
        }
    }
}
