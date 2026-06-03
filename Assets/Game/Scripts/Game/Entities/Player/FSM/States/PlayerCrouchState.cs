using Infrastructure.GameServices;
using StateMachine;

namespace Game.Entities
{
    public class PlayerCrouchState : IState
    {
        private readonly PlayerLocomotion _locomotion;
        private readonly SurfaceChecker _ceilingChecker;
        private readonly PlayerConfig _playerConfig;
        private readonly PlayerColliderAdjuster _playerColliderAdjuster;

        public bool IsSatisfied => !_ceilingChecker.Intersecting;

        public PlayerCrouchState(
            PlayerLocomotion playerLocomotion, 
            PlayerColliderAdjuster playerColliderAdjuster, 
            SurfaceChecker ceilinghecker, 
            PlayerConfig config)
        {
            _locomotion = playerLocomotion;
            _ceilingChecker = ceilinghecker;
            _playerConfig = config;
            _playerColliderAdjuster = playerColliderAdjuster;
        }

        public void Enter()
        {
            _playerColliderAdjuster.AdjustCollider();
        }

        public void Exit()
        {
            _playerColliderAdjuster.ResetCollider();
        }

        public void Tick(PlayerInputSnapshot inputSnapshot)
        {
            _locomotion.AddForce(inputSnapshot.InputVector, _playerConfig.CrouchMovementSpeed, _playerConfig.InterpolationStep);
        }
    }
}