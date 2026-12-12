using UnityEngine;
using UnityEngine.InputSystem;

namespace NovemberForever.Game
{
    /// <summary>Grey-box player: a capsule that walks, with the camera over its shoulder.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        public float WalkSpeed = 3.2f;
        public float BriskSpeed = 5.0f;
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
        float speedShown;

        public bool IsWalking { get; private set; }
        public float LastWalkTime { get; private set; } = -100f;

        CharacterController body;
        Vector3 lastMove;
        float fall;

        void Awake()
        {
            body = GetComponent<CharacterController>();
        }

        public void Teleport(Vector3 position, float yaw)
        {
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

            Vector3 move;
            if (InputEnabled)
            {
                Vector2 input = Vector2.zero;
                bool brisk = false;
                if (ScriptedMove.HasValue) input = ScriptedMove.Value;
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
                BodyAnimation.Drive(Body, speedShown, false);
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
