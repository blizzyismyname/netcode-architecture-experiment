using Infrastructure.GameServices;
using StateMachine;
using UnityEngine;

namespace Game.Entities
{
    public class PlayerWalkState : IState
    {
        private readonly PlayerLocomotion _locomotion;
        private readonly PlayerConfig _playerConfig;

        public PlayerWalkState(PlayerLocomotion playerLocomotion, PlayerConfig playerConfig)
        {
            _locomotion = playerLocomotion;
            _playerConfig = playerConfig;
        }

        public bool IsSatisfied => true;

        public void Enter()
        {
        }

        public void Exit()
        {
        }

        public void Tick(PlayerInputSnapshot inputSnapshot)
        {
            _locomotion.AddForce(inputSnapshot.InputVector, _playerConfig.WalkMovementSpeed, _playerConfig.InterpolationStep);
        }
    }
}