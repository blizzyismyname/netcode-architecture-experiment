namespace Infrastructure.Ui
{
    public interface IUiWindow
    {
        bool RequiresCursor { get; }
        string Id { get; }
        public bool Active { get; }

        void Show();
        void Toggle();
        void Hide();
    }
}