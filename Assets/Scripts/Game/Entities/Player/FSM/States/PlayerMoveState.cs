using Infrastructure.Input;
using StateMachine;
using UnityEngine;

namespace Game.Entities
{
    public class PlayerMoveState : IState
    {
        private readonly PlayerLocomotion _playerLocomotion;
        private readonly PlayerConfig _playerConfig;

        public PlayerMoveState(PlayerLocomotion playerLocomotion, PlayerConfig playerConfig)
        {
            _playerLocomotion = playerLocomotion;
            _playerConfig = playerConfig;
        }

        public bool IsSatisfied => true;

        public void Enter()
        {
        }

        public void Exit()
        {
            _playerLocomotion.StopHorizontalMovement();
        }

        public void Tick(InputSnapshot inputSnapshot)
        {
            _playerLocomotion.ApplyGroundedGravity();
            _playerLocomotion.Move(new Vector2(inputSnapshot.MoveX, inputSnapshot.MoveY), _playerConfig.MovementSpeed);
        }
    }
}