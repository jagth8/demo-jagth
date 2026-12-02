using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using StatuaNagrod;

namespace Gra.Tests
{
    public class GameTextTests
    {
        private TextLanguage saved;

        [SetUp]
        public void SetUp()
        {
            saved = GameText.Language;
            GameText.SetLanguage(TextLanguage.Polish, false);
        }

        [TearDown]
        public void TearDown()
        {
            GameText.SetLanguage(saved, false);
        }

        [Test]
        public void Polish_ReturnsTextUnchanged()
        {
            Assert.AreEqual("Kup", GameText.T("Kup"));
            Assert.AreEqual("Kupiono: Mikstura.", GameText.F("Kupiono: {0}.", "Mikstura"));
        }

        [Test]
        public void English_TranslatesTemplates()
        {
            GameText.SetLanguage(TextLanguage.English, false);
            Assert.AreEqual("Buy", GameText.T("Kup"));
            Assert.AreEqual("Bought: Potion.", GameText.F("Kupiono: {0}.", GameText.Item("Mikstura")));
        }

        [Test]
        public void Japanese_TranslatesTemplates()
        {
            GameText.SetLanguage(TextLanguage.Japanese, false);
            Assert.AreEqual("買う", GameText.T("Kup"));
            Assert.AreEqual("購入しました: ポーション。", GameText.F("Kupiono: {0}.", GameText.Item("Mikstura")));
        }

        [Test]
        public void FragmentName_UsesTheRankTemplate()
        {
            GameText.SetLanguage(TextLanguage.English, false);
            Assert.AreEqual("Monster fragment (rank 3)", GameText.Item(FragmentRanks.ItemName(3)));
        }

        [Test]
        public void UnknownText_StaysAsIs()
        {
            GameText.SetLanguage(TextLanguage.Japanese, false);
            Assert.AreEqual("Nazwa własna", GameText.T("Nazwa własna"));
        }

        [Test]
        public void SharedToolTexts_AreUsedAsFallback()
        {
            GameText.SetLanguage(TextLanguage.English, false);
            Assert.AreEqual("Back", GameText.T("Wróć"));
        }

        [Test]
        public void ChangingLanguage_RaisesEventOnlyOnChange()
        {
            int count = 0;
            System.Action handler = () => count++;
            GameText.Changed += handler;
            GameText.SetLanguage(TextLanguage.Polish, false);
            GameText.SetLanguage(TextLanguage.English, false);
            GameText.Changed -= handler;
            Assert.AreEqual(1, count);
        }

        [Test]
        public void SettingLanguage_AlsoSwitchesTheStatueWindow()
        {
            GameText.SetLanguage(TextLanguage.Japanese, false);
            Assert.AreEqual(TextLanguage.Japanese, RuntimeTexts.Current);
        }

        [Test]
        public void EveryTemplateKeepsItsPlaceholders()
        {
            var bad = new List<string>();
            foreach (KeyValuePair<string, string[]> pair in GameTextTable.Entries)
            {
                string expected = Placeholders(pair.Key);
                foreach (string value in pair.Value)
                {
                    if (string.IsNullOrEmpty(value) || Placeholders(value) != expected)
                        bad.Add(pair.Key + " → " + value);
                }
            }
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        private static string Placeholders(string text)
        {
            var found = new SortedSet<string>();
            foreach (Match m in Regex.Matches(text, @"\{\d+\}"))
                found.Add(m.Value);
            return string.Join(",", found);
        }
    }
}
