using System.Collections.Generic;
using CodeBase.DI;
using CodeBase.Systems.ItemsSystem;
using UnityEngine;

namespace CodeBase.UI.Inventory
{
    public class InventoryWindowView : BaseWindowView
    {
        [SerializeField] private GridView<InventoryItemView, InventorySlot> _gridView;

        private IInventoryController _inventoryController;

        private void Start()
        {
            _inventoryController = ServiceLocator.Instance.GetService<IInventoryController>();

            UpdateList();
            _inventoryController.OnListChanged -= UpdateList;
            _inventoryController.OnListChanged += UpdateList;
        }

        private void OnDestroy()
        {
            _inventoryController.OnListChanged -= UpdateList;
        }

        private void UpdateList()
        {
            if (_inventoryController == null || _inventoryController.List == null) return;

            var shopItems = new List<InventorySlot>(_inventoryController.List);
            _gridView.Init(shopItems);
        }
    }
}