using NUnit.Framework;

namespace Gra.Tests
{
    public class MonsterHealthTests
    {
        [Test]
        public void StartsAtFullHp()
        {
            var health = new MonsterHealth(30);
            Assert.AreEqual(30, health.Hp);
            Assert.AreEqual(1f, health.Fraction, 0.0001f);
            Assert.IsFalse(health.IsDefeated);
        }

        [Test]
        public void TakeDamageReducesHpAndReportsDefeatOnlyOnce()
        {
            var health = new MonsterHealth(20);
            Assert.IsFalse(health.TakeDamage(10));
            Assert.AreEqual(10, health.Hp);
            Assert.IsTrue(health.TakeDamage(25));
            Assert.AreEqual(0, health.Hp);
            Assert.IsTrue(health.IsDefeated);
            Assert.IsFalse(health.TakeDamage(5));
        }

        [Test]
        public void NonPositiveDamageIsIgnored()
        {
            var health = new MonsterHealth(20);
            Assert.IsFalse(health.TakeDamage(0));
            Assert.IsFalse(health.TakeDamage(-5));
            Assert.AreEqual(20, health.Hp);
        }

        [Test]
        public void RestoreBringsBackFullHp()
        {
            var health = new MonsterHealth(20);
            health.TakeDamage(20);
            health.Restore();
            Assert.AreEqual(20, health.Hp);
        }

        [Test]
        public void MaxHpBelowOneBecomesOne()
        {
            Assert.AreEqual(1, new MonsterHealth(0).MaxHp);
        }
    }
}
