using Infrastructure.GameServices;
using Infrastructure.Networking;

namespace Game.Entities
{
    public class PlayerJumpBufferHandler
    {
        private readonly PlayerConfig _playerConfig;

        public bool JumpBuffer { get; private set; }

        private float _timer;
        private bool _lastJumpSnapshot;
        private bool _jumpSnapshot;

        public PlayerJumpBufferHandler(PlayerConfig playerConfig)
        {
            _playerConfig = playerConfig;
        }

        public void Tick(PlayerInputSnapshot inputSnapshot)
        {
            _timer -= Constants.SIMULATION_DELTA_TIME;

            if (_timer < 0) JumpBuffer = false;

            _lastJumpSnapshot = _jumpSnapshot;
            _jumpSnapshot = inputSnapshot.Jump;

            if (_jumpSnapshot == _lastJumpSnapshot || !_jumpSnapshot) return;

            _timer = _playerConfig.JumpBufferTime;
            JumpBuffer = true;
        }

        public bool GetAndReset()
        {
            if (JumpBuffer)
            {
                JumpBuffer = false;
                return true;
            }

            return false;
        }
    }
}