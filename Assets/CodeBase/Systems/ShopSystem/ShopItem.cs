using System;
using CodeBase.Systems.ItemsSystem;

namespace CodeBase.Systems.ShopSystem
{
    [Serializable]
    public class ShopItem
    {
        public Item item;
        public int stock = -1;
        public bool isAvailable = true;
    }
}