using Infrastructure.GameServices;
using StateMachine;

namespace Game.Entities
{
    public class PlayerAirborneState : IState
    {
        private readonly PlayerLocomotion _locomotion;
        private readonly PlayerConfig _playerConfig;

        public bool IsSatisfied => true;

        public PlayerAirborneState(PlayerLocomotion playerLocomotion, PlayerConfig playerConfig)
        {
            _locomotion = playerLocomotion;
            _playerConfig = playerConfig;
        }

        public void Enter()
        {
        }

        public void Exit()
        {

        }

        public void Tick(PlayerInputSnapshot inputSnapshot)
        {
            _locomotion.ApplyGravity();

            if (inputSnapshot.InputVector.sqrMagnitude > 0.01)
                _locomotion.AddForce(inputSnapshot.InputVector, _playerConfig.AirborneMaxSpeed, _playerConfig.InterpolationStep);
        }
    }
}