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
        }

        public void Exit()
        {
        }

        public void Tick()
        {
            _playerLocomotion.ApplyGroundedGravity();
        }
    }
}