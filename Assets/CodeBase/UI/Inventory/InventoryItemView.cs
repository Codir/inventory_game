using CodeBase.DI;
using CodeBase.Systems.ItemsSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI.Inventory
{
    public class InventoryItemView : MonoBehaviour, IGridItemView
    {
        [SerializeField] public Image _itemIcon;
        [SerializeField] public TextMeshProUGUI _quantityText;
        [SerializeField] public TextMeshProUGUI _nameText;
        [SerializeField] public Button _slotButton;
        private InventorySlot _currentSlot;

        private IInventoryController _inventoryController;

        private void Start()
        {
            _inventoryController = ServiceLocator.Instance.GetService<IInventoryController>();
        }

        private void OnEnable()
        {
            _slotButton.onClick.AddListener(OnSlotButtonClicked);
        }

        private void OnDisable()
        {
            _slotButton.onClick.RemoveListener(OnSlotButtonClicked);
        }

        public void Initialize<T>(T data)
        {
            if (data is InventorySlot slot) UpdateSlot(slot);
        }

        public void UpdateUI()
        {
            if (_currentSlot.IsEmpty)
            {
                _itemIcon.sprite = null;
                _itemIcon.color = Color.clear;
                _quantityText.text = string.Empty;
                _nameText.text = string.Empty;
            }
            else
            {
                _nameText.text = _currentSlot.item.itemName;
                _itemIcon.sprite = _currentSlot.item.icon;
                _itemIcon.color = Color.white;

                if (_currentSlot.item.isStackable && _currentSlot.quantity > 1)
                    _quantityText.text = _currentSlot.quantity.ToString();
                else
                    _quantityText.text = string.Empty;
            }
        }

        private void UpdateSlot(InventorySlot slot)
        {
            _currentSlot = slot;

            UpdateUI();
        }

        private void OnSlotButtonClicked()
        {
            _inventoryController.SellItem(_currentSlot);
        }
    }
}