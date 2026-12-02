using UnityEngine;

namespace Gra
{
    // Rodzaj potwora. Tworzysz go w Project: prawy klik > Create > Gra > Potwór.
    [CreateAssetMenu(fileName = "Potwor_", menuName = "Gra/Potwór", order = 0)]
    public class MonsterDefinition : ScriptableObject
    {
        [Tooltip("Stałe ID potwora. Trafia do zapisu drużyny, więc po starcie gry go nie zmieniaj.")]
        [SerializeField] private string id = "potwor";

        [Tooltip("Nazwa pokazywana graczowi.")]
        [SerializeField] private string displayName = "Potwór";

        [Tooltip("Życie potwora.")]
        [SerializeField, Min(1)] private int maxHp = 30;

        [Tooltip("Gdy życie spadnie do tylu procent życia maksymalnego albo niżej, potwora można złapać.")]
        [SerializeField, Range(0, 100)] private int captureThresholdPercent = 50;

        [Tooltip("Szansa złapania w procentach. 100 = zawsze się udaje (tak w demo).")]
        [SerializeField, Range(0, 100)] private int catchChancePercent = 100;

        [Tooltip("Współczynnik łapania gatunku jak w Pokémonach (1 = bardzo trudny, 255 = bardzo łatwy). Szansę liczy się z życia potwora i rodzaju kuli.")]
        [SerializeField, Range(1, 255)] private int catchRate = 120;

        [Tooltip("Obrażenia jednego ataku (zarówno gdy gracz steruje tym potworem, jak i gdy atakuje dziki).")]
        [SerializeField, Min(1)] private int attackDamage = 8;

        [Tooltip("Ranga potwora 1–10. Każdy potwór zawsze daje 2–4 Fragmenty potwora, głównie jego rangi, czasem niższych, a z szansą 10% jeden bonusowy o rangę wyższy (FragmentRanks).")]
        [SerializeField, Range(1, 10)] private int rank = 1;

        [Tooltip("Dodatkowy łup poza fragmentami (np. materiały). Łup wypada po pokonaniu albo złapaniu potwora, raz na jego życie.")]
        [SerializeField] private DropEntry[] extraDrops = new DropEntry[0];

        [Tooltip("Materiał dla Statuy Nagród, który ten potwór zostawia po pokonaniu albo złapaniu (trafia prosto do kieszeni materiałów statuy). Puste = brak.")]
        [SerializeField] private StatuaNagrod.MaterialDefinition statueMaterial;

        [Tooltip("Ile sztuk materiału statuy wypada (od–do, włącznie).")]
        [SerializeField, Min(1)] private int statueMaterialMin = 1;
        [SerializeField, Min(1)] private int statueMaterialMax = 2;

        [Tooltip("Kolor kapsuły zastępującej model. Gdy dodasz własny model, kolor możesz zignorować.")]
        [SerializeField] private Color color = new Color(1f, 0.6f, 0.2f);

        public string Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public int MaxHp => maxHp;
        public int CaptureThresholdPercent => captureThresholdPercent;
        public int CatchChancePercent => catchChancePercent;
        public int CatchRate => catchRate;
        public int AttackDamage => attackDamage;
        public int Rank => FragmentRanks.ClampRank(rank);

        public System.Collections.Generic.IReadOnlyList<DropEntry> ExtraDrops => extraDrops;
        public StatuaNagrod.MaterialDefinition StatueMaterial => statueMaterial;
        public int StatueMaterialMin => statueMaterialMin;
        public int StatueMaterialMax => System.Math.Max(statueMaterialMin, statueMaterialMax);
        public Color Color => color;
    }
}
