using System.Collections.Generic;
using NUnit.Framework;

namespace Gra.Tests
{
    public class DropRollerTests
    {
        private static DropEntry Entry(string id, int min, int max, int chance)
        {
            return new DropEntry { itemId = id, itemName = id, minAmount = min, maxAmount = max, chancePercent = chance };
        }

        [Test]
        public void FullChanceAndFixedAmountNeedNoRolls()
        {
            int rolls = 0;
            List<ItemStack> result = DropRoller.Roll(new[] { Entry("a", 2, 2, 100) }, max => { rolls++; return 0; });
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(2, result[0].amount);
            Assert.AreEqual(0, rolls);
        }

        [Test]
        public void AmountUsesRollWithinRangeInclusive()
        {
            Assert.AreEqual(1, DropRoller.Roll(new[] { Entry("a", 1, 3, 100) }, max => 0)[0].amount);
            Assert.AreEqual(3, DropRoller.Roll(new[] { Entry("a", 1, 3, 100) }, max => max - 1)[0].amount);
        }

        [Test]
        public void ChanceBelow100UsesRoll()
        {
            Assert.AreEqual(0, DropRoller.Roll(new[] { Entry("a", 1, 1, 30) }, max => 30000).Count);
            Assert.AreEqual(1, DropRoller.Roll(new[] { Entry("a", 1, 1, 30) }, max => 29999).Count);
        }

        [Test]
        public void FractionalChanceIsHonoured()
        {
            var drops = new[] { new DropEntry { itemId = "a", itemName = "a", minAmount = 1, maxAmount = 1, chancePercent = 2.5f } };
            Assert.AreEqual(0, DropRoller.Roll(drops, max => 2500).Count);
            Assert.AreEqual(1, DropRoller.Roll(drops, max => 2499).Count);
        }

        [Test]
        public void ZeroChanceNeverDrops()
        {
            Assert.AreEqual(0, DropRoller.Roll(new[] { Entry("a", 1, 1, 0) }, max => 0).Count);
        }

        [Test]
        public void MaxBelowMinActsAsMinAndBadEntriesAreSkipped()
        {
            var drops = new[] { Entry("a", 3, 1, 100), Entry("", 1, 1, 100), Entry("b", 0, 0, 100), null };
            List<ItemStack> result = DropRoller.Roll(drops, max => 0);
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(3, result[0].amount);
        }

        [Test]
        public void NullTableGivesEmptyList()
        {
            Assert.AreEqual(0, DropRoller.Roll(null, null).Count);
        }
    }
}
