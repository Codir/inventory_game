using System;
using System.Linq;
using CodeBase.DI;
using CodeBase.Systems.DaySystem;
using CodeBase.Systems.ItemsSystem;
using CodeBase.Systems.WalletSystem;
using UnityEngine;

namespace CodeBase.Systems.ShopSystem
{
    public class ShopController : MonoBehaviour, IShopController
    {
        [SerializeField] private ShopItemsConfig _config;
        private IDayController _dayController;
        private IInventoryController _inventoryController;

        private IWalletController _walletController;

        private void Awake()
        {
            CopyShopItemsFromConfig();

            ServiceLocator.Instance.RegisterService<IShopController>(this);
        }

        private void Start()
        {
            _inventoryController = ServiceLocator.Instance.GetService<IInventoryController>();
            _walletController = ServiceLocator.Instance.GetService<IWalletController>();
            _dayController = ServiceLocator.Instance.GetService<IDayController>();

            _dayController.OnDayChanged -= OnDayChanged;
            _dayController.OnDayChanged += OnDayChanged;
        }

        private void OnDestroy()
        {
            if (_dayController != null)
                _dayController.OnDayChanged -= OnDayChanged;
        }

        public Action OnListChanged { get; set; }

        public ShopItem[] List { get; private set; }

        public bool BuyItem(ShopItem shopItem)
        {
            if (!shopItem.isAvailable || shopItem.stock == 0) return false;

            if (!_walletController.HasMoney(shopItem.item.CurrentPrice))
            {
                Debug.Log("Not enough money!");
                return false;
            }

            if (!CanAddToInventory(shopItem.item))
            {
                Debug.Log("Inventory is full!");
                return false;
            }

            if (_walletController.SpendMoney(shopItem.item.CurrentPrice))
            {
                _inventoryController.AddItem(shopItem.item);

                if (shopItem.stock > 0) shopItem.stock--;

                Debug.Log($"Bought {shopItem.item.itemName} for {shopItem.item.CurrentPrice} coins!");
                return true;
            }

            return false;
        }

        public void RefreshPrices()
        {
            foreach (var shopItem in List)
                if (shopItem.item != null)
                    shopItem.item.RandomizePrice();
        }

        public int GetItemPrice(Item item)
        {
            var shopItem = List.FirstOrDefault(x => x.item.itemName == item.itemName);
            return shopItem != null ? shopItem.item.CurrentPrice : 0;
        }

        private void OnDayChanged(int value)
        {
            CopyShopItemsFromConfig();
            OnListChanged?.Invoke();
        }

        private bool CanAddToInventory(Item item)
        {
            if (item.isStackable)
                foreach (var slot in _inventoryController.List)
                    if (slot.item == item && slot.quantity < item.maxStackSize)
                        return true;

            return _inventoryController.HasEmptySlot();
        }

        private void CopyShopItemsFromConfig()
        {
            List = new ShopItem[_config.ShopItems.Length];
            for (var i = 0; i < _config.ShopItems.Length; i++)
            {
                var shopItem = _config.ShopItems[i];
                List[i] = new ShopItem
                {
                    item = shopItem.item,
                    stock = shopItem.stock,
                    isAvailable = shopItem.isAvailable
                };
            }

            RefreshPrices();
        }
    }
}