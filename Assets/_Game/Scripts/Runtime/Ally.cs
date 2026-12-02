using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Wypuszczony z drużyny potwór, którym gracz steruje: strzałki ruch, Z skok, Spacja przewrotka (chwilowo nietykalny), Enter atak.
    public class Ally : MonoBehaviour
    {
        private const float RollDuration = 0.5f;
        private const float RollSpeed = 8f;
        private const float AttackDuration = 0.35f;

        public static Ally Active { get; private set; }

        private MonsterDefinition definition;
        private MonsterHealth health;
        private CharacterController controller;
        private ThirdPersonCamera cameraRig;
        private Transform visual;
        private Renderer visualRenderer;
        private float verticalSpeed;
        private float rollStartedAt = -100f;
        private float attackStartedAt = -100f;
        private float flashUntil;
        private bool attackHitDone = true;
        private Vector3 rollDirection;

        public MonsterHealth Health => health;
        public bool IsDefeated => health != null && health.IsDefeated;
        public string DisplayName => definition != null ? definition.DisplayName : "Potwór";
        public bool IsInvulnerable => Time.time - rollStartedAt < RollDuration;

        private int AttackDamage => definition != null ? definition.AttackDamage : 8;
        private Color BodyColor => definition != null ? definition.Color : new Color(1f, 0.6f, 0.2f);
        private bool IsRolling => Time.time - rollStartedAt < RollDuration;
        private bool IsAttacking => Time.time - attackStartedAt < AttackDuration;

        public static Ally Spawn(MonsterDefinition definition, Vector3 position, float yaw, ThirdPersonCamera cameraRig)
        {
            var root = new GameObject("Sojusznik");
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            CharacterController character = root.AddComponent<CharacterController>();
            character.height = 1.6f;
            character.radius = 0.4f;
            character.center = new Vector3(0f, 0.8f, 0f);

            Ally ally = root.AddComponent<Ally>();
            ally.Init(definition, character, cameraRig);
            return ally;
        }

        private void Init(MonsterDefinition monsterDefinition, CharacterController character, ThirdPersonCamera rig)
        {
            definition = monsterDefinition;
            controller = character;
            cameraRig = rig;
            health = new MonsterHealth(definition != null ? definition.MaxHp : 30);

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Model";
            Collider bodyCollider = body.GetComponent<Collider>();
            if (bodyCollider != null)
                Destroy(bodyCollider);
            visual = body.transform;
            visual.SetParent(transform, false);
            visual.localPosition = new Vector3(0f, 0.8f, 0f);
            visual.localScale = new Vector3(0.9f, 0.8f, 0.9f);
            visualRenderer = body.GetComponent<Renderer>();
            visualRenderer.material.color = BodyColor;

            Active = this;
        }

        private void OnDestroy()
        {
            if (Active == this)
                Active = null;
        }

        // Zwraca prawdę, jeśli to trafienie pokonało potwora. W czasie przewrotki obrażenia nie działają.
        public bool TakeDamage(int damage)
        {
            if (IsInvulnerable || health == null || health.IsDefeated)
                return false;

            flashUntil = Time.time + 0.12f;
            visualRenderer.material.color = Color.white;
            return health.TakeDamage(damage);
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            if (flashUntil > 0f && Time.time >= flashUntil)
            {
                flashUntil = 0f;
                visualRenderer.material.color = BodyColor;
            }

            Keyboard keyboard = Keyboard.current;
            Gamepad pad = Gamepad.current;
            Vector2 input = ReadMoveInput(keyboard, pad);
            float yaw = cameraRig != null ? cameraRig.Yaw : 0f;
            Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.x, 0f, input.y);

            bool grounded = controller.isGrounded;
            if (!IsRolling && grounded && RollPressed(keyboard, pad))
            {
                rollStartedAt = Time.time;
                rollDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
            }

            if (!IsRolling && grounded && JumpPressed(keyboard, pad))
                verticalSpeed = 7f;

            if (!IsRolling && !IsAttacking && AttackPressed(keyboard, pad))
            {
                attackStartedAt = Time.time;
                attackHitDone = false;
            }

            Move(direction, grounded);
            UpdateAttackHit();
            UpdateVisual();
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

        private static bool RollPressed(Keyboard keyboard, Gamepad pad)
        {
            return (keyboard != null && keyboard[Key.Space].wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame);
        }

        private static bool JumpPressed(Keyboard keyboard, Gamepad pad)
        {
            return (keyboard != null && keyboard[Key.Z].wasPressedThisFrame) || (pad != null && pad.buttonSouth.wasPressedThisFrame);
        }

        private static bool AttackPressed(Keyboard keyboard, Gamepad pad)
        {
            return (keyboard != null && (keyboard[Key.Enter].wasPressedThisFrame || keyboard[Key.NumpadEnter].wasPressedThisFrame))
                   || (pad != null && pad.buttonWest.wasPressedThisFrame);
        }

        private void Move(Vector3 direction, bool grounded)
        {
            Vector3 velocity;
            if (IsRolling)
            {
                velocity = rollDirection * RollSpeed;
                transform.rotation = Quaternion.LookRotation(rollDirection);
            }
            else
            {
                velocity = direction * 5.5f;
                if (IsAttacking)
                    velocity *= 0.3f;
                else if (direction.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 12f * Time.deltaTime);
            }

            if (grounded && verticalSpeed < 0f)
                verticalSpeed = -1f;
            else
                verticalSpeed -= 20f * Time.deltaTime;

            velocity.y = verticalSpeed;
            controller.Move(velocity * Time.deltaTime);
        }

        private void UpdateAttackHit()
        {
            if (attackHitDone || !IsAttacking)
                return;
            if ((Time.time - attackStartedAt) / AttackDuration < 0.4f)
                return;

            attackHitDone = true;
            Vector3 center = transform.position + Vector3.up * 0.8f + transform.forward * 1.2f;
            Monster alreadyHit = null;
            var smashed = new System.Collections.Generic.List<Breakable>();
            foreach (Collider hit in Physics.OverlapSphere(center, 1.6f))
            {
                Breakable breakable = hit.GetComponentInParent<Breakable>();
                if (breakable != null && !breakable.IsHidden && !smashed.Contains(breakable))
                {
                    smashed.Add(breakable);
                    breakable.Hit(AttackDamage);
                    continue;
                }

                Monster monster = hit.GetComponentInParent<Monster>();
                if (monster == null || monster == alreadyHit || monster.IsHidden)
                    continue;

                monster.Hit(AttackDamage);
                alreadyHit = monster;
            }
        }

        private void UpdateVisual()
        {
            Quaternion rotation = Quaternion.identity;
            Vector3 position = new Vector3(0f, 0.8f, 0f);

            if (IsRolling)
                rotation = Quaternion.Euler((Time.time - rollStartedAt) / RollDuration * 360f, 0f, 0f);
            if (IsAttacking)
                position += Vector3.forward * (Mathf.Sin((Time.time - attackStartedAt) / AttackDuration * Mathf.PI) * 0.5f);

            visual.localRotation = rotation;
            visual.localPosition = position;
        }
    }
}
