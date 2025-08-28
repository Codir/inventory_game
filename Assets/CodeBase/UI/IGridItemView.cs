namespace CodeBase.UI
{
    public interface IGridItemView
    {
        void Initialize<T>(T data);
        void UpdateUI();
    }
}