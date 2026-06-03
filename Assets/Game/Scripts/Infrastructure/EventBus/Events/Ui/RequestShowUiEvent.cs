using Infrastructure.GameServices;

namespace Infrastructure.Events
{
    public readonly struct RequestShowUiEvent
    {
        public readonly IUiWindow UiWindow;

        public RequestShowUiEvent(IUiWindow uiWindow)
        {
            UiWindow = uiWindow;
        }
    }
}