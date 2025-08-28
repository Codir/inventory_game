using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.UI
{
    public class GridView<TItem, TData> : MonoBehaviour
        where TItem : MonoBehaviour, IGridItemView
    {
        [SerializeField] private TItem _itemPrefab;
        [SerializeField] private Transform _container;

        private readonly List<TItem> _items = new();

        public void Init(List<TData> dataItems)
        {
            ClearItems();

            foreach (var data in dataItems)
            {
                var item = Instantiate(_itemPrefab, _container);
                item.Initialize(data);
                _items.Add(item);
            }
        }

        public void UpdateList()
        {
            foreach (var item in _items) item.UpdateUI();
        }

        private void ClearItems()
        {
            foreach (var item in _items)
            {
                if (item != null)
                {
                    Destroy(item.gameObject);
                }
            }

            _items.Clear();
        }
    }
}