using System;
using System.Collections.Generic;

namespace Gra
{
    public enum Pocket
    {
        Common = 0,
        Healing = 1,
        Catching = 2,
        Key = 3,
        Farming = 4,
        Crafting = 5
    }

    [Serializable]
    public class PocketEntry
    {
        public string itemId;
        public int pocket;
    }

    [Serializable]
    public class PocketSave
    {
        public List<PocketEntry> entries = new List<PocketEntry>();
    }

    // Do której kieszeni plecaka należy dany przedmiot. Przedmiot bez przypisania leży w kieszeni domyślnej (zwykle „Common items”).
    public class PocketAssignments
    {
        public const int Count = 6;

        private static readonly string[] Names =
        {
            "Common items", "Healing items", "Catching items", "Key items", "Farming items", "Crafting materials"
        };

        private readonly Dictionary<string, Pocket> map = new Dictionary<string, Pocket>();

        public static string NameOf(Pocket pocket)
        {
            int index = (int)pocket;
            return index >= 0 && index < Names.Length ? Names[index] : Names[0];
        }

        // Domyślna kieszeń przedmiotów ze sklepu; reszta leży w „Common items”.
        public static Pocket DefaultFor(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
                return Pocket.Common;
            if (itemId.StartsWith("mikstura", StringComparison.Ordinal))
                return Pocket.Healing;
            if (itemId.StartsWith("kula", StringComparison.Ordinal))
                return Pocket.Catching;
            return Pocket.Common;
        }

        public Pocket Get(string itemId)
        {
            Pocket pocket;
            if (!string.IsNullOrEmpty(itemId) && map.TryGetValue(itemId, out pocket))
                return pocket;
            return DefaultFor(itemId);
        }

        // Zwraca false, gdy nic się nie zmieniło (zły identyfikator albo ta sama kieszeń).
        public bool Set(string itemId, Pocket pocket)
        {
            if (string.IsNullOrEmpty(itemId) || !IsValid(pocket) || Get(itemId) == pocket)
                return false;

            map[itemId] = pocket;
            return true;
        }

        public PocketSave ToSave()
        {
            var save = new PocketSave();
            foreach (KeyValuePair<string, Pocket> pair in map)
                save.entries.Add(new PocketEntry { itemId = pair.Key, pocket = (int)pair.Value });
            return save;
        }

        public static PocketAssignments FromSave(PocketSave save)
        {
            var result = new PocketAssignments();
            if (save == null || save.entries == null)
                return result;

            foreach (PocketEntry entry in save.entries)
            {
                if (entry != null && !string.IsNullOrEmpty(entry.itemId) && IsValid((Pocket)entry.pocket))
                    result.Set(entry.itemId, (Pocket)entry.pocket);
            }
            return result;
        }

        private static bool IsValid(Pocket pocket)
        {
            int index = (int)pocket;
            return index >= 0 && index < Count;
        }
    }
}
