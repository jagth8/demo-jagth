using NUnit.Framework;

namespace Gra.Tests
{
    public class BreedingTests
    {
        [Test]
        public void CanPairNeedsTwoDifferentValidIndexes()
        {
            Assert.IsTrue(Breeding.CanPair(3, 0, 2));
            Assert.IsFalse(Breeding.CanPair(3, 1, 1));
            Assert.IsFalse(Breeding.CanPair(3, -1, 1));
            Assert.IsFalse(Breeding.CanPair(3, 0, 3));
            Assert.IsFalse(Breeding.CanPair(0, 0, 1));
        }

        [Test]
        public void PickChildFollowsTheRollAndCopiesTheParent()
        {
            var a = new PartyMember("a", "Alfa");
            var b = new PartyMember("b", "Beta");
            PartyMember first = Breeding.PickChild(a, b, max => 0);
            PartyMember second = Breeding.PickChild(a, b, max => 1);
            Assert.AreEqual("a", first.monsterId);
            Assert.AreEqual("b", second.monsterId);
            Assert.AreNotSame(a, first);
        }

        [Test]
        public void PickChildFallsBackToTheValidParentOrNull()
        {
            var a = new PartyMember("a", "Alfa");
            Assert.AreEqual("a", Breeding.PickChild(a, null, max => 1).monsterId);
            Assert.AreEqual("a", Breeding.PickChild(new PartyMember("", "X"), a, max => 0).monsterId);
            Assert.IsNull(Breeding.PickChild(null, null, max => 0));
            Assert.IsNull(Breeding.PickChild(new PartyMember("", "X"), null, max => 0));
        }
    }
}
