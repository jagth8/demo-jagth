using System;

namespace Gra
{
    public sealed class CatchBall
    {
        public readonly string ItemId;
        public readonly string Name;
        public readonly float Multiplier;
        public readonly bool Guaranteed;

        public CatchBall(string itemId, string name, float multiplier, bool guaranteed)
        {
            ItemId = itemId;
            Name = name;
            Multiplier = multiplier;
            Guaranteed = guaranteed;
        }
    }

    // Kule chwytające i szansa złapania jak w Pokémonach (uproszczony wzór). Czysty C#.
    //   a = (3·maxHP − 2·HP) · współczynnik gatunku · mnożnik kuli / (3·maxHP),  szansa = a / 255 (maks. 100%).
    // Im mniej życia ma potwór i im lepsza kula, tym łatwiej. Kula mistrzowska łapie zawsze.
    public static class CatchBalls
    {
        public const int MinCatchRate = 1;
        public const int MaxCatchRate = 255;

        public static readonly CatchBall Basic = new CatchBall("kula_chwytajaca", "Kula chwytająca", 1f, false);
        public static readonly CatchBall Strong = new CatchBall("kula_silna", "Silna kula chwytająca", 2f, false);
        public static readonly CatchBall Master = new CatchBall("kula_mistrzowska", "Kula mistrzowska", 255f, true);

        public static readonly CatchBall[] All = { Basic, Strong, Master };

        public static CatchBall Find(string itemId)
        {
            foreach (CatchBall ball in All)
            {
                if (ball.ItemId == itemId)
                    return ball;
            }
            return null;
        }

        // Szansa w procentach (0..100).
        public static float ChancePercent(int hp, int maxHp, int catchRate, CatchBall ball)
        {
            if (ball == null || maxHp <= 0)
                return 0f;
            if (ball.Guaranteed)
                return 100f;

            int clampedHp = Math.Max(0, Math.Min(maxHp, hp));
            int rate = Math.Max(MinCatchRate, Math.Min(MaxCatchRate, catchRate));
            double a = (3.0 * maxHp - 2.0 * clampedHp) * rate * ball.Multiplier / (3.0 * maxHp);
            double percent = a / 255.0 * 100.0;
            return (float)Math.Max(0.0, Math.Min(100.0, percent));
        }

        // Rzut kulą w jednego potwora. PartyFull zwraca bez losowania; Captured dodaje potwora do drużyny.
        public static CaptureOutcome Throw(Party party, string monsterId, string monsterName, int hp, int maxHp,
            int catchRate, CatchBall ball, Func<int, int> rollBelow)
        {
            if (party == null)
                throw new ArgumentNullException("party");

            if (party.IsFull)
                return CaptureOutcome.PartyFull;

            float chance = ChancePercent(hp, maxHp, catchRate, ball);
            if (chance < 100f)
            {
                int threshold = (int)Math.Round(chance * 1000f);
                if (rollBelow == null || rollBelow(100000) >= threshold)
                    return CaptureOutcome.Failed;
            }

            return party.Add(new PartyMember(monsterId, monsterName)) ? CaptureOutcome.Captured : CaptureOutcome.PartyFull;
        }
    }
}
