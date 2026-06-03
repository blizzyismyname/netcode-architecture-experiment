using Infrastructure.GameServices;
using StateMachine;

namespace Game.Entities
{
    public class PlayerSprintState : IState
    {
        private readonly PlayerLocomotion _locomotion;
        private readonly PlayerConfig _playerConfig;

        public bool IsSatisfied => true;

        public PlayerSprintState(PlayerLocomotion playerLocomotion, PlayerConfig config)
        {
            _locomotion = playerLocomotion;
            _playerConfig = config;
        }

        public void Enter()
        {
        }

        public void Exit()
        {
        }

        public void Tick(PlayerInputSnapshot inputSnapshot)
        {
            _locomotion.AddForce(inputSnapshot.InputVector, _playerConfig.SprintMovementSpeed, _playerConfig.InterpolationStep);
        }
    }
}