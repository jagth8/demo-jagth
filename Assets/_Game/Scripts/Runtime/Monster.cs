using UnityEngine;

namespace Gra
{
    // Potwór na mapie: krąży po okolicy, ma pasek życia, można go bić i (gdy osłabł) złapać.
    // Po złapaniu znika, a po respawnSeconds pojawia się znowu z pełnym życiem (żeby można było testować w kółko).
    public class Monster : MonoBehaviour
    {
        private const float BarWidth = 1.2f;

        [SerializeField] private MonsterDefinition definition;
        [SerializeField, Min(0f)] private float wanderRadius = 6f;
        [SerializeField, Min(0f)] private float moveSpeed = 1.8f;
        [SerializeField, Min(0f)] private float respawnSeconds = 5f;
        [Tooltip("Po pokonaniu, jeśli nie zostanie złapany, potwór wraca po tylu sekundach.")]
        [SerializeField, Min(1f)] private float defeatedRespawnSeconds = 12f;
        [SerializeField, Min(0f)] private float aggroRadius = 9f;
        [SerializeField, Min(0.5f)] private float attackRange = 1.8f;
        [SerializeField, Min(0.1f)] private float attackInterval = 1.2f;

        private MonsterHealth health;
        private Vector3 home;
        private Vector3 target;
        private float nextMoveAt;
        private float flashUntil;
        private float nextAttackAt;
        private bool lootGiven;
        private static bool warnedNoInventory;
        private bool hidden;
        private Renderer[] bodyRenderers;
        private Collider[] colliders;
        private Transform bar;
        private Renderer barRenderer;

        public MonsterDefinition Definition => definition;
        public MonsterHealth Health => health;
        public bool IsHidden => hidden;

        // Ostatnio trafiony potwór (dla paska życia w HUD).
        public static Monster LastHit { get; private set; }
        public static float LastHitTime { get; private set; } = -100f;

        public string Id => definition != null ? definition.Id : "potwor";
        public string DisplayName => definition != null ? definition.DisplayName : "Potwór";

        public bool CanBeCaptured
        {
            get
            {
                if (hidden || health == null)
                    return false;
                int threshold = definition != null ? definition.CaptureThresholdPercent : 50;
                return CaptureRules.IsWeakEnough(health.Hp, health.MaxHp, threshold);
            }
        }

        public int CatchRate => definition != null ? definition.CatchRate : 120;
        public int CatchChancePercent => definition != null ? definition.CatchChancePercent : 100;

        private void Awake()
        {
            health = new MonsterHealth(definition != null ? definition.MaxHp : 30);
            home = transform.position;
            target = home;
            colliders = GetComponentsInChildren<Collider>();
            bodyRenderers = GetComponentsInChildren<Renderer>();
            ApplyColor(BodyColor());
            CreateBar();
        }

        private Color BodyColor()
        {
            return definition != null ? definition.Color : new Color(1f, 0.6f, 0.2f);
        }

        private void ApplyColor(Color color)
        {
            foreach (Renderer rendererComponent in bodyRenderers)
                rendererComponent.material.color = color;
        }

        private void CreateBar()
        {
            GameObject barObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barObject.name = "PasekZycia";
            Collider barCollider = barObject.GetComponent<Collider>();
            if (barCollider != null)
                Destroy(barCollider);
            bar = barObject.transform;
            bar.SetParent(transform, false);
            bar.localPosition = new Vector3(0f, 1.6f, 0f);
            barRenderer = barObject.GetComponent<Renderer>();
            barRenderer.material.color = new Color(0.3f, 0.9f, 0.3f);
        }

        private void Update()
        {
            if (hidden)
                return;

            if (flashUntil > 0f && Time.time >= flashUntil)
            {
                flashUntil = 0f;
                ApplyColor(BodyColor());
            }

            UpdateBar();
            if (!health.IsDefeated && !TryFight())
                Wander();
        }

