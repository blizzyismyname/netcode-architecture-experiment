namespace Infrastructure.GameServices
{
    public interface IUiWindow
    {
        bool RequiresCursor { get; }
        string Id { get; }
        public bool Active { get; }

        void Show();
        void Toggle();
        void Hide();
        void HandleOnEscapePressed();
    }
}