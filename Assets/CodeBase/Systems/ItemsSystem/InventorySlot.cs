using System;
using UnityEngine;

namespace CodeBase.Systems.ItemsSystem
{
    [Serializable]
    public class InventorySlot
    {
        public Item item;
        public int quantity;

        public bool IsEmpty => item == null || quantity <= 0;

        public bool CanAddItem(Item newItem)
        {
            if (IsEmpty) return true;
            return item == newItem && item.isStackable && quantity < item.maxStackSize;
        }

        public int AddItem(Item newItem, int amount = 1)
        {
            if (IsEmpty)
            {
                item = newItem;
                quantity = Mathf.Min(amount, newItem.maxStackSize);
                return amount - quantity;
            }

            if (item == newItem && item.isStackable)
            {
                var canAdd = item.maxStackSize - quantity;
                var actualAdd = Mathf.Min(canAdd, amount);
                quantity += actualAdd;
                return amount - actualAdd;
            }

            return amount;
        }

        public void RemoveItem(int amount = 1)
        {
            quantity -= amount;
            if (quantity <= 0)
            {
                item = null;
                quantity = 0;
            }
        }

        public void Clear()
        {
            item = null;
            quantity = 0;
        }
    }
}