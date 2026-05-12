using Infrastructure.Ui;

namespace Infrastructure.Events
{
    public readonly struct RequestToggleUiEvent
    {
        public readonly UiWindow UiWindow;

        public RequestToggleUiEvent(UiWindow uiWindow)
        {
            UiWindow = uiWindow;
        }
    }
}