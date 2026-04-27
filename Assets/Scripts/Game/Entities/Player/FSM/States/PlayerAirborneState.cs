using Infrastructure.Input;
using StateMachine;

namespace Game.Entities
{
    public class PlayerAirborneState : IState
    {
        private readonly PlayerLocomotion _locomotion;

        public bool IsSatisfied => true;

        public PlayerAirborneState(PlayerLocomotion playerLocomotion)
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