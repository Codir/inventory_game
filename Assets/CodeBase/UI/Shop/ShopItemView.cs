using CodeBase.DI;
using CodeBase.Systems.ShopSystem;
using CodeBase.Systems.WalletSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI.Shop
{
    public class ShopItemView : MonoBehaviour, IGridItemView
    {
        [SerializeField] public Image _itemIcon;
        [SerializeField] public TextMeshProUGUI _itemNameText;
        [SerializeField] public TextMeshProUGUI _priceText;
        [SerializeField] public TextMeshProUGUI _stockText;
        [SerializeField] public Button _buyButton;
        private IShopController _shopController;

        private ShopItem _shopItem;
        private IWalletController _walletController;

        private void Start()
        {
            _shopController = ServiceLocator.Instance.GetService<IShopController>();
            _walletController = ServiceLocator.Instance.GetService<IWalletController>();

            UpdateUI();
        }

        public void Initialize<T>(T data)
        {
            if (data is ShopItem shopItem) InitializeShopItem(shopItem);
        }

        public void UpdateUI()
        {
            _priceText.text = $"{_shopItem.item.CurrentPrice} coins";

            if (_shopItem.stock == -1)
                _stockText.text = "Stock: ∞";
            else
                _stockText.text = $"Stock: {_shopItem.stock}";

            var canBuy = _shopItem.isAvailable &&
                         _shopItem.stock > 0 &&
                         _walletController != null &&
                         _walletController.HasMoney(_shopItem.item.CurrentPrice);

            _buyButton.interactable = canBuy;

            var itemColor = canBuy ? Color.white : Color.gray;
            _itemIcon.color = itemColor;
        }

        private void InitializeShopItem(ShopItem item)
        {
            _shopItem = item;

            _itemIcon.sprite = _shopItem.item.icon;
            _itemNameText.text = _shopItem.item.itemName;
            _buyButton.onClick.AddListener(BuyItem);

            UpdateUI();
        }

        private void BuyItem()
        {
            if (!_shopController.BuyItem(_shopItem)) return;

            UpdateUI();
        }
    }
}