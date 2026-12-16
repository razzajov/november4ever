using NovemberForever.Sim;
using NovemberForever.Town;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>The player's body: walks, runs with Shift held, and sits where there is a seat. The camera is over its shoulder.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        /// <summary>A brisk walk. Shift runs at BriskSpeed, where the run clip takes over (BodyAnimation.RunAbove).</summary>
        public float WalkSpeed = 2.2f;
        public float BriskSpeed = 5.0f;
        /// <summary>For scripted play: a ScriptedMove runs as if Shift were held.</summary>
        public bool ScriptedBrisk;
        public float MouseSensitivity = 0.12f;
        public float Yaw;
        public float Pitch = 10f;

        /// <summary>False while typing or in a menu.</summary>
        public bool InputEnabled = true;
        /// <summary>While input is off, keep drifting the way we were going (typing in slowed time).</summary>
        public bool Coast;
        /// <summary>When set, replaces the keyboard. x is strafe, y is forward. Used by the scripted play-through.</summary>
        public Vector2? ScriptedMove;
        public bool LookEnabled = true;
        /// <summary>The animator of the player's model, when there is one. Same parameters as the locals.</summary>
        public Animator Body;
        /// <summary>What is in the player's hand, by hand prop name, and what the arm does with it standing still. Set by the game.</summary>
        public string HeldProp = "", HeldHands = BodyActions.NoHands;
        /// <summary>How the player sits at a counter. Set by the game from the data (BodyActionSettings.SitterFor).</summary>
        public Sitter Style;
        float speedShown;

        public bool IsWalking { get; private set; }
        public float LastWalkTime { get; private set; } = -100f;

        /// <summary>The seat the player is on, or null when on their feet.</summary>
        public TownSeats.Seat Seat { get; private set; }
        public bool Seated { get { return Seat != null; } }

        CharacterController body;
        Vector3 lastMove;
        float fall;
        BodyHold hold;
        Animator heldFor;

        void Awake()
        {
            body = GetComponent<CharacterController>();
        }

        /// <summary>Take a seat. The game has already claimed it for the player.</summary>
        public void SitDown(TownSeats.Seat seat)
        {
            if (seat == null) return;
            LeaveSeat();
            if (gettingUp) { gettingUp = false; if (hold != null) hold.Drop(); }
            Seat = seat;
            body.enabled = false;
            lastMove = Vector3.zero;
            IsWalking = false;
        }

        /// <summary>Get up, onto the floor beside the seat.</summary>
        public void StandUp()
        {
            if (Seat == null) return;
            Vector3 at = ClearBeside(Seat), from = transform.position;
            float yaw = Seat.Rotation.eulerAngles.y;
            LeaveSeat();
            body.enabled = false;
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            riseFrom = from;
            riseTo = at;
            // Off a counter stool the body takes its time, and the camera goes with it (Update). Off anything else, at once.
            if (hold != null && hold.Rising) { gettingUp = true; return; }
            transform.position = at;
            body.enabled = true;
        }

        /// <summary>
        /// Where to get off: the seat's get-on point, or the other side or behind when something is in the way there (the next
        /// stool, a table). Put inside something, the player would be thrown out of it as soon as they can move.
        /// </summary>
        Vector3 ClearBeside(TownSeats.Seat seat)
        {
            if (!seat.AtCounter) return seat.Approach + Vector3.up * 0.1f;
            Vector3 mine = Quaternion.Inverse(seat.Rotation) * (seat.Approach - seat.Position);
            float r = body.radius + body.skinWidth;
            foreach (var local in new[] { mine, new Vector3(-mine.x, 0, mine.z), new Vector3(mine.x, 0, -0.5f), new Vector3(-mine.x, 0, -0.5f), new Vector3(0, 0, -0.6f), new Vector3(0, 0, -0.8f) })
            {
                Vector3 at = seat.Position + seat.Rotation * local;
                if (!Physics.CheckCapsule(at + Vector3.up * (r + 0.08f), at + Vector3.up * 1.5f, r, ~0, QueryTriggerInteraction.Ignore)) return at + Vector3.up * 0.02f;
            }
            return seat.Approach + Vector3.up * 0.1f;
        }

        void LeaveSeat()
        {
            if (Seat == null) return;
            if (Seat.Occupant == this) Seat.Occupant = null;
            Seat = null;
            if (hold != null) hold.Release();
            body.enabled = true;
        }

        Vector3 riseFrom, riseTo;
        bool gettingUp;
        /// <summary>Getting up off a counter stool: not walking yet.</summary>
        public bool GettingUp { get { return gettingUp; } }
        /// <summary>The counter contacts as last solved, for checks. Null off a counter stool.</summary>
        public BodyHold.ContactReport ContactsNow { get { return hold != null && Seat != null && Seat.AtCounter ? hold.Report : null; } }

        BodyHold Hold()
        {
            if (hold == null || heldFor != Body) { hold = Body != null ? new BodyHold(Body) : null; heldFor = Body; }
            if (hold != null) hold.Style = Style;
            return hold;
        }

        void LateUpdate()
        {
            if (Hold() == null) return;
            if (Seat != null) hold.Seat(Seat);
            hold.Hold(HeldProp, true);
            hold.Late();
        }

        public void Teleport(Vector3 position, float yaw)
        {
            LeaveSeat();
            if (hold != null) hold.Drop();
            gettingUp = false;
            body.enabled = false;
            transform.position = position;
            body.enabled = true;
            Yaw = yaw;
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            lastMove = Vector3.zero;
        }

        void Update()
        {
            var keys = Keyboard.current;
            var mouse = Mouse.current;

            if (LookEnabled && InputEnabled && mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = mouse.delta.ReadValue();
                Yaw += delta.x * MouseSensitivity;
                Pitch = Mathf.Clamp(Pitch - delta.y * MouseSensitivity, -15f, 40f);
            }

            if (Seat != null)
            {
                // Seated: stay put until a step is asked for. Looking around stays free.
                bool step = InputEnabled && (ScriptedMove.HasValue ? ScriptedMove.Value.sqrMagnitude > 0.01f
                    : keys != null && (keys.wKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame || keys.aKey.wasPressedThisFrame || keys.dKey.wasPressedThisFrame
                        || keys.upArrowKey.wasPressedThisFrame || keys.downArrowKey.wasPressedThisFrame || keys.leftArrowKey.wasPressedThisFrame || keys.rightArrowKey.wasPressedThisFrame));
                if (step) StandUp();
                else
                {
                    IsWalking = false;
                    // Onto a counter stool at the pace the sit-down clip lowers the body; onto anything else briskly.
                    transform.position = Vector3.MoveTowards(transform.position, Seat.Position, (Seat.AtCounter ? 0.6f : 2.5f) * Time.deltaTime);
                    transform.rotation = Quaternion.Slerp(transform.rotation, Seat.Rotation, 1f - Mathf.Exp(-10f * Time.deltaTime));
                    speedShown = 0f;
                    BodyAnimation.Drive(Body, 0f, false, BodyAnimation.BodyOn(Body, Seat), HeldProp.Length > 0 && Seat.Pose != BodyActions.Lie ? HeldHands : BodyActions.NoHands);
                    return;
                }
            }

            if (gettingUp)
            {
                // Getting up off a stool: they are walking again once the clip has them on their feet at the get-on point.
                bool done = hold == null || !hold.Rising;
                transform.position = done ? riseTo : Vector3.Lerp(riseFrom, riseTo, hold.RiseProgress);
                if (done) { gettingUp = false; body.enabled = true; }
                IsWalking = false;
                speedShown = 0f;
                BodyAnimation.Drive(Body, 0f, false, BodyActions.Stand, BodyActions.NoHands);
                return;
            }

            Vector3 move;
            if (InputEnabled)
            {
                Vector2 input = Vector2.zero;
                bool brisk = false;
                if (ScriptedMove.HasValue) { input = ScriptedMove.Value; brisk = ScriptedBrisk; }
                else if (keys != null)
                {
                    if (keys.wKey.isPressed || keys.upArrowKey.isPressed) input.y += 1;
                    if (keys.sKey.isPressed || keys.downArrowKey.isPressed) input.y -= 1;
                    if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) input.x += 1;
                    if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) input.x -= 1;
                    brisk = keys.leftShiftKey.isPressed;
                }
                input = Vector2.ClampMagnitude(input, 1f);
                var facing = Quaternion.Euler(0, Yaw, 0);
                move = facing * new Vector3(input.x, 0, input.y) * (brisk ? BriskSpeed : WalkSpeed);
                lastMove = move;
            }
            else
            {
                move = Coast ? lastMove : Vector3.zero;
                if (!Coast) lastMove = Vector3.zero;
            }

            IsWalking = move.sqrMagnitude > 0.2f;
            if (IsWalking)
            {
                LastWalkTime = Time.unscaledTime;
                var look = Quaternion.LookRotation(move.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-10f * Time.deltaTime));
            }

            fall = body.isGrounded ? -1f : fall - 9.8f * Time.deltaTime;
            body.Move((move + Vector3.up * fall) * Time.deltaTime);

            if (Body != null && Body.runtimeAnimatorController != null)
            {
                Vector3 flat = body.velocity; flat.y = 0;
                speedShown = Mathf.Lerp(speedShown, flat.magnitude, 1f - Mathf.Exp(-8f * Time.deltaTime));
                // Something in the hand: at it standing still, carried at the side on the move.
                string hands = HeldProp.Length == 0 ? BodyActions.NoHands : speedShown < BodyAnimation.StandingSpeed ? HeldHands : "carry";
                BodyAnimation.Drive(Body, speedShown, false, BodyActions.Stand, hands);
            }
        }
    }

    /// <summary>Wide over-the-shoulder camera. No cuts, ever.</summary>
    public sealed class FollowCamera : MonoBehaviour
    {
        public PlayerController Target;
        public float Distance = 3.6f;
        public float Height = 1.65f;
        public float Shoulder = 0.75f;
        bool bodyShown = true;

        void LateUpdate()
        {
            if (Target == null) return;
            var rot = Quaternion.Euler(Target.Pitch, Target.Yaw, 0);
            Vector3 pivot = Target.transform.position + Vector3.up * Height;
            Vector3 wanted = pivot + rot * new Vector3(Shoulder, 0.15f, -Distance);

            // Pull in when a wall is between the shoulder and the camera.
            Vector3 dir = wanted - pivot;
            RaycastHit hit;
            if (Physics.SphereCast(pivot, 0.2f, dir.normalized, out hit, dir.magnitude, ~0, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<PlayerController>() == null)
                wanted = pivot + dir.normalized * Mathf.Max(0.5f, hit.distance - 0.05f);

            // Squeezed against a wall: hide our own body rather than fill the screen with it.
            bool showBody = (wanted - pivot).magnitude > 1.3f;
            if (showBody != bodyShown)
            {
                bodyShown = showBody;
                foreach (var r in Target.GetComponentsInChildren<Renderer>()) r.enabled = showBody;
            }

            transform.position = wanted;
            // Look along the player's facing, not toed in toward them: a toed-in camera makes a straight walk
            // run off toward the right of the screen.
            transform.rotation = Quaternion.LookRotation((pivot + rot * new Vector3(Shoulder, 0.15f, 6f)) - wanted, Vector3.up);
        }
    }
}
