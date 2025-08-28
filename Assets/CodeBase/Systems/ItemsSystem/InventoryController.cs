using System;
using System.Linq;
using CodeBase.DI;
using CodeBase.Systems.ShopSystem;
using CodeBase.Systems.WalletSystem;
using UnityEngine;

namespace CodeBase.Systems.ItemsSystem
{
    public class InventoryController : MonoBehaviour, IInventoryController
    {
        [Header("Inventory Settings")] public int inventorySize = 20;
        private IShopController _shopController;

        private IWalletController _walletController;

        private void Awake()
        {
            ServiceLocator.Instance.RegisterService<IInventoryController>(this);
        }

        private void Start()
        {
            InitializeInventory();

            _walletController = ServiceLocator.Instance.GetService<IWalletController>();
            _shopController = ServiceLocator.Instance.GetService<IShopController>();
        }

        public InventorySlot[] List { get; private set; }
        public Action OnListChanged { get; set; }

        public bool AddItem(Item item, int quantity = 1)
        {
            var remainingQuantity = quantity;

            if (item.isStackable)
            {
                foreach (var t in List)
                {
                    if (t.item != item || t.quantity >= item.maxStackSize) continue;
                    remainingQuantity = t.AddItem(item, remainingQuantity);
                    if (remainingQuantity <= 0) break;
                }
            }

            for (var i = 0; i < List.Length && remainingQuantity > 0; i++)
            {
                if (List[i].IsEmpty)
                {
                    remainingQuantity = List[i].AddItem(item, remainingQuantity);
                }
            }

            OnListChanged?.Invoke();
            return remainingQuantity == 0;
        }

        public void RemoveItem(int slotIndex, int quantity = 1)
        {
            if (slotIndex < 0 || slotIndex >= List.Length) return;

            List[slotIndex].RemoveItem(quantity);
            OnListChanged?.Invoke();
        }

        public bool HasEmptySlot()
        {
            return List.Any(t => t.IsEmpty);
        }

        public void SellItem(InventorySlot inventorySlot)
        {
            if (inventorySlot == null || inventorySlot.IsEmpty) return;

            var sellPrice = _shopController.GetItemPrice(inventorySlot.item);

            _walletController?.AddMoney(sellPrice);
            inventorySlot.RemoveItem();

            OnListChanged?.Invoke();
        }

        private void InitializeInventory()
        {
            List = new InventorySlot[inventorySize];
            for (var i = 0; i < inventorySize; i++) List[i] = new InventorySlot();
        }
    }
}