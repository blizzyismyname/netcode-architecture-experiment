using Infrastructure.GameServices;

namespace Infrastructure.Events
{
    public readonly struct RequestHideUiEvent
    {
        public readonly IUiWindow UiWindow;

        public RequestHideUiEvent(IUiWindow uiWindow)
        {
            UiWindow = uiWindow;
        }
    }
}