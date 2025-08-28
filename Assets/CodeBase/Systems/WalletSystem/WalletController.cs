using System;
using CodeBase.DI;
using UnityEngine;

namespace CodeBase.Systems.WalletSystem
{
    public class WalletController : MonoBehaviour, IWalletController
    {
        [SerializeField] private int _startingMoney = 1000;

        private void Awake()
        {
            ServiceLocator.Instance.RegisterService<IWalletController>(this);
        }

        private void Start()
        {
            Money = _startingMoney;
            OnMoneyChanged?.Invoke(Money);
        }

        public Action<int> OnMoneyChanged { get; set; }

        public int Money { get; private set; }

        public bool HasMoney(int amount)
        {
            return Money >= amount;
        }

        public bool SpendMoney(int amount)
        {
            if (HasMoney(amount))
            {
                Money -= amount;
                OnMoneyChanged?.Invoke(Money);
                return true;
            }

            return false;
        }

        public void AddMoney(int amount)
        {
            Money += amount;
            OnMoneyChanged?.Invoke(Money);
        }
    }
}