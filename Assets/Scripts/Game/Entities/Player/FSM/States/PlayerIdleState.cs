using Infrastructure.Input;
using StateMachine;

namespace Game.Entities
{
    public class PlayerIdleState : IState
    {
        private readonly PlayerLocomotion _playerLocomotion;

        public PlayerIdleState(PlayerLocomotion playerLocomotion)
        {
            _playerLocomotion = playerLocomotion;
        }

        public bool IsSatisfied => true;

        public void Enter()
        {
            _playerLocomotion.StopHorizontalMovement();
        }

        public void Tick(InputSnapshot inputSnapshot)
        {
            _playerLocomotion.ApplyGroundedGravity();
        }

        public void Exit()
        {
        }
    }
}