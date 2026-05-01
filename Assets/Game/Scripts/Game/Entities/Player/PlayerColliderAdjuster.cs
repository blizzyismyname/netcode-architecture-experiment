using UnityEngine;

namespace Game.Entities
{
    public class PlayerColliderAdjuster
    {
        private readonly CharacterController _cc;
        private readonly PlayerConfig _playerConfig;

        public PlayerColliderAdjuster(CharacterController characterController, PlayerConfig playerConfig)
        {
            _cc = characterController;
            _playerConfig = playerConfig;
        }

        public void AdjustCollider()
        {
            Vector3 colliderCenter = _cc.center;

            _cc.center = new Vector3(colliderCenter.x, _playerConfig.CrouchColliderYCenter, colliderCenter.z);
            _cc.height = _playerConfig.CrouchColliderHeight;
        }

        public void ResetCollider()
        {
            Vector3 colliderCenter = _cc.center;

            _cc.center = new Vector3(colliderCenter.x, _playerConfig.DefaultColliderYCenter, colliderCenter.z);
            _cc.height = _playerConfig.DefaultColliderHeight;
        }
    }
}
