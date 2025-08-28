using CodeBase.DI;
using CodeBase.Systems.WalletSystem;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.GameScreen
{
    public class WalletView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _walletText;

        private IWalletController _walletController;
        private string _walletTextFormat;

        private void Start()
        {
            _walletController = ServiceLocator.Instance.GetService<IWalletController>();
            _walletController.OnMoneyChanged -= UpdateWalletText;
            _walletController.OnMoneyChanged += UpdateWalletText;

            _walletTextFormat = _walletText.text;
            UpdateWalletText(_walletController.Money);
        }

        private void OnDestroy()
        {
            _walletController.OnMoneyChanged -= UpdateWalletText;
        }

        private void UpdateWalletText(int value)
        {
            _walletText.text = string.Format(_walletTextFormat, value);
        }
    }
}