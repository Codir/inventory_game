using UnityEngine;

namespace CodeBase.Systems.ShopSystem
{
    [CreateAssetMenu(fileName = "ShopItemsConfig", menuName = "Game/Shop/Shop Items Config")]
    public class ShopItemsConfig : ScriptableObject
    {
        [SerializeField] private ShopItem[] _shopItems;

        public ShopItem[] ShopItems => _shopItems;
    }
}