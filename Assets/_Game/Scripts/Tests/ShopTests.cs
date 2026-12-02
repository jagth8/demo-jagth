using NUnit.Framework;

namespace Gra.Tests
{
    public class ShopTests
    {
        private static ShopOffer PotionOffer(int level = 0)
        {
            var offer = new ShopOffer { resultId = "mikstura", resultName = "Mikstura", requiredOgnikLevel = level };
            offer.costs.Add(new ShopCost { itemId = "drewno", itemName = "Drewno", amount = 2 });
            offer.costs.Add(new ShopCost { itemId = "kamien", itemName = "Kamień", amount = 1 });
            return offer;
        }

        [Test]
        public void BuyingTakesCostsAndGivesTheItem()
        {
            var inventory = new Inventory();
            inventory.Add("drewno", "Drewno", 5);
            inventory.Add("kamien", "Kamień", 1);
            Assert.AreEqual(ShopResult.Bought, ShopRules.TryBuy(inventory, PotionOffer(), 0));
            Assert.AreEqual(3, inventory.Count("drewno"));
            Assert.AreEqual(0, inventory.Count("kamien"));
            Assert.AreEqual(1, inventory.Count("mikstura"));
        }

        [Test]
        public void MissingOneMaterialChangesNothing()
        {
            var inventory = new Inventory();
            inventory.Add("drewno", "Drewno", 5);
            Assert.AreEqual(ShopResult.MissingMaterials, ShopRules.TryBuy(inventory, PotionOffer(), 0));
            Assert.AreEqual(5, inventory.Count("drewno"));
            Assert.AreEqual(0, inventory.Count("mikstura"));
        }

        [Test]
        public void OgnikLevelGatesTheOfferBeforeMaterials()
        {
            var inventory = new Inventory();
            inventory.Add("drewno", "Drewno", 9);
            inventory.Add("kamien", "Kamień", 9);
            Assert.AreEqual(ShopResult.LevelTooLow, ShopRules.TryBuy(inventory, PotionOffer(2), 1));
            Assert.AreEqual(9, inventory.Count("drewno"));
            Assert.AreEqual(ShopResult.Bought, ShopRules.TryBuy(inventory, PotionOffer(2), 2));
        }

        [Test]
        public void RepeatedCostItemsAreSummed()
        {
            var offer = new ShopOffer { resultId = "x", resultName = "X" };
            offer.costs.Add(new ShopCost { itemId = "a", itemName = "A", amount = 2 });
            offer.costs.Add(new ShopCost { itemId = "a", itemName = "A", amount = 2 });
            var inventory = new Inventory();
            inventory.Add("a", "A", 3);
            Assert.AreEqual(ShopResult.MissingMaterials, ShopRules.TryBuy(inventory, offer, 0));
            Assert.AreEqual(3, inventory.Count("a"));
            inventory.Add("a", "A", 1);
            Assert.AreEqual(ShopResult.Bought, ShopRules.TryBuy(inventory, offer, 0));
            Assert.AreEqual(0, inventory.Count("a"));
        }

        [Test]
        public void InvalidInputsAreRejected()
        {
            var inventory = new Inventory();
            Assert.AreEqual(ShopResult.InvalidOffer, ShopRules.TryBuy(null, PotionOffer(), 0));
            Assert.AreEqual(ShopResult.InvalidOffer, ShopRules.TryBuy(inventory, null, 0));
            var bad = PotionOffer();
            bad.costs[0].amount = 0;
            Assert.AreEqual(ShopResult.InvalidOffer, ShopRules.TryBuy(inventory, bad, 0));
            var empty = new ShopOffer();
            Assert.AreEqual(ShopResult.InvalidOffer, ShopRules.TryBuy(inventory, empty, 0));
        }

        [Test]
        public void CatalogOffersAreAllValidAndGatedByAscendingLevel()
        {
            var offers = ShopCatalog.Create();
            Assert.GreaterOrEqual(offers.Count, 4);
            foreach (ShopOffer offer in offers)
            {
                Assert.IsNotEmpty(offer.resultId);
                Assert.IsNotEmpty(offer.costs);
            }
            Assert.AreEqual(0, offers[0].requiredOgnikLevel);
        }
    }
}
