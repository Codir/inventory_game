using System;
using CodeBase.DI;
using CodeBase.Systems.ItemsSystem;

namespace CodeBase.Systems.ShopSystem
{
    public interface IShopController : IService
    {
        Action OnListChanged { get; set; }
        ShopItem[] List { get; }
        bool BuyItem(ShopItem shopItem);
        void RefreshPrices();
        int GetItemPrice(Item item);
    }
}