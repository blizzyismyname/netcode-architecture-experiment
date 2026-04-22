using Infrastructure.Input;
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

        public void Tick(InputSnapshot inputSnapshot)
        {
            _locomotion.ApplyGroundedGravity();
            _locomotion.Move(new Vector2(inputSnapshot.MoveX, inputSnapshot.MoveY), _playerConfig.WalkMovementSpeed);
        }
    }
}