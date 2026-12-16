using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Game
{
    /// <summary>
    /// The body of one of the rest of the town, for as long as they are near enough to be seen. Where
    /// they should be and what they are doing comes from Sim.Fillers; this walks them there, stands or
    /// sits them, and has them say hello to whoever they pass. It is made when they come within sight
    /// and thrown away when they are out of it, so the town never carries more bodies than fillers.json allows.
    /// Their look is one of the character prefabs, tinted and resized.
    /// </summary>
    public sealed class FillerActor : MonoBehaviour
    {
        public int Index;
        public FillerDef Def;
        public FillerStep Step;
        /// <summary>Where the step wants them, and which way they face once there.</summary>
        public Vector3 Target;
        public Quaternion Facing = Quaternion.identity;
        public bool HasFacing;
        /// <summary>At the spot, flat distance, so the step's standing or sitting can begin.</summary>
        public bool Arrived { get; private set; }
        public float Pace = 1.4f;
        /// <summary>Set when the step has them sit and the town has a real seat there: how far the seat is above chair height.</summary>
        public bool Seated;
        public float SeatLift;
        float turn, nextGlance;
        bool sat;

        /// <summary>The counter stool they have taken in the town's seat registry, or null. Nobody else can sit on it meanwhile.</summary>
        public NovemberForever.Town.TownSeats.Seat Stool { get; private set; }
        /// <summary>On the stool, or getting onto it.</summary>
        public bool OnStool { get; private set; }
        public BodyHold.ContactReport ContactsNow { get { return hold != null && OnStool ? hold.Report : null; } }
        BodyHold hold;
        Vector3 riseFrom, riseTo;

        /// <summary>
        /// Claim this stool and go and sit on it, the way a local does: same clips, same contacts, same registry. settled puts
        /// them on it already. False when somebody has it or this body has no clips for it.
        /// </summary>
        public bool TakeStool(NovemberForever.Town.TownSeats.Seat seat, bool settled)
        {
            if (seat == Stool && seat != null) { Target = seat.Approach; return true; }
            LeaveStool();
            if (seat == null || (!seat.Free && seat.Occupant != this) || hold == null || !BodyAnimation.Can(animator, BodyActions.Perch)) return false;
            seat.Occupant = this;
            hold.Style = game.StyleOn(Def.Id, seat);
            Stool = seat;
            Target = seat.Approach;
            if (!settled) return true;
            OnStool = true;
            Arrived = true;
            transform.SetPositionAndRotation(seat.Position, seat.Rotation);
            hold.SettleOn(seat);
            return true;
        }

        /// <summary>Let the stool go. Someone on it gets up first and then walks.</summary>
        public void LeaveStool()
        {
            if (Stool == null) return;
            if (OnStool)
            {
                riseFrom = transform.position;
                riseTo = Stool.Approach;
                hold.Release();
                if (!hold.Rising) transform.position = riseTo;
            }
            if (Stool.Occupant == this) Stool.Occupant = null;
            Stool = null;
            OnStool = false;
        }

        void LateUpdate()
        {
            if (hold == null) return;
            if (OnStool) hold.Seat(Stool);
            hold.Late();
        }

        void OnDestroy() { if (Stool != null && Stool.Occupant == this) Stool.Occupant = null; }

        GameRoot game;
        Animator animator;
        bool hasSitting, hasCarrying;
        NavMeshPath path;
        Vector3 pathTarget;
        float pathAge = 99f, speedNow, lookAtUntil, nextNotice, born;
        int corner;
        Vector3 lookAt;
        double saidFor = -1, remarkedIn = -1;
        readonly Dictionary<string, double> greeted = new Dictionary<string, double>();
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        /// <summary>How much of a look's tint reaches the body. The tint is over the whole texture, face included, so it is kept to a cast.</summary>
        const float TintStrength = 0.5f;

        public void Init(GameRoot root, int index, FillerDef def, Vector3 at)
        {
            game = root;
            Index = index;
            Def = def;
            name = "Filler_" + def.Id;
            transform.position = at;
            born = Time.time;
            nextNotice = Time.time + 0.3f + (index % 7) * 0.07f;

            var look = def.Look ?? new FillerLookDef();
            var prefab = Resources.Load<GameObject>("Characters/" + look.Base);
            Color tint = look.Tint != null && look.Tint.Length >= 3 ? Color.Lerp(Color.white, new Color(look.Tint[0], look.Tint[1], look.Tint[2]), TintStrength) : Color.white;
            if (prefab != null)
            {
                var model = Instantiate(prefab, transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = new Vector3(look.Width, look.Height, look.Width);
                animator = model.GetComponentInChildren<Animator>();
                // The same model in a different coat: a tint over the whole texture, per body, with no new material.
                var block = new MaterialPropertyBlock();
                foreach (var r in model.GetComponentsInChildren<Renderer>())
                {
                    r.GetPropertyBlock(block);
                    block.SetColor(BaseColor, tint);
                    r.SetPropertyBlock(block);
                }
            }
            else
            {
                var body = GameRoot.Box(PrimitiveType.Capsule, transform, new Vector3(0, 0.9f, 0), new Vector3(0.55f * look.Width, 0.9f * look.Height, 0.55f * look.Width), tint * 0.7f);
                Destroy(body.GetComponent<Collider>());
            }
            if (animator != null)
                foreach (var p in animator.parameters)
                {
                    // Not yet: there is no seat under them until the action clips and seat anchors land, and a sitting pose on the pavement is worse than standing.
                    if (p.name == "Sitting") hasSitting = true;
                    if (p.name == "Carrying") hasCarrying = true;
                }
            // Nobody holds the same pose in the same beat as the next person: their own tempo, their own place in the loop,
            // and their own idea of square to the counter.
            if (animator != null)
            {
                animator.speed = 0.86f + 0.04f * (index % 8);
                animator.Update((index * 0.731f) % 3f);
            }
            if (animator != null) hold = new BodyHold(animator);
            turn = ((index * 53) % 61) - 30f;
            nextGlance = Time.time + 3f + (index * 1.7f) % 9f;
            path = new NavMeshPath();
            // Doors open ahead of them like anyone else. No keys: a shut place stays shut to them, and the sim never sends them to one.
            gameObject.AddComponent<NovemberForever.Town.DoorUser>();
        }

        void Update()
        {
            if (Step == null) return;
            float dt = Time.deltaTime;
            Vector3 before = transform.position;
            if (hold != null && hold.Rising)
            {
                transform.position = Vector3.Lerp(riseFrom, riseTo, hold.RiseProgress);
                Arrived = false;
                speedNow = 0f;
                BodyAnimation.Drive(animator, 0f, false);
                return;
            }
            float gap = Flat(Target - transform.position).magnitude;
            Arrived = gap < 0.35f;
            if (Stool != null && (OnStool || Arrived))
            {
                OnStool = Arrived = true;
                speedNow = 0f;
                transform.position = Vector3.MoveTowards(transform.position, Stool.Position, 0.6f * dt);
                transform.rotation = Quaternion.Slerp(transform.rotation, Stool.Rotation, 1f - Mathf.Exp(-10f * dt));
                BodyAnimation.Drive(animator, 0f, false, BodyActions.Perch, BodyActions.NoHands);
                if (Time.time < nextNotice) return;
                nextNotice = Time.time + 0.5f;
                Speak();
                return;
            }
            bool sitting = Arrived && Seated && Step.Sit;
            if (sitting != sat)
            {
                // Onto the stool, or off it: the seat is where the anchor is, at its own height.
                sat = sitting;
                Vector3 p = sitting ? Target : transform.position;
                p.y = Target.y + (sitting ? SeatLift : 0f);
                transform.position = p;
            }
            if (sat)
            {
                Face(Time.time < lookAtUntil ? lookAt - transform.position : Facing * Quaternion.Euler(0, turn * 0.3f, 0) * Vector3.forward, dt * 0.7f);
                BodyAnimation.Drive(animator, 0f, false);
                if (animator != null && hasSitting) animator.SetBool("Sitting", true);
                Glance();
                if (Time.time < nextNotice) return;
                nextNotice = Time.time + 0.5f;
                Speak();
                return;
            }

            if (!Arrived)
            {
                // Late for where they should already be: step out. Otherwise their own pace.
                bool late = Step.Kind != "walk";
                MoveToward(Target, Pace * (late ? 1.25f : 1f), dt);
            }
            else if (Time.time < lookAtUntil) Face(lookAt - transform.position, dt);
            else if (HasFacing) Face(Facing * Quaternion.Euler(0, turn, 0) * Vector3.forward, dt * 0.7f);
            if (Arrived && Step.Kind != "walk") Glance();

            float moved = dt > 0 ? Vector3.Distance(before, transform.position) / dt : 0;
            speedNow = Mathf.Lerp(speedNow, moved, 1f - Mathf.Exp(-8f * dt));
            BodyAnimation.Drive(animator, speedNow, false);
            if (animator != null)
            {
                if (hasSitting) animator.SetBool("Sitting", false);
                if (hasCarrying) animator.SetBool("Carrying", Step.Carry);
            }

            if (Time.time < nextNotice) return;
            nextNotice = Time.time + 0.5f;
            Speak();
            Notice();
        }

        /// <summary>The line that goes with what they have just started, once they are at it, and now and then a remark to nobody.</summary>
        void Speak()
        {
            var fillers = game.Session.Fillers;
            double now = game.Session.Clock.AbsMinute;
            if (Arrived && saidFor != Step.From)
            {
                saidFor = Step.From;
                // Only as it starts: not for something found half-done when they came into sight.
                if (now - Step.From < 3) { string line = fillers.Says(Index, Step); if (line != null) game.FillerSays(this, line); }
                return;
            }
            if (!Arrived || Step.Kind == "walk" || Step.Kind == "order" || Step.Kind == "pay") return;
            double slot = System.Math.Floor(now / System.Math.Max(5, fillers.Settings.RemarkMinutes));
            if (slot == remarkedIn) return;
            remarkedIn = slot;
            if (Time.time - born < 4f) return;
            string remark = fillers.Remark(Index, now);
            if (remark != null) game.FillerSays(this, remark);
        }

        /// <summary>Whoever is close and in front: a hello, by name for someone they know, once per meeting.</summary>
        void Notice()
        {
            if (Step.Kind == "order" || Step.Kind == "pay" || Step.Sit) return;
            string id, called;
            Vector3 where;
            if (!game.NearestPerson(this, 3.2f, out id, out called, out where)) return;
            Vector3 to = Flat(where - transform.position);
            if (to.sqrMagnitude > 0.01f && Vector3.Dot(to.normalized, transform.forward) < -0.2f) return;   // behind them
            double now = game.Session.Clock.AbsMinute, until;
            if (greeted.TryGetValue(id, out until) && now < until) return;
            greeted[id] = now + game.Session.Fillers.Settings.HelloAgainMinutes;
            string line = game.Session.Fillers.Hello(Index, id, called, now);
            if (line == null) return;
            LookAt(where, 1.6f);
            game.FillerSays(this, line);
        }

        /// <summary>
        /// Every so often they turn to whoever is beside them, or look round at the door, and turn back.
        /// Never at the player: being watched by a room is not what this is for.
        /// </summary>
        void Glance()
        {
            if (Time.time < nextGlance) return;
            nextGlance = Time.time + 7f + ((Index * 37 + (int)Time.time * 13) % 140) * 0.1f;
            FillerActor beside = null; float nearest = 2.2f;
            foreach (var other in game.FillerBodies)
            {
                if (other == this) continue;
                float d = Flat(other.transform.position - transform.position).magnitude;
                if (d < nearest) { nearest = d; beside = other; }
            }
            bool toThem = beside != null && (Index + (int)Time.time) % 3 != 0;
            Vector3 point = toThem ? beside.transform.position
                : transform.position + Quaternion.Euler(0, ((Index * 71 + (int)Time.time * 29) % 200) - 100f, 0) * (HasFacing ? Facing * Vector3.forward : transform.forward) * 3f;
            LookAt(point, 2.5f + (Index % 4) * 1.1f);
        }

        /// <summary>Turn to someone for a moment, if standing. Someone walking keeps walking.</summary>
        public void LookAt(Vector3 point, float seconds)
        {
            lookAt = point;
            lookAtUntil = Time.time + seconds;
        }

        void Face(Vector3 direction, float dt)
        {
            direction.y = 0;
            if (direction.sqrMagnitude < 0.01f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 1f - Mathf.Exp(-6f * dt));
        }

        void MoveToward(Vector3 target, float speed, float dt)
        {
            pathAge += Time.unscaledDeltaTime;
            // Their target only changes when the step does, so a path is kept much longer than a local's.
            if (pathAge > 2.5f || (target - pathTarget).sqrMagnitude > 1f)
            {
                pathAge = 0;
                pathTarget = target;
                corner = 1;
                NavMeshHit a = default(NavMeshHit), b = default(NavMeshHit);
                // From a doorstep or to one, the nearest walkable ground can be a yard away.
                bool ok = (NavMesh.SamplePosition(transform.position, out a, 2f, NavMesh.AllAreas) || NavMesh.SamplePosition(transform.position, out a, 12f, NavMesh.AllAreas))
                       && (NavMesh.SamplePosition(target, out b, 2f, NavMesh.AllAreas) || NavMesh.SamplePosition(target, out b, 12f, NavMesh.AllAreas))
                       && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path)
                       && path.status != NavMeshPathStatus.PathInvalid && path.corners.Length > 1;
                if (!ok) path.ClearCorners();
                // Past the end of the walkable ground and on the last of it across a yard: straight to the step, no going back.
                else if (Flat(target - transform.position).magnitude <= Flat(target - b.position).magnitude + 0.4f) path.ClearCorners();
                else if (Flat(a.position - transform.position).magnitude > 0.5f) corner = 0;   // walk to the path first
            }

            Vector3 next = target;
            var corners = path.corners;
            if (corners.Length > 1)
            {
                while (corner < corners.Length - 1 && Flat(corners[corner] - transform.position).magnitude < 0.25f) corner++;
                next = corner < corners.Length ? corners[corner] : target;
                if (corner >= corners.Length - 1 && Flat(next - transform.position).magnitude < 0.25f) next = target;
            }

            Vector3 step = Flat(next - transform.position);
            float distance = step.magnitude;
            if (distance < 0.001f) return;
            Vector3 pos = transform.position + step / distance * Mathf.Min(distance, speed * dt);

            RaycastHit ground;
            if (Physics.Raycast(pos + Vector3.up * 1.5f, Vector3.down, out ground, 4f, ~0, QueryTriggerInteraction.Ignore) && ground.collider.GetComponentInParent<PlayerController>() == null)
                pos.y = ground.point.y;
            else
                pos.y = Mathf.MoveTowards(pos.y, next.y, speed * dt);
            // A raised lawn has nothing on it a ray can find, and the ray lands on the ground underneath. The town's own ground height keeps them on top.
            if (!NovemberForever.Town.TownTerrain.Flat) pos.y = Mathf.Max(pos.y, NovemberForever.Town.TownTerrain.Height(pos));

            transform.position = pos;
            Face(step, dt);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    }
}
