using Infrastructure.Ui;

namespace Infrastructure.Events
{
    public readonly struct RequestShowUiEvent
    {
        public readonly UiWindow UiWindow;

        public RequestShowUiEvent(UiWindow uiWindow)
        {
            UiWindow = uiWindow;
        }
    }
}