using System;

namespace Gra
{
    // Życie potwora. Czysty C#, bez Unity.
    public sealed class MonsterHealth
    {
        public MonsterHealth(int maxHp)
        {
            MaxHp = Math.Max(1, maxHp);
            Hp = MaxHp;
        }

        public int MaxHp { get; }
        public int Hp { get; private set; }
        public bool IsDefeated { get { return Hp <= 0; } }

        // 0..1
        public float Fraction { get { return (float)Hp / MaxHp; } }

        // Zwraca prawdę, jeśli to trafienie zbiło życie do zera. Ujemne obrażenia są ignorowane.
        public bool TakeDamage(int damage)
        {
            if (damage <= 0 || Hp <= 0)
                return false;

            Hp = Math.Max(0, Hp - damage);
            return Hp == 0;
        }

        public void Restore()
        {
            Hp = MaxHp;
        }
    }
}
