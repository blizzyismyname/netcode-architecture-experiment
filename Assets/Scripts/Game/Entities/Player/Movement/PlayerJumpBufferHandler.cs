using Infrastructure.Input;
using Infrastructure.Networking;

namespace Game.Entities
{
    public class PlayerJumpBufferHandler
    {
        private readonly PlayerConfig _playerConfig;

        public bool JumpBuffer { get; private set; }

        private float _timer;

        public PlayerJumpBufferHandler(PlayerConfig playerConfig)
        {
            _playerConfig = playerConfig;
        }

        public void Tick(InputSnapshot inputSnapshot)
        {
            _timer -= Constants.SIMULATION_DELTA_TIME;

            if (_timer < 0) JumpBuffer = false;

            if (!inputSnapshot.Jump) return;

            _timer = _playerConfig.JumpBufferTime;
            JumpBuffer = true;
        }
    }
}