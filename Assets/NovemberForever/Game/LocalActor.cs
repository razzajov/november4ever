using System.Collections.Generic;
using NovemberForever.Sim;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Game
{
    /// <summary>
    /// A local's body in the world. Where it should be comes from the simulation; this only
    /// walks it there, and during a conversation follows the movement tag.
    /// Uses the character prefab at Resources/Characters/&lt;id&gt; when there is one, else a capsule.
    /// </summary>
    public sealed partial class LocalActor : MonoBehaviour
    {
        public string Id;
        public LocalDef Def;
        public float WalkSpeed = 1.8f;
        /// <summary>Small sideways offset so two locals at one place do not stand inside each other.</summary>
        public Vector3 PlaceOffset;

        public bool InConversation;
        public string MoveTag = "stop";

        // How what they think of the player shows in the body. Set by GameRoot from the simulation.
        /// <summary>ResidentSim.Stance: "seek", "avoid", "cold", "warm" or "neutral".</summary>
        public string Stance = "neutral";
        /// <summary>Walking over to the player on purpose, to talk.</summary>
        public bool Approaching;
        /// <summary>How close they stand to talk, in metres. Nearer when warm, further when guarded or hurt.</summary>
        public float TalkGap = 1.45f;
        /// <summary>Walking pace from their mood: slower when low, brisker when irritated.</summary>
        public float MoodPace = 1f;
        const float GlanceRange = 7f, KeepAwayRange = 9f, KeepAwayStep = 4.5f, StopShort = 1.6f;
        /// <summary>Walking with the player: how far short of the spot beside them a companion settles, in step with them.</summary>
        const float KeepGap = 0.2f;
        Vector3 awaySpot, awayFrom;
        bool hasAwaySpot;
        public bool Visible { get; private set; } = true;

        /// <summary>Keeping out of the player, and the player out of them.</summary>
        public readonly PersonalSpace Space = new PersonalSpace();
        GameRoot game;
        Animator animator;
        Renderer[] renderers;
        NavMeshPath path;
        NovemberForever.Town.DoorUser doorUser;
        Vector3 pathTarget;
        float pathAge = 99f;
        int corner;
        float speedNow;
        Vector3 lastPlayerPos;
        float playerSpeed;

        public void Init(GameRoot root, LocalDef def, int index)
        {
            game = root;
            Def = def;
            Id = def.Id;
            name = "Local_" + def.Id;
            // A small ring around the spot, so several locals at one place do not stand in each other
            // and nobody is pushed through a wall however many locals there are.
            // Until they are first placed, the ring by index; after that PlaceSlot spreads whoever shares a place.
            PlaceOffset = SlotOffset(index);

            var prefab = Resources.Load<GameObject>("Characters/" + def.Id);
            if (prefab != null)
            {
                var model = Instantiate(prefab, transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                animator = model.GetComponentInChildren<Animator>();
            }
            else
            {
                var tint = new Color(def.Color[0], def.Color[1], def.Color[2]);
                var bodyShape = GameRoot.Box(PrimitiveType.Capsule, transform, new Vector3(0, 0.9f, 0), new Vector3(0.6f, 0.9f, 0.6f), tint);
                Destroy(bodyShape.GetComponent<Collider>());
                var nose = GameRoot.Box(PrimitiveType.Cube, transform, new Vector3(0, 1.55f, 0.3f), new Vector3(0.18f, 0.12f, 0.2f), tint * 0.6f);
                Destroy(nose.GetComponent<Collider>());
            }
            AttachProp(def.Prop);
            renderers = GetComponentsInChildren<Renderer>();
            path = new NavMeshPath();
            // Doors open ahead of them as they walk their routes. Locals have keys to where they work and live.
            doorUser = gameObject.AddComponent<NovemberForever.Town.DoorUser>();
            doorUser.HasKeys = true;
            doorUser.enabled = Visible;
            InitActions();
        }

        /// <summary>
        /// Something they pull along, such as Walt's oxygen cart. It trails just behind their right
        /// hand: the prop's "Handle" point is put where the hand hangs, and it moves with them.
        /// </summary>
        void AttachProp(string propName)
        {
            if (string.IsNullOrEmpty(propName)) return;
            var prefab = Resources.Load<GameObject>("Props/" + propName);
            if (prefab == null) { Debug.LogWarning("[local] No prop called " + propName + " for " + Id); return; }
            var prop = Instantiate(prefab, transform);
            prop.name = "Prop_" + propName;
            prop.transform.localPosition = Vector3.zero;
            prop.transform.localRotation = Quaternion.identity;
            foreach (var c in prop.GetComponentsInChildren<Collider>()) Destroy(c);
            Transform handle = null;
            foreach (var t in prop.GetComponentsInChildren<Transform>()) if (t.name == "Handle") handle = t;
            Vector3 grip = handle != null ? transform.InverseTransformPoint(handle.position) : Vector3.zero;
            prop.transform.localPosition = new Vector3(0.32f - grip.x, 0f, -0.28f - grip.z);
        }

        /// <summary>Sunflower spiral: slot 0 on the spot, the rest about a metre and more apart from each other.</summary>
        static Vector3 SlotOffset(int slot)
        {
            float turn = slot * 137.5f * Mathf.Deg2Rad, reach = 0.95f * Mathf.Sqrt(slot);
            return new Vector3(Mathf.Cos(turn) * reach, 0, Mathf.Sin(turn) * reach);
        }

        const float SlotGap = 0.85f;
        Vector3 slotPoint;
        bool hasSlotPoint;
        static readonly List<Vector3> slotTaken = new List<Vector3>();

        // Where at the place this local stands: everyone due there picks, in order, the first slot on the spiral whose
        // floor (after snapping to the navmesh) is clear of those who picked before. Redone a couple of times a second.
        string slotPlace;
        float slotAt = -99f;
        void RefreshSlot(string place, Vector3 spot)
        {
            if (place == slotPlace && Time.time - slotAt < 0.5f) return;
            slotPlace = place;
            slotAt = Time.time;
            slotTaken.Clear();
            var residents = game.Session.Residents;
            foreach (var other in game.Locals)
            {
                bool me = other == this;
                if (!me && (residents.WhereIs(other.Id).Place != place || residents.IsAway(other.Id))) continue;
                Vector3 own;
                if (!me && game.OwnSpot(place, other.Id, out own)) { slotTaken.Add(own); continue; }
                Vector3 pick = spot;
                for (int k = 0; k < 24; k++)
                {
                    Vector3 want = spot + SlotOffset(k), flat = want;
                    NavMeshHit hit;
                    if (NavMesh.SamplePosition(want, out hit, 1.0f, NavMesh.AllAreas)) flat = new Vector3(hit.position.x, spot.y, hit.position.z);
                    else if (k > 0) continue;   // off the floor: not a slot
                    pick = flat;
                    bool clear = true;
                    foreach (var t in slotTaken)
                        if (Flat(t - flat).sqrMagnitude < SlotGap * SlotGap) { clear = false; break; }
                    if (clear) break;
                }
                slotTaken.Add(pick);
                if (me) { slotPoint = pick; hasSlotPoint = true; return; }
            }
        }

        Vector3 ScheduleTarget(out bool placeVisible)
        {
            var where = game.Session.Residents.WhereIs(Id);
            var place = game.Session.World.Place(where.Place);
            placeVisible = place == null || place.Visible;
            Vector3 spot;
            // At home, in a home that has been built inside: their own spot in it, in plain view, walked to through
            // the street door and up the stairs like anyone else. Homes not built yet still swallow them at the door.
            if (where.Place == Def.Home && game.HomeSpot(Id, out spot))
            {
                placeVisible = true;
                NavMeshHit home;
                if (NavMesh.SamplePosition(spot, out home, 0.6f, NavMesh.AllAreas)) return home.position;
                return spot;
            }
            if (game.OwnSpot(where.Place, Id, out spot)) return spot;
            if (!game.StandSpot(where.Place, out spot))
            {
                // The town has nowhere for this. They go home and out of sight, or stay put: never off to the middle of the map.
                placeVisible = false;
                return game.StandSpot(Def.Home, out spot) ? spot : transform.position;
            }
            if (!placeVisible) return spot;
            RefreshSlot(where.Place, spot);
            return hasSlotPoint ? slotPoint : spot;
        }

        /// <summary>Put the local where the schedule says, at once. Used on load and after sleeping.</summary>
        public void Warp()
        {
            bool placeVisible;
            transform.position = ScheduleTarget(out placeVisible);
            if (placeVisible && game.Player != null) transform.position = PersonalSpace.Beside(game.Player, transform.position);
            Space.Reset();
            ResetIdle();
            SetVisible(placeVisible);
            pathAge = 99f;
            SettleAction(placeVisible);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            Vector3 before = transform.position;
            var player = game.Player.transform;
            Vector3 playerStep = Flat(player.position - lastPlayerPos);
            lastPlayerPos = player.position;
            if (dt > 0)
            {
                float v = playerStep.magnitude / dt;
                if (v > 8f) v = 0f;   // a warp or the first frame, not walking
                playerSpeed = Mathf.Lerp(playerSpeed, v, 1f - Mathf.Exp(-8f * dt));
            }

            bool going = false;
            if (InConversation || Approaching) leaning = false;
            if (UpdateSeated(dt))
            {
                // In a seat or a bed: they stay in it, and talk from it.
            }
            else if (InConversation)
            {
                SetVisible(true);
                Vector3 toPlayer = player.position - transform.position;
                toPlayer.y = 0;
                if (MoveTag == "walk_with")
                {
                    Vector3 beside = player.position + player.right * 0.95f;
                    float gap = Vector3.Distance(transform.position, beside);
                    // Keep pace with the player, plus a little to close the gap, so they walk alongside
                    // instead of trailing behind and rushing to catch up.
                    // While the player walks, catching up stays a brisk walk: past the run threshold the run clip would flicker on and off.
                    float catchUp = playerSpeed > BodyAnimation.RunBelow ? 5.6f : BodyAnimation.RunBelow - 0.2f;
                    // One steady pace, not a dash and a stop: at KeepGap behind the spot they go exactly as fast as the
                    // player, a little faster further back and slower closer in, so their legs match the ground they cover.
                    float pace = playerSpeed + (gap - KeepGap) * 1.5f;
                    if (playerSpeed < 0.3f && gap < 0.35f) pace = 0f;   // the player has stopped and they are beside them
                    // Near the spot they steer straight at it: a navmesh path to a point that moves with the player goes stale between
                    // repaths, and the body surged and checked twice a second (animator speed 30% over the ground it covered).
                    if (pace > 0.05f) { if (gap < 2f) StepToward(beside, Mathf.Min(catchUp, pace), dt); else MoveToward(beside, Mathf.Min(catchUp, pace), dt); }
                    Face(game.Player.IsWalking ? player.forward : toPlayer, dt);
                }
                else if (MoveTag == "turn_away")
                {
                    Face(Quaternion.Euler(0, 130f, 0) * toPlayer, dt);
                }
                else
                {
                    // Too close for how they feel about the player: they take a step back.
                    float apart = toPlayer.magnitude;
                    if (apart > 0.01f && apart < TalkGap - 0.3f) MoveToward(transform.position - toPlayer / apart * 0.6f, 0.7f, dt);
                    Face(toPlayer, dt);
                }
            }
            else if (Approaching)
            {
                // Going over to the player on purpose: stop a little short, facing them. GameRoot starts the talk.
                SetVisible(true);
                Vector3 fromPlayer = Flat(transform.position - player.position);
                float apart = fromPlayer.magnitude;
                Vector3 stopAt = player.position + (apart > 0.01f ? fromPlayer / apart : player.forward) * StopShort;
                if (apart > StopShort + 0.25f) MoveToward(stopAt, WalkSpeed * 1.2f * MoodPace, dt);
                else Face(player.position - transform.position, dt);
            }
            else if (game.Session.Residents.IsAway(Id))
            {
                // In a hospital bed, in the lockup, or dead: not in town. Gone from sight at once, wherever they were standing.
                SetVisible(false);
            }
            else
            {
                bool placeVisible;
                Vector3 target = ScheduleTarget(out placeVisible);
                if (Stance == "avoid" && placeVisible) target = KeepAway(target, player.position);
                else hasAwaySpot = false;
                target = ActionTarget(target, placeVisible);   // a seat or a wall, when that is what they are here for
                target = Potter(target, placeVisible);          // now and then a turn about the place
                // Measured flat: a spot whose height is off the ground by a little must still count as reached.
                float gap = Flat(target - transform.position).magnitude;
                if (gap > 0.3f && !(placeVisible && Visible && PersonalSpace.Taken(game.Player, target, transform.position)))
                {
                    going = true;
                    SetVisible(true);
                    if (Pottering && gap < 2f * IdleSet.WanderRadius + 1f) { running = false; MoveToward(target, PotterPace, dt); }
                    else MoveToward(target, PaceTo(gap), dt);
                }
                else if (!placeVisible) SetVisible(false);
                else if (!ArriveAction(dt) && !IdleFace(dt)) Glance(player.position, dt);
            }

            if (Visible && !Seated) transform.position = Space.Keep(game.Player, before, transform.position, WalkSpeed * MoodPace, going, dt);

            float moved = dt > 0 ? Flat(transform.position - before).magnitude / dt : 0;   // over the ground: a step up or down is not pace
            speedNow = Mathf.Lerp(speedNow, moved, 1f - Mathf.Exp(-8f * dt));
            DriveBody(speedNow);
            Mutter();
        }

        /// <summary>
        /// Standing at their spot with the player near: someone who likes them looks over, someone
        /// keeping away turns their back. Everyone else gets on with what they are doing.
        /// </summary>
        void Glance(Vector3 playerPos, float dt)
        {
            Vector3 toPlayer = Flat(playerPos - transform.position);
            float apart = toPlayer.magnitude;
            if (apart > KeepAwayRange || apart < 0.01f) return;
            if (Stance == "avoid") Face(-toPlayer, dt * 0.6f);
            else if ((Stance == "warm" || Stance == "seek") && apart < GlanceRange) Face(toPlayer, dt * 0.5f);
        }

        /// <summary>
        /// Where someone keeping away from the player stands instead of their usual spot: a few
        /// steps further off, on the far side, while the player is close. Kept steady so they do not jitter.
        /// </summary>
        Vector3 KeepAway(Vector3 spot, Vector3 playerPos)
        {
            Vector3 fromPlayer = Flat(spot - playerPos);
            if (fromPlayer.magnitude > KeepAwayRange) { hasAwaySpot = false; return spot; }
            if (hasAwaySpot && Flat(playerPos - awayFrom).magnitude < 1.5f) return awaySpot;
            Vector3 dir = fromPlayer.sqrMagnitude > 0.01f ? fromPlayer.normalized : Flat(transform.forward).normalized;
            Vector3 want = spot + dir * KeepAwayStep;
            NavMeshHit hit;
            awaySpot = NavMesh.SamplePosition(want, out hit, 2f, NavMesh.AllAreas) ? new Vector3(hit.position.x, spot.y, hit.position.z) : spot;
            awayFrom = playerPos;
            hasAwaySpot = true;
            return awaySpot;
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
            if (pathAge > 0.6f || (target - pathTarget).sqrMagnitude > 1f)
            {
                pathAge = 0;
                pathTarget = target;
                corner = 1;
                NavMeshHit a, b;
                // From and to the floor on their own level: the nearest navmesh can be a table or counter top (see FloorNear).
                Vector3 from, to;
                if (!FloorNear(transform.position, out from)) from = transform.position;
                if (!FloorNear(target, out to)) to = target;
                bool ok = NavMesh.SamplePosition(from, out a, 2f, NavMesh.AllAreas)
                       && NavMesh.SamplePosition(to, out b, 2f, NavMesh.AllAreas)
                       && NavMesh.CalculatePath(a.position, b.position, AreaMask, path)
                       && path.status != NavMeshPathStatus.PathInvalid && path.corners.Length > 1;
                if (!ok) path.ClearCorners();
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
            Vector3 heading = step / distance;
            Vector3 way = Steer(heading, distance);
            if (!InConversation) way = Space.Round(game.Player, transform.position, way);
            Vector3 pos = transform.position + way * Mathf.Min(distance, speed * dt);

            RaycastHit ground;
            if (Physics.Raycast(pos + Vector3.up * 1.5f, Vector3.down, out ground, 4f, ~0, QueryTriggerInteraction.Ignore) && ground.collider.GetComponentInParent<PlayerController>() == null)
                pos.y = ground.point.y;
            else
                pos.y = Mathf.MoveTowards(pos.y, next.y, speed * dt);

            transform.position = pos;
            if (!InConversation) Face(step, dt);
        }

        const float PassGap = 0.8f;

        /// <summary>Bend the way of walking away from locals close by, so people on one route pass each other instead of through.</summary>
        Vector3 Steer(Vector3 heading, float distanceLeft)
        {
            if (distanceLeft < 0.5f) return heading;   // arriving: the slot spacing keeps the end clear
            Vector3 push = Vector3.zero;
            foreach (var other in game.Locals)
            {
                if (other == this || !other.Visible) continue;
                Vector3 away = Flat(transform.position - other.transform.position);
                float d = away.magnitude;
                if (d >= PassGap) continue;
                // Dead on top of each other: the one later in the list steps aside to its right.
                away = d < 0.02f ? Flat(transform.right) : away / d;
                push += away * (1f - d / PassGap);
            }
            if (push.sqrMagnitude < 0.0001f) return heading;
            Vector3 dir = (heading + push * 1.5f).normalized;
            if (Vector3.Dot(dir, heading) < 0.2f) dir = heading;   // never turn back on the way
            NavMeshHit hit;
            return NavMesh.SamplePosition(transform.position + dir * 0.4f, out hit, 0.3f, NavMesh.AllAreas) ? dir : heading;
        }

        int areaMask = NavMesh.AllAreas, areaMaskVersion = -1;

        /// <summary>
        /// Where this local's routes may go: everywhere but the staff and residents' back doors of places they have no
        /// keys to (TownDoor.KeyAreas). So Tyler goes out through the Lamplight's kitchen door, and nobody else cuts through.
        /// </summary>
        int AreaMask
        {
            get
            {
                if (areaMaskVersion != NovemberForever.Town.TownDoor.KeyAreasVersion)
                {
                    areaMaskVersion = NovemberForever.Town.TownDoor.KeyAreasVersion;
                    areaMask = NovemberForever.Town.TownDoor.AreaMaskFor(HasKeysTo);
                }
                return areaMask;
            }
        }

        /// <summary>Keys to a place: it is their home, or it is in their keys (where they work).</summary>
        public bool HasKeysTo(string place)
        {
            if (Def == null || string.IsNullOrEmpty(place)) return false;
            string home = Def.Home ?? "";
            if (home == place || home == place + "_door") return true;
            return Def.Keys != null && Def.Keys.Contains(place);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        void SetVisible(bool visible)
        {
            if (Visible == visible) return;
            Visible = visible;
            foreach (var r in renderers) if (r != null) r.enabled = visible;
            if (doorUser != null) doorUser.enabled = visible;   // nobody out of sight opens a door
        }
    }
}
