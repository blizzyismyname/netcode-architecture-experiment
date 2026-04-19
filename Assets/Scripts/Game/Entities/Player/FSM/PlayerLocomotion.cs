using Infrastructure.Networking;
using UnityEngine;

namespace Game.Entities
{
    public class PlayerLocomotion
    {
        private CharacterController _cc;
        private Transform _playerTransform;
        private PlayerConfig _config;

        private Vector3 _inertiaMovement;

        public PlayerLocomotion(CharacterController cc, Transform playerTransform, PlayerConfig playerConfig)
        {
            _cc = cc;
            _playerTransform = playerTransform;
            _config = playerConfig;
        }

        public void Move(Vector2 input, float speed)
        {
            Vector2 dir = input.normalized;
            Vector3 localDir = _playerTransform.TransformDirection(new Vector3(dir.x, 0f, dir.y));

            _inertiaMovement = new Vector3(localDir.x * speed, _inertiaMovement.y, localDir.z * speed);
        }

        public void StopHorizontalMovement()
        {
            _inertiaMovement = new Vector3(0f, _inertiaMovement.y, 0f);
        }

        public void Jump()
        {
            _inertiaMovement = new Vector3(_inertiaMovement.x, _config.JumpForce, _inertiaMovement.z);
        }

        public void ApplyGravity()
        {
            _inertiaMovement = new Vector3(_inertiaMovement.x, _inertiaMovement.y + _config.Gravity, _inertiaMovement.z);
        }

        public void ApplyGroundedGravity()
        {
            _inertiaMovement = new Vector3(_inertiaMovement.x, _config.GroundedGravity, _inertiaMovement.z);
        }

        public void ApplyMovement()
        {
            _cc.Move(_inertiaMovement * Constants.SIMULATION_DELTA_TIME);
        }
    }
}