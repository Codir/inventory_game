using System;
using CodeBase.DI;
using CodeBase.Systems.ShopSystem;
using CodeBase.Systems.WalletSystem;
using UnityEngine;

namespace CodeBase.Systems.DaySystem
{
    public class DayController : MonoBehaviour, IDayController
    {
        private IShopController _shopController;
        private IWalletController _walletController;

        private void Awake()
        {
            ServiceLocator.Instance.RegisterService<IDayController>(this);
        }

        private void Start()
        {
            _walletController = ServiceLocator.Instance.GetService<IWalletController>();
            _shopController = ServiceLocator.Instance.GetService<IShopController>();

            OnDayChanged?.Invoke(CurrentDay);
        }

        public Action<int> OnDayChanged { get; set; }
        public int CurrentDay { get; private set; } = 1;

        public void NextDay()
        {
            CurrentDay++;
            _shopController?.RefreshPrices();
            OnDayChanged?.Invoke(CurrentDay);

            _walletController?.SpendMoney(1);

            Debug.Log($"Day {CurrentDay} started! Shop prices refreshed.");
        }
    }
}