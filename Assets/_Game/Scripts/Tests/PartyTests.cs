using NUnit.Framework;

namespace Gra.Tests
{
    public class PartyTests
    {
        [Test]
        public void AddRespectsCapacity()
        {
            var party = new Party(2);
            Assert.IsTrue(party.Add(new PartyMember("a", "A")));
            Assert.IsTrue(party.Add(new PartyMember("b", "B")));
            Assert.IsTrue(party.IsFull);
            Assert.IsFalse(party.Add(new PartyMember("c", "C")));
            Assert.AreEqual(2, party.Count);
        }

        [Test]
        public void EmptyIdAndNullAreRejected()
        {
            var party = new Party(3);
            Assert.IsFalse(party.Add(null));
            Assert.IsFalse(party.Add(new PartyMember("", "X")));
            Assert.AreEqual(0, party.Count);
        }

        [Test]
        public void SameMonsterCanBeCaughtTwice()
        {
            var party = new Party(3);
            party.Add(new PartyMember("a", "A"));
            party.Add(new PartyMember("a", "A"));
            Assert.AreEqual(2, party.Count);
        }

        [Test]
        public void SaveAndLoadRoundTrip()
        {
            var party = new Party(3);
            party.Add(new PartyMember("a", "Alfa"));
            party.Add(new PartyMember("b", "Beta"));

            Party loaded = Party.FromSave(party.ToSave(), 3);

            Assert.AreEqual(2, loaded.Count);
            Assert.AreEqual("a", loaded.Members[0].monsterId);
            Assert.AreEqual("Beta", loaded.Members[1].name);
        }

        [Test]
        public void LoadDropsEntriesOverCapacityAndNullSaveGivesEmptyParty()
        {
            var save = new PartySave();
            save.members.Add(new PartyMember("a", "A"));
            save.members.Add(new PartyMember("b", "B"));
            save.members.Add(new PartyMember("c", "C"));

            Assert.AreEqual(2, Party.FromSave(save, 2).Count);
            Assert.AreEqual(0, Party.FromSave(null, 2).Count);
        }

        [Test]
        public void ClearEmptiesParty()
        {
            var party = new Party(2);
            party.Add(new PartyMember("a", "A"));
            party.Clear();
            Assert.AreEqual(0, party.Count);
        }
    }
}
