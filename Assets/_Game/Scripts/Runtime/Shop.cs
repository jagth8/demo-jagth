using System;
using System.Collections.Generic;

namespace Gra
{
    [Serializable]
    public class ShopCost
    {
        public string itemId;
        public string itemName;
        public int amount;
    }

    // Jedna oferta sklepu: za materiały dostajesz przedmiot. Odblokowuje ją poziom Ognika.
    public class ShopOffer
    {
        public string resultId;
        public string resultName;
        public int resultAmount = 1;
        public int requiredOgnikLevel;
        public List<ShopCost> costs = new List<ShopCost>();
    }

    public enum ShopResult
    {
        Bought,
        LevelTooLow,
        MissingMaterials,
        InvalidOffer
    }

    // Zasady kupowania: wszystko albo nic. Czysty C#.
    public static class ShopRules
    {
        public static ShopResult TryBuy(Inventory inventory, ShopOffer offer, int ognikLevel)
        {
            if (inventory == null || offer == null || string.IsNullOrEmpty(offer.resultId) || offer.resultAmount <= 0)
                return ShopResult.InvalidOffer;
            if (ognikLevel < offer.requiredOgnikLevel)
                return ShopResult.LevelTooLow;

            foreach (ShopCost cost in offer.costs)
            {
                if (cost == null || string.IsNullOrEmpty(cost.itemId) || cost.amount <= 0)
                    return ShopResult.InvalidOffer;
            }

            // Ten sam materiał może wystąpić w kosztach kilka razy, więc sumujemy zapotrzebowanie.
            var needed = new Dictionary<string, int>();
            foreach (ShopCost cost in offer.costs)
            {
                int already;
                needed.TryGetValue(cost.itemId, out already);
                needed[cost.itemId] = already + cost.amount;
            }

            foreach (KeyValuePair<string, int> pair in needed)
            {
                if (inventory.Count(pair.Key) < pair.Value)
                    return ShopResult.MissingMaterials;
            }

            foreach (KeyValuePair<string, int> pair in needed)
                inventory.TryRemove(pair.Key, pair.Value);

            inventory.Add(offer.resultId, offer.resultName, offer.resultAmount);
            return ShopResult.Bought;
        }
    }

    // Oferty dema.
    public static class ShopCatalog
    {
        public static List<ShopOffer> Create()
        {
            return new List<ShopOffer>
            {
                Offer("mikstura", "Mikstura", 0, Cost("drewno", "Drewno", 2), Cost("kamien", "Kamień", 1)),
                Offer("kula_chwytajaca", "Kula chwytająca", 0, Cost("kamien", "Kamień", 3)),
                Offer("kula_silna", "Silna kula chwytająca", 2,
                    Cost("kamien", "Kamień", 5), Cost(FragmentRanks.ItemId(2), FragmentRanks.ItemName(2), 2)),
                Offer("mikstura_wielka", "Wielka mikstura", 3,
                    Cost("drewno", "Drewno", 4), Cost(FragmentRanks.ItemId(3), FragmentRanks.ItemName(3), 2)),
                Offer("kula_mistrzowska", "Kula mistrzowska", 4,
                    Cost("kamien", "Kamień", 10), Cost(FragmentRanks.ItemId(4), FragmentRanks.ItemName(4), 3))
            };
        }

        private static ShopOffer Offer(string id, string name, int level, params ShopCost[] costs)
        {
            var offer = new ShopOffer { resultId = id, resultName = name, requiredOgnikLevel = level };
            offer.costs.AddRange(costs);
            return offer;
        }

        private static ShopCost Cost(string id, string name, int amount)
        {
            return new ShopCost { itemId = id, itemName = name, amount = amount };
        }
    }
}
