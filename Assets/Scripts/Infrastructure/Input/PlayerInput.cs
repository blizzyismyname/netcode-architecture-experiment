using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Infrastructure.Input
{
    public class PlayerInput : IInitializable
    {
        private InputActions _inputActions;

        public Vector2 LookInput { get; private set; }
        public Vector2 MoveInput { get; private set; }

        public PlayerInput(InputActions inputActions)
        {
            _inputActions = inputActions;
        }

        public void Initialize()
        {
            Enable();
        }

        public void Enable()
        {
            _inputActions.Enable();

            _inputActions.Player.Look.performed += HandleLookInputPerformed;
            _inputActions.Player.Look.canceled += HandleLookInputCanceled;

            _inputActions.Player.Move.performed += HandleMoveInputPerformed;
            _inputActions.Player.Move.canceled += HandleMoveInputCanceled;
        }

        private void HandleLookInputPerformed(InputAction.CallbackContext ctx)
        {
            LookInput = ctx.ReadValue<Vector2>();
        }

        private void HandleLookInputCanceled(InputAction.CallbackContext _)
        {
            LookInput = Vector2.zero;
        }

        private void HandleMoveInputPerformed(InputAction.CallbackContext ctx)
        {
            MoveInput = ctx.ReadValue<Vector2>();
        }

        private void HandleMoveInputCanceled(InputAction.CallbackContext _)
        {
            MoveInput = Vector2.zero;
        }

        public void Disable()
        {
            _inputActions.Player.Look.performed -= HandleLookInputPerformed;
            _inputActions.Player.Look.canceled -= HandleLookInputCanceled;

            _inputActions.Player.Move.performed -= HandleMoveInputPerformed;
            _inputActions.Player.Move.canceled -= HandleMoveInputCanceled;
        }
    }
}
