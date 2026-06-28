using System;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Infrastructure.GameServices
{
    public class UiInput : IInitializable
    {
        private readonly InputActions _inputActions;

        public event Action OnEscPressed;

        public UiInput(InputActions inputActions)
        {
            _inputActions = inputActions;
        }

        public void Initialize()
        {
            RegisterHandlers();
            Enable();
        }

        private void RegisterHandlers()
        {
            _inputActions.UI.Cancel.started += OnEscStartedHandler;
        }

        public void Enable()
        {
            _inputActions.UI.Enable();
        }

        public void OnEscStartedHandler(InputAction.CallbackContext _)
        {
            Console.LogTrace("OnEscStartedHandler");
            
            OnEscPressed?.Invoke();
        }

        public void Disable()
        {
            _inputActions.UI.Disable();
        }
    }
}
