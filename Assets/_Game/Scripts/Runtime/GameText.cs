using System;
using System.Text.RegularExpressions;
using StatuaNagrod;
using UnityEngine;

namespace Gra
{
    // Język napisów dema: polski, angielski, japoński. Wybór zapisuje się w PlayerPrefs ("gra_jezyk"),
    // F8 przełącza kolejny język. Ustawia też język okna Statuy Nagród (RuntimeTexts.Current), więc oba działają razem.
    // Kluczem tłumaczenia jest polski tekst z kodu; szablony mają {0}, {1}.
    public static class GameText
    {
        private const string PrefKey = "gra_jezyk";
        private static readonly Regex FragmentName = new Regex(@"^Fragment potwora \(ranga (\d+)\)$", RegexOptions.Compiled);

        private static bool loaded;
        private static TextLanguage current = TextLanguage.Polish;

        public static event Action Changed;

        public static TextLanguage Language
        {
            get { Init(); return current; }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Init()
        {
            if (loaded)
                return;
            loaded = true;
            current = RuntimeTexts.FromCode(PlayerPrefs.GetString(PrefKey, "pl"));
            RuntimeTexts.Current = current;
        }

        // save=false: bez zapisu w PlayerPrefs (testy).
        public static void SetLanguage(TextLanguage language, bool save = true)
        {
            loaded = true;
            bool changed = current != language;
            current = language;
            RuntimeTexts.Current = language;
            if (save)
            {
                PlayerPrefs.SetString(PrefKey, RuntimeTexts.Code(language));
                PlayerPrefs.Save();
            }
            if (changed && Changed != null)
                Changed();
        }

        public static void Cycle()
        {
            Init();
            switch (current)
            {
                case TextLanguage.Polish: SetLanguage(TextLanguage.English); break;
                case TextLanguage.English: SetLanguage(TextLanguage.Japanese); break;
                default: SetLanguage(TextLanguage.Polish); break;
            }
        }

        public static string LanguageName
        {
            get
            {
                switch (Language)
                {
                    case TextLanguage.English: return "English";
                    case TextLanguage.Japanese: return "日本語";
                    default: return "Polski";
                }
            }
        }

        public static string T(string polish)
        {
            if (string.IsNullOrEmpty(polish))
                return polish;
            Init();
            if (current == TextLanguage.Polish)
                return polish;

            string[] row;
            if (GameTextTable.Entries.TryGetValue(polish, out row))
            {
                string value = row[current == TextLanguage.English ? 0 : 1];
                if (!string.IsNullOrEmpty(value))
                    return value;
            }

            string shared = RuntimeTexts.Translate(polish);
            return string.IsNullOrEmpty(shared) ? polish : shared;
        }

        public static string F(string polishFormat, params object[] args)
        {
            string format = T(polishFormat);
            try
            {
                return string.Format(format, args);
            }
            catch (FormatException)
            {
                return string.Format(polishFormat, args);
            }
        }

        // Nazwa przedmiotu zapisana w ekwipunku (polska): zwykłe nazwy z tabeli, a „Fragment potwora (ranga N)” ze szablonu.
        public static string Item(string storedName)
        {
            if (string.IsNullOrEmpty(storedName))
                return storedName;
            Match match = FragmentName.Match(storedName);
            if (match.Success)
                return F("Fragment potwora (ranga {0})", int.Parse(match.Groups[1].Value));
            return T(storedName);
        }
    }
}
