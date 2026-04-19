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
        public bool Jump { get; private set; }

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

            _inputActions.Player.Jump.started += HandleJumpInputStarted;
            _inputActions.Player.Jump.canceled += HandleJumpInputCanceled;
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

        private void HandleJumpInputStarted(InputAction.CallbackContext _)
        {
            Jump = true;
        }
        private void HandleJumpInputCanceled(InputAction.CallbackContext _)
        {
            Jump = false;
        }



        public void Disable()
        {
            _inputActions.Player.Look.performed -= HandleLookInputPerformed;
            _inputActions.Player.Look.canceled -= HandleLookInputCanceled;

            _inputActions.Player.Move.performed -= HandleMoveInputPerformed;
            _inputActions.Player.Move.canceled -= HandleMoveInputCanceled;

            _inputActions.Player.Jump.started -= HandleJumpInputStarted;
            _inputActions.Player.Jump.canceled -= HandleJumpInputCanceled;
        }

        public InputSnapshot GetInputSnapshot()
        {
            return new InputSnapshot()
            {
                MoveX = MoveInput.x,
                MoveY = MoveInput.y,
                LookDeltaX = LookInput.x,
                LookDeltaY = LookInput.y,
                Jump = Jump
            };
        }
    }
}
