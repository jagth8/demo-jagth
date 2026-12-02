using System.Collections.Generic;
using UnityEngine;

namespace Gra
{
    // Skała albo drzewo do rozbijania. Rozbija je wypuszczony potwór (Enter). Daje materiały i po jakimś czasie odrasta.
    public class Breakable : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHp = 20;
        [SerializeField, Min(0f)] private float respawnSeconds = 15f;
        [SerializeField] private List<DropEntry> drops = new List<DropEntry>();
        [SerializeField] private bool regrows = true;

        private MonsterHealth health;
        private Renderer[] renderers;
        private Collider[] colliders;
        private Vector3 baseScale;
        private float shakeUntil;
        private bool hidden;

        public bool IsHidden => hidden;

        // Wywoływane po rozbiciu (po wydaniu łupu).
        public event System.Action Smashed;

        // Dla obiektów tworzonych w czasie gry (np. uprawy z pola).
        public void Configure(List<DropEntry> newDrops, bool regrow)
        {
            drops = newDrops ?? new List<DropEntry>();
            regrows = regrow;
        }

        private void Awake()
        {
            health = new MonsterHealth(maxHp);
            renderers = GetComponentsInChildren<Renderer>();
            colliders = GetComponentsInChildren<Collider>();
            baseScale = transform.localScale;
        }

        private void Update()
        {
            if (hidden)
                return;

            transform.localScale = Time.time < shakeUntil ? baseScale * 1.08f : baseScale;
        }

        public void Hit(int damage)
        {
            if (hidden)
                return;

            shakeUntil = Time.time + 0.1f;
            if (!health.TakeDamage(damage))
                return;

            if (InventoryHolder.Current != null)
                InventoryHolder.Current.GiveLoot(drops);

            transform.localScale = baseScale;
            SetHidden(true);
            if (regrows)
                Invoke(nameof(Regrow), respawnSeconds);
            if (Smashed != null)
                Smashed();
        }

        private void Regrow()
        {
            health.Restore();
            SetHidden(false);
        }

        private void SetHidden(bool value)
        {
            hidden = value;
            foreach (Renderer rendererComponent in renderers)
                rendererComponent.enabled = !value;
            foreach (Collider colliderComponent in colliders)
                colliderComponent.enabled = !value;
        }
    }
}
