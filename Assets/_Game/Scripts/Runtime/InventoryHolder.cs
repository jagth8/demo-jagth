using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gra
{
    // Ekwipunek gracza w scenie: wczytuje i zapisuje materiały, przyjmuje łup. F10 czyści ekwipunek (do testów).
    public class InventoryHolder : MonoBehaviour
    {
        public static InventoryHolder Current { get; private set; }

        [SerializeField] private bool saveToFile = true;

        private readonly System.Random random = new System.Random();

        public Inventory Inventory { get; private set; }
        public string LastMessage { get; private set; } = string.Empty;
        public float LastMessageTime { get; private set; } = -100f;

        private string FilePath
        {
            get { return Path.Combine(Application.persistentDataPath, "gra_ekwipunek.json"); }
        }

        private void Awake()
        {
            Current = this;
            Inventory = Load();
        }

        private void OnDestroy()
        {
            if (Current == this)
                Current = null;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard[Key.F10].wasPressedThisFrame)
            {
                Inventory.Clear();
                Save();
                Say(GameText.T("Ekwipunek wyczyszczony."));
            }
        }

        // Losuje łup z tabeli i dodaje go do ekwipunku.
        public void GiveLoot(IReadOnlyList<DropEntry> drops)
        {
            GiveItems(DropRoller.Roll(drops, max => random.Next(max)));
        }

        // Łup potwora: zawsze fragmenty z puli jego rangi, plus dodatkowe wpisy z tabeli (może być null).
        // Gdy podano materiał statuy i w scenie jest PlayerStateHolder, losuje min–max sztuk i dodaje je do kieszeni materiałów statuy.
        public void GiveMonsterLoot(int monsterRank, IReadOnlyList<DropEntry> extraDrops,
            StatuaNagrod.MaterialDefinition statueMaterial = null, int statueMin = 1, int statueMax = 1)
        {
            int bonusChance = OgnikHolder.Current != null ? OgnikHolder.Current.Progress.BonusFragmentChancePercent : FragmentRanks.BonusChancePercent;
            List<ItemStack> loot = FragmentRanks.RollLoot(monsterRank, max => random.Next(max), bonusChance);
            loot.AddRange(DropRoller.Roll(extraDrops, max => random.Next(max)));

            string statuePart = null;
            StatuaNagrod.Gameplay.PlayerStateHolder statueHolder = StatuaNagrod.Gameplay.PlayerStateHolder.Current;
            if (statueMaterial != null && statueHolder != null && !string.IsNullOrEmpty(statueMaterial.Id))
            {
                int min = Mathf.Max(1, statueMin);
                int max = Mathf.Max(min, statueMax);
                int amount = min + random.Next(max - min + 1);
                statueHolder.AddMaterial(statueMaterial.Id, amount);
                statuePart = GameText.F("{0} x{1} (do statuy)", GameText.Item(statueMaterial.DisplayName), amount);
            }

            GiveItems(loot, statuePart);
        }

        private void GiveItems(List<ItemStack> loot, string extraPart = null)
        {
            if (loot.Count == 0 && extraPart == null)
            {
                Say(GameText.T("Tym razem nic nie wypadło."));
                return;
            }

            var parts = new List<string>();
            foreach (ItemStack stack in loot)
            {
                if (Inventory.Add(stack.itemId, stack.itemName, stack.amount))
                    parts.Add(GameText.Item(stack.itemName) + " x" + stack.amount);
            }

            if (extraPart != null)
                parts.Add(extraPart);

            if (parts.Count == 0)
                return;

            Save();
            Say(GameText.F("Zdobyto: {0}", string.Join(", ", parts)));
        }

        public void SaveNow()
        {
            Save();
        }

        // Zabiera materiały (np. na sadzonkę). Zwraca false, gdy ich brakuje.
        public bool TrySpend(string itemId, int amount)
        {
            if (!Inventory.TryRemove(itemId, amount))
                return false;
            Save();
            return true;
        }

        public void GiveStarterItem(string itemId, string itemName, int amount)
        {
            if (Inventory.Add(itemId, itemName, amount))
            {
                Save();
                Say(GameText.F("Na start: {0} x{1}", GameText.Item(itemName), amount));
            }
        }

        public void Notify(string message)
        {
            Say(message);
        }

        private void Say(string message)
        {
            LastMessage = message;
            LastMessageTime = Time.time;
        }

        private Inventory Load()
        {
            if (saveToFile)
            {
                try
                {
                    if (File.Exists(FilePath))
                        return Inventory.FromSave(JsonUtility.FromJson<InventorySave>(File.ReadAllText(FilePath)));
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("Gra: nie udało się wczytać ekwipunku: " + exception.Message);
                }
            }
            return new Inventory();
        }

        private void Save()
        {
            if (!saveToFile)
                return;

            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(Inventory.ToSave()));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Gra: nie udało się zapisać ekwipunku: " + exception.Message);
            }
        }
    }
}
