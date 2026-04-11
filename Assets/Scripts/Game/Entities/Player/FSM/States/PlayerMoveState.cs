using Infrastructure.Input;
using StateMachine;

namespace Game.Entities
{
    public class PlayerMoveState : IState
    {
        private readonly PlayerLocomotion _playerLocomotion;
        private readonly PlayerInput _playerInput;
        private readonly PlayerConfig _playerConfig;

        public PlayerMoveState(PlayerLocomotion playerLocomotion, PlayerInput playerInput, PlayerConfig playerConfig)
        {
            _playerLocomotion = playerLocomotion;
            _playerInput = playerInput;
            _playerConfig = playerConfig;
        }

        public bool IsSatisfied => true;

        public void Enter()
        {
        }

        public void Exit()
        {
            _playerLocomotion.StopHorizontalMovement();
        }

        public void Tick()
        {
            _playerLocomotion.ApplyGroundedGravity();
            _playerLocomotion.Move(_playerInput.MoveInput, _playerConfig.MovementSpeed);
        }
    }
}