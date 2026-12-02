using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Postać gracza: strzałki (albo WASD / lewy drążek) poruszają względem kamery,
    // Enter (pad: X) atakuje, Spacja (pad: A) robi przewrotkę, F (pad: Y) łapie osłabionego potwora.
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerBody))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private ThirdPersonCamera cameraRig;
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(1)] private int attackDamage = 10;
        [SerializeField, Min(0.1f)] private float attackRadius = 1.8f;
        [SerializeField, Min(0.1f)] private float attackDuration = 0.4f;
        [SerializeField, Min(0.1f)] private float rollDuration = 0.55f;
        [SerializeField, Min(0f)] private float rollSpeed = 9f;
        [SerializeField, Min(0f)] private float rollCooldown = 0.3f;
        [SerializeField, Min(0.5f)] private float captureRange = 3.5f;

        private CharacterController controller;
        private PlayerBody body;
        private float verticalSpeed;
        private float attackStartedAt = -100f;
        private bool attackHitDone = true;
        private float rollStartedAt = -100f;
        private Vector3 rollDirection;

        // Gdy fałsz (steruje wypuszczony potwór), postać stoi i nie reaguje na klawisze.
        public bool InputEnabled { get; set; } = true;

        // Najbliższy potwór, którego można teraz złapać (dla podpowiedzi w HUD). Null, gdy żadnego nie ma w zasięgu.
        public Monster NearestCapturable { get; private set; }

        // Ostatnio trafiony potwór (dla paska życia w HUD).
        public Monster LastTarget { get; private set; }
        public float LastTargetTime { get; private set; } = -100f;

        private bool IsRolling { get { return Time.time - rollStartedAt < rollDuration; } }
        private bool IsAttacking { get { return Time.time - attackStartedAt < attackDuration; } }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            body = GetComponent<PlayerBody>();
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            Keyboard keyboard = Keyboard.current;
            Gamepad pad = Gamepad.current;

            if (!InputEnabled)
            {
                Move(Vector3.zero, 0f);
                NearestCapturable = null;
                body.Tick(0f, -1f, -1f, Time.deltaTime);
                return;
            }

            Vector2 input = ReadMoveInput(keyboard, pad);
            Vector3 direction = CameraRelative(input);

            if (!IsRolling && !IsAttacking && RollPressed(keyboard, pad) && Time.time - rollStartedAt >= rollDuration + rollCooldown)
            {
                rollStartedAt = Time.time;
                rollDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
            }

            if (!IsRolling && !IsAttacking && AttackPressed(keyboard, pad))
            {
                attackStartedAt = Time.time;
                attackHitDone = false;
            }

            Move(direction, input.magnitude);
            UpdateAttackHit();

            NearestCapturable = FindNearestCapturable();
            bool capturePressed = (keyboard != null && keyboard[Key.F].wasPressedThisFrame)
                                  || (pad != null && pad.buttonNorth.wasPressedThisFrame);
            if (capturePressed && NearestCapturable != null && PartyHolder.Current != null)
                PartyHolder.Current.TryThrowBall(NearestCapturable);

            float attackProgress = IsAttacking ? (Time.time - attackStartedAt) / attackDuration : -1f;
            float rollProgress = IsRolling ? (Time.time - rollStartedAt) / rollDuration : -1f;
            body.Tick(IsRolling ? 0f : Mathf.Clamp01(input.magnitude), attackProgress, rollProgress, Time.deltaTime);
        }

        private static Vector2 ReadMoveInput(Keyboard keyboard, Gamepad pad)
        {
            Vector2 input = Vector2.zero;
            if (keyboard != null)
            {
                if (keyboard[Key.UpArrow].isPressed || keyboard[Key.W].isPressed) input.y += 1f;
                if (keyboard[Key.DownArrow].isPressed || keyboard[Key.S].isPressed) input.y -= 1f;
                if (keyboard[Key.RightArrow].isPressed || keyboard[Key.D].isPressed) input.x += 1f;
                if (keyboard[Key.LeftArrow].isPressed || keyboard[Key.A].isPressed) input.x -= 1f;
            }
            if (pad != null)
                input += pad.leftStick.ReadValue();
            return Vector2.ClampMagnitude(input, 1f);
        }

        private Vector3 CameraRelative(Vector2 input)
        {
            float yaw = cameraRig != null ? cameraRig.Yaw : 0f;
            return Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.x, 0f, input.y);
        }

        private static bool AttackPressed(Keyboard keyboard, Gamepad pad)
        {
            return (keyboard != null && (keyboard[Key.Enter].wasPressedThisFrame || keyboard[Key.NumpadEnter].wasPressedThisFrame))
                   || (pad != null && pad.buttonWest.wasPressedThisFrame);
        }

        private static bool RollPressed(Keyboard keyboard, Gamepad pad)
        {
            return (keyboard != null && keyboard[Key.Space].wasPressedThisFrame)
                   || (pad != null && pad.buttonSouth.wasPressedThisFrame);
        }

        private void Move(Vector3 direction, float inputAmount)
        {
            Vector3 horizontal;
            if (IsRolling)
            {
                horizontal = rollDirection * rollSpeed;
                transform.rotation = Quaternion.LookRotation(rollDirection);
            }
            else
            {
                horizontal = direction * moveSpeed;
                if (direction.sqrMagnitude > 0.001f && !IsAttacking)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 12f * Time.deltaTime);
                if (IsAttacking)
                    horizontal *= 0.3f;
            }

            verticalSpeed = controller.isGrounded ? -1f : verticalSpeed - 20f * Time.deltaTime;
            horizontal.y = verticalSpeed;
            controller.Move(horizontal * Time.deltaTime);
        }

        // Trafienie następuje w środku zamachu, nie w pierwszej klatce.
        private void UpdateAttackHit()
        {
            if (attackHitDone || !IsAttacking)
                return;

            if ((Time.time - attackStartedAt) / attackDuration < 0.4f)
                return;

            attackHitDone = true;
            Vector3 center = transform.position + Vector3.up * 0.9f + transform.forward * 1.2f;
            Monster alreadyHit = null;
            var smashed = new System.Collections.Generic.List<Breakable>();
            foreach (Collider hit in Physics.OverlapSphere(center, attackRadius))
            {
                Breakable breakable = hit.GetComponentInParent<Breakable>();
                if (breakable != null)
                {
                    if (!breakable.IsHidden && !smashed.Contains(breakable))
                    {
                        smashed.Add(breakable);
                        breakable.Hit(attackDamage);
                    }
                    continue;
                }

                Monster monster = hit.GetComponentInParent<Monster>();
                if (monster == null || monster == alreadyHit || monster.IsHidden)
                    continue;

                monster.Hit(attackDamage);
                alreadyHit = monster;
                LastTarget = monster;
                LastTargetTime = Time.time;
            }
        }

        private Monster FindNearestCapturable()
        {
            Monster best = null;
            float bestDistance = captureRange * captureRange;
            foreach (Monster monster in FindObjectsByType<Monster>(FindObjectsSortMode.None))
            {
                if (monster.IsHidden)
                    continue;

                float distance = (monster.transform.position - transform.position).sqrMagnitude;
                if (distance <= bestDistance)
                {
                    bestDistance = distance;
                    best = monster;
                }
            }
            return best;
        }
    }
}
