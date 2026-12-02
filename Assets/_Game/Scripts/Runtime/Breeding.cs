using System;

namespace Gra
{
    // Zasady hodowli: kto może być rodzicem i kim zostanie potomek. Czysty C#.
    public static class Breeding
    {
        // Dwóch różnych członków drużyny o poprawnych numerach (0..partyCount-1).
        public static bool CanPair(int partyCount, int indexA, int indexB)
        {
            return indexA != indexB
                   && indexA >= 0 && indexB >= 0
                   && indexA < partyCount && indexB < partyCount;
        }

        // Potomek jest gatunkiem jednego z rodziców (50/50). Zwraca kopię; null, gdy żaden rodzic nie jest poprawny.
        public static PartyMember PickChild(PartyMember parentA, PartyMember parentB, Func<int, int> rollBelow)
        {
            bool aValid = parentA != null && !string.IsNullOrEmpty(parentA.monsterId);
            bool bValid = parentB != null && !string.IsNullOrEmpty(parentB.monsterId);

            if (!aValid && !bValid)
                return null;

            PartyMember chosen;
            if (aValid && bValid)
                chosen = rollBelow(2) == 0 ? parentA : parentB;
            else
                chosen = aValid ? parentA : parentB;

            return new PartyMember(chosen.monsterId, chosen.name);
        }
    }
}
