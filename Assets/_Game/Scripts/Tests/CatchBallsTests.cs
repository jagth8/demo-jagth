using NUnit.Framework;

namespace Gra.Tests
{
    public class CatchBallsTests
    {
        [Test]
        public void LowerHpAndBetterBallGiveHigherChance()
        {
            float full = CatchBalls.ChancePercent(30, 30, 120, CatchBalls.Basic);
            float low = CatchBalls.ChancePercent(1, 30, 120, CatchBalls.Basic);
            float strongFull = CatchBalls.ChancePercent(30, 30, 120, CatchBalls.Strong);
            Assert.AreEqual(15.7f, full, 0.1f);
            Assert.Greater(low, full);
            Assert.AreEqual(full * 2f, strongFull, 0.01f);
        }

        [Test]
        public void ChanceIsCappedAndMasterBallAlwaysCatches()
        {
            Assert.AreEqual(100f, CatchBalls.ChancePercent(1, 30, 255, CatchBalls.Strong));
            Assert.AreEqual(100f, CatchBalls.ChancePercent(30, 30, 1, CatchBalls.Master));
        }

        [Test]
        public void InvalidInputsGiveZeroOrAreClamped()
        {
            Assert.AreEqual(0f, CatchBalls.ChancePercent(5, 0, 120, CatchBalls.Basic));
            Assert.AreEqual(0f, CatchBalls.ChancePercent(5, 30, 120, null));
            Assert.AreEqual(CatchBalls.ChancePercent(30, 30, 255, CatchBalls.Basic), CatchBalls.ChancePercent(30, 30, 999, CatchBalls.Basic));
            Assert.AreEqual(CatchBalls.ChancePercent(30, 30, 120, CatchBalls.Basic), CatchBalls.ChancePercent(99, 30, 120, CatchBalls.Basic));
            Assert.Greater(CatchBalls.ChancePercent(30, 30, -5, CatchBalls.Basic), 0f);
        }

        [Test]
        public void ThrowUsesTheRollAgainstTheChance()
        {
            var party = new Party(6);
            // Szansa ok. 15,7% = próg 15686 z 100000.
            Assert.AreEqual(CaptureOutcome.Failed, CatchBalls.Throw(party, "a", "A", 30, 30, 120, CatchBalls.Basic, max => 15686));
            Assert.AreEqual(0, party.Count);
            Assert.AreEqual(CaptureOutcome.Captured, CatchBalls.Throw(party, "a", "A", 30, 30, 120, CatchBalls.Basic, max => 15685));
            Assert.AreEqual(1, party.Count);
        }

        [Test]
        public void MasterBallDoesNotNeedARollAndFullPartyBlocks()
        {
            var party = new Party(1);
            Assert.AreEqual(CaptureOutcome.Captured, CatchBalls.Throw(party, "a", "A", 30, 30, 1, CatchBalls.Master, null));
            Assert.AreEqual(CaptureOutcome.PartyFull, CatchBalls.Throw(party, "b", "B", 30, 30, 1, CatchBalls.Master, null));
            Assert.AreEqual(1, party.Count);
        }

        [Test]
        public void ThreeDistinctBallsCanBeFoundById()
        {
            Assert.AreEqual(3, CatchBalls.All.Length);
            Assert.AreSame(CatchBalls.Strong, CatchBalls.Find("kula_silna"));
            Assert.IsNull(CatchBalls.Find("mikstura"));
            Assert.Less(CatchBalls.Basic.Multiplier, CatchBalls.Strong.Multiplier);
        }
    }
}
