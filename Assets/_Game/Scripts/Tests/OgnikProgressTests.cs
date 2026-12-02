using NUnit.Framework;

namespace Gra.Tests
{
    public class OgnikProgressTests
    {
        [TestCase(0, 0)]
        [TestCase(9, 0)]
        [TestCase(10, 1)]
        [TestCase(29, 1)]
        [TestCase(30, 2)]
        [TestCase(549, 9)]
        [TestCase(550, 10)]
        [TestCase(99999, 10)]
        public void LevelFollowsThresholds(int points, int level)
        {
            var progress = new OgnikProgress();
            progress.AddPoints(points);
            Assert.AreEqual(level, progress.Level);
        }

        [Test]
        public void ThresholdsMatchFormula()
        {
            int[] expected = { 0, 10, 30, 60, 100, 150, 210, 280, 360, 450, 550 };
            for (int level = 0; level <= 10; level++)
                Assert.AreEqual(expected[level], OgnikProgress.PointsForLevel(level));
        }

        [Test]
        public void PointsToNextLevelAndMax()
        {
            var progress = new OgnikProgress();
            progress.AddPoints(4);
            Assert.AreEqual(6, progress.PointsToNextLevel);
            progress.AddPoints(1000);
            Assert.AreEqual(0, progress.PointsToNextLevel);
        }

        [Test]
        public void BonusChanceGrowsPerLevel()
        {
            var progress = new OgnikProgress();
            Assert.AreEqual(10, progress.BonusFragmentChancePercent);
            progress.AddPoints(60);
            Assert.AreEqual(19, progress.BonusFragmentChancePercent);
            progress.AddPoints(10000);
            Assert.AreEqual(40, progress.BonusFragmentChancePercent);
        }

        [Test]
        public void NonPositivePointsAndOverflowAreSafe()
        {
            var progress = new OgnikProgress();
            progress.AddPoints(-5);
            progress.AddPoints(0);
            Assert.AreEqual(0, progress.Points);
            progress.AddPoints(int.MaxValue);
            progress.AddPoints(10);
            Assert.AreEqual(int.MaxValue, progress.Points);
        }

        [Test]
        public void FeedTakesOnlyFragmentsAndGivesRankPoints()
        {
            var inventory = new Inventory();
            inventory.Add("fragment_r1", "F1", 3);
            inventory.Add("fragment_r4", "F4", 2);
            inventory.Add("drewno", "Drewno", 5);

            var progress = new OgnikProgress();
            int fragments;
            int added = progress.Feed(inventory, out fragments);

            Assert.AreEqual(5, fragments);
            Assert.AreEqual(3 * 1 + 2 * 4, added);
            Assert.AreEqual(11, progress.Points);
            Assert.AreEqual(0, inventory.Count("fragment_r1"));
            Assert.AreEqual(0, inventory.Count("fragment_r4"));
            Assert.AreEqual(5, inventory.Count("drewno"));
        }

        [Test]
        public void FeedHandlesNullAndEmptyInventory()
        {
            var progress = new OgnikProgress();
            int fragments;
            Assert.AreEqual(0, progress.Feed(null, out fragments));
            Assert.AreEqual(0, progress.Feed(new Inventory(), out fragments));
            Assert.AreEqual(0, fragments);
        }

        [Test]
        public void SaveAndLoadRoundTrip()
        {
            var progress = new OgnikProgress();
            progress.AddPoints(42);
            Assert.AreEqual(42, OgnikProgress.FromSave(progress.ToSave()).Points);
            Assert.AreEqual(0, OgnikProgress.FromSave(null).Points);
        }
    }
}
