using System;
using System.Collections.Generic;

namespace Gra
{
    [Serializable]
    public class ItemStack
    {
        public string itemId;
        public string itemName;
        public int amount;

        public ItemStack()
        {
        }

        public ItemStack(string itemId, string itemName, int amount)
        {
            this.itemId = itemId ?? string.Empty;
            this.itemName = itemName ?? string.Empty;
            this.amount = amount;
        }
    }

    // Zapis ekwipunku (JsonUtility).
    [Serializable]
    public class InventorySave
    {
        public List<ItemStack> items = new List<ItemStack>();
    }

    // Materiały zdobyte w grze, po ID przedmiotu. Czysty C#.
    public sealed class Inventory
    {
        private readonly List<ItemStack> stacks = new List<ItemStack>();

        public IReadOnlyList<ItemStack> Stacks { get { return stacks; } }

        public int Count(string itemId)
        {
            ItemStack stack = Find(itemId);
            return stack == null ? 0 : stack.amount;
        }

        // Dodaje ilość większą od zera. Puste ID i ilość <= 0 są ignorowane. Zwraca prawdę, gdy coś dodano.
        public bool Add(string itemId, string itemName, int amount)
        {
            if (string.IsNullOrEmpty(itemId) || amount <= 0)
                return false;

            ItemStack stack = Find(itemId);
            if (stack == null)
                stacks.Add(new ItemStack(itemId, itemName, amount));
            else
                stack.amount = (int)Math.Min((long)stack.amount + amount, int.MaxValue);
            return true;
        }

        // Usuwa cały stos o danym ID i zwraca, ile sztuk było (0, gdy nie było nic).
        public int RemoveAll(string itemId)
        {
            ItemStack stack = Find(itemId);
            if (stack == null)
                return 0;

            stacks.Remove(stack);
            return stack.amount;
        }

        // Zabiera dokładnie amount sztuk. Gdy jest ich za mało albo amount <= 0, nic nie zmienia i zwraca false.
        public bool TryRemove(string itemId, int amount)
        {
            ItemStack stack = Find(itemId);
            if (stack == null || amount <= 0 || stack.amount < amount)
                return false;

            stack.amount -= amount;
            if (stack.amount == 0)
                stacks.Remove(stack);
            return true;
        }

        public void Clear()
        {
            stacks.Clear();
        }

        public InventorySave ToSave()
        {
            var save = new InventorySave();
            foreach (ItemStack stack in stacks)
                save.items.Add(new ItemStack(stack.itemId, stack.itemName, stack.amount));
            return save;
        }

        public static Inventory FromSave(InventorySave save)
        {
            var inventory = new Inventory();
            if (save != null && save.items != null)
            {
                foreach (ItemStack stack in save.items)
                {
                    if (stack != null)
                        inventory.Add(stack.itemId, stack.itemName, stack.amount);
                }
            }
            return inventory;
        }

        private ItemStack Find(string itemId)
        {
            foreach (ItemStack stack in stacks)
            {
                if (stack.itemId == itemId)
                    return stack;
            }
            return null;
        }
    }
}
