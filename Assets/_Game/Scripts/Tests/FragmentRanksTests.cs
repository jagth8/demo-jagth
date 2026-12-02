using System;
using NUnit.Framework;

namespace Gra.Tests
{
    public class FragmentRanksTests
    {
        private static Func<int, int> Seq(params int[] values)
        {
            int index = 0;
            return max => values[index++];
        }

        private static int Total(System.Collections.Generic.List<ItemStack> loot)
        {
            int total = 0;
            foreach (ItemStack stack in loot)
                total += stack.amount;
            return total;
        }

        [TestCase(5, 0, 5)]
        [TestCase(5, 49, 5)]
        [TestCase(5, 50, 4)]
        [TestCase(5, 79, 4)]
        [TestCase(5, 80, 3)]
        [TestCase(5, 94, 3)]
        [TestCase(5, 95, 2)]
        [TestCase(5, 99, 2)]
        [TestCase(1, 99, 1)]
        [TestCase(2, 99, 1)]
        public void RankFromRollFollowsDistribution(int monsterRank, int roll, int expected)
        {
            Assert.AreEqual(expected, FragmentRanks.RankFromRoll(monsterRank, roll));
        }

        [Test]
        public void LootIsSortedAndSumsSameRanks()
        {
            // 2 fragmenty (rzut 0), rangi: 5 i 2, brak bonusu.
            var loot = FragmentRanks.RollLoot(5, Seq(0, 0, 99, 99));
            Assert.AreEqual(2, loot.Count);
            Assert.AreEqual("fragment_r2", loot[0].itemId);
            Assert.AreEqual("fragment_r5", loot[1].itemId);
            Assert.AreEqual(1, loot[0].amount);
        }

        [Test]
        public void BonusFragmentHasHigherRank()
        {
            // 4 fragmenty (rzut 2) rangi 3 i bonus (rzut 5 < 10).
            var loot = FragmentRanks.RollLoot(3, Seq(2, 0, 0, 0, 0, 5));
            Assert.AreEqual(2, loot.Count);
            Assert.AreEqual("fragment_r3", loot[0].itemId);
            Assert.AreEqual(4, loot[0].amount);
            Assert.AreEqual("fragment_r4", loot[1].itemId);
            Assert.AreEqual(1, loot[1].amount);
        }

        [Test]
        public void NoBonusAtTenPercentBoundary()
        {
            var loot = FragmentRanks.RollLoot(3, Seq(0, 0, 0, 10));
            Assert.AreEqual(2, Total(loot));
        }

        [Test]
        public void BonusIsCappedAtRankTen()
        {
            var loot = FragmentRanks.RollLoot(10, Seq(0, 0, 0, 0));
            Assert.AreEqual(1, loot.Count);
            Assert.AreEqual("fragment_r10", loot[0].itemId);
            Assert.AreEqual(3, loot[0].amount);
        }

        [Test]
        public void LowRankNeverDropsBelowOne()
        {
            var loot = FragmentRanks.RollLoot(1, Seq(1, 99, 99, 99, 50));
            Assert.AreEqual(1, loot.Count);
            Assert.AreEqual("fragment_r1", loot[0].itemId);
            Assert.AreEqual(3, loot[0].amount);
        }

        [Test]
        public void EveryKillDropsBetweenTwoAndFiveFragmentsInRange()
        {
            var random = new System.Random(12345);
            for (int rank = 0; rank <= 12; rank++)
            {
                for (int i = 0; i < 300; i++)
                {
                    var loot = FragmentRanks.RollLoot(rank, max => random.Next(max));
                    int total = Total(loot);
                    Assert.GreaterOrEqual(total, 2);
                    Assert.LessOrEqual(total, 5);
                    foreach (ItemStack stack in loot)
                    {
                        Assert.Greater(stack.amount, 0);
                        StringAssert.StartsWith("fragment_r", stack.itemId);
                    }
                }
            }
        }

        [TestCase("fragment_r1", true, 1)]
        [TestCase("fragment_r10", true, 10)]
        [TestCase("fragment_r0", false, 0)]
        [TestCase("fragment_r11", false, 0)]
        [TestCase("fragment_r-1", false, 0)]
        [TestCase("fragment_rx", false, 0)]
        [TestCase("drewno", false, 0)]
        [TestCase("", false, 0)]
        [TestCase(null, false, 0)]
        public void TryGetRankParsesFragmentIds(string id, bool ok, int rank)
        {
            int result;
            Assert.AreEqual(ok, FragmentRanks.TryGetRank(id, out result));
            Assert.AreEqual(rank, result);
        }

        [Test]
        public void CustomBonusChanceIsUsed()
        {
            Assert.AreEqual(3, Total(FragmentRanks.RollLoot(3, Seq(0, 0, 0, 99), 100)));
            Assert.AreEqual(2, Total(FragmentRanks.RollLoot(3, Seq(0, 0, 0, 0), 0)));
        }

        [Test]
        public void NullRollerThrows()
        {
            Assert.Throws<ArgumentNullException>(() => FragmentRanks.RollLoot(3, null));
        }
    }
}
