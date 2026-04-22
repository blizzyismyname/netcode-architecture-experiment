using Infrastructure.Input;
using StateMachine;

namespace Game.Entities
{
    public class PlayerFallState : IState
    {
        private readonly PlayerLocomotion _locomotion;

        public bool IsSatisfied => true;

        public PlayerFallState(PlayerLocomotion playerLocomotion)
        {
            _locomotion = playerLocomotion;
        }

        public void Enter()
        {
        }

        public void Exit()
        {

        }

        public void Tick(InputSnapshot inputSnapshot)
        {
            _locomotion.ApplyGravity();
        }
    }
}