using Infrastructure.Input;
using StateMachine;

namespace Game.Entities
{
    public class PlayerCrouchState : IState
    {
        private readonly PlayerLocomotion _locomotion;
        private readonly SurfaceChecker _ceilinghecker;
        private readonly PlayerConfig _config;

        public bool IsSatisfied => !_ceilinghecker.Intersected;

        public PlayerCrouchState(PlayerLocomotion playerLocomotion, SurfaceChecker ceilinghecker, PlayerConfig config)
        {
            _locomotion = playerLocomotion;
            _ceilinghecker = ceilinghecker;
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
            _locomotion.Move(inputSnapshot.InputVector, _config.CrouchMovementSpeed);
        }
    }
}