        // Gdy gracz steruje wypuszczonym potworem w pobliżu, dziki goni go i atakuje.
        private bool TryFight()
        {
            Ally ally = Ally.Active;
            if (ally == null || ally.IsDefeated)
                return false;

            Vector3 toAlly = ally.transform.position - transform.position;
            toAlly.y = 0f;
            float distance = toAlly.magnitude;
            if (distance > aggroRadius)
                return false;

            if (distance > attackRange)
            {
                transform.position += toAlly.normalized * (moveSpeed * 1.6f * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toAlly), 8f * Time.deltaTime);
            }
            else if (Time.time >= nextAttackAt)
            {
                nextAttackAt = Time.time + attackInterval;
                ally.TakeDamage(definition != null ? definition.AttackDamage : 5);
            }
            return true;
        }

        private void UpdateBar()
        {
            Camera cam = Camera.main;
            if (cam != null)
                bar.rotation = cam.transform.rotation;

            float fraction = Mathf.Clamp01(health.Fraction);
            bar.localScale = new Vector3(BarWidth * Mathf.Max(fraction, 0.001f), 0.12f, 0.05f);
            barRenderer.material.color = CanBeCaptured ? new Color(1f, 0.85f, 0.2f) : new Color(0.3f, 0.9f, 0.3f);
        }

        private void Wander()
        {
            if (Time.time >= nextMoveAt && (transform.position - target).sqrMagnitude < 0.2f)
            {
                Vector2 offset = Random.insideUnitCircle * wanderRadius;
                target = home + new Vector3(offset.x, 0f, offset.y);
                nextMoveAt = Time.time + Random.Range(1f, 3f);
            }

            Vector3 flat = new Vector3(target.x, transform.position.y, target.z) - transform.position;
            if (flat.sqrMagnitude > 0.04f)
            {
                transform.position += flat.normalized * (moveSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), 6f * Time.deltaTime);
            }
        }

        // Zwraca prawdę, jeśli trafienie zbiło życie do zera.
        public bool Hit(int damage)
        {
            if (hidden)
                return false;

            LastHit = this;
            LastHitTime = Time.time;
            bool defeated = health.TakeDamage(damage);
            flashUntil = Time.time + 0.12f;
            ApplyColor(Color.white);
            if (defeated)
                OnDefeated();
            return defeated;
        }

        // Łup wypada raz na życie potwora: po pokonaniu albo po złapaniu, co będzie pierwsze.
        private void GiveLootOnce()
        {
            if (lootGiven)
                return;

            if (InventoryHolder.Current == null)
            {
                if (!warnedNoInventory)
                {
                    warnedNoInventory = true;
                    Debug.LogWarning("Gra: w scenie nie ma InventoryHolder, więc łup nie trafia do plecaka. Uruchom Tools > Gra > Utwórz scenę walki.");
                }
                return;
            }

            if (definition == null)
                Debug.LogWarning("Gra: potwór " + name + " nie ma przypisanego MonsterDefinition (pole Definition). Dostaje domyślne fragmenty rangi 1.");

            lootGiven = true;
            if (definition != null)
                InventoryHolder.Current.GiveMonsterLoot(definition.Rank, definition.ExtraDrops, definition.StatueMaterial, definition.StatueMaterialMin, definition.StatueMaterialMax);
            else
                InventoryHolder.Current.GiveMonsterLoot(1, null);
        }

        // Pokonany potwór daje łup, zostaje chwilę do złapania, a potem wraca na pole.
        private void OnDefeated()
        {
            GiveLootOnce();
            CancelInvoke(nameof(Respawn));
            Invoke(nameof(Respawn), defeatedRespawnSeconds);
        }

        // Wywołaj po udanym złapaniu: potwór znika i wraca po respawnSeconds.
        public void OnCaptured()
        {
            GiveLootOnce();
            SetHidden(true);
            CancelInvoke(nameof(Respawn));
            Invoke(nameof(Respawn), respawnSeconds);
        }

        private void Respawn()
        {
            health.Restore();
            lootGiven = false;
            transform.position = home;
            target = home;
            ApplyColor(BodyColor());
            SetHidden(false);
        }

        private void SetHidden(bool value)
        {
            hidden = value;
            foreach (Renderer rendererComponent in bodyRenderers)
                rendererComponent.enabled = !value;
            foreach (Collider colliderComponent in colliders)
                colliderComponent.enabled = !value;
            if (bar != null)
                bar.gameObject.SetActive(!value);
        }
    }
}
