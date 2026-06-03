using Infrastructure.GameServices;

namespace Infrastructure.Events
{
    public readonly struct RequestToggleUiEvent
    {
        public readonly IUiWindow UiWindow;

        public RequestToggleUiEvent(IUiWindow uiWindow)
        {
            UiWindow = uiWindow;
        }
    }
}