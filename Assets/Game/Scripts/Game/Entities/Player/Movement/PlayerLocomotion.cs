using Infrastructure.Networking;
using UnityEngine;
using UnityEngine.Windows;

namespace Game.Entities
{
    public class PlayerLocomotion
    {
        private readonly CharacterController _cc;
        private readonly Transform _playerTransform;
        private readonly PlayerConfig _config;

        public Vector3 Force { get; private set; }

        public PlayerLocomotion(CharacterController cc, Transform playerTransform, PlayerConfig playerConfig)
        {
            _cc = cc;
            _playerTransform = playerTransform;
            _config = playerConfig;
        }

        public void AddForce(Vector2 input, float force, float interpolationStep)
        {
            Vector2 dir = input.normalized;
            Vector3 localDir = _playerTransform.TransformDirection(new Vector3(dir.x, 0f, dir.y));

            Vector3 newForce = Vector3.MoveTowards(Force, new Vector3(localDir.x * force, Force.y, localDir.z * force), interpolationStep);

            Force = newForce;
        }

        public void StopHorizontalMovement()
        {
            Force = new Vector3(0f, Force.y, 0f);
        }

        public void Jump()
        {
            Force = new Vector3(Force.x, _config.JumpForce, Force.z);
        }

        public void ApplyGravity()
        {
            Force = new Vector3(Force.x, Force.y + _config.Gravity * Constants.SIMULATION_DELTA_TIME, Force.z);
        }

        public void ApplyMovement()
        {
            _cc.Move(Force * Constants.SIMULATION_DELTA_TIME);
        }
    }
}