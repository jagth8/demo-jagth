using System;

namespace Gra
{
    public enum CaptureOutcome
    {
        Captured = 0,
        TooHealthy = 1,
        PartyFull = 2,
        Failed = 3
    }

    // Zasady łapania potwora. Czysty C#.
    public static class CaptureRules
    {
        // Potwora można złapać, gdy jego życie spadło do progu (w procentach życia maksymalnego) albo niżej.
        public static bool IsWeakEnough(int hp, int maxHp, int thresholdPercent)
        {
            if (maxHp <= 0)
                return false;

            int threshold = Math.Max(0, Math.Min(100, thresholdPercent));
            return (long)Math.Max(0, hp) * 100 <= (long)maxHp * threshold;
        }

        // catchChancePercent: 100 = zawsze się udaje (tak w demo). Poniżej 100 losuje rollBelow(100), czyli liczbę 0..99.
        public static CaptureOutcome TryCapture(Party party, string monsterId, string monsterName, int hp, int maxHp,
            int thresholdPercent, int catchChancePercent, Func<int, int> rollBelow)
        {
            if (party == null)
                throw new ArgumentNullException("party");

            if (!IsWeakEnough(hp, maxHp, thresholdPercent))
                return CaptureOutcome.TooHealthy;

            if (party.IsFull)
                return CaptureOutcome.PartyFull;

            int chance = Math.Max(0, Math.Min(100, catchChancePercent));
            if (chance < 100)
            {
                if (rollBelow == null || rollBelow(100) >= chance)
                    return CaptureOutcome.Failed;
            }

            return party.Add(new PartyMember(monsterId, monsterName)) ? CaptureOutcome.Captured : CaptureOutcome.PartyFull;
        }
    }
}
