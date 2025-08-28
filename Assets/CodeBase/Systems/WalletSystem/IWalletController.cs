using System;
using CodeBase.DI;

namespace CodeBase.Systems.WalletSystem
{
    public interface IWalletController : IService
    {
        int Money { get; }
        Action<int> OnMoneyChanged { get; set; }
        bool HasMoney(int amount);
        bool SpendMoney(int amount);
        void AddMoney(int amount);
    }
}