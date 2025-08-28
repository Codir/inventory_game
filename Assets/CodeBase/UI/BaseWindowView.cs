using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI
{
    public abstract class BaseWindowView : MonoBehaviour
    {
        [SerializeField] private Button _closeButton;

        private void Start()
        {
            Hide();
        }

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(Hide);
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveListener(Hide);
        }

        public virtual void Show()
        {
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}