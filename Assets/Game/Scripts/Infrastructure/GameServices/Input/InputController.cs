using Infrastructure.EventBus;
using VContainer.Unity;

namespace Infrastructure.GameServices
{
    public class InputController : IInitializable
    {
        private readonly PlayerInput _playerInput;
        private readonly UiEventBus _uiEventBus;

        public InputController(PlayerInput playerInput, UiEventBus uiEventBus)
        {
            _playerInput = playerInput;
            _uiEventBus = uiEventBus;
        }

        public void Initialize()
        {
            _uiEventBus.Subscribe<CursorLockedEvent>(HandleCursorLockedEvent);
            _uiEventBus.Subscribe<CursorUnlockedEvent>(HandleCursorUnlockedEvent);
        }

        private void HandleCursorLockedEvent(CursorLockedEvent _)
        {
            _playerInput.Enable();
        }

        private void HandleCursorUnlockedEvent(CursorUnlockedEvent _)
        {
            _playerInput.Disable();
        }
    }
}