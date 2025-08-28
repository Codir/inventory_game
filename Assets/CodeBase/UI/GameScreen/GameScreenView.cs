using CodeBase.DI;
using CodeBase.Systems.DaySystem;
using CodeBase.UI.Inventory;
using CodeBase.UI.Shop;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI.GameScreen
{
    public class GameScreenView : MonoBehaviour
    {
        [SerializeField] private Button _nextDayButton;
        [SerializeField] private Button _openShopButton;
        [SerializeField] private Button _openInventoryButton;
        private IDayController _dayController;

        private IUIController _uiController;

        private void Start()
        {
            _uiController = ServiceLocator.Instance.GetService<IUIController>();
            _dayController = ServiceLocator.Instance.GetService<IDayController>();
        }

        private void OnEnable()
        {
            _nextDayButton.onClick.AddListener(NextDayButtonClicked);
            _openShopButton.onClick.AddListener(OpenShopButtonClicked);
            _openInventoryButton.onClick.AddListener(OpenInventoryButtonClicked);
        }

        private void OnDisable()
        {
            _nextDayButton.onClick.RemoveListener(NextDayButtonClicked);
            _openShopButton.onClick.RemoveListener(OpenShopButtonClicked);
            _openInventoryButton.onClick.RemoveListener(OpenInventoryButtonClicked);
        }

        private void NextDayButtonClicked()
        {
            _dayController.NextDay();
        }

        private void OpenShopButtonClicked()
        {
            _uiController.Show<ShopWindowView>();
        }

        private void OpenInventoryButtonClicked()
        {
            _uiController.Show<InventoryWindowView>();
        }
    }
}