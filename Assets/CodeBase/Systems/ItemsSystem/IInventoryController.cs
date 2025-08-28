using System;
using CodeBase.DI;

namespace CodeBase.Systems.ItemsSystem
{
    public interface IInventoryController : IService
    {
        Action OnListChanged { get; set; }
        InventorySlot[] List { get; }
        bool AddItem(Item item, int quantity = 1);
        void RemoveItem(int slotIndex, int quantity = 1);
        bool HasEmptySlot();
        void SellItem(InventorySlot inventorySlot);
    }
}