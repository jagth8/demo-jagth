using NUnit.Framework;

namespace Gra.Tests
{
    public class InventoryTests
    {
        [Test]
        public void AddSumsAmountsById()
        {
            var inventory = new Inventory();
            Assert.IsTrue(inventory.Add("drewno", "Drewno", 2));
            Assert.IsTrue(inventory.Add("drewno", "Drewno", 3));
            Assert.AreEqual(5, inventory.Count("drewno"));
            Assert.AreEqual(1, inventory.Stacks.Count);
        }

        [Test]
        public void InvalidAddsAreIgnored()
        {
            var inventory = new Inventory();
            Assert.IsFalse(inventory.Add("", "X", 1));
            Assert.IsFalse(inventory.Add(null, "X", 1));
            Assert.IsFalse(inventory.Add("a", "A", 0));
            Assert.IsFalse(inventory.Add("a", "A", -3));
            Assert.AreEqual(0, inventory.Stacks.Count);
            Assert.AreEqual(0, inventory.Count("a"));
        }

        [Test]
        public void HugeAmountsDoNotOverflow()
        {
            var inventory = new Inventory();
            inventory.Add("a", "A", int.MaxValue);
            inventory.Add("a", "A", 10);
            Assert.AreEqual(int.MaxValue, inventory.Count("a"));
        }

        [Test]
        public void SaveAndLoadRoundTripAndNullSave()
        {
            var inventory = new Inventory();
            inventory.Add("a", "Alfa", 4);
            inventory.Add("b", "Beta", 1);

            Inventory loaded = Inventory.FromSave(inventory.ToSave());

            Assert.AreEqual(4, loaded.Count("a"));
            Assert.AreEqual("Beta", loaded.Stacks[1].itemName);
            Assert.AreEqual(0, Inventory.FromSave(null).Stacks.Count);
        }

        [Test]
        public void RemoveAllTakesWholeStack()
        {
            var inventory = new Inventory();
            inventory.Add("a", "A", 4);
            inventory.Add("b", "B", 1);
            Assert.AreEqual(4, inventory.RemoveAll("a"));
            Assert.AreEqual(0, inventory.Count("a"));
            Assert.AreEqual(1, inventory.Stacks.Count);
            Assert.AreEqual(0, inventory.RemoveAll("a"));
            Assert.AreEqual(0, inventory.RemoveAll(null));
        }

        [Test]
        public void ClearEmptiesInventory()
        {
            var inventory = new Inventory();
            inventory.Add("a", "A", 1);
            inventory.Clear();
            Assert.AreEqual(0, inventory.Count("a"));
        }

        [Test]
        public void TryRemoveTakesExactAmountAndDropsEmptyStack()
        {
            var inventory = new Inventory();
            inventory.Add("a", "A", 5);
            Assert.IsTrue(inventory.TryRemove("a", 2));
            Assert.AreEqual(3, inventory.Count("a"));
            Assert.IsTrue(inventory.TryRemove("a", 3));
            Assert.AreEqual(0, inventory.Stacks.Count);
        }

        [Test]
        public void TryRemoveFailsWithoutChangingInventory()
        {
            var inventory = new Inventory();
            inventory.Add("a", "A", 2);
            Assert.IsFalse(inventory.TryRemove("a", 3));
            Assert.IsFalse(inventory.TryRemove("a", 0));
            Assert.IsFalse(inventory.TryRemove("a", -1));
            Assert.IsFalse(inventory.TryRemove("b", 1));
            Assert.AreEqual(2, inventory.Count("a"));
        }
    }
}
