using Infrastructure.Ui;

namespace Infrastructure.Events
{
    public readonly struct RequestHideUiEvent
    {
        public readonly UiWindow UiWindow;

        public RequestHideUiEvent(UiWindow uiWindow)
        {
            UiWindow = uiWindow;
        }
    }
}