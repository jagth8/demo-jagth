using System;
using System.Collections.Generic;

namespace Gra
{
    [Serializable]
    public class DropEntry
    {
        public string itemId = "odlamek";
        public string itemName = "Odłamek";
        public int minAmount = 1;
        public int maxAmount = 2;
        [UnityEngine.Range(0f, 100f)] public float chancePercent = 100f;
    }

    // Losuje łup z tabeli. Czysty C# (poza atrybutem zakresu w Inspectorze).
    public static class DropRoller
    {
        // rollBelow(n) zwraca liczbę 0..n-1. Szansa 100 daje zawsze, 0 nigdy (bez losowania); szansa ma dokładność 0,001%.
        // Ilość to min..max włącznie; max poniżej min traktujemy jak min. Puste ID i wpisy z ilością <= 0 są pomijane.
        public static List<ItemStack> Roll(IReadOnlyList<DropEntry> drops, Func<int, int> rollBelow)
        {
            var result = new List<ItemStack>();
            if (drops == null)
                return result;

            foreach (DropEntry drop in drops)
            {
                if (drop == null || string.IsNullOrEmpty(drop.itemId))
                    continue;

                float chance = float.IsNaN(drop.chancePercent) ? 0f : Math.Max(0f, Math.Min(100f, drop.chancePercent));
                if (chance <= 0f)
                    continue;
                if (chance < 100f)
                {
                    int threshold = (int)Math.Round(chance * 1000f);
                    if (rollBelow == null || rollBelow(100000) >= threshold)
                        continue;
                }

                int min = Math.Max(0, drop.minAmount);
                int max = Math.Max(min, drop.maxAmount);
                int amount = min;
                if (max > min && rollBelow != null)
                    amount = min + rollBelow(max - min + 1);

                if (amount > 0)
                    result.Add(new ItemStack(drop.itemId, drop.itemName, amount));
            }
            return result;
        }
    }
}
