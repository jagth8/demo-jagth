using System;
using System.Collections.Generic;

namespace Gra
{
    [Serializable]
    public class OgnikSave
    {
        public int points;
    }

    // Poziom Ognika rośnie, gdy gracz oddaje mu fragmenty potworów. Czysty C#.
    //  - Fragment rangi r daje r punktów.
    //  - Poziom L (1–10) wymaga razem 10·L·(L+1)/2 punktów: 10, 30, 60, 100, 150, 210, 280, 360, 450, 550.
    //  - Każdy poziom podnosi o 3 punkty procentowe szansę na bonusowy fragment przy pokonaniu potwora.
    public sealed class OgnikProgress
    {
        public const int MaxLevel = 10;
        public const int PointsStep = 10;
        public const int BonusPerLevel = 3;

        public int Points { get; private set; }

        public static int PointsForLevel(int level)
        {
            int clamped = Math.Max(0, Math.Min(MaxLevel, level));
            return PointsStep * clamped * (clamped + 1) / 2;
        }

        public static int PointsForFragment(int rank)
        {
            return FragmentRanks.ClampRank(rank);
        }

        public int Level
        {
            get
            {
                int level = 0;
                while (level < MaxLevel && Points >= PointsForLevel(level + 1))
                    level++;
                return level;
            }
        }

        // 0 na najwyższym poziomie.
        public int PointsToNextLevel
        {
            get
            {
                int level = Level;
                return level >= MaxLevel ? 0 : PointsForLevel(level + 1) - Points;
            }
        }

        public int BonusFragmentChancePercent
        {
            get { return Math.Min(100, FragmentRanks.BonusChancePercent + Level * BonusPerLevel); }
        }

        public void AddPoints(int points)
        {
            if (points <= 0)
                return;
            Points = (int)Math.Min((long)Points + points, int.MaxValue);
        }

        // Zabiera z ekwipunku wszystkie fragmenty potworów i zamienia je na punkty. Zwraca dodane punkty.
        public int Feed(Inventory inventory, out int fragmentCount)
        {
            fragmentCount = 0;
            if (inventory == null)
                return 0;

            long total = 0;
            var stacks = new List<ItemStack>(inventory.Stacks);
            foreach (ItemStack stack in stacks)
            {
                int rank;
                if (!FragmentRanks.TryGetRank(stack.itemId, out rank) || stack.amount <= 0)
                    continue;

                int removed = inventory.RemoveAll(stack.itemId);
                fragmentCount += removed;
                total += (long)removed * PointsForFragment(rank);
            }

            int added = (int)Math.Min(total, int.MaxValue);
            AddPoints(added);
            return added;
        }

        public OgnikSave ToSave()
        {
            return new OgnikSave { points = Points };
        }

        public static OgnikProgress FromSave(OgnikSave save)
        {
            var progress = new OgnikProgress();
            if (save != null)
                progress.AddPoints(save.points);
            return progress;
        }
    }
}
