using NUnit.Framework;

namespace Gra.Tests
{
    public class CaptureRulesTests
    {
        [TestCase(15, 30, 50, true)]
        [TestCase(16, 30, 50, false)]
        [TestCase(0, 30, 50, true)]
        [TestCase(30, 30, 100, true)]
        [TestCase(1, 30, 0, false)]
        [TestCase(0, 30, 0, true)]
        [TestCase(5, 0, 50, false)]
        public void IsWeakEnoughUsesThreshold(int hp, int maxHp, int threshold, bool expected)
        {
            Assert.AreEqual(expected, CaptureRules.IsWeakEnough(hp, maxHp, threshold));
        }

        [Test]
        public void HealthyMonsterIsNotCaught()
        {
            var party = new Party(3);
            var outcome = CaptureRules.TryCapture(party, "a", "A", 30, 30, 50, 100, null);
            Assert.AreEqual(CaptureOutcome.TooHealthy, outcome);
            Assert.AreEqual(0, party.Count);
        }

        [Test]
        public void WeakMonsterIsAlwaysCaughtAtFullChanceWithoutRolling()
        {
            var party = new Party(3);
            int rolls = 0;
            var outcome = CaptureRules.TryCapture(party, "a", "A", 10, 30, 50, 100, max => { rolls++; return 99; });
            Assert.AreEqual(CaptureOutcome.Captured, outcome);
            Assert.AreEqual(1, party.Count);
            Assert.AreEqual(0, rolls);
        }

        [Test]
        public void FullPartyBlocksCapture()
        {
            var party = new Party(1);
            party.Add(new PartyMember("x", "X"));
            var outcome = CaptureRules.TryCapture(party, "a", "A", 1, 30, 50, 100, null);
            Assert.AreEqual(CaptureOutcome.PartyFull, outcome);
            Assert.AreEqual(1, party.Count);
        }

        [Test]
        public void ChanceBelow100UsesRoll()
        {
            var party = new Party(3);
            Assert.AreEqual(CaptureOutcome.Failed, CaptureRules.TryCapture(party, "a", "A", 1, 30, 50, 40, max => 40));
            Assert.AreEqual(0, party.Count);
            Assert.AreEqual(CaptureOutcome.Captured, CaptureRules.TryCapture(party, "a", "A", 1, 30, 50, 40, max => 39));
            Assert.AreEqual(1, party.Count);
        }

        [Test]
        public void ZeroChanceNeverCaptures()
        {
            var party = new Party(3);
            Assert.AreEqual(CaptureOutcome.Failed, CaptureRules.TryCapture(party, "a", "A", 1, 30, 50, 0, max => 0));
        }
    }
}
