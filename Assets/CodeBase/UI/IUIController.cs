using CodeBase.DI;

namespace CodeBase.UI
{
    public interface IUIController : IService
    {
        void Show<T>() where T : BaseWindowView;
    }
}