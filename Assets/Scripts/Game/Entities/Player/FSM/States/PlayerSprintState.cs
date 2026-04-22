using Infrastructure.Input;
using StateMachine;

namespace Game.Entities
{
    public class PlayerSprintState : IState
    {
        private readonly PlayerLocomotion _locomotion;
        private readonly PlayerConfig _config;

        public bool IsSatisfied => true;

        public PlayerSprintState(PlayerLocomotion playerLocomotion, PlayerConfig config)
        {
            _locomotion = playerLocomotion;
            _config = config;
        }

        public void Enter()
        {
        }

        public void Exit()
        {
        }

        public void Tick(InputSnapshot inputSnapshot)
        {
            _locomotion.ApplyGroundedGravity();
            _locomotion.Move(inputSnapshot.InputVector, _config.SprintMovementSpeed);
        }
    }
}