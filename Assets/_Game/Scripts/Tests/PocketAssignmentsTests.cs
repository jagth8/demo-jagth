using NUnit.Framework;

namespace Gra.Tests
{
    public class PocketAssignmentsTests
    {
        [Test]
        public void UnassignedItemsAreCommon()
        {
            var pockets = new PocketAssignments();
            Assert.AreEqual(Pocket.Common, pockets.Get("drewno"));
            Assert.AreEqual(Pocket.Common, pockets.Get(null));
            Assert.AreEqual(Pocket.Common, pockets.Get(""));
        }

        [Test]
        public void SetMovesItemAndReportsChange()
        {
            var pockets = new PocketAssignments();
            Assert.IsTrue(pockets.Set("drewno", Pocket.Crafting));
            Assert.AreEqual(Pocket.Crafting, pockets.Get("drewno"));
            Assert.IsFalse(pockets.Set("drewno", Pocket.Crafting));
            Assert.IsTrue(pockets.Set("drewno", Pocket.Common));
            Assert.AreEqual(Pocket.Common, pockets.Get("drewno"));
        }

        [Test]
        public void InvalidSetsAreIgnored()
        {
            var pockets = new PocketAssignments();
            Assert.IsFalse(pockets.Set("", Pocket.Key));
            Assert.IsFalse(pockets.Set(null, Pocket.Key));
            Assert.IsFalse(pockets.Set("a", (Pocket)99));
            Assert.AreEqual(Pocket.Common, pockets.Get("a"));
        }

        [Test]
        public void SaveAndLoadRoundTripAndBadData()
        {
            var pockets = new PocketAssignments();
            pockets.Set("a", Pocket.Healing);
            pockets.Set("b", Pocket.Key);
            PocketAssignments loaded = PocketAssignments.FromSave(pockets.ToSave());
            Assert.AreEqual(Pocket.Healing, loaded.Get("a"));
            Assert.AreEqual(Pocket.Key, loaded.Get("b"));

            Assert.AreEqual(Pocket.Common, PocketAssignments.FromSave(null).Get("a"));
            var bad = new PocketSave();
            bad.entries.Add(new PocketEntry { itemId = "x", pocket = 42 });
            bad.entries.Add(null);
            Assert.AreEqual(Pocket.Common, PocketAssignments.FromSave(bad).Get("x"));
        }

        [Test]
        public void NamesMatchThePockets()
        {
            Assert.AreEqual("Common items", PocketAssignments.NameOf(Pocket.Common));
            Assert.AreEqual("Crafting materials", PocketAssignments.NameOf(Pocket.Crafting));
            Assert.AreEqual(6, PocketAssignments.Count);
        }

        [Test]
        public void ShopItemsHaveDefaultPocketsThatCanBeOverridden()
        {
            var pockets = new PocketAssignments();
            Assert.AreEqual(Pocket.Healing, pockets.Get("mikstura_wielka"));
            Assert.AreEqual(Pocket.Catching, pockets.Get("kula_silna"));
            Assert.IsTrue(pockets.Set("mikstura", Pocket.Common));
            Assert.AreEqual(Pocket.Common, pockets.Get("mikstura"));
            PocketAssignments loaded = PocketAssignments.FromSave(pockets.ToSave());
            Assert.AreEqual(Pocket.Common, loaded.Get("mikstura"));
        }
    }
}
