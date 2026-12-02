using System;
using System.Collections.Generic;

namespace Gra
{
    // Fragmenty potwora w rangach 1–10. Każde pokonanie lub złapanie potwora zawsze daje fragmenty z puli:
    //  - liczba fragmentów to 2–4 (po równo),
    //  - ranga każdego fragmentu: 50% ranga potwora, 30% o 1 niższa, 15% o 2 niższe, 5% o 3 niższe (nie niżej niż 1),
    //  - dodatkowo 10% szansy na jeden bonusowy fragment o 1 rangę wyższy (nie wyżej niż 10).
    // Średnio wychodzi około 3 fragmenty na potwora.
    public static class FragmentRanks
    {
        public const int MinRank = 1;
        public const int MaxRank = 10;
        public const int MinFragments = 2;
        public const int MaxFragments = 4;
        public const int BonusChancePercent = 10;

        public static int ClampRank(int rank)
        {
            return Math.Max(MinRank, Math.Min(MaxRank, rank));
        }

        public static string ItemId(int rank)
        {
            return "fragment_r" + ClampRank(rank);
        }

        public static string ItemName(int rank)
        {
            return "Fragment potwora (ranga " + ClampRank(rank) + ")";
        }

        // Rozpoznaje ID fragmentu ("fragment_r1" … "fragment_r10"). Inne ID zwracają fałsz.
        public static bool TryGetRank(string itemId, out int rank)
        {
            rank = 0;
            const string prefix = "fragment_r";
            if (string.IsNullOrEmpty(itemId) || !itemId.StartsWith(prefix, StringComparison.Ordinal))
                return false;

            int parsed;
            if (!int.TryParse(itemId.Substring(prefix.Length), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out parsed))
                return false;
            if (parsed < MinRank || parsed > MaxRank)
                return false;

            rank = parsed;
            return true;
        }

        // roll = liczba 0..99.
        public static int RankFromRoll(int monsterRank, int roll)
        {
            int offset = roll < 50 ? 0 : roll < 80 ? 1 : roll < 95 ? 2 : 3;
            return ClampRank(ClampRank(monsterRank) - offset);
        }

        // rollBelow(n) zwraca liczbę 0..n-1. Kolejność losowań: liczba fragmentów, ranga każdego z nich, bonus.
        // Wynik jest posortowany rosnąco po randze, a fragmenty tej samej rangi są zsumowane.
        public static List<ItemStack> RollLoot(int monsterRank, Func<int, int> rollBelow, int bonusChancePercent = BonusChancePercent)
        {
            if (rollBelow == null)
                throw new ArgumentNullException("rollBelow");

            var perRank = new SortedDictionary<int, int>();
            int count = MinFragments + rollBelow(MaxFragments - MinFragments + 1);
            for (int i = 0; i < count; i++)
                AddOne(perRank, RankFromRoll(monsterRank, rollBelow(100)));

            if (rollBelow(100) < bonusChancePercent)
                AddOne(perRank, ClampRank(ClampRank(monsterRank) + 1));

            var result = new List<ItemStack>();
            foreach (KeyValuePair<int, int> pair in perRank)
                result.Add(new ItemStack(ItemId(pair.Key), ItemName(pair.Key), pair.Value));
            return result;
        }

        private static void AddOne(SortedDictionary<int, int> perRank, int rank)
        {
            int current;
            perRank.TryGetValue(rank, out current);
            perRank[rank] = current + 1;
        }
    }
}
