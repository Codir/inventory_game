using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CodeBase.Systems.ItemsSystem
{
    [CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
    public class Item : ScriptableObject
    {
        [Header("Basic Info")] public string itemName;

        [TextArea(3, 5)] public string description;

        public Sprite icon;
        public int basePrice;

        [Header("Properties")] public ItemType itemType;

        public bool isStackable;
        public int maxStackSize = 1;

        [Header("Price Variation")] public float minPrice;

        public float maxPrice;

        [NonSerialized] public int CurrentPrice;

        private void OnEnable()
        {
            CurrentPrice = basePrice;
        }

        public void RandomizePrice()
        {
            CurrentPrice = Mathf.RoundToInt(Random.Range(minPrice, maxPrice));
        }
    }
}