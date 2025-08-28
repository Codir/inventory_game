using System.Collections.Generic;
using CodeBase.DI;
using CodeBase.Systems.ShopSystem;
using CodeBase.Systems.WalletSystem;
using UnityEngine;

namespace CodeBase.UI.Shop
{
    public class ShopWindowView : BaseWindowView
    {
        [SerializeField] private GridView<ShopItemView, ShopItem> _gridView;

        private IShopController _shopController;
        private IWalletController _walletController;

        private void Start()
        {
            _shopController = ServiceLocator.Instance.GetService<IShopController>();
            _walletController = ServiceLocator.Instance.GetService<IWalletController>();

            UpdateList();
            _shopController.OnListChanged -= UpdateList;
            _shopController.OnListChanged += UpdateList;

            _walletController.OnMoneyChanged -= OnMoneyChanged;
            _walletController.OnMoneyChanged += OnMoneyChanged;
        }

        private void OnDestroy()
        {
            if (_shopController != null)
                _shopController.OnListChanged -= UpdateList;
            if (_walletController != null)
                _walletController.OnMoneyChanged -= OnMoneyChanged;
        }

        private void OnMoneyChanged(int value)
        {
            _gridView.UpdateList();
        }

        private void UpdateList()
        {
            if (_shopController == null || _shopController.List == null) return;

            var shopItems = new List<ShopItem>(_shopController.List);
            _gridView.Init(shopItems);
        }
    }
}