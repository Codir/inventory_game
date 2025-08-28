using System.Collections.Generic;
using System.Linq;
using CodeBase.DI;
using UnityEngine;

namespace CodeBase.UI
{
    public class UIController : MonoBehaviour, IUIController
    {
        [SerializeField] private List<BaseWindowView> _views;

        private void Awake()
        {
            ServiceLocator.Instance.RegisterService<IUIController>(this);
        }

        public void Show<T>() where T : BaseWindowView
        {
            var view = GetView<T>();
            view.Show();
        }

        private BaseWindowView GetView<T>() where T : BaseWindowView
        {
            return _views.OfType<T>().FirstOrDefault();
        }
    }
}