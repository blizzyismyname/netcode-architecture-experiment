using UnityEngine;
using UnityEngine.InputSystem;
using VContainer.Unity;

namespace Infrastructure.GameServices
{
    public class PlayerInput : IInitializable
    {
        private readonly InputActions _inputActions;

        public Vector2 LookInput { get; private set; }
        public Vector2 MoveInput { get; private set; }
        public bool Jump { get; private set; }
        public bool Crouch { get; private set; }
        public bool Sprint { get; private set; }

        public PlayerInput(InputActions inputActions)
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
            _inputActions.Player.Look.performed += HandleLookInputPerformed;
            _inputActions.Player.Look.canceled += HandleLookInputCanceled;

            _inputActions.Player.Move.performed += HandleMoveInputPerformed;
            _inputActions.Player.Move.canceled += HandleMoveInputCanceled;

            _inputActions.Player.Jump.started += HandleJumpInputStarted;
            _inputActions.Player.Jump.canceled += HandleJumpInputCanceled;

            _inputActions.Player.Sprint.started += HandleSprintInputStarted;
            _inputActions.Player.Sprint.canceled += HandleSprintInputCanceled;

            _inputActions.Player.Crouch.started += HandleCrouchInputStarted;
            _inputActions.Player.Crouch.canceled += HandleCrouchInputCanceled;
        }

        public void Enable()
        {
            Console.LogInfo("Enabling player input");
            
            _inputActions.Player.Enable();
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
            Console.LogTrace($"Move performed {ctx.ReadValue<Vector2>()}");
            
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

        private void HandleSprintInputStarted(InputAction.CallbackContext _)
        {
            Sprint = true;
        }
        private void HandleSprintInputCanceled(InputAction.CallbackContext _)
        {
            Sprint = false;
        }

        private void HandleCrouchInputStarted(InputAction.CallbackContext _)
        {
            Crouch = true;
        }
        private void HandleCrouchInputCanceled(InputAction.CallbackContext _)
        {
            Crouch = false;
        }

        public void Disable()
        {
            Console.LogInfo("Disabling player input");
            
            _inputActions.Player.Disable();
        }

        public PlayerInputSnapshot GetInputSnapshot()
        {
            return new PlayerInputSnapshot()
            {
                MoveX = MoveInput.x,
                MoveY = MoveInput.y,
                LookDeltaX = LookInput.x,
                LookDeltaY = LookInput.y,
                Jump = Jump,
                Crouch = Crouch,
                Sprint = Sprint
            };
        }
    }
}
