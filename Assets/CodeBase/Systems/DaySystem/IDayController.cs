using System;
using CodeBase.DI;

namespace CodeBase.Systems.DaySystem
{
    public interface IDayController : IService
    {
        int CurrentDay { get; }
        Action<int> OnDayChanged { get; set; }
        void NextDay();
    }
}