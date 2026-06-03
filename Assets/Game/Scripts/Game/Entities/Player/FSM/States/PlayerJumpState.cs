using Infrastructure.GameServices;
using StateMachine;

namespace Game.Entities
{
    public class PlayerJumpState : IState
    {
        private readonly PlayerLocomotion _locomotion;

        public bool IsSatisfied => true;

        public PlayerJumpState(PlayerLocomotion playerLocomotion)
        {
            _locomotion = playerLocomotion;
        }

        public void Enter()
        {
            _locomotion.Jump();
        }

        public void Exit()
        {
            
        }

        public void Tick(PlayerInputSnapshot inputSnapshot)
        {
        }
    }
}