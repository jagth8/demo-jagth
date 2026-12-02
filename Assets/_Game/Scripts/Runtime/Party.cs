using System;
using System.Collections.Generic;

namespace Gra
{
    [Serializable]
    public class PartyMember
    {
        public string monsterId;
        public string name;

        public PartyMember()
        {
        }

        public PartyMember(string monsterId, string name)
        {
            this.monsterId = monsterId ?? string.Empty;
            this.name = name ?? string.Empty;
        }
    }

    // Zapis drużyny (JsonUtility).
    [Serializable]
    public class PartySave
    {
        public List<PartyMember> members = new List<PartyMember>();
    }

    // Drużyna złapanych potworów z limitem miejsc. Czysty C#.
    public sealed class Party
    {
        private readonly List<PartyMember> members = new List<PartyMember>();

        public Party(int capacity)
        {
            Capacity = Math.Max(1, capacity);
        }

        public int Capacity { get; }
        public int Count { get { return members.Count; } }
        public bool IsFull { get { return members.Count >= Capacity; } }
        public IReadOnlyList<PartyMember> Members { get { return members; } }

        // Fałsz, gdy drużyna jest pełna albo członek jest pusty.
        public bool Add(PartyMember member)
        {
            if (member == null || string.IsNullOrEmpty(member.monsterId) || IsFull)
                return false;

            members.Add(new PartyMember(member.monsterId, member.name));
            return true;
        }

        public void Clear()
        {
            members.Clear();
        }

        public PartySave ToSave()
        {
            var save = new PartySave();
            foreach (PartyMember member in members)
                save.members.Add(new PartyMember(member.monsterId, member.name));
            return save;
        }

        // Wczytuje zapis; wpisy ponad limit i puste są pomijane.
        public static Party FromSave(PartySave save, int capacity)
        {
            var party = new Party(capacity);
            if (save != null && save.members != null)
            {
                foreach (PartyMember member in save.members)
                    party.Add(member);
            }
            return party;
        }
    }
}
