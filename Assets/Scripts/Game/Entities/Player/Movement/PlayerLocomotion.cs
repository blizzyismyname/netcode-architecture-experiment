using Infrastructure.Networking;
using UnityEngine;

namespace Game.Entities
{
    public class PlayerLocomotion
    {
        private readonly CharacterController _cc;
        private readonly Transform _playerTransform;
        private readonly PlayerConfig _config;

        public Vector3 Velocity { get; private set; }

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

            Velocity = new Vector3(localDir.x * speed, Velocity.y, localDir.z * speed);
        }

        public void StopHorizontalMovement()
        {
            Velocity = new Vector3(0f, Velocity.y, 0f);
        }

        public void Jump()
        {
            Velocity = new Vector3(Velocity.x, _config.JumpForce, Velocity.z);
        }

        public void ApplyGravity()
        {
            Velocity = new Vector3(Velocity.x, Velocity.y + _config.Gravity * Constants.SIMULATION_DELTA_TIME, Velocity.z);
        }

        public void ApplyGroundedGravity()
        {
            Velocity = new Vector3(Velocity.x, _config.GroundedGravity, Velocity.z);
        }

        public void ApplyMovement()
        {
            _cc.Move(Velocity * Constants.SIMULATION_DELTA_TIME);
        }
    }
}